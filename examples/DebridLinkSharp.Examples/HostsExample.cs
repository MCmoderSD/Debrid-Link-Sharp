using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

public static class HostsExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, types: null));
    public static void RunFiltered() => Settings.Run(apiKey => RunAsync(apiKey, [HostType.Host, HostType.Stream]));

    private static async Task RunAsync(string apiKey, IEnumerable<HostType>? types)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var hosts = await client.Downloader.GetHostsAsync(types);

            Console.WriteLine($"{hosts.Count} hosts, {hosts.Count(host => host.IsOnline)} online, {hosts.Count(host => host.IsFree)} free");
            Console.WriteLine($"Types: {string.Join(", ", hosts.GroupBy(host => host.Type).Select(group => $"{group.Key} {group.Count()}"))}");
            Console.WriteLine();

            foreach (var host in hosts.OrderBy(host => host.Type).ThenBy(host => host.Name, StringComparer.OrdinalIgnoreCase))
            {
                var domains = string.Join(", ", host.Domains.Take(3)) + (host.Domains.Count > 3 ? ", ..." : "");
                Console.WriteLine($"  {host.Name,-26}{host.Type,-8}{(host.IsOnline ? "online " : "offline")}  {(host.IsFree ? "free   " : "premium")}  {domains}");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}