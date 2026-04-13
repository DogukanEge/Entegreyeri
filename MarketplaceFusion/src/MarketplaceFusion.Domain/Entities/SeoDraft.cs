using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class SeoDraft
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid WorkspaceUserId { get; init; }
    public required Marketplace TargetMarketplace { get; init; }
    public string? SourceLabel { get; init; }
    public string? SourceMarketplace { get; init; }
    public required string SourceProductId { get; init; }
    public string? SourceVariantId { get; init; }
    public required string GeneratedTitle { get; set; }
    public required string GeneratedDescription { get; set; }
    public int SeoScore { get; set; }
    public required string Status { get; set; }
    public List<SeoIssue> Issues { get; init; } = [];
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class SeoIssue
{
    public required string Code { get; init; }
    public required string Message { get; init; }
    public required string Severity { get; init; }
}
