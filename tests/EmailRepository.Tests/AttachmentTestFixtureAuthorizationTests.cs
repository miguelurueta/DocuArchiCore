using MiApp.DTOs.DTOs.Email.Core;
using MiApp.Services.Service.Email.Attachments;
using Xunit;

public sealed class AttachmentTestFixtureAuthorizationTests
{
    private static EmailAttachmentContext Context => new(2, 9, "email_local", "TEST", "email_local_test", "fixture-run");
    private static EmailAttachmentSourceRequest Request => new(AttachmentTestFixture.SourceId, AttachmentTestFixture.FileName, "application/pdf");

    [Fact]
    public async Task SelectedDocumentSourceOnlyAcceptsItsExplicitNameAndIdentity()
    {
        const string name = "DECRETO 1080 DEL 26 DE MAYO DE 2015.pdf";
        const string sourceId = "SCRUM246_DECRETO1080_USER_APPROVED";
        var bytes = AttachmentTestFixture.Pdf();
        var source = new AttachmentTestFixture.Source(Context, bytes, name, sourceId);
        await Assert.ThrowsAsync<EmailAttachmentException>(() => source.OpenAuthorizedAsync(Request, Context, default));
        var selected = new EmailAttachmentSourceRequest(sourceId, name, "application/pdf");
        await Assert.ThrowsAsync<EmailAttachmentException>(() => source.OpenAuthorizedAsync(selected, Context with { BusinessId = "other" }, default));
        await using var stream = await source.OpenAuthorizedAsync(selected, Context, default);
        using var copy = new MemoryStream();
        await stream.CopyToAsync(copy);
        Assert.Equal(bytes, copy.ToArray());
    }

    [Theory]
    [InlineData("source")] [InlineData("file")] [InlineData("mime")] [InlineData("cabinet")] [InlineData("document")]
    [InlineData("company")] [InlineData("user")] [InlineData("alias")] [InlineData("business")]
    public async Task FixtureSourceRejectsEveryOtherOriginOrContext(string mismatch)
    {
        var context = Context;
        var request = Request;
        switch (mismatch)
        {
            case "source": request = request with { SourceId = "../real-document" }; break;
            case "file": request = request with { FileName = "BusinessDocument.pdf" }; break;
            case "mime": request = request with { ContentType = "text/plain" }; break;
            case "cabinet": request = request with { Cabinet = "REAL" }; break;
            case "document": request = request with { DocumentId = 123 }; break;
            case "company": context = context with { CompanyId = 3 }; break;
            case "user": context = context with { UserId = 10 }; break;
            case "alias": context = context with { DatabaseAlias = "DA" }; break;
            case "business": context = context with { BusinessId = "other-run" }; break;
        }
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => new AttachmentTestFixture.Source(Context).OpenAuthorizedAsync(request, context, default));
        Assert.Equal("EMAIL_ATTACHMENT_ACCESS_DENIED", error.Code);
    }

    [Fact]
    public async Task DefaultBusinessSourceStillDeniesTheSyntheticRequest()
    {
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => new DeniedEmailAttachmentSource().OpenAuthorizedAsync(Request, Context, default));
        Assert.Equal("EMAIL_ATTACHMENT_SOURCE_UNAVAILABLE", error.Code);
    }

    [Fact]
    public async Task MatchingFixtureCanBeScannedAndCancellationIsRespected()
    {
        await using var stream = await new AttachmentTestFixture.Source(Context).OpenAuthorizedAsync(Request, Context, default);
        Assert.True(stream.CanSeek); Assert.True(stream.CanRead); Assert.False(stream.CanWrite);
        using var cancelled = new CancellationTokenSource(); cancelled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new AttachmentTestFixture.Source(Context).OpenAuthorizedAsync(Request, Context, cancelled.Token));
    }

    [Fact]
    public void ContextAccessorRequiresTheExactFixtureBusinessOperation()
    {
        var accessor = new AttachmentTestFixture.ContextAccessor(Context);
        SolicitudEnvioCorreoDto Make(string id) => new() { CodigoProceso = "TEST", EntidadNegocio = "email_local_test", IdEntidadNegocio = id,
            CorrelationId = "fixture", IdempotencyKey = "fixture", Subject = "Fixture", To = [] };
        Assert.Equal(Context, accessor.Get(Make("fixture-run"), "email_local", 2));
        Assert.Throws<EmailAttachmentException>(() => accessor.Get(Make("other"), "email_local", 2));
        Assert.Throws<EmailAttachmentException>(() => accessor.Get(Make("fixture-run"), "DA", 2));
        Assert.Throws<EmailAttachmentException>(() => accessor.Get(Make("fixture-run"), "email_local", 3));
    }
}
