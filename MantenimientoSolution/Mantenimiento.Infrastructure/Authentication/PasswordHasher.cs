using Mantenimiento.Application.Common.Interfaces;
using System.Security.Cryptography;

namespace Mantenimiento.Infrastructure.Authentication;

public class PasswordHasher : IPasswordHasher
{

    private const int SaltSize = 16; // 128 bits
    private const int HashSize = 32; // 256 bits
    private const int Iterations = 100000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);
        return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}";
    }

    public bool Verify(string hashedPassword, string providedPassword)
    {
        string[] parts = hashedPassword.Split('-');
        if (parts.Length != 2) return false;

        byte[] hash = Convert.FromHexString(parts[0]);
        byte[] salt = Convert.FromHexString(parts[1]);

        byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(providedPassword, salt, Iterations, Algorithm, HashSize);

        // CryptographicOperations.FixedTimeEquals evita ataques de tiempo (timing attacks)
        return CryptographicOperations.FixedTimeEquals(hash, inputHash);
    }
}