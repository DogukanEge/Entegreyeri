using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfSeoTransferTaskRepository : ISeoTransferTaskRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfSeoTransferTaskRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SeoTransferTask>> GetByWorkspaceAsync(
        Guid workspaceUserId,
        Marketplace? targetMarketplace = null,
        int take = 500,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SeoTransferTasks
            .AsNoTracking()
            .Where(x => x.WorkspaceUserId == workspaceUserId);

        if (targetMarketplace is not null && targetMarketplace != Marketplace.Unknown)
        {
            query = query.Where(x => x.TargetMarketplace == targetMarketplace.ToString());
        }

        var items = await query
            .OrderByDescending(x => x.UpdatedAtUtc)
            .Take(Math.Max(1, take))
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task ReplaceForTargetAsync(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        IReadOnlyCollection<SeoTransferTask> tasks,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.SeoTransferTasks
            .Where(x => x.WorkspaceUserId == workspaceUserId && x.TargetMarketplace == targetMarketplace.ToString())
            .ToListAsync(cancellationToken);

        _dbContext.SeoTransferTasks.RemoveRange(existing);
        if (tasks.Count > 0)
        {
            await _dbContext.SeoTransferTasks.AddRangeAsync(tasks.Select(x => x.ToDb()), cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> MarkQueuedAsPublishedAsync(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        int maxCount,
        CancellationToken cancellationToken = default)
    {
        var queued = await _dbContext.SeoTransferTasks
            .Where(x =>
                x.WorkspaceUserId == workspaceUserId &&
                x.TargetMarketplace == targetMarketplace.ToString() &&
                x.DecisionStatus == "Queued")
            .OrderByDescending(x => x.UpdatedAtUtc)
            .Take(Math.Max(1, maxCount))
            .ToListAsync(cancellationToken);

        foreach (var item in queued)
        {
            item.DecisionStatus = "Published";
            item.DecisionReason = "Published to marketplace queue.";
            item.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return queued.Count;
    }
}
