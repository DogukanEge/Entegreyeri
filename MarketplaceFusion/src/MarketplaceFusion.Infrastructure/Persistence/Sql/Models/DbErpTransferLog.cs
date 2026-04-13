namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbErpTransferLog
{
    public Guid Id { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public required string SystemKey { get; set; }
    public required string OperationType { get; set; }
    public string? ReferenceNumber { get; set; }
    public bool Success { get; set; }
    public required string Message { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
