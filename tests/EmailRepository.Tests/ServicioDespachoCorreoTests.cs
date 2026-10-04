using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

public sealed class ServicioDespachoCorreoTests
{
    private readonly Mock<IRepositorioCorreo> _repo = new(MockBehavior.Strict);
    private readonly Mock<IServicioColaCorreo> _queue = new(MockBehavior.Strict);
    private ServicioDespachoCorreo Service(EmailDispatchOptions? options = null) => new(_repo.Object, _queue.Object,
        new IdempotencyKeyFactory(), Options.Create(options ?? new()), NullLogger<ServicioDespachoCorreo>.Instance);

    private static SolicitudEnvioCorreoDto Request(string subject = "Asunto", string key = "key", string correlation = "correlation",
        IReadOnlyList<CorreoDestinatarioDto>? to = null, string process = "LOGIN_OTP", string entity = "usuarios",
        string? fromEmail = "sender@example.com") => new()
    {
        CodigoProceso = process, EntidadNegocio = entity, IdEntidadNegocio = "42", CorrelationId = correlation,
        IdempotencyKey = key, FromEmail = fromEmail, Subject = subject, TextBody = "Contenido",
        To = to ?? [new() { Email = "recipient@example.com" }]
    };

    private void Catalogs()
    {
        _repo.Setup(r => r.ObtenerProcesoAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailProceso?> { success = true, data = new() { Estado = 1, IdEmailProceso = 1 } });
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(7, It.IsAny<string?>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>>
            {
                success = true,
                data = [new() { IdEmpresa = 7, FromEmail = "sender@example.com", FromName = "Sistema", Estado = 1 }]
            });
        _repo.Setup(r => r.ObtenerProveedorAsync("AZURE_ACS", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailProveedor?> { success = true, data = new() { Estado = 1 } });
        _repo.Setup(r => r.ObtenerTipoEnvioAsync("NORMAL", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailTipoEnvio?> { success = true, data = new() { Estado = 1 } });
    }

    private void NewDispatch(Action<RaEmailOutbox>? capture = null)
    {
        Catalogs();
        _repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true });
        _repo.Setup(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(),
                It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, string, CancellationToken>((o, i, e, _, _) =>
            {
                Assert.Equal(o.MessageId, i.MessageId);
                Assert.Equal(o.MessageId, e.MessageId);
                Assert.Equal(o.CorrelationId, e.CorrelationId);
                Assert.Equal("EN_COLA", e.EstadoEnvio);
                capture?.Invoke(o);
            }).ReturnsAsync(new AppResponses<int> { success = true, data = 81 });
    }

    [Theory]
    [InlineData("")]
    [InlineData("Injected\r\nBcc: victim@example.com")]
    public async Task InvalidContentHasNoSideEffects(string subject)
    {
        var result = await Service().SolicitarEnvioAsync(Request(subject), "db", 7, default);
        Assert.False(result.success);
        _repo.VerifyNoOtherCalls(); _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LegacyOverloadRejectsMissingCompanyWithoutSideEffects()
    {
#pragma warning disable CS0618
        var result = await Service().SolicitarEnvioAsync(Request(), "db", default);
#pragma warning restore CS0618

        Assert.False(result.success);
        Assert.Equal("EMAIL_COMPANY_REQUIRED", Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        _repo.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task PublishesOnlyAfterAtomicPersistenceWithMatchingIdentity()
    {
        RaEmailOutbox? captured = null;
        NewDispatch(o => captured = o);
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .Callback<EmailQueueMessageV1, CancellationToken>((m, _) =>
            {
                Assert.NotNull(captured);
                Assert.Equal(captured.MessageId, m.MessageId);
                Assert.Equal(81, m.IdEmailOutbox);
                Assert.Equal("usuario:42", m.ReferenciaFuncional);
            }).Returns(Task.CompletedTask);
        var result = await Service().SolicitarEnvioAsync(Request(key: "", correlation: ""), "db", 7, default);
        Assert.True(result.success);
        Assert.StartsWith("email:v1:", captured!.IdempotencyKey);
        Assert.Equal(DateTimeKind.Utc, captured.CreatedAt.Kind);
        _queue.VerifyAll();
    }

    [Fact]
    public async Task QueueFailureReturnsPersistedIdentityAndSanitizedError()
    {
        NewDispatch();
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("secret SQL password path"));
        var result = await Service().SolicitarEnvioAsync(Request(), "db", 7, default);
        Assert.False(result.success);
        Assert.Equal(81, result.data.IdEmailOutbox);
        Assert.False(string.IsNullOrWhiteSpace(result.data.MessageId));
        Assert.Equal("correlation", result.data.CorrelationId);
        Assert.Equal(true, result.meta!.Metadata!["recoveryRequired"]);
        Assert.Equal("EMAIL_QUEUE_PUBLISH_ERROR", Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        Assert.DoesNotContain("secret", System.Text.Json.JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task PersistenceFailureNeverPublishes()
    {
        NewDispatch();
        _repo.Setup(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(), It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<int> { success = false });
        Assert.False((await Service().SolicitarEnvioAsync(Request(), "db", 7, default)).success);
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ReplayPreservesFinalStateWithoutNewWritesOrPublication()
    {
        RaEmailOutbox? original = null;
        NewDispatch(o => original = o);
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var service = Service();
        await service.SolicitarEnvioAsync(Request(), "db", 7, default);
        original!.EstadoEnvio = "ENTREGADO";
        _repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync("key", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = original });
        var replay = await service.SolicitarEnvioAsync(Request(correlation: "different"), "db", 7, default);
        Assert.True(replay.success); Assert.True(replay.data.FueIdempotente);
        Assert.Equal(81, replay.data.IdEmailOutbox); Assert.Equal(original.MessageId, replay.data.MessageId);
        Assert.Equal("correlation", replay.data.CorrelationId); Assert.Equal("ENTREGADO", replay.data.EstadoEnvio);
        var conflict = await service.SolicitarEnvioAsync(Request(subject: "Other"), "db", 7, default);
        Assert.False(conflict.success);
        _repo.Verify(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(), It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()), Times.Once);
        _queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConcurrentLoserRecoversWinnerWithoutPublication()
    {
        RaEmailOutbox? winner = null;
        NewDispatch();
        _repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync("key", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new AppResponses<RaEmailOutbox?> { success = true, data = winner });
        _repo.Setup(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(), It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, string, CancellationToken>((o, _, _, _, _) =>
            { winner = o; winner.IdEmailOutbox = 99; winner.MessageId = "winner"; })
            .ReturnsAsync(new AppResponses<int> { success = false, errors = [new AppError { Code = "EMAIL_IDEMPOTENCY_DUPLICATE" }] });
        var result = await Service().SolicitarEnvioAsync(Request(), "db", 7, default);
        Assert.True(result.success); Assert.True(result.data.FueIdempotente); Assert.Equal("winner", result.data.MessageId);
        _queue.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PartialSuccessHonorsOption(bool enabled)
    {
        if (enabled)
        {
            NewDispatch();
            _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        }
        var request = Request(to: [new() { Email = "valid@example.com" }, new() { Email = "invalid" }]);
        var result = await Service(new() { EnablePartialSuccess = enabled }).SolicitarEnvioAsync(request, "db", 7, default);
        Assert.Equal(enabled, result.success);
        if (enabled)
        {
            Assert.Equal(true, result.meta!.Metadata!["PartialSuccess"]);
            Assert.Equal(81, result.data.IdEmailOutbox);
            Assert.False(string.IsNullOrWhiteSpace(result.data.MessageId));
            Assert.False(result.data.FueIdempotente);
        }
        else { _repo.VerifyNoOtherCalls(); _queue.VerifyNoOtherCalls(); }
    }

    [Fact]
    public async Task CancellationAfterPersistenceDoesNotPublish()
    {
        using var cancellation = new CancellationTokenSource();
        NewDispatch(_ => cancellation.Cancel());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service().SolicitarEnvioAsync(Request(), "db", 7, cancellation.Token));
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingCompanySenderRejectsDispatchWithoutPersistence()
    {
        Catalogs();
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(7, null, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> { success = true, data = [] });

        var result = await Service().SolicitarEnvioAsync(Request(fromEmail: null), "db", 7, default);

        Assert.False(result.success);
        Assert.Equal("EMAIL_SENDER_NOT_FOUND", Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UniqueCompanySenderIsPersistedWhenRequestOmitsFromEmail()
    {
        RaEmailOutbox? captured = null;
        NewDispatch(o => captured = o);
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(7, null, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>>
            {
                success = true,
                data = [new() { IdEmpresa = 7, FromEmail = "configured@example.com", FromName = "Configurado", Estado = 1 }]
            });
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await Service().SolicitarEnvioAsync(Request(fromEmail: null), "db", 7, default);

        Assert.True(result.success);
        Assert.Equal("configured@example.com", captured!.FromEmail);
        Assert.Equal("Configurado", captured.FromName);
    }

    [Fact]
    public async Task MultipleCompanySendersRequireExplicitSelection()
    {
        Catalogs();
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(7, null, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>>
            {
                success = true,
                data =
                [
                    new() { IdEmpresa = 7, FromEmail = "one@example.com", Estado = 1 },
                    new() { IdEmpresa = 7, FromEmail = "two@example.com", Estado = 1 }
                ]
            });

        var result = await Service().SolicitarEnvioAsync(Request(fromEmail: null), "db", 7, default);

        Assert.False(result.success);
        Assert.Equal("EMAIL_SENDER_AMBIGUOUS", Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task StateQueryIsReadOnly()
    {
        _repo.Setup(r => r.ObtenerEstadosPorMessageIdAsync("id", "db", default)).ReturnsAsync(new AppResponses<List<RaEmailEstado>> { success = true, data = [] });
        Assert.True((await Service().ConsultarEstadosAsync("id", "db", default)).success);
        _repo.VerifyAll(); _repo.VerifyNoOtherCalls(); _queue.VerifyNoOtherCalls();
    }
}
