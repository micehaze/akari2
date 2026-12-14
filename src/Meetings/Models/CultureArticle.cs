namespace Meetings.Models;

public class CultureArticle
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Country { get; set; } = "";
    public string Content { get; set; } = "";
    public string CoverImageUrl { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public enum ArticleBlockKind { Paragraph, Heading, Image }

public record ArticleBlock(ArticleBlockKind Kind, string Text, string? Url = null);

/// <summary>
/// Разбирает текст статьи на блоки: «## » — подзаголовок, «![подпись](/url)» — изображение.
/// Представление выводит блоки как обычный текст, Razor кодирует его автоматически.
/// </summary>
public static class ArticleParser
{
    public static List<ArticleBlock> Parse(string content)
    {
        var blocks = new List<ArticleBlock>();
        foreach (var raw in content.Replace("\r", "").Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith("## ")) { blocks.Add(new(ArticleBlockKind.Heading, line[3..])); continue; }
            var close = line.IndexOf("](/", StringComparison.Ordinal);
            if (line.StartsWith("![") && close > 0 && line.EndsWith(')'))
            {
                blocks.Add(new(ArticleBlockKind.Image, line[2..close], line[(close + 2)..^1]));
                continue;
            }
            blocks.Add(new(ArticleBlockKind.Paragraph, line));
        }
        return blocks;
    }

    public static string Lead(string content) =>
        Parse(content).FirstOrDefault(b => b.Kind == ArticleBlockKind.Paragraph)?.Text ?? "";
}
