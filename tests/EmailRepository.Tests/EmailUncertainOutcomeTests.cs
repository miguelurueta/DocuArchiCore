using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class EmailUncertainOutcomeTests
{
    private readonly Mock<IRepositorioCorreo> repository = new(MockBehavior.Strict);
    private readonly Mock<IEmailProvider> provider = new(MockBehavior.Strict);
    private readonly Mock<IEmailProviderResolver> resolver = new(MockBehavior.Strict);
    private readonly Mock<IServicioColaCorreo> queue = new(MockBehavior.Strict);
    private readonly object gate = new();
    private RaEmailOutbox persisted = new() { IdEmailOutbox = 42, MessageId = "uncertain-message", CorrelationId = "uncertain-correlation",
        EstadoEnvio = "PUBLICADO", ProveedorEnvio = "TEST_ONLY", TipoEnvio = "TEST_ONLY", CreatedAt = DateTime.UtcNow.AddHours(-1) };
    private bool failSentState;
    private bool failAfterClaim;
    private static RaEmailOutbox Copy(RaEmailOutbox value) => JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(value))!;
    private static EmailQueueMessageV1 Message() => new() { IdEmailOutbox = 42, MessageId = "uncertain-message", CorrelationId = "uncertain-correlation", ProveedorEnvio = "TEST_ONLY" };
    private ProcesadorMensajeCorreo Handler() => new(repository.Object, resolver.Object, Options.Create(new EmailQueueOptions { MaxRetries = 2 }));
    private EmailOutboxRecoveryService Recovery() => new(repository.Object, queue.Object,
        Options.Create(new EmailQueueOptions { RecoveryStaleAfterSeconds = 900 }), NullLogger<EmailOutboxRecoveryService>.Instance, Options.Create(new MiApp.Services.Service.Email.EmailDispatchOptions { DefaultDbAlias = "test" }));

    public EmailUncertainOutcomeTests()
    {
        repository.Setup(r => r.ObtenerOutboxPorIdAsync(42, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new AppResponses<RaEmailOutbox?> { success = true, data = Copy(persisted) });
        repository.Setup(r => r.ObtenerOutboxPendientePublicacionAsync(50, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new AppResponses<List<RaEmailOutbox>> { success = true, data = [Copy(persisted)] });
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync((RaEmailOutbox update, string expected, int attempt, string alias, CancellationToken ct) => {
                lock (gate)
                {
                    var affected = persisted.EstadoEnvio == expected && persisted.Intento == attempt
                        && !(failSentState && update.EstadoEnvio == "ENVIADO")
                        && !(failAfterClaim && expected == "ENVIANDO");
                    if (affected) persisted = Copy(update);
                    return new AppResponses<bool> { success = true, data = affected };
                }
            });
        resolver.Setup(r => r.Resolve("TEST_ONLY")).Returns(provider.Object);
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task ProviderExceptionIsQuarantinedAndRedeliveryDoesNotSendAgain()
    {
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("secret-provider-detail"));
        var first = await Handler().ProcesarAsync(Message(), 1, "test", default);
        Assert.False(first.Confirmar); Assert.True(first.EnviarDlq);
        Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio);
        Assert.DoesNotContain("secret", persisted.ErrorMessage ?? "");
        var second = await Handler().ProcesarAsync(Message(), 2, "test", default);
        Assert.True(second.EnviarDlq); Assert.False(second.Confirmar);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AcceptedEmailWithFailedSentStateIsNotAcknowledgedOrSentAgain()
    {
        failSentState = true;
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>())).ReturnsAsync(new EmailProviderResult(true, "provider-id"));
        var first = await Handler().ProcesarAsync(Message(), 1, "test", default);
        Assert.False(first.Confirmar); Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio);
        Assert.Equal("provider-id", persisted.ProviderMessageId);
        Assert.True((await Handler().ProcesarAsync(Message(), 2, "test", default)).EnviarDlq);
        Assert.Equal(0, await Recovery().RecuperarAsync("test", default));
        queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Never);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task TotalDatabaseFailureAfterProviderAcceptanceDoesNotLeadToAutomaticResendOnRecovery()
    {
        failAfterClaim = true;
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>())).ReturnsAsync(new EmailProviderResult(true, "provider-id"));
        Assert.False((await Handler().ProcesarAsync(Message(), 1, "test", default)).Confirmar);
        Assert.Equal("ENVIANDO", persisted.EstadoEnvio);
        failAfterClaim = false; // Database becomes available after the outage.
        persisted.LastAttemptAt = DateTime.UtcNow.AddHours(-1);
        await Recovery().RecuperarAsync("test", default);
        queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio);
    }

    [Fact]
    public async Task ExpiredReservationDuringSlowProviderCallMustNotRepublishInFlightEmail()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource<EmailProviderResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .Returns(() => { started.TrySetResult(); return finish.Task; });
        var processing = Handler().ProcesarAsync(Message(), 1, "test", default);
        await started.Task;
        persisted.LastAttemptAt = DateTime.UtcNow.AddHours(-1); // Simulated elapsed lease time, not a one-hour wait.
        try
        {
            await Recovery().RecuperarAsync("test", default);
            queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio);
        }
        finally { finish.TrySetResult(new EmailProviderResult(true, "late-provider-id")); await processing; }
        Assert.False((await processing).Confirmar);
        Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio);
    }

    [Fact]
    public async Task ProviderCancellationLeavesAClaimThatIsQuarantinedInsteadOfAutomaticallyResent()
    {
        using var cts = new CancellationTokenSource();
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .Returns(() => { cts.Cancel(); return Task.FromCanceled<EmailProviderResult>(cts.Token); });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Handler().ProcesarAsync(Message(), 1, "test", cts.Token));
        Assert.Equal("ENVIANDO", persisted.EstadoEnvio);
        persisted.LastAttemptAt = DateTime.UtcNow.AddHours(-1);
        Assert.Equal(0, await Recovery().RecuperarAsync("test", default));
        Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio);
        queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
