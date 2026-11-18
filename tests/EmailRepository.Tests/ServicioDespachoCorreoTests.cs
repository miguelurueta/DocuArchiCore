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
    [Fact]
    public async Task MainCompatibilityOverloadWithoutCompanyFailsBeforeRepositoryOrQueue()
    {
#pragma warning disable CS0618 // Exercise the existing obsolete contract intentionally.
        var result = await Service().SolicitarEnvioAsync(Request(), "db", CancellationToken.None);
#pragma warning restore CS0618
        Assert.False(result.success);
        Assert.Equal("EMAIL_COMPANY_REQUIRED", Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        _repo.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }

    private readonly Mock<IRepositorioCorreo> _repo = new(MockBehavior.Strict);
    private readonly Mock<IServicioColaCorreo> _queue = new(MockBehavior.Strict);
    private ServicioDespachoCorreo Service(EmailDispatchOptions? options = null)
    {
        options ??= new();
        options.DefaultDbAlias = "db"; // This fixture persists all dispatches to its configured test alias.
        return new(_repo.Object, _queue.Object, new IdempotencyKeyFactory(), Options.Create(options), NullLogger<ServicioDespachoCorreo>.Instance);
    }

    private static SolicitudEnvioCorreoDto Request(string subject = "Asunto", string key = "key", string correlation = "correlation",
        IReadOnlyList<CorreoDestinatarioDto>? to = null, string process = "LOGIN_OTP", string entity = "usuarios", string? from = "sender@example.com") => new()
    {
        CodigoProceso = process, EntidadNegocio = entity, IdEntidadNegocio = "42", CorrelationId = correlation,
        IdempotencyKey = key, FromEmail = from, Subject = subject, TextBody = "Contenido",
        To = to ?? [new() { Email = "recipient@example.com" }]
    };

    private void Catalogs()
    {
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(2, It.IsAny<string?>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> { success = true, data = [new() {
                IdEmpresa = 2, Estado = 1, FromEmail = "sender@example.com", NombreRemitente = "Empresa" }] });
        _repo.Setup(r => r.ObtenerProcesoAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailProceso?> { success = true, data = new() { Estado = 1, IdEmailProceso = 1 } });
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
        _repo.Setup(r => r.ActualizarEstadoOutboxAsync(It.IsAny<RaEmailOutbox>(), "db", It.IsAny<CancellationToken>())).ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        _repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), "EN_COLA", It.IsAny<int>(), "db", It.IsAny<CancellationToken>())).ReturnsAsync(new AppResponses<bool> { success = true, data = true });
    }

    [Theory]
    [InlineData("WF")]
    [InlineData("WFR")]
    public async Task CrossDatabaseSourceIsRejectedUnlessExplicitlyAccepted(string source)
    {
        var result = await Service().SolicitarEnvioAsync(Request(), source, 2, CancellationToken.None);
        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), error => error.Code == "EMAIL_DATABASE_ALIAS_INVALID");
        _repo.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AcceptedWorkflowSourceUsesConfiguredPersistenceAndSeparateIdempotencyScope()
    {
        var keys = new List<string>();
        NewDispatch(outbox => keys.Add(outbox.IdempotencyKey!));
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var service = Service(new EmailDispatchOptions { AcceptedSourceDbAliases = ["WF"] });
        Assert.True((await service.SolicitarEnvioAsync(Request(), "db", 2, CancellationToken.None)).success);
        Assert.True((await service.SolicitarEnvioAsync(Request(), "WF", 2, CancellationToken.None)).success);
        Assert.True((await service.SolicitarEnvioAsync(Request(), "wf", 2, CancellationToken.None)).success);
        Assert.NotEqual(keys[0], keys[1]);
        Assert.Equal(keys[1], keys[2]);
        _repo.Verify(r => r.ObtenerRemitentesEmpresaAsync(2, It.IsAny<string?>(), "db", It.IsAny<CancellationToken>()), Times.Exactly(3));
        Assert.All(keys, key => Assert.True(key.Length <= 180));
    }

    [Fact]
    public async Task AcceptedWorkflowSourceDoesNotAuthorizeUnconfiguredSource()
    {
        var result = await Service(new EmailDispatchOptions { AcceptedSourceDbAliases = ["WF"] })
            .SolicitarEnvioAsync(Request(), "WFR", 2, CancellationToken.None);
        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), error => error.Code == "EMAIL_DATABASE_ALIAS_INVALID");
        _repo.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RoutedSourceStillRequiresSenderForAuthenticatedCompany()
    {
        Catalogs();
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(3, It.IsAny<string?>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> { success = true, data = [] });
        var result = await Service(new EmailDispatchOptions { AcceptedSourceDbAliases = ["WF"] })
            .SolicitarEnvioAsync(Request(), "WF", 3, CancellationToken.None);
        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), error => error.Code == "EMAIL_SENDER_NOT_CONFIGURED");
        _queue.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("")]
    [InlineData("Injected\r\nBcc: victim@example.com")]
    public async Task InvalidContentHasNoSideEffects(string subject)
    {
        var result = await Service().SolicitarEnvioAsync(Request(subject), "db", 2, default);
        Assert.False(result.success);
        _repo.VerifyNoOtherCalls(); _queue.VerifyNoOtherCalls();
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
        var result = await Service().SolicitarEnvioAsync(Request(key: "", correlation: ""), "db", 2, default);
        Assert.True(result.success);
        Assert.StartsWith("email:empresa:2:", captured!.IdempotencyKey);
        Assert.Equal(DateTimeKind.Utc, captured.CreatedAt.Kind);
        _queue.VerifyAll();
    }

    [Fact]
    public async Task QueueFailureReturnsPersistedIdentityAndSanitizedError()
    {
        NewDispatch();
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("secret SQL password path"));
        var result = await Service().SolicitarEnvioAsync(Request(), "db", 2, default);
        Assert.False(result.success);
        Assert.Equal(81, result.data.IdEmailOutbox);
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
        Assert.False((await Service().SolicitarEnvioAsync(Request(), "db", 2, default)).success);
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ReplayPreservesFinalStateWithoutNewWritesOrPublication()
    {
        RaEmailOutbox? original = null;
        NewDispatch(o => original = o);
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var service = Service();
        await service.SolicitarEnvioAsync(Request(), "db", 2, default);
        original!.EstadoEnvio = "ENTREGADO";
        _repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = original });
        var replay = await service.SolicitarEnvioAsync(Request(correlation: "different"), "db", 2, default);
        Assert.True(replay.success); Assert.True(replay.data.FueIdempotente);
        Assert.Equal("correlation", replay.data.CorrelationId); Assert.Equal("ENTREGADO", replay.data.EstadoEnvio);
        var conflict = await service.SolicitarEnvioAsync(Request(subject: "Other"), "db", 2, default);
        Assert.False(conflict.success);
        _repo.Verify(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(), It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()), Times.Once);
        _queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConcurrentLoserRecoversWinnerWithoutPublication()
    {
        RaEmailOutbox? winner = null;
        NewDispatch();
        _repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new AppResponses<RaEmailOutbox?> { success = true, data = winner });
        _repo.Setup(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(), It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, string, CancellationToken>((o, _, _, _, _) =>
            { winner = o; winner.IdEmailOutbox = 99; winner.MessageId = "winner"; })
            .ReturnsAsync(new AppResponses<int> { success = false, errors = [new AppError { Code = "EMAIL_IDEMPOTENCY_DUPLICATE" }] });
        var result = await Service().SolicitarEnvioAsync(Request(), "db", 2, default);
        Assert.True(result.success); Assert.True(result.data.FueIdempotente); Assert.Equal("winner", result.data.MessageId);
        _queue.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InvalidRecipientRejectsWholeRequestRegardlessOfLegacyPartialOption(bool legacyPartialOption)
    {
        var request = Request(to: [new() { Email = "valid@example.com" }, new() { Email = "invalid" }]);
        var result = await Service(new() { EnablePartialSuccess = legacyPartialOption }).SolicitarEnvioAsync(request, "db", 2, default);
        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Code == "EMAIL_RECIPIENTS_INVALID");
        _repo.VerifyNoOtherCalls();
        _queue.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task CancellationAfterPersistenceDoesNotPublish()
    {
        using var cancellation = new CancellationTokenSource();
        NewDispatch(_ => cancellation.Cancel());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service().SolicitarEnvioAsync(Request(), "db", 2, cancellation.Token));
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task StateQueryIsReadOnly()
    {
        _repo.Setup(r => r.ObtenerEstadosPorMessageIdAsync("id", "db", default)).ReturnsAsync(new AppResponses<List<RaEmailEstado>> { success = true, data = [] });
        Assert.True((await Service().ConsultarEstadosAsync("id", "db", default)).success);
        _repo.VerifyAll(); _repo.VerifyNoOtherCalls(); _queue.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("sender@example.com")]
    public async Task UsesConfiguredSenderAndNameBeforePublish(string? from)
    {
        RaEmailOutbox? saved = null;
        NewDispatch(o => saved = o);
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .Callback<EmailQueueMessageV1, CancellationToken>((m, _) => {
                Assert.Equal("sender@example.com", saved!.FromEmail);
                Assert.Equal("Empresa", saved.FromName);
                Assert.Equal(saved.IdEmailOutbox, m.IdEmailOutbox);
            }).Returns(Task.CompletedTask);
        Assert.True((await Service(new() { FromEmail = "" }).SolicitarEnvioAsync(Request(from: from), "db", 2, default)).success);
        _repo.Verify(r => r.ObtenerRemitentesEmpresaAsync(2, from, "db", It.IsAny<CancellationToken>()), Times.Once);
        _queue.VerifyAll();
    }

    [Theory]
    [InlineData("missing", "EMAIL_SENDER_NOT_CONFIGURED")]
    [InlineData("ambiguous", "EMAIL_SENDER_SELECTION_REQUIRED")]
    [InlineData("inactive", "EMAIL_SENDER_CONFIGURATION_INVALID")]
    [InlineData("other-company", "EMAIL_SENDER_CONFIGURATION_INVALID")]
    [InlineData("other-address", "EMAIL_SENDER_CONFIGURATION_INVALID")]
    [InlineData("invalid-address", "EMAIL_SENDER_CONFIGURATION_INVALID")]
    [InlineData("injection", "EMAIL_SENDER_CONFIGURATION_INVALID")]
    [InlineData("failure", "EMAIL_REPOSITORY_ERROR")]
    public async Task SenderErrorsNeverPersistOrPublish(string scenario, string expected)
    {
        Catalogs();
        var sender = new RaEmailConfiguracionEmpresa { IdEmpresa = 2, Estado = 1, FromEmail = "sender@example.com" };
        if (scenario == "inactive") sender.Estado = 0;
        if (scenario == "other-company") sender.IdEmpresa = 3;
        if (scenario == "other-address") sender.FromEmail = "different@example.com";
        if (scenario == "invalid-address") sender.FromEmail = "invalid";
        if (scenario == "injection") sender.NombreRemitente = "name\r\nBcc: attacker";
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(2, It.IsAny<string?>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> {
                success = scenario != "failure", data = scenario == "missing" ? [] : scenario == "ambiguous" ? [sender, sender] : [sender] });
        var result = await Service().SolicitarEnvioAsync(Request(), "db", 2, default);
        Assert.False(result.success);
        Assert.Equal(expected, Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        _repo.Verify(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(),
            It.IsAny<RaEmailEstado>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingCompanyNeverReachesRepository()
    {
        Assert.False((await Service().SolicitarEnvioAsync(Request(), "db", 0, default)).success);
        _repo.VerifyNoOtherCalls(); _queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompanyScopesIdempotencyEvenForSharedSenderAndDatabase()
    {
        var keys = new List<string>();
        NewDispatch(o => keys.Add(o.IdempotencyKey!));
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(3, It.IsAny<string?>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> { success = true,
                data = [new() { IdEmpresa = 3, Estado = 1, FromEmail = "sender@example.com", NombreRemitente = "Empresa" }] });
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        Assert.True((await Service().SolicitarEnvioAsync(Request(), "db", 2, default)).success);
        Assert.True((await Service().SolicitarEnvioAsync(Request(), "db", 3, default)).success);
        Assert.Equal(2, keys.Distinct().Count());
    }

    [Fact]
    public async Task ChangedConfigurationDoesNotModifyAlreadyPersistedSender()
    {
        RaEmailOutbox? original = null;
        NewDispatch(o => original = o);
        _queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var service = Service();
        Assert.True((await service.SolicitarEnvioAsync(Request(from: null), "db", 2, default)).success);
        _repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = original });
        _repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(2, null, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> { success = true,
                data = [new() { IdEmpresa = 2, Estado = 1, FromEmail = "new@example.com" }] });
        var replay = await service.SolicitarEnvioAsync(Request(from: null), "db", 2, default);
        Assert.Equal("EMAIL_IDEMPOTENCY_CONFLICT", Assert.IsType<AppError>(Assert.Single(replay.errors!)).Code);
        Assert.Equal("sender@example.com", original!.FromEmail);
        _queue.Verify(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
