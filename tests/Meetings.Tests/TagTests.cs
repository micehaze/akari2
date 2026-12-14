using Meetings.Models;

namespace Meetings.Tests;

public class TagTests
{
    [Fact]
    public void ParseList_ReadsIdAndName()
    {
        var tags = Tag.ParseList("1:аниме|2:k-pop");
        Assert.Equal(2, tags.Count);
        Assert.Equal(1, tags[0].Id);
        Assert.Equal("аниме", tags[0].Name);
        Assert.Equal("k-pop", tags[1].Name);
    }

    [Fact]
    public void ParseList_KeepsColonInsideName()
    {
        var tag = Assert.Single(Tag.ParseList("7:re:zero"));
        Assert.Equal(7, tag.Id);
        Assert.Equal("re:zero", tag.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("мусор")]
    [InlineData("x:имя|:пусто")]
    public void ParseList_SkipsBrokenParts(string? raw) => Assert.Empty(Tag.ParseList(raw));

    [Fact]
    public void ParseNames_CleansDuplicatesAndShortTags()
    {
        var names = Tag.ParseNames(" #Аниме, аниме ,a, Косплей,, ты|я ");
        Assert.Equal(new[] { "аниме", "косплей" }, names);
    }

    [Fact]
    public void ParseNames_TakesAtMostFive()
    {
        Assert.Equal(5, Tag.ParseNames("aa, bb, cc, dd, ee, ff, gg").Count);
    }

    [Fact]
    public void ParseNames_RejectsTooLong()
    {
        Assert.Empty(Tag.ParseNames(new string('я', 31)));
        Assert.Single(Tag.ParseNames(new string('я', 30)));
    }
}
