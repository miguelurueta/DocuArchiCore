using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Text.Json;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Models.Models.Email;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EmailContractsTests
{
    public static TheoryData<Type, string> EmailModelTables => new()
    {
        { typeof(RaEmailConfiguracionEmpresa), "ra_email_configuracion_empresa" },
        { typeof(RaEmailProveedor), "ra_email_proveedor" },
        { typeof(RaEmailTipoEnvio), "ra_email_tipo_envio" },
        { typeof(RaEmailEstadoCatalogo), "ra_email_estado_catalogo" },
        { typeof(RaEmailProceso), "ra_email_proceso" },
        { typeof(RaEmailOutbox), "ra_email_outbox" },
        { typeof(RaEmailIdempotencia), "ra_email_idempotencia" },
        { typeof(RaEmailEstado), "ra_email_estado" },
        { typeof(RaEmailDlq), "ra_email_dlq" },
        { typeof(RaEmailEvidenciaCertificada), "ra_email_evidencia_certificada" }
    };

    [Fact]
    public void EmailQueueMessageV1_serializes_stable_traceability_fields()
    {
        var message = new EmailQueueMessageV1
        {
            IdEmailOutbox = 123,
            MessageId = "msg-123",
            CorrelationId = "corr-123",
            CodigoProceso = "LOGIN_OTP",
            EntidadNegocio = "usuarios",
            IdEntidadNegocio = "42",
            NumeroRadicado = string.Empty,
            ReferenciaFuncional = "usuario:42",
            ProveedorEnvio = "AZURE_ACS",
            TipoEnvio = "NORMAL",
            RequiereCertificado = 0,
            CreatedAtUtc = new DateTime(2026, 6, 18, 12, 0, 0, DateTimeKind.Utc)
        };

        var json = JsonSerializer.Serialize(message);

        Assert.Contains("\"MessageId\":\"msg-123\"", json);
        Assert.Contains("\"CorrelationId\":\"corr-123\"", json);
        Assert.Contains("\"CodigoProceso\":\"LOGIN_OTP\"", json);
        Assert.Contains("\"ReferenciaFuncional\":\"usuario:42\"", json);
    }

    [Fact]
    public void Core_email_request_contract_serializes_recipients()
    {
        var request = new SolicitudEnvioCorreoDto
        {
            CodigoProceso = "LOGIN_OTP",
            EntidadNegocio = "usuarios",
            IdEntidadNegocio = "42",
            CorrelationId = "corr-123",
            IdempotencyKey = "otp-usuario-42-intento-123",
            FromEmail = "no-reply@example.com",
            To = new[] { new CorreoDestinatarioDto { Email = "user@example.com", Name = "User" } },
            Subject = "OTP",
            TextBody = "123456"
        };

        var json = JsonSerializer.Serialize(request);

        Assert.Contains("\"CodigoProceso\":\"LOGIN_OTP\"", json);
        Assert.Contains("\"To\":[", json);
        Assert.Equal("MiApp.DTOs.DTOs.Email.Core", typeof(SolicitudEnvioCorreoDto).Namespace);
    }

    [Fact]
    public void RequestCanOmitSenderAndCannotSelectCompanyInBody()
    {
        const string json = """
            {"CodigoProceso":"TEST","EntidadNegocio":"test","IdEntidadNegocio":"1","CorrelationId":"c",
             "IdempotencyKey":"k","To":[{"Email":"to@example.com"}],"Subject":"Test","TextBody":"Body","IdEmpresa":99}
            """;
        var request = JsonSerializer.Deserialize<SolicitudEnvioCorreoDto>(json)!;
        Assert.Null(request.FromEmail);
        Assert.Null(typeof(SolicitudEnvioCorreoDto).GetProperty("IdEmpresa"));
    }

    [Theory]
    [MemberData(nameof(EmailModelTables))]
    public void Email_models_declare_table_and_key_contracts(Type modelType, string expectedTable)
    {
        var table = modelType.GetCustomAttribute<TableAttribute>();
        var key = modelType.GetProperties().SingleOrDefault(property =>
            property.GetCustomAttribute<KeyAttribute>() is not null);

        Assert.NotNull(table);
        Assert.Equal(expectedTable, table!.Name);
        Assert.NotNull(key);
    }
}
