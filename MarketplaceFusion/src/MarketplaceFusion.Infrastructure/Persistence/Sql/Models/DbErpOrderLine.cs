namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbErpOrderLine
{
    public int Id { get; set; }
    public int ErpOrderId { get; set; }
    public Guid CanonicalProductId { get; set; }
    public required string CanonicalSku { get; set; }
    public required string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public DbErpOrder? ErpOrder { get; set; }
}
