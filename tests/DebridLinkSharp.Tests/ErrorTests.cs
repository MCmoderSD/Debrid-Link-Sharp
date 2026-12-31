using System.Net;
using System.Text.Json;

namespace DebridLinkSharp.Tests;

public class ErrorTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static async Task<DebridLinkServiceException> ServiceErrorOf(DebridLinkClient client)
    {
        return await Assert.ThrowsAsync<DebridLinkServiceException>(() => client.Account.GetInfoAsync(Token));
    }

    [Fact]
    public async Task AnAnswerThatIsNotJsonIsRejected()
    {
        var client = FakeApiHandler.ReturningStatus(HttpStatusCode.BadGateway, "<html>Bad gateway</html>").Client();

        var exception = await ServiceErrorOf(client);

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.Equal("Debrid-Link answered HTTP 502 with something that is not JSON.", exception.Message);
        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    [Theory]
    [InlineData("""{"success":true}""")]
    [InlineData("""{"success":true,"value":null}""")]
    [InlineData("""{"success":true,"value":[]}""")]
    public async Task ASuccessWithoutAUsableValueIsRejected(string body)
    {
        var exception = await ServiceErrorOf(FakeApiHandler.Returning(body).Client());

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("\"text\"")]
    [InlineData("""{"success":false}""")]
    [InlineData("""{"success":"true","error":5}""")]
    public async Task AnAnswerWithoutAnErrorCodeNamesTheHttpStatus(string body)
    {
        var client = FakeApiHandler.ReturningStatus(HttpStatusCode.ServiceUnavailable, body).Client();

        var exception = await Assert.ThrowsAsync<DebridLinkApiException>(() => client.Account.GetInfoAsync(Token));

        Assert.Equal("http503", exception.ErrorCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, exception.StatusCode);
    }

    [Fact]
    public async Task AFailureOfTheNetworkIsUnreachable()
    {
        var cause = new HttpRequestException("no route");

        var exception = await ServiceErrorOf(FakeApiHandler.Throwing(cause).Client());

        Assert.Equal(DebridLinkServiceError.Unreachable, exception.Error);
        Assert.Equal("Debrid-Link could not be reached: no route", exception.Message);
        Assert.Same(cause, exception.InnerException);
    }

    [Fact]
    public async Task TheTimeoutOfTheOptionsEndsARequest()
    {
        var client = FakeApiHandler.Hanging().Client(new DebridLinkClientOptions { Timeout = TimeSpan.FromMilliseconds(50) });

        AssertTimeout(await ServiceErrorOf(client));
    }

    [Fact]
    public async Task TheTimeoutOfTheHttpClientEndsARequest()
    {
        var httpClient = new HttpClient(FakeApiHandler.Hanging()) { Timeout = TimeSpan.FromMilliseconds(50) };
        var client = new DebridLinkClient(httpClient, "test-key", new DebridLinkClientOptions { Timeout = Timeout.InfiniteTimeSpan });

        AssertTimeout(await ServiceErrorOf(client));
    }

    [Fact]
    public async Task ACancellationOfTheCallerStaysACancellation()
    {
        using var source = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var handler = new FakeApiHandler(async (_, token) =>
        {
            await source.CancelAsync();
            await Task.Delay(Timeout.Infinite, token);
            return FakeApiHandler.Response("{}");
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => handler.Client().Account.GetInfoAsync(source.Token));
    }

    private static void AssertTimeout(DebridLinkServiceException exception)
    {
        Assert.Equal(DebridLinkServiceError.Timeout, exception.Error);
        Assert.Equal("Debrid-Link did not answer in time.", exception.Message);
        Assert.IsType<OperationCanceledException>(exception.InnerException, exactMatch: false);
    }
}
