using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryErpTransferLogRepository : IErpTransferLogRepository
{
    private readonly List<ErpTransferLog> _logs = new();
    private readonly object _sync = new();

    public Task AddAsync(ErpTransferLog log, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _logs.Add(log);
        }

        return Task.CompletedTask;
    }

    public Task<List<ErpTransferLog>> GetByWorkspaceAsync(Guid workspaceUserId, int take = 200, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var items = _logs
                .Where(x => x.WorkspaceUserId == workspaceUserId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(take)
                .ToList();

            return Task.FromResult(items);
        }
    }
}
