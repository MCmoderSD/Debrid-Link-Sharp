namespace DebridLinkSharp.Models.Account;

/// <summary>
/// The kind of the subscription.
/// </summary>
public enum AccountType
{
    /// <summary>No premium.</summary>
    Free = 0,
    /// <summary>Premium that ends.</summary>
    Premium = 1,
    /// <summary>Premium without an end.</summary>
    LifetimePremium = 2
}