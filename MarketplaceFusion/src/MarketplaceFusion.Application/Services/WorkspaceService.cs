using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Services;

public sealed class WorkspaceService
{
    private readonly IWorkspaceUserRepository _workspaceUserRepository;

    public WorkspaceService(IWorkspaceUserRepository workspaceUserRepository)
    {
        _workspaceUserRepository = workspaceUserRepository;
    }

    public Task<List<WorkspaceUser>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return _workspaceUserRepository.GetAllAsync(cancellationToken);
    }

    public Task<WorkspaceUser?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return _workspaceUserRepository.GetActiveAsync(cancellationToken);
    }

    public async Task<WorkspaceUser> CreateAsync(
        string displayName,
        string? companyName,
        string? contactEmail,
        CancellationToken cancellationToken = default)
    {
        var user = new WorkspaceUser
        {
            DisplayName = displayName.Trim(),
            CompanyName = string.IsNullOrWhiteSpace(companyName) ? null : companyName.Trim(),
            ContactEmail = string.IsNullOrWhiteSpace(contactEmail) ? null : contactEmail.Trim()
        };

        return await _workspaceUserRepository.CreateAsync(user, cancellationToken);
    }

    public Task SetActiveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _workspaceUserRepository.SetActiveAsync(userId, cancellationToken);
    }
}
