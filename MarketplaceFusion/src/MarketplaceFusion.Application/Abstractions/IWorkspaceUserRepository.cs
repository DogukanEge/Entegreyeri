using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Abstractions;

public interface IWorkspaceUserRepository
{
    Task<List<WorkspaceUser>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WorkspaceUser> CreateAsync(WorkspaceUser user, CancellationToken cancellationToken = default);
    Task<WorkspaceUser?> GetActiveAsync(CancellationToken cancellationToken = default);
    Task SetActiveAsync(Guid userId, CancellationToken cancellationToken = default);
}
