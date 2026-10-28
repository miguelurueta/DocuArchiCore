using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class OutboxRecoverySafetyTests
{
    private readonly Mock<IRepositorioCorreo> repository = new(MockBehavior.Strict);
    private readonly Mock<IServicioColaCorreo> queue = new(MockBehavior.Strict);
    private EmailOutboxRecoveryService Service() => new(repository.Object, queue.Object,
        Options.Create(new EmailQueueOptions()), NullLogger<EmailOutboxRecoveryService>.Instance, Options.Create(new MiApp.Services.Service.Email.EmailDispatchOptions { DefaultDbAlias = "test" }));

    private RaEmailOutbox Pending()
    {
        var row = new RaEmailOutbox { IdEmailOutbox = 42, MessageId = "recovery-message", CorrelationId = "recovery-correlation",
            EstadoEnvio = "EN_COLA", CreatedAt = DateTime.UtcNow.AddHours(-1), ProveedorEnvio = "TEST_ONLY", TipoEnvio = "TEST_ONLY" };
        repository.Setup(r => r.ObtenerOutboxPendientePublicacionAsync(50, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailOutbox>> { success = true, data = [row] });
        return row;
    }

    [Fact]
    public async Task PendingOutboxIsPersistedBeforePublishingWithOriginalIdentifiers()
    {
        var row = Pending();
        var persisted = false;
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, string, int, string, CancellationToken>((update, state, attempt, alias, ct) => { persisted = true; row.EstadoEnvio = update.EstadoEnvio; row.Intento = update.Intento; row.LastAttemptAt = update.LastAttemptAt; }).ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .Callback<EmailQueueMessageV1, CancellationToken>((message, _) =>
            {
                Assert.True(persisted);
                Assert.Equal(42, message.IdEmailOutbox);
                Assert.Equal(row.MessageId, message.MessageId);
                Assert.Equal(row.CorrelationId, message.CorrelationId);
            }).Returns(Task.CompletedTask);
        Assert.Equal(1, await Service().RecuperarAsync("test", default));
    }

    [Fact]
    public async Task FailedPublicationIsMarkedForRetryWithoutLeakingTechnicalMessage()
    {
        var row = Pending();
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, string, int, string, CancellationToken>((update, state, attempt, alias, ct) => {
                row.EstadoEnvio = update.EstadoEnvio; row.Intento = update.Intento; row.LastAttemptAt = update.LastAttemptAt;
                row.ErrorCode = update.ErrorCode; row.ErrorMessage = update.ErrorMessage;
            }).ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("sensitive-technical-detail"));
        Assert.Equal(0, await Service().RecuperarAsync("test", default));
        Assert.Equal("REINTENTO", row.EstadoEnvio);
        Assert.Equal("EMAIL_QUEUE_RECOVERY_ERROR", row.ErrorCode);
        Assert.DoesNotContain("sensitive", row.ErrorMessage ?? "");
    }

    [Fact]
    public async Task NoRowsUpdatedMustNotPublishAnUnclaimedOutbox()
    {
        var row = Pending();
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = false });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        await Service().RecuperarAsync("test", default);
        queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ImmediateSecondRecoveryMustNotRepublishFreshInFlightOutbox()
    {
        // The real pending query includes ENVIANDO, so model that repository behavior.
        var row = Pending();
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, string, int, string, CancellationToken>((update, state, attempt, alias, ct) => {
                row.EstadoEnvio = update.EstadoEnvio; row.Intento = update.Intento; row.LastAttemptAt = update.LastAttemptAt;
                row.ErrorCode = update.ErrorCode; row.ErrorMessage = update.ErrorMessage;
            }).ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        await Service().RecuperarAsync("test", default);
        await Service().RecuperarAsync("test", default);
        queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task FreshInFlightOutboxIsNotRecoveredBeforeExpiry()
    {
        var row = Pending(); row.EstadoEnvio = "ENVIANDO"; row.LastAttemptAt = DateTime.UtcNow;
        Assert.Equal(0, await Service().RecuperarAsync("test", default));
        queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CancellationDuringPublicationPropagatesInsteadOfMarkingRetry()
    {
        var row = Pending(); using var cts = new CancellationTokenSource();
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, string, int, string, CancellationToken>((update, state, attempt, alias, ct) => row.EstadoEnvio = update.EstadoEnvio)
            .ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .Returns(() => { cts.Cancel(); return Task.FromCanceled(cts.Token); });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service().RecuperarAsync("test", cts.Token));
        Assert.Equal("PUBLICANDO", row.EstadoEnvio);
    }
}
