namespace Meetings.Models;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string? ImageUrl { get; set; }
    public int? CommunityId { get; set; }
    public int AuthorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsHidden { get; set; }

    public string AuthorName { get; set; } = "";
    public string? CommunityName { get; set; }
}
