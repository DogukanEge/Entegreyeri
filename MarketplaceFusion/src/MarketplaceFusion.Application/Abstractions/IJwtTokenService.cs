using MarketplaceFusion.Application.Models;

namespace MarketplaceFusion.Application.Abstractions;

public interface IJwtTokenService
{
    AuthTokenResult CreateToken(AuthUserRecord user);
}
