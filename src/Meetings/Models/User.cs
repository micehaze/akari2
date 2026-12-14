namespace Meetings.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.User;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? RecoveryHash { get; set; }

    /// <summary>Удалённый аккаунт можно восстановить в течение этого срока.</summary>
    public const int RestoreDays = 30;
    public bool CanRestore => IsDeleted && DeletedAt is DateTime d && d.AddDays(RestoreDays) > Meetings.Services.AppClock.Now;
}

public static class Roles
{
    public const string User = "User";
    public const string Organizer = "Organizer";
    public const string Admin = "Admin";

    public static readonly IReadOnlyList<string> All = new[] { User, Organizer, Admin };

    public static string Label(string role) => role switch
    {
        Organizer => "Организатор",
        Admin => "Администратор",
        _ => "Участник",
    };
}
