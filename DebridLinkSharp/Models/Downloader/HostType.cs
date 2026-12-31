namespace DebridLinkSharp.Models.Downloader;

/// <summary>
/// The kind of a host.
/// </summary>
public enum HostType
{
    /// <summary>No value, or one that this version of the library does not know yet. It cannot be requested.</summary>
    Unknown,
    /// <summary>A file host.</summary>
    Host,
    /// <summary>A streaming site.</summary>
    Stream,
    /// <summary>The type <c>protect</c> of the API. Its documentation does not say what it means.</summary>
    Protect
}