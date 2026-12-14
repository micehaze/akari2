using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface IPostRepository
{
    Task<List<Post>> RecentAsync(int count, string? country);
    Task<List<Post>> ByCommunityAsync(int communityId);
    Task<List<Post>> ByAuthorAsync(int authorId);
    Task<Post?> GetByIdAsync(int id);
    Task<int> CreateAsync(Post post);
    Task<bool> UpdateAsync(Post post);
    Task<bool> DeleteAsync(int id, int authorId);
    Task<Post?> GetAnyByIdAsync(int id);
    Task<List<Post>> AdminListAsync(string? search);
    Task SetHiddenAsync(int id, bool hidden);
    Task AdminDeleteAsync(int id);
}

public class PostRepository : IPostRepository
{
    private const string Columns = @"
        SELECT p.Id, p.Title, p.Content, p.ImageUrl, p.CommunityId, p.AuthorId, p.CreatedAt, p.UpdatedAt, p.IsHidden,
               u.Username AS AuthorName, c.Name AS CommunityName";
    private const string Joins = @"
        JOIN dbo.Users u ON u.Id = p.AuthorId
        LEFT JOIN dbo.Communities c ON c.Id = p.CommunityId ";
    // Скрытые модератором публикации на сайте не видны.
    private const string Select = Columns + @"
        FROM (SELECT * FROM dbo.Posts WHERE IsHidden = 0) p" + Joins;
    private const string SelectAll = Columns + @"
        FROM dbo.Posts p" + Joins;
    private readonly DatabaseConnection _db;
    public PostRepository(DatabaseConnection db) => _db = db;

    private static Post Map(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), Title = r.Str("Title"), Content = r.Str("Content"), ImageUrl = r.StrN("ImageUrl"),
        CommunityId = r.IntN("CommunityId"), AuthorId = r.Int("AuthorId"), CreatedAt = r.Date("CreatedAt"),
        UpdatedAt = r.DateN("UpdatedAt"), AuthorName = r.Str("AuthorName"), CommunityName = r.StrN("CommunityName"),
        IsHidden = r.GetBoolean(r.GetOrdinal("IsHidden")),
    };

    // Публикация с будущей датой появляется в лентах, когда эта дата наступит.
    public Task<List<Post>> RecentAsync(int count, string? country) => _db.QueryAsync(
        Select.Replace("SELECT p.Id", "SELECT TOP (@n) p.Id") +
        "WHERE p.CreatedAt <= @now AND (@country IS NULL OR c.Country = @country) ORDER BY p.CreatedAt DESC",
        Map, ("@n", count), ("@country", country));

    public Task<List<Post>> ByCommunityAsync(int communityId) => _db.QueryAsync(
        Select + "WHERE p.CommunityId = @c AND p.CreatedAt <= @now ORDER BY p.CreatedAt DESC", Map, ("@c", communityId));

    public Task<List<Post>> ByAuthorAsync(int authorId) => _db.QueryAsync(
        SelectAll + "WHERE p.AuthorId = @a ORDER BY p.CreatedAt DESC", Map, ("@a", authorId));

    public Task<Post?> GetAnyByIdAsync(int id) => _db.QuerySingleAsync(SelectAll + "WHERE p.Id = @id", Map, ("@id", id));

    public Task<List<Post>> AdminListAsync(string? search) => _db.QueryAsync(
        SelectAll + @"WHERE @q IS NULL OR p.Title LIKE @q OR u.Username LIKE @q
                      ORDER BY p.IsHidden DESC, p.CreatedAt DESC", Map,
        ("@q", string.IsNullOrWhiteSpace(search) ? null : search.Trim().Like()));

    public Task SetHiddenAsync(int id, bool hidden) =>
        _db.ExecuteAsync("UPDATE dbo.Posts SET IsHidden = @h WHERE Id = @id", ("@h", hidden), ("@id", id));

    public Task AdminDeleteAsync(int id) => _db.ExecuteAsync("DELETE FROM dbo.Posts WHERE Id = @id", ("@id", id));

    public Task<Post?> GetByIdAsync(int id) => _db.QuerySingleAsync(Select + "WHERE p.Id = @id", Map, ("@id", id));

    public Task<int> CreateAsync(Post p) => _db.ScalarIntAsync(
        @"INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt)
          OUTPUT INSERTED.Id VALUES (@t, @b, @i, @c, @a, @d)",
        ("@t", p.Title), ("@b", p.Content), ("@i", p.ImageUrl), ("@c", p.CommunityId), ("@a", p.AuthorId), ("@d", p.CreatedAt));

    public async Task<bool> UpdateAsync(Post p) => await _db.ExecuteAsync(
        @"UPDATE dbo.Posts SET Title = @t, Content = @b, ImageUrl = @i, CommunityId = @c, CreatedAt = @d, UpdatedAt = @now
          WHERE Id = @id AND AuthorId = @a",
        ("@t", p.Title), ("@b", p.Content), ("@i", p.ImageUrl), ("@c", p.CommunityId), ("@d", p.CreatedAt), ("@id", p.Id), ("@a", p.AuthorId)) > 0;

    public async Task<bool> DeleteAsync(int id, int authorId) =>
        await _db.ExecuteAsync("DELETE FROM dbo.Posts WHERE Id = @id AND AuthorId = @a", ("@id", id), ("@a", authorId)) > 0;
}
