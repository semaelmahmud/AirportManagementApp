using System.Security.Cryptography;

namespace AirportApp.Data.Security;

/// <summary>
/// Parola güvenliği. PBKDF2 (SHA-256, 100.000 tekrar): parolayı tek yönlü bir hash'e çevirir.
/// Hash'ten parolaya geri dönülemez; girişte aynı işlem tekrar yapılıp sonuçlar karşılaştırılır.
/// "Salt": her kullanıcıya özel rastgele değer; aynı parolayı kullanan iki kişinin hash'i farklı olur.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;          // 128 bit
    private const int HashSize = 32;          // 256 bit
    private const int Iterations = 100_000;   // yavaşlatma: kaba kuvvet denemelerini zorlaştırır

    public static (string Hash, string Salt) Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public static bool Verify(string password, string storedHash, string storedSalt)
    {
        byte[] salt = Convert.FromBase64String(storedSalt);
        byte[] expected = Convert.FromBase64String(storedHash);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expected.Length);
        // Sabit süreli karşılaştırma: süre farkından bilgi sızmasın.
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    /// <summary>Parola yeterince güçlü değilse nedenini, güçlüyse null döndürür.</summary>
    public static string? CheckStrength(string password)
    {
        if (password.Length < 8) return "Parola en az 8 karakter olmalıdır.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return "Parola en az bir harf ve bir rakam içermelidir.";
        return null;
    }
}
