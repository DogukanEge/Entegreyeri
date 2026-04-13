using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Models;

public sealed class SeoAnalyticsSnapshot
{
    public string ActiveWorkspaceName { get; init; } = "Workspace yok";
    public int TotalDraftCount { get; init; }
    public int ReadyDraftCount { get; init; }
    public double ReadyRatePercent { get; init; }
    public double AverageSeoScore { get; init; }
    public int TotalObservationCount { get; init; }
    public int TrackingDays { get; init; }
    public required List<SeoMarketplaceSnapshot> Marketplaces { get; init; }
    public required List<SeoIssueSummary> TopIssues { get; init; }
    public required List<SeoRecommendation> Recommendations { get; init; }
    public required List<SeoRankObservation> RecentObservations { get; init; }
}

public sealed class SeoMarketplaceSnapshot
{
    public required Marketplace Marketplace { get; init; }
    public int DraftCount { get; init; }
    public double ReadyRatePercent { get; init; }
    public double AverageSeoScore { get; init; }
    public double AverageRank { get; init; }
    public double CtrPercent { get; init; }
    public double ConversionPercent { get; init; }
    public decimal Revenue { get; init; }
    public decimal AdSpend { get; init; }
    public double Roas { get; init; }
}

public sealed class SeoIssueSummary
{
    public required string Code { get; init; }
    public int Count { get; init; }
}

public sealed class SeoRecommendation
{
    public required string Priority { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required string SuggestedAction { get; init; }
}
