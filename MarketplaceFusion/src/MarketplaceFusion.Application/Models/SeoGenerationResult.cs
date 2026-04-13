using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Models;

public sealed class SeoGenerationResult
{
    public required string SourceLabel { get; init; }
    public string? SourceMarketplace { get; init; }
    public required Marketplace TargetMarketplace { get; init; }
    public int ProductCount { get; init; }
    public int DraftCount { get; init; }
    public int ReadyCount { get; init; }
    public int NeedsReviewCount { get; init; }
    public bool WorkspaceMissing { get; init; }
    public bool SourceEmpty { get; init; }
}
