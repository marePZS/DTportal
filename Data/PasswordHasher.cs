using System.Security.Cryptography;

namespace DTportal.Data;

/// <summary>
/// Heširanje lozinki preko PBKDF2 (SHA-256, 100k iteracija).
/// Salt se čuva po korisniku.
/// </summary>
public static class PasswordHasher
{
    private const int IterCount = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public static (string hash, string salt) Hash(string lozinka)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(
            lozinka, saltBytes, IterCount, HashAlgorithmName.SHA256, KeySize);
        return (Convert.ToBase64String(key), Convert.ToBase64String(saltBytes));
    }

    public static bool Verify(string lozinka, string hash, string salt)
    {
        try
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                lozinka, saltBytes, IterCount, HashAlgorithmName.SHA256, KeySize);
            byte[] postojeci = Convert.FromBase64String(hash);
            return CryptographicOperations.FixedTimeEquals(key, postojeci);
        }
        catch
        {
            return false;
        }
    }
}
