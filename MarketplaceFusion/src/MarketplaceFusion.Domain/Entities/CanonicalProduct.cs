using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class CanonicalProduct
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string CanonicalSku { get; set; }
    public required string DisplayName { get; set; }
    public string? Brand { get; set; }
    public string? ModelCode { get; set; }
    public string? PreferredBarcode { get; set; }

    public List<ProductAlias> Aliases { get; } = new();

    public bool HasAlias(Marketplace marketplace, string externalProductId)
    {
        return Aliases.Any(a => a.Marketplace == marketplace && a.ExternalProductId == externalProductId);
    }
}
