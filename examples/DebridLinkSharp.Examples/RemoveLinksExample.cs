using DebridLinkSharp;

namespace Examples;

public static class RemoveLinksExample
{
    public static void Run() => Settings.RunWithLink(RunAsync);
    public static void RunAll() => Settings.Run(RunAllAsync);

    // Adds your link and removes exactly that entry again.
    private static async Task RunAsync(string apiKey, string link)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var added = await client.Downloader.AddAsync(link);

            // The answer has the ids of the links that were removed.
            var removed = await client.Downloader.RemoveAsync(added.Select(item => item.Id));

            Console.WriteLine($"Removed {removed.Count} of {added.Count} link(s):");
            foreach (var id in removed)
            {
                Console.WriteLine($"  {id}");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // Removes every link that is currently in the account.
    private static async Task RunAllAsync(string apiKey)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var removed = await client.Downloader.RemoveAllAsync();

            Console.WriteLine($"Removed {removed.Count} link(s).");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}