using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfErpConnectionRepository : IErpConnectionRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfErpConnectionRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ErpConnection?> GetAsync(Guid workspaceUserId, string systemKey, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.ErpConnections
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.WorkspaceUserId == workspaceUserId && x.SystemKey == systemKey,
                cancellationToken);

        if (item is null)
        {
            return null;
        }

        return new ErpConnection
        {
            WorkspaceUserId = item.WorkspaceUserId,
            SystemKey = item.SystemKey,
            ApiKey = item.ApiKey,
            ApiSecret = item.ApiSecret,
            CompanyCode = item.CompanyCode,
            DisplayName = item.DisplayName,
            UpdatedAtUtc = item.UpdatedAtUtc
        };
    }

    public async Task<List<ErpConnection>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.ErpConnections
            .AsNoTracking()
            .Where(x => x.WorkspaceUserId == workspaceUserId)
            .ToListAsync(cancellationToken);

        return items.Select(x => new ErpConnection
        {
            WorkspaceUserId = x.WorkspaceUserId,
            SystemKey = x.SystemKey,
            ApiKey = x.ApiKey,
            ApiSecret = x.ApiSecret,
            CompanyCode = x.CompanyCode,
            DisplayName = x.DisplayName,
            UpdatedAtUtc = x.UpdatedAtUtc
        }).ToList();
    }

    public async Task UpsertAsync(ErpConnection connection, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.ErpConnections.FirstOrDefaultAsync(
            x => x.WorkspaceUserId == connection.WorkspaceUserId && x.SystemKey == connection.SystemKey,
            cancellationToken);

        if (existing is null)
        {
            await _dbContext.ErpConnections.AddAsync(new Models.DbErpConnection
            {
                WorkspaceUserId = connection.WorkspaceUserId,
                SystemKey = connection.SystemKey,
                ApiKey = connection.ApiKey,
                ApiSecret = connection.ApiSecret,
                CompanyCode = connection.CompanyCode,
                DisplayName = connection.DisplayName,
                UpdatedAtUtc = connection.UpdatedAtUtc
            }, cancellationToken);
        }
        else
        {
            existing.ApiKey = connection.ApiKey;
            existing.ApiSecret = connection.ApiSecret;
            existing.CompanyCode = connection.CompanyCode;
            existing.DisplayName = connection.DisplayName;
            existing.UpdatedAtUtc = connection.UpdatedAtUtc;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
