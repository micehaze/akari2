using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

/// <summary>Отзывы и фото после встречи: история сообщества.</summary>
public interface IMemoryRepository
{
    Task<List<MeetingReview>> ReviewsAsync(int meetingId);
    Task<List<MeetingPhoto>> PhotosAsync(int meetingId);
    Task<List<MeetingReview>> CommunityReviewsAsync(int communityId, int count);
    Task<List<MeetingPhoto>> CommunityPhotosAsync(int communityId, int count);
    /// <summary>Добавляет отзыв или заменяет прежний отзыв этого пользователя.</summary>
    Task SaveReviewAsync(int meetingId, int userId, int rating, string text);
    Task AddPhotoAsync(int meetingId, int userId, string imageUrl, string? caption);
    Task<MeetingReview?> ReviewByIdAsync(int id);
    Task<MeetingPhoto?> PhotoByIdAsync(int id);
    Task SetReviewHiddenAsync(int id, bool hidden);
    Task SetPhotoHiddenAsync(int id, bool hidden);
    Task DeleteReviewAsync(int id);
    Task DeletePhotoAsync(int id);
}

public class MemoryRepository : IMemoryRepository
{
    private const string ReviewSelect = @"
        SELECT v.Id, v.MeetingId, v.UserId, v.Rating, v.Text, v.IsHidden, v.CreatedAt, u.Username, u.AvatarUrl, m.Title AS MeetingTitle
        FROM dbo.MeetingReviews v JOIN dbo.Users u ON u.Id = v.UserId JOIN dbo.Meetings m ON m.Id = v.MeetingId ";
    private const string PhotoSelect = @"
        SELECT ph.Id, ph.MeetingId, ph.UserId, ph.ImageUrl, ph.Caption, ph.IsHidden, ph.CreatedAt, u.Username, m.Title AS MeetingTitle
        FROM dbo.MeetingPhotos ph JOIN dbo.Users u ON u.Id = ph.UserId JOIN dbo.Meetings m ON m.Id = ph.MeetingId ";
    private readonly DatabaseConnection _db;
    public MemoryRepository(DatabaseConnection db) => _db = db;

    private static MeetingReview MapReview(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), MeetingId = r.Int("MeetingId"), UserId = r.Int("UserId"), Rating = r.GetByte(r.GetOrdinal("Rating")),
        Text = r.Str("Text"), IsHidden = r.GetBoolean(r.GetOrdinal("IsHidden")), CreatedAt = r.Date("CreatedAt"),
        Username = r.Str("Username"), AvatarUrl = r.StrN("AvatarUrl"), MeetingTitle = r.Str("MeetingTitle"),
    };

    private static MeetingPhoto MapPhoto(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), MeetingId = r.Int("MeetingId"), UserId = r.Int("UserId"), ImageUrl = r.Str("ImageUrl"),
        Caption = r.StrN("Caption"), IsHidden = r.GetBoolean(r.GetOrdinal("IsHidden")), CreatedAt = r.Date("CreatedAt"),
        Username = r.Str("Username"), MeetingTitle = r.Str("MeetingTitle"),
    };

    public Task<List<MeetingReview>> ReviewsAsync(int meetingId) => _db.QueryAsync(
        ReviewSelect + "WHERE v.MeetingId = @m AND v.IsHidden = 0 ORDER BY v.CreatedAt DESC", MapReview, ("@m", meetingId));

    public Task<List<MeetingPhoto>> PhotosAsync(int meetingId) => _db.QueryAsync(
        PhotoSelect + "WHERE ph.MeetingId = @m AND ph.IsHidden = 0 ORDER BY ph.CreatedAt", MapPhoto, ("@m", meetingId));

    public Task<List<MeetingReview>> CommunityReviewsAsync(int communityId, int count) => _db.QueryAsync(
        ReviewSelect.Replace("SELECT v.Id", "SELECT TOP (@n) v.Id") +
        "WHERE m.CommunityId = @c AND m.IsHidden = 0 AND v.IsHidden = 0 ORDER BY v.CreatedAt DESC",
        MapReview, ("@n", count), ("@c", communityId));

    public Task<List<MeetingPhoto>> CommunityPhotosAsync(int communityId, int count) => _db.QueryAsync(
        PhotoSelect.Replace("SELECT ph.Id", "SELECT TOP (@n) ph.Id") +
        "WHERE m.CommunityId = @c AND m.IsHidden = 0 AND ph.IsHidden = 0 ORDER BY ph.CreatedAt DESC",
        MapPhoto, ("@n", count), ("@c", communityId));

    public Task SaveReviewAsync(int meetingId, int userId, int rating, string text) => _db.ExecuteAsync(
        @"UPDATE dbo.MeetingReviews SET Rating = @r, Text = @t, CreatedAt = @now WHERE MeetingId = @m AND UserId = @u;
          IF @@ROWCOUNT = 0
              INSERT INTO dbo.MeetingReviews (MeetingId, UserId, Rating, Text, CreatedAt) VALUES (@m, @u, @r, @t, @now);",
        ("@m", meetingId), ("@u", userId), ("@r", rating), ("@t", text));

    public Task AddPhotoAsync(int meetingId, int userId, string imageUrl, string? caption) => _db.ExecuteAsync(
        "INSERT INTO dbo.MeetingPhotos (MeetingId, UserId, ImageUrl, Caption, CreatedAt) VALUES (@m, @u, @i, @c, @now)",
        ("@m", meetingId), ("@u", userId), ("@i", imageUrl), ("@c", caption));

    public Task<MeetingReview?> ReviewByIdAsync(int id) => _db.QuerySingleAsync(ReviewSelect + "WHERE v.Id = @id", MapReview, ("@id", id));
    public Task<MeetingPhoto?> PhotoByIdAsync(int id) => _db.QuerySingleAsync(PhotoSelect + "WHERE ph.Id = @id", MapPhoto, ("@id", id));

    public Task SetReviewHiddenAsync(int id, bool hidden) =>
        _db.ExecuteAsync("UPDATE dbo.MeetingReviews SET IsHidden = @h WHERE Id = @id", ("@h", hidden), ("@id", id));
    public Task SetPhotoHiddenAsync(int id, bool hidden) =>
        _db.ExecuteAsync("UPDATE dbo.MeetingPhotos SET IsHidden = @h WHERE Id = @id", ("@h", hidden), ("@id", id));
    public Task DeleteReviewAsync(int id) => _db.ExecuteAsync("DELETE FROM dbo.MeetingReviews WHERE Id = @id", ("@id", id));
    public Task DeletePhotoAsync(int id) => _db.ExecuteAsync("DELETE FROM dbo.MeetingPhotos WHERE Id = @id", ("@id", id));
}
