using Meetings.Models;

namespace Meetings.Data.Repositories;

public interface ITagRepository
{
    Task<List<Tag>> PopularAsync(int count, string? country);
    Task<List<Tag>> AllAsync();
    Task<Tag?> GetByIdAsync(int id);
    Task<List<int>> IdsForMeetingAsync(int meetingId);
    Task SetForMeetingAsync(int meetingId, IEnumerable<int> tagIds, IEnumerable<string> newNames);
    Task<bool> CreateAsync(string name);
    Task DeleteAsync(int id);
}

public class TagRepository : ITagRepository
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private readonly DatabaseConnection _db;
    public TagRepository(DatabaseConnection db) => _db = db;

    /// <summary>Теги ближайших мероприятий, самые частые первыми. Страна фильтрует через сообщество мероприятия.</summary>
    public Task<List<Tag>> PopularAsync(int count, string? country) => _db.QueryAsync(
        @"SELECT TOP (@n) t.Id, t.Name, COUNT(*) AS Cnt
          FROM dbo.Tags t
          JOIN dbo.MeetingTags mt ON mt.TagId = t.Id
          JOIN dbo.Meetings m ON m.Id = mt.MeetingId
          JOIN dbo.Communities c ON c.Id = m.CommunityId
          WHERE m.EventDate >= @now AND m.IsHidden = 0 AND (@country IS NULL OR c.Country = @country)
          GROUP BY t.Id, t.Name
          ORDER BY COUNT(*) DESC, t.Name",
        r => new Tag { Id = r.Int("Id"), Name = r.Str("Name"), Count = r.Int("Cnt") },
        ("@n", count), ("@country", country));

    public Task<List<Tag>> AllAsync() => _db.QueryAsync(
        @"SELECT t.Id, t.Name, (SELECT COUNT(*) FROM dbo.MeetingTags mt WHERE mt.TagId = t.Id) AS Cnt
          FROM dbo.Tags t ORDER BY t.Name",
        r => new Tag { Id = r.Int("Id"), Name = r.Str("Name"), Count = r.Int("Cnt") });

    public Task<Tag?> GetByIdAsync(int id) => _db.QuerySingleAsync(
        "SELECT Id, Name FROM dbo.Tags WHERE Id = @id", r => new Tag { Id = r.Int("Id"), Name = r.Str("Name") }, ("@id", id));

    public Task<List<int>> IdsForMeetingAsync(int meetingId) => _db.QueryAsync(
        "SELECT TagId FROM dbo.MeetingTags WHERE MeetingId = @m", r => r.Int("TagId"), ("@m", meetingId));

    /// <summary>Заменяет теги мероприятия: выбранные из списка плюс новые, которые создаются при необходимости.</summary>
    public async Task SetForMeetingAsync(int meetingId, IEnumerable<int> tagIds, IEnumerable<string> newNames)
    {
        var ids = tagIds.Distinct().ToList();
        foreach (var name in newNames)
        {
            var id = await _db.ScalarIntAsync(
                @"IF NOT EXISTS (SELECT 1 FROM dbo.Tags WHERE Name = @n) INSERT INTO dbo.Tags (Name) VALUES (@n);
                  SELECT Id FROM dbo.Tags WHERE Name = @n;", ("@n", name));
            if (id > 0) ids.Add(id);
        }
        await _db.ExecuteAsync("DELETE FROM dbo.MeetingTags WHERE MeetingId = @m", ("@m", meetingId));
        foreach (var tagId in ids.Distinct().Take(8))
            await _db.ExecuteAsync(
                @"INSERT INTO dbo.MeetingTags (MeetingId, TagId)
                  SELECT @m, Id FROM dbo.Tags WHERE Id = @t",
                ("@m", meetingId), ("@t", tagId));
    }

    public async Task<bool> CreateAsync(string name)
    {
        try { await _db.ExecuteAsync("INSERT INTO dbo.Tags (Name) VALUES (@n)", ("@n", name)); return true; }
        catch (Microsoft.Data.SqlClient.SqlException e) when (e.Number is UniqueIndexViolation or UniqueConstraintViolation) { return false; }
    }

    // Привязки к мероприятиям удаляются каскадно (FK_MeetingTags_Tags).
    public Task DeleteAsync(int id) => _db.ExecuteAsync("DELETE FROM dbo.Tags WHERE Id = @id", ("@id", id));
}
