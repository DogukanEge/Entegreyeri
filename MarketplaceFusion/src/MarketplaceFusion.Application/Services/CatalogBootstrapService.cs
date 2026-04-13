using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Services;

public sealed class CatalogBootstrapService
{
    private readonly IEnumerable<IMarketplaceProductSource> _sources;
    private readonly ICanonicalCatalogRepository _catalogRepository;
    private readonly IProductMatcher _matcher;

    public CatalogBootstrapService(
        IEnumerable<IMarketplaceProductSource> sources,
        ICanonicalCatalogRepository catalogRepository,
        IProductMatcher matcher)
    {
        _sources = sources;
        _catalogRepository = catalogRepository;
        _matcher = matcher;
    }

    public async Task<CatalogSyncResult> SyncAsync(CancellationToken cancellationToken = default)
    {
        var result = new CatalogSyncResult();
        var catalog = await _catalogRepository.GetAllAsync(cancellationToken);

        foreach (var source in _sources)
        {
            var snapshots = await source.FetchProductsAsync(cancellationToken);
            foreach (var snapshot in snapshots)
            {
                var existing = await _catalogRepository.FindByAliasAsync(snapshot.Marketplace, snapshot.ExternalProductId, cancellationToken);
                if (existing is not null)
                {
                    continue;
                }

                var decision = _matcher.MatchProduct(snapshot, catalog);
                if (decision.Product is null || decision.RequiresManualReview)
                {
                    var created = CreateCanonicalFromSnapshot(snapshot);
                    created.Aliases.Add(ToAlias(snapshot));
                    await _catalogRepository.AddAsync(created, cancellationToken);
                    catalog.Add(created);
                    result.Created++;
                    result.ManualReviewRequired++;
                    continue;
                }

                decision.Product.Aliases.Add(ToAlias(snapshot));
                if (string.IsNullOrWhiteSpace(decision.Product.PreferredBarcode) && !string.IsNullOrWhiteSpace(snapshot.Barcode))
                {
                    decision.Product.PreferredBarcode = snapshot.Barcode;
                }

                await _catalogRepository.UpdateAsync(decision.Product, cancellationToken);
                result.Merged++;
            }
        }

        return result;
    }

    private static CanonicalProduct CreateCanonicalFromSnapshot(MarketplaceProductSnapshot snapshot)
    {
        var canonicalSku = !string.IsNullOrWhiteSpace(snapshot.SellerSku)
            ? snapshot.SellerSku!
            : $"AUTO-{snapshot.Marketplace}-{snapshot.ExternalProductId}";

        return new CanonicalProduct
        {
            CanonicalSku = canonicalSku,
            DisplayName = snapshot.Title,
            Brand = snapshot.Brand,
            ModelCode = snapshot.ModelCode,
            PreferredBarcode = snapshot.Barcode
        };
    }

    private static ProductAlias ToAlias(MarketplaceProductSnapshot snapshot)
    {
        return new ProductAlias
        {
            Marketplace = snapshot.Marketplace,
            ExternalProductId = snapshot.ExternalProductId,
            ParentExternalProductId = snapshot.ParentExternalProductId,
            VariantId = snapshot.VariantId,
            SellerSku = snapshot.SellerSku,
            Barcode = snapshot.Barcode,
            CategoryName = snapshot.CategoryName,
            RawTitle = snapshot.Title
        };
    }
}
