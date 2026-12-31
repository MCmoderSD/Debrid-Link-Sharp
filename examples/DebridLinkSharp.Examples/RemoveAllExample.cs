using DebridLinkSharp;

namespace Examples;

// Removes EVERY link of the account with RemoveAllAsync. Because that is a lot to lose, the example says how many links it is and only goes on if you type the confirmation.
// RemoveAllAsync reads all the ids first and then removes them, in as few requests as fit into a URL.
public static class RemoveAllExample
{
    public static void Run() => Settings.Run(RunAsync);

    public static async Task RunAsync(string apiKey)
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
