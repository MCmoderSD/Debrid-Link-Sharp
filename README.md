# DebridLinkSharp

A small .NET client for the **[Debrid-Link](https://debrid-link.com) API v2**. You give it a hoster link and get back the direct download URL, the file name, the size and the host as plain objects. It also reads your account: the account type, the premium time left, the points and the settings, the daily limits and the hosts of the downloader, and it lists and removes the links of the account.

- Targets `net11.0` and has no third-party dependencies: HTTP comes from `System.Net.Http`, JSON from `System.Text.Json`.
- Plain model classes. The JSON handling uses serializers generated at compile time, so it needs no reflection.
- Typed errors: the error codes of the API arrive as an exception with an `ErrorCode`.

> **Not affiliated with Debrid-Link.** See [Known limits](#known-limits).

## Installation

```bash
dotnet add package DebridLinkSharp
```

The package targets `net11.0`.

## Quick start

```csharp
using DebridLinkSharp;
using DebridLinkSharp.Models;
using DebridLinkSharp.Models.Account;
using DebridLinkSharp.Models.Downloader;

// A private API key (https://debrid-link.com/webapp/apikey) or an OAuth2 access token.
var client = new DebridLinkClient(apiKey);

AccountInfo account = await client.Account.GetInfoAsync();

Console.WriteLine($"{account.Username}: {account.AccountType}, {account.PremiumLeft.TotalDays:0} days of premium left, {account.Points} points");
```

```csharp
IReadOnlyList<DownloaderLink> links = await client.Downloader.AddAsync("https://hoster.example/file/abc");

foreach (DownloaderLink link in links)
{
    Console.WriteLine($"{link.Name}  {link.Size} bytes  {link.Host}");
    Console.WriteLine($"  {link.DownloadUrl}");
}
```

`AddAsync` always returns a list. A normal link gives one entry, a folder link gives one entry per file.

```csharp
// The links of the account, one page at a time. The first page is 0.
PagedResult<DownloaderLink> page = await client.Downloader.ListAsync(page: 0);

while (page.HasNext)
{
    page = await client.Downloader.ListAsync(page: page.Next);
}

// Or all the links at once: the library reads the pages for you.
IReadOnlyList<DownloaderLink> all = await client.Downloader.ListAllAsync();
```

```csharp
// The daily limits. By default the answer has the hosts that the account uses right now, with all: true every host.
DownloaderLimits limits = await client.Downloader.GetLimitsAsync(all: true);

Console.WriteLine($"{limits.UsagePercent:0.##} % used, next reset in {limits.NextReset.TotalHours:0.#} hours");

// The limits of a single host.
HosterLimit? rapidgator = limits.Get(Hoster.RapidGator);

// The hosts that Debrid-Link supports.
IReadOnlyList<DownloaderHost> hosts = await client.Downloader.GetHostsAsync();

// Remove links by id. The answer has the ids that were removed.
IReadOnlyList<string> removed = await client.Downloader.RemoveAsync(linkId);
```

One client can be reused for many requests and from several threads.

### Endpoints

| Area         | Method                                                                      | API endpoint                                                      |
|--------------|-----------------------------------------------------------------------------|-------------------------------------------------------------------|
| `Account`    | `GetInfoAsync(cancellationToken)`                                           | `GET /account/infos`                                              |
| `Downloader` | `AddAsync(url, password?, ip?, cancellationToken)`                          | `POST /downloader/add`                                            |
| `Downloader` | `ListAsync(page?, perPage?, ip?, ids?, cancellationToken)`                  | `GET /downloader/list`                                            |
| `Downloader` | `ListAllAsync(ip?, cancellationToken)`                                      | `GET /downloader/list`, page by page                              |
| `Downloader` | `GetLimitsAsync(all?, cancellationToken)`                                   | `GET /downloader/limits`, with `all` `GET /downloader/limits/all` |
| `Downloader` | `GetHostsAsync(types?, cancellationToken)`                                  | `GET /downloader/hosts`                                           |
| `Downloader` | `RemoveAsync(id, cancellationToken)`, `RemoveAsync(ids, cancellationToken)` | `DELETE /downloader/{ids}/remove`                                 |
| `Downloader` | `RemoveAllAsync(cancellationToken)`                                         | `GET /downloader/list`, then `DELETE /downloader/{ids}/remove`    |

More endpoints will follow, grouped by the areas of the API documentation (`Seedbox`, `Files`, ...).

### The data model

| Type               | Members                                                                                                                                                                               |
|--------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `AccountInfo`      | `Username`, `Email`, `EmailVerified`, `AccountType`, `PremiumLeft`, `Points`, `RegisterDate`, `ServerDetected`, `Settings`, `AvatarUrl` and `UpgradeAccountUrl`                       |
| `AccountSettings`  | `Https`, `ThemeDark`, `HideOldLinks`, `Cdn`, `TwoFactorType`, `EmailsNews`, `EmailsAccount`, `EmailsSupport`, `IpVersion`                                                             |
| `AccountType`      | `Free`, `Premium`, `LifetimePremium`                                                                                                                                                  |
| `Cdn`              | `Unknown`, `Auto`, `Direct`, `Cloudflare`, `Scaleway`                                                                                                                                 |
| `IpVersion`        | `Unknown`, `Auto`, `IPv4`                                                                                                                                                             |
| `TwoFactorType`    | `Unknown`, `Email`, `Otp`                                                                                                                                                             |
| `DownloaderLink`   | `Id`, `Name`, `Url`, `DownloadUrl`, `Host`, `Size`, `Chunk`, `Created`, `Expired`, `IsProcessing`                                                                                     |
| `PagedResult<T>`   | `Items`, `Page`, `Pages`, `Next`, `Previous`, `HasNext`, `HasPrevious`                                                                                                                |
| `DownloaderHost`   | `Name`, `Hoster`, `Type`, `Status`, `IsFree`, `IsOnline`, `Domains`, `Regexs`                                                                                                         |
| `HostType`         | `Unknown`, `Host`, `Stream`, `Protect`                                                                                                                                                |
| `DownloaderLimits` | `UsagePercent`, `NextReset`, `Hosters`                                                                                                                                                |
| `HosterLimit`      | `Hoster`, `DaySize`, `DayCount`                                                                                                                                                       |
| `Limit`            | `Current`, `Value`                                                                                                                                                                    |
| `Hoster`           | `Unknown`, `Other`, then a member for every file host (`RapidGator`, `Mega`, `OneFichier`, ...) and, at the end, for every streaming site (`Dailymotion`, `Soundcloud`, `Vimeo`, ...) |

The account types are in the namespace `DebridLinkSharp.Models.Account`, the downloader types in `DebridLinkSharp.Models.Downloader` and `PagedResult<T>` in `DebridLinkSharp.Models`.

`Size` can be an estimation of the final size. If `IsProcessing` is `true`, the file is still being prepared on the servers of Debrid-Link
and it is better to wait before the download is started. `Created` is a `DateTimeOffset`. `Host` is a `Hoster`: a host that is not in the table gives `Hoster.Unknown`. `Name`, `Url` and `DownloadUrl` are always set. A link with `Expired` set has to be added again with `AddAsync`.

`PremiumLeft` is a `TimeSpan` and always zero for a free account. `RegisterDate` is a `DateOnly`. `Username`, `Email`, `Settings`, `AvatarUrl` and `UpgradeAccountUrl` are always set. `Email` is already masked by Debrid-Link (`p**d@deb*******k`). `UpgradeAccountUrl` and `AvatarUrl` are links specific to your account, so do not log or share them.

`Cdn`, `IpVersion` and `TwoFactorType` of `AccountSettings` are enums with an `Unknown` member (the first one, so it is also the default). It is used when Debrid-Link sends no value or a value that this version does not know yet, so a new option there does not make the call fail.
`ListAsync` gives a `PagedResult<DownloaderLink>`. The first page is 0. `Next` and `Previous` are page numbers, or -1 if there is none. `perPage` has to be between 20 and 500 and `ids` takes at most 500 ids. The ids go into the URL, so 500 of them make about 21 KB: a server or proxy in between may refuse that, then ask for fewer. If `perPage` is left out, the API gives 100 links per page, newest first. A page that does not exist gives an empty list.

`ListAllAsync` reads every page for you, 500 links per page to need as few requests as possible, and gives all the links in one list (it takes `ip` and a `cancellationToken`). A link that is added or removed while it reads can move between two pages, so the list can miss one. A link that comes on two pages is in the list once. If the API names a next page that is not after the current one, it stops with a `DebridLinkServiceException` (`InvalidResponse`).

`GetHostsAsync` lists the hosts that Debrid-Link supports. A host is online when its `Status` is 1 or higher (`IsOnline`). `Type` is `Host` for file hosts and `Stream` for streaming sites, `Protect` has no entries at the moment. With a key the list has 167 hosts (54 file hosts and 113 streaming sites) at the time of writing. Without a key it has only 43 file hosts, and an invalid key gives `badToken`. Without `types`, the answer has every host. Pass some `HostType`s to ask for some of them, for example `[HostType.Host]` for the file hosts. `Name` is the name of the host as Debrid-Link sends it. `Hoster` is the same host as an enum, and `Unknown` if the enum does not have it, which is the case for a host that Debrid-Link added after the library was written.

`RemoveAsync` takes one id or several and answers with the ids that it was asked to remove. The API does not say whether a link with that id existed: an id with the right form that belongs to no link comes back as well. An id with a wrong form gives `badIds` (the table of the documentation has `badId`).

`RemoveAllAsync` removes all links of the account: it reads them with `ListAllAsync`, then removes the ids one request after the other, each with as many ids as fit into a path of 8000 characters after the base URL, and answers with all the ids. An account without links gives an empty list and no removal request. If a request fails, the ones before it have already removed their links: call `ListAllAsync` to see what is left. A link that is added after the list was read is not removed.

`GetLimitsAsync` has the hosts that the account uses right now. With `all: true` it asks for the limits of all hosts (`/downloader/limits/all`). `UsagePercent` is a number from 0 to 100, `NextReset` is the time until the daily limits are reset (in most cases until the next day). The API sends both as a pair of numbers, `current` and `value`, and the library takes the one that matters. For every host, a `Limit` has `Current` (what is used today) and `Value` (the limit); `DaySize` is in bytes and `DayCount` in links.

`Hoster` has a member for every host that Debrid-Link lists for a key when the library was written: 54 file hosts, then 113 streaming sites, 167 in all (the same split as the `Type` of a `DownloaderHost`). A host that is not in it is read as `Unknown`, so a new host does not make a call fail, but its name is not kept: the enum has to be extended then. The API sends the limits only for some hosts and one entry for all the others together, which the library calls `Hoster.Other`. `DownloaderLimits.Get(hoster)` gives the limits of one host out of an answer: the entry of the host, or the `Other` entry if the host has none of its own, or `null` if the answer has neither. Use it with `GetLimitsAsync(all: true)`, because the default answer only has the hosts that are in use.

## Options

```csharp
var options = new DebridLinkClientOptions
{
    BaseUrl = new Uri("https://my-proxy.example/api/v2/"),  // default: https://debrid-link.com/api/v2/
    Timeout = TimeSpan.FromSeconds(10),                     // default 30 seconds
};

// Optionally bring your own HttpClient (proxy, logging, IHttpClientFactory). It is not disposed.
var client = new DebridLinkClient(new HttpClient(), apiKey, options);
```

Without an `HttpClient` a shared static client is used, so creating many clients does not leak sockets.
The options are validated and copied when the client is created.

## Errors

All exceptions derive from `DebridLinkException`. That class is `closed`: only the two exceptions below derive from it, so the compiler checks that a `switch` over a `DebridLinkException` covers both. It cannot be derived from outside the library.

| Exception                    | When                                                                                                                                                                              |
|------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DebridLinkApiException`     | The API answered with an error. `ErrorCode` is the code of the API, for example `badToken`, `hostNotValid` or `maxLink` (see `DebridLinkErrors`). `StatusCode` is the HTTP status |
| `DebridLinkServiceException` | The answer could not be used. Check `Error`: `Unreachable`, `Timeout` or `InvalidResponse` (not JSON, or not shaped like the documentation)                                       |
| `OperationCanceledException` | Your `CancellationToken` was cancelled                                                                                                                                            |

Invalid arguments are rejected before any request is sent.

`DebridLinkErrors` has a constant for every error code of the documentation (All, Downloader, Seedbox and Oauth2), and every code has its own exception class that derives from `DebridLinkApiException`, for example `BadTokenException` or `MaxLinkException`. A code that this version does not know arrives as a plain `DebridLinkApiException`, so catch that one last. `BadIdsException` derives from `BadIdException`: the documentation has `badId`, the API answers `badIds`.

```csharp
try
{
    await client.Downloader.AddAsync(url);
}
catch (MaxLinkException)
{
    // The daily link limit is reached.
}
catch (DebridLinkApiException ex)
{
    // Any other error of the API. ex.ErrorCode tells which.
}
```

## Examples

Short, runnable examples live in [examples/DebridLinkSharp.Examples](https://github.com/MCmoderSD/Debrid-Link-Sharp/tree/master/examples/DebridLinkSharp.Examples). Run them from a clone of the repository.
The API key is read from the environment variable `DEBRID_LINK_API_KEY`, so it does not end up in your shell history:

```bash
export DEBRID_LINK_API_KEY=your-key
dotnet run --project examples/DebridLinkSharp.Examples -- add https://hoster.example/file/abc
dotnet run --project examples/DebridLinkSharp.Examples -- list
dotnet run --project examples/DebridLinkSharp.Examples -- account
dotnet run --project examples/DebridLinkSharp.Examples -- limits
dotnet run --project examples/DebridLinkSharp.Examples -- limits-all
dotnet run --project examples/DebridLinkSharp.Examples -- hosts
dotnet run --project examples/DebridLinkSharp.Examples -- remove <id[,id...]>
dotnet run --project examples/DebridLinkSharp.Examples -- add-options https://hoster.example/file/abc <password> <ip>
dotnet run --project examples/DebridLinkSharp.Examples -- list-all
dotnet run --project examples/DebridLinkSharp.Examples -- list-pages 50
dotnet run --project examples/DebridLinkSharp.Examples -- list-ids <id[,id...]>
dotnet run --project examples/DebridLinkSharp.Examples -- remove-all
dotnet run --project examples/DebridLinkSharp.Examples -- hosts-filter host,stream
dotnet run --project examples/DebridLinkSharp.Examples -- limit-host RapidGator
dotnet run --project examples/DebridLinkSharp.Examples -- client-options
dotnet run --project examples/DebridLinkSharp.Examples -- errors
```

| Example          | What it shows                                                                                                       |
|------------------|---------------------------------------------------------------------------------------------------------------------|
| `add`            | Add a hoster link, print the direct download URL and handle the errors of the API                                   |
| `list`           | List the links of the account (first page)                                                                          |
| `account`        | Show everything Debrid-Link tells about the account, in sections, and handle the errors of the API                  |
| `limits`         | Show the daily limits and how much of them is used (the hosts that the account uses right now)                      |
| `limits-all`     | Show the daily limits of every host                                                                                 |
| `hosts`          | List the hosts that Debrid-Link supports, with their type and status                                                |
| `remove`         | Remove links from the account by id, separated by commas                                                            |
| `add-options`    | Add a link with a password (for a protected file) and an IP (for the CDN choice); `-` skips the password            |
| `list-all`       | Read every link of the account with one call (`ListAllAsync`), grouped by host                                      |
| `list-pages`     | Read the links page by page with `page`, `perPage` and `ip`, and follow `Next`                                      |
| `list-ids`       | Look up some links by id, to see whether they are still there or have expired                                       |
| `remove-all`     | Remove every link of the account (`RemoveAllAsync`), after you type a confirmation                                  |
| `hosts-filter`   | List the hosts of some types only: `host`, `stream` or `protect`                                                    |
| `limit-host`     | Show the limits of one host with `DownloaderLimits.Get`, which falls back to the shared `Other` entry               |
| `client-options` | Create a client with options (`BaseUrl`, `Timeout`), your own `HttpClient` and a cancellation token                 |
| `errors`         | Catch the exceptions from the specific ones to `DebridLinkApiException` (uses an invalid key on purpose, not yours) |

## Known limits

- **Early version:** Only the endpoints of the table above are implemented so far. Other endpoints (seedbox, ...) and OAuth2 helpers (device code, refresh token) follow.
- **Network and privacy:** Every call sends your API key, and the link you add, to `debrid-link.com` over HTTPS. `BaseUrl` can be pointed at your own proxy.
- **OAuth2 scopes:** With an OAuth2 access token instead of a private API key, the token needs the scope `get.account` for the account, `post.downloader` for adding links, `get.downloader` for the list, the limits and the hosts, and `delete.downloader` for removing links.
- **Personal use:** The documentation of Debrid-Link says that the API is not meant to resell their services and that an account is for personal use.
- **No rate limiting:** The library does not slow down or repeat requests. If you send too many requests, the API answers with `floodDetected` and blocks the account for about an hour, so space your requests yourself.
- **Folders:** A folder link returns several entries. Each entry has its own `DownloadUrl`.

## Tests

The test project `tests/DebridLinkSharp.Tests` is set up like the one of DLC-Sharp (xUnit v3 on .NET 11, coverage with `Microsoft.Testing.Extensions.CodeCoverage`). The tests themselves follow in a later release.

## License

BSD 3-Clause, see [LICENSE](https://github.com/MCmoderSD/Debrid-Link-Sharp/blob/master/LICENSE). "Debrid-Link" is a name of its owner and is used here only to describe compatibility.
