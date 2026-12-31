using DebridLinkSharp;

namespace Examples;

public static class RemoveLinksExample
{
    public static void Run() => Settings.RunWithLink(AddAndRemoveAsync);

    private static async Task AddAndRemoveAsync(string apiKey, string link)
    {
        try
        {
            var added = await new DebridLinkClient(apiKey).Downloader.AddAsync(link);
            await RunAsync(apiKey, string.Join(',', added.Select(item => item.Id)));
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }

    public static async Task RunAsync(string apiKey, string idList)
    {
        var ids = idList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (ids.Length == 0)
        {
            Console.WriteLine("Pass at least one link id, several ones separated by commas.");
            return;
        }

        var client = new DebridLinkClient(apiKey);

        try
        {
            // The answer has the ids of the links that were removed.
            var removed = await client.Downloader.RemoveAsync(ids);

            Console.WriteLine($"Removed {removed.Count} of {ids.Length} link(s):");
            foreach (var id in removed)
            {
                Console.WriteLine($"  {id}");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}