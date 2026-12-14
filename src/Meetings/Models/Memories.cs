namespace Meetings.Models;

/// <summary>Отзыв участника после встречи.</summary>
public class MeetingReview
{
    public int Id { get; set; }
    public int MeetingId { get; set; }
    public int UserId { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; } = "";
    public bool IsHidden { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Username { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public string MeetingTitle { get; set; } = "";
}

/// <summary>Фото со встречи от участника или организатора.</summary>
public class MeetingPhoto
{
    public int Id { get; set; }
    public int MeetingId { get; set; }
    public int UserId { get; set; }
    public string ImageUrl { get; set; } = "";
    public string? Caption { get; set; }
    public bool IsHidden { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Username { get; set; } = "";
    public string MeetingTitle { get; set; } = "";
}

/// <summary>Жалоба пользователя на мероприятие, публикацию, отзыв или фото.</summary>
public class Report
{
    public int Id { get; set; }
    public int ReporterId { get; set; }
    public string ReporterName { get; set; } = "";
    public string TargetType { get; set; } = "";
    public int TargetId { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = ReportStatus.Open;
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    /// <summary>Название цели для админки: заполняется отдельно.</summary>
    public string? TargetTitle { get; set; }
    public bool TargetHidden { get; set; }
    public bool TargetExists { get; set; }
}

public static class ReportTargets
{
    public const string Meeting = "Meeting";
    public const string Post = "Post";
    public const string Review = "Review";
    public const string Photo = "Photo";
    public static readonly IReadOnlyList<string> All = new[] { Meeting, Post, Review, Photo };

    public static string Label(string type) => type switch
    {
        Meeting => "Мероприятие",
        Post => "Публикация",
        Review => "Отзыв",
        Photo => "Фото",
        _ => type,
    };
}

public static class ReportStatus
{
    public const string Open = "Open";
    public const string Resolved = "Resolved";
    public const string Dismissed = "Dismissed";
}
