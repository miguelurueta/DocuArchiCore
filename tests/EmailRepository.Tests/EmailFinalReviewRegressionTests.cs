using Azure;
using Azure.Communication.Email;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class EmailFinalReviewRegressionTests
{
    private static RaEmailOutbox Outbox(string sender = "company-selected@example.invalid") => new() {
        MessageId = "sender-regression", CorrelationId = "sender-regression", FromEmail = sender, ToEmails = "[{\"Email\":\"recipient@example.invalid\"}]",
        Subject = "Synthetic adapter test", TextBody = "No network" };

    private static (AzureCommunicationServicesEmailProvider Provider, Mock<EmailClient> Client, List<EmailMessage> Sent) Adapter(string? globalSender = "global@example.invalid", bool credentials = true)
    {
        var client = new Mock<EmailClient>(MockBehavior.Strict);
        var operation = new Mock<EmailSendOperation>();
        operation.SetupGet(x => x.Id).Returns("synthetic-operation");
        var sent = new List<EmailMessage>();
        client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .Callback<WaitUntil, EmailMessage, CancellationToken>((_, message, _) => sent.Add(message))
            .ReturnsAsync(operation.Object);
        var provider = new AzureCommunicationServicesEmailProvider(Options.Create(new EmailAcsOptions {
            ConnectionString = credentials ? "synthetic-config-not-used" : null, SenderAddress = globalSender }),
            NullLogger<AzureCommunicationServicesEmailProvider>.Instance, client.Object);
        return (provider, client, sent);
    }

    [Fact]
    public async Task AcsUsesPersistedSenderInsteadOfGlobalConfiguration()
    {
        var fixture = Adapter();
        var result = await fixture.Provider.SendAsync(Outbox(), default);
        Assert.True(result.Success);
        Assert.Equal("company-selected@example.invalid", Assert.Single(fixture.Sent).SenderAddress);
    }

    [Theory]
    [InlineData("")] [InlineData("invalid-address")] [InlineData("sender@example.invalid\r\nInjected: yes")] [InlineData("sender@example.invalid\r\n")]
    public async Task InvalidPersistedSenderNeverFallsBackToGlobalSender(string sender)
    {
        var fixture = Adapter();
        var result = await fixture.Provider.SendAsync(Outbox(sender), default);
        Assert.False(result.Success);
        Assert.Equal("EMAIL_PROVIDER_SENDER_INVALID", result.ErrorCode);
        Assert.Empty(fixture.Sent);
    }

    [Fact]
    public async Task GlobalSenderOptionIsNotRequiredWhenSnapshotHasAnAuthorizedSender()
    {
        var fixture = Adapter(null);
        Assert.True((await fixture.Provider.SendAsync(Outbox(), default)).Success);
        Assert.Equal("company-selected@example.invalid", Assert.Single(fixture.Sent).SenderAddress);
    }

    [Fact]
    public async Task UnsupportedDatabaseIsRejectedBeforeAnyPersistenceOrPublication()
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        var queue = new Mock<IServicioColaCorreo>(MockBehavior.Strict);
        var service = new ServicioDespachoCorreo(repo.Object, queue.Object, new IdempotencyKeyFactory(),
            Options.Create(new EmailDispatchOptions { DefaultDbAlias = "DA" }), NullLogger<ServicioDespachoCorreo>.Instance);
        var request = new SolicitudEnvioCorreoDto { CodigoProceso = "LOGIN_OTP", EntidadNegocio = "usuarios",
            IdEntidadNegocio = "42", CorrelationId = "alias-regression", IdempotencyKey = "alias-regression",
            To = [new CorreoDestinatarioDto { Email = "recipient@example.invalid" }], Subject = "Alias regression", TextBody = "Synthetic" };
        var result = await service.SolicitarEnvioAsync(request, "WF", 2, default);
        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Code == "EMAIL_DATABASE_ALIAS_INVALID");
        repo.VerifyNoOtherCalls(); queue.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("[{\"Email\":\"recipient@example.invalid\"}]")]
    [InlineData("[{\"email\":\"recipient@example.invalid\"}]")]
    [InlineData("[\"recipient@example.invalid\"]")]
    public async Task StoredRecipientFormatsAreForwardedToAcsWithoutNetwork(string json)
    {
        var fixture = Adapter(); var outbox = Outbox(); outbox.ToEmails = json;
        Assert.True((await fixture.Provider.SendAsync(outbox, default)).Success);
        Assert.Equal("recipient@example.invalid", Assert.Single(Assert.Single(fixture.Sent).Recipients.To).Address);
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task MalformedCcOrBccRejectsTheWholeMessageBeforeCallingAcs(bool cc)
    {
        var fixture = Adapter(); var outbox = Outbox();
        if (cc) outbox.CcEmails = "not-json"; else outbox.BccEmails = "[{\"Email\":\"invalid\"}]";
        var result = await fixture.Provider.SendAsync(outbox, default);
        Assert.False(result.Success); Assert.Equal("EMAIL_PROVIDER_RECIPIENTS_INVALID", result.ErrorCode);
        Assert.Empty(fixture.Sent);
    }

    [Fact]
    public async Task MissingProviderCredentialsAreNotBypassedByAnInjectedClient()
    {
        var fixture = Adapter(credentials: false);
        Assert.Equal("EMAIL_PROVIDER_CONFIGURATION_MISSING", (await fixture.Provider.SendAsync(Outbox(), default)).ErrorCode);
        Assert.Empty(fixture.Sent);
    }

    [Fact]
    public async Task CancelledSendDoesNotCallAcs()
    {
        var fixture = Adapter(); using var cts = new CancellationTokenSource(); cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Provider.SendAsync(Outbox(), cts.Token));
        Assert.Empty(fixture.Sent);
    }

    [Theory]
    [InlineData("DA", "da")] [InlineData("WF", "wf")]
    public async Task ConfiguredAliasIsAcceptedCaseInsensitively(string configured, string requested)
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        var queue = new Mock<IServicioColaCorreo>(MockBehavior.Strict);
        repo.Setup(r => r.ObtenerProcesoAsync("LOGIN_OTP", requested, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<RaEmailProceso?> { success = false });
        var service = new ServicioDespachoCorreo(repo.Object, queue.Object, new IdempotencyKeyFactory(),
            Options.Create(new EmailDispatchOptions { DefaultDbAlias = configured }), NullLogger<ServicioDespachoCorreo>.Instance);
        var request = new SolicitudEnvioCorreoDto { CodigoProceso = "LOGIN_OTP", EntidadNegocio = "usuarios",
            IdEntidadNegocio = "42", CorrelationId = "configured-alias", IdempotencyKey = "configured-alias",
            To = [new CorreoDestinatarioDto { Email = "recipient@example.invalid" }], Subject = "Alias", TextBody = "Test" };
        var result = await service.SolicitarEnvioAsync(request, requested, 2, default);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Code == "EMAIL_REPOSITORY_ERROR");
        repo.Verify(r => r.ObtenerProcesoAsync("LOGIN_OTP", requested, It.IsAny<CancellationToken>()), Times.Once);
        queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RecoveryWorkerUsesTheConfiguredDatabaseSnapshot()
    {
        var seen = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        repo.Setup(r => r.ObtenerOutboxPendientePublicacionAsync(50, "WF", It.IsAny<CancellationToken>()))
            .Callback(() => seen.TrySetResult())
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<List<RaEmailOutbox>> { success = true, data = [] });
        var services = new ServiceCollection();
        services.AddLogging(); services.AddSingleton(repo.Object);
        services.AddSingleton(new Mock<IServicioColaCorreo>(MockBehavior.Strict).Object);
        services.AddSingleton<IOptions<EmailQueueOptions>>(Options.Create(new EmailQueueOptions()));
        services.AddSingleton<IOptions<EmailDispatchOptions>>(Options.Create(new EmailDispatchOptions { DefaultDbAlias = "WF" }));
        services.AddScoped<EmailOutboxRecoveryService>();
        using var container = services.BuildServiceProvider();
        using var worker = new EmailOutboxRecoveryWorker(container.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new EmailQueueOptions()), NullLogger<EmailOutboxRecoveryWorker>.Instance,
            Options.Create(new EmailDispatchOptions { DefaultDbAlias = "WF" }));
        await worker.StartAsync(default);
        try { await seen.Task.WaitAsync(TimeSpan.FromSeconds(5)); }
        finally { await worker.StopAsync(default); }
        repo.Verify(r => r.ObtenerOutboxPendientePublicacionAsync(50, "WF", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ManualRecoveryCannotPublishFromAnotherDatabaseIntoThisQueue()
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        var queue = new Mock<IServicioColaCorreo>(MockBehavior.Strict);
        var recovery = new EmailOutboxRecoveryService(repo.Object, queue.Object, Options.Create(new EmailQueueOptions()),
            NullLogger<EmailOutboxRecoveryService>.Instance, Options.Create(new EmailDispatchOptions { DefaultDbAlias = "DA" }));
        await Assert.ThrowsAsync<ArgumentException>(() => recovery.RecuperarAsync("WF", default));
        repo.VerifyNoOtherCalls(); queue.VerifyNoOtherCalls();
    }
}
