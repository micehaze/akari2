using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface ICommunityRepository
{
    Task<List<Community>> SearchAsync(string? category, string? search, string? country);
    Task<List<Community>> FeaturedAsync(int count, string? country);
    Task<List<Community>> RelatedAsync(int id, string category, int count);
    Task<List<Community>> OptionsAsync();
    Task<Community?> GetByIdAsync(int id);
    Task<List<CommunityImage>> GetImagesAsync(int communityId);
    Task AddImageAsync(int communityId, string url, string? caption);
    Task<int> CreateAsync(Community community);
    Task UpdateAsync(Community community);
    /// <summary>false, если у сообщества есть мероприятия: их нужно удалить раньше.</summary>
    Task<bool> DeleteAsync(int id);
}

public class CommunityRepository : ICommunityRepository
{
    private const string Select = @"
        SELECT c.Id, c.Name, c.Category, c.Country, c.ShortDescription, c.Description, c.CoverImageUrl, c.CreatedAt,
               (SELECT COUNT(DISTINCT r.UserId) FROM dbo.Registrations r
                  JOIN dbo.Meetings m ON m.Id = r.MeetingId WHERE m.CommunityId = c.Id) AS MemberCount,
               (SELECT MIN(m.EventDate) FROM dbo.Meetings m
                 WHERE m.CommunityId = c.Id AND m.IsHidden = 0 AND m.EventDate >= @now) AS NextEventDate
        FROM dbo.Communities c ";
    private readonly DatabaseConnection _db;
    public CommunityRepository(DatabaseConnection db) => _db = db;

    private static Community Map(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), Name = r.Str("Name"), Category = r.Str("Category"), Country = r.Str("Country"), ShortDescription = r.Str("ShortDescription"),
        Description = r.Str("Description"), CoverImageUrl = r.Str("CoverImageUrl"), CreatedAt = r.Date("CreatedAt"),
        MemberCount = r.Int("MemberCount"), NextEventDate = r.DateN("NextEventDate"),
    };

    public Task<List<Community>> SearchAsync(string? category, string? search, string? country) => _db.QueryAsync(
        Select + @"WHERE (@cat IS NULL OR c.Category = @cat) AND (@country IS NULL OR c.Country = @country)
                     AND (@q IS NULL OR c.Name LIKE @q OR c.ShortDescription LIKE @q)
                   ORDER BY c.Name", Map,
        ("@cat", string.IsNullOrWhiteSpace(category) ? null : category),
        ("@q", string.IsNullOrWhiteSpace(search) ? null : search.Trim().Like()), ("@country", country));

    public Task<List<Community>> FeaturedAsync(int count, string? country) => _db.QueryAsync(
        Select.Replace("SELECT c.Id", "SELECT TOP (@n) c.Id") + "WHERE (@country IS NULL OR c.Country = @country) ORDER BY MemberCount DESC, c.Name",
        Map, ("@n", count), ("@country", country));

    public Task<List<Community>> RelatedAsync(int id, string category, int count) => _db.QueryAsync(
        Select.Replace("SELECT c.Id", "SELECT TOP (@n) c.Id") +
        "WHERE c.Id <> @id ORDER BY CASE WHEN c.Category = @cat THEN 0 ELSE 1 END, MemberCount DESC", Map,
        ("@n", count), ("@id", id), ("@cat", category));

    public Task<List<Community>> OptionsAsync() => _db.QueryAsync(
        "SELECT Id, Name, Category FROM dbo.Communities ORDER BY Name",
        r => new Community { Id = r.Int("Id"), Name = r.Str("Name"), Category = r.Str("Category") });

    public Task<Community?> GetByIdAsync(int id) =>
        _db.QuerySingleAsync(Select + "WHERE c.Id = @id", Map, ("@id", id));

    public Task<List<CommunityImage>> GetImagesAsync(int communityId) => _db.QueryAsync(
        "SELECT Id, CommunityId, ImageUrl, Caption, CreatedAt FROM dbo.CommunityImages WHERE CommunityId = @id ORDER BY CreatedAt DESC, Id DESC",
        r => new CommunityImage
        {
            Id = r.Int("Id"), CommunityId = r.Int("CommunityId"), ImageUrl = r.Str("ImageUrl"),
            Caption = r.StrN("Caption"), CreatedAt = r.Date("CreatedAt"),
        }, ("@id", communityId));

    public Task<int> CreateAsync(Community c) => _db.ScalarIntAsync(
        @"INSERT INTO dbo.Communities (Name, Category, Country, ShortDescription, Description, CoverImageUrl, CreatedAt)
          OUTPUT INSERTED.Id VALUES (@n, @cat, @country, @s, @d, @img, @now)",
        ("@n", c.Name), ("@cat", c.Category), ("@country", c.Country), ("@s", c.ShortDescription), ("@d", c.Description), ("@img", c.CoverImageUrl));

    public Task UpdateAsync(Community c) => _db.ExecuteAsync(
        @"UPDATE dbo.Communities SET Name = @n, Category = @cat, Country = @country, ShortDescription = @s,
                 Description = @d, CoverImageUrl = @img WHERE Id = @id",
        ("@n", c.Name), ("@cat", c.Category), ("@country", c.Country), ("@s", c.ShortDescription), ("@d", c.Description),
        ("@img", c.CoverImageUrl), ("@id", c.Id));

    // Фото галереи удаляются каскадно, у публикаций сообщество становится пустым (SET NULL).
    public async Task<bool> DeleteAsync(int id)
    {
        if (await _db.ScalarIntAsync("SELECT COUNT(*) FROM dbo.Meetings WHERE CommunityId = @id", ("@id", id)) > 0) return false;
        await _db.ExecuteAsync("DELETE FROM dbo.Communities WHERE Id = @id", ("@id", id));
        return true;
    }

    public Task AddImageAsync(int communityId, string url, string? caption) => _db.ExecuteAsync(
        "INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (@c, @u, @t)",
        ("@c", communityId), ("@u", url), ("@t", caption));
}
