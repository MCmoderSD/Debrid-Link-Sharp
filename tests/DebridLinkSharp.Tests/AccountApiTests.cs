using DebridLinkSharp.Models.Account;

namespace DebridLinkSharp.Tests;

public class AccountApiTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetInfoAsyncReadsEveryField()
    {
        var handler = FakeApiHandler.ReturningValue("""{"username":"Amy","email":"p**d@deb*******k","emailVerified":true,"accountType":2,"premiumLeft":3628800,"pts":500,"upgradeAccountUrl":"https://debrid-link.com/upgrade","registerDate":"2009-06-20","serverDetected":true,"avatarUrl":"https://img.debrid-link.com/a","settings":{"https":true,"themeDark":true,"hideOldLinks":true,"cdn":"cloudflare","twofaType":"otp","emailsNews":true,"emailsAccount":true,"emailsSupport":true,"ipVersion":"v4"}}""");

        var account = await handler.Client().Account.GetInfoAsync(Token);

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(FakeApiHandler.BaseUrl + "account/infos", request.Url);
        Assert.Null(request.Body);

        Assert.Equal("Amy", account.Username);
        Assert.Equal("p**d@deb*******k", account.Email);
        Assert.True(account.EmailVerified);
        Assert.Equal(AccountType.LifetimePremium, account.AccountType);
        Assert.Equal(TimeSpan.FromSeconds(3628800), account.PremiumLeft);
        Assert.Equal(500, account.Points);
        Assert.Equal("https://debrid-link.com/upgrade", account.UpgradeAccountUrl);
        Assert.Equal(new DateOnly(2009, 6, 20), account.RegisterDate);
        Assert.True(account.ServerDetected);
        Assert.Equal("https://img.debrid-link.com/a", account.AvatarUrl);

        var settings = account.Settings;
        Assert.True(settings.Https);
        Assert.True(settings.ThemeDark);
        Assert.True(settings.HideOldLinks);
        Assert.Equal(Cdn.Cloudflare, settings.Cdn);
        Assert.Equal(TwoFactorType.Otp, settings.TwoFactorType);
        Assert.True(settings.EmailsNews);
        Assert.True(settings.EmailsAccount);
        Assert.True(settings.EmailsSupport);
        Assert.Equal(IpVersion.IPv4, settings.IpVersion);
    }

    [Fact]
    public async Task MissingFieldsKeepTheirDefaults()
    {
        var account = await FakeApiHandler.ReturningValue("{}").Client().Account.GetInfoAsync(Token);

        Assert.Equal("", account.Username);
        Assert.Equal("", account.Email);
        Assert.Equal("https://debrid-link.com/premium", account.UpgradeAccountUrl);
        Assert.Equal("", account.AvatarUrl);
        Assert.Equal(AccountType.Free, account.AccountType);
        Assert.Equal(TimeSpan.Zero, account.PremiumLeft);
        Assert.Equal(Cdn.Unknown, account.Settings.Cdn);
        Assert.Equal(TwoFactorType.Unknown, account.Settings.TwoFactorType);
        Assert.Equal(IpVersion.Unknown, account.Settings.IpVersion);
    }
}
