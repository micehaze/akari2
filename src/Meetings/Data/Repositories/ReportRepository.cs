using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface IReportRepository
{
    Task CreateAsync(int reporterId, string targetType, int targetId, string reason);
    Task<List<Report>> ListAsync(bool openOnly);
    Task<Report?> GetByIdAsync(int id);
    /// <summary>Закрывает жалобу и все другие открытые жалобы на ту же цель.</summary>
    Task CloseAsync(int id, string status);
}

public class ReportRepository : IReportRepository
{
    private const string Select = @"
        SELECT rp.Id, rp.ReporterId, rp.TargetType, rp.TargetId, rp.Reason, rp.Status, rp.CreatedAt, rp.ResolvedAt, u.Username AS ReporterName
        FROM dbo.Reports rp JOIN dbo.Users u ON u.Id = rp.ReporterId ";
    private readonly DatabaseConnection _db;
    public ReportRepository(DatabaseConnection db) => _db = db;

    private static Report Map(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), ReporterId = r.Int("ReporterId"), TargetType = r.Str("TargetType"), TargetId = r.Int("TargetId"),
        Reason = r.Str("Reason"), Status = r.Str("Status"), CreatedAt = r.Date("CreatedAt"), ResolvedAt = r.DateN("ResolvedAt"),
        ReporterName = r.Str("ReporterName"),
    };

    // Повторная жалоба того же человека на ту же цель не создаёт дубль, пока первая открыта.
    public Task CreateAsync(int reporterId, string targetType, int targetId, string reason) => _db.ExecuteAsync(
        @"IF NOT EXISTS (SELECT 1 FROM dbo.Reports WHERE ReporterId = @u AND TargetType = @t AND TargetId = @id AND Status = N'Open')
              INSERT INTO dbo.Reports (ReporterId, TargetType, TargetId, Reason, CreatedAt) VALUES (@u, @t, @id, @r, @now);",
        ("@u", reporterId), ("@t", targetType), ("@id", targetId), ("@r", reason));

    public Task<List<Report>> ListAsync(bool openOnly) => _db.QueryAsync(
        Select + "WHERE @open = 0 OR rp.Status = N'Open' ORDER BY CASE rp.Status WHEN N'Open' THEN 0 ELSE 1 END, rp.CreatedAt DESC",
        Map, ("@open", openOnly));

    public Task<Report?> GetByIdAsync(int id) => _db.QuerySingleAsync(Select + "WHERE rp.Id = @id", Map, ("@id", id));

    public Task CloseAsync(int id, string status) => _db.ExecuteAsync(
        @"UPDATE x SET Status = @s, ResolvedAt = @now
          FROM dbo.Reports x JOIN dbo.Reports rp ON rp.TargetType = x.TargetType AND rp.TargetId = x.TargetId
          WHERE rp.Id = @id AND x.Status = N'Open';",
        ("@id", id), ("@s", status));
}
