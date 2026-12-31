using System.Text.Json.Serialization;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp.Models.Downloader;

/// <summary>
/// The daily limits of the account.
/// </summary>
public sealed class DownloaderLimits
{
    /// <summary>
    /// How much of the limit is used, from 0 to 100.
    /// </summary>
    [JsonConverter(typeof(UsagePercentConverter))]
    public double UsagePercent { get; init; }

    /// <summary>
    /// The time until the daily limits are reset.
    /// </summary>
    [JsonPropertyName("nextResetSeconds")]
    [JsonConverter(typeof(ResetPeriodConverter))]
    public TimeSpan NextReset { get; init; }

    /// <summary>
    /// The limits of the hosts.
    /// </summary>
    public IReadOnlyList<HosterLimit> Hosters { get; init; } = [];

    /// <summary>
    /// Gets the limits of one host out of this answer.
    /// </summary>
    /// <remarks>Use an answer of <see cref="Api.DownloaderApi.GetLimitsAsync"/> with all hosts, the default one only has the hosts in use.</remarks>
    /// <param name="hoster">The host.</param>
    /// <returns>The entry of the host, or the entry <see cref="Hoster.Other"/> if it has none of its own, or <see langword="null"/> if there is neither.</returns>
    public HosterLimit? Get(Hoster hoster)
    {
        if (hoster == Hoster.Unknown)
        {
            return null;
        }

        var own = Hosters.FirstOrDefault(limit => limit.Hoster == hoster);
        return own ?? (hoster == Hoster.Other ? null : Hosters.FirstOrDefault(limit => limit.Hoster == Hoster.Other));
    }
}