using System.Net;

namespace DebridLinkSharp;

public closed class DebridLinkException : Exception
{
    private protected DebridLinkException(string message, Exception? innerException = null) : base(message, innerException) { }
}

public class DebridLinkApiException : DebridLinkException
{
    protected DebridLinkApiException(string errorCode, HttpStatusCode? statusCode = null) : base(BuildMessage(errorCode))
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public string ErrorCode { get; }

    public HttpStatusCode? StatusCode { get; }

    private static readonly Dictionary<string, Func<HttpStatusCode?, DebridLinkApiException>> Known = new()
    {
        // All
        [DebridLinkErrors.UnknownEndpoint] = static status => new UnknownEndpointException(status),
        [DebridLinkErrors.InternalError] = static status => new InternalErrorException(status),
        [DebridLinkErrors.BadToken] = static status => new BadTokenException(status),
        [DebridLinkErrors.BadArguments] = static status => new BadArgumentsException(status),
        [DebridLinkErrors.FloodDetected] = static status => new FloodDetectedException(status),
        [DebridLinkErrors.FreeServerOverload] = static status => new FreeServerOverloadException(status),
        [DebridLinkErrors.UnverifiedEmail] = static status => new UnverifiedEmailException(status),
        [DebridLinkErrors.BadId] = static status => new BadIdException(status),
        [DebridLinkErrors.BadIds] = static status => new BadIdsException(status),
        [DebridLinkErrors.InfringingFile] = static status => new InfringingFileException(status),

        // Downloader
        [DebridLinkErrors.NotDebrid] = static status => new NotDebridException(status),
        [DebridLinkErrors.HostNotValid] = static status => new HostNotValidException(status),
        [DebridLinkErrors.FileNotFound] = static status => new FileNotFoundException(status),
        [DebridLinkErrors.FileNotAvailable] = static status => new FileNotAvailableException(status),
        [DebridLinkErrors.BadFileUrl] = static status => new BadFileUrlException(status),
        [DebridLinkErrors.BadFilePassword] = static status => new BadFilePasswordException(status),
        [DebridLinkErrors.NotFreeHost] = static status => new NotFreeHostException(status),
        [DebridLinkErrors.MaintenanceHost] = static status => new MaintenanceHostException(status),
        [DebridLinkErrors.MaxLink] = static status => new MaxLinkException(status),
        [DebridLinkErrors.MaxLinkHost] = static status => new MaxLinkHostException(status),
        [DebridLinkErrors.MaxData] = static status => new MaxDataException(status),
        [DebridLinkErrors.MaxDataHost] = static status => new MaxDataHostException(status),

        // Seedbox
        [DebridLinkErrors.NotAddTorrent] = static status => new NotAddTorrentException(status),
        [DebridLinkErrors.TorrentTooBig] = static status => new TorrentTooBigException(status),
        [DebridLinkErrors.MaxTorrent] = static status => new MaxTorrentException(status),
        [DebridLinkErrors.BadTorrentFile] = static status => new BadTorrentFileException(status),
        [DebridLinkErrors.MaxTransfer] = static status => new MaxTransferException(status),

        // Oauth2
        [DebridLinkErrors.ServerError] = static status => new ServerErrorException(status),
        [DebridLinkErrors.AccessDenied] = static status => new AccessDeniedException(status),
        [DebridLinkErrors.AuthorizationPending] = static status => new AuthorizationPendingException(status),
        [DebridLinkErrors.UnsupportedGrantType] = static status => new UnsupportedGrantTypeException(status),
        [DebridLinkErrors.UnsupportedResponseType] = static status => new UnsupportedResponseTypeException(status),
        [DebridLinkErrors.InvalidRequest] = static status => new InvalidRequestException(status),
        [DebridLinkErrors.InvalidGrant] = static status => new InvalidGrantException(status),
        [DebridLinkErrors.InvalidScope] = static status => new InvalidScopeException(status),
        [DebridLinkErrors.InvalidRedirectUri] = static status => new InvalidRedirectUriException(status),
        [DebridLinkErrors.ExpiredToken] = static status => new ExpiredTokenException(status),
        [DebridLinkErrors.UnauthorizedClient] = static status => new UnauthorizedClientException(status),
        [DebridLinkErrors.InvalidClient] = static status => new InvalidClientException(status)
    };

    internal static DebridLinkApiException Create(string errorCode, HttpStatusCode? statusCode) =>
        Known.TryGetValue(errorCode, out var create) ? create(statusCode) : new DebridLinkApiException(errorCode, statusCode);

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


#region All

public sealed class UnknownEndpointException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnknownEndpoint, statusCode);

public sealed class InternalErrorException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InternalError, statusCode);

public sealed class BadTokenException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadToken, statusCode);

public sealed class BadArgumentsException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadArguments, statusCode);

public sealed class FloodDetectedException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FloodDetected, statusCode);

public sealed class FreeServerOverloadException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.FreeServerOverload, statusCode);

public sealed class UnverifiedEmailException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.UnverifiedEmail, statusCode);

public class BadIdException : DebridLinkApiException
{
    public BadIdException(HttpStatusCode? statusCode = null) : base(DebridLinkErrors.BadId, statusCode) { }

    private protected BadIdException(string errorCode, HttpStatusCode? statusCode) : base(errorCode, statusCode) { }
}

public sealed class BadIdsException(HttpStatusCode? statusCode = null) : BadIdException(DebridLinkErrors.BadIds, statusCode);

public sealed class InfringingFileException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.InfringingFile, statusCode);

#endregion


#region Downloader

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

#endregion


#region Seedbox

public sealed class NotAddTorrentException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.NotAddTorrent, statusCode);

public sealed class TorrentTooBigException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.TorrentTooBig, statusCode);

public sealed class MaxTorrentException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxTorrent, statusCode);

public sealed class BadTorrentFileException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.BadTorrentFile, statusCode);

public sealed class MaxTransferException(HttpStatusCode? statusCode = null) : DebridLinkApiException(DebridLinkErrors.MaxTransfer, statusCode);

#endregion


#region Oauth2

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

#endregion