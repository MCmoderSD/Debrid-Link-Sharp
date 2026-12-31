using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

public static class HosterLimitExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, "RapidGator"));

    public static async Task RunAsync(string apiKey, string name)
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
