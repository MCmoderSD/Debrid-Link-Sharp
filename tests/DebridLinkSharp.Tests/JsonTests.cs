using System.Text.Json;
using DebridLinkSharp.Internal;
using DebridLinkSharp.Models.Account;
using DebridLinkSharp.Models.Downloader;

namespace DebridLinkSharp.Tests;

// The converters: what they refuse, and that a model can be written and read again.
public class JsonTests
{
    private static DebridLinkJsonContext Context => DebridLinkJsonContext.Default;

    [Fact]
    public void AnAccountIsWrittenTheWayItIsRead()
    {
        var account = new AccountInfo
        {
            PremiumLeft = TimeSpan.FromDays(42),
            Settings = new AccountSettings { Cdn = Cdn.Direct, TwoFactorType = TwoFactorType.Otp, IpVersion = IpVersion.IPv4 }
        };

        var json = JsonSerializer.Serialize(account, Context.AccountInfo);
        var read = JsonSerializer.Deserialize(json, Context.AccountInfo)!;

        Assert.Contains("\"premiumLeft\":3628800", json);
        Assert.Contains("\"cdn\":\"direct\"", json);
        Assert.Contains("\"twofaType\":\"otp\"", json);
        Assert.Contains("\"ipVersion\":\"v4\"", json);
        Assert.Equal(account.PremiumLeft, read.PremiumLeft);
        Assert.Equal(Cdn.Direct, read.Settings.Cdn);
        Assert.Equal(TwoFactorType.Otp, read.Settings.TwoFactorType);
        Assert.Equal(IpVersion.IPv4, read.Settings.IpVersion);
    }

    // A new value of an enum without a name for the API would come back as Unknown.
    [Fact]
    public void EveryValueOfTheEnumsSurvivesWritingAndReading()
    {
        foreach (var cdn in Enum.GetValues<Cdn>())
        {
            var json = JsonSerializer.Serialize(new AccountSettings { Cdn = cdn }, Context.AccountSettings);
            Assert.Equal(cdn, JsonSerializer.Deserialize(json, Context.AccountSettings)!.Cdn);
        }

        foreach (var type in Enum.GetValues<TwoFactorType>())
        {
            var json = JsonSerializer.Serialize(new AccountSettings { TwoFactorType = type }, Context.AccountSettings);
            Assert.Equal(type, JsonSerializer.Deserialize(json, Context.AccountSettings)!.TwoFactorType);
        }

        foreach (var version in Enum.GetValues<IpVersion>())
        {
            var json = JsonSerializer.Serialize(new AccountSettings { IpVersion = version }, Context.AccountSettings);
            Assert.Equal(version, JsonSerializer.Deserialize(json, Context.AccountSettings)!.IpVersion);
        }

        foreach (var type in Enum.GetValues<HostType>())
        {
            var json = JsonSerializer.Serialize(new DownloaderHost[] { new() { Type = type } }, Context.DownloaderHostArray);
            Assert.Equal(type, JsonSerializer.Deserialize(json, Context.DownloaderHostArray)![0].Type);
        }
    }

    [Theory]
    [InlineData("\"CloudFlare\"", Cdn.Cloudflare)]
    [InlineData("\"new-cdn\"", Cdn.Unknown)]
    [InlineData("null", Cdn.Unknown)]
    [InlineData("5", Cdn.Unknown)]
    [InlineData("""{"a":[1]}""", Cdn.Unknown)]
    public void AValueThatIsNotKnownIsReadAsUnknown(string value, Cdn expected)
    {
        var settings = JsonSerializer.Deserialize($$"""{"cdn":{{value}},"https":true}""", Context.AccountSettings)!;

        Assert.Equal(expected, settings.Cdn);
        Assert.True(settings.Https);
    }

    [Fact]
    public void EveryHosterHasExactlyOneName()
    {
        var hosters = Enum.GetValues<Hoster>().Where(hoster => hoster != Hoster.Unknown);

        Assert.Equal(hosters.Order(), HosterNames.Table.Select(entry => entry.Value).Order());
        Assert.Equal(HosterNames.Table.Length, HosterNames.Table.Select(entry => entry.Wire).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Theory]
    [InlineData("RAPIDGATOR", Hoster.RapidGator)]
    [InlineData("_other_", Hoster.Other)]
    [InlineData("1fichier", Hoster.OneFichier)]
    [InlineData("new-host", Hoster.Unknown)]
    public void TheNameOfAHosterIsReadWithoutRegardToCase(string name, Hoster expected)
    {
        Assert.Equal(expected, HosterNames.Parse(name));
    }

    [Fact]
    public void ALinkIsWrittenTheWayItIsRead()
    {
        var link = new DownloaderLink { Id = "a", Host = Hoster.Mega, Created = DateTimeOffset.FromUnixTimeSeconds(1798733690) };

        var json = JsonSerializer.Serialize(link, Context.DownloaderLink);
        var read = JsonSerializer.Deserialize(json, Context.DownloaderLink)!;

        Assert.Contains("\"host\":\"mega\"", json);
        Assert.Contains("\"created\":1798733690", json);
        Assert.Equal(Hoster.Mega, read.Host);
        Assert.Equal(link.Created, read.Created);
    }

    [Fact]
    public void LimitsAreWrittenTheWayTheyAreRead()
    {
        var limits = new DownloaderLimits
        {
            UsagePercent = 7.5,
            NextReset = TimeSpan.FromSeconds(60),
            Hosters = [new HosterLimit { Hoster = Hoster.Mega, DaySize = new Limit { Current = 1, Value = 2 } }]
        };

        var json = JsonSerializer.Serialize(limits, Context.DownloaderLimits);
        var read = JsonSerializer.Deserialize(json, Context.DownloaderLimits)!;

        Assert.Contains("\"usagePercent\":{\"current\":7.5,\"value\":100}", json);
        Assert.Contains("\"nextResetSeconds\":{\"current\":-1,\"value\":60}", json);
        Assert.Contains("\"name\":\"mega\"", json);
        Assert.Equal(7.5, read.UsagePercent);
        Assert.Equal(limits.NextReset, read.NextReset);
        Assert.Equal(2, Assert.Single(read.Hosters).DaySize.Value);
    }

    [Theory]
    [InlineData("\"5\"")]
    [InlineData("1.5")]
    [InlineData("null")]
    [InlineData("9223372036854775807")]
    public void ADurationThatIsNotAWholeNumberOfSecondsInRangeIsRejected(string value)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize($$"""{"premiumLeft":{{value}}}""", Context.AccountInfo));
    }

    [Theory]
    [InlineData("\"5\"")]
    [InlineData("1.5")]
    [InlineData("null")]
    [InlineData("253402300800")]
    public void APointInTimeThatIsNotAWholeNumberOfSecondsInRangeIsRejected(string value)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize($$"""{"created":{{value}}}""", Context.DownloaderLink));
    }

    [Theory]
    [InlineData("5")]
    [InlineData("null")]
    [InlineData("""{"current":"x"}""")]
    [InlineData("""{"value":true}""")]
    public void ALimitThatIsNotAPairOfNumbersIsRejected(string value)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize($$"""{"usagePercent":{{value}}}""", Context.DownloaderLimits));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize($$"""{"nextResetSeconds":{{value}}}""", Context.DownloaderLimits));
    }

    [Theory]
    [InlineData("{}", 0)]
    [InlineData("""{"extra":{"a":[1,2]},"value":100,"current":7.5}""", 7.5)]
    public void TheUsageIsTheCurrentNumber(string value, double expected)
    {
        var limits = JsonSerializer.Deserialize($$"""{"usagePercent":{{value}},"hosters":[]}""", Context.DownloaderLimits)!;

        Assert.Equal(expected, limits.UsagePercent);
    }

    [Fact]
    public void AResetWithoutAValueIsZero()
    {
        var limits = JsonSerializer.Deserialize("""{"nextResetSeconds":{"current":-1}}""", Context.DownloaderLimits)!;

        Assert.Equal(TimeSpan.Zero, limits.NextReset);
    }

    [Theory]
    [InlineData("1e300")]
    [InlineData("1e999")]
    public void AResetOutOfRangeIsRejected(string seconds)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize($$"""{"nextResetSeconds":{"value":{{seconds}} } }""", Context.DownloaderLimits));
    }

    // The serializer never hands an unfinished object to a converter, so it is called directly.
    [Fact]
    public void AnUnfinishedLimitIsRejected()
    {
        Assert.Throws<JsonException>(() =>
        {
            var reader = new Utf8JsonReader("{\"current\":1,"u8, isFinalBlock: false, state: default);
            reader.Read();
            new UsagePercentConverter().Read(ref reader, typeof(double), JsonSerializerOptions.Default);
        });
    }
}
