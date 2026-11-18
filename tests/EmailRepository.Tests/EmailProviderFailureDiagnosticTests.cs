using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Azure;
using Azure.Core;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MiApp.Services.Service.Email.Attachments;
using Moq;
using Xunit;

public sealed class EmailProviderFailureDiagnosticTests
{
    private const string Canary = "CANARY_PASSWORD_BODY_SQL_PRIVATE_PATH";

    [Theory]
    [InlineData(400)] [InlineData(401)] [InlineData(403)] [InlineData(429)] [InlineData(500)]
    public async Task AzureStatusIsPersistedAndLoggedWithoutChangingQuarantineOrResending(int status)
    {
        var error = new RequestFailedException(status, Canary, Canary, new IOException(Canary));
        var fixture = new Fixture();
        fixture.Provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>())).ThrowsAsync(error);
        var first = await fixture.Handler().ProcesarAsync(fixture.Message, 1, "test", default);
        Assert.False(first.Confirmar); Assert.True(first.EnviarDlq);
        Assert.Equal("provider_outcome_unknown", first.Codigo);
        Assert.Equal("ENVIO_INCIERTO", fixture.Row.EstadoEnvio);
        Assert.Equal("EMAIL_PROVIDER_OUTCOME_UNKNOWN", fixture.Row.ErrorCode);
        var diagnostic = fixture.Diagnostic();
        Assert.Equal("RequestFailedException", diagnostic.ExceptionType);
        Assert.Equal(status, diagnostic.HttpStatus);
        Assert.Contains("HttpStatus=" + status, fixture.Logger.Text);
        Assert.DoesNotContain(Canary, fixture.Row.ErrorMessage! + fixture.Logger.Text);
        Assert.Null(fixture.Logger.RawException);
        Assert.InRange(fixture.Row.ErrorMessage!.Length, 1, 1024);
        Assert.Equal(24601, fixture.Logger.EventId);
        Assert.True((await fixture.Handler().ProcesarAsync(fixture.Message, 2, "test", default)).EnviarDlq);
        fixture.Provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void WrappedHttpAndDnsFailuresPreserveBothSignals()
    {
        var error = new Exception(Canary, new HttpRequestException(Canary,
            new SocketException((int)SocketError.HostNotFound), HttpStatusCode.BadGateway));
        var diagnostic = EmailProviderFailureDiagnostic.FromException(error);
        Assert.Equal("Exception", diagnostic.ExceptionType);
        Assert.Equal("SocketException", diagnostic.CauseType);
        Assert.Equal(502, diagnostic.HttpStatus);
        Assert.Equal("HostNotFound", diagnostic.SocketCode);
        Assert.DoesNotContain(Canary, JsonSerializer.Serialize(diagnostic));
    }

    [Theory]
    [InlineData(0)] [InlineData(-1)] [InlineData(600)]
    public void InvalidHttpStatusIsNotPresentedAsAnHttpResponse(int status)
        => Assert.Null(EmailProviderFailureDiagnostic.FromException(new RequestFailedException(status, Canary)).HttpStatus);

    [Theory]
    [InlineData("8d7cb684-c761-4e87-8635-ef14506c4a65", true)]
    [InlineData(Canary, false)]
    public void OnlyUuidRequestIdsAreProjectedAndResponseBodyIsExcluded(string requestId, bool accepted)
    {
        using var response = new DiagnosticResponse(requestId);
        var error = new RequestFailedException(response);
        var diagnostic = EmailProviderFailureDiagnostic.FromException(error);
        Assert.Equal(403, diagnostic.HttpStatus);
        Assert.Equal(accepted ? requestId : null, diagnostic.RequestId);
        Assert.DoesNotContain(Canary, JsonSerializer.Serialize(diagnostic));
    }

    [Fact]
    public void UnknownExceptionTypeAndAggregateChildrenAreBoundedAndSanitized()
    {
        var unknown = EmailProviderFailureDiagnostic.FromException(new CANARY_PASSWORD_BODY_SQL_PRIVATE_PATH());
        Assert.Equal("OtherException", unknown.ExceptionType);
        var nested = new AggregateException(Canary, new Exception(Canary),
            new WebException(Canary, WebExceptionStatus.NameResolutionFailure),
            new RequestFailedException(401, Canary));
        var result = EmailProviderFailureDiagnostic.FromException(nested);
        Assert.Equal(401, result.HttpStatus);
        Assert.Equal("NameResolutionFailure", result.TransportCode);
        Exception deep = new RequestFailedException(403, Canary);
        for (var i = 0; i < 40; i++) deep = new Exception(Canary, deep);
        Assert.Null(EmailProviderFailureDiagnostic.FromException(deep).HttpStatus);
        Assert.DoesNotContain(Canary, JsonSerializer.Serialize(unknown) + JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task DependencyInjectionSelectsLoggerConstructor()
    {
        var fixture = new Fixture();
        fixture.Provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(403, Canary));
        var services = new ServiceCollection();
        services.AddSingleton(fixture.Repository.Object);
        services.AddSingleton(fixture.Resolver);
        services.AddSingleton<ILogger<ProcesadorMensajeCorreo>>(fixture.Logger);
        services.AddSingleton<IOptions<EmailQueueOptions>>(Options.Create(new EmailQueueOptions { MaxRetries = 3 }));
        services.AddSingleton<IEmailAttachmentStore>(Mock.Of<IEmailAttachmentStore>());
        services.AddSingleton<IOptions<EmailAttachmentOptions>>(Options.Create(new EmailAttachmentOptions()));
        services.AddScoped<ProcesadorMensajeCorreo>();
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        await using var scope = provider.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<ProcesadorMensajeCorreo>();
        Assert.True((await handler.ProcesarAsync(fixture.Message, 1, "test", default)).EnviarDlq);
        Assert.Contains("HttpStatus=403", fixture.Logger.Text);
    }

    [Fact]
    public async Task BrokenLoggerDoesNotPreventDurableQuarantine()
    {
        var fixture = new Fixture(); fixture.Logger.Throw = true;
        fixture.Provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(403, Canary));
        Assert.True((await fixture.Handler().ProcesarAsync(fixture.Message, 1, "test", default)).EnviarDlq);
        Assert.Equal(403, fixture.Diagnostic().HttpStatus);
    }

    [Fact]
    public async Task FailedQuarantineWriteNeverAcknowledgesOrAuthorizesDlq()
    {
        var fixture = new Fixture { FailQuarantine = true };
        fixture.Provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(401, Canary));
        var result = await fixture.Handler().ProcesarAsync(fixture.Message, 1, "test", default);
        Assert.False(result.Confirmar); Assert.False(result.EnviarDlq);
        Assert.Equal("ENVIANDO", fixture.Row.EstadoEnvio);
        Assert.Contains("HttpStatus=401", fixture.Logger.Text);
    }

    [Fact]
    public async Task CancellationRemainsCancellationAndOnlyLogsControlledMetadata()
    {
        var fixture = new Fixture(); using var cancellation = new CancellationTokenSource();
        fixture.Provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .Returns(() => { cancellation.Cancel(); return Task.FromException<EmailProviderResult>(new OperationCanceledException(Canary, cancellation.Token)); });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Handler().ProcesarAsync(fixture.Message, 1, "test", cancellation.Token));
        Assert.Equal("ENVIANDO", fixture.Row.EstadoEnvio);
        Assert.Contains("OperationCanceledException", fixture.Logger.Text);
        Assert.DoesNotContain(Canary, fixture.Logger.Text);
        Assert.Null(fixture.Logger.RawException);
    }

    private sealed class Fixture
    {
        public readonly Mock<IRepositorioCorreo> Repository = new(MockBehavior.Strict);
        public readonly Mock<IEmailProvider> Provider = new(MockBehavior.Strict);
        private readonly Mock<IEmailProviderResolver> resolver = new(MockBehavior.Strict);
        public IEmailProviderResolver Resolver => resolver.Object;
        public readonly Collector Logger = new();
        public bool FailQuarantine;
        public RaEmailOutbox Row = new() { IdEmailOutbox = 42, MessageId = "diagnostic-message", CorrelationId = "diagnostic-correlation",
            EstadoEnvio = "PUBLICADO", ProveedorEnvio = "AZURE_ACS", Estado = 1 };
        public EmailQueueMessageV1 Message => new() { IdEmailOutbox = 42, MessageId = Row.MessageId, CorrelationId = Row.CorrelationId, ProveedorEnvio = "AZURE_ACS" };
        public Fixture()
        {
            Repository.Setup(r => r.ObtenerOutboxPorIdAsync(42, "test", It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => new AppResponses<RaEmailOutbox?> { success = true, data = Copy(Row) });
            Repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
                .ReturnsAsync((RaEmailOutbox value, string expected, int attempt, string alias, CancellationToken ct) => {
                    var changed = Row.EstadoEnvio == expected && Row.Intento == attempt && !(FailQuarantine && value.EstadoEnvio == "ENVIO_INCIERTO");
                    if (changed) Row = Copy(value);
                    return new AppResponses<bool> { success = true, data = changed };
                });
            resolver.Setup(r => r.Resolve("AZURE_ACS")).Returns(Provider.Object);
        }
        public ProcesadorMensajeCorreo Handler() => new(Repository.Object, resolver.Object,
            Options.Create(new EmailQueueOptions { MaxRetries = 3 }), null, null, Logger);
        public EmailProviderFailureDiagnostic Diagnostic() => JsonSerializer.Deserialize<EmailProviderFailureDiagnostic>(Row.ErrorMessage!.Split("Diagnostic=", 2)[1])!;
        private static RaEmailOutbox Copy(RaEmailOutbox row) => JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(row))!;
    }
    private sealed class CANARY_PASSWORD_BODY_SQL_PRIVATE_PATH : Exception { }
    private sealed class Collector : ILogger<ProcesadorMensajeCorreo>
    {
        public string Text = ""; public Exception? RawException; public int EventId; public bool Throw;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { if (Throw) throw new IOException(Canary); Text += formatter(state, exception); RawException = exception; EventId = id.Id; }
    }
    private sealed class DiagnosticResponse(string requestId) : Response
    {
        public override int Status => 403;
        public override string ReasonPhrase => "Forbidden";
        public override Stream? ContentStream { get; set; }
        public override string ClientRequestId { get; set; } = Canary;
        public override void Dispose() { ContentStream?.Dispose(); }
        protected override bool ContainsHeader(string name) => name == "x-ms-request-id";
        protected override IEnumerable<HttpHeader> EnumerateHeaders() => [new("x-ms-request-id", requestId)];
        protected override bool TryGetHeader(string name, out string value) { value = requestId; return ContainsHeader(name); }
        protected override bool TryGetHeaderValues(string name, out IEnumerable<string> values) { values = [requestId]; return ContainsHeader(name); }
    }
}
