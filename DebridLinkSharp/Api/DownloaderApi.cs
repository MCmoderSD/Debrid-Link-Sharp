using System.Text.Json;
using DebridLinkSharp.Internal;
using DebridLinkSharp.Models;
using DebridLinkSharp.Models.Downloader;

namespace DebridLinkSharp.Api;

/// <summary>
/// The downloader part of the API. Get it from <see cref="DebridLinkClient.Downloader"/>.
/// </summary>
public sealed class DownloaderApi
{
    private const int ListAllPerPage = 500;
    private const int MaxRemovePathLength = 8000;

    private readonly DebridLinkHttp _http;

    internal DownloaderApi(DebridLinkHttp http)
    {
        _http = http;
    }

    /// <summary>
    /// Adds a link and gets its download URL (<c>POST downloader/add</c>).
    /// </summary>
    /// <param name="url">The link of a file or a folder on a hoster.</param>
    /// <param name="password">The password of a protected file.</param>
    /// <param name="ip">The IP address of the machine that downloads the file, useful for the choice of the CDN.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>One link, or one for every file of a folder.</returns>
    /// <exception cref="ArgumentException"><paramref name="url"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public Task<IReadOnlyList<DownloaderLink>> AddAsync(string url, string? password = null, string? ip = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        return AddCoreAsync(new DownloaderAddRequest { Url = url, Password = password, Ip = ip }, cancellationToken);
    }

    /// <summary>
    /// Reads one page of the links of the account (<c>GET downloader/list</c>).
    /// </summary>
    /// <param name="page">The number of the page, the first is 0.</param>
    /// <param name="perPage">Links per page, 20 to 500. The API uses 100 if it is left out.</param>
    /// <param name="ip">The IP address of the machine that downloads the files, useful for the choice of the CDN.</param>
    /// <param name="ids">Only these links, at most 500. They go into the URL, so ask for fewer if a server or proxy refuses it.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The page. A page that does not exist is empty.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="page"/> or <paramref name="perPage"/> is out of range.</exception>
    /// <exception cref="ArgumentException"><paramref name="ip"/> is empty, or <paramref name="ids"/> is empty, too long or has an empty id.</exception>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public Task<PagedResult<DownloaderLink>> ListAsync(int? page = null, int? perPage = null, string? ip = null, IEnumerable<string>? ids = null, CancellationToken cancellationToken = default)
    {
        if (page is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), page, "The first page is 0.");
        }

        if (perPage is < 20 or > 500)
        {
            throw new ArgumentOutOfRangeException(nameof(perPage), perPage, "The number of items per page must be between 20 and 500.");
        }

        if (ip != null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(ip);
        }

        var idList = ids == null ? null : CheckIds(ids, nameof(ids), 500);
        var path = QueryString.Append("downloader/list", QueryString.Pair("page", page), QueryString.Pair("perPage", perPage), QueryString.Pair("ip", ip), QueryString.Pair("ids", idList));
        return ListCoreAsync(path, cancellationToken);
    }

    /// <summary>
    /// Removes one link (<c>DELETE downloader/{ids}/remove</c>).
    /// </summary>
    /// <param name="id">The <see cref="DownloaderLink.Id"/> of the link.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids that the API was asked to remove. It does not say whether a link with that id existed.</returns>
    /// <exception cref="ArgumentException"><paramref name="id"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="BadIdsException">The id has a wrong form.</exception>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public Task<IReadOnlyList<string>> RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return RemoveCoreAsync([id], cancellationToken);
    }

    /// <summary>
    /// Removes several links.
    /// </summary>
    /// <remarks>
    /// The ids go into the URL, so many of them take several requests, one after the other.
    /// If a request fails, the ones before it have already removed their links: call <see cref="ListAllAsync"/> to see what is left.
    /// </remarks>
    /// <param name="ids">The ids of the links.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids that the API was asked to remove. It does not say whether a link with such an id existed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="ids"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="ids"/> is empty or has an empty id.</exception>
    /// <exception cref="BadIdsException">An id has a wrong form.</exception>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public Task<IReadOnlyList<string>> RemoveAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default)
    {
        return RemoveCoreAsync(CheckIds(ids, nameof(ids), null), cancellationToken);
    }

    /// <summary>
    /// Reads every link of the account, page by page with 500 links each.
    /// </summary>
    /// <remarks>A link that is added or removed while the pages are read can move between two of them, so the list can miss one. No link is in it twice.</remarks>
    /// <param name="ip">The IP address of the machine that downloads the files, useful for the choice of the CDN.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>All links.</returns>
    /// <exception cref="ArgumentException"><paramref name="ip"/> is empty.</exception>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public async Task<IReadOnlyList<DownloaderLink>> ListAllAsync(string? ip = null, CancellationToken cancellationToken = default)
    {
        var links = new List<DownloaderLink>();
        var seen = new HashSet<string>();
        var page = 0;

        while (true)
        {
            var result = await ListAsync(page, ListAllPerPage, ip, null, cancellationToken).ConfigureAwait(false);

            links.AddRange(result.Items.Where(link => seen.Add(link.Id)));

            if (!result.HasNext)
            {
                return links;
            }

            if (result.Next <= page)
            {
                throw new DebridLinkServiceException(DebridLinkServiceError.InvalidResponse, $"Debrid-Link answered with page {result.Next} after page {page}.");
            }

            page = result.Next;
        }
    }

    /// <summary>
    /// Removes <b>every</b> link of the account, without asking.
    /// </summary>
    /// <remarks>
    /// It reads the links with <see cref="ListAllAsync"/> and then removes them like <see cref="RemoveAsync(IEnumerable{string}, CancellationToken)"/>.
    /// If a request fails, the ones before it have already removed their links. A link that is added after the list was read stays.
    /// </remarks>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids that the API was asked to remove, empty for an account without links.</returns>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public async Task<IReadOnlyList<string>> RemoveAllAsync(CancellationToken cancellationToken = default)
    {
        var links = await ListAllAsync(null, cancellationToken).ConfigureAwait(false);
        return links.Count == 0 ? [] : await RemoveAsync(links.Select(link => link.Id), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the hosts that Debrid-Link supports (<c>GET downloader/hosts</c>).
    /// </summary>
    /// <param name="types">Only hosts of these types, or <see langword="null"/> for all of them.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The hosts.</returns>
    /// <exception cref="ArgumentException"><paramref name="types"/> is empty, or has <see cref="HostType.Unknown"/> or a value that is not defined.</exception>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public Task<IReadOnlyList<DownloaderHost>> GetHostsAsync(IEnumerable<HostType>? types = null, CancellationToken cancellationToken = default)
    {
        List<string>? names = null;

        if (types != null)
        {
            names = [];
            foreach (var type in types)
            {
                if (type == HostType.Unknown || !Enum.IsDefined(type))
                {
                    throw new ArgumentException($"The host type {type} cannot be requested.", nameof(types));
                }

                var name = type.ToString().ToLowerInvariant();
                if (!names.Contains(name))
                {
                    names.Add(name);
                }
            }

            if (names.Count == 0)
            {
                throw new ArgumentException("Pass at least one host type, or null for all of them.", nameof(types));
            }
        }

        return GetHostsCoreAsync(QueryString.Append("downloader/hosts", QueryString.Pair("types", names)), cancellationToken);
    }

    private async Task<IReadOnlyList<DownloaderHost>> GetHostsCoreAsync(string path, CancellationToken cancellationToken)
    {
        var value = await _http.SendAsync(HttpMethod.Get, path, null, cancellationToken).ConfigureAwait(false);
        var hosts = DebridLinkHttp.Deserialize(value, DebridLinkJsonContext.Default.DownloaderHostArray, "a list of hosts");
        DebridLinkHttp.RequireNoNulls(hosts, "a list of hosts");
        return hosts;
    }

    /// <summary>
    /// Reads the daily limits (<c>GET downloader/limits</c>).
    /// </summary>
    /// <param name="all"><see langword="false"/> for the hosts that the account uses right now, <see langword="true"/> for every host (<c>GET downloader/limits/all</c>).</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The limits.</returns>
    /// <exception cref="DebridLinkApiException">The API answered with an error.</exception>
    /// <exception cref="DebridLinkServiceException">The API could not be reached, did not answer in time, or the answer could not be read.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public async Task<DownloaderLimits> GetLimitsAsync(bool all = false, CancellationToken cancellationToken = default)
    {
        var path = all ? "downloader/limits/all" : "downloader/limits";
        var value = await _http.SendAsync(HttpMethod.Get, path, null, cancellationToken).ConfigureAwait(false);
        return DebridLinkHttp.Deserialize(value, DebridLinkJsonContext.Default.DownloaderLimits, "the limits");
    }

    private async Task<IReadOnlyList<DownloaderLink>> AddCoreAsync(DownloaderAddRequest request, CancellationToken cancellationToken)
    {
        var content = JsonContent.Create(request, DebridLinkJsonContext.Default.DownloaderAddRequest);
        var value = await _http.SendAsync(HttpMethod.Post, "downloader/add", content, cancellationToken).ConfigureAwait(false);
        return ReadLinks(value);
    }

    private async Task<PagedResult<DownloaderLink>> ListCoreAsync(string path, CancellationToken cancellationToken)
    {
        var answer = await _http.SendPagedAsync(HttpMethod.Get, path, null, cancellationToken).ConfigureAwait(false);
        var links = DebridLinkHttp.Deserialize(answer.Value, DebridLinkJsonContext.Default.DownloaderLinkArray, "a list of links");
        DebridLinkHttp.RequireNoNulls(links, "a list of links");

        var pagination = answer.Pagination is { } element
            ? DebridLinkHttp.Deserialize(element, DebridLinkJsonContext.Default.PaginationDto, "the pagination")
            : new PaginationDto();

        return new PagedResult<DownloaderLink> { Items = links, Page = pagination.Page, Pages = pagination.Pages, Next = pagination.Next, Previous = pagination.Previous };
    }

    private async Task<IReadOnlyList<string>> RemoveCoreAsync(List<string> ids, CancellationToken cancellationToken)
    {
        var removed = new List<string>(ids.Count);

        foreach (var batch in SplitForRemoval(ids))
        {
            var path = $"downloader/{string.Join(',', batch.Select(Uri.EscapeDataString))}/remove";
            var value = await _http.SendAsync(HttpMethod.Delete, path, null, cancellationToken).ConfigureAwait(false);
            var answer = DebridLinkHttp.Deserialize(value, DebridLinkJsonContext.Default.StringArray, "a list of ids");
            DebridLinkHttp.RequireNoNulls(answer, "a list of ids");
            removed.AddRange(answer);
        }

        return removed;
    }

    private static IEnumerable<List<string>> SplitForRemoval(IEnumerable<string> ids)
    {
        var fixedLength = "downloader/".Length + "/remove".Length;
        var batch = new List<string>();
        var length = fixedLength;

        foreach (var id in ids)
        {
            var size = Uri.EscapeDataString(id).Length;
            var comma = batch.Count == 0 ? 0 : 1;

            if (batch.Count > 0 && length + comma + size > MaxRemovePathLength)
            {
                yield return batch;
                batch = [];
                length = fixedLength;
                comma = 0;
            }

            batch.Add(id);
            length += comma + size;
        }

        if (batch.Count > 0)
        {
            yield return batch;
        }
    }

    private static List<string> CheckIds(IEnumerable<string> ids, string parameter, int? maximum)
    {
        ArgumentNullException.ThrowIfNull(ids, parameter);

        var list = ids.ToList();
        if (list.Count == 0)
        {
            throw new ArgumentException("Pass at least one id.", parameter);
        }

        if (list.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("An id must not be empty.", parameter);
        }

        if (maximum is { } max && list.Count > max)
        {
            throw new ArgumentException($"At most {max} ids are allowed.", parameter);
        }

        return list;
    }

    private static IReadOnlyList<DownloaderLink> ReadLinks(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                return [ReadLink(value)];

            case JsonValueKind.Array:
                var links = new List<DownloaderLink>(capacity: value.GetArrayLength());
                foreach (var item in value.EnumerateArray())
                {
                    links.Add(ReadLink(item));
                }

                return links;

            default:
                throw new DebridLinkServiceException(DebridLinkServiceError.InvalidResponse, $"Debrid-Link answered with {value.ValueKind} where a link or a list of links was expected.");
        }
    }

    private static DownloaderLink ReadLink(JsonElement element)
    {
        return DebridLinkHttp.Deserialize(element, DebridLinkJsonContext.Default.DownloaderLink, "a link");
    }
}