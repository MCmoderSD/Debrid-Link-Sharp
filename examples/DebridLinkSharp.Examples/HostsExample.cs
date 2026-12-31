using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

public static class HostsExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey));
    public static void RunFiltered() => Settings.Run(apiKey => RunAsync(apiKey, "host,stream"));

    // Every host, or only those of some types (host, stream, protect), separated by commas.
    public static async Task RunAsync(string apiKey, string? typeList = null)
    {
        List<HostType>? types = null;

        foreach (var name in typeList?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [])
        {
            if (!Enum.TryParse<HostType>(name, ignoreCase: true, out var type) || type == HostType.Unknown || !Enum.IsDefined(type))
            {
                Console.WriteLine($"{name} is not a host type. Use host, stream or protect, several ones separated by commas.");
                return;
            }

            (types ??= []).Add(type);
        }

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
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}
