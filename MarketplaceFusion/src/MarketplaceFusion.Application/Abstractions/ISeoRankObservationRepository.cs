using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Abstractions;

public interface ISeoRankObservationRepository
{
    Task<List<SeoRankObservation>> GetByWorkspaceAsync(
        Guid workspaceUserId,
        int take = 500,
        CancellationToken cancellationToken = default);

    Task AddAsync(SeoRankObservation observation, CancellationToken cancellationToken = default);
}
