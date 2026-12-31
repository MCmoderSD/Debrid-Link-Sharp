using System.Text.Json.Serialization;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp.Models.Downloader;

/// <summary>
/// A link of the downloader.
/// </summary>
public sealed class DownloaderLink
{
    /// <summary>
    /// The id, needed to remove the link.
    /// </summary>
    public string Id { get; init; } = "";

    /// <summary>
    /// The file name.
    /// </summary>
    public string Name { get; init; } = "";

    /// <summary>
    /// The link on the hoster.
    /// </summary>
    public string Url { get; init; } = "";

    /// <summary>
    /// The direct download URL.
    /// </summary>
    public string DownloadUrl { get; init; } = "";

    /// <summary>
    /// The hoster, <see cref="Hoster.Unknown"/> if the enum does not have it.
    /// </summary>
    [JsonConverter(typeof(HosterConverter))]
    public Hoster Host { get; init; }

    /// <summary>
    /// The size in bytes. It can be an estimation of the final size.
    /// </summary>
    public long Size { get; init; }

    /// <summary>
    /// The value <c>chunk</c> of the API. Its documentation does not say what it means.
    /// </summary>
    public int Chunk { get; init; }

    /// <summary>
    /// When the link was added.
    /// </summary>
    [JsonConverter(typeof(UnixSecondsConverter))]
    public DateTimeOffset Created { get; init; }

    /// <summary>
    /// Whether the link has to be added again with <see cref="Api.DownloaderApi.AddAsync"/>.
    /// </summary>
    public bool Expired { get; init; }

    /// <summary>
    /// Whether the file is still being prepared on the servers of Debrid-Link. Then wait before the download is started.
    /// </summary>
    public bool IsProcessing { get; init; }
}