using System.Net;
using System.Text;

namespace DebridLinkSharp.Tests;

// What the library sent. The body is read while the request is alive, the library disposes it afterwards.
internal sealed record SentRequest(HttpMethod Method, string Url, string? Authorization, string Accept, string? Body);

// Stands in for Debrid-Link, so that no test needs the network or an API key.
internal sealed class FakeApiHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    public const string BaseUrl = "https://debrid-link.com/api/v2/";

    public List<SentRequest> Requests { get; } = [];

    public DebridLinkClient Client(DebridLinkClientOptions? options = null)
    {
        return new DebridLinkClient(new HttpClient(this), "test-key", options);
    }

    public static string Success(string value)
    {
        return $$"""{"success":true,"value":{{value}}}""";
    }

    public static string Failure(string errorCode)
    {
        return $$"""{"success":false,"error":"{{errorCode}}"}""";
    }

    public static HttpResponseMessage Response(string body, HttpStatusCode status = HttpStatusCode.OK)
    {
        return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    // One body per request, in order. A request too many fails the test instead of looping forever.
    public static FakeApiHandler Returning(params string[] bodies)
    {
        var queue = new Queue<string>(bodies);

        return new FakeApiHandler((request, _) => queue.TryDequeue(out var body)
            ? Task.FromResult(Response(body))
            : throw new InvalidOperationException($"Unexpected request: {request.Method} {request.RequestUri}"));
    }

    public static FakeApiHandler ReturningValue(params string[] values)
    {
        return Returning([.. values.Select(Success)]);
    }

    public static FakeApiHandler ReturningStatus(HttpStatusCode status, string body)
    {
        return new FakeApiHandler((_, _) => Task.FromResult(Response(body, status)));
    }

    public static FakeApiHandler Throwing(Exception exception)
    {
        return new FakeApiHandler((_, _) => throw exception);
    }

    public static FakeApiHandler Hanging()
    {
        return new FakeApiHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.Infinite, token);
            return Response(Success("[]"));
        });
    }

    // Answers a removal with the ids of its path, like the API does. failingRequest counts from 1.
    public static FakeApiHandler Removing(int failingRequest = 0)
    {
        var count = 0;

        return new FakeApiHandler((request, _) =>
        {
            if (++count == failingRequest)
            {
                return Task.FromResult(Response(Failure("internalError")));
            }

            var ids = IdsOf(request.RequestUri!.AbsoluteUri).Select(id => $"\"{id}\"");
            return Task.FromResult(Response(Success($"[{string.Join(',', ids)}]")));
        });
    }

    // The ids in the path of a removal.
    public static IEnumerable<string> IdsOf(string url)
    {
        var path = url[(BaseUrl + "downloader/").Length..^"/remove".Length];
        return path.Split(',').Select(Uri.UnescapeDataString);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add(new SentRequest(request.Method, request.RequestUri!.AbsoluteUri, request.Headers.Authorization?.ToString(), request.Headers.Accept.ToString(), body));

        return await respond(request, cancellationToken);
    }
}
