using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryMarketplaceConnectionRepository : IMarketplaceConnectionRepository
{
    private readonly List<MarketplaceConnection> _connections = new();
    private readonly object _sync = new();

    public Task<MarketplaceConnection?> GetAsync(Guid workspaceUserId, Marketplace marketplace, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var connection = _connections.FirstOrDefault(x =>
                x.WorkspaceUserId == workspaceUserId &&
                x.Marketplace == marketplace);

            return Task.FromResult(connection);
        }
    }

    public Task<List<MarketplaceConnection>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var items = _connections
                .Where(x => x.WorkspaceUserId == workspaceUserId)
                .ToList();

            return Task.FromResult(items);
        }
    }

    public Task UpsertAsync(MarketplaceConnection connection, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var index = _connections.FindIndex(x =>
                x.WorkspaceUserId == connection.WorkspaceUserId &&
                x.Marketplace == connection.Marketplace);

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
