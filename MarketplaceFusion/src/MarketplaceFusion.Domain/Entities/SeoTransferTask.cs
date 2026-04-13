using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class SeoTransferTask
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid WorkspaceUserId { get; init; }
    public required Marketplace TargetMarketplace { get; init; }
    public required string SourceLabel { get; init; }
    public string? SourceMarketplace { get; init; }
    public required string SourceProductId { get; init; }
    public string? SourceVariantId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public int SeoScore { get; init; }
    public required string DecisionStatus { get; set; }
    public required string DecisionReason { get; set; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
