using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfErpTransferLogRepository : IErpTransferLogRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfErpTransferLogRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(ErpTransferLog log, CancellationToken cancellationToken = default)
    {
        await _dbContext.ErpTransferLogs.AddAsync(new Models.DbErpTransferLog
        {
            Id = log.Id,
            WorkspaceUserId = log.WorkspaceUserId,
            SystemKey = log.SystemKey,
            OperationType = log.OperationType,
            ReferenceNumber = log.ReferenceNumber,
            Success = log.Success,
            Message = log.Message,
            CreatedAtUtc = log.CreatedAtUtc
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ErpTransferLog>> GetByWorkspaceAsync(Guid workspaceUserId, int take = 200, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.ErpTransferLogs
            .AsNoTracking()
            .Where(x => x.WorkspaceUserId == workspaceUserId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

        return items.Select(x => new ErpTransferLog
        {
            Id = x.Id,
            WorkspaceUserId = x.WorkspaceUserId,
            SystemKey = x.SystemKey,
            OperationType = x.OperationType,
            ReferenceNumber = x.ReferenceNumber,
            Success = x.Success,
            Message = x.Message,
            CreatedAtUtc = x.CreatedAtUtc
        }).ToList();
    }
}
