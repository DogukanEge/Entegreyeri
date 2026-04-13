using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;

namespace MarketplaceFusion.Application.Services;

public sealed class OrderToErpSyncService
{
    private readonly IEnumerable<IMarketplaceOrderSource> _sources;
    private readonly ICanonicalCatalogRepository _catalogRepository;
    private readonly IProductMatcher _matcher;
    private readonly IUnresolvedQueueRepository _unresolvedQueue;
    private readonly IErpGateway _erpGateway;

    public OrderToErpSyncService(
        IEnumerable<IMarketplaceOrderSource> sources,
        ICanonicalCatalogRepository catalogRepository,
        IProductMatcher matcher,
        IUnresolvedQueueRepository unresolvedQueue,
        IErpGateway erpGateway)
    {
        _sources = sources;
        _catalogRepository = catalogRepository;
        _matcher = matcher;
        _unresolvedQueue = unresolvedQueue;
        _erpGateway = erpGateway;
    }

    public async Task<OrderSyncResult> SyncAsync(CancellationToken cancellationToken = default)
    {
        var result = new OrderSyncResult();
        var catalog = await _catalogRepository.GetAllAsync(cancellationToken);

        foreach (var source in _sources)
        {
            var orders = await source.FetchOrdersAsync(cancellationToken);
            foreach (var order in orders)
            {
                var erpLines = new List<ErpOrderLine>();
                foreach (var line in order.Lines)
                {
                    var decision = _matcher.MatchOrderLine(line, catalog);
                    if (decision.Product is null || decision.RequiresManualReview)
                    {
                        await _unresolvedQueue.EnqueueAsync(new UnresolvedOrderLine
                        {
                            OrderNumber = order.OrderNumber,
                            ExternalLineId = line.ExternalLineId,
                            ProductTitle = line.ProductTitle,
                            Barcode = line.Barcode,
                            SellerSku = line.SellerSku,
                            Reason = decision.Reason
                        }, cancellationToken);

                        result.LinesQueuedForReview++;
                        continue;
                    }

                    erpLines.Add(new ErpOrderLine
                    {
                        CanonicalProductId = decision.Product.Id,
                        CanonicalSku = decision.Product.CanonicalSku,
                        Description = decision.Product.DisplayName,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice
                    });
                    result.LinesResolved++;
                }

                if (erpLines.Count == 0)
                {
                    continue;
                }

                await _erpGateway.PushOrderAsync(new ErpOrder
                {
                    ExternalOrderNumber = order.OrderNumber,
                    OrderedAtUtc = order.OrderedAtUtc,
                    CustomerFullName = order.CustomerFullName,
                    Lines = erpLines
                }, cancellationToken);

                result.OrdersPushedToErp++;
            }
        }

        return result;
    }
}
