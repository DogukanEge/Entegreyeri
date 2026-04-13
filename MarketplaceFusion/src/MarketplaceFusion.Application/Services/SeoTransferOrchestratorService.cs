using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Services;

public sealed class SeoTransferOrchestratorService
{
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IMarketplaceConnectionRepository _connectionRepository;
    private readonly ISeoDraftRepository _seoDraftRepository;
    private readonly ISeoTransferTaskRepository _transferTaskRepository;

    public SeoTransferOrchestratorService(
        IWorkspaceUserRepository workspaceRepository,
        IMarketplaceConnectionRepository connectionRepository,
        ISeoDraftRepository seoDraftRepository,
        ISeoTransferTaskRepository transferTaskRepository)
    {
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
        _seoDraftRepository = seoDraftRepository;
        _transferTaskRepository = transferTaskRepository;
    }

    public async Task<SeoTransferPlanResult> PlanForActiveUserAsync(
        Marketplace targetMarketplace,
        int minSeoScore,
        bool approvedOnly,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return new SeoTransferPlanResult
            {
                TargetMarketplace = targetMarketplace,
                TotalEvaluated = 0,
                QueuedCount = 0,
                BlockedCount = 0,
                PublishedCount = 0,
                MinSeoScore = minSeoScore,
                ApprovedOnly = approvedOnly,
                WorkspaceMissing = true,
                ConnectionMissing = false
            };
        }

        minSeoScore = Math.Clamp(minSeoScore, 0, 100);
        var connection = await _connectionRepository.GetAsync(activeUser.Id, targetMarketplace, cancellationToken);
        var connectionMissing = connection is null || !connection.IsConfigured;

        var drafts = (await _seoDraftRepository.GetByWorkspaceAsync(activeUser.Id, cancellationToken))
            .Where(x => x.TargetMarketplace == targetMarketplace)
            .OrderByDescending(x => x.UpdatedAtUtc)
            .ToList();

        var tasks = new List<SeoTransferTask>();
        foreach (var draft in drafts)
        {
            var decision = Decide(draft, minSeoScore, approvedOnly, connectionMissing);
            tasks.Add(new SeoTransferTask
            {
                WorkspaceUserId = activeUser.Id,
                TargetMarketplace = draft.TargetMarketplace,
                SourceLabel = draft.SourceLabel ?? string.Empty,
                SourceMarketplace = draft.SourceMarketplace,
                SourceProductId = draft.SourceProductId,
                SourceVariantId = draft.SourceVariantId,
                Title = draft.GeneratedTitle,
                Description = draft.GeneratedDescription,
                SeoScore = draft.SeoScore,
                DecisionStatus = decision.Status,
                DecisionReason = decision.Reason,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        await _transferTaskRepository.ReplaceForTargetAsync(activeUser.Id, targetMarketplace, tasks, cancellationToken);

        return new SeoTransferPlanResult
        {
            TargetMarketplace = targetMarketplace,
            TotalEvaluated = tasks.Count,
            QueuedCount = tasks.Count(x => x.DecisionStatus == "Queued"),
            BlockedCount = tasks.Count(x => x.DecisionStatus == "Blocked"),
            PublishedCount = tasks.Count(x => x.DecisionStatus == "Published"),
            MinSeoScore = minSeoScore,
            ApprovedOnly = approvedOnly,
            WorkspaceMissing = false,
            ConnectionMissing = connectionMissing
        };
    }

    public async Task<SeoTransferExecuteResult> ExecuteQueuedForActiveUserAsync(
        Marketplace targetMarketplace,
        int maxCount = 200,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return new SeoTransferExecuteResult
            {
                TargetMarketplace = targetMarketplace,
                RequestedCount = maxCount,
                PublishedCount = 0,
                WorkspaceMissing = true
            };
        }

        var published = await _transferTaskRepository.MarkQueuedAsPublishedAsync(
            activeUser.Id,
            targetMarketplace,
            Math.Max(1, maxCount),
            cancellationToken);

        return new SeoTransferExecuteResult
        {
            TargetMarketplace = targetMarketplace,
            RequestedCount = maxCount,
            PublishedCount = published,
            WorkspaceMissing = false
        };
    }

    public async Task<(WorkspaceUser? User, List<SeoTransferTask> Tasks)> GetQueueForActiveUserAsync(
        Marketplace? targetMarketplace = null,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return (null, []);
        }

        var tasks = await _transferTaskRepository.GetByWorkspaceAsync(
            activeUser.Id,
            targetMarketplace,
            take: 1000,
            cancellationToken);

        return (activeUser, tasks
            .OrderByDescending(x => x.UpdatedAtUtc)
            .ThenByDescending(x => x.SeoScore)
            .ToList());
    }

    private static (string Status, string Reason) Decide(
        SeoDraft draft,
        int minSeoScore,
        bool approvedOnly,
        bool connectionMissing)
    {
        if (connectionMissing)
        {
            return ("Blocked", "Target marketplace API connection missing.");
        }

        if (string.IsNullOrWhiteSpace(draft.GeneratedTitle) || string.IsNullOrWhiteSpace(draft.GeneratedDescription))
        {
            return ("Blocked", "Title or description empty.");
        }

        var hasError = draft.Issues.Any(x => string.Equals(x.Severity, "Error", StringComparison.OrdinalIgnoreCase));
        if (hasError)
        {
            return ("Blocked", "SEO issues contain Error severity.");
        }

        if (draft.SeoScore < minSeoScore)
        {
            return ("Blocked", $"SeoScore below threshold ({draft.SeoScore} < {minSeoScore}).");
        }

        if (approvedOnly)
        {
            if (!string.Equals(draft.Status, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                return ("Blocked", "Approved-only policy active.");
            }
        }
        else
        {
            var accepted = string.Equals(draft.Status, "Ready", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(draft.Status, "Approved", StringComparison.OrdinalIgnoreCase);
            if (!accepted)
            {
                return ("Blocked", "Draft is not Ready/Approved.");
            }
        }

        return ("Queued", "Passed SEO quality gate.");
    }
}
