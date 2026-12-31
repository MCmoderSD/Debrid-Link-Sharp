namespace Examples;

internal static class Program
{
    private const string ApiKeyVariable = "DEBRID_LINK_API_KEY";

    private sealed record Example(string Usage, string Description, bool NeedsArgument, Func<string, string?, Task> Run);

    // Every example gets the API key, which is read from the environment so it stays out of the shell history, and, if it needs one, an argument.
    private static readonly Dictionary<string, Example> Examples = new()
    {
        ["add"] = new Example("add <link>", "Add a hoster link and print the direct download URL", true, (apiKey, link) => AddLinkExample.RunAsync(apiKey, link!)),
        ["list"] = new Example("list", "List the links of the account (first page)", false, (apiKey, _) => ListLinksExample.RunAsync(apiKey)),
        ["limits"] = new Example("limits", "Show the daily limits and how much of them is used", false, (apiKey, _) => LimitsExample.RunAsync(apiKey)),
        ["limits-all"] = new Example("limits-all", "Show the daily limits of every host", false, (apiKey, _) => LimitsExample.RunAsync(apiKey, all: true)),
        ["hosts"] = new Example("hosts", "List the hosts that Debrid-Link supports", false, (apiKey, _) => HostsExample.RunAsync(apiKey)),
        ["remove"] = new Example("remove <id[,id...]>", "Remove links from the account by id", true, (apiKey, ids) => RemoveLinksExample.RunAsync(apiKey, ids!)),
        ["account"] = new Example("account", "Show everything Debrid-Link tells about the account, in sections", false, (apiKey, _) => AccountInfoExample.RunAsync(apiKey)),
        ["add-options"] = new Example("add-options <link> [ip]", "Add a link with an IP and, from DEBRID_LINK_FILE_PASSWORD, a file password", true, (apiKey, arguments) => AddLinkOptionsExample.RunAsync(apiKey, arguments!)),
        ["list-all"] = new Example("list-all [ip]", "Read every link of the account with one call", false, (apiKey, ip) => ListAllExample.RunAsync(apiKey, ip)),
        ["list-pages"] = new Example("list-pages [perPage] [ip]", "Read the links page by page, with page, perPage and ip", false, (apiKey, arguments) => ListPagesExample.RunAsync(apiKey, arguments)),
        ["list-ids"] = new Example("list-ids <id[,id...]>", "Look up some links by id", true, (apiKey, ids) => ListByIdsExample.RunAsync(apiKey, ids!)),
        ["remove-all"] = new Example("remove-all", "Remove EVERY link of the account, after a confirmation", false, (apiKey, _) => RemoveAllExample.RunAsync(apiKey)),
        ["hosts-filter"] = new Example("hosts-filter <type[,type...]>", "List the hosts of some types: host, stream, protect", true, (apiKey, types) => HostsFilterExample.RunAsync(apiKey, types!)),
        ["limit-host"] = new Example("limit-host <hoster>", "Show the limits of one host, for example RapidGator", true, (apiKey, hoster) => HosterLimitExample.RunAsync(apiKey, hoster!)),
        ["client-options"] = new Example("client-options", "Create a client with options, your own HttpClient and a cancellation token", false, (apiKey, _) => ClientOptionsExample.RunAsync(apiKey)),
        ["errors"] = new Example("errors", "Catch the exceptions from specific to general (uses an invalid key on purpose)", false, (_, _) => SpecificErrorsExample.RunAsync())
    };

    private static async Task<int> Main(string[] args)
    {
        // Every <...> or [...] in a usage stands for one argument, so more arguments than spaces in it are a mistake.
        if (args.Length < 1 || !Examples.TryGetValue(args[0], out var example) || (example.NeedsArgument && args.Length < 2)
            || args.Length - 1 > example.Usage.Count(character => character == ' '))
        {
            PrintUsage();
            return 1;
        }

        var apiKey = Environment.GetEnvironmentVariable(ApiKeyVariable);
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine($"Set the environment variable {ApiKeyVariable} to your Debrid-Link API key (https://debrid-link.com/webapp/apikey).");
            return 1;
        }

        // Everything after the name is the argument, so an example can take several values separated by spaces.
        await example.Run(apiKey, args.Length > 1 ? string.Join(' ', args.Skip(1)) : null);
        return 0;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage: dotnet run --project examples/DebridLinkSharp.Examples -- <example> [argument]");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        foreach (var example in Examples.Values)
        {
            Console.WriteLine($"  {example.Usage,-36}{example.Description}");
        }

        Console.WriteLine();
        Console.WriteLine($"The API key is read from the environment variable {ApiKeyVariable}.");
        Console.WriteLine("Note: the key is sent to debrid-link.com.");
    }
}
