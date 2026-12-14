using Meetings.Data;
using Meetings.Models;
using Meetings.Services;

namespace Meetings.Tests;

public class MapLinksTests
{
    [Fact]
    public void Yandex_EncodesAddress() =>
        Assert.Equal("https://yandex.ru/maps/?text=%D0%9C%D0%BE%D1%81%D0%BA%D0%B2%D0%B0%2C%20%D0%90%D1%80%D0%B1%D0%B0%D1%82%2C%2010",
            MapLinks.Yandex(" Москва, Арбат, 10 "));

    [Fact]
    public void Yandex_EmptyLocation_StillValidLink() => Assert.Equal("https://yandex.ru/maps/?text=", MapLinks.Yandex(null));

    [Fact]
    public void Yandex_CannotBreakOutOfQuery() =>
        Assert.DoesNotContain("&", MapLinks.Yandex("a&b=c#d").Replace("https://yandex.ru/maps/?text=", ""));
}

public class LikeTests
{
    [Theory]
    [InlineData("аниме", "%аниме%")]
    [InlineData("100%", "%100[%]%")]
    [InlineData("a_b", "%a[_]b%")]
    [InlineData("[k]", "%[[]k]%")]
    public void Like_EscapesWildcards(string input, string expected) => Assert.Equal(expected, input.Like());
}

public class ModelTests
{
    public ModelTests() => MoscowClock.Use();

    [Fact]
    public void Meeting_IsPast_ComparesWithSiteTime()
    {
        Assert.True(new Meeting { EventDate = AppClock.Now.AddMinutes(-1) }.IsPast);
        Assert.False(new Meeting { EventDate = AppClock.Now.AddHours(1) }.IsPast);
    }

    [Fact]
    public void User_CanRestore_Within30Days()
    {
        Assert.True(new User { IsDeleted = true, DeletedAt = AppClock.Now.AddDays(-29) }.CanRestore);
        Assert.False(new User { IsDeleted = true, DeletedAt = AppClock.Now.AddDays(-31) }.CanRestore);
        Assert.False(new User { IsDeleted = false, DeletedAt = AppClock.Now }.CanRestore);
        Assert.False(new User { IsDeleted = true, DeletedAt = null }.CanRestore);
    }

    [Fact]
    public void Categories_FindUnknown_ReturnsFallback()
    {
        Assert.Equal("cosplay", Categories.Find("Cosplay").Slug);
        Assert.Equal("misc", Categories.Find("Неизвестно").Slug);
        Assert.False(Categories.IsValid("Неизвестно"));
        Assert.True(Categories.All.All(c => Categories.IsValid(c.Key)));
    }

    [Fact]
    public void Countries_KnowsFour()
    {
        Assert.Equal(4, Countries.All.Count);
        Assert.Equal("Япония", Countries.Find("Japan")?.Label);
        Assert.Null(Countries.Find("Mars"));
        Assert.False(Countries.IsValid(null));
    }

    [Fact]
    public void ReportTargets_AllHaveRussianLabels()
    {
        Assert.Equal(4, ReportTargets.All.Count);
        Assert.All(ReportTargets.All, t => Assert.NotEqual(t, ReportTargets.Label(t)));
        Assert.Equal("Отзыв", ReportTargets.Label(ReportTargets.Review));
    }

    [Fact]
    public void Roles_ContainsAdmin() => Assert.Contains(Roles.Admin, Roles.All);
}
