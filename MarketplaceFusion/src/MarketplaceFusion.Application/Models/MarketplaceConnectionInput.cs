namespace MarketplaceFusion.Application.Models;

public sealed class MarketplaceConnectionInput
{
    public required string ApiKey { get; init; }
    public required string ApiSecret { get; init; }
    public required string SellerCode { get; init; }
    public string? StoreName { get; init; }
}
