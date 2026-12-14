using System.Text;
using Meetings.Models;
using Meetings.Services;

namespace Meetings.Tests;

public class CalendarFileTests
{
    public CalendarFileTests() => MoscowClock.Use();

    private static Meeting Sample() => new()
    {
        Id = 42,
        Title = "Косплей-пикник; часть 2, финал",
        Description = "Берите пледы.\nБудет фотозона.",
        Location = "Москва, парк Горького",
        CommunityName = "Cosplay Moscow",
        EventDate = new DateTime(2026, 12, 20, 19, 0, 0),
    };

    private static string Build() => CalendarFile.Build(Sample(), "https://akari.example/Meeting/Details/42", new DateTime(2026, 12, 1, 9, 30, 0, DateTimeKind.Utc));

    /// <summary>Склеивает перенесённые строки обратно, как это делает календарь телефона.</summary>
    private static string Unfold(string ics) => ics.Replace("\r\n ", "");

    [Fact]
    public void Build_WritesStartInUtc()
    {
        var ics = Unfold(Build());
        // 19:00 по Москве = 16:00 UTC, встреча длится 2 часа
        Assert.Contains("DTSTART:20261220T160000Z\r\n", ics);
        Assert.Contains("DTEND:20261220T180000Z\r\n", ics);
        Assert.Contains("DTSTAMP:20261201T093000Z\r\n", ics);
    }

    [Fact]
    public void Build_HasTwoReminders()
    {
        var ics = Unfold(Build());
        Assert.Equal(2, ics.Split("BEGIN:VALARM").Length - 1);
        Assert.Contains("TRIGGER:-P1D\r\n", ics);
        Assert.Contains("TRIGGER:-PT1H\r\n", ics);
    }

    [Fact]
    public void Build_IsWellFormed()
    {
        var ics = Build();
        Assert.StartsWith("BEGIN:VCALENDAR\r\nVERSION:2.0\r\n", ics);
        Assert.EndsWith("END:VEVENT\r\nEND:VCALENDAR\r\n", ics);
        Assert.DoesNotContain("\n", ics.Replace("\r\n", ""));
        Assert.Contains("UID:meeting-42@akari", ics);
        Assert.Contains("SUMMARY:Косплей-пикник\; часть 2\\, финал", Unfold(ics));
    }

    [Fact]
    public void Build_NoLineLongerThan75Bytes()
    {
        foreach (var line in Build().Split("\r\n"))
            Assert.True(Encoding.UTF8.GetByteCount(line) <= 75, $"Слишком длинная строка: {line}");
    }

    [Theory]
    [InlineData("a;b,c", "a\;b\\,c")]
    [InlineData("C:\\путь", "C:\\\\путь")]
    [InlineData("строка 1\r\nстрока 2", "строка 1\\nстрока 2")]
    [InlineData(null, "")]
    public void Escape_FollowsRfc5545(string? input, string expected) => Assert.Equal(expected, CalendarFile.Escape(input));

    [Fact]
    public void Fold_DoesNotSplitCyrillicLetters()
    {
        var line = "DESCRIPTION:" + new string('ж', 100);
        var folded = CalendarFile.Fold(line);
        Assert.Equal(line, folded.Replace("\r\n ", ""));
        Assert.All(folded.Split("\r\n"), part => Assert.True(Encoding.UTF8.GetByteCount(part) <= 75));
    }

    [Fact]
    public void Fold_ShortLineUnchanged() => Assert.Equal("SUMMARY:Встреча", CalendarFile.Fold("SUMMARY:Встреча"));

    [Fact]
    public void FileName_UsesMeetingId() => Assert.Equal("akari-meeting-42.ics", CalendarFile.FileName(Sample()));
}
