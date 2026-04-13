using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class ProductAlias
{
    public required Marketplace Marketplace { get; init; }
    public required string ExternalProductId { get; init; }
    public string? ParentExternalProductId { get; init; }
    public string? VariantId { get; init; }
    public string? SellerSku { get; init; }
    public string? Barcode { get; init; }
    public string? CategoryName { get; init; }
    public string? RawTitle { get; init; }
}
