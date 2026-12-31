using DebridLinkSharp;

namespace Examples;

// The settings of the client: the options (BaseUrl and Timeout), your own HttpClient, and a CancellationToken for a single call.
public static class ClientOptionsExample
{
    public static void Run() => Settings.Run(RunAsync);

    public static async Task RunAsync(string apiKey)
    {
        // The options are checked when the client is created, and copied. An invalid value throws at once, not at the first call.
        try
        {
            _ = new DebridLinkClient(apiKey, new DebridLinkClientOptions { Timeout = TimeSpan.Zero });
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid options are refused when the client is created: {ex.Message}");
            Console.WriteLine();
        }

        // BaseUrl is where the requests go (default https://debrid-link.com/api/v2/), for example your own proxy. Timeout is how long one request may take (default 30 seconds).
        var options = new DebridLinkClientOptions
        {
            BaseUrl = new Uri("https://debrid-link.com/api/v2/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Your own HttpClient (a proxy, logging, IHttpClientFactory). The library does not dispose it.
        // Give it an infinite Timeout: if it has a shorter one than the options, the shorter one wins.
        using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        var client = new DebridLinkClient(http, apiKey, options);

        // A token for a single call: it is cancelled after 5 seconds.
        // That gives an OperationCanceledException, while the Timeout of the options gives a DebridLinkServiceException with the error Timeout.
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        try
        {
            var account = await client.Account.GetInfoAsync(cts.Token);

            Console.WriteLine($"{account.Username}, {account.AccountType}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Cancelled: the call took longer than 5 seconds.");
        }
        catch (DebridLinkServiceException ex) when (ex.Error == DebridLinkServiceError.Timeout)
        {
            Console.WriteLine($"Debrid-Link did not answer within {options.Timeout.TotalSeconds} seconds.");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}
