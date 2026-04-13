using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Sources;

public sealed class FakeHepsiburadaProductSource : IMarketplaceProductSource
{
    public Marketplace Marketplace => Marketplace.Hepsiburada;

    public Task<IReadOnlyList<MarketplaceProductSnapshot>> FetchProductsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MarketplaceProductSnapshot> data =
        [
            new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Hepsiburada,
                ExternalProductId = "HB-891-V1",
                ParentExternalProductId = "HB-891",
                VariantId = "HB-VAR-891-RED-M",
                SellerSku = "A2-RUNNER-RED-M",
                Barcode = "HB-MASK-888",
                Title = "Nova Runner Spor Ayakkabi Kirmizi Medium",
                CategoryName = "Spor Ayakkabi",
                Brand = "Nova",
                ModelCode = "RUN-01",
                Color = "Kirmizi",
                Size = "M",
                Price = 1275,
                Stock = 6
            },
            new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Hepsiburada,
                ExternalProductId = "HB-891-V2",
                ParentExternalProductId = "HB-891",
                VariantId = "HB-VAR-891-RED-L",
                SellerSku = "A2-RUNNER-RED-L",
                Barcode = "HB-MASK-889",
                Title = "Nova Runner Spor Ayakkabi Kirmizi Large",
                CategoryName = "Spor Ayakkabi",
                Brand = "Nova",
                ModelCode = "RUN-01",
                Color = "Kirmizi",
                Size = "L",
                Price = 1285,
                Stock = 4
            },
            new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Hepsiburada,
                ExternalProductId = "HB-777-V1",
                ParentExternalProductId = "HB-777",
                VariantId = "HB-VAR-777-WHITE-41",
                SellerSku = "DELTA-WHITE-41",
                Barcode = "HB-MASK-333",
                Title = "Delta Daily Sneaker Beyaz 41",
                CategoryName = "Sneaker",
                Brand = "Delta",
                ModelCode = "DAY-41",
                Color = "Beyaz",
                Size = "41",
                Price = 799,
                Stock = 20
            }
        ];

        return Task.FromResult(data);
    }
}
