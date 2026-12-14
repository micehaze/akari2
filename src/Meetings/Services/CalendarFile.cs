using System.Text;
using Meetings.Models;

namespace Meetings.Services;

/// <summary>
/// Файл .ics (RFC 5545) для кнопки «Добавить в календарь»: встреча с двумя напоминаниями,
/// за день и за час. Время пишется в UTC, телефон сам покажет его в своём поясе.
/// </summary>
public static class CalendarFile
{
    /// <summary>Длительность встречи по умолчанию: времени окончания в базе нет.</summary>
    public static readonly TimeSpan DefaultLength = TimeSpan.FromHours(2);

    public static string Build(Meeting m, string url, DateTime stampUtc)
    {
        var startUtc = AppClock.ToUtc(m.EventDate);
        var sb = new StringBuilder();
        void Line(string text) => sb.Append(Fold(text)).Append("\r\n");
        Line("BEGIN:VCALENDAR");
        Line("VERSION:2.0");
        Line("PRODID:-//AKARI//Meetings//RU");
        Line("CALSCALE:GREGORIAN");
        Line("METHOD:PUBLISH");
        Line("BEGIN:VEVENT");
        Line($"UID:meeting-{m.Id}@akari");
        Line($"DTSTAMP:{Utc(stampUtc)}");
        Line($"DTSTART:{Utc(startUtc)}");
        Line($"DTEND:{Utc(startUtc + DefaultLength)}");
        Line("SUMMARY:" + Escape(m.Title));
        Line("LOCATION:" + Escape(m.Location));
        Line("DESCRIPTION:" + Escape($"{m.Description}\n\nСообщество: {m.CommunityName}\n{url}"));
        Line("URL:" + url);
        foreach (var (trigger, text) in new[] { ("-P1D", "Завтра встреча"), ("-PT1H", "Через час встреча") })
        {
            Line("BEGIN:VALARM");
            Line("ACTION:DISPLAY");
            Line("DESCRIPTION:" + Escape($"{text}: {m.Title}"));
            Line("TRIGGER:" + trigger);
            Line("END:VALARM");
        }
        Line("END:VEVENT");
        Line("END:VCALENDAR");
        return sb.ToString();
    }

    public static string FileName(Meeting m) => $"akari-meeting-{m.Id}.ics";

    private static string Utc(DateTime utc) => utc.ToString("yyyyMMdd'T'HHmmss'Z'", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Экранирование текста по RFC 5545: обратная косая, точка с запятой, запятая, перевод строки.</summary>
    public static string Escape(string? text) => (text ?? "")
        .Replace("\\", "\\\\").Replace(";", "\\;").Replace(",", "\\,").Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\\n");

    /// <summary>Строки длиннее 75 байт переносятся: CRLF и пробел. Символы UTF-8 не разрываются.</summary>
    public static string Fold(string line)
    {
        var sb = new StringBuilder();
        var bytes = 0;
        foreach (var ch in line)
        {
            var size = Encoding.UTF8.GetByteCount(new[] { ch });
            if (bytes + size > 75) { sb.Append("\r\n "); bytes = 1; }
            sb.Append(ch);
            bytes += size;
        }
        return sb.ToString();
    }
}
