namespace Meetings.Models;

public class DailyFact
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Category { get; set; } = "";
    public string? ImageUrl { get; set; }
    public DateTime? DisplayDate { get; set; }
}
