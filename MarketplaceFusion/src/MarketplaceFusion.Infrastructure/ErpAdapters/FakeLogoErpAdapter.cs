using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Infrastructure.ErpAdapters;

public sealed class FakeLogoErpAdapter : IErpSystemAdapter
{
    public string SystemKey => "Logo";
    public string DisplayName => "Logo ERP";

    public Task<ErpAdapterCallResult> PushOrderAsync(ErpOrder order, ErpConnection connection, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ErpAdapterCallResult.Ok($"Logo ERP order accepted: {order.ExternalOrderNumber}"));
    }

    public Task<ErpAdapterCallResult> SyncProductsAsync(
        IReadOnlyList<ErpProductSyncItem> products,
        bool includeStock,
        bool includePrice,
        ErpConnection connection,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ErpAdapterCallResult.Ok($"Logo ERP product sync accepted. Products={products.Count}, Stock={includeStock}, Price={includePrice}"));
    }
}
