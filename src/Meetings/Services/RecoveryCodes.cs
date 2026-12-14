using System.Security.Cryptography;

namespace Meetings.Services;

/// <summary>Коды восстановления вида K7QM-4XPA-9TRW: без похожих символов (0/O, 1/I/L).</summary>
public static class RecoveryCodes
{
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    public static string Generate()
    {
        var chars = new char[12];
        for (var i = 0; i < chars.Length; i++) chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        var raw = new string(chars);
        return $"{raw[..4]}-{raw[4..8]}-{raw[8..]}";
    }

    /// <summary>Пробелы, дефисы и регистр не важны: «k7qm 4xpa 9trw» тоже подходит.</summary>
    public static string Normalize(string? code) =>
        new string((code ?? "").Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
}
