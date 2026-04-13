using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Models;

public sealed class ApiCatalogPullResult
{
    public required Marketplace Marketplace { get; init; }
    public int ProductCount { get; init; }
    public int VariantCount { get; init; }
    public bool ConnectionMissing { get; init; }
}
