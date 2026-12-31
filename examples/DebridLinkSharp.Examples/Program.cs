namespace Examples;

internal static class Program
{
    private sealed record Example(string Usage, string Description, bool NeedsArgument, Func<string, string?, Task> Run);

    // Every example gets the API key (see Helpers/Settings.cs) and, if it needs one, an argument.
    private static readonly Dictionary<string, Example> Examples = new()
    {
        ["add"] = new Example("add <link>", "Add a hoster link and print the direct download URL", true, (apiKey, link) => AddLinkExample.RunAsync(apiKey, link!)),
        ["list"] = new Example("list", "List the links of the account (first page)", false, (apiKey, _) => ListLinksExample.RunAsync(apiKey)),
        ["remove"] = new Example("remove <id[,id...]>", "Remove links from the account by id", true, (apiKey, ids) => RemoveLinksExample.RunAsync(apiKey, ids!)),
        ["hosts"] = new Example("hosts", "List the hosts that Debrid-Link supports", false, (apiKey, _) => HostsExample.RunAsync(apiKey)),
        ["limits"] = new Example("limits [all]", "Show the daily limits and how much of them is used (all: every host)", false, (apiKey, mode) => LimitsExample.RunAsync(apiKey, mode == "all")),
        ["account"] = new Example("account", "Show everything Debrid-Link tells about the account, in sections", false, (apiKey, _) => AccountInfoExample.RunAsync(apiKey)),
        ["add-options"] = new Example("add-options <link> [ip]", "Add a link with an IP and, from DEBRID_LINK_FILE_PASSWORD, a file password", true, (apiKey, arguments) => AddLinkExample.RunWithOptionsAsync(apiKey, arguments!)),
        ["list-all"] = new Example("list-all [ip]", "Read every link of the account with one call", false, (apiKey, ip) => ListLinksExample.RunAllAsync(apiKey, ip)),
        ["list-pages"] = new Example("list-pages [perPage] [ip]", "Read the links page by page, with page, perPage and ip", false, (apiKey, arguments) => ListLinksExample.RunPagesAsync(apiKey, arguments)),
        ["list-ids"] = new Example("list-ids <id[,id...]>", "Look up some links by id", true, (apiKey, ids) => ListLinksExample.RunByIdsAsync(apiKey, ids!)),
        ["remove-all"] = new Example("remove-all", "Remove EVERY link of the account, after a confirmation", false, (apiKey, _) => RemoveLinksExample.RunAllAsync(apiKey)),
        ["hosts-filter"] = new Example("hosts-filter <type[,type...]>", "List the hosts of some types: host, stream, protect", true, (apiKey, types) => HostsExample.RunAsync(apiKey, types!)),
        ["limit-host"] = new Example("limit-host <hoster>", "Show the limits of one host, for example RapidGator", true, (apiKey, hoster) => LimitsExample.RunHosterAsync(apiKey, hoster!)),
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

        var apiKey = Settings.ApiKey;
        if (apiKey == "")
        {
            Console.WriteLine(Settings.ApiKeyMissing);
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
        Console.WriteLine($"The API key is read from settings.json or the environment variable {Settings.ApiKeyVariable}.");
        Console.WriteLine("Note: the key and everything you pass is sent to debrid-link.com.");
    }
}
