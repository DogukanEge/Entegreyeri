using System.Security.Cryptography;

namespace MarketplaceFusion.Application.Services;

public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    public static (string Hash, string Salt) HashPassword(string password)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(SaltSize);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        var hashBytes = pbkdf2.GetBytes(HashSize);
        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    public static bool Verify(string password, string hashBase64, string saltBase64)
    {
        byte[] hashBytes;
        byte[] saltBytes;
        try
        {
            hashBytes = Convert.FromBase64String(hashBase64);
            saltBytes = Convert.FromBase64String(saltBase64);
        }
        catch
        {
            return false;
        }

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        var computed = pbkdf2.GetBytes(hashBytes.Length);
        return CryptographicOperations.FixedTimeEquals(hashBytes, computed);
    }
}
