namespace MarketplaceFusion.Application.Models;

public sealed class AuthUserRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Username { get; init; }
    public required string DisplayName { get; init; }
    public required string PasswordHash { get; init; }
    public required string PasswordSalt { get; init; }
    public string Role { get; init; } = "Operator";
    public bool IsActive { get; init; } = true;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
