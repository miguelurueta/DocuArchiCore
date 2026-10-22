using System.Text.Json;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteDetailDiagnosticTests
{
    [Theory]
    [InlineData(1054, "Una columna requerida")]
    [InlineData(1146, "Una tabla requerida")]
    [InlineData(1044, "rechazó el acceso")] [InlineData(1045, "rechazó el acceso")]
    [InlineData(1142, "rechazó el acceso")] [InlineData(1143, "rechazó el acceso")]
    [InlineData(1062, "unicidad")] [InlineData(1451, "integridad")]
    [InlineData(1452, "integridad")] [InlineData(1406, "capacidad")]
    [InlineData(1205, "concurrencia")] [InlineData(1213, "concurrencia")]
    public void Diagnostic_ClassifiesProviderNumberWithoutReadingItsMessage(int number, string expected)
    {
        var failure = new ExpedienteDetailReadException("read-expediente", ExpedienteDetailTestFixture.Provider(number));
        var actual = ExpedienteDetailDiagnostic.From(failure);
        Assert.Contains(expected, actual.TechnicalDetail);
        Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, JsonSerializer.Serialize(actual));
        Assert.Equal("EXPEDIENTE_DETAIL_QUERY_FAILED", actual.TechnicalCode);
        Assert.Equal(actual.TechnicalDetail, ExpedienteDetailDiagnostic.From(new ExpedienteDetailReadException(
            "read-expediente", ExpedienteDetailTestFixture.Provider(number, "different secret text"))).TechnicalDetail);
    }

    [Theory]
    [InlineData("read-expediente", "read", "EXPEDIENTE_DETAIL_QUERY_FAILED")]
    [InlineData("resolve-organization", "relation", "EXPEDIENTE_DETAIL_ORGANIZATION_FAILED")]
    [InlineData("map-detail", "mapping", "EXPEDIENTE_DETAIL_MAPPING_FAILED")]
    [InlineData("unknown-private-sentinel", "read", "EXPEDIENTE_DETAIL_TECHNICAL_FAILURE")]
    public async Task Service_ReportsSafeActualContextWithStablePublicContract(string operation, string stage, string technicalCode)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        var repository = new Mock<IExpedienteRepository>();
        repository.Setup(x => x.GetByIdAsync(648, "da")).ThrowsAsync(new ExpedienteDetailReadException(operation,
            new IOException("password=" + ExpedienteDetailTestFixture.Secret)));
        var result = await fixture.Service(repository.Object).GetByIdAsync(648, "da", "req-detail");
        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_READ_FAILED", result.message);
        var json = JsonSerializer.Serialize(result);
        Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, json);
        using var document = JsonDocument.Parse(json);
        Assert.Equal("EXPEDIENTE_READ_FAILED", document.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal("No fue posible consultar el expediente.", document.RootElement.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal(stage, result.meta!.Metadata!["Stage"]);
        Assert.Equal(technicalCode, result.meta.Metadata["TechnicalCode"]);
        var entry = Assert.Single(fixture.Capture.Entries);
        Assert.Null(entry.Exception);
        Assert.Equal("req-detail", entry.Fields["RequestId"]);
        Assert.Equal(141, entry.Fields["UsuarioId"]);
        Assert.Equal(stage, entry.Fields["Stage"]);
        Assert.Equal(technicalCode, entry.Fields["TechnicalCode"]);
        Assert.Equal("EXPEDIENTE_READ_FAILED", entry.Fields["ErrorCode"]);
        Assert.Equal("error", entry.Fields["MetaStatus"]);
        Assert.True((double)entry.Fields["DurationMs"]! >= 0);
        Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, entry.Message);
    }

    public static IEnumerable<object[]> SensitiveInputs() => new[]
    {
        "password=detail-private-sentinel", "Server=detail-private-sentinel;User Id=private;Password=private",
        "Authorization: Bearer detail-private-sentinel", "Cookie: detail-private-sentinel", "C:\\detail-private-sentinel\\file.xml",
        @"\\server\detail-private-sentinel\file", "/opt/detail-private-sentinel/document", "SELECT name FROM detail-private-sentinel",
        " at detail-private-sentinel.Main() in /etc/private:line 1", "Documento detalle detail-private-sentinel persona",
        new string('x', 500) + "password=detail-private-sentinel", "", new string('x', 5000)
    }.Select(value => new object[] { value });

    [Theory] [MemberData(nameof(SensitiveInputs))]
    public async Task Service_ProjectsBeforeTruncationAndDoesNotLeakCauseToLogger(string sensitive)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Intercept = _ => new(false, [], Cause: new InvalidOperationException(sensitive, new IOException(sensitive)));
        var result = await fixture.Service().GetByIdAsync(648, "da", "safe-detail-id");
        Assert.False(result.success);
        Assert.InRange(((string)result.meta!.Metadata!["TechnicalDetail"]!).Length, 1, 300);
        Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, JsonSerializer.Serialize(result));
        Assert.DoesNotContain(new string('x', 300), JsonSerializer.Serialize(result));
        var entry = Assert.Single(fixture.Capture.Entries);
        Assert.Null(entry.Exception);
        Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, JsonSerializer.Serialize(entry.Fields));
        Assert.DoesNotContain(new string('x', 300), entry.Message);
    }

    [Fact]
    public async Task Service_UnknownCauseDoesNotInferProviderCauseFromRawText()
    {
        using var fixture = new ExpedienteDetailTestFixture();
        var repository = new Mock<IExpedienteRepository>();
        repository.Setup(x => x.GetByIdAsync(648, "da")).ThrowsAsync(new Exception("Unknown column SELECT " + ExpedienteDetailTestFixture.Secret));
        fixture.User.SetupGet(x => x.UsuarioIdInt).Throws(new Exception("identity-" + ExpedienteDetailTestFixture.Secret));
        var result = await fixture.Service(repository.Object).GetByIdAsync(648, "da", "safe-id");
        Assert.Equal("EXPEDIENTE_DETAIL_TECHNICAL_FAILURE", result.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("No fue posible completar la lectura del expediente.", result.meta.Metadata["TechnicalDetail"]);
        Assert.False(Assert.Single(fixture.Capture.Entries).Fields.ContainsKey("UsuarioId"));
    }

    [Fact]
    public async Task Service_EmptyFailedResultKeepsKnownOperationWithoutInventingCause()
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Intercept = _ => new(false, []);
        var result = await fixture.Service().GetByIdAsync(648, "da", "safe-id");
        Assert.Equal("EXPEDIENTE_DETAIL_QUERY_FAILED", result.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("No fue posible consultar los datos del expediente.", result.meta.Metadata["TechnicalDetail"]);
    }

    [Theory]
    [InlineData(0, "EXPEDIENTE_ID_INVALID")]
    [InlineData(-1, "EXPEDIENTE_ID_INVALID")]
    [InlineData(999, "EXPEDIENTE_NOT_FOUND")]
    public async Task Service_ControlledFailuresDoNotReceiveTechnicalMetadata(int id, string code)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Intercept = _ => new(true, []);
        var result = await fixture.Service().GetByIdAsync(id, "da", "safe-id");
        Assert.Equal(code, result.message);
        Assert.Null(result.meta!.Metadata);
        Assert.Empty(fixture.Capture.Entries);
        Assert.Equal(id > 0 ? 1 : 0, fixture.Queries.Count);
    }
}
