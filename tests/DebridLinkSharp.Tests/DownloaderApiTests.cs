using DebridLinkSharp.Models.Downloader;

namespace DebridLinkSharp.Tests;

public class DownloaderApiTests
{
    private const string Base = FakeApiHandler.BaseUrl + "downloader/";

    private const string Link = """{"id":"a1","name":"file.bin","url":"http://host.ext/file","downloadUrl":"https://dl.debrid.link/dl/a1","host":"rapidgator","size":125002,"chunk":8,"created":1798733690,"expired":true,"isProcessing":true}""";

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    // 24 characters each, like the ids of the API.
    private static string[] Ids(int count) => [.. Enumerable.Range(0, count).Select(i => $"id{i:D22}")];

    private static string Page(string links, int page, int next) =>
        $$"""{"success":true,"value":{{links}},"pagination":{"page":{{page}},"pages":3,"next":{{next}},"previous":{{page - 1}} } }""";

    [Fact]
    public async Task AddAsyncSendsTheLinkAndReadsEveryField()
    {
        var handler = FakeApiHandler.ReturningValue(Link);

        var link = Assert.Single(await handler.Client().Downloader.AddAsync("http://host.ext/file", cancellationToken: Token));

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal(Base + "add", request.Url);
        Assert.Equal("""{"url":"http://host.ext/file"}""", request.Body);

        Assert.Equal("a1", link.Id);
        Assert.Equal("file.bin", link.Name);
        Assert.Equal("http://host.ext/file", link.Url);
        Assert.Equal("https://dl.debrid.link/dl/a1", link.DownloadUrl);
        Assert.Equal(Hoster.RapidGator, link.Host);
        Assert.Equal(125002, link.Size);
        Assert.Equal(8, link.Chunk);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798733690), link.Created);
        Assert.True(link.Expired);
        Assert.True(link.IsProcessing);
    }

    [Fact]
    public async Task AddAsyncSendsThePasswordAndTheIpAndReadsAFolder()
    {
        var handler = FakeApiHandler.ReturningValue("""[{"id":"a"},{"id":"b"}]""");

        var links = await handler.Client().Downloader.AddAsync("u", "secret", "1.2.3.4", Token);

        Assert.Equal("""{"url":"u","password":"secret","ip":"1.2.3.4"}""", Assert.Single(handler.Requests).Body);
        Assert.Equal(["a", "b"], links.Select(link => link.Id));
    }

    [Fact]
    public async Task MissingFieldsOfALinkKeepTheirDefaults()
    {
        var link = Assert.Single(await FakeApiHandler.ReturningValue("{}").Client().Downloader.AddAsync("u", cancellationToken: Token));

        Assert.Equal("", link.Id);
        Assert.Equal("", link.Name);
        Assert.Equal("", link.Url);
        Assert.Equal("", link.DownloadUrl);
        Assert.Equal(Hoster.Unknown, link.Host);
    }

    [Theory]
    [InlineData("\"text\"")]
    [InlineData("[null]")]
    [InlineData("[5]")]
    public async Task AddAsyncRejectsAnAnswerThatIsNoLink(string value)
    {
        var client = FakeApiHandler.ReturningValue(value).Client();

        var exception = await Assert.ThrowsAsync<DebridLinkServiceException>(() => client.Downloader.AddAsync("u", cancellationToken: Token));

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task AddAsyncRejectsAnEmptyUrl(string? url)
    {
        var handler = FakeApiHandler.Returning();

        await Assert.ThrowsAnyAsync<ArgumentException>(() => handler.Client().Downloader.AddAsync(url!, cancellationToken: Token));

        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ListAsyncWithoutArgumentsAsksForTheList()
    {
        var handler = FakeApiHandler.ReturningValue("[]");

        var page = await handler.Client().Downloader.ListAsync(cancellationToken: Token);

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(Base + "list", request.Url);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task ListAsyncSendsEveryArgumentAndReadsThePagination()
    {
        var handler = FakeApiHandler.Returning(Page("""[{"id":"a b"}]""", 1, 2));

        var page = await handler.Client().Downloader.ListAsync(1, 20, "1.2.3.4", ["a b", "c,d"], Token);

        Assert.Equal(Base + "list?page=1&perPage=20&ip=1.2.3.4&ids=a%20b,c%2Cd", Assert.Single(handler.Requests).Url);
        Assert.Equal("a b", Assert.Single(page.Items).Id);
        Assert.Equal((1, 3, 2, 0), (page.Page, page.Pages, page.Next, page.Previous));
        Assert.True(page.HasNext);
        Assert.True(page.HasPrevious);
    }

    [Theory]
    [InlineData("""{"success":true,"value":[]}""")]
    [InlineData("""{"success":true,"value":[],"pagination":null}""")]
    [InlineData("""{"success":true,"value":[],"pagination":{}}""")]
    public async Task ListAsyncWithoutPaginationIsASinglePage(string body)
    {
        var page = await FakeApiHandler.Returning(body).Client().Downloader.ListAsync(cancellationToken: Token);

        Assert.Equal((0, 1, -1, -1), (page.Page, page.Pages, page.Next, page.Previous));
        Assert.False(page.HasNext);
        Assert.False(page.HasPrevious);
    }

    [Fact]
    public async Task ListAsyncAcceptsTheLargestValues()
    {
        var handler = FakeApiHandler.ReturningValue("[]");

        await handler.Client().Downloader.ListAsync(0, 500, ids: Ids(500), cancellationToken: Token);

        Assert.StartsWith(Base + "list?page=0&perPage=500&ids=", Assert.Single(handler.Requests).Url);
    }

    [Theory]
    [InlineData(-1, null)]
    [InlineData(null, 19)]
    [InlineData(null, 501)]
    public async Task ListAsyncRejectsAPageOrPageSizeOutOfRange(int? page, int? perPage)
    {
        var handler = FakeApiHandler.Returning();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => handler.Client().Downloader.ListAsync(page, perPage, cancellationToken: Token));

        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ListAsyncRejectsBadFilters()
    {
        var handler = FakeApiHandler.Returning();
        var downloader = handler.Client().Downloader;

        await Assert.ThrowsAsync<ArgumentException>(() => downloader.ListAsync(ip: " ", cancellationToken: Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.ListAsync(ids: [], cancellationToken: Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.ListAsync(ids: ["a", " "], cancellationToken: Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.ListAsync(ids: Ids(501), cancellationToken: Token));

        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("""{"success":true,"value":{}}""")]
    [InlineData("""{"success":true,"value":[null]}""")]
    [InlineData("""{"success":true,"value":[],"pagination":{"page":"x"}}""")]
    public async Task ListAsyncRejectsAnAnswerItCannotRead(string body)
    {
        var client = FakeApiHandler.Returning(body).Client();

        var exception = await Assert.ThrowsAsync<DebridLinkServiceException>(() => client.Downloader.ListAsync(cancellationToken: Token));

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
    }

    [Fact]
    public async Task ListAllAsyncReadsEveryPageAndLeavesOutDuplicates()
    {
        var handler = FakeApiHandler.Returning(
            Page("""[{"id":"a"},{"id":"b"}]""", 0, 1),
            Page("""[{"id":"b"},{"id":"c"}]""", 1, -1));

        var links = await handler.Client().Downloader.ListAllAsync("1.2.3.4", Token);

        Assert.Equal(["a", "b", "c"], links.Select(link => link.Id));
        Assert.Equal([Base + "list?page=0&perPage=500&ip=1.2.3.4", Base + "list?page=1&perPage=500&ip=1.2.3.4"], handler.Requests.Select(request => request.Url));
    }

    // The second page names itself, or an earlier one, as the next.
    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    public async Task ListAllAsyncStopsAtAPageThatDoesNotMoveForward(int next)
    {
        var handler = FakeApiHandler.Returning(Page("[]", 0, 1), Page("[]", 1, next));

        var exception = await Assert.ThrowsAsync<DebridLinkServiceException>(() => handler.Client().Downloader.ListAllAsync(cancellationToken: Token));

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task RemoveAsyncDeletesOneLink()
    {
        var handler = FakeApiHandler.Removing();

        var removed = await handler.Client().Downloader.RemoveAsync("a", Token);

        Assert.Equal(["a"], removed);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Delete, request.Method);
        Assert.Equal(Base + "a/remove", request.Url);
    }

    [Fact]
    public async Task RemoveAsyncEscapesTheIds()
    {
        var handler = FakeApiHandler.Removing();

        var removed = await handler.Client().Downloader.RemoveAsync(["a b", "c,d/e"], Token);

        Assert.Equal(Base + "a%20b,c%2Cd%2Fe/remove", Assert.Single(handler.Requests).Url);
        Assert.Equal(["a b", "c,d/e"], removed);
    }

    [Fact]
    public async Task RemoveAsyncAnswersWithTheIdsOfTheApi()
    {
        var client = FakeApiHandler.ReturningValue("""["x"]""").Client();

        Assert.Equal(["x"], await client.Downloader.RemoveAsync("a", Token));
    }

    [Fact]
    public async Task ManyIdsAreSplitIntoSeveralRequests()
    {
        var ids = Ids(1000);
        var handler = FakeApiHandler.Removing();

        var removed = await handler.Client().Downloader.RemoveAsync(ids, Token);

        Assert.Equal(ids, removed);
        Assert.Equal(ids, handler.Requests.SelectMany(request => FakeApiHandler.IdsOf(request.Url)));
        Assert.Equal(4, handler.Requests.Count);
        Assert.All(handler.Requests, request => Assert.InRange(request.Url.Length - FakeApiHandler.BaseUrl.Length, 1, 8000));
    }

    // "downloader/", both ids, the comma and "/remove": 3981 makes exactly 8000 characters.
    [Theory]
    [InlineData(3981, 1)]
    [InlineData(3982, 2)]
    public async Task ARequestPathHasAtMost8000Characters(int secondLength, int requests)
    {
        var handler = FakeApiHandler.Removing();

        await handler.Client().Downloader.RemoveAsync([new string('a', 4000), new string('b', secondLength)], Token);

        Assert.Equal(requests, handler.Requests.Count);
    }

    [Fact]
    public async Task AnIdThatIsTooLongOnItsOwnGetsItsOwnRequest()
    {
        var longId = new string('x', 9000);
        var handler = FakeApiHandler.Removing();

        var removed = await handler.Client().Downloader.RemoveAsync(["a", longId, "b"], Token);

        Assert.Equal(["a", longId, "b"], removed);
        Assert.Equal(3, handler.Requests.Count);
    }

    [Fact]
    public async Task AFailingRequestStopsTheRemoval()
    {
        var handler = FakeApiHandler.Removing(failingRequest: 2);

        await Assert.ThrowsAsync<InternalErrorException>(() => handler.Client().Downloader.RemoveAsync(Ids(1000), Token));

        Assert.Equal(2, handler.Requests.Count);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("[null]")]
    public async Task RemoveAsyncRejectsAnAnswerItCannotRead(string value)
    {
        var client = FakeApiHandler.ReturningValue(value).Client();

        var exception = await Assert.ThrowsAsync<DebridLinkServiceException>(() => client.Downloader.RemoveAsync("a", Token));

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
    }

    [Fact]
    public async Task RemoveAsyncRejectsBadIds()
    {
        var handler = FakeApiHandler.Returning();
        var downloader = handler.Client().Downloader;

        await Assert.ThrowsAsync<ArgumentNullException>(() => downloader.RemoveAsync((string)null!, Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.RemoveAsync(" ", Token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => downloader.RemoveAsync((IEnumerable<string>)null!, Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.RemoveAsync([], Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.RemoveAsync(["a", ""], Token));

        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RemoveAllAsyncListsTheLinksAndThenDeletesThem()
    {
        var handler = FakeApiHandler.ReturningValue("""[{"id":"a"},{"id":"b"}]""", """["a","b"]""");

        var removed = await handler.Client().Downloader.RemoveAllAsync(Token);

        Assert.Equal(["a", "b"], removed);
        Assert.Equal([HttpMethod.Get, HttpMethod.Delete], handler.Requests.Select(request => request.Method));
        Assert.Equal(Base + "a,b/remove", handler.Requests[1].Url);
    }

    [Fact]
    public async Task RemoveAllAsyncOfAnEmptyAccountDeletesNothing()
    {
        var handler = FakeApiHandler.ReturningValue("[]");

        Assert.Empty(await handler.Client().Downloader.RemoveAllAsync(Token));
        Assert.Equal(HttpMethod.Get, Assert.Single(handler.Requests).Method);
    }

    [Fact]
    public async Task RemoveAllAsyncDeletesNothingIfALinkHasNoId()
    {
        var handler = FakeApiHandler.ReturningValue("""[{"id":"a"},{}]""");

        await Assert.ThrowsAsync<ArgumentException>(() => handler.Client().Downloader.RemoveAllAsync(Token));

        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task GetHostsAsyncReadsEveryField()
    {
        var handler = FakeApiHandler.ReturningValue("""[{"name":"RapidGator","type":"host","status":1,"isFree":true,"domains":["rapidgator.net","rg.to"],"regexs":["rg"]},{}]""");

        var hosts = await handler.Client().Downloader.GetHostsAsync(cancellationToken: Token);

        Assert.Equal(Base + "hosts", Assert.Single(handler.Requests).Url);
        Assert.Equal(2, hosts.Count);

        var host = hosts[0];
        Assert.Equal("RapidGator", host.Name);
        Assert.Equal(Hoster.RapidGator, host.Hoster);
        Assert.Equal(HostType.Host, host.Type);
        Assert.Equal(1, host.Status);
        Assert.True(host.IsOnline);
        Assert.True(host.IsFree);
        Assert.Equal(["rapidgator.net", "rg.to"], host.Domains);
        Assert.Equal(["rg"], host.Regexs);

        var bare = hosts[1];
        Assert.Equal("", bare.Name);
        Assert.Equal(Hoster.Unknown, bare.Hoster);
        Assert.Equal(HostType.Unknown, bare.Type);
        Assert.False(bare.IsOnline);
        Assert.Empty(bare.Domains);
        Assert.Empty(bare.Regexs);
    }

    [Fact]
    public async Task GetHostsAsyncAsksForEveryTypeOnce()
    {
        var handler = FakeApiHandler.ReturningValue("[]");

        await handler.Client().Downloader.GetHostsAsync([HostType.Host, HostType.Stream, HostType.Host, HostType.Protect], Token);

        Assert.Equal(Base + "hosts?types=host,stream,protect", Assert.Single(handler.Requests).Url);
    }

    [Fact]
    public async Task GetHostsAsyncRejectsTypesThatCannotBeRequested()
    {
        var handler = FakeApiHandler.Returning();
        var downloader = handler.Client().Downloader;

        await Assert.ThrowsAsync<ArgumentException>(() => downloader.GetHostsAsync([], Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.GetHostsAsync([HostType.Unknown], Token));
        await Assert.ThrowsAsync<ArgumentException>(() => downloader.GetHostsAsync([HostType.Host, (HostType)99], Token));

        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task GetHostsAsyncRejectsAnEmptyEntry()
    {
        var client = FakeApiHandler.ReturningValue("[null]").Client();

        var exception = await Assert.ThrowsAsync<DebridLinkServiceException>(() => client.Downloader.GetHostsAsync(cancellationToken: Token));

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
    }

    [Theory]
    [InlineData(false, "limits")]
    [InlineData(true, "limits/all")]
    public async Task GetLimitsAsyncReadsEveryField(bool all, string path)
    {
        var handler = FakeApiHandler.ReturningValue("""{"usagePercent":{"current":7.52,"value":100},"nextResetSeconds":{"current":-1,"value":85942},"hosters":[{"name":"rapidgator","daySize":{"current":125000,"value":85899345920},"dayCount":{"current":1,"value":300}},{"name":"_other_"}]}""");

        var limits = await handler.Client().Downloader.GetLimitsAsync(all, Token);

        Assert.Equal(Base + path, Assert.Single(handler.Requests).Url);
        Assert.Equal(7.52, limits.UsagePercent);
        Assert.Equal(TimeSpan.FromSeconds(85942), limits.NextReset);
        Assert.Equal(2, limits.Hosters.Count);

        var own = limits.Hosters[0];
        Assert.Equal(Hoster.RapidGator, own.Hoster);
        Assert.Equal(125000L, own.DaySize.Current);
        Assert.Equal(85899345920L, own.DaySize.Value);
        Assert.Equal(1L, own.DayCount.Current);
        Assert.Equal(300L, own.DayCount.Value);

        var other = limits.Hosters[1];
        Assert.Equal(Hoster.Other, other.Hoster);
        Assert.Equal(0L, other.DaySize.Value);
        Assert.Equal(0L, other.DayCount.Value);
    }

    [Fact]
    public async Task LimitsWithoutHostsAreEmpty()
    {
        var limits = await FakeApiHandler.ReturningValue("{}").Client().Downloader.GetLimitsAsync(cancellationToken: Token);

        Assert.Empty(limits.Hosters);
        Assert.Equal(0, limits.UsagePercent);
        Assert.Equal(TimeSpan.Zero, limits.NextReset);
    }

    [Fact]
    public void GetGivesTheOwnLimitOrElseTheOneOfOther()
    {
        var mega = new HosterLimit { Hoster = Hoster.Mega };
        var other = new HosterLimit { Hoster = Hoster.Other };
        var limits = new DownloaderLimits { Hosters = [mega, other] };

        Assert.Same(mega, limits.Get(Hoster.Mega));
        Assert.Same(other, limits.Get(Hoster.RapidGator));
        Assert.Same(other, limits.Get(Hoster.Other));
        Assert.Null(limits.Get(Hoster.Unknown));

        var withoutOther = new DownloaderLimits { Hosters = [mega] };

        Assert.Null(withoutOther.Get(Hoster.RapidGator));
        Assert.Null(withoutOther.Get(Hoster.Other));
    }
}
