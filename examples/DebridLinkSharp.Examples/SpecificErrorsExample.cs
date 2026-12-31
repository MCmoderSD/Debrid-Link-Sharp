using DebridLinkSharp;

namespace Examples;

// The exceptions of the library, caught from the specific to the general. Every error code of the API has an exception class of its own, named after the code:
// BadTokenException, FloodDetectedException, MaxLinkException and so on. DebridLinkApiException catches every other API error, also a code that this version does not know yet,
// so it comes after the specific ones. DebridLinkServiceException is the other kind: there was no usable answer at all.
// The example uses a key that is not valid on purpose, so the API answers badToken, and the first catch handles it. It does not use your API key.
public static class SpecificErrorsExample
{
    public static void Run() => RunAsync().GetAwaiter().GetResult();

    public static async Task RunAsync()
    {
        var client = new DebridLinkClient("this-key-is-not-valid");

        try
        {
            await client.Account.GetInfoAsync();
        }
        catch (BadTokenException)
        {
            Console.WriteLine("BadTokenException: the key is invalid or expired. Create a new one.");
        }
        catch (FloodDetectedException)
        {
            Console.WriteLine("FloodDetectedException: too many requests. The account is blocked for about an hour.");
        }
        catch (DebridLinkApiException ex)
        {
            Console.WriteLine($"Another error of the API: {ex.ErrorCode} (HTTP {(int?)ex.StatusCode})");
        }
        catch (DebridLinkServiceException ex)
        {
            Console.WriteLine($"No usable answer: {ex.Error}");
        }

        // Note: DebridLinkSharp.FileNotFoundException has the same name as System.IO.FileNotFoundException.
        // With using DebridLinkSharp and the implicit usings, write the full name when you catch it: catch (DebridLinkSharp.FileNotFoundException).
    }
}
