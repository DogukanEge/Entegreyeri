namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbErpOrder
{
    public int Id { get; set; }
    public required string ExternalOrderNumber { get; set; }
    public required string CustomerFullName { get; set; }
    public DateTime OrderedAtUtc { get; set; }
    public DateTime PushedAtUtc { get; set; }

    public List<DbErpOrderLine> Lines { get; set; } = [];
}
