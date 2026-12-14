namespace Meetings.Models;

public class Registration
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MeetingId { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? AvatarUrl { get; set; }
    /// <summary>Код билета для QR. Создаётся базой при записи.</summary>
    public string? TicketCode { get; set; }
    public DateTime? CheckedInAt { get; set; }
}
