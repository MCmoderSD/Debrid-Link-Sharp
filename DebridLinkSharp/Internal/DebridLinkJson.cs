using System.Text.Json.Serialization;
using DebridLinkSharp.Models.Account;
using DebridLinkSharp.Models.Downloader;

namespace DebridLinkSharp.Internal;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString
)]

[JsonSerializable(typeof(AccountInfo))]
[JsonSerializable(typeof(DownloaderLink[]))]
[JsonSerializable(typeof(DownloaderHost[]))]
[JsonSerializable(typeof(DownloaderLimits))]
[JsonSerializable(typeof(PaginationDto))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(DownloaderLink))]
[JsonSerializable(typeof(DownloaderAddRequest))]
internal sealed partial class DebridLinkJsonContext : JsonSerializerContext;