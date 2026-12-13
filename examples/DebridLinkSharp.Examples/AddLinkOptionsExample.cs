using DebridLinkSharp;

namespace Examples;

// AddAsync with both of its options: password for a file that the host protects, and ip for the machine that downloads the file (it helps Debrid-Link to choose a CDN).
// Both are optional. Pass a minus sign as the password to skip it and still give an ip.
internal static class AddLinkOptionsExample
{
    public static async Task RunAsync(string apiKey, string argument)
    {
        var parts = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var url = parts[0];
        var password = parts.Length > 1 && parts[1] != "-" ? parts[1] : null;
        var ip = parts.Length > 2 ? parts[2] : null;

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
            Console.WriteLine("The password is wrong, or the file needs one. Pass it as the second argument.");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}