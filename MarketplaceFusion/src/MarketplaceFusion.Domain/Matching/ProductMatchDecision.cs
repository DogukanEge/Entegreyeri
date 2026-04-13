using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Domain.Matching;

public sealed class ProductMatchDecision
{
    public CanonicalProduct? Product { get; init; }
    public double Confidence { get; init; }
    public required string Reason { get; init; }
    public bool RequiresManualReview => Product is null || Confidence < 0.70;
}

public sealed class UnresolvedOrderLine
{
    public required string OrderNumber { get; init; }
    public required string ExternalLineId { get; init; }
    public required string Reason { get; init; }
    public required string ProductTitle { get; init; }
    public string? Barcode { get; init; }
    public string? SellerSku { get; init; }
}
