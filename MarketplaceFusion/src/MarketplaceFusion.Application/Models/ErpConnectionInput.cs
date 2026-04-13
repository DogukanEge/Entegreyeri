namespace MarketplaceFusion.Application.Models;

public sealed class ErpConnectionInput
{
    public required string ApiKey { get; init; }
    public required string ApiSecret { get; init; }
    public required string CompanyCode { get; init; }
    public string? DisplayName { get; init; }
}
