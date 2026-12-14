using System.Security.Cryptography;

namespace Meetings.Services;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string password, string stored);
    /// <summary>Тратит то же время, что и проверка, когда пользователя нет: логин не угадать по задержке.</summary>
    void BurnTime(string password);
}

/// <summary>PBKDF2-HMAC-SHA256, формат: pbkdf2-sha256$итерации$соль$хеш.</summary>
public class PasswordService : IPasswordService
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
        return $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }

    public bool Verify(string password, string stored)
    {
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out var iterations)) return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException) { return false; }
    }

    public void BurnTime(string password) =>
        Rfc2898DeriveBytes.Pbkdf2(password, new byte[SaltSize], Iterations, Algorithm, KeySize);
}
