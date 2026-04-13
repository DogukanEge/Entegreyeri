using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface IMarketplaceOrderSource
{
    Marketplace Marketplace { get; }
    Task<IReadOnlyList<MarketplaceOrder>> FetchOrdersAsync(CancellationToken cancellationToken = default);
}
