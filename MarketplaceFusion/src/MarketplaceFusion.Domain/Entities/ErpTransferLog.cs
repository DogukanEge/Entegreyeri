namespace MarketplaceFusion.Domain.Entities;

public sealed class ErpTransferLog
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid WorkspaceUserId { get; init; }
    public required string SystemKey { get; init; }
    public required string OperationType { get; init; }
    public string? ReferenceNumber { get; init; }
    public required bool Success { get; init; }
    public required string Message { get; init; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
