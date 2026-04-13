using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemorySeoDraftRepository : ISeoDraftRepository
{
    private readonly Dictionary<Guid, List<SeoDraft>> _storage = new();
    private readonly object _sync = new();

    public Task<List<SeoDraft>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (!_storage.TryGetValue(workspaceUserId, out var drafts))
            {
                return Task.FromResult<List<SeoDraft>>([]);
            }

            return Task.FromResult(drafts.Select(Clone).ToList());
        }
    }

    public Task ReplaceScopeAsync(
        Guid workspaceUserId,
        string sourceLabel,
        string? sourceMarketplace,
        Marketplace targetMarketplace,
        IReadOnlyCollection<SeoDraft> drafts,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (!_storage.TryGetValue(workspaceUserId, out var existing))
            {
                existing = [];
                _storage[workspaceUserId] = existing;
            }

            existing.RemoveAll(x =>
                string.Equals(x.SourceLabel, sourceLabel, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.SourceMarketplace, sourceMarketplace, StringComparison.OrdinalIgnoreCase) &&
                x.TargetMarketplace == targetMarketplace);

            existing.AddRange(drafts.Select(Clone));
        }

        return Task.CompletedTask;
    }

    public Task<bool> UpdateStatusAsync(Guid workspaceUserId, Guid draftId, string status, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (!_storage.TryGetValue(workspaceUserId, out var drafts))
            {
                return Task.FromResult(false);
            }

            var draft = drafts.FirstOrDefault(x => x.Id == draftId);
            if (draft is null)
            {
                return Task.FromResult(false);
            }

            draft.Status = status;
            draft.UpdatedAtUtc = DateTime.UtcNow;
            return Task.FromResult(true);
        }
    }

    private static SeoDraft Clone(SeoDraft draft)
    {
        return new SeoDraft
        {
            Id = draft.Id,
            WorkspaceUserId = draft.WorkspaceUserId,
            TargetMarketplace = draft.TargetMarketplace,
            SourceLabel = draft.SourceLabel,
            SourceMarketplace = draft.SourceMarketplace,
            SourceProductId = draft.SourceProductId,
            SourceVariantId = draft.SourceVariantId,
            GeneratedTitle = draft.GeneratedTitle,
            GeneratedDescription = draft.GeneratedDescription,
            SeoScore = draft.SeoScore,
            Status = draft.Status,
            Issues = draft.Issues.Select(issue => new SeoIssue
            {
                Code = issue.Code,
                Message = issue.Message,
                Severity = issue.Severity
            }).ToList(),
            CreatedAtUtc = draft.CreatedAtUtc,
            UpdatedAtUtc = draft.UpdatedAtUtc
        };
    }
}
