using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace MarketplaceFusion.Tests;

public class SeoAnalyticsTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddMarketplaceFusionCore();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task SeoAnalytics_ShouldProduceRecommendations_WhenRankAndReadyRateAreWeak()
    {
        await using var provider = BuildProvider();
        var connectionService = provider.GetRequiredService<MarketplaceConnectionService>();
        var apiCatalogService = provider.GetRequiredService<MarketplaceApiCatalogService>();
        var seoService = provider.GetRequiredService<SeoService>();
        var analyticsService = provider.GetRequiredService<SeoAnalyticsService>();

        await connectionService.SaveActiveConnectionAsync(
            Marketplace.Trendyol,
            new MarketplaceConnectionInput
            {
                ApiKey = "key",
                ApiSecret = "secret",
                SellerCode = "seller",
                StoreName = "demo"
            });

        await apiCatalogService.PullForActiveUserAsync(Marketplace.Trendyol);
        await seoService.GenerateFromMarketplacePoolForActiveUserAsync(Marketplace.Trendyol, Marketplace.Trendyol);

        var added = await analyticsService.AddObservationForActiveUserAsync(new SeoRankObservationInput
        {
            Marketplace = Marketplace.Trendyol,
            Keyword = "nova runner ayakkabi",
            ObservedRank = 45,
            Impressions = 1000,
            Clicks = 10,
            Orders = 0,
            Revenue = 0,
            AdSpend = 120
        });

        Assert.True(added);

        var snapshot = await analyticsService.GetSnapshotForActiveUserAsync(30);

        Assert.True(snapshot.TotalDraftCount > 0);
        Assert.Equal(1, snapshot.TotalObservationCount);
        Assert.Contains(snapshot.Recommendations, x => x.Title.Contains("Ortalama sira", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task SeoAnalytics_ShouldRejectInvalidObservation()
    {
        await using var provider = BuildProvider();
        var analyticsService = provider.GetRequiredService<SeoAnalyticsService>();

        var added = await analyticsService.AddObservationForActiveUserAsync(new SeoRankObservationInput
        {
            Marketplace = Marketplace.Hepsiburada,
            Keyword = "delta sneaker",
            ObservedRank = 0,
            Impressions = 100,
            Clicks = 5,
            Orders = 1,
            Revenue = 500,
            AdSpend = 100
        });

        Assert.False(added);
    }
}
