using DebridLinkSharp.Internal;
using DebridLinkSharp.Models.Account;

namespace DebridLinkSharp.Api;

/// <summary>
/// The account part of the API. Get it from <see cref="DebridLinkClient.Account"/>.
/// </summary>
public sealed class AccountApi
{
    private readonly DebridLinkHttp _http;

    internal AccountApi(DebridLinkHttp http)
    {
        _http = http;
    }

    /// <summary>
    /// Reads the information about the account (<c>GET account/infos</c>).
    /// </summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account.</returns>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public async Task<AccountInfo> GetInfoAsync(CancellationToken cancellationToken = default)
    {
        var value = await _http.SendAsync(HttpMethod.Get, "account/infos", null, cancellationToken).ConfigureAwait(false);
        return DebridLinkHttp.Deserialize(value, DebridLinkJsonContext.Default.AccountInfo, "account information");
    }
}