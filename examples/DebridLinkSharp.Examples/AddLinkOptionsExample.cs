using DebridLinkSharp;

namespace Examples;

// AddAsync with both of its options: password for a file that the host protects, and ip for the machine that downloads the file (it helps Debrid-Link to choose a CDN).
// Both are optional. The password is read from the environment, so it is not an argument of the command and can have spaces.
internal static class AddLinkOptionsExample
{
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
