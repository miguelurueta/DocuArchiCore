using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using Moq;
using Xunit;

public sealed class CertifiedPreparationUnitTests
{
    [Theory]
    [InlineData("provider")]
    [InlineData("type")]
    [InlineData("flag")]
    [InlineData("state")]
    [InlineData("attempt")]
    [InlineData("company")]
    [InlineData("attachments")]
    [InlineData("parent")]
    [InlineData("message")]
    [InlineData("context")]
    [InlineData("remote")]
    [InlineData("pdf")]
    [InlineData("legal-date")]
    [InlineData("empty")]
    public async Task InvalidPreparationIsRejectedBeforeEngine(string mutation)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var outbox = Outbox();
        var evidence = Evidence(outbox);
        switch (mutation)
        {
            case "provider": outbox.ProveedorEnvio = "AZURE_ACS"; break;
            case "type": outbox.TipoEnvio = "NORMAL"; break;
            case "flag": outbox.RequiereCertificado = 0; break;
            case "state": outbox.EstadoEnvio = "ENVIO_INCIERTO"; break;
            case "attempt": outbox.Intento = int.MaxValue; break;
            case "company": outbox.IdempotencyKey = "arbitrary-key"; break;
            case "attachments": outbox.CantidadAdjuntos = 1; break;
            case "parent": evidence.IdEmailOutbox++; break;
            case "message": evidence.MessageId = "other"; break;
            case "context": evidence.CodigoProceso = "other"; break;
            case "remote": evidence.CertimailMessageId = "invented-remote-id"; break;
            case "pdf": evidence.RutaAcusePdf = "not-yet-created.pdf"; break;
            case "legal-date": evidence.FechaEstampadoLegal = DateTime.UtcNow; break;
            case "empty": evidence.DestinatarioCertificado = ""; break;
        }
        var result = await Repository(engine.Object).PrepararEnvioCertificadoAtomicoAsync(outbox, [evidence],
            "PUBLICADO", outbox.Intento, "fixture");
        Assert.False(result.success);
        Assert.Equal("EMAIL_CERTIFIED_PREPARATION_INVALID", Assert.IsAssignableFrom<AppError>(Assert.Single(result.errors!)).Code);
        engine.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UnsupportedEngineFailsClosedWithoutTransportOrSql()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var outbox = Outbox();
        var result = await Repository(engine.Object).PrepararEnvioCertificadoAtomicoAsync(outbox, [Evidence(outbox)],
            outbox.EstadoEnvio, 0, "fixture");
        Assert.False(result.success);
        Assert.Equal("EMAIL_CERTIFIED_TRANSACTION_UNAVAILABLE", Assert.IsAssignableFrom<AppError>(Assert.Single(result.errors!)).Code);
        engine.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public async Task WinnerAndLostClaimKeepDistinctResults(int affected, bool won)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var atomic = engine.As<IDapperPreparacionCertificada>();
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        atomic.Setup(e => e.PrepararEvidenciasCertificadasAtomicoAsync(It.IsAny<QueryOptions>(),
            It.IsAny<IReadOnlyList<QueryOptions>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new QueryResult<int> { Success = true, Data = [affected] });
        var outbox = Outbox();
        var result = await Repository(engine.Object).PrepararEnvioCertificadoAtomicoAsync(outbox, [Evidence(outbox)],
            outbox.EstadoEnvio, 0, "fixture");
        Assert.True(result.success);
        Assert.Equal(won, result.data);
        Assert.Equal("PUBLICADO", outbox.EstadoEnvio);
        Assert.Equal(0, outbox.Intento);
        atomic.Verify(e => e.PrepararEvidenciasCertificadasAtomicoAsync(
            It.Is<QueryOptions>(q => q.DefaultAlias == "fixture" && !q.EnableAudit),
            It.Is<IReadOnlyList<QueryOptions>>(q => q.Count == 1 && q[0].DefaultAlias == "fixture" && !q[0].EnableAudit),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(409, "EMAIL_CERTIFIED_EVIDENCE_CONFLICT")]
    [InlineData(412, "EMAIL_CERTIFIED_SCHEMA_UNSUPPORTED")]
    [InlineData(500, "EMAIL_CERTIFIED_PREPARATION_FAILED")]
    public async Task EngineFailureDoesNotExposeDiagnostic(int code, string expected)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var atomic = engine.As<IDapperPreparacionCertificada>();
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        atomic.Setup(e => e.PrepararEvidenciasCertificadasAtomicoAsync(It.IsAny<QueryOptions>(),
            It.IsAny<IReadOnlyList<QueryOptions>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new QueryResult<int> { Success = false, ErrorCode = code, Message = "SECRET_CANARY_SQL" });
        var outbox = Outbox();
        var result = await Repository(engine.Object).PrepararEnvioCertificadoAtomicoAsync(outbox, [Evidence(outbox)],
            outbox.EstadoEnvio, 0, "fixture");
        Assert.False(result.success);
        Assert.Equal(expected, Assert.IsAssignableFrom<AppError>(Assert.Single(result.errors!)).Code);
        Assert.DoesNotContain("SECRET_CANARY_SQL", System.Text.Json.JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task PriorCancellationDoesNotTouchEngine()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var outbox = Outbox();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Repository(engine.Object)
            .PrepararEnvioCertificadoAtomicoAsync(outbox, [Evidence(outbox)], outbox.EstadoEnvio, 0, "fixture", new(true)));
        engine.VerifyNoOtherCalls();
    }

    private static RepositorioCorreo Repository(IDapperCrudEngine engine) => new(engine, NullLogger<RepositorioCorreo>.Instance);

    internal static RaEmailOutbox Outbox(int id = 1, string message = "preparation-test") => new()
    {
        IdEmailOutbox = id, MessageId = message, CorrelationId = "correlation-test", FromEmail = "sender@example.invalid",
        ToEmails = "[\"recipient@example.invalid\"]", Subject = "Synthetic persistence test", TextBody = "No transport",
        ProveedorEnvio = "CERTIMAIL", TipoEnvio = "CERTIFICADO", RequiereCertificado = 1, EstadoEnvio = "PUBLICADO",
        Intento = 0, Estado = 1, IdempotencyKey = "email:empresa:1:" + Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(message)))
    };

    internal static RaEmailEvidenciaCertificada Evidence(RaEmailOutbox outbox, string recipient = "recipient@example.invalid") => new()
    {
        IdEmailOutbox = outbox.IdEmailOutbox, MessageId = outbox.MessageId, CorrelationId = outbox.CorrelationId,
        DestinatarioOriginal = recipient, DestinatarioCertificado = recipient, Estado = 1, EstadoEvidencia = "PENDIENTE"
    };
}
