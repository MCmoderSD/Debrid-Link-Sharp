using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

public static class LimitsExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey));
    public static void RunAll() => Settings.Run(apiKey => RunAsync(apiKey, all: true));
    public static void RunHoster() => Settings.Run(apiKey => RunHosterAsync(apiKey, "RapidGator"));

    public static async Task RunAsync(string apiKey, bool all = false)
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
                Console.WriteLine(all ? "The answer has no hosts." : "No host is used right now. Pass all to see every host.");
                return;
            }

            Console.WriteLine(all ? $"All hosts ({limits.Hosters.Count})" : $"Hosts in use ({limits.Hosters.Count})");
            foreach (var hoster in limits.Hosters)
            {
                // Every limit of a host is a pair: Current is what is used today, Value is the limit.
                // The entry Other is the limit that all hosts share which have no entry of their own.
                Console.WriteLine($"  {hoster.Hoster,-20}{Format.Size(hoster.DaySize.Current)} of {Format.Size(hoster.DaySize.Value)}, {hoster.DayCount.Current} of {hoster.DayCount.Value} links");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }

    public static async Task RunHosterAsync(string apiKey, string name)
    {
        // TryParse also takes numbers and comma lists, so the result has to be a defined host with the name that was typed.
        if (!Enum.TryParse<Hoster>(name, ignoreCase: true, out var hoster) || !Enum.IsDefined(hoster)
            || !name.Equals(hoster.ToString(), StringComparison.OrdinalIgnoreCase) || hoster is Hoster.Unknown or Hoster.Other)
        {
            Console.WriteLine($"{name} is not a host. Use the name of a Hoster, for example RapidGator or Mega.");
            return;
        }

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
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}
