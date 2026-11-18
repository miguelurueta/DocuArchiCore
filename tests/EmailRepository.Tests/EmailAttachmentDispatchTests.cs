using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Attachments;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using DocuArchi.Api.Controllers.Email.Despacho;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;

public sealed class EmailAttachmentDispatchTests
{
    private readonly Mock<IRepositorioCorreo> repo = new(MockBehavior.Strict);
    private readonly Mock<IServicioColaCorreo> queue = new(MockBehavior.Strict);
    private readonly Mock<IEmailAttachmentStore> store = new(MockBehavior.Strict);
    private readonly Mock<IEmailAttachmentContextAccessor> context = new(MockBehavior.Strict);
    private readonly EmailAttachmentContext identity = new(2, 9, "db", "TEST", "document", "123");
    private readonly string reference = new('a', 32);
    private readonly RaEmailOutboxAdjunto metadata = new() { ReferenciaArchivo = new string('a', 32), NombreArchivo = "Respuesta.pdf",
        TipoContenido = "application/pdf", TamanoBytes = 3, HashSha256 = new string('b', 64), Orden = 1,
        RolAdjunto = "PRINCIPAL", CreatedBy = "9" };
    private ServicioDespachoCorreo Service(bool enabled = true, EmailDispatchOptions? dispatch = null) => new(repo.Object, queue.Object, new IdempotencyKeyFactory(),
        Options.Create(dispatch ?? new EmailDispatchOptions { DefaultDbAlias = "db" }), NullLogger<ServicioDespachoCorreo>.Instance,
        recipientExistenceValidator: null, attachmentStore: store.Object, attachmentContext: context.Object,
        attachmentOptions: Options.Create(new EmailAttachmentOptions { Enabled = enabled }));
    private SolicitudEnvioCorreoDto Request() => new() { CodigoProceso = "TEST", EntidadNegocio = "document", IdEntidadNegocio = "123",
        CorrelationId = "correlation", IdempotencyKey = "attachment-operation", Subject = "Respuesta", TextBody = "Body",
        To = [new() { Email = "recipient@example.com" }], Adjuntos = [reference] };
    private void Configure()
    {
        repo.Setup(r => r.ObtenerProcesoAsync("TEST", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailProceso?> { success = true, data = new() { Estado = 1, IdEmailProceso = 1 } });
        repo.Setup(r => r.ObtenerProveedorAsync("AZURE_ACS", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailProveedor?> { success = true, data = new() { Estado = 1 } });
        repo.Setup(r => r.ObtenerTipoEnvioAsync("NORMAL", "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailTipoEnvio?> { success = true, data = new() { Estado = 1 } });
        repo.Setup(r => r.ObtenerRemitentesEmpresaAsync(2, null, "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<List<RaEmailConfiguracionEmpresa>> { success = true,
                data = [new() { IdEmpresa = 2, Estado = 1, FromEmail = "sender@example.com" }] });
        context.Setup(c => c.Get(It.IsAny<SolicitudEnvioCorreoDto>(), "db", 2)).Returns(identity);
        store.Setup(s => s.DescribeAsync(reference, identity, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new PreparedEmailAttachment(reference, identity, metadata));
    }

    [Fact]
    public async Task WorkflowAttachmentsKeepAuthenticatedSourceContextWhilePersistingCentrally()
    {
        Configure();
        var workflow = identity with { DatabaseAlias = "WF" };
        context.Setup(c => c.Get(It.IsAny<SolicitudEnvioCorreoDto>(), "WF", 2)).Returns(workflow);
        store.Setup(s => s.DescribeAsync(reference, workflow, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PreparedEmailAttachment(reference, workflow, metadata));
        repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true });
        repo.Setup(r => r.RegistrarDespachoConAdjuntosAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(),
            It.IsAny<RaEmailEstado>(), It.IsAny<IReadOnlyList<RaEmailOutboxAdjunto>>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<int> { success = true, data = 42 });
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), "EN_COLA", It.IsAny<int>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var result = await Service(dispatch: new EmailDispatchOptions { DefaultDbAlias = "db", AcceptedSourceDbAliases = ["WF"] })
            .SolicitarEnvioAsync(Request(), "WF", 2, CancellationToken.None);
        Assert.True(result.success);
        store.Verify(s => s.DescribeAsync(reference, workflow, It.IsAny<CancellationToken>()), Times.Once);
        context.Verify(c => c.Get(It.IsAny<SolicitudEnvioCorreoDto>(), "db", 2), Times.Never);
    }

    [Fact]
    public async Task AttachmentRowsAndManifestArePassedToAtomicWriteBeforeQueue()
    {
        Configure(); var committed = false; RaEmailOutbox? saved = null;
        repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true });
        repo.Setup(r => r.RegistrarDespachoConAdjuntosAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(),
            It.IsAny<RaEmailEstado>(), It.IsAny<IReadOnlyList<RaEmailOutboxAdjunto>>(), "db", It.IsAny<CancellationToken>()))
            .Callback<RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, IReadOnlyList<RaEmailOutboxAdjunto>, string, CancellationToken>((o, _, _, files, _, _) =>
            { Assert.Equal(1, o.CantidadAdjuntos); Assert.Equal(EmailAttachmentManifest.Hash(files), o.HashManifiestoAdjuntos); saved = o; committed = true; })
            .ReturnsAsync(new AppResponses<int> { success = true, data = 42 });
        queue.Setup(q => q.PublicarAsync(It.IsAny<EmailQueueMessageV1>(), It.IsAny<CancellationToken>()))
            .Callback(() => Assert.True(committed)).Returns(Task.CompletedTask);
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), "EN_COLA", It.IsAny<int>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        var result = await Service().SolicitarEnvioAsync(Request(), "db", 2, CancellationToken.None);
        Assert.True(result.success); Assert.Equal("9", saved!.CreatedBy);
        repo.Verify(r => r.RegistrarDespachoAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(),
            It.IsAny<RaEmailEstado>(), "db", It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SameKeyWithAnotherVersionReturnsConflictWithoutQueue()
    {
        Configure();
        repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = new() { CantidadAdjuntos = 1,
                HashManifiestoAdjuntos = new string('c', 64), FromEmail = "sender@example.com" } });
        var response = await Service().SolicitarEnvioAsync(Request(), "db", 2, CancellationToken.None);
        Assert.Equal("EMAIL_IDEMPOTENCY_CONFLICT", Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        queue.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingPermissionIsSafeAndNeverPersistsOrPublishes()
    {
        Configure();
        store.Setup(s => s.DescribeAsync(reference, identity, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EmailAttachmentException("EMAIL_ATTACHMENT_ACCESS_DENIED", true));
        var response = await Service().SolicitarEnvioAsync(Request(), "db", 2, CancellationToken.None);
        Assert.Equal("EMAIL_ATTACHMENT_ACCESS_DENIED", Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        Assert.Equal("attachments", response.meta!.Metadata!["Stage"]);
        queue.VerifyNoOtherCalls();
        repo.Verify(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task FailedAtomicWriteNeverPublishes()
    {
        Configure();
        repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync(It.IsAny<string>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true });
        repo.Setup(r => r.RegistrarDespachoConAdjuntosAtomicoAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<RaEmailIdempotencia>(),
            It.IsAny<RaEmailEstado>(), It.IsAny<IReadOnlyList<RaEmailOutboxAdjunto>>(), "db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<int> { success = false });
        Assert.False((await Service().SolicitarEnvioAsync(Request(), "db", 2, CancellationToken.None)).success);
        queue.VerifyNoOtherCalls(); // Prepared copies are retained because commit outcome could be unknown.
    }

    [Fact]
    public async Task DisabledAttachmentsDoNotOpenStorage()
    {
        Configure();
        var response = await Service(false).SolicitarEnvioAsync(Request(), "db", 2, CancellationToken.None);
        Assert.Equal("EMAIL_ATTACHMENTS_DISABLED", Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        store.Verify(s => s.DescribeAsync(It.IsAny<string>(), It.IsAny<EmailAttachmentContext>(), It.IsAny<CancellationToken>()), Times.Never);
        queue.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, 403, "EMAIL_ATTACHMENT_ACCESS_DENIED", "attachment")]
    [InlineData(false, 503, "EMAIL_ATTACHMENT_SCANNER_UNAVAILABLE", "attachment")]
    [InlineData(true, 500, "EMAIL_SERVICE_ERROR", "attachment")]
    [InlineData(false, 500, "EMAIL_SERVICE_ERROR", "unknown")]
    [InlineData(true, 503, "EMAIL_REPOSITORY_ERROR", "result-known")]
    [InlineData(false, 503, "EMAIL_REPOSITORY_ERROR", "result-unknown")]
    [InlineData(true, 503, "EMAIL_REPOSITORY_ERROR", "rollback")]
    public async Task ProductionHttpPreservesSanitizedCauseAndCorrelation(bool timeout, int status, string code, string scenario)
    {
        Configure();
        const string canary = "password=CANARY_SECRET; SELECT sensitive; C:\\private\\document.pdf";
        if (scenario.StartsWith("result-", StringComparison.Ordinal) || scenario == "rollback")
        {
            Exception? cause = timeout ? new TimeoutException(canary) : null;
            if (scenario == "rollback")
            {
                var diagnostic = new DatabaseOperationDiagnostics();
                diagnostic.Capture("primary-query", cause);
                diagnostic.CaptureSecondary("rollback", new InvalidOperationException(canary));
                cause = new DatabaseOperationDiagnosticException(diagnostic);
            }
            repo.Setup(r => r.ObtenerProcesoAsync("TEST", "db", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new AppResponses<RaEmailProceso?> { success = false, message = canary,
                    errors = [new EmailRepositoryDiagnostic { Cause = cause, EngineCode = 500 }] });
        }
        else
            store.Setup(s => s.DescribeAsync(reference, identity, It.IsAny<CancellationToken>()))
                .ThrowsAsync(scenario == "unknown" ? new InvalidOperationException(new string('x', 6000) + canary)
                    : timeout ? new TimeoutException(canary) : new EmailAttachmentException(code, code != "EMAIL_ATTACHMENT_SCANNER_UNAVAILABLE"));
        var logs = new HttpTestLogs();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
        builder.WebHost.UseKestrel(o => o.Listen(IPAddress.Loopback, 0));
        builder.Logging.ClearProviders().AddProvider(logs);
        builder.Services.AddControllers().AddApplicationPart(typeof(ControladorCorreo).Assembly);
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton<IServiceDespachoCorreo>(Service());
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "db" });
        claims.Setup(c => c.ValidateClaim<string>("emp")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "2" });
        builder.Services.AddSingleton(claims.Object);
        await using var app = builder.Build();
        app.Use((http, next) => { http.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("uid", "9")], "fixture")); return next(http); });
        app.UseAuthorization(); app.MapControllers();
        await app.StartAsync();
        try
        {
            var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            using var client = new HttpClient { BaseAddress = new Uri(address) };
            using var response = await client.PostAsJsonAsync("/api/correo/enviar", Request());
            Assert.Equal(status, (int)response.StatusCode);
            var serialized = await response.Content.ReadAsStringAsync();
            var body = await response.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>();
            Assert.False(body!.success);
            using var json = System.Text.Json.JsonDocument.Parse(serialized);
            // AppError preserves its existing serialized shape; deserialize using the shared type for Code.
            Assert.Contains(code, serialized);
            var repositoryResult = scenario.StartsWith("result-", StringComparison.Ordinal) || scenario == "rollback";
            Assert.Equal(repositoryResult ? "catalogs" : "attachments", body.meta!.Metadata!["Stage"]!.ToString());
            Assert.False(string.IsNullOrWhiteSpace(body.meta.Metadata["Operation"]!.ToString()));
            Assert.False(string.IsNullOrWhiteSpace(body.meta.Metadata["TechnicalDetail"]!.ToString()));
            if (scenario is "unknown" or "result-unknown")
                Assert.False(body.meta.Metadata.ContainsKey("TechnicalCode"));
            else
                Assert.Equal(timeout ? "EMAIL_DEPENDENCY_TIMEOUT" : code, body.meta.Metadata["TechnicalCode"]!.ToString());
            if (scenario == "rollback")
                Assert.Equal("1", body.meta.Metadata["SecondaryFailureCount"]!.ToString());
            Assert.Equal(scenario == "attachment" && !timeout
                ? "La solicitud de correo no cumple las validaciones requeridas."
                : "No fue posible completar la solicitud.", body.message);
            var publicError = System.Text.Json.JsonSerializer.Deserialize<AppError>(
                json.RootElement.GetProperty("errors")[0].GetRawText(),
                new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
            Assert.Equal(code, publicError!.Code);
            Assert.False(string.IsNullOrWhiteSpace(publicError.UserMessage));
            Assert.False(string.IsNullOrWhiteSpace(body.meta.RequestId));
            Assert.Contains(logs.Messages, m => m.Contains(body.meta.RequestId, StringComparison.Ordinal));
            Assert.DoesNotContain("CANARY_SECRET", serialized + string.Join("\n", logs.Messages));
            Assert.DoesNotContain("C:\\private", serialized + string.Join("\n", logs.Messages));
            Assert.DoesNotContain("SELECT sensitive", serialized + string.Join("\n", logs.Messages));
            Assert.DoesNotContain(new string('x', 200), serialized + string.Join("\n", logs.Messages));
            queue.VerifyNoOtherCalls();
        }
        finally { await app.StopAsync(); }
    }

    private sealed class HttpTestLogs : ILoggerProvider
    {
        public System.Collections.Concurrent.ConcurrentBag<string> Messages { get; } = [];
        public ILogger CreateLogger(string categoryName) => new Writer(Messages);
        public void Dispose() { }
        private sealed class Writer(System.Collections.Concurrent.ConcurrentBag<string> messages) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
                => messages.Add(formatter(state, exception));
        }
    }
}
