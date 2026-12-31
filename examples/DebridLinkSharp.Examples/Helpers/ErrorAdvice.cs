using DebridLinkSharp;

namespace Examples.Helpers;

// Turns the exceptions of the library into one line of advice.
// DebridLinkException is closed: the compiler checks that the switch covers both kinds, so it needs no default arm.
internal static class ErrorAdvice
{
    public static string Describe(DebridLinkException ex) => ex switch
    {
        DebridLinkApiException api => $"Debrid-Link refused the request ({api.ErrorCode}): {Advice(api)}",
        DebridLinkServiceException service => $"No usable answer: {Advice(service)}"
    };

    // The API answered with an error. ErrorCode tells which one, DebridLinkErrors lists the known codes.
    private static string Advice(DebridLinkApiException ex) => ex.ErrorCode switch
    {
        // All  
        DebridLinkErrors.UnknownEndpoint => "The API does not know this endpoint. The library may be out of date.",
        DebridLinkErrors.InternalError => "Debrid-Link had an internal error. Try again later.",
        DebridLinkErrors.BadToken => "The API key is invalid or expired. Create a new one.",
        DebridLinkErrors.BadArguments => "A parameter is missing or invalid. Check what you passed.",
        DebridLinkErrors.FloodDetected => "Too many requests. The account is blocked for about an hour.",
        DebridLinkErrors.FreeServerOverload => "The free servers are overloaded. Try again later, or upgrade to premium.",
        DebridLinkErrors.UnverifiedEmail => "Verify the e-mail address of the account first, or upgrade to premium.",
        DebridLinkErrors.BadId or DebridLinkErrors.BadIds => "An id is not valid. Use the ids of the links from the list.",
        DebridLinkErrors.InfringingFile => "The file is unavailable for legal reasons.",

        // Downloader
        DebridLinkErrors.NotDebrid => "Debrid-Link could not generate a download link. Try again later.",
        DebridLinkErrors.HostNotValid => "Debrid-Link does not support this host.",
        DebridLinkErrors.FileNotFound => "The file is gone from the host.",
        DebridLinkErrors.FileNotAvailable => "The file is not available on the host right now. Try again later.",
        DebridLinkErrors.BadFileUrl => "The link has an invalid format. Check the URL.",
        DebridLinkErrors.BadFilePassword => "The host protects this file with a password. Pass it to AddAsync.",
        DebridLinkErrors.NotFreeHost => "This host is not available for free accounts. Upgrade to premium.",
        DebridLinkErrors.MaintenanceHost => "The host is under maintenance. Try again later.",
        DebridLinkErrors.MaxLink or DebridLinkErrors.MaxLinkHost => "The daily link limit is reached.",
        DebridLinkErrors.MaxData or DebridLinkErrors.MaxDataHost => "The daily data limit is reached.",

        // Seedbox
        DebridLinkErrors.NotAddTorrent => "Debrid-Link could not add the torrent. Check it and try again.",
        DebridLinkErrors.TorrentTooBig => "The torrent is too big or has too many files.",
        DebridLinkErrors.MaxTorrent => "The limit of new torrents is reached.",
        DebridLinkErrors.BadTorrentFile => "The torrent file is not valid. Check the file.",
        DebridLinkErrors.MaxTransfer => "Too many torrents are transferring at once. Wait until one is done.",

        // Oauth2
        DebridLinkErrors.ServerError => "The authorization server had an error. Try again later.",
        DebridLinkErrors.AccessDenied => "The user or the app is not allowed to use this resource.",
        DebridLinkErrors.AuthorizationPending => "The user has not authorized the device yet. Keep polling.",
        DebridLinkErrors.UnsupportedGrantType => "The grant type is not supported.",
        DebridLinkErrors.UnsupportedResponseType => "The response type is not supported.",
        DebridLinkErrors.InvalidRequest => "The request is malformed or misses a parameter.",
        DebridLinkErrors.InvalidGrant => "The refresh token is invalid or expired. Start the authorization again.",
        DebridLinkErrors.InvalidScope => "The requested scope is not valid.",
        DebridLinkErrors.InvalidRedirectUri => "The redirect URI is not valid.",
        DebridLinkErrors.ExpiredToken => "The device code has expired. Create a new one.",
        DebridLinkErrors.UnauthorizedClient => "The app is not allowed to use this method.",
        DebridLinkErrors.InvalidClient => "The client id or secret is wrong.",
        _ => ex.Message
    };

    // There was no usable answer. Error tells why.
    private static string Advice(DebridLinkServiceException ex) => ex.Error switch
    {
        DebridLinkServiceError.Unreachable => "No connection. Check the network.",
        DebridLinkServiceError.Timeout => "Debrid-Link was too slow. Raise DebridLinkClientOptions.Timeout or try again later.",
        DebridLinkServiceError.InvalidResponse => $"The answer could not be read (HTTP {(int?)ex.StatusCode}).",
        _ => "Unknown problem."
    };
}
