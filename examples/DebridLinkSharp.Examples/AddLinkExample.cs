using DebridLinkSharp;

namespace Examples;

public static class AddLinkExample
{
    public static void Run() => Settings.RunWithLink((apiKey, link) => RunAsync(apiKey, link, password: null, ip: null));
    // Fill in the password of a protected file, and the IP of the machine that downloads it.
    public static void RunWithOptions() => Settings.RunWithLink((apiKey, link) => RunAsync(apiKey, link, password: null, ip: null));

    private static async Task RunAsync(string apiKey, string url, string? password, string? ip)
    {
        // One client can be created once and reused for many requests, also from several threads.
        var client = new DebridLinkClient(apiKey);

        // The result is always a list: one entry for a normal link, several for a folder.
        var links = await client.Downloader.AddAsync(url, password, ip);

        Console.WriteLine($"Debrid-Link returned {links.Count} link(s).");

        foreach (var link in links)
        {
            Console.WriteLine();
            Console.WriteLine($"Name:    {link.Name}");
            Console.WriteLine($"Host:    {link.Host}");

            // The size can be an estimation of the final size.
            Console.WriteLine($"Size:    {Format.Size(link.Size)}");
            Console.WriteLine($"Created: {link.Created:u}");
            Console.WriteLine($"Download: {link.DownloadUrl}");

            if (link.IsProcessing)
            {
                Console.WriteLine("The file is still being prepared on the servers of Debrid-Link. Wait before the download is started.");
            }
        }
    }
}