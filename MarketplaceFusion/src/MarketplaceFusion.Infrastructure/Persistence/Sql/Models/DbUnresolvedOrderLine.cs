namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbUnresolvedOrderLine
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }
    public required string ExternalLineId { get; set; }
    public required string Reason { get; set; }
    public required string ProductTitle { get; set; }
    public string? Barcode { get; set; }
    public string? SellerSku { get; set; }
    public bool IsResolved { get; set; }
    public Guid? MappedCanonicalProductId { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
}
