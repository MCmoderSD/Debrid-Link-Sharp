namespace DebridLinkSharp.Models.Account;

/// <summary>
/// The content delivery network of the account.
/// </summary>
public enum Cdn
{
    /// <summary>No value, or one that this version of the library does not know yet.</summary>
    Unknown,
    /// <summary>Chosen automatically.</summary>
    Auto,
    /// <summary>Direct, the value <c>direct</c>.</summary>
    Direct,
    /// <summary>Cloudflare.</summary>
    Cloudflare,
    /// <summary>Scaleway.</summary>
    Scaleway
}