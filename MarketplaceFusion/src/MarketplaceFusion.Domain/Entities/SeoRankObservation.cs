using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class SeoRankObservation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid WorkspaceUserId { get; init; }
    public required Marketplace Marketplace { get; init; }
    public required string Keyword { get; init; }
    public string? SourceProductId { get; init; }
    public string? SourceVariantId { get; init; }
    public int ObservedRank { get; init; }
    public int Impressions { get; init; }
    public int Clicks { get; init; }
    public int Orders { get; init; }
    public decimal Revenue { get; init; }
    public decimal AdSpend { get; init; }
    public DateTime ObservedAtUtc { get; init; } = DateTime.UtcNow;
    public string? Note { get; init; }
}
