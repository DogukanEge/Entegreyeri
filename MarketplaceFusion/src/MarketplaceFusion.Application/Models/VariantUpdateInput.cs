namespace MarketplaceFusion.Application.Models;

public sealed class VariantUpdateInput
{
    public required string ExternalProductId { get; init; }
    public required string VariantId { get; init; }
    public string? Barcode { get; init; }
    public int Stock { get; init; }
    public decimal Price { get; init; }
}
