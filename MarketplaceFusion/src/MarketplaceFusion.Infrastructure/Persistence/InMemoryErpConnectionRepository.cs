using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryErpConnectionRepository : IErpConnectionRepository
{
    private readonly List<ErpConnection> _connections = new();
    private readonly object _sync = new();

    public Task<ErpConnection?> GetAsync(Guid workspaceUserId, string systemKey, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var item = _connections.FirstOrDefault(x =>
                x.WorkspaceUserId == workspaceUserId &&
                string.Equals(x.SystemKey, systemKey, StringComparison.OrdinalIgnoreCase));

            return Task.FromResult(item);
        }
    }

    public Task<List<ErpConnection>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_connections.Where(x => x.WorkspaceUserId == workspaceUserId).ToList());
        }
    }

    public Task UpsertAsync(ErpConnection connection, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var index = _connections.FindIndex(x =>
                x.WorkspaceUserId == connection.WorkspaceUserId &&
                string.Equals(x.SystemKey, connection.SystemKey, StringComparison.OrdinalIgnoreCase));

            if (index >= 0)
            {
                _connections[index] = connection;
            }
            else
            {
                _connections.Add(connection);
            }
        }

        return Task.CompletedTask;
    }
}
