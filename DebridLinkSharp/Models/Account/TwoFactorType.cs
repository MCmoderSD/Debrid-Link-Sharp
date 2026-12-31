namespace DebridLinkSharp.Models.Account;

/// <summary>
/// The kind of the two-factor login.
/// </summary>
public enum TwoFactorType
{
    /// <summary>No value, or one that this version of the library does not know yet.</summary>
    Unknown,
    /// <summary>A code by e-mail.</summary>
    Email,
    /// <summary>A one-time password.</summary>
    Otp
}