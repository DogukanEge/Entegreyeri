using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfWorkspaceUserRepository : IWorkspaceUserRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfWorkspaceUserRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<WorkspaceUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.WorkspaceUsers
            .AsNoTracking()
            .OrderBy(x => x.DisplayName)
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task<WorkspaceUser> CreateAsync(WorkspaceUser user, CancellationToken cancellationToken = default)
    {
        var all = await _dbContext.WorkspaceUsers.ToListAsync(cancellationToken);
        foreach (var item in all)
        {
            item.IsActive = false;
        }

        await _dbContext.WorkspaceUsers.AddAsync(user.ToDb(isActive: true), cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<WorkspaceUser?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var active = await _dbContext.WorkspaceUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IsActive, cancellationToken);

        return active?.ToDomain();
    }

    public async Task SetActiveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var all = await _dbContext.WorkspaceUsers.ToListAsync(cancellationToken);
        var targetExists = all.Any(x => x.Id == userId);
        if (!targetExists)
        {
            return;
        }

        foreach (var item in all)
        {
            item.IsActive = item.Id == userId;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
