namespace DebridLinkSharp;

public sealed class DebridLinkClientOptions
{
    private const string DefaultBaseUrl = "https://debrid-link.com/api/v2/";

    // The most that CancellationTokenSource.CancelAfter accepts, about 49 days.
    private static readonly TimeSpan MaxTimeout = TimeSpan.FromMilliseconds(uint.MaxValue - 1);

    public Uri BaseUrl { get; set; } = new(DefaultBaseUrl);

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    internal DebridLinkClientOptions CloneAndValidate()
    {
        if (BaseUrl == null || !BaseUrl.IsAbsoluteUri || (BaseUrl.Scheme != Uri.UriSchemeHttp && BaseUrl.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("BaseUrl must be an absolute http or https URL.", nameof(BaseUrl));
        }

        if (Timeout != System.Threading.Timeout.InfiniteTimeSpan && (Timeout <= TimeSpan.Zero || Timeout > MaxTimeout))
        {
            throw new ArgumentException("Timeout must be positive and at most 49 days, or Timeout.InfiniteTimeSpan.", nameof(Timeout));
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