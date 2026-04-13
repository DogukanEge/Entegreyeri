using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.ErpAdapters;

public sealed class FakeParasutErpAdapter : IErpSystemAdapter
{
    public string SystemKey => "Parasut";
    public string DisplayName => "Parasut Muhasebe";

    public Task<ErpAdapterCallResult> PushOrderAsync(ErpOrder order, ErpConnection connection, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ErpAdapterCallResult.Ok($"Parasut order accepted: {order.ExternalOrderNumber}"));
    }

    public Task<ErpAdapterCallResult> SyncProductsAsync(
        IReadOnlyList<ErpProductSyncItem> products,
        bool includeStock,
        bool includePrice,
        ErpConnection connection,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ErpAdapterCallResult.Ok($"Parasut product sync accepted. Products={products.Count}, Stock={includeStock}, Price={includePrice}"));
    }
}
