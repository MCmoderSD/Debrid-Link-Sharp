namespace DebridLinkSharp;

public static class DebridLinkErrors
{
    // All

    public const string UnknownEndpoint = "unknowR";

    public const string InternalError = "internalError";

    public const string BadToken = "badToken";

    public const string BadArguments = "badArguments";

    public const string FloodDetected = "floodDetected";

    public const string FreeServerOverload = "freeServerOverload";

    public const string UnverifiedEmail = "unverifiedEmail";

    public const string BadId = "badId";

    // Not in the table of the documentation, which has badId: the API answers badIds for an id of the wrong form.
    public const string BadIds = "badIds";

    public const string InfringingFile = "infringingFile";

    
    // Downloader

    public const string NotDebrid = "notDebrid";

    public const string HostNotValid = "hostNotValid";

    public const string FileNotFound = "fileNotFound";

    public const string FileNotAvailable = "fileNotAvailable";

    public const string BadFileUrl = "badFileUrl";

    public const string BadFilePassword = "badFilePassword";

    public const string NotFreeHost = "notFreeHost";

    public const string MaintenanceHost = "maintenanceHost";

    public const string MaxLink = "maxLink";

    public const string MaxLinkHost = "maxLinkHost";

    public const string MaxData = "maxData";

    public const string MaxDataHost = "maxDataHost";

    
    // Seedbox

    public const string NotAddTorrent = "notAddTorrent";

    public const string TorrentTooBig = "torrentTooBig";

    public const string MaxTorrent = "maxTorrent";

    public const string BadTorrentFile = "badTorrentFile";

    public const string MaxTransfer = "maxTransfer";

    
    // Oauth2

    public const string ServerError = "server_error";

    public const string AccessDenied = "access_denied";

    public const string AuthorizationPending = "authorization_pending";

    public const string UnsupportedGrantType = "unsupported_grant_type";

    public const string UnsupportedResponseType = "unsupported_response_type";

    public const string InvalidRequest = "invalid_request";

    public const string InvalidGrant = "invalid_grant";

    public const string InvalidScope = "invalid_scope";

    public const string InvalidRedirectUri = "invalid_redirect_uri";

    public const string ExpiredToken = "expired_token";

    public const string UnauthorizedClient = "unauthorized_client";

    public const string InvalidClient = "invalid_client";

    
    internal static string? Describe(string errorCode)
    {
        return errorCode switch
        {
            // All
            UnknownEndpoint => "Unknown API endpoint.",
            InternalError => "An internal error occurred, please retry later.",
            BadToken => "The API key or access token is invalid or expired.",
            BadArguments => "One or more parameters are missing or invalid.",
            FloodDetected => "Too many requests, the account is blocked for about an hour.",
            FreeServerOverload => "The free servers are overloaded, please retry later.",
            UnverifiedEmail => "A free account has to verify its email address first.",
            BadId or BadIds => "The provided ID(s) are invalid.",
            InfringingFile => "The file is unavailable for legal reasons.",

            // Downloader
            NotDebrid => "Unable to generate a download link for this link, please retry later.",
            HostNotValid => "This host or domain is not supported.",
            FileNotFound => "The file was not found on the host.",
            FileNotAvailable => "The file is temporarily unavailable on the host.",
            BadFileUrl => "The link format is invalid.",
            BadFilePassword => "The file password is incorrect.",
            NotFreeHost => "This host is not available for free users.",
            MaintenanceHost => "This host is under maintenance, please retry later.",
            MaxLink => "The daily link limit is reached.",
            MaxLinkHost => "The daily link limit for this host is reached.",
            MaxData => "The daily data limit is reached.",
            MaxDataHost => "The daily data limit for this host is reached.",

            // Seedbox
            NotAddTorrent => "The torrent could not be added.",
            TorrentTooBig => "The torrent is too big or has too many files.",
            MaxTorrent => "The maximum number of new torrents is reached.",
            BadTorrentFile => "The torrent file is invalid.",
            MaxTransfer => "The limit of simultaneous torrent transfers is reached.",

            // Oauth2
            ServerError => "The server encountered an unexpected error, please retry later.",
            AccessDenied => "The user or the app does not have enough permission for this resource.",
            AuthorizationPending => "The authorization request is still pending.",
            UnsupportedGrantType => "The authorization grant type is not supported.",
            UnsupportedResponseType => "The response type is not supported.",
            InvalidRequest => "The request is missing a parameter or is otherwise malformed or invalid.",
            InvalidGrant => "The refresh token is invalid or expired.",
            InvalidScope => "The requested scope is invalid or malformed.",
            InvalidRedirectUri => "The redirect URI is invalid.",
            ExpiredToken => "The device code has expired.",
            UnauthorizedClient => "The client is not authorized to use this method.",
            InvalidClient => "Client authentication failed.",
            _ => null
        };
    }
}