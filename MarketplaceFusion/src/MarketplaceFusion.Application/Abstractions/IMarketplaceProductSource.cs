using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface IMarketplaceProductSource
{
    Marketplace Marketplace { get; }
    Task<IReadOnlyList<MarketplaceProductSnapshot>> FetchProductsAsync(CancellationToken cancellationToken = default);
}
