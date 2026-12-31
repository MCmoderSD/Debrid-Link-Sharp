using System.Text.Json.Serialization;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp.Models.Downloader;

/// <summary>
/// The daily limits of one host.
/// </summary>
public sealed class HosterLimit
{
    /// <summary>
    /// The host, or <see cref="Hoster.Other"/> for all hosts without an entry of their own.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonConverter(typeof(HosterConverter))]
    public Hoster Hoster { get; init; }

    /// <summary>
    /// Bytes per day.
    /// </summary>
    public Limit DaySize { get; init; } = new();

    /// <summary>
    /// Links per day.
    /// </summary>
    public Limit DayCount { get; init; } = new();
}