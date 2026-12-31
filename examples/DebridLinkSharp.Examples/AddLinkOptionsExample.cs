using DebridLinkSharp;

namespace Examples;

public static class AddLinkOptionsExample
{
    public static void Run() => Settings.RunWithLink(RunAsync);

    private const string PasswordVariable = "DEBRID_LINK_FILE_PASSWORD";

    public static async Task RunAsync(string apiKey, string argument)
    {
        var parts = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var url = parts[0];
        var ip = parts.Length > 1 ? parts[1] : null;
        var password = Environment.GetEnvironmentVariable(PasswordVariable);

        var client = new DebridLinkClient(apiKey);

        try
        {
            var links = await client.Downloader.AddAsync(url, password, ip);

            Console.WriteLine($"Debrid-Link returned {links.Count} link(s).");
            foreach (var link in links)
            {
                Console.WriteLine($"  {link.Name}  {Format.Size(link.Size)}");
                Console.WriteLine($"  {link.DownloadUrl}");
            }
        }
        catch (BadFilePasswordException)
        {
            // A specific exception for one case. Every error code of the API has one.
            Console.WriteLine($"The password is wrong, or the file needs one. Set it in the environment variable {PasswordVariable}.");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}
