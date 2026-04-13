namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbProductAlias
{
    public int Id { get; set; }
    public Guid CanonicalProductId { get; set; }
    public required string Marketplace { get; set; }
    public required string ExternalProductId { get; set; }
    public string? ParentExternalProductId { get; set; }
    public string? VariantId { get; set; }
    public string? SellerSku { get; set; }
    public string? Barcode { get; set; }
    public string? CategoryName { get; set; }
    public string? RawTitle { get; set; }

    public DbCanonicalProduct? CanonicalProduct { get; set; }
}
