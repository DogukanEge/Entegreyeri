using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Sources;

public sealed class FakeTrendyolOrderSource : IMarketplaceOrderSource
{
    public Marketplace Marketplace => Marketplace.Trendyol;

    public Task<IReadOnlyList<MarketplaceOrder>> FetchOrdersAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MarketplaceOrder> data =
        [
            new MarketplaceOrder
            {
                Marketplace = Marketplace.Trendyol,
                OrderNumber = "TY-ORD-001",
                OrderedAtUtc = DateTime.UtcNow.AddMinutes(-90),
                CustomerFullName = "Ahmet Yilmaz",
                Lines =
                [
                    new MarketplaceOrderLine
                    {
                        ExternalLineId = "L1",
                        SellerSku = "A1-RED-M",
                        Barcode = "TY-MASK-111",
                        ProductTitle = "Nova Runner Ayakkabi Kirmizi M",
                        Brand = "Nova",
                        ModelCode = "RUN-01",
                        Quantity = 1,
                        UnitPrice = 1299
                    }
                ]
            }
        ];

        return Task.FromResult(data);
    }
}
