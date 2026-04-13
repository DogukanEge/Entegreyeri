using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class MarketplaceApiProduct
{
    public required Guid WorkspaceUserId { get; init; }
    public required Marketplace Marketplace { get; init; }
    public required string ExternalProductId { get; init; }
    public required string Title { get; set; }
    public string? CategoryName { get; set; }
    public string? Brand { get; set; }
    public string? ModelCode { get; set; }
    public DateTime LastPulledAtUtc { get; set; } = DateTime.UtcNow;

    public List<MarketplaceApiVariant> Variants { get; } = new();
}

public sealed class MarketplaceApiVariant
{
    public required string VariantId { get; init; }
    public required string ExternalProductId { get; init; }
    public string? SellerSku { get; set; }
    public string? Barcode { get; set; }
    public string? Color { get; set; }
    public string? Size { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }
}
