namespace DebridLinkSharp.Models.Account;

/// <summary>
/// The IP version of the account.
/// </summary>
public enum IpVersion
{
    /// <summary>No value, or one that this version of the library does not know yet.</summary>
    Unknown,
    /// <summary>Chosen automatically.</summary>
    Auto,
    /// <summary>IPv4 only.</summary>
    IPv4
}