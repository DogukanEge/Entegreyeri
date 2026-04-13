using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Domain.Entities;

public sealed class MarketplaceConnection
{
    public required Guid WorkspaceUserId { get; init; }
    public required Marketplace Marketplace { get; init; }
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }
    public string? SellerCode { get; set; }
    public string? StoreName { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey) &&
        !string.IsNullOrWhiteSpace(ApiSecret) &&
        !string.IsNullOrWhiteSpace(SellerCode);
}
