namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbMarketplaceApiProduct
{
    public int Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string Marketplace { get; set; }
    public required string ExternalProductId { get; set; }
    public required string Title { get; set; }
    public string? CategoryName { get; set; }
    public string? Brand { get; set; }
    public string? ModelCode { get; set; }
    public DateTime LastPulledAtUtc { get; set; }

    public List<DbMarketplaceApiVariant> Variants { get; set; } = [];
}
