namespace DebridLinkSharp.Tests;

public class DebridLinkClientTests
{
    private const string Account = """{"username":"Amy"}""";

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public void TheOptionsDefaultToDebridLinkAndThirtySeconds()
    {
        var options = new DebridLinkClientOptions();

        Assert.Equal(FakeApiHandler.BaseUrl, options.BaseUrl.AbsoluteUri);
        Assert.Equal(TimeSpan.FromSeconds(30), options.Timeout);
    }

    [Fact]
    public void AClientCanBeCreatedWithoutAnHttpClient()
    {
        Assert.NotNull(new DebridLinkClient("test-key").Downloader);
        Assert.NotNull(new DebridLinkClient("test-key", new DebridLinkClientOptions()).Account);
    }

    [Fact]
    public void MissingArgumentsAreRejected()
    {
        Assert.Equal("options", Assert.Throws<ArgumentNullException>(() => new DebridLinkClient("test-key", null!)).ParamName);
        Assert.Equal("httpClient", Assert.Throws<ArgumentNullException>(() => new DebridLinkClient(null!, "test-key")).ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void AnEmptyApiKeyIsRejected(string? apiKey)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() => new DebridLinkClient(apiKey!));

        Assert.Equal("apiKey", exception.ParamName);
    }

    [Fact]
    public async Task TheApiKeyIsTrimmedAndSentAsABearerToken()
    {
        var handler = FakeApiHandler.ReturningValue(Account);

        await new DebridLinkClient(new HttpClient(handler), " test-key \n").Account.GetInfoAsync(Token);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("Bearer test-key", request.Authorization);
        Assert.Equal("application/json", request.Accept);
    }

    [Theory]
    [InlineData("https://proxy.test/api/v2")]
    [InlineData("https://proxy.test/api/v2/")]
    [InlineData("http://proxy.test/api/v2")]
    public async Task ThePathsAreAppendedToTheBaseUrl(string baseUrl)
    {
        var handler = FakeApiHandler.ReturningValue(Account);

        await handler.Client(new DebridLinkClientOptions { BaseUrl = new Uri(baseUrl) }).Account.GetInfoAsync(Token);

        Assert.Equal(baseUrl.TrimEnd('/') + "/account/infos", Assert.Single(handler.Requests).Url);
    }

    [Theory]
    [InlineData(null, UriKind.Absolute)]
    [InlineData("/api/v2/", UriKind.Relative)]
    [InlineData("ftp://proxy.test/api/v2/", UriKind.Absolute)]
    public void ABaseUrlThatIsNotAbsoluteHttpOrHttpsIsRejected(string? url, UriKind kind)
    {
        var options = new DebridLinkClientOptions { BaseUrl = url == null ? null! : new Uri(url, kind) };

        var exception = Assert.Throws<ArgumentException>(() => new DebridLinkClient("test-key", options));

        Assert.Equal("BaseUrl", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5000)]
    public void ATimeoutThatIsNotPositiveIsRejected(int milliseconds)
    {
        var options = new DebridLinkClientOptions { Timeout = TimeSpan.FromMilliseconds(milliseconds) };

        var exception = Assert.Throws<ArgumentException>(() => new DebridLinkClient("test-key", options));

        Assert.Equal("Timeout", exception.ParamName);
    }

    [Fact]
    public async Task ATimeoutCanBeAsLongAsACancellationCanWait()
    {
        var longest = TimeSpan.FromMilliseconds(uint.MaxValue - 1);
        var client = FakeApiHandler.ReturningValue(Account).Client(new DebridLinkClientOptions { Timeout = longest });

        Assert.Equal("Amy", (await client.Account.GetInfoAsync(Token)).Username);

        foreach (var tooLong in new[] { longest + TimeSpan.FromMilliseconds(1), TimeSpan.MaxValue })
        {
            var exception = Assert.Throws<ArgumentException>(() => new DebridLinkClient("test-key", new DebridLinkClientOptions { Timeout = tooLong }));

            Assert.Equal("Timeout", exception.ParamName);
        }
    }

    [Fact]
    public async Task AnInfiniteTimeoutIsAllowed()
    {
        var client = FakeApiHandler.ReturningValue(Account).Client(new DebridLinkClientOptions { Timeout = Timeout.InfiniteTimeSpan });

        Assert.Equal("Amy", (await client.Account.GetInfoAsync(Token)).Username);
    }

    [Fact]
    public async Task ChangingTheOptionsLaterHasNoEffect()
    {
        var options = new DebridLinkClientOptions { BaseUrl = new Uri("https://first.test/") };
        var handler = FakeApiHandler.ReturningValue(Account);
        var client = handler.Client(options);

        options.BaseUrl = new Uri("https://second.test/");
        await client.Account.GetInfoAsync(Token);

        Assert.Equal("https://first.test/account/infos", Assert.Single(handler.Requests).Url);
    }
}