using System.Data;
using System.Text.Json;
using Dapper;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteDetailMySqlFixture : IAsyncLifetime
{
    public MySqlContainer Container { get; } = new MySqlBuilder().WithImage("mysql:5.7")
        .WithDatabase("scrum429_detail").WithUsername("root").WithPassword("isolated-test-only").Build();
    public async Task InitializeAsync()
    {
        await Container.StartAsync();
        await using var db = Open(); await db.OpenAsync();
        foreach (var file in new[] { "schema.sql", "seed.sql" })
            await db.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "ExpedienteDetail", file)));
    }
    public MySqlConnection Open() => new(Container.GetConnectionString());
    public DapperCrudEngine Engine() => new(new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(Container.GetConnectionString()));
    public async Task DisposeAsync() => await Container.DisposeAsync();
}

public sealed class ExpedienteDetailMySqlTests(ExpedienteDetailMySqlFixture fixture) : IClassFixture<ExpedienteDetailMySqlFixture>
{
    [DockerRequiredFact]
    public async Task RealMysql_ReadsCompleteProjectionDifferentTypesAndSameEditVersionWithoutWrites()
    {
        await using var db = fixture.Open(); await db.OpenAsync();
        var before = JsonSerializer.Serialize(await db.QueryAsync("SELECT * FROM expediente_archivo ORDER BY ID_EXPEDIENTE"));
        var engine = fixture.Engine(); var repository = new ExpedienteRepository(engine);
        var detail = (await repository.GetByIdAsync(648, "isolated-test"))!;
        var write = new ExpedienteWriteRepository(engine, engine, new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(fixture.Container.GetConnectionString()));
        var edit = (await write.GetForEditAsync(648, "isolated-test", CancellationToken.None))!;
        var row = (IDictionary<string, object>)(await db.QueryAsync("SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE=648")).Single();
        var mapping = new Dictionary<string, string>
        {
            ["temaExpediente"]="TEMA_EXPEDIENTE",["asuntoExpediente"]="ASUNTO_EXPEDIENTE",["observacionExpediente"]="OBSERVACION_EXPEDIENTE",
            ["nombreSolicitante"]="NOMBRE_PERSONA_EXPEDIENTE",["identificacionSolicitante"]="IDENTIFICACION_PERSONA_EXPEDIENTE",
            ["paginasDigitalizadas"]="NUMERO_DIGITALIZADO_CONTENIDO",["documentosElectronicos"]="NUMERO_ELECTRONICO_CONTENIDO",
            ["idExpediente"]="ID_EXPEDIENTE",["codigoUnico"]="CODIGO_UNICO",["nombreExpediente"]="CODIGO_UNICO",
            ["aliasExpediente"]="ALEAS_EXPEDIENTE",["estadoExpediente"]="ESTADO_EXPEDIENTE",["estadoPublico"]="Estado_Publico_Sub_Expediente",
            ["idTipoExpediente"]="RA_TIP_EXPE_ID_TIPO_EXPEDIENTE",["idTipoUnidadDocumental"]="ID_TIPO_UNIDAD_DOCUMENTAL",
            ["idInstrumento"]="id_instrumento",["idCiclo"]="Id_tipos_ciclo_archivo",["idFondo"]="ID_FONDO",
            ["idArea"]="CODIGO_AREA_TRD",["idSerie"]="CODIGO_SERIE_TRD",["idSubSerie"]="CODIGO_SUB_SERIE_TRD",
            ["fechaExtremaInicial"]="FECHA_EXTREMA_INICIAL",["fechaExtremaFinal"]="FECHA_EXTREMA_FINAL",
            ["numeroFolios"]="NUMERO_FOLIOS_CONTENIDOS",["nombreResponsable"]="NOMBRE_RESPONSABLE_EXPEDIENTE",
            ["identificacionResponsable"]="IDENFICACION_RESPONSABLE_EXPEDIENTE",["idUnidadConservacion"]="TIPO_UNIDAD_ID_TIPO",
            ["fechaRetencionGestion"]="fecha_ret_gestion",["fechaRetencionCentral"]="fecha_ret_central"
        };
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(detail));
        Assert.Equal(31, json.RootElement.EnumerateObject().Count());
        foreach (var (name, column) in mapping)
            Assert.Equal(JsonSerializer.SerializeToElement(row[column]).GetRawText(), json.RootElement.GetProperty(name).GetRawText());
        Assert.Equal(99, Convert.ToInt32(row["TIPO_EXPEDIENTE"]));
        Assert.Equal(7, detail.IdTipoExpediente);
        Assert.Equal(53, detail.IdOrganigrama);
        Assert.Equal(detail.IdOrganigrama, edit.IdOrganigrama);
        Assert.Equal(MiApp.Services.Service.GestorDocumental.Expedientes.ExpedienteRowVersionCodec.Encode(edit.FechaRegistro!.Value), detail.RowVersion);
        var after = JsonSerializer.Serialize(await db.QueryAsync("SELECT * FROM expediente_archivo ORDER BY ID_EXPEDIENTE"));
        Assert.Equal(before, after);
        Assert.Equal(0, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_expediente"));
        ExpedienteDetailTestFixture.Save("mysql-projection.json", new { status="passed", properties=31, publicState=detail.EstadoPublico,
            type=detail.IdTipoExpediente, legacyType=99, sameVersionAsEdit=true, readOnly=true, mysql="5.7", transport="actual Dapper/MySQL" });
    }

    [DockerRequiredFact]
    public async Task RealMysql_PreservesNullsAndPublicZeroWithoutVersionOrOrganization()
    {
        var detail = (await new ExpedienteRepository(fixture.Engine()).GetByIdAsync(649, "isolated-test"))!;
        Assert.Equal(0, detail.EstadoPublico);
        Assert.Null(detail.IdTipoExpediente); Assert.Null(detail.IdOrganigrama); Assert.Null(detail.IdFondo);
        Assert.Null(detail.FechaExtremaInicial); Assert.Null(detail.FechaExtremaFinal);
        Assert.Null(detail.FechaRetencionGestion); Assert.Null(detail.FechaRetencionCentral);
        Assert.Null(detail.RowVersion); Assert.Null(detail.NombreResponsable); Assert.Null(detail.AliasExpediente);
        Assert.Equal(0, detail.NumeroFolios);
    }

    [DockerRequiredFact]
    public async Task RealMysql_ColumnAndRelationFailuresPreserveProviderContextAndRestoreSchema()
    {
        await using var db = fixture.Open(); await db.OpenAsync();
        using var capture = new ExpedienteDetailTestFixture();
        var service = capture.Service(new ExpedienteRepository(fixture.Engine()));
        foreach (var (table, column, replacement, definition, operation) in new[]
        {
            ("expediente_archivo","fecha_registro","missing_registration","DATETIME NULL","read-expediente"),
            ("areas_depart_radicacion","Registro_Organigrama_Id_Organigrama","missing_organization","INT UNSIGNED NOT NULL","resolve-organization")
        })
        {
            await db.ExecuteAsync($"ALTER TABLE {table} CHANGE COLUMN {column} {replacement} {definition}");
            try
            {
                var result = await service.GetByIdAsync(648, "isolated-test", "mysql-"+operation);
                Assert.False(result.success);
                Assert.Equal("EXPEDIENTE_READ_FAILED", result.message);
                Assert.Equal(operation, result.meta!.Metadata!["Operation"]);
                Assert.Contains("Una columna requerida", (string)result.meta.Metadata["TechnicalDetail"]!);
                Assert.DoesNotContain(column, JsonSerializer.Serialize(result));
                Assert.Equal(2, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM expediente_archivo"));
            }
            finally { await db.ExecuteAsync($"ALTER TABLE {table} CHANGE COLUMN {replacement} {column} {definition}"); }
        }
        Assert.True((await service.GetByIdAsync(648, "isolated-test", "mysql-restored")).success);
    }
}
