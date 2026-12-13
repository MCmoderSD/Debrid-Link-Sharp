namespace DebridLinkSharp.Models.Account;

public enum Cdn
{
    Unknown,    // No value, or one that this version of the library does not know yet.
    Auto,
    Direct,
    Cloudflare,
    Scaleway
}