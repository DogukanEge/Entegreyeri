namespace MarketplaceFusion.Application.Models;

public sealed class AuthTokenResult
{
    public required string AccessToken { get; init; }
    public required DateTime ExpiresAtUtc { get; init; }
    public required string Username { get; init; }
    public required string Role { get; init; }
}
