using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemorySeoRankObservationRepository : ISeoRankObservationRepository
{
    private readonly List<SeoRankObservation> _items = [];
    private readonly object _sync = new();

    public Task<List<SeoRankObservation>> GetByWorkspaceAsync(
        Guid workspaceUserId,
        int take = 500,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var observations = _items
                .Where(x => x.WorkspaceUserId == workspaceUserId)
                .OrderByDescending(x => x.ObservedAtUtc)
                .Take(Math.Max(1, take))
                .Select(Clone)
                .ToList();

            return Task.FromResult(observations);
        }
    }

    public Task AddAsync(SeoRankObservation observation, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _items.Add(Clone(observation));
        }

        return Task.CompletedTask;
    }

    private static SeoRankObservation Clone(SeoRankObservation source)
    {
        return new SeoRankObservation
        {
            Id = source.Id,
            WorkspaceUserId = source.WorkspaceUserId,
            Marketplace = source.Marketplace,
            Keyword = source.Keyword,
            SourceProductId = source.SourceProductId,
            SourceVariantId = source.SourceVariantId,
            ObservedRank = source.ObservedRank,
            Impressions = source.Impressions,
            Clicks = source.Clicks,
            Orders = source.Orders,
            Revenue = source.Revenue,
            AdSpend = source.AdSpend,
            ObservedAtUtc = source.ObservedAtUtc,
            Note = source.Note
        };
    }
}
