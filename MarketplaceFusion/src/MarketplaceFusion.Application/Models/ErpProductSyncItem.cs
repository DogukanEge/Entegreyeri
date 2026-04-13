namespace MarketplaceFusion.Application.Models;

public sealed class ErpProductSyncItem
{
    public required string CanonicalSku { get; init; }
    public required string ProductName { get; init; }
    public string? VariantId { get; init; }
    public string? Barcode { get; init; }
    public int Stock { get; init; }
    public decimal Price { get; init; }
}
