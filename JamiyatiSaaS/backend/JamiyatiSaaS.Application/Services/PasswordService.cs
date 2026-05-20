using System.Security.Cryptography;
using System.Text;

namespace JamiyatiSaaS.Application.Services;

public static class PasswordService
{
    public static string HashPassword(string password)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            32,
            100_000,
            HashAlgorithmName.SHA256);
        var salt = pbkdf2.Salt;
        var hash = pbkdf2.GetBytes(32);
        var result = new byte[64];
        Buffer.BlockCopy(salt, 0, result, 0, 32);
        Buffer.BlockCopy(hash, 0, result, 32, 32);
        return Convert.ToBase64String(result);
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        var bytes = Convert.FromBase64String(storedHash);
        if (bytes.Length != 64) return false;
        var salt = new byte[32];
        var hash = new byte[32];
        Buffer.BlockCopy(bytes, 0, salt, 0, 32);
        Buffer.BlockCopy(bytes, 32, hash, 0, 32);
        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            100_000,
            HashAlgorithmName.SHA256);
        var computed = pbkdf2.GetBytes(32);
        return CryptographicOperations.FixedTimeEquals(hash, computed);
    }
}
