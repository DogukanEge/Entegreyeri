using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;

namespace MarketplaceFusion.Application.Services;

public sealed class AuthService
{
    private readonly IAuthUserRepository _authUserRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IAuthUserRepository authUserRepository, IJwtTokenService jwtTokenService)
    {
        _authUserRepository = authUserRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(
        string username,
        string password,
        string? displayName,
        string role = "Operator",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Kullanici adi ve parola zorunludur.");
        }

        var normalizedUsername = username.Trim().ToLowerInvariant();
        var exists = await _authUserRepository.UsernameExistsAsync(normalizedUsername, cancellationToken);
        if (exists)
        {
            return (false, "Bu kullanici adi zaten kayitli.");
        }

        var (hash, salt) = PasswordHasher.HashPassword(password);
        var user = new AuthUserRecord
        {
            Username = normalizedUsername,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? normalizedUsername : displayName.Trim(),
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = string.IsNullOrWhiteSpace(role) ? "Operator" : role.Trim()
        };

        await _authUserRepository.CreateAsync(user, cancellationToken);
        return (true, "Kullanici olusturuldu.");
    }

    public async Task<AuthTokenResult?> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await ValidateUserAsync(username, password, cancellationToken);
        if (user is null)
        {
            return null;
        }

        return _jwtTokenService.CreateToken(user);
    }

    public async Task<AuthUserRecord?> ValidateUserAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var normalizedUsername = username.Trim().ToLowerInvariant();
        var user = await _authUserRepository.GetByUsernameAsync(normalizedUsername, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var verified = PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt);
        if (!verified)
        {
            return null;
        }

        return user;
    }

    public async Task EnsureDefaultAdminAsync(CancellationToken cancellationToken = default)
    {
        var exists = await _authUserRepository.UsernameExistsAsync("admin", cancellationToken);
        if (exists)
        {
            return;
        }

        var (hash, salt) = PasswordHasher.HashPassword("Admin123!");
        await _authUserRepository.CreateAsync(new AuthUserRecord
        {
            Username = "admin",
            DisplayName = "System Admin",
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = "Admin"
        }, cancellationToken);
    }
}
