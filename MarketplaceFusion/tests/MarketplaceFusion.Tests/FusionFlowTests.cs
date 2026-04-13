using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace MarketplaceFusion.Tests;

public class FusionFlowTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddMarketplaceFusionCore();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task CatalogSync_ShouldMergeSameProductFromDifferentMarketplaces()
    {
        await using var provider = BuildProvider();
        var sync = provider.GetRequiredService<CatalogBootstrapService>();
        var repo = provider.GetRequiredService<ICanonicalCatalogRepository>();

        var result = await sync.SyncAsync();
        var pool = await repo.GetAllAsync();

        Assert.Equal(3, pool.Count);
        Assert.Equal(3, result.Merged);

        var nova = pool.Single(p => p.ModelCode == "RUN-01");
        Assert.Equal(4, nova.Aliases.Count);
    }

    [Fact]
    public async Task OrderSync_ShouldPushResolvedLinesAndQueueUnknownLines()
    {
        await using var provider = BuildProvider();
        var catalogSync = provider.GetRequiredService<CatalogBootstrapService>();
        var orderSync = provider.GetRequiredService<OrderToErpSyncService>();
        var queue = provider.GetRequiredService<IUnresolvedQueueRepository>();
        var erp = provider.GetRequiredService<IErpGateway>();

        await catalogSync.SyncAsync();
        var result = await orderSync.SyncAsync();

        Assert.Equal(2, result.OrdersPushedToErp);
        Assert.Equal(2, result.LinesResolved);
        Assert.Equal(1, result.LinesQueuedForReview);

        var unresolved = await queue.GetAllAsync();
        Assert.Single(unresolved);

        var pushed = await erp.GetPushedOrdersAsync();
        Assert.Equal(2, pushed.Count);
    }

    [Fact]
    public void ProductMatcher_ShouldFindHighConfidenceMatchByBrandModelAndTitle()
    {
        var matcher = new ProductMatcher();
        var catalog = new[]
        {
            new MarketplaceFusion.Domain.Entities.CanonicalProduct
            {
                CanonicalSku = "ERP-001",
                DisplayName = "Nova Runner Ayakkabi Kirmizi M",
                Brand = "Nova",
                ModelCode = "RUN-01",
                PreferredBarcode = "TY-MASK-111"
            }
        };

        var incoming = new MarketplaceFusion.Domain.Entities.MarketplaceProductSnapshot
        {
            Marketplace = MarketplaceFusion.Domain.Enums.Marketplace.Hepsiburada,
            ExternalProductId = "HB-1",
            SellerSku = "A2-RUNNER-RED-M",
            Barcode = "HB-NEW-BARCODE",
            Title = "Nova Runner Spor Ayakkabi Kirmizi Medium",
            Brand = "Nova",
            ModelCode = "RUN-01",
            Price = 100,
            Stock = 5
        };

        var decision = matcher.MatchProduct(incoming, catalog);

        Assert.NotNull(decision.Product);
        Assert.True(decision.Confidence >= 0.55);
    }

    [Fact]
    public async Task ApiCatalogPull_ShouldRequireConnectionBeforePull()
    {
        await using var provider = BuildProvider();
        var apiCatalog = provider.GetRequiredService<MarketplaceApiCatalogService>();

        var result = await apiCatalog.PullForActiveUserAsync(Marketplace.Trendyol);

        Assert.True(result.ConnectionMissing);
        Assert.Equal(0, result.ProductCount);
    }

    [Fact]
    public async Task ApiCatalogPull_AndVariantUpdate_ShouldWorkForActiveWorkspace()
    {
        await using var provider = BuildProvider();
        var connectionService = provider.GetRequiredService<MarketplaceConnectionService>();
        var apiCatalog = provider.GetRequiredService<MarketplaceApiCatalogService>();

        var saved = await connectionService.SaveActiveConnectionAsync(
            Marketplace.Trendyol,
            new MarketplaceConnectionInput
            {
                ApiKey = "k",
                ApiSecret = "s",
                SellerCode = "seller-1",
                StoreName = "Demo"
            });

        Assert.True(saved);

        var pullResult = await apiCatalog.PullForActiveUserAsync(Marketplace.Trendyol);
        Assert.False(pullResult.ConnectionMissing);
        Assert.Equal(2, pullResult.ProductCount);
        Assert.Equal(3, pullResult.VariantCount);

        var (_, products) = await apiCatalog.GetForActiveUserAsync(Marketplace.Trendyol);
        var firstProduct = products.First(x => x.ExternalProductId == "TY-1001");
        var firstVariant = firstProduct.Variants.First(x => x.VariantId == "TY-VAR-1001-RED-M");

        var updated = await apiCatalog.UpdateVariantForActiveUserAsync(
            Marketplace.Trendyol,
            new VariantUpdateInput
            {
                ExternalProductId = "TY-1001",
                VariantId = "TY-VAR-1001-RED-M",
                Barcode = "NEW-BARCODE",
                Stock = firstVariant.Stock + 5,
                Price = firstVariant.Price + 100
            });

        Assert.True(updated);

        var (_, refreshed) = await apiCatalog.GetForActiveUserAsync(Marketplace.Trendyol);
        var refreshedVariant = refreshed
            .First(x => x.ExternalProductId == "TY-1001")
            .Variants.First(x => x.VariantId == "TY-VAR-1001-RED-M");

        Assert.Equal("NEW-BARCODE", refreshedVariant.Barcode);
        Assert.Equal(firstVariant.Stock + 5, refreshedVariant.Stock);
    }
}
