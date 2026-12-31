using System.Net;

namespace DebridLinkSharp;

/// <summary>
/// Base class of the exceptions for a call that failed, so a single <c>catch</c> handles all of them.
/// </summary>
/// <remarks>
/// The class is <c>closed</c>: only <see cref="DebridLinkApiException"/> and <see cref="DebridLinkServiceException"/> derive from it,
/// so the compiler can check that a <c>switch</c> over a <see cref="DebridLinkException"/> covers both.
/// An invalid argument throws an <see cref="ArgumentException"/> instead, and a cancelled call an <see cref="OperationCanceledException"/>.
/// </remarks>
public closed class DebridLinkException : Exception
{
    private protected DebridLinkException(string message, Exception? innerException = null) : base(message, innerException) { }
}

/// <summary>
/// The API answered with an error. <see cref="ErrorCode"/> says which.
/// </summary>
/// <remarks>Every code of the documentation has its own derived class. A code that this version does not know arrives as this class, so catch it last.</remarks>
public class DebridLinkApiException : DebridLinkException
{
    /// <summary>
    /// Creates the exception.
    /// </summary>
    /// <param name="errorCode">The error code of the API.</param>
    /// <param name="statusCode">The HTTP status code of the answer, if there is one.</param>
    protected DebridLinkApiException(string errorCode, HttpStatusCode? statusCode = null) : base(BuildMessage(errorCode))
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    /// <summary>
    /// The error code of the API, for example <c>badToken</c>. See <see cref="DebridLinkErrors"/>.
    /// If the API sent no code, it is <c>http</c> and the status, for example <c>http503</c>.
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// The HTTP status code of the answer, or <see langword="null"/> if there is none.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }

    internal static DebridLinkApiException Create(string errorCode, HttpStatusCode? statusCode) => errorCode switch
    {
        // All
        DebridLinkErrors.UnknownEndpoint => new UnknownEndpointException(statusCode),
        DebridLinkErrors.InternalError => new InternalErrorException(statusCode),
        DebridLinkErrors.BadToken => new BadTokenException(statusCode),
        DebridLinkErrors.BadArguments => new BadArgumentsException(statusCode),
        DebridLinkErrors.FloodDetected => new FloodDetectedException(statusCode),
        DebridLinkErrors.FreeServerOverload => new FreeServerOverloadException(statusCode),
        DebridLinkErrors.UnverifiedEmail => new UnverifiedEmailException(statusCode),
        DebridLinkErrors.BadId => new BadIdException(statusCode),
        DebridLinkErrors.BadIds => new BadIdsException(statusCode),
        DebridLinkErrors.InfringingFile => new InfringingFileException(statusCode),

        // Downloader
        DebridLinkErrors.NotDebrid => new NotDebridException(statusCode),
        DebridLinkErrors.HostNotValid => new HostNotValidException(statusCode),
        DebridLinkErrors.FileNotFound => new FileNotFoundException(statusCode),
        DebridLinkErrors.FileNotAvailable => new FileNotAvailableException(statusCode),
        DebridLinkErrors.BadFileUrl => new BadFileUrlException(statusCode),
        DebridLinkErrors.BadFilePassword => new BadFilePasswordException(statusCode),
        DebridLinkErrors.NotFreeHost => new NotFreeHostException(statusCode),
        DebridLinkErrors.MaintenanceHost => new MaintenanceHostException(statusCode),
        DebridLinkErrors.MaxLink => new MaxLinkException(statusCode),
        DebridLinkErrors.MaxLinkHost => new MaxLinkHostException(statusCode),
        DebridLinkErrors.MaxData => new MaxDataException(statusCode),
        DebridLinkErrors.MaxDataHost => new MaxDataHostException(statusCode),

        // Seedbox
        DebridLinkErrors.NotAddTorrent => new NotAddTorrentException(statusCode),
        DebridLinkErrors.TorrentTooBig => new TorrentTooBigException(statusCode),
        DebridLinkErrors.MaxTorrent => new MaxTorrentException(statusCode),
        DebridLinkErrors.BadTorrentFile => new BadTorrentFileException(statusCode),
        DebridLinkErrors.MaxTransfer => new MaxTransferException(statusCode),

        // Oauth2
        DebridLinkErrors.ServerError => new ServerErrorException(statusCode),
        DebridLinkErrors.AccessDenied => new AccessDeniedException(statusCode),
        DebridLinkErrors.AuthorizationPending => new AuthorizationPendingException(statusCode),
        DebridLinkErrors.UnsupportedGrantType => new UnsupportedGrantTypeException(statusCode),
        DebridLinkErrors.UnsupportedResponseType => new UnsupportedResponseTypeException(statusCode),
        DebridLinkErrors.InvalidRequest => new InvalidRequestException(statusCode),
        DebridLinkErrors.InvalidGrant => new InvalidGrantException(statusCode),
        DebridLinkErrors.InvalidScope => new InvalidScopeException(statusCode),
        DebridLinkErrors.InvalidRedirectUri => new InvalidRedirectUriException(statusCode),
        DebridLinkErrors.ExpiredToken => new ExpiredTokenException(statusCode),
        DebridLinkErrors.UnauthorizedClient => new UnauthorizedClientException(statusCode),
        DebridLinkErrors.InvalidClient => new InvalidClientException(statusCode),

        _ => new DebridLinkApiException(errorCode, statusCode)
    };

    private static string BuildMessage(string errorCode)
    {
        var description = DebridLinkErrors.Describe(errorCode);
        return description == null
            ? $"Debrid-Link answered with the error '{errorCode}'."
            : $"Debrid-Link answered with the error '{errorCode}': {description}";
    }
}

/// <summary>
/// Why a call gave no usable answer.
/// </summary>
public enum DebridLinkServiceError
{
    /// <summary>The request could not be sent or the answer not be received, for example because of a network error.</summary>
    Unreachable,
    /// <summary>No answer in time: <see cref="DebridLinkClientOptions.Timeout"/> or the timeout of your own <see cref="HttpClient"/> was over.</summary>
    Timeout,
    /// <summary>The answer is not JSON, or not shaped like the documentation.</summary>
    InvalidResponse
}

/// <summary>
/// The call gave no usable answer. <see cref="Error"/> says why.
/// </summary>
public sealed class DebridLinkServiceException : DebridLinkException
{
    /// <summary>
    /// Creates the exception.
    /// </summary>
    /// <param name="error">Why there is no usable answer.</param>
    /// <param name="message">What went wrong.</param>
    /// <param name="statusCode">The HTTP status code, if it is known.</param>
    /// <param name="innerException">The error that caused this one, if there is one.</param>
    public DebridLinkServiceException(DebridLinkServiceError error, string message, HttpStatusCode? statusCode = null, Exception? innerException = null) : base(message, innerException)
    {
        Error = error;
        StatusCode = statusCode;
    }

    /// <summary>
    /// Why there is no usable answer.
    /// </summary>
    public DebridLinkServiceError Error { get; }

    /// <summary>
    /// The HTTP status code, or <see langword="null"/> if it is not known.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }
}


#region All

/// <summary>
/// The API answered with <c>unknowR</c>. Unknown API endpoint.
/// </summary>
public sealed class UnknownEndpointException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnknownEndpoint, statusCode);

/// <summary>
/// The API answered with <c>internalError</c>. An internal error occurred, please retry later.
/// </summary>
public sealed class InternalErrorException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InternalError, statusCode);

/// <summary>
/// The API answered with <c>badToken</c>. The API key or access token is invalid or expired.
/// </summary>
public sealed class BadTokenException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadToken, statusCode);

/// <summary>
/// The API answered with <c>badArguments</c>. One or more parameters are missing or invalid.
/// </summary>
public sealed class BadArgumentsException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadArguments, statusCode);

/// <summary>
/// The API answered with <c>floodDetected</c>. Too many requests, the account is blocked for about an hour.
/// </summary>
public sealed class FloodDetectedException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FloodDetected, statusCode);

/// <summary>
/// The API answered with <c>freeServerOverload</c>. The free servers are overloaded, please retry later.
/// </summary>
public sealed class FreeServerOverloadException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FreeServerOverload, statusCode);

/// <summary>
/// The API answered with <c>unverifiedEmail</c>. A free account has to verify its email address first.
/// </summary>
public sealed class UnverifiedEmailException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnverifiedEmail, statusCode);

/// <summary>
/// The API answered with <c>badId</c>. The provided ID(s) are invalid.
/// </summary>
/// <remarks><see cref="BadIdsException"/> derives from it, so this one catches both.</remarks>
public class BadIdException : DebridLinkApiException
{
    /// <summary>
    /// Creates the exception.
    /// </summary>
    /// <param name="statusCode">The HTTP status code of the answer, if there is one.</param>
    public BadIdException(HttpStatusCode? statusCode = null) : base(DebridLinkErrors.BadId, statusCode) { }

    private protected BadIdException(string errorCode, HttpStatusCode? statusCode) : base(errorCode, statusCode) { }
}

/// <summary>
/// The API answered with <c>badIds</c>. The provided ID(s) are invalid.
/// </summary>
/// <remarks>The documentation of the API has <c>badId</c>, the API answers <c>badIds</c> for an id with a wrong form.</remarks>
public sealed class BadIdsException(HttpStatusCode? statusCode = null) : BadIdException(DebridLinkErrors.BadIds, statusCode);

/// <summary>
/// The API answered with <c>infringingFile</c>. The file is unavailable for legal reasons.
/// </summary>
public sealed class InfringingFileException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InfringingFile, statusCode);

#endregion


#region Downloader

/// <summary>
/// The API answered with <c>notDebrid</c>. Unable to generate a download link for this link, please retry later.
/// </summary>
public sealed class NotDebridException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotDebrid, statusCode);

/// <summary>
/// The API answered with <c>hostNotValid</c>. This host or domain is not supported.
/// </summary>
public sealed class HostNotValidException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.HostNotValid, statusCode);

/// <summary>
/// The API answered with <c>fileNotFound</c>. The file was not found on the host.
/// </summary>
/// <remarks>It has the same name as <see cref="System.IO.FileNotFoundException"/>, so write <c>DebridLinkSharp.FileNotFoundException</c> when you catch it.</remarks>
public sealed class FileNotFoundException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FileNotFound, statusCode);

/// <summary>
/// The API answered with <c>fileNotAvailable</c>. The file is temporarily unavailable on the host.
/// </summary>
public sealed class FileNotAvailableException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FileNotAvailable, statusCode);

/// <summary>
/// The API answered with <c>badFileUrl</c>. The link format is invalid.
/// </summary>
public sealed class BadFileUrlException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadFileUrl, statusCode);

/// <summary>
/// The API answered with <c>badFilePassword</c>. The file password is incorrect.
/// </summary>
public sealed class BadFilePasswordException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadFilePassword, statusCode);

/// <summary>
/// The API answered with <c>notFreeHost</c>. This host is not available for free users.
/// </summary>
public sealed class NotFreeHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotFreeHost, statusCode);

/// <summary>
/// The API answered with <c>maintenanceHost</c>. This host is under maintenance, please retry later.
/// </summary>
public sealed class MaintenanceHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaintenanceHost, statusCode);

/// <summary>
/// The API answered with <c>maxLink</c>. The daily link limit is reached.
/// </summary>
public sealed class MaxLinkException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxLink, statusCode);

/// <summary>
/// The API answered with <c>maxLinkHost</c>. The daily link limit for this host is reached.
/// </summary>
public sealed class MaxLinkHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxLinkHost, statusCode);

/// <summary>
/// The API answered with <c>maxData</c>. The daily data limit is reached.
/// </summary>
public sealed class MaxDataException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxData, statusCode);

/// <summary>
/// The API answered with <c>maxDataHost</c>. The daily data limit for this host is reached.
/// </summary>
public sealed class MaxDataHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxDataHost, statusCode);

#endregion


#region Seedbox

/// <summary>
/// The API answered with <c>notAddTorrent</c>. The torrent could not be added.
/// </summary>
public sealed class NotAddTorrentException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotAddTorrent, statusCode);

/// <summary>
/// The API answered with <c>torrentTooBig</c>. The torrent is too big or has too many files.
/// </summary>
public sealed class TorrentTooBigException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.TorrentTooBig, statusCode);

/// <summary>
/// The API answered with <c>maxTorrent</c>. The maximum number of new torrents is reached.
/// </summary>
public sealed class MaxTorrentException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxTorrent, statusCode);

/// <summary>
/// The API answered with <c>badTorrentFile</c>. The torrent file is invalid.
/// </summary>
public sealed class BadTorrentFileException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadTorrentFile, statusCode);

/// <summary>
/// The API answered with <c>maxTransfer</c>. The limit of simultaneous torrent transfers is reached.
/// </summary>
public sealed class MaxTransferException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxTransfer, statusCode);

#endregion


#region Oauth2

/// <summary>
/// The API answered with <c>server_error</c>. The server encountered an unexpected error, please retry later.
/// </summary>
public sealed class ServerErrorException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.ServerError, statusCode);

/// <summary>
/// The API answered with <c>access_denied</c>. The user or the app does not have enough permission for this resource.
/// </summary>
public sealed class AccessDeniedException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.AccessDenied, statusCode);

/// <summary>
/// The API answered with <c>authorization_pending</c>. The authorization request is still pending.
/// </summary>
public sealed class AuthorizationPendingException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.AuthorizationPending, statusCode);

/// <summary>
/// The API answered with <c>unsupported_grant_type</c>. The authorization grant type is not supported.
/// </summary>
public sealed class UnsupportedGrantTypeException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnsupportedGrantType, statusCode);

/// <summary>
/// The API answered with <c>unsupported_response_type</c>. The response type is not supported.
/// </summary>
public sealed class UnsupportedResponseTypeException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnsupportedResponseType, statusCode);

/// <summary>
/// The API answered with <c>invalid_request</c>. The request is missing a parameter or is otherwise malformed or invalid.
/// </summary>
public sealed class InvalidRequestException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidRequest, statusCode);

/// <summary>
/// The API answered with <c>invalid_grant</c>. The refresh token is invalid or expired.
/// </summary>
public sealed class InvalidGrantException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidGrant, statusCode);

/// <summary>
/// The API answered with <c>invalid_scope</c>. The requested scope is invalid or malformed.
/// </summary>
public sealed class InvalidScopeException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidScope, statusCode);

/// <summary>
/// The API answered with <c>invalid_redirect_uri</c>. The redirect URI is invalid.
/// </summary>
public sealed class InvalidRedirectUriException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidRedirectUri, statusCode);

/// <summary>
/// The API answered with <c>expired_token</c>. The device code has expired.
/// </summary>
public sealed class ExpiredTokenException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.ExpiredToken, statusCode);

/// <summary>
/// The API answered with <c>unauthorized_client</c>. The client is not authorized to use this method.
/// </summary>
public sealed class UnauthorizedClientException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnauthorizedClient, statusCode);

/// <summary>
/// The API answered with <c>invalid_client</c>. Client authentication failed.
/// </summary>
public sealed class InvalidClientException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidClient, statusCode);

#endregion