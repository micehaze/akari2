namespace Meetings.Data.Repositories;

public interface IPasswordResetRepository
{
    Task CreateAsync(int userId, string tokenHash, DateTime expiresAt);
    /// <summary>Id действующей заявки на сброс или 0.</summary>
    Task<int> FindValidAsync(int userId, string tokenHash);
    /// <summary>Отмечает заявку использованной, остальные заявки пользователя гасит.</summary>
    Task UseAsync(int id, int userId);
}

public class PasswordResetRepository : IPasswordResetRepository
{
    private readonly DatabaseConnection _db;
    public PasswordResetRepository(DatabaseConnection db) => _db = db;

    public Task CreateAsync(int userId, string tokenHash, DateTime expiresAt) => _db.ExecuteAsync(
        "INSERT INTO dbo.PasswordResets (UserId, TokenHash, ExpiresAt, CreatedAt) VALUES (@u, @h, @e, @now)",
        ("@u", userId), ("@h", tokenHash), ("@e", expiresAt));

    public Task<int> FindValidAsync(int userId, string tokenHash) => _db.ScalarIntAsync(
        @"SELECT COALESCE(MAX(Id), 0) FROM dbo.PasswordResets
          WHERE UserId = @u AND TokenHash = @h AND UsedAt IS NULL AND ExpiresAt > @now",
        ("@u", userId), ("@h", tokenHash));

    public Task UseAsync(int id, int userId) => _db.ExecuteAsync(
        "UPDATE dbo.PasswordResets SET UsedAt = @now WHERE UserId = @u AND UsedAt IS NULL", ("@u", userId));
}
