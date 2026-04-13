using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfSeoRankObservationRepository : ISeoRankObservationRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfSeoRankObservationRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SeoRankObservation>> GetByWorkspaceAsync(
        Guid workspaceUserId,
        int take = 500,
        CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.SeoRankObservations
            .AsNoTracking()
            .Where(x => x.WorkspaceUserId == workspaceUserId)
            .OrderByDescending(x => x.ObservedAtUtc)
            .Take(Math.Max(1, take))
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task AddAsync(SeoRankObservation observation, CancellationToken cancellationToken = default)
    {
        await _dbContext.SeoRankObservations.AddAsync(observation.ToDb(), cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
