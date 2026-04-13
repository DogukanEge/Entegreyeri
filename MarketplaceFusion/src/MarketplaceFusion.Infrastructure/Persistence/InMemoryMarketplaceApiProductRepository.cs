using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryMarketplaceApiProductRepository : IMarketplaceApiProductRepository
{
    private readonly Dictionary<string, List<MarketplaceApiProduct>> _storage = new();
    private readonly object _sync = new();

    public Task<List<MarketplaceApiProduct>> GetAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var key = GetKey(workspaceUserId, marketplace);
            if (!_storage.TryGetValue(key, out var products))
            {
                return Task.FromResult<List<MarketplaceApiProduct>>([]);
            }

            return Task.FromResult(products.Select(CloneProduct).ToList());
        }
    }

    public Task ReplaceAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        IReadOnlyCollection<MarketplaceApiProduct> products,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var key = GetKey(workspaceUserId, marketplace);
            _storage[key] = products.Select(CloneProduct).ToList();
        }

        return Task.CompletedTask;
    }

    public Task<bool> UpdateVariantAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        string externalProductId,
        string variantId,
        string? barcode,
        int stock,
        decimal price,
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var key = GetKey(workspaceUserId, marketplace);
            if (!_storage.TryGetValue(key, out var products))
            {
                return Task.FromResult(false);
            }

            var product = products.FirstOrDefault(x =>
                string.Equals(x.ExternalProductId, externalProductId, StringComparison.OrdinalIgnoreCase));

            if (product is null)
            {
                return Task.FromResult(false);
            }

            var variant = product.Variants.FirstOrDefault(x =>
                string.Equals(x.VariantId, variantId, StringComparison.OrdinalIgnoreCase));

            if (variant is null)
            {
                return Task.FromResult(false);
            }

            variant.Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();
            variant.Stock = stock;
            variant.Price = price;
            product.LastPulledAtUtc = DateTime.UtcNow;

            return Task.FromResult(true);
        }
    }

    private static string GetKey(Guid workspaceUserId, Marketplace marketplace) => $"{workspaceUserId:N}:{marketplace}";

    private static MarketplaceApiProduct CloneProduct(MarketplaceApiProduct source)
    {
        var cloned = new MarketplaceApiProduct
        {
            WorkspaceUserId = source.WorkspaceUserId,
            Marketplace = source.Marketplace,
            ExternalProductId = source.ExternalProductId,
            Title = source.Title,
            CategoryName = source.CategoryName,
            Brand = source.Brand,
            ModelCode = source.ModelCode,
            LastPulledAtUtc = source.LastPulledAtUtc
        };

        foreach (var variant in source.Variants)
        {
            cloned.Variants.Add(new MarketplaceApiVariant
            {
                VariantId = variant.VariantId,
                ExternalProductId = variant.ExternalProductId,
                SellerSku = variant.SellerSku,
                Barcode = variant.Barcode,
                Color = variant.Color,
                Size = variant.Size,
                Stock = variant.Stock,
                Price = variant.Price
            });
        }

        return cloned;
    }
}
