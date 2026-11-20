using System.Text;
using Microsoft.Extensions.Options;
using MiApp.Services.Service.Email.Attachments;
using Moq;
using Xunit;

public sealed class EmailAttachmentStoreTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "email-snapshots-tests", Guid.NewGuid().ToString("N"));
    private readonly Mock<IEmailAttachmentSource> source = new(MockBehavior.Strict);
    private readonly Mock<IEmailAttachmentScanner> scanner = new(MockBehavior.Strict);
    private readonly EmailAttachmentContext context = new(2, 9, "db", "RESPUESTA_CORRESPONDENCIA", "respuesta", "123");
    public EmailAttachmentStoreTests() => Directory.CreateDirectory(root);
    private static EmailAttachmentSourceRequest Request(string name = "Respuesta.pdf") => new("document-123", name, "application/pdf", "PRINCIPAL", "correspo", 123, "approved-2");
    private EmailAttachmentOptions Policy() => new() { Enabled = true, StorageRoot = root };
    private FileEmailAttachmentStore Store(EmailAttachmentOptions? options = null) => new(Options.Create(options ?? Policy()), source.Object, scanner.Object);
    private void Allow(byte[] bytes)
    {
        source.Setup(s => s.OpenAuthorizedAsync(It.IsAny<EmailAttachmentSourceRequest>(), context, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new MemoryStream(bytes));
        scanner.Setup(s => s.IsSafeAsync(It.IsAny<Stream>(), "application/pdf", It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task SnapshotSurvivesSourceChangeAndNewStoreInstance()
    {
        var bytes = Encoding.UTF8.GetBytes("%PDF-original-approved");
        Allow(bytes);
        var reference = await Store().PrepareAsync(Request(), context, default);
        Array.Fill(bytes, (byte)'X'); // Simulate original changed/deleted; no source lookup during send.
        source.Reset();
        var restarted = Store();
        var prepared = await restarted.DescribeAsync(reference, context, default);
        var content = await restarted.ReadVerifiedAsync(prepared.Metadata, default);
        Assert.Equal("%PDF-original-approved", Encoding.UTF8.GetString(content.Bytes));
        source.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task MissingOrChangedCopyCannotBeSent(bool delete)
    {
        Allow(Encoding.UTF8.GetBytes("%PDF-original"));
        var store = Store();
        var reference = await store.PrepareAsync(Request(), context, default);
        var prepared = await store.DescribeAsync(reference, context, default);
        var file = Path.Combine(root, reference + ".bin");
        if (delete) File.Delete(file); else await File.WriteAllBytesAsync(file, Encoding.UTF8.GetBytes("%PDF-tampered"));
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => store.ReadVerifiedAsync(prepared.Metadata, default));
        Assert.True(error.Permanent);
        Assert.Equal(delete ? "EMAIL_ATTACHMENT_MISSING" : "EMAIL_ATTACHMENT_INTEGRITY_INVALID", error.Code);
    }

    [Theory]
    [InlineData("company")] [InlineData("user")] [InlineData("database")] [InlineData("process")] [InlineData("business")]
    public async Task PreparedHandleIsBoundToAuthorizationContext(string changed)
    {
        Allow([1, 2, 3]);
        var reference = await Store().PrepareAsync(Request(), context, default);
        var other = changed switch
        {
            "company" => context with { CompanyId = 3 }, "user" => context with { UserId = 10 },
            "database" => context with { DatabaseAlias = "other" }, "process" => context with { ProcessCode = "OTHER" },
            _ => context with { BusinessId = "124" }
        };
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => Store().DescribeAsync(reference, other, default));
        Assert.Equal("EMAIL_ATTACHMENT_ACCESS_DENIED", error.Code);
    }

    [Theory]
    [InlineData("../secret.pdf")] [InlineData("x\r\nBcc:bad.pdf")] [InlineData("C:\\secret.pdf")]
    public async Task DangerousNamesFailBeforeReadingSource(string name)
    {
        await Assert.ThrowsAsync<EmailAttachmentException>(() => Store().PrepareAsync(Request(name), context, default));
        source.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("../../secret")] [InlineData("https://internal/secret")]
    public async Task ExternalPathsAreRejected(string reference)
    {
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => Store().DescribeAsync(reference, context, default));
        Assert.Equal("EMAIL_ATTACHMENT_REFERENCE_INVALID", error.Code);
    }

    [Fact]
    public async Task DeniedPermissionDoesNotCreateCopies()
    {
        source.Setup(s => s.OpenAuthorizedAsync(It.IsAny<EmailAttachmentSourceRequest>(), context, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EmailAttachmentException("EMAIL_ATTACHMENT_ACCESS_DENIED", true));
        await Assert.ThrowsAsync<EmailAttachmentException>(() => Store().PrepareAsync(Request(), context, default));
        Assert.Empty(Directory.GetFiles(root));
    }

    [Fact]
    public async Task RejectedContentRemovesOnlyUncommittedCopy()
    {
        Allow([1, 2, 3]);
        scanner.Setup(s => s.IsSafeAsync(It.IsAny<Stream>(), "application/pdf", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => Store().PrepareAsync(Request(), context, default));
        Assert.Equal("EMAIL_ATTACHMENT_CONTENT_REJECTED", error.Code);
        Assert.Empty(Directory.GetFiles(root));
    }

    [Fact]
    public async Task SizeIsEnforcedWhileCopying()
    {
        Allow(new byte[1024]);
        var policy = Policy(); policy.MaxFileBytes = 100;
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => Store(policy).PrepareAsync(Request(), context, default));
        Assert.Equal("EMAIL_ATTACHMENT_LIMIT_EXCEEDED", error.Code);
        Assert.Empty(Directory.GetFiles(root));
    }

    public void Dispose() { if (Directory.Exists(root)) Directory.Delete(root, recursive: true); }
}
