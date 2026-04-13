using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemorySeoTransferTaskRepository : ISeoTransferTaskRepository
{
    private readonly List<SeoTransferTask> _items = [];
    private readonly object _sync = new();

    public Task<List<SeoTransferTask>> GetByWorkspaceAsync(
        Guid workspaceUserId,
        Marketplace? targetMarketplace = null,
        int take = 500,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var query = _items.Where(x => x.WorkspaceUserId == workspaceUserId);
            if (targetMarketplace is not null && targetMarketplace != Marketplace.Unknown)
            {
                query = query.Where(x => x.TargetMarketplace == targetMarketplace.Value);
            }

            var list = query
                .OrderByDescending(x => x.UpdatedAtUtc)
                .Take(Math.Max(1, take))
                .Select(Clone)
                .ToList();

            return Task.FromResult(list);
        }
    }

    public Task ReplaceForTargetAsync(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        IReadOnlyCollection<SeoTransferTask> tasks,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _items.RemoveAll(x => x.WorkspaceUserId == workspaceUserId && x.TargetMarketplace == targetMarketplace);
            _items.AddRange(tasks.Select(Clone));
        }

        return Task.CompletedTask;
    }

    public Task<int> MarkQueuedAsPublishedAsync(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        int maxCount,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var queued = _items
                .Where(x =>
                    x.WorkspaceUserId == workspaceUserId &&
                    x.TargetMarketplace == targetMarketplace &&
                    string.Equals(x.DecisionStatus, "Queued", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.UpdatedAtUtc)
                .Take(Math.Max(1, maxCount))
                .ToList();

            foreach (var item in queued)
            {
                item.DecisionStatus = "Published";
                item.DecisionReason = "Published to marketplace queue.";
                item.UpdatedAtUtc = DateTime.UtcNow;
            }

            return Task.FromResult(queued.Count);
        }
    }

    private static SeoTransferTask Clone(SeoTransferTask source)
    {
        return new SeoTransferTask
        {
            Id = source.Id,
            WorkspaceUserId = source.WorkspaceUserId,
            TargetMarketplace = source.TargetMarketplace,
            SourceLabel = source.SourceLabel,
            SourceMarketplace = source.SourceMarketplace,
            SourceProductId = source.SourceProductId,
            SourceVariantId = source.SourceVariantId,
            Title = source.Title,
            Description = source.Description,
            SeoScore = source.SeoScore,
            DecisionStatus = source.DecisionStatus,
            DecisionReason = source.DecisionReason,
            CreatedAtUtc = source.CreatedAtUtc,
            UpdatedAtUtc = source.UpdatedAtUtc
        };
    }
}
