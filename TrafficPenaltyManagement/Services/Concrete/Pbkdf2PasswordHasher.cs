using System.Security.Cryptography;
using TrafficPenaltyManagement.Services.Abstract;

namespace TrafficPenaltyManagement.Services.Concrete;

/// <summary>PBKDF2 ve HMAC-SHA256 kullanarak parolaları güvenli biçimde özetler.
/// Her parola için rastgele bir tuz üretilir.</summary>
public class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Derive(password, salt, Iterations);

        return $"{Iterations}." +
               $"{Convert.ToBase64String(salt)}." +
               $"{Convert.ToBase64String(key)}";
    }

    public bool Verify(string password, string encodedHash)
    {
        if (string.IsNullOrWhiteSpace(encodedHash))
        {
            return false;
        }

        var parts = encodedHash.Split('.', 3);

        if (parts.Length != 3
            || !int.TryParse(parts[0], out var iterations))
        {
            return false;
        }

        byte[] salt;
        byte[] expected;

        try
        {
            salt = Convert.FromBase64String(parts[1]);
            expected = Convert.FromBase64String(parts[2]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Derive(password, salt, iterations);

        // Zamanlama saldırılarına karşı sabit süreli karşılaştırma yapılır.
        return CryptographicOperations.FixedTimeEquals(
            actual,
            expected);
    }

    private static byte[] Derive(
        string password,
        byte[] salt,
        int iterations)
        => Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            KeySize);
}