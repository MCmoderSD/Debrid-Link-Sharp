using DebridLinkSharp;
using DebridLinkSharp.Models.Downloader;

namespace Examples;

// Lists the hosts of some types only. A host is of the type Host (a file host), Stream (a streaming site) or Protect.
// Without types, GetHostsAsync gives every host. Unknown cannot be asked for, and neither can an empty list.
public static class HostsFilterExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, "host,stream"));

    public static async Task RunAsync(string apiKey, string typeList)
    {
        var types = new List<HostType>();

        foreach (var name in typeList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!Enum.TryParse<HostType>(name, ignoreCase: true, out var type) || type == HostType.Unknown || !Enum.IsDefined(type))
            {
                Console.WriteLine($"{name} is not a host type. Use host, stream or protect, several ones separated by commas.");
                return;
            }

            types.Add(type);
        }

        var client = new DebridLinkClient(apiKey);

        try
        {
            var hosts = await client.Downloader.GetHostsAsync(types);

            Console.WriteLine($"{hosts.Count} host(s) of the type {string.Join(", ", types)}, {hosts.Count(host => host.IsOnline)} online");
            Console.WriteLine();

            foreach (var host in hosts.OrderBy(host => host.Name, StringComparer.OrdinalIgnoreCase))
            {
                Console.WriteLine($"  {host.Name,-26}{host.Type,-8}{(host.IsOnline ? "online" : "offline")}");
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}
