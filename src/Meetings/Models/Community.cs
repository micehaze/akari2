namespace Meetings.Models;

public class Community
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Country { get; set; } = "";
    public string ShortDescription { get; set; } = "";
    public string Description { get; set; } = "";
    public string CoverImageUrl { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    // Вычисляемые поля: участники — уникальные пользователи, записанные на мероприятия сообщества.
    public int MemberCount { get; set; }
    public DateTime? NextEventDate { get; set; }
}
