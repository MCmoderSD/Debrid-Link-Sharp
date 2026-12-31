using DebridLinkSharp;

namespace Examples;

// Reads every link of the account with one call. The library walks through the pages for you, 500 links per page.
// ip is optional: the address of the machine that downloads the files, which helps Debrid-Link to choose a CDN.
public static class ListAllExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, null));

    public static async Task RunAsync(string apiKey, string? ip)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var links = await client.Downloader.ListAllAsync(ip);

            Console.WriteLine($"{links.Count} link(s), {Format.Size(links.Sum(link => link.Size))} in total, {links.Count(link => link.Expired)} expired");
            Console.WriteLine();

            foreach (var group in links.GroupBy(link => link.Host).OrderByDescending(group => group.Count()))
            {
                Console.WriteLine($"  {group.Key,-20}{group.Count(),5} link(s)  {Format.Size(group.Sum(link => link.Size))}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (DebridLinkException ex)
        {
            Console.WriteLine(ErrorAdvice.Describe(ex));
        }
    }
}
