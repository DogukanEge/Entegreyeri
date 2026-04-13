using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryUnresolvedQueueRepository : IUnresolvedQueueRepository
{
    private readonly List<UnresolvedOrderLine> _lines = new();
    private readonly object _sync = new();

    public Task EnqueueAsync(UnresolvedOrderLine line, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _lines.Add(line);
        }

        return Task.CompletedTask;
    }

    public Task<List<UnresolvedOrderLine>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_lines.ToList());
        }
    }

    public Task ResolveAsync(string orderNumber, string externalLineId, CanonicalProduct mappedProduct, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var existing = _lines.FirstOrDefault(x => x.OrderNumber == orderNumber && x.ExternalLineId == externalLineId);
            if (existing is not null)
            {
                _lines.Remove(existing);
            }
        }

        return Task.CompletedTask;
    }
}
