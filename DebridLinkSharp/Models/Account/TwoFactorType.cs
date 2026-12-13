namespace DebridLinkSharp.Models.Account;

public enum TwoFactorType
{
    Unknown,    // No value, or one that this version of the library does not know yet.
    Email,
    Otp
}