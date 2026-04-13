namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbSeoTransferTask
{
    public Guid Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string TargetMarketplace { get; set; }
    public required string SourceLabel { get; set; }
    public string? SourceMarketplace { get; set; }
    public required string SourceProductId { get; set; }
    public string? SourceVariantId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public int SeoScore { get; set; }
    public required string DecisionStatus { get; set; }
    public required string DecisionReason { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
