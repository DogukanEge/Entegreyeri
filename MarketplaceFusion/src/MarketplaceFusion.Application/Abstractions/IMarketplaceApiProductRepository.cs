using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface IMarketplaceApiProductRepository
{
    Task<List<MarketplaceApiProduct>> GetAsync(Guid workspaceUserId, Marketplace marketplace, CancellationToken cancellationToken = default);

    Task ReplaceAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        IReadOnlyCollection<MarketplaceApiProduct> products,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateVariantAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        string externalProductId,
        string variantId,
        string? barcode,
        int stock,
        decimal price,
        CancellationToken cancellationToken = default);
}
