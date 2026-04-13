using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfSeoDraftRepository : ISeoDraftRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfSeoDraftRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SeoDraft>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.SeoDrafts
            .AsNoTracking()
            .Where(x => x.WorkspaceUserId == workspaceUserId)
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task ReplaceScopeAsync(
        Guid workspaceUserId,
        string sourceLabel,
        string? sourceMarketplace,
        Marketplace targetMarketplace,
        IReadOnlyCollection<SeoDraft> drafts,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.SeoDrafts
            .Where(x =>
                x.WorkspaceUserId == workspaceUserId &&
                x.SourceLabel == sourceLabel &&
                x.SourceMarketplace == sourceMarketplace &&
                x.TargetMarketplace == targetMarketplace.ToString())
            .ToListAsync(cancellationToken);

        _dbContext.SeoDrafts.RemoveRange(existing);
        if (drafts.Count > 0)
        {
            await _dbContext.SeoDrafts.AddRangeAsync(drafts.Select(x => x.ToDb()), cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateStatusAsync(Guid workspaceUserId, Guid draftId, string status, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.SeoDrafts
            .FirstOrDefaultAsync(x => x.WorkspaceUserId == workspaceUserId && x.Id == draftId, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.Status = status;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
