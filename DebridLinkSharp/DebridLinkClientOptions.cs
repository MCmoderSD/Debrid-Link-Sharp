namespace DebridLinkSharp;

/// <summary>
/// Settings of a <see cref="DebridLinkClient"/>: where the API is and how long to wait.
/// </summary>
/// <remarks>A client checks and copies the options when it is created, so later changes have no effect on it.</remarks>
public sealed class DebridLinkClientOptions
{
    private const string DefaultBaseUrl = "https://debrid-link.com/api/v2/";

    /// <summary>
    /// Address of the API, an absolute http or https URL. A slash at the end is added if it is missing.
    /// The API key and the links are sent there, so point it only to a server that you trust. Default: <c>https://debrid-link.com/api/v2/</c>.
    /// </summary>
    public Uri BaseUrl { get; set; } = new(DefaultBaseUrl);

    /// <summary>
    /// How long one request may take. Must be positive and at most about 49 days, or <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> to wait without a limit.
    /// A longer value such as <see cref="TimeSpan.MaxValue"/> is accepted here, but then every call fails with an <see cref="ArgumentOutOfRangeException"/>.
    /// A call with several requests has this time for each of them. Default: 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    internal DebridLinkClientOptions CloneAndValidate()
    {
        if (BaseUrl == null || !BaseUrl.IsAbsoluteUri || (BaseUrl.Scheme != Uri.UriSchemeHttp && BaseUrl.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("BaseUrl must be an absolute http or https URL.", nameof(BaseUrl));
        }

        if (Timeout <= TimeSpan.Zero && Timeout != System.Threading.Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentException("Timeout must be positive or Timeout.InfiniteTimeSpan.", nameof(Timeout));
        }

        var baseUrl = BaseUrl.AbsoluteUri;
        if (!baseUrl.EndsWith('/'))
        {
            baseUrl += "/";
        }

        return new DebridLinkClientOptions
        {
            BaseUrl = new Uri(baseUrl),
            Timeout = Timeout
        };
    }
}