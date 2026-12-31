namespace DebridLinkSharp;

/// <summary>
/// The error codes of the API, as <see cref="DebridLinkApiException.ErrorCode"/> has them.
/// </summary>
/// <remarks>Every code also has its own exception class, named like the constant plus <c>Exception</c>.</remarks>
public static class DebridLinkErrors
{
    // All
    /// <summary><c>unknowR</c>: Unknown API endpoint.</summary>
    public const string UnknownEndpoint = "unknowR";
    /// <summary><c>internalError</c>: An internal error occurred, please retry later.</summary>
    public const string InternalError = "internalError";
    /// <summary><c>badToken</c>: The API key or access token is invalid or expired.</summary>
    public const string BadToken = "badToken";
    /// <summary><c>badArguments</c>: One or more parameters are missing or invalid.</summary>
    public const string BadArguments = "badArguments";
    /// <summary><c>floodDetected</c>: Too many requests, the account is blocked for about an hour.</summary>
    public const string FloodDetected = "floodDetected";
    /// <summary><c>freeServerOverload</c>: The free servers are overloaded, please retry later.</summary>
    public const string FreeServerOverload = "freeServerOverload";
    /// <summary><c>unverifiedEmail</c>: A free account has to verify its email address first.</summary>
    public const string UnverifiedEmail = "unverifiedEmail";
    /// <summary><c>badId</c>: The provided ID(s) are invalid.</summary>
    public const string BadId = "badId";
    /// <summary><c>badIds</c>: The provided ID(s) are invalid.</summary>
    public const string BadIds = "badIds";
    /// <summary><c>infringingFile</c>: The file is unavailable for legal reasons.</summary>
    public const string InfringingFile = "infringingFile";
    
    // Downloader
    /// <summary><c>notDebrid</c>: Unable to generate a download link for this link, please retry later.</summary>
    public const string NotDebrid = "notDebrid";
    /// <summary><c>hostNotValid</c>: This host or domain is not supported.</summary>
    public const string HostNotValid = "hostNotValid";
    /// <summary><c>fileNotFound</c>: The file was not found on the host.</summary>
    public const string FileNotFound = "fileNotFound";
    /// <summary><c>fileNotAvailable</c>: The file is temporarily unavailable on the host.</summary>
    public const string FileNotAvailable = "fileNotAvailable";
    /// <summary><c>badFileUrl</c>: The link format is invalid.</summary>
    public const string BadFileUrl = "badFileUrl";
    /// <summary><c>badFilePassword</c>: The file password is incorrect.</summary>
    public const string BadFilePassword = "badFilePassword";
    /// <summary><c>notFreeHost</c>: This host is not available for free users.</summary>
    public const string NotFreeHost = "notFreeHost";
    /// <summary><c>maintenanceHost</c>: This host is under maintenance, please retry later.</summary>
    public const string MaintenanceHost = "maintenanceHost";
    /// <summary><c>maxLink</c>: The daily link limit is reached.</summary>
    public const string MaxLink = "maxLink";
    /// <summary><c>maxLinkHost</c>: The daily link limit for this host is reached.</summary>
    public const string MaxLinkHost = "maxLinkHost";
    /// <summary><c>maxData</c>: The daily data limit is reached.</summary>
    public const string MaxData = "maxData";
    /// <summary><c>maxDataHost</c>: The daily data limit for this host is reached.</summary>
    public const string MaxDataHost = "maxDataHost";
    
    // Seedbox
    /// <summary><c>notAddTorrent</c>: The torrent could not be added.</summary>
    public const string NotAddTorrent = "notAddTorrent";
    /// <summary><c>torrentTooBig</c>: The torrent is too big or has too many files.</summary>
    public const string TorrentTooBig = "torrentTooBig";
    /// <summary><c>maxTorrent</c>: The maximum number of new torrents is reached.</summary>
    public const string MaxTorrent = "maxTorrent";
    /// <summary><c>badTorrentFile</c>: The torrent file is invalid.</summary>
    public const string BadTorrentFile = "badTorrentFile";
    /// <summary><c>maxTransfer</c>: The limit of simultaneous torrent transfers is reached.</summary>
    public const string MaxTransfer = "maxTransfer";
    
    // Oauth2
    /// <summary><c>server_error</c>: The server encountered an unexpected error, please retry later.</summary>
    public const string ServerError = "server_error";
    /// <summary><c>access_denied</c>: The user or the app does not have enough permission for this resource.</summary>
    public const string AccessDenied = "access_denied";
    /// <summary><c>authorization_pending</c>: The authorization request is still pending.</summary>
    public const string AuthorizationPending = "authorization_pending";
    /// <summary><c>unsupported_grant_type</c>: The authorization grant type is not supported.</summary>
    public const string UnsupportedGrantType = "unsupported_grant_type";
    /// <summary><c>unsupported_response_type</c>: The response type is not supported.</summary>
    public const string UnsupportedResponseType = "unsupported_response_type";
    /// <summary><c>invalid_request</c>: The request is missing a parameter or is otherwise malformed or invalid.</summary>
    public const string InvalidRequest = "invalid_request";
    /// <summary><c>invalid_grant</c>: The refresh token is invalid or expired.</summary>
    public const string InvalidGrant = "invalid_grant";
    /// <summary><c>invalid_scope</c>: The requested scope is invalid or malformed.</summary>
    public const string InvalidScope = "invalid_scope";
    /// <summary><c>invalid_redirect_uri</c>: The redirect URI is invalid.</summary>
    public const string InvalidRedirectUri = "invalid_redirect_uri";
    /// <summary><c>expired_token</c>: The device code has expired.</summary>
    public const string ExpiredToken = "expired_token";
    /// <summary><c>unauthorized_client</c>: The client is not authorized to use this method.</summary>
    public const string UnauthorizedClient = "unauthorized_client";
    /// <summary><c>invalid_client</c>: Client authentication failed.</summary>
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