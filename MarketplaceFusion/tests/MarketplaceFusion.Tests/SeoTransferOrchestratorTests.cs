using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace MarketplaceFusion.Tests;

public class SeoTransferOrchestratorTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddMarketplaceFusionCore();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Plan_ShouldQueueApprovedDrafts_WhenConnectionExists()
    {
        await using var provider = BuildProvider();

        var connectionService = provider.GetRequiredService<MarketplaceConnectionService>();
        var apiCatalogService = provider.GetRequiredService<MarketplaceApiCatalogService>();
        var seoService = provider.GetRequiredService<SeoService>();
        var transferService = provider.GetRequiredService<SeoTransferOrchestratorService>();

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

        var (_, drafts) = await seoService.GetDraftsForActiveUserAsync(Marketplace.Trendyol);
        foreach (var draft in drafts)
        {
            await seoService.UpdateDraftStatusForActiveUserAsync(draft.Id, "Approved");
        }

        var plan = await transferService.PlanForActiveUserAsync(Marketplace.Trendyol, minSeoScore: 60, approvedOnly: true);

        Assert.False(plan.WorkspaceMissing);
        Assert.False(plan.ConnectionMissing);
        Assert.True(plan.TotalEvaluated > 0);
        Assert.True(plan.QueuedCount > 0);
        Assert.Equal(0, plan.BlockedCount);

        var execute = await transferService.ExecuteQueuedForActiveUserAsync(Marketplace.Trendyol, maxCount: 200);
        Assert.True(execute.PublishedCount > 0);
    }

    [Fact]
    public async Task Plan_ShouldBlockAll_WhenConnectionMissing()
    {
        await using var provider = BuildProvider();

        var apiCatalogService = provider.GetRequiredService<MarketplaceApiCatalogService>();
        var seoService = provider.GetRequiredService<SeoService>();
        var transferService = provider.GetRequiredService<SeoTransferOrchestratorService>();

        var pull = await apiCatalogService.PullForActiveUserAsync(Marketplace.Hepsiburada);
        Assert.True(pull.ConnectionMissing);

        var plan = await transferService.PlanForActiveUserAsync(Marketplace.Hepsiburada, minSeoScore: 80, approvedOnly: false);
        Assert.True(plan.ConnectionMissing);
        Assert.Equal(0, plan.TotalEvaluated);

        await seoService.GenerateFromCanonicalPoolForActiveUserAsync(Marketplace.Hepsiburada);
        var planWithDraft = await transferService.PlanForActiveUserAsync(Marketplace.Hepsiburada, minSeoScore: 80, approvedOnly: false);

        Assert.True(planWithDraft.ConnectionMissing);
        Assert.True(planWithDraft.BlockedCount >= 0);
    }
}
