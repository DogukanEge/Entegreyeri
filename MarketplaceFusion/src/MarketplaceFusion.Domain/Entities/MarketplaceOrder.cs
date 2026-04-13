using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class MarketplaceOrderLine
{
    public required string ExternalLineId { get; init; }
    public string? SellerSku { get; init; }
    public string? Barcode { get; init; }
    public required string ProductTitle { get; init; }
    public string? Brand { get; init; }
    public string? ModelCode { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public sealed class MarketplaceOrder
{
    public required Marketplace Marketplace { get; init; }
    public required string OrderNumber { get; init; }
    public required DateTime OrderedAtUtc { get; init; }
    public required string CustomerFullName { get; init; }
    public required List<MarketplaceOrderLine> Lines { get; init; }
}
