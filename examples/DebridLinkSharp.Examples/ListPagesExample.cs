using DebridLinkSharp;

namespace Examples;

// Reads the links page by page with ListAsync. page is the page to ask for (the first is 0), perPage is how many links a page has (20 to 500, Debrid-Link uses 100 if it is left out).
// Use it when you do not want all the links at once. ListAllAsync does this loop for you.
public static class ListPagesExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, "100"));

    public static async Task RunAsync(string apiKey, string? argument)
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
}
