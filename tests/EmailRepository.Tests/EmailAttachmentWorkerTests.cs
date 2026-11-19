using System.Security.Cryptography;
using Azure;
using Azure.Communication.Email;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Attachments;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class EmailAttachmentWorkerTests
{
    private readonly Mock<IRepositorioCorreo> repo = new(MockBehavior.Strict);
    private readonly Mock<IEmailAttachmentStore> store = new(MockBehavior.Strict);
    private readonly Mock<IEmailProvider> provider = new(MockBehavior.Strict);
    private readonly Mock<IEmailProviderResolver> resolver = new(MockBehavior.Strict);
    private readonly List<string> states = [];
    private static RaEmailOutboxAdjunto FileMetadata() => new() { IdEmailOutbox = 42,
        ReferenciaArchivo = new string('a', 32), NombreArchivo = "Respuesta.pdf", TipoContenido = "application/pdf",
        TamanoBytes = 3, HashSha256 = Convert.ToHexStringLower(SHA256.HashData(new byte[] { 1, 2, 3 })),
        Orden = 1, RolAdjunto = "PRINCIPAL", CreatedBy = "9" };
    private RaEmailOutbox Configure(List<RaEmailOutboxAdjunto> actual)
    {
        var outbox = new RaEmailOutbox { IdEmailOutbox = 42, MessageId = "m", CorrelationId = "c", ProveedorEnvio = "AZURE_ACS",
            EstadoEnvio = "PUBLICADO", CantidadAdjuntos = 1, HashManifiestoAdjuntos = EmailAttachmentManifest.Hash([FileMetadata()]) };
        repo.Setup(r => r.ObtenerOutboxPorIdAsync(42, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = outbox });
        repo.Setup(r => r.ObtenerAdjuntosAsync(42, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailOutboxAdjunto>> { success = true, data = actual });
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(outbox, It.IsAny<string>(), It.IsAny<int>(), "db", It.IsAny<CancellationToken>()))
            .Callback(() => states.Add(outbox.EstadoEnvio)).ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        return outbox;
    }
    private Task<ResultadoMensajeCorreo> Run(int delivery = 1) => new ProcesadorMensajeCorreo(repo.Object, resolver.Object,
        Options.Create(new EmailQueueOptions { MaxRetries = 3 }), store.Object,
        Options.Create(new EmailAttachmentOptions { Enabled = true })).ProcesarAsync(
            new EmailQueueMessageV1 { IdEmailOutbox = 42, MessageId = "m", CorrelationId = "c", ProveedorEnvio = "AZURE_ACS" }, delivery, "db", default);

    [Theory]
    [InlineData("missing")] [InlineData("changed")]
    public async Task IncompleteManifestPersistsFailureWithoutProviderCall(string defect)
    {
        var metadata = FileMetadata();
        if (defect == "changed") metadata.NombreArchivo = "Changed.pdf";
        var outbox = Configure(defect == "missing" ? [] : [metadata]);
        var result = await Run();
        Assert.True(result.EnviarDlq); Assert.False(result.Confirmar);
        Assert.Equal("EMAIL_ATTACHMENT_MANIFEST_INVALID", outbox.ErrorCode);
        Assert.Equal(new[] { "ENVIANDO", "FALLIDO" }, states);
        resolver.VerifyNoOtherCalls(); store.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task StorageErrorsNeverCallProviderAndDifferentiateRetry(bool permanent)
    {
        var metadata = FileMetadata(); var outbox = Configure([metadata]);
        store.Setup(s => s.ReadVerifiedAsync(metadata, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EmailAttachmentException(permanent ? "EMAIL_ATTACHMENT_MISSING" : "EMAIL_ATTACHMENT_READ_UNAVAILABLE", permanent));
        var result = await Run();
        Assert.Equal(permanent, result.EnviarDlq);
        Assert.Equal(permanent ? "FALLIDO" : "REINTENTO", outbox.EstadoEnvio);
        resolver.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SuccessfulSendUsesAttachmentContractAndPersistsBeforeAcknowledgment()
    {
        var metadata = FileMetadata(); var outbox = Configure([metadata]);
        var content = new EmailAttachmentContent("Respuesta.pdf", "application/pdf", [1, 2, 3]);
        store.Setup(s => s.ReadVerifiedAsync(metadata, It.IsAny<CancellationToken>())).ReturnsAsync(content);
        var attachmentProvider = provider.As<IEmailAttachmentProvider>();
        resolver.Setup(r => r.Resolve("AZURE_ACS")).Returns(provider.Object);
        attachmentProvider.Setup(p => p.SendWithAttachmentsAsync(outbox,
            It.Is<IReadOnlyList<EmailAttachmentContent>>(x => x.Count == 1 && x[0] == content), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmailProviderResult(true, "accepted"));
        var result = await Run();
        Assert.True(result.Confirmar); Assert.Equal("ENVIADO", outbox.EstadoEnvio);
        Assert.Equal(new[] { "ENVIANDO", "ENVIADO" }, states);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AzureReceivesActualAttachmentBytes()
    {
        var client = new Mock<EmailClient>(MockBehavior.Strict);
        var operation = new Mock<EmailSendOperation>(); operation.SetupGet(x => x.Id).Returns("accepted");
        EmailMessage? sent = null;
        client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .Callback<WaitUntil, EmailMessage, CancellationToken>((_, message, _) => sent = message).ReturnsAsync(operation.Object);
        var azure = new AzureCommunicationServicesEmailProvider(Options.Create(new EmailAcsOptions { ConnectionString = "configured" }),
            NullLogger<AzureCommunicationServicesEmailProvider>.Instance, client.Object);
        var outbox = new RaEmailOutbox { MessageId = "attachment-send", CorrelationId = "attachment-send", FromEmail = "sender@example.com", ToEmails = "[\"user@example.com\"]",
            Subject = "Respuesta", TextBody = "Body", CantidadAdjuntos = 1 };
        Assert.True((await azure.SendWithAttachmentsAsync(outbox, [new("Respuesta.pdf", "application/pdf", [1, 2, 3])], default)).Success);
        var actual = Assert.Single(sent!.Attachments);
        Assert.Equal("Respuesta.pdf", actual.Name); Assert.Equal(new byte[] { 1, 2, 3 }, actual.Content.ToArray());
        Assert.False((await azure.SendAsync(outbox, default)).Success); // Legacy path cannot drop attachments.
    }

    [Fact]
    public void IdempotencyIncludesVersionEvenInNonStrictMode()
    {
        var factory = new IdempotencyKeyFactory();
        var original = new RaEmailOutbox { FromEmail = "sender@example.com" };
        var changed = new RaEmailOutbox { FromEmail = original.FromEmail, CantidadAdjuntos = 1, HashManifiestoAdjuntos = new string('a', 64) };
        Assert.False(factory.EsEquivalente(original, changed, strict: false));
        Assert.NotEqual(factory.Crear(original, "db"), factory.Crear(changed, "db"));
        original.CantidadAdjuntos = changed.CantidadAdjuntos; original.HashManifiestoAdjuntos = changed.HashManifiestoAdjuntos;
        Assert.True(factory.EsEquivalente(original, changed, strict: false));
        changed.HashManifiestoAdjuntos = new string('b', 64);
        Assert.False(factory.EsEquivalente(original, changed, strict: false));
    }
}
