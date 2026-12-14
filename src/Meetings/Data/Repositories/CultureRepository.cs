using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface ICultureRepository
{
    Task<List<CultureArticle>> ListAsync(string? category, string? country, int? count = null);
    Task<List<CultureArticle>> SearchAsync(string? search, string? country);
    Task<CultureArticle?> GetByIdAsync(int id);
    Task<List<CultureArticle>> RelatedAsync(int id, string category, int count);
    Task<int> CreateAsync(CultureArticle article);
    Task UpdateAsync(CultureArticle article);
    Task DeleteAsync(int id);
}

public class CultureRepository : ICultureRepository
{
    private const string Columns = "Id, Title, Category, Country, Content, CoverImageUrl, CreatedAt";
    private readonly DatabaseConnection _db;
    public CultureRepository(DatabaseConnection db) => _db = db;

    private static CultureArticle Map(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), Title = r.Str("Title"), Category = r.Str("Category"), Country = r.Str("Country"), Content = r.Str("Content"),
        CoverImageUrl = r.Str("CoverImageUrl"), CreatedAt = r.Date("CreatedAt"),
    };

    public Task<List<CultureArticle>> ListAsync(string? category, string? country, int? count = null) => _db.QueryAsync(
        $@"SELECT TOP (@n) {Columns} FROM dbo.CultureArticles
           WHERE (@cat IS NULL OR Category = @cat) AND (@country IS NULL OR Country = @country)
           ORDER BY CreatedAt DESC, Id", Map,
        ("@n", count ?? 500), ("@cat", string.IsNullOrWhiteSpace(category) ? null : category), ("@country", country));

    public Task<List<CultureArticle>> SearchAsync(string? search, string? country) => _db.QueryAsync(
        $@"SELECT {Columns} FROM dbo.CultureArticles
           WHERE (@country IS NULL OR Country = @country) AND (@q IS NULL OR Title LIKE @q OR Content LIKE @q)
           ORDER BY CreatedAt DESC, Id", Map,
        ("@country", country), ("@q", string.IsNullOrWhiteSpace(search) ? null : search.Trim().Like()));

    public Task<CultureArticle?> GetByIdAsync(int id) =>
        _db.QuerySingleAsync($"SELECT {Columns} FROM dbo.CultureArticles WHERE Id = @id", Map, ("@id", id));

    public Task<int> CreateAsync(CultureArticle a) => _db.ScalarIntAsync(
        @"INSERT INTO dbo.CultureArticles (Title, Category, Country, Content, CoverImageUrl, CreatedAt)
          OUTPUT INSERTED.Id VALUES (@t, @cat, @country, @c, @img, @now)",
        ("@t", a.Title), ("@cat", a.Category), ("@country", a.Country), ("@c", a.Content), ("@img", a.CoverImageUrl));

    public Task UpdateAsync(CultureArticle a) => _db.ExecuteAsync(
        @"UPDATE dbo.CultureArticles SET Title = @t, Category = @cat, Country = @country, Content = @c, CoverImageUrl = @img
          WHERE Id = @id",
        ("@t", a.Title), ("@cat", a.Category), ("@country", a.Country), ("@c", a.Content), ("@img", a.CoverImageUrl), ("@id", a.Id));

    public Task DeleteAsync(int id) => _db.ExecuteAsync("DELETE FROM dbo.CultureArticles WHERE Id = @id", ("@id", id));

    public Task<List<CultureArticle>> RelatedAsync(int id, string category, int count) => _db.QueryAsync(
        $@"SELECT TOP (@n) {Columns} FROM dbo.CultureArticles WHERE Id <> @id
           ORDER BY CASE WHEN Category = @cat THEN 0 ELSE 1 END, CreatedAt DESC", Map,
        ("@n", count), ("@id", id), ("@cat", category));
}
