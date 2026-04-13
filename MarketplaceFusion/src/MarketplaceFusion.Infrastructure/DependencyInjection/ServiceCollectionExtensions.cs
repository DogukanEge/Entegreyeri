using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Infrastructure.ErpAdapters;
using MarketplaceFusion.Infrastructure.Gateways;
using MarketplaceFusion.Infrastructure.Persistence;
using MarketplaceFusion.Infrastructure.Persistence.Sql;
using MarketplaceFusion.Infrastructure.Sources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MarketplaceFusion.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMarketplaceFusionCore(this IServiceCollection services)
    {
        services.AddSingleton<ICanonicalCatalogRepository, InMemoryCanonicalCatalogRepository>();
        services.AddSingleton<IUnresolvedQueueRepository, InMemoryUnresolvedQueueRepository>();
        services.AddSingleton<IWorkspaceUserRepository, InMemoryWorkspaceUserRepository>();
        services.AddSingleton<IMarketplaceConnectionRepository, InMemoryMarketplaceConnectionRepository>();
        services.AddSingleton<IMarketplaceApiProductRepository, InMemoryMarketplaceApiProductRepository>();
        services.AddSingleton<IErpConnectionRepository, InMemoryErpConnectionRepository>();
        services.AddSingleton<IErpTransferLogRepository, InMemoryErpTransferLogRepository>();
        services.AddSingleton<ISeoDraftRepository, InMemorySeoDraftRepository>();
        services.AddSingleton<ISeoRankObservationRepository, InMemorySeoRankObservationRepository>();
        services.AddSingleton<ISeoTransferTaskRepository, InMemorySeoTransferTaskRepository>();
        services.AddSingleton<IErpGateway, InMemoryErpGateway>();

        services.AddSingleton<IMarketplaceProductSource, FakeTrendyolProductSource>();
        services.AddSingleton<IMarketplaceProductSource, FakeHepsiburadaProductSource>();

        services.AddSingleton<IMarketplaceOrderSource, FakeTrendyolOrderSource>();
        services.AddSingleton<IMarketplaceOrderSource, FakeHepsiburadaOrderSource>();
        services.AddSingleton<IErpSystemAdapter, FakeLogoErpAdapter>();
        services.AddSingleton<IErpSystemAdapter, FakeMikroErpAdapter>();
        services.AddSingleton<IErpSystemAdapter, FakeKorgunErpAdapter>();
        services.AddSingleton<IErpSystemAdapter, FakeParasutErpAdapter>();

        RegisterCoreServices(services, ServiceLifetime.Singleton);

        return services;
    }

    public static IServiceCollection AddMarketplaceFusionSqlServerCore(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MarketplaceFusionSqlServer");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'MarketplaceFusionSqlServer' bulunamadi.");
        }

        services.AddDbContext<MarketplaceFusionDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICanonicalCatalogRepository, EfCanonicalCatalogRepository>();
        services.AddScoped<IUnresolvedQueueRepository, EfUnresolvedQueueRepository>();
        services.AddScoped<IWorkspaceUserRepository, EfWorkspaceUserRepository>();
        services.AddScoped<IMarketplaceConnectionRepository, EfMarketplaceConnectionRepository>();
        services.AddScoped<IMarketplaceApiProductRepository, EfMarketplaceApiProductRepository>();
        services.AddScoped<IErpConnectionRepository, EfErpConnectionRepository>();
        services.AddScoped<IErpTransferLogRepository, EfErpTransferLogRepository>();
        services.AddScoped<ISeoDraftRepository, EfSeoDraftRepository>();
        services.AddScoped<ISeoRankObservationRepository, EfSeoRankObservationRepository>();
        services.AddScoped<ISeoTransferTaskRepository, EfSeoTransferTaskRepository>();
        services.AddScoped<IErpGateway, EfErpGateway>();
        services.AddScoped<IAuthUserRepository, EfAuthUserRepository>();
        services.AddScoped<SqlDatabaseInitializer>();

        services.AddScoped<IMarketplaceProductSource, TrendyolApiProductSource>();
        services.AddScoped<IMarketplaceProductSource, FakeHepsiburadaProductSource>();

        services.AddScoped<IMarketplaceOrderSource, FakeTrendyolOrderSource>();
        services.AddScoped<IMarketplaceOrderSource, FakeHepsiburadaOrderSource>();
        services.AddScoped<IErpSystemAdapter, FakeLogoErpAdapter>();
        services.AddScoped<IErpSystemAdapter, FakeMikroErpAdapter>();
        services.AddScoped<IErpSystemAdapter, FakeKorgunErpAdapter>();
        services.AddScoped<IErpSystemAdapter, FakeParasutErpAdapter>();

        RegisterCoreServices(services, ServiceLifetime.Scoped);
        services.AddScoped<AuthService>();

        return services;
    }

    private static void RegisterCoreServices(IServiceCollection services, ServiceLifetime lifetime)
    {
        Add(services, typeof(IProductMatcher), typeof(ProductMatcher), lifetime);
        Add(services, typeof(CatalogBootstrapService), typeof(CatalogBootstrapService), lifetime);
        Add(services, typeof(OrderToErpSyncService), typeof(OrderToErpSyncService), lifetime);
        Add(services, typeof(DashboardService), typeof(DashboardService), lifetime);
        Add(services, typeof(WorkspaceService), typeof(WorkspaceService), lifetime);
        Add(services, typeof(MarketplaceConnectionService), typeof(MarketplaceConnectionService), lifetime);
        Add(services, typeof(MarketplaceApiCatalogService), typeof(MarketplaceApiCatalogService), lifetime);
        Add(services, typeof(SeoService), typeof(SeoService), lifetime);
        Add(services, typeof(SeoAnalyticsService), typeof(SeoAnalyticsService), lifetime);
        Add(services, typeof(SeoTransferOrchestratorService), typeof(SeoTransferOrchestratorService), lifetime);
        Add(services, typeof(ErpConnectionService), typeof(ErpConnectionService), lifetime);
        Add(services, typeof(ErpIntegrationService), typeof(ErpIntegrationService), lifetime);
    }

    private static void Add(IServiceCollection services, Type serviceType, Type implementationType, ServiceLifetime lifetime)
    {
        services.Add(new ServiceDescriptor(serviceType, implementationType, lifetime));
        if (serviceType != implementationType)
        {
            services.Add(new ServiceDescriptor(implementationType, implementationType, lifetime));
        }
    }
}
