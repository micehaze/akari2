using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    /// <summary>Включая удалённые: нужно для восстановления аккаунта.</summary>
    Task<User?> GetAnyByIdAsync(int id);
    Task<User?> GetByLoginAsync(string usernameOrEmail);
    Task<bool> UsernameTakenAsync(string username, int? exceptId = null);
    Task<bool> EmailTakenAsync(string email);
    Task<int> CreateAsync(User user);
    Task UpdateProfileAsync(int id, string username, string? bio, string? avatarUrl);
    Task UpdatePasswordAsync(int id, string passwordHash);
    Task SetRecoveryHashAsync(int id, string? recoveryHash);
    Task SoftDeleteAsync(int id);
    Task RestoreAsync(int id);
    Task<List<User>> ListAsync(string? search);
    Task SetRoleAsync(int id, string role);
}

public class UserRepository : IUserRepository
{
    private const string Columns = "Id, Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt, IsDeleted, DeletedAt, RecoveryHash";
    private readonly DatabaseConnection _db;
    public UserRepository(DatabaseConnection db) => _db = db;

    private static User Map(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), Username = r.Str("Username"), Email = r.Str("Email"), PasswordHash = r.Str("PasswordHash"),
        Role = r.Str("Role"), AvatarUrl = r.StrN("AvatarUrl"), Bio = r.StrN("Bio"), CreatedAt = r.Date("CreatedAt"),
        IsDeleted = r.GetBoolean(r.GetOrdinal("IsDeleted")), DeletedAt = r.DateN("DeletedAt"), RecoveryHash = r.StrN("RecoveryHash"),
    };

    // Удалённый аккаунт для сайта не существует, пока его не восстановят.
    public Task<User?> GetByIdAsync(int id) =>
        _db.QuerySingleAsync($"SELECT {Columns} FROM dbo.Users WHERE Id = @id AND IsDeleted = 0", Map, ("@id", id));

    public Task<User?> GetAnyByIdAsync(int id) =>
        _db.QuerySingleAsync($"SELECT {Columns} FROM dbo.Users WHERE Id = @id", Map, ("@id", id));

    // Вход находит и удалённые аккаунты: так их можно восстановить.
    public Task<User?> GetByLoginAsync(string login) =>
        _db.QuerySingleAsync($"SELECT {Columns} FROM dbo.Users WHERE Username = @l OR Email = @l", Map, ("@l", login));

    public async Task<bool> UsernameTakenAsync(string username, int? exceptId = null) =>
        await _db.ScalarIntAsync("SELECT COUNT(*) FROM dbo.Users WHERE Username = @u AND (@ex IS NULL OR Id <> @ex)",
            ("@u", username), ("@ex", exceptId)) > 0;

    public async Task<bool> EmailTakenAsync(string email) =>
        await _db.ScalarIntAsync("SELECT COUNT(*) FROM dbo.Users WHERE Email = @e", ("@e", email)) > 0;

    public Task<int> CreateAsync(User u) => _db.ScalarIntAsync(
        @"INSERT INTO dbo.Users (Username, Email, PasswordHash, Role, CreatedAt)
          OUTPUT INSERTED.Id VALUES (@u, @e, @h, @r, @now)",
        ("@u", u.Username), ("@e", u.Email), ("@h", u.PasswordHash), ("@r", u.Role));

    // Роль в этот запрос не входит намеренно: через профиль её изменить нельзя.
    public Task UpdatePasswordAsync(int id, string passwordHash) => _db.ExecuteAsync(
        "UPDATE dbo.Users SET PasswordHash = @h WHERE Id = @id", ("@h", passwordHash), ("@id", id));

    public Task SetRecoveryHashAsync(int id, string? recoveryHash) => _db.ExecuteAsync(
        "UPDATE dbo.Users SET RecoveryHash = @h WHERE Id = @id", ("@h", recoveryHash), ("@id", id));

    /// <summary>Мягкое удаление: аккаунт скрыт, записи на будущие встречи снимаются, восстановить можно 30 дней.</summary>
    public Task SoftDeleteAsync(int id) => _db.ExecuteAsync(
        @"UPDATE dbo.Users SET IsDeleted = 1, DeletedAt = @now WHERE Id = @id;
          DELETE r FROM dbo.Registrations r JOIN dbo.Meetings m ON m.Id = r.MeetingId
          WHERE r.UserId = @id AND m.EventDate >= @now;", ("@id", id));

    public Task RestoreAsync(int id) => _db.ExecuteAsync(
        "UPDATE dbo.Users SET IsDeleted = 0, DeletedAt = NULL WHERE Id = @id", ("@id", id));

    public Task<List<User>> ListAsync(string? search) => _db.QueryAsync(
        $@"SELECT {Columns} FROM dbo.Users
           WHERE @q IS NULL OR Username LIKE @q OR Email LIKE @q
           ORDER BY IsDeleted, CASE Role WHEN N'Admin' THEN 0 WHEN N'Organizer' THEN 1 ELSE 2 END, Username", Map,
        ("@q", string.IsNullOrWhiteSpace(search) ? null : search.Trim().Like()));

    public Task SetRoleAsync(int id, string role) => _db.ExecuteAsync(
        "UPDATE dbo.Users SET Role = @r WHERE Id = @id", ("@r", role), ("@id", id));

    public Task UpdateProfileAsync(int id, string username, string? bio, string? avatarUrl) => _db.ExecuteAsync(
        "UPDATE dbo.Users SET Username = @u, Bio = @b, AvatarUrl = @a WHERE Id = @id",
        ("@u", username), ("@b", bio), ("@a", avatarUrl), ("@id", id));
}
