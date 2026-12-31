using DebridLinkSharp;

namespace Examples;

public static class RemoveLinksExample
{
    public static void Run() => Settings.RunWithLink(AddAndRemoveAsync);
    public static void RunAll() => Settings.Run(RunAllAsync);

    // Adds your link and removes exactly that entry again.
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

    // Removes EVERY link of the account, after you type the confirmation.
    public static async Task RunAllAsync(string apiKey)
    {
        var client = new DebridLinkClient(apiKey);
        var removing = false;

        try
        {
            var links = await client.Downloader.ListAllAsync();
            if (links.Count == 0)
            {
                Console.WriteLine("The account has no links.");
                return;
            }

            Console.WriteLine($"This removes all {links.Count} link(s) of the account.");
            Console.Write("Type \"remove all\" to go on: ");

            // Anything but the exact words, also the end of the input, removes nothing.
            if (Console.ReadLine()?.Trim() != "remove all")
            {
                Console.WriteLine("Nothing was removed.");
                return;
            }

            // RemoveAllAsync reads the list again, so it can remove another number than the one shown above.
            removing = true;
            var removed = await client.Downloader.RemoveAllAsync();

            Console.WriteLine($"Removed {removed.Count} link(s).");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));

            // The removal runs in several requests. If one fails, the ones before it have already removed their links.
            if (removing)
            {
                Console.WriteLine("Some links may be removed already. Run list-all to see what is left.");
            }
        }
    }
}
