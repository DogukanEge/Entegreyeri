namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbCanonicalProduct
{
    public Guid Id { get; set; }
    public required string CanonicalSku { get; set; }
    public required string DisplayName { get; set; }
    public string? Brand { get; set; }
    public string? ModelCode { get; set; }
    public string? PreferredBarcode { get; set; }

    public List<DbProductAlias> Aliases { get; set; } = [];
}
