using System.Text.Json.Serialization;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp.Models.Downloader;

/// <summary>
/// A host that Debrid-Link supports.
/// </summary>
public sealed class DownloaderHost
{
    /// <summary>
    /// The name of the host, as the API sends it.
    /// </summary>
    public string Name { get; init; } = "";

    /// <summary>
    /// The host as an enum, <see cref="Hoster.Unknown"/> if the enum does not have it.
    /// </summary>
    [JsonIgnore]
    public Hoster Hoster => HosterNames.Parse(Name);

    /// <summary>
    /// Whether it is a file host or a streaming site.
    /// </summary>
    [JsonConverter(typeof(HostTypeConverter))]
    public HostType Type { get; init; }

    /// <summary>
    /// The status of the host. 1 or higher means online.
    /// </summary>
    public int Status { get; init; }

    /// <summary>
    /// Whether free accounts can use it.
    /// </summary>
    public bool IsFree { get; init; }

    /// <summary>
    /// The domains of the host.
    /// </summary>
    public IReadOnlyList<string> Domains { get; init; } = [];

    /// <summary>
    /// Regular expressions for the links of the host.
    /// </summary>
    public IReadOnlyList<string> Regexs { get; init; } = [];

    /// <summary>
    /// Whether <see cref="Status"/> is 1 or higher.
    /// </summary>
    [JsonIgnore]
    public bool IsOnline => Status >= 1;
}