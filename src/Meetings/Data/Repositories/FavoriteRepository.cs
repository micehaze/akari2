using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface IFavoriteRepository
{
    Task<bool> IsFavoriteAsync(int userId, int meetingId);
    /// <summary>Добавляет или убирает мероприятие. Возвращает true, если теперь оно в избранном.</summary>
    Task<bool> ToggleAsync(int userId, int meetingId);
    Task<List<Meeting>> ForUserAsync(int userId);
    Task<HashSet<int>> MeetingIdsForUserAsync(int userId);
}

public class FavoriteRepository : IFavoriteRepository
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private readonly DatabaseConnection _db;
    public FavoriteRepository(DatabaseConnection db) => _db = db;

    public async Task<bool> IsFavoriteAsync(int userId, int meetingId) =>
        await _db.ScalarIntAsync("SELECT COUNT(*) FROM dbo.Favorites WHERE UserId = @u AND MeetingId = @m",
            ("@u", userId), ("@m", meetingId)) > 0;

    public async Task<bool> ToggleAsync(int userId, int meetingId)
    {
        var removed = await _db.ExecuteAsync("DELETE FROM dbo.Favorites WHERE UserId = @u AND MeetingId = @m",
            ("@u", userId), ("@m", meetingId));
        if (removed > 0) return false;
        try
        {
            await _db.ExecuteAsync("INSERT INTO dbo.Favorites (UserId, MeetingId, CreatedAt) VALUES (@u, @m, @now)",
                ("@u", userId), ("@m", meetingId));
        }
        catch (SqlException e) when (e.Number is UniqueIndexViolation or UniqueConstraintViolation) { /* двойной клик */ }
        return true;
    }

    /// <summary>Сначала ближайшие, потом прошедшие (самые свежие выше).</summary>
    public Task<List<Meeting>> ForUserAsync(int userId) => _db.QueryAsync(
        $@"SELECT m.Id, m.Title, m.Description, m.Category, m.EventDate, m.Location, m.CoverImageUrl, m.AdditionalInfo,
                  m.CommunityId, m.OrganizerId, m.CreatedAt, m.IsHidden, c.Name AS CommunityName, c.Country AS Country, u.Username AS OrganizerName,
                  u.AvatarUrl AS OrganizerAvatarUrl, u.Bio AS OrganizerBio,
                  (SELECT COUNT(*) FROM dbo.Registrations x WHERE x.MeetingId = m.Id) AS RegistrationCount,
                  {MeetingRepository.TagListSql}
           FROM dbo.Favorites f
           JOIN dbo.Meetings m ON m.Id = f.MeetingId
           JOIN dbo.Communities c ON c.Id = m.CommunityId
           JOIN dbo.Users u ON u.Id = m.OrganizerId
           WHERE f.UserId = @u AND m.IsHidden = 0
           ORDER BY CASE WHEN m.EventDate >= @now THEN 0 ELSE 1 END,
                    CASE WHEN m.EventDate >= @now THEN m.EventDate END,
                    m.EventDate DESC",
        MeetingRepository.Map, ("@u", userId));

    public async Task<HashSet<int>> MeetingIdsForUserAsync(int userId) =>
        (await _db.QueryAsync("SELECT MeetingId FROM dbo.Favorites WHERE UserId = @u", r => r.Int("MeetingId"), ("@u", userId))).ToHashSet();
}
