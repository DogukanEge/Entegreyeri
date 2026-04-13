namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbErpConnection
{
    public int Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string SystemKey { get; set; }
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }
    public string? CompanyCode { get; set; }
    public string? DisplayName { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
