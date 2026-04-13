namespace MarketplaceFusion.Web.Contracts;

public sealed class AuthLoginRequest
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
