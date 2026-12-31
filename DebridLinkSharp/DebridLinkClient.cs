using DebridLinkSharp.Api;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp;

/// <summary>
/// A client for the Debrid-Link API v2.
/// </summary>
/// <remarks>A client does not change after it is created, so one instance can be reused for many requests and from several threads.</remarks>
/// <example>
/// <code>
/// var client = new DebridLinkClient(apiKey);
///
/// foreach (DownloaderLink link in await client.Downloader.AddAsync("https://hoster.example/file/abc"))
/// {
///     Console.WriteLine($"{link.Name}: {link.DownloadUrl}");
/// }
/// </code>
/// </example>
public sealed class DebridLinkClient
{
    private static readonly HttpClient SharedClient = new() { Timeout = Timeout.InfiniteTimeSpan };

    /// <summary>
    /// Creates a client with the default options and a shared <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="apiKey">A private API key (https://debrid-link.com/webapp/apikey) or an OAuth2 access token. Whitespace around it is removed.</param>
    /// <exception cref="ArgumentException"><paramref name="apiKey"/> is <see langword="null"/> or empty.</exception>
    public DebridLinkClient(string apiKey) : this(SharedClient, apiKey) { }

    /// <summary>
    /// Creates a client with your own options and a shared <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="apiKey">A private API key or an OAuth2 access token.</param>
    /// <param name="options">The settings. They are checked and copied here.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="apiKey"/> is <see langword="null"/> or empty, or a value in <paramref name="options"/> is not valid.</exception>
    public DebridLinkClient(string apiKey, DebridLinkClientOptions options) : this(SharedClient, apiKey, options ?? throw new ArgumentNullException(nameof(options))) { }

    /// <summary>
    /// Creates a client that sends its requests with your own <see cref="HttpClient"/>,
    /// for example to use a proxy, to add logging or to get the client from <c>IHttpClientFactory</c>.
    /// </summary>
    /// <param name="httpClient">The client for the requests. It is not disposed. Its own timeout applies as well, so the shorter one ends a request.</param>
    /// <param name="apiKey">A private API key or an OAuth2 access token.</param>
    /// <param name="options">The settings, or <see langword="null"/> for the defaults. They are checked and copied here.</param>
    /// <exception cref="ArgumentNullException"><paramref name="httpClient"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="apiKey"/> is <see langword="null"/> or empty, or a value in <paramref name="options"/> is not valid.</exception>
    public DebridLinkClient(HttpClient httpClient, string apiKey, DebridLinkClientOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);

        var http = new DebridLinkHttp(httpClient, apiKey.Trim(), (options ?? new DebridLinkClientOptions()).CloneAndValidate());
        
        Account = new AccountApi(http);
        Downloader = new DownloaderApi(http);
    }

    /// <summary>
    /// The account: who it belongs to, the subscription and the settings.
    /// </summary>
    public AccountApi Account { get; }

    /// <summary>
    /// The downloader: add, list and remove links, and read the hosts and the limits.
    /// </summary>
    public DownloaderApi Downloader { get; }
}