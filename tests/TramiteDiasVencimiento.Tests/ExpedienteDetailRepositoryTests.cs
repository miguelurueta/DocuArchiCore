using System.Reflection;
using System.Text.Json;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteDetailRepositoryTests
{
    [Fact]
    public async Task Detail_ProjectsEveryFieldAndUsesCatalogTypeAuthenticatedAliasAndId()
    {
        using var fixture = new ExpedienteDetailTestFixture();
        var result = (await fixture.Repository().GetByIdAsync(648, "authorized-alias"))!;
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result));
        var expected = new Dictionary<string, object?>
        {
            ["temaExpediente"] = "Tema uno", ["asuntoExpediente"] = "Asunto dos", ["observacionExpediente"] = "Observación tres",
            ["nombreSolicitante"] = "Solicitante sintético", ["identificacionSolicitante"] = "fixture-solicitante",
            ["paginasDigitalizadas"] = 43, ["documentosElectronicos"] = 47, ["idExpediente"] = 648,
            ["codigoUnico"] = "Lectura sintética", ["nombreExpediente"] = "Lectura sintética", ["aliasExpediente"] = "alias independiente",
            ["estadoExpediente"] = 1, ["estadoPublico"] = 2, ["idTipoExpediente"] = 7, ["idTipoUnidadDocumental"] = 11,
            ["idInstrumento"] = 13, ["idCiclo"] = 17, ["idFondo"] = 19, ["idOrganigrama"] = 53, ["idArea"] = 23,
            ["idSerie"] = 29, ["idSubSerie"] = 31, ["fechaExtremaInicial"] = "2025-02-03T00:00:00",
            ["fechaExtremaFinal"] = "2025-08-09T00:00:00", ["numeroFolios"] = 37,
            ["nombreResponsable"] = "Responsable sintético", ["identificacionResponsable"] = "fixture-responsable",
            ["idUnidadConservacion"] = 41, ["fechaRetencionGestion"] = "2027-02-03T00:00:00",
            ["fechaRetencionCentral"] = "2037-02-03T00:00:00",
            ["rowVersion"] = ExpedienteRowVersionCodec.Encode(ExpedienteDetailTestFixture.Date)
        };
        Assert.Equal(31, json.RootElement.EnumerateObject().Count());
        foreach (var (name, value) in expected)
            Assert.Equal(JsonSerializer.SerializeToElement(value).GetRawText(), json.RootElement.GetProperty(name).GetRawText());
        Assert.All(fixture.Queries, query => Assert.Equal("authorized-alias", query.DefaultAlias));
        var read = fixture.Queries[0];
        Assert.Equal(648, read.Filters["ID_EXPEDIENTE"]);
        Assert.Equal(1, read.Limit);
        Assert.Contains("RA_TIP_EXPE_ID_TIPO_EXPEDIENTE AS IdTipoExpediente", read.Columns);
        Assert.DoesNotContain("TIPO_EXPEDIENTE AS IdTipoExpediente", read.Columns);
        Assert.Contains("TIPO_UNIDAD_ID_TIPO AS IdUnidadConservacion", read.Columns);
        Assert.DoesNotContain(read.Columns, column => column.StartsWith("UNIDAD_CONSERVACION_ID_UNIDAD_CONSERVACION"));
        Assert.Contains("fecha_registro AS FechaRegistro", read.Columns);
        Assert.Equal(2, fixture.Queries.Count);
        fixture.Engine.VerifyAll();
        fixture.Engine.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public async Task Detail_PublicStateComesFromPersistence(int state)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Row["EstadoPublico"] = state;
        Assert.Equal(state, (await fixture.Repository().GetByIdAsync(648, "da"))!.EstadoPublico);
    }

    [Fact]
    public async Task Detail_PreservesNullableFieldsAndNoDateMeansNoVersion()
    {
        using var fixture = new ExpedienteDetailTestFixture();
        foreach (var property in fixture.Row.Keys.ToArray())
            if (property is not ("IdExpediente" or "CodigoUnico" or "EstadoExpediente" or "EstadoPublico" or "PaginasDigitalizadas" or "DocumentosElectronicos"))
                fixture.Row[property] = null;
        var result = (await fixture.Repository().GetByIdAsync(648, "da"))!;
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result));
        foreach (var field in json.RootElement.EnumerateObject())
            if (field.Name is not ("idExpediente" or "codigoUnico" or "estadoExpediente" or "estadoPublico" or "paginasDigitalizadas" or "documentosElectronicos"))
                Assert.Equal(JsonValueKind.Null, field.Value.ValueKind);
        Assert.False(ExpedienteRowVersionCodec.TryDecode(result.RowVersion, out _));
        Assert.Single(fixture.Queries);
    }

    [Theory]
    [InlineData("")] [InlineData("  ")] [InlineData("línea\nsegunda\táé")]
    public async Task Detail_DoesNotNormalizePersistedText(string value)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Row["TemaExpediente"] = value;
        Assert.Equal(value, (await fixture.Repository().GetByIdAsync(648, "da"))!.TemaExpediente);
    }

    [Theory]
    [InlineData("single", 53)] [InlineData("duplicates", 53)]
    [InlineData("absent", null)] [InlineData("ambiguous", null)] [InlineData("invalid", null)]
    public async Task Organization_SharedReadsOnlyAcceptOneDistinctPositiveId(string scenario, int? expected)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Organizations = scenario switch
        {
            "duplicates" => [53, 53], "absent" => [], "ambiguous" => [53, 59],
            "invalid" => [null, 0, -1], _ => [53]
        };
        var detail = (await fixture.Repository().GetByIdAsync(648, "da"))!;
        var edit = (await fixture.WriteRepository().GetForEditAsync(648, "da", CancellationToken.None))!;
        Assert.Equal(expected, detail.IdOrganigrama);
        Assert.Equal(detail.IdOrganigrama, edit.IdOrganigrama);
        Assert.Equal(detail.RowVersion, ExpedienteRowVersionCodec.Encode(edit.FechaRegistro!.Value));
        foreach (var query in fixture.Queries.Where(query => query.TableName == "areas_depart_radicacion"))
        {
            Assert.Equal(23, query.Filters["Codigo_Area"]);
            Assert.Equal("DISTINCT Registro_Organigrama_Id_Organigrama AS IdOrganigrama", query.RawSelect);
            Assert.Contains("AND Registro_Organigrama_Id_Organigrama > 0", query.RawConditions);
            Assert.Equal(2, query.Limit);
        }
    }

    [Fact]
    public async Task Detail_NoRowRemainsNotFoundAndDoesNotResolveOrganization()
    {
        using var fixture = new ExpedienteDetailTestFixture();
        fixture.Intercept = _ => new(true, []);
        Assert.Null(await fixture.Repository().GetByIdAsync(999, "da"));
        Assert.Single(fixture.Queries);
    }

    [Theory]
    [InlineData("query-throw", "read", "read-expediente")]
    [InlineData("query-result", "read", "read-expediente")]
    [InlineData("query-message-only", "read", "read-expediente")]
    [InlineData("relation-throw", "relation", "resolve-organization")]
    [InlineData("relation-result", "relation", "resolve-organization")]
    [InlineData("mapping", "mapping", "map-detail")]
    public async Task Detail_PreservesPrincipalAndActualBoundary(string scenario, string stage, string operation)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        var principal = new IOException(ExpedienteDetailTestFixture.Secret);
        if (scenario == "mapping") fixture.Row["EstadoPublico"] = null;
        fixture.Intercept = query =>
        {
            var selected = scenario.StartsWith("query") ? query.TableName == "expediente_archivo" : query.TableName == "areas_depart_radicacion";
            if (!selected || scenario == "mapping")
                return query.TableName == "expediente_archivo" ? new(true, [fixture.Row]) : new(true, [new() { ["IdOrganigrama"] = 53 }]);
            return scenario.EndsWith("throw") ? new(false, [], Throw: principal)
                : new(false, [], Cause: scenario == "query-message-only" ? null : principal, ErrorMessage: ExpedienteDetailTestFixture.Secret);
        };
        var failure = await Assert.ThrowsAsync<ExpedienteDetailReadException>(() => fixture.Repository().GetByIdAsync(648, "da"));
        Assert.Equal(stage, failure.Stage);
        Assert.Equal(operation, failure.Operation);
        if (scenario != "mapping")
        {
            Assert.Contains(ExpedienteDetailTestFixture.Secret, failure.InnerException!.Message);
            if (scenario != "query-message-only") Assert.Same(principal, failure.InnerException);
        }
    }

    [Theory]
    [InlineData(0)] [InlineData(1234560)]
    public void CodecFacade_PreservesTicksAndStrictValidation(int subsecondTicks)
    {
        var date = ExpedienteDetailTestFixture.Date.AddTicks(subsecondTicks);
        var before = new byte[8];
        System.Buffers.Binary.BinaryPrimitives.WriteInt64BigEndian(before, date.Ticks);
        var legacy = Convert.ToBase64String(before).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        Assert.Equal(legacy, ExpedienteRowVersionCodec.Encode(date));
        Assert.Equal(legacy, ExpedienteRowVersionTokenCodec.Encode(date));
        Assert.True(ExpedienteRowVersionCodec.TryDecode(legacy, out var decoded));
        Assert.Equal(date.Ticks, decoded.Ticks);
        Assert.Equal(DateTimeKind.Unspecified, decoded.Kind);
        foreach (var invalid in new[] { "", "private", "638958404967890000", legacy + "=" })
            Assert.False(ExpedienteRowVersionCodec.TryDecode(invalid, out _));
    }
}
