using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryWorkspaceUserRepository : IWorkspaceUserRepository
{
    private readonly List<WorkspaceUser> _users =
    [
        new WorkspaceUser
        {
            DisplayName = "Demo Workspace",
            CompanyName = "Fusion Labs",
            ContactEmail = "demo@fusion.local"
        }
    ];

    private Guid? _activeUserId;
    private readonly object _sync = new();

    public InMemoryWorkspaceUserRepository()
    {
        _activeUserId = _users.First().Id;
    }

    public Task<List<WorkspaceUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_users.OrderBy(x => x.DisplayName).ToList());
        }
    }

    public Task<WorkspaceUser> CreateAsync(WorkspaceUser user, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _users.Add(user);
            _activeUserId = user.Id;
            return Task.FromResult(user);
        }
    }

    public Task<WorkspaceUser?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (_activeUserId is null)
            {
                return Task.FromResult<WorkspaceUser?>(null);
            }

            var user = _users.FirstOrDefault(x => x.Id == _activeUserId.Value);
            return Task.FromResult(user);
        }
    }

    public Task SetActiveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (_users.Any(x => x.Id == userId))
            {
                _activeUserId = userId;
            }
        }

        return Task.CompletedTask;
    }
}
