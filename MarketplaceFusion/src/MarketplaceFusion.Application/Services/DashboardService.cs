using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Services;

public sealed class DashboardService
{
    private readonly ICanonicalCatalogRepository _catalogRepository;
    private readonly IUnresolvedQueueRepository _unresolvedQueueRepository;
    private readonly IErpGateway _erpGateway;
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IMarketplaceConnectionRepository _connectionRepository;
    private readonly IMarketplaceApiProductRepository _apiProductRepository;

    public DashboardService(
        ICanonicalCatalogRepository catalogRepository,
        IUnresolvedQueueRepository unresolvedQueueRepository,
        IErpGateway erpGateway,
        IWorkspaceUserRepository workspaceRepository,
        IMarketplaceConnectionRepository connectionRepository,
        IMarketplaceApiProductRepository apiProductRepository)
    {
        _catalogRepository = catalogRepository;
        _unresolvedQueueRepository = unresolvedQueueRepository;
        _erpGateway = erpGateway;
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
        _apiProductRepository = apiProductRepository;
    }

    public async Task<DashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var pool = await _catalogRepository.GetAllAsync(cancellationToken);
        var unresolved = await _unresolvedQueueRepository.GetAllAsync(cancellationToken);
        var pushed = await _erpGateway.GetPushedOrdersAsync(cancellationToken);
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);

        var trendyolConnected = false;
        var hepsiburadaConnected = false;
        var trendyolApiCount = 0;
        var hepsiburadaApiCount = 0;

        if (activeUser is not null)
        {
            var connections = await _connectionRepository.GetByWorkspaceAsync(activeUser.Id, cancellationToken);
            trendyolConnected = connections.Any(x => x.Marketplace == Marketplace.Trendyol && x.IsConfigured);
            hepsiburadaConnected = connections.Any(x => x.Marketplace == Marketplace.Hepsiburada && x.IsConfigured);

            trendyolApiCount = (await _apiProductRepository.GetAsync(activeUser.Id, Marketplace.Trendyol, cancellationToken)).Count;
            hepsiburadaApiCount = (await _apiProductRepository.GetAsync(activeUser.Id, Marketplace.Hepsiburada, cancellationToken)).Count;
        }

        return new DashboardSnapshot
        {
            ActiveWorkspaceName = activeUser?.DisplayName ?? "Workspace yok",
            TrendyolConnected = trendyolConnected,
            HepsiburadaConnected = hepsiburadaConnected,
            TrendyolApiProductCount = trendyolApiCount,
            HepsiburadaApiProductCount = hepsiburadaApiCount,
            CanonicalProductCount = pool.Count,
            AliasCount = pool.Sum(p => p.Aliases.Count),
            UnresolvedLineCount = unresolved.Count,
            PushedErpOrderCount = pushed.Count,
            LatestPool = pool.OrderByDescending(p => p.Aliases.Count).Take(20).ToList()
        };
    }
}
