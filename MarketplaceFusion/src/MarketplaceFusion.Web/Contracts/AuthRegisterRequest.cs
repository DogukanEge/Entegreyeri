namespace MarketplaceFusion.Web.Contracts;

public sealed class AuthRegisterRequest
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
    public string Role { get; init; } = "Operator";
}
