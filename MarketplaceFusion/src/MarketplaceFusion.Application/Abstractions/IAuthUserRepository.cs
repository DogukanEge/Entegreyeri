using MarketplaceFusion.Application.Models;

namespace MarketplaceFusion.Application.Abstractions;

public interface IAuthUserRepository
{
    Task<AuthUserRecord?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);
    Task CreateAsync(AuthUserRecord user, CancellationToken cancellationToken = default);
}
