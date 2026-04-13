namespace MarketplaceFusion.Domain.Entities;

public sealed class ErpOrderLine
{
    public required Guid CanonicalProductId { get; init; }
    public required string CanonicalSku { get; init; }
    public required string Description { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public sealed class ErpOrder
{
    public required string ExternalOrderNumber { get; init; }
    public required string CustomerFullName { get; init; }
    public required DateTime OrderedAtUtc { get; init; }
    public required List<ErpOrderLine> Lines { get; init; }
}
