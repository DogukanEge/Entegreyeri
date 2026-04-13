namespace MarketplaceFusion.Application.Models;

public sealed class ErpSyncRunResult
{
    public int SystemsTargeted { get; init; }
    public int SuccessCount { get; init; }
    public int FailCount { get; init; }
    public int ProductCount { get; init; }
    public required string OperationType { get; init; }
}
