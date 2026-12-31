using System.Text.Json.Serialization;
using DebridLinkSharp.Internal;

namespace DebridLinkSharp.Models.Account;

/// <summary>
/// The settings of the account on the website of Debrid-Link.
/// </summary>
public sealed class AccountSettings
{
    /// <summary>
    /// The HTTPS setting.
    /// </summary>
    public bool Https { get; init; }

    /// <summary>
    /// Whether the dark theme is on.
    /// </summary>
    public bool ThemeDark { get; init; }

    /// <summary>
    /// Whether old links are hidden.
    /// </summary>
    public bool HideOldLinks { get; init; }

    /// <summary>
    /// The chosen content delivery network.
    /// </summary>
    [JsonConverter(typeof(CdnConverter))]
    public Cdn Cdn { get; init; }

    /// <summary>
    /// The kind of the two-factor login.
    /// </summary>
    [JsonPropertyName("twofaType")]
    [JsonConverter(typeof(TwoFactorTypeConverter))]
    public TwoFactorType TwoFactorType { get; init; }

    /// <summary>
    /// Whether news are sent by e-mail.
    /// </summary>
    public bool EmailsNews { get; init; }

    /// <summary>
    /// Whether e-mails about the account are sent.
    /// </summary>
    public bool EmailsAccount { get; init; }

    /// <summary>
    /// Whether e-mails of the support are sent.
    /// </summary>
    public bool EmailsSupport { get; init; }

    /// <summary>
    /// The chosen IP version.
    /// </summary>
    [JsonConverter(typeof(IpVersionConverter))]
    public IpVersion IpVersion { get; init; }
}