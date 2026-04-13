using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Abstractions;

public interface IErpSystemAdapter
{
    string SystemKey { get; }
    string DisplayName { get; }

    Task<ErpAdapterCallResult> PushOrderAsync(
        ErpOrder order,
        ErpConnection connection,
        CancellationToken cancellationToken = default);

    Task<ErpAdapterCallResult> SyncProductsAsync(
        IReadOnlyList<ErpProductSyncItem> products,
        bool includeStock,
        bool includePrice,
        ErpConnection connection,
        CancellationToken cancellationToken = default);
}
