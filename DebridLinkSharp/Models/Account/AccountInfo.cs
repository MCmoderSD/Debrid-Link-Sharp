using System.Text.Json.Serialization;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp.Models.Account;

/// <summary>
/// Information about the account.
/// </summary>
public sealed class AccountInfo
{
    /// <summary>
    /// The user name.
    /// </summary>
    public string Username { get; init; } = "";

    /// <summary>
    /// The e-mail address, already masked by Debrid-Link.
    /// </summary>
    public string Email { get; init; } = "";

    /// <summary>
    /// Whether the e-mail address is verified.
    /// </summary>
    public bool EmailVerified { get; init; }

    /// <summary>
    /// The kind of the subscription.
    /// </summary>
    public AccountType AccountType { get; init; }

    /// <summary>
    /// The premium time that is left, zero for a free account.
    /// </summary>
    [JsonConverter(typeof(DurationSecondsConverter))]
    public TimeSpan PremiumLeft { get; init; }

    /// <summary>
    /// The points of the account.
    /// </summary>
    [JsonPropertyName("pts")]
    public long Points { get; init; }

    /// <summary>
    /// A link to upgrade the account. It is specific to your account, so do not log or share it.
    /// </summary>
    public string UpgradeAccountUrl { get; init; } = "https://debrid-link.com/premium";

    /// <summary>
    /// The day the account was created.
    /// </summary>
    public DateOnly RegisterDate { get; init; }

    /// <summary>
    /// The value <c>serverDetected</c> of the API. Its documentation does not say what it means.
    /// </summary>
    public bool ServerDetected { get; init; }

    /// <summary>
    /// The settings of the account.
    /// </summary>
    public AccountSettings Settings { get; init; } = new();

    /// <summary>
    /// A link to the avatar. It is specific to your account, so do not log or share it.
    /// </summary>
    public string AvatarUrl { get; init; } = "";
}