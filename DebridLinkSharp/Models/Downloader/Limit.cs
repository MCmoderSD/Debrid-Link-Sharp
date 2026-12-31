namespace DebridLinkSharp.Models.Downloader;

/// <summary>
/// A daily limit and how much of it is used.
/// </summary>
public sealed class Limit
{
    /// <summary>
    /// What is used today.
    /// </summary>
    public long Current { get; init; }

    /// <summary>
    /// The limit.
    /// </summary>
    public long Value { get; init; }
}