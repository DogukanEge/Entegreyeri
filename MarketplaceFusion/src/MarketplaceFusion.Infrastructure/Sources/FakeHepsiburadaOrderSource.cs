using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Sources;

public sealed class FakeHepsiburadaOrderSource : IMarketplaceOrderSource
{
    public Marketplace Marketplace => Marketplace.Hepsiburada;

    public Task<IReadOnlyList<MarketplaceOrder>> FetchOrdersAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MarketplaceOrder> data =
        [
            new MarketplaceOrder
            {
                Marketplace = Marketplace.Hepsiburada,
                OrderNumber = "HB-ORD-042",
                OrderedAtUtc = DateTime.UtcNow.AddMinutes(-45),
                CustomerFullName = "Zeynep Demir",
                Lines =
                [
                    new MarketplaceOrderLine
                    {
                        ExternalLineId = "X1",
                        SellerSku = "A2-RUNNER-RED-M",
                        Barcode = "HB-MASK-888",
                        ProductTitle = "Nova Runner Spor Ayakkabi Kirmizi Medium",
                        Brand = "Nova",
                        ModelCode = "RUN-01",
                        Quantity = 2,
                        UnitPrice = 1275
                    },
                    new MarketplaceOrderLine
                    {
                        ExternalLineId = "X2",
                        SellerSku = "UNKNOWN-ERPLESS-ITEM",
                        Barcode = null,
                        ProductTitle = "Markasiz Canta Siyah",
                        Brand = "Unknown",
                        ModelCode = null,
                        Quantity = 1,
                        UnitPrice = 300
                    }
                ]
            }
        ];

        return Task.FromResult(data);
    }
}
