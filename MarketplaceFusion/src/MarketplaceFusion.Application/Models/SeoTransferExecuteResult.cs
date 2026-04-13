using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Models;

public sealed class SeoTransferExecuteResult
{
    public required Marketplace TargetMarketplace { get; init; }
    public int RequestedCount { get; init; }
    public int PublishedCount { get; init; }
    public bool WorkspaceMissing { get; init; }
}
