using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Services;

public sealed class MarketplaceApiCatalogService
{
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IMarketplaceConnectionRepository _connectionRepository;
    private readonly IMarketplaceApiProductRepository _apiProductRepository;
    private readonly IEnumerable<IMarketplaceProductSource> _productSources;

    public MarketplaceApiCatalogService(
        IWorkspaceUserRepository workspaceRepository,
        IMarketplaceConnectionRepository connectionRepository,
        IMarketplaceApiProductRepository apiProductRepository,
        IEnumerable<IMarketplaceProductSource> productSources)
    {
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
        _apiProductRepository = apiProductRepository;
        _productSources = productSources;
    }

    public async Task<ApiCatalogPullResult> PullForActiveUserAsync(
        Marketplace marketplace,
        CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return new ApiCatalogPullResult
            {
                Marketplace = marketplace,
                ConnectionMissing = true,
                ProductCount = 0,
                VariantCount = 0
            };
        }

        var connection = await _connectionRepository.GetAsync(user.Id, marketplace, cancellationToken);
        if (connection is null || !connection.IsConfigured)
        {
            return new ApiCatalogPullResult
            {
                Marketplace = marketplace,
                ConnectionMissing = true,
                ProductCount = 0,
                VariantCount = 0
            };
        }

        var source = _productSources.FirstOrDefault(x => x.Marketplace == marketplace);
        if (source is null)
        {
            return new ApiCatalogPullResult
            {
                Marketplace = marketplace,
                ConnectionMissing = false,
                ProductCount = 0,
                VariantCount = 0
            };
        }

        var snapshots = await source.FetchProductsAsync(cancellationToken);
        var grouped = snapshots
            .GroupBy(x => string.IsNullOrWhiteSpace(x.ParentExternalProductId) ? x.ExternalProductId : x.ParentExternalProductId!)
            .ToList();

        var products = new List<MarketplaceApiProduct>();
        foreach (var group in grouped)
        {
            var first = group.First();
            var product = new MarketplaceApiProduct
            {
                WorkspaceUserId = user.Id,
                Marketplace = marketplace,
                ExternalProductId = group.Key,
                Title = first.Title,
                CategoryName = first.CategoryName,
                Brand = first.Brand,
                ModelCode = first.ModelCode,
                LastPulledAtUtc = DateTime.UtcNow
            };

            foreach (var item in group)
            {
                product.Variants.Add(new MarketplaceApiVariant
                {
                    VariantId = string.IsNullOrWhiteSpace(item.VariantId) ? item.ExternalProductId : item.VariantId!,
                    ExternalProductId = item.ExternalProductId,
                    SellerSku = item.SellerSku,
                    Barcode = item.Barcode,
                    Color = item.Color,
                    Size = item.Size,
                    Stock = item.Stock,
                    Price = item.Price
                });
            }

            products.Add(product);
        }

        await _apiProductRepository.ReplaceAsync(user.Id, marketplace, products, cancellationToken);

        return new ApiCatalogPullResult
        {
            Marketplace = marketplace,
            ConnectionMissing = false,
            ProductCount = products.Count,
            VariantCount = products.Sum(x => x.Variants.Count)
        };
    }

    public async Task<(WorkspaceUser? User, List<MarketplaceApiProduct> Products)> GetForActiveUserAsync(
        Marketplace marketplace,
        CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return (null, []);
        }

        var products = await _apiProductRepository.GetAsync(user.Id, marketplace, cancellationToken);
        return (user, products.OrderBy(x => x.CategoryName).ThenBy(x => x.Title).ToList());
    }

    public async Task<bool> UpdateVariantForActiveUserAsync(
        Marketplace marketplace,
        VariantUpdateInput input,
        CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return false;
        }

        return await _apiProductRepository.UpdateVariantAsync(
            user.Id,
            marketplace,
            input.ExternalProductId,
            input.VariantId,
            input.Barcode,
            input.Stock,
            input.Price,
            cancellationToken);
    }
}
