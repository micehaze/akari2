namespace Meetings.Models;

public record CountryInfo(string Key, string Label, string Native, string Lang, string Color);

/// <summary>Страны платформы. Ключ хранится в БД (Communities.Country, CultureArticles.Country).</summary>
public static class Countries
{
    public static readonly IReadOnlyList<CountryInfo> All = new List<CountryInfo>
    {
        new("Japan", "Япония", "日本", "ja", "#ff4fa3"),
        new("Korea", "Южная Корея", "한국", "ko", "#5b8cff"),
        new("China", "Китай", "中国", "zh", "#ffc53d"),
        new("India", "Индия", "भारत", "hi", "#ff8a3d"),
    };

    public static CountryInfo? Find(string? key) => All.FirstOrDefault(c => c.Key == key);

    public static bool IsValid(string? key) => All.Any(c => c.Key == key);
}
