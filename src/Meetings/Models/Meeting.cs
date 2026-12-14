namespace Meetings.Models;

public class Meeting
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public DateTime EventDate { get; set; }
    public string Location { get; set; } = "";
    public string CoverImageUrl { get; set; } = "";
    public string? AdditionalInfo { get; set; }
    public int CommunityId { get; set; }
    public int OrganizerId { get; set; }
    public DateTime CreatedAt { get; set; }

    public string CommunityName { get; set; } = "";
    public string Country { get; set; } = "";
    public string OrganizerName { get; set; } = "";
    public string? OrganizerAvatarUrl { get; set; }
    public string? OrganizerBio { get; set; }
    public int RegistrationCount { get; set; }
    public List<Tag> Tags { get; set; } = new();
    /// <summary>Скрыто модератором: на сайте не показывается.</summary>
    public bool IsHidden { get; set; }

    public bool IsPast => EventDate < Meetings.Services.AppClock.Now;
}
