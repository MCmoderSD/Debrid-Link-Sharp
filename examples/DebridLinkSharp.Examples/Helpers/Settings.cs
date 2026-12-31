using System.Runtime.CompilerServices;
using System.Text.Json;
using DebridLinkSharp;

namespace Examples.Helpers;

// Your API key and a hoster link for the examples, from settings.json next to the project file. git ignores that file,
// copy settings.example.json to create it. The API key can also come from the environment variable.
internal static class Settings
{
    private const string ApiKeyVariable = "DEBRID_LINK_API_KEY";
    private const string ApiKeyMissing = $"Set your API key (https://debrid-link.com/webapp/apikey) in settings.json or in the environment variable {ApiKeyVariable}.";

    private sealed record Values(string? ApiKey, string? Link);

    private static readonly Values Stored = Read();

    public static string ApiKey => string.IsNullOrWhiteSpace(Stored.ApiKey) ? Environment.GetEnvironmentVariable(ApiKeyVariable) ?? "" : Stored.ApiKey;

    // For the Run button of an example: says what is missing, or runs the example and waits for it to end.
    public static void Run(Func<string, Task> example)
    {
        if (ApiKey == "")
        {
            Console.WriteLine(ApiKeyMissing);
            return;
        }

        try
        {
            example(ApiKey).GetAwaiter().GetResult();
        }
        catch (Exception ex) when (ex is DebridLinkException or ArgumentException)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public static void RunWithLink(Func<string, string, Task> example) => Run(apiKey =>
    {
        if (!string.IsNullOrWhiteSpace(Stored.Link))
        {
            return example(apiKey, Stored.Link);
        }

        Console.WriteLine("Set a hoster link in settings.json.");
        return Task.CompletedTask;
    });

    // The path comes from this source file, so it is right however an example is started, and an edit of settings.json needs no build.
    private static Values Read([CallerFilePath] string source = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(source)!, "..", "settings.json");
        var empty = new Values(null, null);

        if (!File.Exists(path))
        {
            return empty;
        }

        try
        {
            return JsonSerializer.Deserialize<Values>(File.ReadAllText(path), JsonSerializerOptions.Web) ?? empty;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"settings.json could not be read: {ex.Message}");
            return empty;
        }
    }
}