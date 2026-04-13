namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbSeoDraft
{
    public Guid Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string TargetMarketplace { get; set; }
    public required string SourceLabel { get; set; }
    public string? SourceMarketplace { get; set; }
    public required string SourceProductId { get; set; }
    public string? SourceVariantId { get; set; }
    public required string GeneratedTitle { get; set; }
    public required string GeneratedDescription { get; set; }
    public int SeoScore { get; set; }
    public required string Status { get; set; }
    public required string IssuesJson { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
