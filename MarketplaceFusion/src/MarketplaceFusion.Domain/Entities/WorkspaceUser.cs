namespace MarketplaceFusion.Domain.Entities;

public sealed class WorkspaceUser
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string DisplayName { get; set; }
    public string? CompanyName { get; set; }
    public string? ContactEmail { get; set; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
