using System.Net;
using System.Reflection;

namespace DebridLinkSharp.Tests;

public class ExceptionTests
{
    // The codes of the documentation, written out, so that a changed constant is noticed.
    private static readonly string[] DocumentedCodes =
    [
        // All
        "unknowR", "internalError", "badToken", "badArguments", "floodDetected", "freeServerOverload", "unverifiedEmail", "badId", "badIds", "infringingFile",

        // Downloader
        "notDebrid", "hostNotValid", "fileNotFound", "fileNotAvailable", "badFileUrl", "badFilePassword", "notFreeHost", "maintenanceHost", "maxLink", "maxLinkHost", "maxData", "maxDataHost",

        // Seedbox
        "notAddTorrent", "torrentTooBig", "maxTorrent", "badTorrentFile", "maxTransfer",

        // Oauth2
        "server_error", "access_denied", "authorization_pending", "unsupported_grant_type", "unsupported_response_type", "invalid_request", "invalid_grant", "invalid_scope",
        "invalid_redirect_uri", "expired_token", "unauthorized_client", "invalid_client"
    ];

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static FieldInfo[] Constants => typeof(DebridLinkErrors).GetFields(BindingFlags.Public | BindingFlags.Static);

    public static TheoryData<string, string> ErrorCodes()
    {
        var data = new TheoryData<string, string>();
        foreach (var constant in Constants)
        {
            data.Add(constant.Name, (string)constant.GetRawConstantValue()!);
        }

        return data;
    }

    [Fact]
    public void TheConstantsAreTheCodesOfTheDocumentation()
    {
        Assert.Equal(DocumentedCodes.Order(), Constants.Select(constant => (string)constant.GetRawConstantValue()!).Order());
    }

    [Theory]
    [MemberData(nameof(ErrorCodes))]
    public async Task EveryCodeArrivesAsItsOwnExceptionWithADescription(string name, string code)
    {
        var handler = FakeApiHandler.ReturningStatus(HttpStatusCode.BadRequest, FakeApiHandler.Failure(code));
        var exception = await Assert.ThrowsAnyAsync<DebridLinkApiException>(() => handler.Client().Account.GetInfoAsync(Token));

        Assert.Equal(name + "Exception", exception.GetType().Name);
        Assert.Equal(code, exception.ErrorCode);
        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.StartsWith($"Debrid-Link answered with the error '{code}': ", exception.Message);
    }

    [Fact]
    public async Task AnUnknownCodeArrivesAsAPlainApiException()
    {
        var handler = FakeApiHandler.Returning(FakeApiHandler.Failure("somethingNew"));
        var exception = await Assert.ThrowsAsync<DebridLinkApiException>(() => handler.Client().Account.GetInfoAsync(Token));

        Assert.Equal("somethingNew", exception.ErrorCode);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Equal("Debrid-Link answered with the error 'somethingNew'.", exception.Message);
    }

    [Fact]
    public void BadIdsIsCaughtAsBadId()
    {
        Assert.IsType<BadIdException>(new BadIdsException(), exactMatch: false);
        Assert.IsType<DebridLinkException>(new BadIdException(), exactMatch: false);
        Assert.Null(new BadIdException().StatusCode);
        Assert.Null(new BadTokenException().StatusCode);
    }

    [Fact]
    public void TheServiceExceptionKeepsItsValues()
    {
        var inner = new HttpRequestException("cause");
        var exception = new DebridLinkServiceException(DebridLinkServiceError.InvalidResponse, "failed", HttpStatusCode.BadGateway, inner);

        Assert.Equal(DebridLinkServiceError.InvalidResponse, exception.Error);
        Assert.Equal("failed", exception.Message);
        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.Same(inner, exception.InnerException);

        var bare = new DebridLinkServiceException(DebridLinkServiceError.Unreachable, "gone");

        Assert.Null(bare.StatusCode);
        Assert.Null(bare.InnerException);
    }
}
