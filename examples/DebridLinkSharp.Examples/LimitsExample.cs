using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

public static class LimitsExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, all: false));
    public static void RunAll() => Settings.Run(apiKey => RunAsync(apiKey, all: true));
    public static void RunHoster() => Settings.Run(apiKey => RunHosterAsync(apiKey, Hoster.RapidGator));

    private static async Task RunAsync(string apiKey, bool all)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var limits = await client.Downloader.GetLimitsAsync(all);

            Console.WriteLine($"Usage        {limits.UsagePercent:0.##} %");
            Console.WriteLine($"Next reset   in {(int)limits.NextReset.TotalHours} h {limits.NextReset.Minutes} min");

            Console.WriteLine();
            if (limits.Hosters.Count == 0)
            {
                Console.WriteLine(all ? "The answer has no hosts." : "No host is used right now. Press RunAll to see every host.");
                return;
            }

            Console.WriteLine(all ? $"All hosts ({limits.Hosters.Count})" : $"Hosts in use ({limits.Hosters.Count})");
            foreach (var hoster in limits.Hosters)
            {
                Console.WriteLine($"  {hoster.Hoster,-20}{Format.Size(hoster.DaySize.Current)} of {Format.Size(hoster.DaySize.Value)}, {hoster.DayCount.Current} of {hoster.DayCount.Value} links");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static async Task RunHosterAsync(string apiKey, Hoster hoster)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var limits = await client.Downloader.GetLimitsAsync(all: true);
            var limit = limits.Get(hoster);

            if (limit == null)
            {
                Console.WriteLine("The answer has no entry for this host, and no entry Other either.");
                return;
            }

            Console.WriteLine(limit.Hoster == Hoster.Other ? $"{hoster} has no limits of its own, the shared limits (Other) apply:" : $"{hoster}:");
            Console.WriteLine($"  Data   {Format.Size(limit.DaySize.Current)} of {Format.Size(limit.DaySize.Value)}");
            Console.WriteLine($"  Links  {limit.DayCount.Current} of {limit.DayCount.Value}");
            Console.WriteLine($"  Next reset in {(int)limits.NextReset.TotalHours} h {limits.NextReset.Minutes} min");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}