namespace Meetings.Services;

/// <summary>
/// Время сайта. Сервер хостинга может стоять в другом часовом поясе, поэтому «сейчас»
/// считается в поясе из настройки Site:TimeZone (по умолчанию Москва), а не по часам сервера.
/// Это время передаётся и в SQL-запросы параметром @now вместо GETDATE().
/// </summary>
public static class AppClock
{
    private static TimeZoneInfo _zone = TimeZoneInfo.Local;

    public static void Configure(string? zoneId)
    {
        foreach (var id in new[] { zoneId, "Europe/Moscow", "Russian Standard Time" })
        {
            if (string.IsNullOrWhiteSpace(id)) continue;
            try { _zone = TimeZoneInfo.FindSystemTimeZoneById(id); return; }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
    }

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _zone);

    /// <summary>Время сайта (как хранится в базе) в UTC: для файлов календаря.</summary>
    public static DateTime ToUtc(DateTime siteTime) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(siteTime, DateTimeKind.Unspecified), _zone);
    public static DateTime Today => Now.Date;
}
