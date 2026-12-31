using DebridLinkSharp;

namespace Examples;

public static class AddLinkExample
{
    public static void Run() => Settings.RunWithLink(RunAsync);
    public static void RunWithOptions() => Settings.RunWithLink((apiKey, link) => RunWithOptionsAsync(apiKey, link, password: null, ip: null));

    private static async Task RunAsync(string apiKey, string url)
    {
        // One client can be created once and reused for many requests, also from several threads.
        var client = new DebridLinkClient(apiKey);

        try
        {
            // The result is always a list: one entry for a normal link, several for a folder.
            var links = await client.Downloader.AddAsync(url);

            Console.WriteLine($"Debrid-Link returned {links.Count} link(s).");

            foreach (var link in links)
            {
                Console.WriteLine();
                Console.WriteLine($"Name:    {link.Name}");
                Console.WriteLine($"Host:    {link.Host}");

                // The size can be an estimation of the final size.
                Console.WriteLine($"Size:    {link.Size} bytes");
                Console.WriteLine($"Created: {link.Created:u}");
                Console.WriteLine($"Download: {link.DownloadUrl}");

                if (link.IsProcessing)
                {
                    Console.WriteLine("The file is still being prepared on the servers of Debrid-Link. Wait before the download is started.");
                }
            }
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // With the password of a protected file, and the IP of the machine that downloads it.
    private static async Task RunWithOptionsAsync(string apiKey, string url, string? password, string? ip)
    {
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
            Console.WriteLine("The password is wrong, or the file needs one. Change it in RunWithOptions.");
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}