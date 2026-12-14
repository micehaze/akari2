namespace Meetings.Models;

public record Category(string Key, string Short, string Slug, string Color, string Kana);

/// <summary>Справочник направлений: ключ хранится в БД, цвет и вертикальная подпись — для интерфейса.</summary>
public static class Categories
{
    public static readonly IReadOnlyList<Category> All = new List<Category>
    {
        new("Anime & Manga", "Anime", "anime", "#ff4fa3", "アニメ"),
        new("K-pop", "K-pop", "kpop", "#5b8cff", "ケーポップ"),
        new("J-pop", "J-pop", "jpop", "#8df0ff", "ジェイポップ"),
        new("Korean Culture", "Korean Culture", "korean", "#ff6b6b", "韓国文化"),
        new("Japanese Culture", "Japanese Culture", "japanese", "#ffc53d", "日本文化"),
        new("Cosplay", "Cosplay", "cosplay", "#c86bff", "コスプレ"),
        new("Gaming", "Gaming", "gaming", "#29e6a7", "ゲーム"),
        new("Asian Cinema", "Asian Cinema", "cinema", "#ff8a3d", "アジア映画"),
        new("Asian Fashion", "Asian Fashion", "fashion", "#e8ff5a", "ファッション"),
    };

    public static readonly IReadOnlyList<string> CultureSections = new List<string>
    {
        "Japanese Culture", "Korean Culture", "Chinese Culture", "Asian Pop Music", "Anime & Manga",
        "Asian Cinema", "Traditional Festivals", "Fashion & Street Culture", "Food & Cuisine", "Language & Traditions",
    };

    public static Category Find(string? key) =>
        All.FirstOrDefault(c => c.Key == key) ?? new(key ?? "", key ?? "", "misc", "#c3b6ff", "文化");

    public static bool IsValid(string? key) => All.Any(c => c.Key == key);
}
