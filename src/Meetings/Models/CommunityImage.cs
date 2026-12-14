namespace Meetings.Models;

public class CommunityImage
{
    public int Id { get; set; }
    public int CommunityId { get; set; }
    public string ImageUrl { get; set; } = "";
    public string? Caption { get; set; }
    public DateTime CreatedAt { get; set; }
}
