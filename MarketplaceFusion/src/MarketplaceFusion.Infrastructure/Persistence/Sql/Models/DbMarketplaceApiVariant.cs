namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbMarketplaceApiVariant
{
    public int Id { get; set; }
    public int MarketplaceApiProductId { get; set; }
    public required string VariantId { get; set; }
    public required string ExternalProductId { get; set; }
    public string? SellerSku { get; set; }
    public string? Barcode { get; set; }
    public string? Color { get; set; }
    public string? Size { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }

    public DbMarketplaceApiProduct? MarketplaceApiProduct { get; set; }
}
