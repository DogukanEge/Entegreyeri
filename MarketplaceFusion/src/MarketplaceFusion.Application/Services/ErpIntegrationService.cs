using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Services;

public sealed class ErpIntegrationService
{
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IErpConnectionRepository _connectionRepository;
    private readonly IMarketplaceApiProductRepository _apiProductRepository;
    private readonly IErpTransferLogRepository _transferLogRepository;
    private readonly IEnumerable<IErpSystemAdapter> _erpAdapters;

    public ErpIntegrationService(
        IWorkspaceUserRepository workspaceRepository,
        IErpConnectionRepository connectionRepository,
        IMarketplaceApiProductRepository apiProductRepository,
        IErpTransferLogRepository transferLogRepository,
        IEnumerable<IErpSystemAdapter> erpAdapters)
    {
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
        _apiProductRepository = apiProductRepository;
        _transferLogRepository = transferLogRepository;
        _erpAdapters = erpAdapters;
    }

    public async Task<ErpSyncRunResult> SyncProductsAsync(
        bool includeStock,
        bool includePrice,
        CancellationToken cancellationToken = default)
    {
        var operationType = includeStock && includePrice
            ? "ProductStockPriceSync"
            : includeStock
                ? "StockSync"
                : "PriceSync";

        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return new ErpSyncRunResult
            {
                OperationType = operationType,
                SystemsTargeted = 0,
                SuccessCount = 0,
                FailCount = 0,
                ProductCount = 0
            };
        }

        var connections = (await _connectionRepository.GetByWorkspaceAsync(user.Id, cancellationToken))
            .Where(x => x.IsConfigured)
            .ToList();

        var products = await BuildSyncItemsAsync(user.Id, cancellationToken);
        var adapterMap = _erpAdapters.ToDictionary(x => x.SystemKey, StringComparer.OrdinalIgnoreCase);

        int success = 0;
        int fail = 0;

        foreach (var connection in connections)
        {
            if (!adapterMap.TryGetValue(connection.SystemKey, out var adapter))
            {
                await _transferLogRepository.AddAsync(new ErpTransferLog
                {
                    WorkspaceUserId = user.Id,
                    SystemKey = connection.SystemKey,
                    OperationType = operationType,
                    Success = false,
                    Message = "Adapter bulunamadi."
                }, cancellationToken);

                fail++;
                continue;
            }

            ErpAdapterCallResult result;
            try
            {
                result = await adapter.SyncProductsAsync(products, includeStock, includePrice, connection, cancellationToken);
            }
            catch (Exception ex)
            {
                result = ErpAdapterCallResult.Fail($"Adapter exception: {ex.Message}");
            }

            await _transferLogRepository.AddAsync(new ErpTransferLog
            {
                WorkspaceUserId = user.Id,
                SystemKey = connection.SystemKey,
                OperationType = operationType,
                Success = result.Success,
                Message = result.Message
            }, cancellationToken);

            if (result.Success)
            {
                success++;
            }
            else
            {
                fail++;
            }
        }

        return new ErpSyncRunResult
        {
            OperationType = operationType,
            SystemsTargeted = connections.Count,
            SuccessCount = success,
            FailCount = fail,
            ProductCount = products.Count
        };
    }

    public async Task<List<ErpTransferLog>> GetActiveWorkspaceLogsAsync(int take = 200, CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return [];
        }

        return await _transferLogRepository.GetByWorkspaceAsync(user.Id, take, cancellationToken);
    }

    private async Task<List<ErpProductSyncItem>> BuildSyncItemsAsync(Guid workspaceUserId, CancellationToken cancellationToken)
    {
        var allMarketplaces = Enum
            .GetValues<Marketplace>()
            .Where(x => x != Marketplace.Unknown)
            .ToList();

        var items = new List<ErpProductSyncItem>();
        foreach (var marketplace in allMarketplaces)
        {
            var products = await _apiProductRepository.GetAsync(workspaceUserId, marketplace, cancellationToken);
            foreach (var product in products)
            {
                foreach (var variant in product.Variants)
                {
                    items.Add(new ErpProductSyncItem
                    {
                        CanonicalSku = variant.SellerSku ?? $"{marketplace}-{product.ExternalProductId}-{variant.VariantId}",
                        ProductName = product.Title,
                        VariantId = variant.VariantId,
                        Barcode = variant.Barcode,
                        Stock = variant.Stock,
                        Price = variant.Price
                    });
                }
            }
        }

        return items;
    }
}
