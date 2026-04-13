namespace MarketplaceFusion.Domain.Entities;

public sealed class ErpConnection
{
    public required Guid WorkspaceUserId { get; init; }
    public required string SystemKey { get; init; }
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }
    public string? CompanyCode { get; set; }
    public string? DisplayName { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey) &&
        !string.IsNullOrWhiteSpace(ApiSecret) &&
        !string.IsNullOrWhiteSpace(CompanyCode);
}
