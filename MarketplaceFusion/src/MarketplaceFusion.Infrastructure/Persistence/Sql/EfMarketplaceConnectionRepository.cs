using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfMarketplaceConnectionRepository : IMarketplaceConnectionRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfMarketplaceConnectionRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MarketplaceConnection?> GetAsync(Guid workspaceUserId, Marketplace marketplace, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.MarketplaceConnections
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.WorkspaceUserId == workspaceUserId && x.Marketplace == marketplace.ToString(),
                cancellationToken);

        return item?.ToDomain();
    }

    public async Task<List<MarketplaceConnection>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.MarketplaceConnections
            .AsNoTracking()
            .Where(x => x.WorkspaceUserId == workspaceUserId)
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task UpsertAsync(MarketplaceConnection connection, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.MarketplaceConnections.FirstOrDefaultAsync(
            x => x.WorkspaceUserId == connection.WorkspaceUserId && x.Marketplace == connection.Marketplace.ToString(),
            cancellationToken);

        if (existing is null)
        {
            await _dbContext.MarketplaceConnections.AddAsync(new Models.DbMarketplaceConnection
            {
                WorkspaceUserId = connection.WorkspaceUserId,
                Marketplace = connection.Marketplace.ToString(),
                ApiKey = connection.ApiKey,
                ApiSecret = connection.ApiSecret,
                SellerCode = connection.SellerCode,
                StoreName = connection.StoreName,
                UpdatedAtUtc = connection.UpdatedAtUtc
            }, cancellationToken);
        }
        else
        {
            existing.ApiKey = connection.ApiKey;
            existing.ApiSecret = connection.ApiSecret;
            existing.SellerCode = connection.SellerCode;
            existing.StoreName = connection.StoreName;
            existing.UpdatedAtUtc = connection.UpdatedAtUtc;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
