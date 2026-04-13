namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbMarketplaceConnection
{
    public int Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string Marketplace { get; set; }
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }
    public string? SellerCode { get; set; }
    public string? StoreName { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
