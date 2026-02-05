using System.Security.Cryptography;

namespace EnterpriseDashboard.API.Modules.Auth.Services;

public static class SimplePasswordHasher
{

    private const int DefaultIterations = 100_000;
    private const int SaltSize = 16;  // 128-bit salt
    private const int KeySize = 32;  // 256-bit derived ke


    public static (string Hash, string Salt, int Iterations) Hash(string password, int? iterations = null)
    {
        var iters = iterations ?? DefaultIterations;

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            iters,
            HashAlgorithmName.SHA256
        );

        byte[] key = pbkdf2.GetBytes(KeySize);

        // Store as Base64 strings in DB
        return (Convert.ToBase64String(key), Convert.ToBase64String(salt), iters);
    }

    public static bool Verify(string password, string hashBase64, string saltBase64, int iterations = 210000)
    {
        var salt = Convert.FromBase64String(saltBase64);
        var storedHash = Convert.FromBase64String(hashBase64);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var computed = pbkdf2.GetBytes(storedHash.Length);

        return CryptographicOperations.FixedTimeEquals(computed, storedHash);
    }
}