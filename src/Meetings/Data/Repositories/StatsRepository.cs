namespace Meetings.Data.Repositories;

public record SiteStats(int Users, int Organizers, int Communities, int UpcomingMeetings, int Registrations,
    int Articles, int Facts, int Tags, int Favorites, int OpenReports);

public interface IStatsRepository
{
    Task<SiteStats> GetAsync();
}

/// <summary>Сводка для админки одним запросом.</summary>
public class StatsRepository : IStatsRepository
{
    private readonly DatabaseConnection _db;
    public StatsRepository(DatabaseConnection db) => _db = db;

    public async Task<SiteStats> GetAsync() => (await _db.QueryAsync(
        @"SELECT (SELECT COUNT(*) FROM dbo.Users WHERE IsDeleted = 0) AS Users,
                 (SELECT COUNT(*) FROM dbo.Users WHERE IsDeleted = 0 AND Role = N'Organizer') AS Organizers,
                 (SELECT COUNT(*) FROM dbo.Communities) AS Communities,
                 (SELECT COUNT(*) FROM dbo.Meetings WHERE EventDate >= @now AND IsHidden = 0) AS UpcomingMeetings,
                 (SELECT COUNT(*) FROM dbo.Registrations) AS Registrations,
                 (SELECT COUNT(*) FROM dbo.CultureArticles) AS Articles,
                 (SELECT COUNT(*) FROM dbo.DailyFacts) AS Facts,
                 (SELECT COUNT(*) FROM dbo.Tags) AS Tags,
                 (SELECT COUNT(*) FROM dbo.Favorites) AS Favorites,
                 (SELECT COUNT(*) FROM dbo.Reports WHERE Status = N'Open') AS OpenReports",
        r => new SiteStats(r.Int("Users"), r.Int("Organizers"), r.Int("Communities"), r.Int("UpcomingMeetings"),
            r.Int("Registrations"), r.Int("Articles"), r.Int("Facts"), r.Int("Tags"), r.Int("Favorites"), r.Int("OpenReports")))).First();
}
