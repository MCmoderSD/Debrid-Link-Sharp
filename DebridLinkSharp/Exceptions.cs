using System.Net;

namespace DebridLinkSharp;

public closed class DebridLinkException : Exception
{
    private protected DebridLinkException(string message, Exception? innerException = null) : base(message, innerException) { }
}

public class DebridLinkApiException : DebridLinkException
{
    public DebridLinkApiException(string errorCode, HttpStatusCode? statusCode = null) : base(BuildMessage(errorCode))
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public string ErrorCode { get; }

    public HttpStatusCode? StatusCode { get; }

    // Gives the class of the code, or DebridLinkApiException itself for a code that this version does not know.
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

public enum DebridLinkServiceError
{
    Unreachable,

    Timeout,

    InvalidResponse
}

public sealed class DebridLinkServiceException : DebridLinkException
{
    public DebridLinkServiceException(DebridLinkServiceError error, string message, HttpStatusCode? statusCode = null, Exception? innerException = null) : base(message, innerException)
    {
        Error = error;
        StatusCode = statusCode;
    }

    public DebridLinkServiceError Error { get; }

    public HttpStatusCode? StatusCode { get; }
}


// One class for every error code of the table of the documentation, so that a caller can catch the one it cares about.
// They are in the order of the table, with the services in the order All, Downloader, Seedbox, Oauth2.

// All

public sealed class UnknownEndpointException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnknownEndpoint, statusCode);

public sealed class InternalErrorException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InternalError, statusCode);

public sealed class BadTokenException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadToken, statusCode);

public sealed class BadArgumentsException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadArguments, statusCode);

public sealed class FloodDetectedException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FloodDetected, statusCode);

public sealed class FreeServerOverloadException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FreeServerOverload, statusCode);

public sealed class UnverifiedEmailException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnverifiedEmail, statusCode);

// The documentation has badId, the API answers badIds. Catch BadIdException for either.
public class BadIdException : DebridLinkApiException
{
    public BadIdException(HttpStatusCode? statusCode = null) : base(DebridLinkErrors.BadId, statusCode) { }

    private protected BadIdException(string errorCode, HttpStatusCode? statusCode) : base(errorCode, statusCode) { }
}

public sealed class BadIdsException(HttpStatusCode? statusCode = null) : BadIdException(DebridLinkErrors.BadIds, statusCode);

public sealed class InfringingFileException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InfringingFile, statusCode);


// Downloader

public sealed class NotDebridException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotDebrid, statusCode);

public sealed class HostNotValidException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.HostNotValid, statusCode);

public sealed class FileNotFoundException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FileNotFound, statusCode);

public sealed class FileNotAvailableException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FileNotAvailable, statusCode);

public sealed class BadFileUrlException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadFileUrl, statusCode);

public sealed class BadFilePasswordException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadFilePassword, statusCode);

public sealed class NotFreeHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotFreeHost, statusCode);

public sealed class MaintenanceHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaintenanceHost, statusCode);

public sealed class MaxLinkException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxLink, statusCode);

public sealed class MaxLinkHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxLinkHost, statusCode);

public sealed class MaxDataException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxData, statusCode);

public sealed class MaxDataHostException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxDataHost, statusCode);


// Seedbox

public sealed class NotAddTorrentException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotAddTorrent, statusCode);

public sealed class TorrentTooBigException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.TorrentTooBig, statusCode);

public sealed class MaxTorrentException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxTorrent, statusCode);

public sealed class BadTorrentFileException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadTorrentFile, statusCode);

public sealed class MaxTransferException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxTransfer, statusCode);


// Oauth2

public sealed class ServerErrorException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.ServerError, statusCode);

public sealed class AccessDeniedException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.AccessDenied, statusCode);

public sealed class AuthorizationPendingException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.AuthorizationPending, statusCode);

public sealed class UnsupportedGrantTypeException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnsupportedGrantType, statusCode);

public sealed class UnsupportedResponseTypeException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnsupportedResponseType, statusCode);

public sealed class InvalidRequestException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidRequest, statusCode);

public sealed class InvalidGrantException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidGrant, statusCode);

public sealed class InvalidScopeException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidScope, statusCode);

public sealed class InvalidRedirectUriException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidRedirectUri, statusCode);

public sealed class ExpiredTokenException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.ExpiredToken, statusCode);

public sealed class UnauthorizedClientException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnauthorizedClient, statusCode);

public sealed class InvalidClientException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InvalidClient, statusCode);
