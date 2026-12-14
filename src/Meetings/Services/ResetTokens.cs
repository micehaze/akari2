using System.Security.Cryptography;
using System.Text;

namespace Meetings.Services;

/// <summary>Токен для ссылки сброса пароля: 32 случайных байта, в базе хранится только SHA-256.</summary>
public static class ResetTokens
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(1);

    public static string Generate() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    public static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token ?? "")));
}
