using System.Text.RegularExpressions;
using Meetings.Services;

namespace Meetings.Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _service = new();

    [Fact]
    public void Hash_ThenVerify_Succeeds()
    {
        var hash = _service.Hash("sakura-2026");
        Assert.StartsWith("pbkdf2-sha256$", hash);
        Assert.True(_service.Verify("sakura-2026", hash));
    }

    [Fact]
    public void Verify_WrongPassword_Fails() =>
        Assert.False(_service.Verify("Sakura-2026", _service.Hash("sakura-2026")));

    [Fact]
    public void Hash_UsesNewSaltEachTime() =>
        Assert.NotEqual(_service.Hash("same"), _service.Hash("same"));

    [Theory]
    [InlineData("")]
    [InlineData("plain-text")]
    [InlineData("md5$1$2$3")]
    [InlineData("pbkdf2-sha256$abc$AAAA$AAAA")]
    [InlineData("pbkdf2-sha256$1000$не-base64$AAAA")]
    public void Verify_BrokenHash_ReturnsFalse(string stored) => Assert.False(_service.Verify("x", stored));
}

public class RecoveryCodesTests
{
    [Fact]
    public void Generate_HasFormatWithoutLookAlikes()
    {
        for (var i = 0; i < 50; i++)
        {
            var code = RecoveryCodes.Generate();
            Assert.Matches(new Regex("^[A-Z2-9]{4}-[A-Z2-9]{4}-[A-Z2-9]{4}$"), code);
            Assert.DoesNotContain('0', code);
            Assert.DoesNotContain('O', code);
            Assert.DoesNotContain('I', code);
            Assert.DoesNotContain('L', code);
            Assert.DoesNotContain('1', code);
        }
    }

    [Theory]
    [InlineData("k7qm 4xpa 9trw")]
    [InlineData("K7QM-4XPA-9TRW")]
    [InlineData(" k7qm-4xpa-9TRW ")]
    public void Normalize_IgnoresCaseSpacesAndDashes(string input) =>
        Assert.Equal("K7QM4XPA9TRW", RecoveryCodes.Normalize(input));

    [Fact]
    public void Normalize_Null_IsEmpty() => Assert.Equal("", RecoveryCodes.Normalize(null));
}

public class ResetTokensTests
{
    [Fact]
    public void Generate_IsUrlSafeAndUnique()
    {
        var tokens = Enumerable.Range(0, 100).Select(_ => ResetTokens.Generate()).ToList();
        Assert.Equal(100, tokens.Distinct().Count());
        Assert.All(tokens, t => Assert.Matches(new Regex("^[A-Za-z0-9_-]{43}$"), t));
    }

    [Fact]
    public void Hash_IsSha256HexAndStable()
    {
        var hash = ResetTokens.Hash("abc");
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", hash);
        Assert.Equal(64, ResetTokens.Hash(ResetTokens.Generate()).Length);
    }

    [Fact]
    public void Lifetime_IsOneHour() => Assert.Equal(TimeSpan.FromHours(1), ResetTokens.Lifetime);
}
