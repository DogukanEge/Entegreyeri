using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.Gateways;

public sealed class InMemoryErpGateway : IErpGateway
{
    private readonly List<ErpOrder> _pushedOrders = new();
    private readonly object _sync = new();

    public Task<IReadOnlyList<ErpOrder>> GetPushedOrdersAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult((IReadOnlyList<ErpOrder>)_pushedOrders.ToList());
        }
    }

    public Task PushOrderAsync(ErpOrder order, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _pushedOrders.Add(order);
        }

        return Task.CompletedTask;
    }
}
