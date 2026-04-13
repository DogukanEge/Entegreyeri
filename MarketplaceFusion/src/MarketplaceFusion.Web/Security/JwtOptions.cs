namespace MarketplaceFusion.Web.Security;

public sealed class JwtOptions
{
    public string Issuer { get; init; } = "MarketplaceFusion";
    public string Audience { get; init; } = "MarketplaceFusion.Client";
    public string SecretKey { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; } = 120;
}
