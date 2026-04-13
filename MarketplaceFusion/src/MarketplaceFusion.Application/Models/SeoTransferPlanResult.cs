using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Models;

public sealed class SeoTransferPlanResult
{
    public required Marketplace TargetMarketplace { get; init; }
    public int TotalEvaluated { get; init; }
    public int QueuedCount { get; init; }
    public int BlockedCount { get; init; }
    public int PublishedCount { get; init; }
    public int MinSeoScore { get; init; }
    public bool ApprovedOnly { get; init; }
    public bool WorkspaceMissing { get; init; }
    public bool ConnectionMissing { get; init; }
}
