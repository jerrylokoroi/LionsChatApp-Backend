using System.Security.Cryptography;
using System.Text;

namespace LLFS.LionsChat.Domain.Security;

public static class SecurityProvider
{
    const int keySize = 64;
    const int iterations = 100;
    static HashAlgorithmName hashAlgorithm = HashAlgorithmName.SHA512;

    public static string HashPassword(string password, out string salt)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(keySize);
        salt = Convert.ToHexString(saltBytes);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            saltBytes,
            iterations,
            hashAlgorithm,
            keySize
        );

        return Convert.ToHexString(hash);
    }

    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        // Convert stored salt back to bytes
        byte[] saltBytes = Convert.FromHexString(storedSalt);

        byte[] hashToCompare = Rfc2898DeriveBytes.Pbkdf2(
            password,
            saltBytes,
            iterations,
            hashAlgorithm,
            keySize
        );

        return Convert.ToHexString(hashToCompare) == storedHash;
    }
}
