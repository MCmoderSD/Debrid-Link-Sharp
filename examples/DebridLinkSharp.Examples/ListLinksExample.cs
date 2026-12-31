using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

public static class ListLinksExample
{
    public static void Run() => Settings.Run(RunAsync);
    public static void RunPages() => Settings.Run(apiKey => RunPagesAsync(apiKey, "100"));
    public static void RunAll() => Settings.Run(apiKey => RunAllAsync(apiKey, null));
    public static void RunByIds() => Settings.Run(apiKey => RunByIdsAsync(apiKey, null));

    // The first page of the links.
    public static async Task RunAsync(string apiKey)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var page = await client.Downloader.ListAsync();

            Console.WriteLine($"Page {page.Page + 1} of {Math.Max(page.Pages, 1)}, {page.Items.Count} link(s)");

            foreach (DownloaderLink link in page.Items)
            {
                Console.WriteLine();
                Console.WriteLine($"  {link.Name}");
                Console.WriteLine($"    Id      {link.Id}");
                Console.WriteLine($"    Host    {link.Host}");
                Console.WriteLine($"    Size    {Format.Size(link.Size)}");
                Console.WriteLine($"    Added   {link.Created:u}");
                Console.WriteLine($"    Status  {Status(link)}");
            }

            if (page.HasNext)
            {
                Console.WriteLine();
                Console.WriteLine($"There is more: call ListAsync(page: {page.Next}) for the next page.");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }

    // Page by page. perPage is 20 to 500, Debrid-Link uses 100 if it is left out.
    public static async Task RunPagesAsync(string apiKey, string? argument)
    {
        var parts = argument?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];

        int? perPage = null;
        if (parts.Length > 0)
        {
            if (!int.TryParse(parts[0], out var number))
            {
                Console.WriteLine($"{parts[0]} is not a number. Usage: list-pages [perPage] [ip]");
                return;
            }

            perPage = number;
        }

        var ip = parts.Length > 1 ? parts[1] : null;
        var client = new DebridLinkClient(apiKey);

        try
        {
            var page = 0;

            while (true)
            {
                var result = await client.Downloader.ListAsync(page, perPage, ip);

                // Next and Previous are page numbers, or -1 if there is none. HasNext and HasPrevious say the same.
                Console.WriteLine($"Page {result.Page + 1} of {Math.Max(result.Pages, 1)}: {result.Items.Count} link(s), next {(result.HasNext ? result.Next : "none")}, previous {(result.HasPrevious ? result.Previous : "none")}");

                foreach (var link in result.Items)
                {
                    Console.WriteLine($"  {link.Id}  {link.Name}");
                }

                if (!result.HasNext)
                {
                    break;
                }

                page = result.Next;
            }
        }
        catch (ArgumentException ex)
        {
            // For example a perPage below 20 or above 500: the library refuses it before it sends anything.
            Console.WriteLine(ex.Message);
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }

    // Every link with one call, the library walks through the pages.
    public static async Task RunAllAsync(string apiKey, string? ip)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var links = await client.Downloader.ListAllAsync(ip);

            Console.WriteLine($"{links.Count} link(s), {Format.Size(links.Sum(link => link.Size))} in total, {links.Count(link => link.Expired)} expired");
            Console.WriteLine();

            foreach (var group in links.GroupBy(link => link.Host).OrderByDescending(group => group.Count()))
            {
                Console.WriteLine($"  {group.Key,-20}{group.Count(),5} link(s)  {Format.Size(group.Sum(link => link.Size))}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }

    // Some links by id. Without ids (the button) the first three links of the account.
    public static async Task RunByIdsAsync(string apiKey, string? idList)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var ids = idList?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                      ?? (await client.Downloader.ListAsync()).Items.Take(3).Select(link => link.Id).ToArray();
            if (ids.Length == 0)
            {
                Console.WriteLine("No ids to look up. Add a link first, or pass ids separated by commas.");
                return;
            }

            // perPage 500 is the most a page can have, so all the ids come back on the first page.
            var result = await client.Downloader.ListAsync(perPage: 500, ids: ids);

            foreach (var id in ids)
            {
                var link = result.Items.FirstOrDefault(item => item.Id == id);

                Console.WriteLine(link == null
                    ? $"  {id}  not found (removed, or never added)"
                    : $"  {id}  {link.Name}  {Status(link)}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }

    private static string Status(DownloaderLink link) => link.Expired ? "expired, add it again" : link.IsProcessing ? "still processing" : "ready";
}
