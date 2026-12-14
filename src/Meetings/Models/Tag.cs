namespace Meetings.Models;

/// <summary>Тег мероприятия. Count заполняется в запросах популярных тегов.</summary>
public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Count { get; set; }

    /// <summary>Разбирает строку «id:имя|id:имя» из STRING_AGG в списке мероприятий.</summary>
    public static List<Tag> ParseList(string? raw)
    {
        var tags = new List<Tag>();
        if (string.IsNullOrEmpty(raw)) return tags;
        foreach (var part in raw.Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = part.IndexOf(':');
            if (colon > 0 && int.TryParse(part[..colon], out var id))
                tags.Add(new Tag { Id = id, Name = part[(colon + 1)..] });
        }
        return tags;
    }

    /// <summary>Новые теги из поля «через запятую»: без пустых, без повторов, не длиннее 30 символов.</summary>
    public static List<string> ParseNames(string? text) =>
        (text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(n => n.TrimStart('#').Trim().ToLowerInvariant())
            .Where(n => n.Length is >= 2 and <= 30 && !n.Contains('|'))
            .Distinct()
            .Take(5)
            .ToList();
}
