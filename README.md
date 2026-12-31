# DebridLinkSharp

A small .NET client for the **[Debrid-Link](https://debrid-link.com) API v2**. You give it a hoster link and get back the direct download URL, the file name, the size and the host as plain objects. It also reads your account, your links, the supported hosts and the daily limits.

- .NET 11 with no third-party dependencies, AOT compatible
- Plain model classes, JSON serializers generated at compile time
- A typed exception for every error code of the API

**[Read the documentation in the Wiki](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki)**

> Not affiliated with Debrid-Link.

## Installation

```bash
dotnet add package DebridLinkSharp
```

## Quick start

```csharp
using DebridLinkSharp;

// A private API key (https://debrid-link.com/webapp/apikey) or an OAuth2 access token.
var client = new DebridLinkClient(apiKey);

// A normal link gives one entry, a folder link one entry per file.
foreach (var link in await client.Downloader.AddAsync("https://hoster.example/file/abc"))
{
    Console.WriteLine($"{link.Name}  {link.Size} bytes  {link.Host}");
    Console.WriteLine($"  {link.DownloadUrl}");
}
```

## What it can do

| Method | What it does |
|---|---|
| `Account.GetInfoAsync` | [Account type, premium time, points and settings](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Account) |
| `Downloader.AddAsync` | [Add a link and get the download URL](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Downloader-Links#addasync) |
| `Downloader.ListAsync`, `ListAllAsync` | [Read your links, by page or all at once](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Downloader-Links#listasync) |
| `Downloader.RemoveAsync`, `RemoveAllAsync` | [Remove some links, or all of them](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Downloader-Links#removeasync) |
| `Downloader.GetHostsAsync` | [The supported hosts](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Hosts-and-Limits#gethostsasync) |
| `Downloader.GetLimitsAsync` | [The daily limits](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Hosts-and-Limits#getlimitsasync) |

## Errors

```csharp
try
{
    await client.Downloader.AddAsync(url);
}
catch (MaxLinkException)
{
    // The daily link limit is reached.
}
catch (DebridLinkException ex)
{
    // Any other error of the API, or no usable answer.
    Console.WriteLine(ex.Message);
}
```

All exceptions and error codes are on the [Errors](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Errors) page.

## Good to know

- **`RemoveAllAsync` removes every link of your account** without asking.
- The library does not slow down or repeat requests. Too many of them block your account for about an hour (`floodDetected`).
- Your API key and links are sent to `debrid-link.com`. A Debrid-Link account is for personal use.
- Only the account and the downloader are implemented so far, see [Known limits](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Known-Limits).

## Documentation

| Page | |
|---|---|
| [Getting started](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Getting-Started) | API key, OAuth2 scopes, first calls |
| [Client and options](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Client-and-Options) | `BaseUrl`, `Timeout`, your own `HttpClient` |
| [Hoster list](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Hoster-List) | Every member of the `Hoster` enum |
| [Examples and tests](https://github.com/MCmoderSD/Debrid-Link-Sharp/wiki/Examples-and-Tests) | Run the examples from your IDE |

## License

BSD 3-Clause, see [LICENSE](https://github.com/MCmoderSD/Debrid-Link-Sharp/blob/master/LICENSE). "Debrid-Link" is a name of its owner and is used here only to describe compatibility.
