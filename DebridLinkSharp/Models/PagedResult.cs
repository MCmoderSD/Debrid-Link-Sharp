namespace DebridLinkSharp.Models;

/// <summary>
/// One page of a list.
/// </summary>
/// <typeparam name="T">The type of an entry.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>
    /// The entries of this page.
    /// </summary>
    public IReadOnlyList<T> Items { get; init; } = [];

    /// <summary>
    /// The number of this page, the first is 0.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// How many pages there are.
    /// </summary>
    public int Pages { get; init; }

    /// <summary>
    /// The number of the next page, or -1 if there is none.
    /// </summary>
    public int Next { get; init; } = -1;

    /// <summary>
    /// The number of the previous page, or -1 if there is none.
    /// </summary>
    public int Previous { get; init; } = -1;

    /// <summary>
    /// Whether there is a next page.
    /// </summary>
    public bool HasNext => Next >= 0;

    /// <summary>
    /// Whether there is a previous page.
    /// </summary>
    public bool HasPrevious => Previous >= 0;
}