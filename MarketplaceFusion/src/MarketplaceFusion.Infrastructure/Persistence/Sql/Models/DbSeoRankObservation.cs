namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbSeoRankObservation
{
    public Guid Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string Marketplace { get; set; }
    public required string Keyword { get; set; }
    public string? SourceProductId { get; set; }
    public string? SourceVariantId { get; set; }
    public int ObservedRank { get; set; }
    public int Impressions { get; set; }
    public int Clicks { get; set; }
    public int Orders { get; set; }
    public decimal Revenue { get; set; }
    public decimal AdSpend { get; set; }
    public DateTime ObservedAtUtc { get; set; }
    public string? Note { get; set; }
}
