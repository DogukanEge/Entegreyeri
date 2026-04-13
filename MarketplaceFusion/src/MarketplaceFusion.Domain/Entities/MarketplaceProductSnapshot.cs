using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class MarketplaceProductSnapshot
{
    public required Marketplace Marketplace { get; init; }
    public required string ExternalProductId { get; init; }
    public string? ParentExternalProductId { get; init; }
    public string? VariantId { get; init; }
    public string? SellerSku { get; init; }
    public string? Barcode { get; init; }
    public required string Title { get; init; }
    public string? CategoryName { get; init; }
    public string? Brand { get; init; }
    public string? ModelCode { get; init; }
    public string? Color { get; init; }
    public string? Size { get; init; }
    public decimal Price { get; init; }
    public int Stock { get; init; }
}
