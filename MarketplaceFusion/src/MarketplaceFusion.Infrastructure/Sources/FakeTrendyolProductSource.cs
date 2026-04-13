using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Sources;

public sealed class FakeTrendyolProductSource : IMarketplaceProductSource
{
    public Marketplace Marketplace => Marketplace.Trendyol;

    public Task<IReadOnlyList<MarketplaceProductSnapshot>> FetchProductsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MarketplaceProductSnapshot> data =
        [
            new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Trendyol,
                ExternalProductId = "TY-1001-V1",
                ParentExternalProductId = "TY-1001",
                VariantId = "TY-VAR-1001-RED-M",
                SellerSku = "A1-RED-M",
                Barcode = "TY-MASK-111",
                Title = "Nova Runner Ayakkabi Kirmizi M",
                CategoryName = "Spor Ayakkabi",
                Brand = "Nova",
                ModelCode = "RUN-01",
                Color = "Kirmizi",
                Size = "M",
                Price = 1299,
                Stock = 9
            },
            new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Trendyol,
                ExternalProductId = "TY-1001-V2",
                ParentExternalProductId = "TY-1001",
                VariantId = "TY-VAR-1001-RED-L",
                SellerSku = "A1-RED-L",
                Barcode = "TY-MASK-112",
                Title = "Nova Runner Ayakkabi Kirmizi L",
                CategoryName = "Spor Ayakkabi",
                Brand = "Nova",
                ModelCode = "RUN-01",
                Color = "Kirmizi",
                Size = "L",
                Price = 1319,
                Stock = 7
            },
            new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Trendyol,
                ExternalProductId = "TY-2002-V1",
                ParentExternalProductId = "TY-2002",
                VariantId = "TY-VAR-2002-BLUE-42",
                SellerSku = "BETA-BLUE-42",
                Barcode = "TY-MASK-222",
                Title = "Beta Street Sneaker Mavi 42",
                CategoryName = "Sneaker",
                Brand = "Beta",
                ModelCode = "STR-42",
                Color = "Mavi",
                Size = "42",
                Price = 899,
                Stock = 12
            }
        ];

        return Task.FromResult(data);
    }
}
