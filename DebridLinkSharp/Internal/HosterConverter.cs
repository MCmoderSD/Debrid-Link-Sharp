using DebridLinkSharp.Models.Downloader;

namespace DebridLinkSharp.Internal;

internal static class HosterNames
{
    public static readonly (string Wire, Hoster Value)[] Table = [.. Enum.GetValues<Hoster>().Where(hoster => hoster != Hoster.Unknown).Select(hoster => (NameOf(hoster), hoster))];

    public static Hoster Parse(string name)
    {
        foreach (var (wire, hoster) in Table)
        {
            if (string.Equals(wire, name, StringComparison.OrdinalIgnoreCase))
            {
                return hoster;
            }
        }

        return Hoster.Unknown;
    }

    // The name in the API is the member in lower case, except for these.
    private static string NameOf(Hoster hoster) => hoster switch
    {
        Hoster.Other => "_other_",
        Hoster.OneFichier => "1fichier",
        Hoster.FourTube => "4tube",
        Hoster.AddAnime => "add-anime",
        Hoster.HentaiAnimestigma => "hentai-animestigma",
        Hoster.ItarTass => "itar-tass",
        Hoster.StreamCz => "stream-cz",
        Hoster.TuTv => "tu-tv",
        _ => hoster.ToString().ToLowerInvariant()
    };
}

internal sealed class HosterConverter() : WireEnumConverter<Hoster>(HosterNames.Table);