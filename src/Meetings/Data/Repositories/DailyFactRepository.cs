using Meetings.Models;
using Microsoft.Data.SqlClient;

namespace Meetings.Data.Repositories;

public interface IDailyFactRepository
{
    Task<DailyFact?> GetForDateAsync(DateTime date);
    Task<List<DailyFact>> ListAsync();
    Task<DailyFact?> GetByIdAsync(int id);
    Task<int> CreateAsync(DailyFact fact);
    Task UpdateAsync(DailyFact fact);
    Task DeleteAsync(int id);
}

public class DailyFactRepository : IDailyFactRepository
{
    private const string Columns = "Id, Title, Content, Category, ImageUrl, DisplayDate";
    private readonly DatabaseConnection _db;
    public DailyFactRepository(DatabaseConnection db) => _db = db;

    private static DailyFact Map(SqlDataReader r) => new()
    {
        Id = r.Int("Id"), Title = r.Str("Title"), Content = r.Str("Content"), Category = r.Str("Category"),
        ImageUrl = r.StrN("ImageUrl"), DisplayDate = r.DateN("DisplayDate"),
    };

    /// <summary>
    /// Факт на дату закрепляется при первом запросе дня. Выбирается не показанный ни разу,
    /// затем показанный раньше всех: так факт не повторится, пока не пройдёт весь набор.
    /// </summary>
    public Task<DailyFact?> GetForDateAsync(DateTime date) => _db.QuerySingleAsync($@"
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;
        DECLARE @id INT;
        SELECT @id = Id FROM dbo.DailyFacts WITH (UPDLOCK, HOLDLOCK) WHERE DisplayDate = @d;
        IF @id IS NULL
        BEGIN
            SELECT TOP (1) @id = Id FROM dbo.DailyFacts WITH (UPDLOCK, HOLDLOCK)
            ORDER BY CASE WHEN DisplayDate IS NULL THEN 0 ELSE 1 END, DisplayDate, NEWID();
            UPDATE dbo.DailyFacts SET DisplayDate = @d WHERE Id = @id;
        END;
        COMMIT TRANSACTION;
        SELECT {Columns} FROM dbo.DailyFacts WHERE Id = @id;", Map, ("@d", date.Date));

    /// <summary>Сначала ни разу не показанные, затем по дате показа, свежие выше.</summary>
    public Task<List<DailyFact>> ListAsync() => _db.QueryAsync(
        $"SELECT {Columns} FROM dbo.DailyFacts ORDER BY CASE WHEN DisplayDate IS NULL THEN 0 ELSE 1 END, DisplayDate DESC, Id DESC", Map);

    public Task<DailyFact?> GetByIdAsync(int id) =>
        _db.QuerySingleAsync($"SELECT {Columns} FROM dbo.DailyFacts WHERE Id = @id", Map, ("@id", id));

    public Task<int> CreateAsync(DailyFact f) => _db.ScalarIntAsync(
        "INSERT INTO dbo.DailyFacts (Title, Content, Category, ImageUrl) OUTPUT INSERTED.Id VALUES (@t, @c, @cat, @img)",
        ("@t", f.Title), ("@c", f.Content), ("@cat", f.Category), ("@img", f.ImageUrl));

    public Task UpdateAsync(DailyFact f) => _db.ExecuteAsync(
        "UPDATE dbo.DailyFacts SET Title = @t, Content = @c, Category = @cat, ImageUrl = @img WHERE Id = @id",
        ("@t", f.Title), ("@c", f.Content), ("@cat", f.Category), ("@img", f.ImageUrl), ("@id", f.Id));

    public Task DeleteAsync(int id) => _db.ExecuteAsync("DELETE FROM dbo.DailyFacts WHERE Id = @id", ("@id", id));
}
