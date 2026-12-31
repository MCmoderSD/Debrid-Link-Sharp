using DebridLinkSharp;

namespace Examples;

// Looks up some links by id with ListAsync(ids: ...), at most 500 of them. It is a quick way to see whether links are still there or have expired,
// without reading the whole account. The ids are the ones that the list examples print, separated by commas.
public static class ListByIdsExample
{
    public static void Run() => Settings.Run(apiKey => RunAsync(apiKey, null));

    // Without ids (the Run button) the first three links of the account are looked up.
    public static async Task RunAsync(string apiKey, string? idList)
    {
        var client = new DebridLinkClient(apiKey);

        try
        {
            var ids = idList?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                      ?? (await client.Downloader.ListAsync()).Items.Take(3).Select(link => link.Id).ToArray();
            if (ids.Length == 0)
            {
                Console.WriteLine("No ids to look up. Add a link first, or pass ids separated by commas.");
                return;
            }

            // perPage 500 is the most a page can have, so all the ids come back on the first page.
            var result = await client.Downloader.ListAsync(perPage: 500, ids: ids);

            foreach (var id in ids)
            {
                var link = result.Items.FirstOrDefault(item => item.Id == id);

                Console.WriteLine(link == null
                    ? $"  {id}  not found (removed, or never added)"
                    : $"  {id}  {link.Name}  {(link.Expired ? "expired, add it again" : link.IsProcessing ? "still processing" : "ready")}");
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
