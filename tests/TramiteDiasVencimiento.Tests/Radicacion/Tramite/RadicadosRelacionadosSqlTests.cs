using Dapper;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using Moq;
using Xunit;
using Microsoft.AspNetCore.Http;
using MiApp.Repository.Repositorio.DataAccess;
using MySql.Data.MySqlClient;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    private const string EsquemaRelacionadosReal = """
        CREATE TABLE ra_entr_relacion_radicados(
          ID_RELACION INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
          ID_PLANTILLA_RADICACION_PADRE INT UNSIGNED NOT NULL,
          ID_RADICADO_PLANTILLA_PADRE INT UNSIGNED NOT NULL,
          ID_RADICADO_GENERAL_PADRE VARCHAR(120) NOT NULL,
          ID_PLANTILLA_RADICACION_HIJO INT UNSIGNED NOT NULL,
          ID_RADICADO_PLANTILLA_HIJO INT UNSIGNED NOT NULL,
          ID_RADICADO_GENERAL_HIJO VARCHAR(120) NOT NULL,
          UNIQUE KEY relacion_unica(ID_PLANTILLA_RADICACION_PADRE,ID_RADICADO_GENERAL_PADRE,ID_PLANTILLA_RADICACION_HIJO,ID_RADICADO_GENERAL_HIJO)
        ) ENGINE=InnoDB
        """;

    private static async Task<Fixture> PrepararServicioRelacionadoSqlAsync(AltaRadicacionActivoUnicoMySqlTests.Fixture sql)
    {
        var fx=await PrepararFixtureConSqlExpedienteAsync(sql,0);
        await sql.Db.ExecuteAsync(EsquemaRelacionadosReal);
        var configuracion=await fx.ConfiguracionPlantillaService.Object.SolicitaConfiguracionPlantillaAsync(100,1,"DA");
        fx.ConfiguracionPlantillaService.Setup(r=>r.SolicitaConfiguracionPlantillaAsync(100,It.IsAny<int>(),"DA")).ReturnsAsync(configuracion);
        fx.ConfiguracionPlantillaService.Invocations.Clear();
        return fx;
    }

    [BaseLocalRadicacionFact]
    public async Task RelacionadosSqlReal_CompletaIdsYGuardaConsecutivoCompletoSinDuplicar()
    {
        await using var sql=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync(habilitarSelectorEntrante: true);
        var fuente=await sql.RadicarAsync(99,100);Assert.True(fuente.success,fuente.message);
        var fx=await PrepararServicioRelacionadoSqlAsync(sql);
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo=fuente.data.ConsecutivoRadicado},new(){consecutivoRelacionadohijo=fuente.data.ConsecutivoRadicado}];
        var result=await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.True(result.success,result.message);
        var relacion=await sql.Db.QuerySingleAsync<(int Plantilla,int Padre,string ConsecutivoPadre,int PlantillaHijo,int Hijo,string ConsecutivoHijo)>(
            "SELECT ID_PLANTILLA_RADICACION_PADRE,ID_RADICADO_PLANTILLA_PADRE,ID_RADICADO_GENERAL_PADRE,ID_PLANTILLA_RADICACION_HIJO,ID_RADICADO_PLANTILLA_HIJO,ID_RADICADO_GENERAL_HIJO FROM ra_entr_relacion_radicados");
        Assert.Equal(100,relacion.Plantilla);Assert.Equal(result.data.ReturnRegistraRadicacion.IdRadicado,relacion.Padre);
        Assert.Equal(result.data.ConsecutivoRadicado,relacion.ConsecutivoPadre);
        Assert.Equal(100,relacion.PlantillaHijo);Assert.Equal(fuente.data.ReturnRegistraRadicacion.IdRadicado,relacion.Hijo);
        Assert.Equal(fuente.data.ConsecutivoRadicado,relacion.ConsecutivoHijo);
        Assert.Equal(3,await sql.Db.ExecuteScalarAsync<int>("SELECT Tipo_radicado_plantilla FROM plantilla_prueba WHERE id_Radicado=@id",new{id=relacion.Padre}));
        fx.ConfiguracionPlantillaService.Verify(r=>r.SolicitaConfiguracionPlantillaAsync(100,1,"DA"),Times.Once);
        Assert.Equal(0,request.radicadoRelacionados[0].idregistroradicadohijo);
        Assert.Equal(2,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
    }

    [BaseLocalRadicacionFact]
    public async Task RelacionadosSqlReal_RechazaReferenciaInexistenteAntesDelConsecutivo()
    {
        await using var sql=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync(habilitarSelectorEntrante: true);
        var fx=await PrepararServicioRelacionadoSqlAsync(sql);
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo="NO-EXISTE",idplantillahijo=100,idregistroradicadohijo=999}];
        var result=await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.False(result.success);
        Assert.Equal("RADICACION_RELACION_NOT_FOUND",Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_entr_relacion_radicados"));
    }

    [BaseLocalRadicacionFact]
    public async Task RelacionadosSqlReal_FalloQ04RevierteAltaYConservaReferencia()
    {
        await using var sql=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync(habilitarSelectorEntrante: true);
        var fuente=await sql.RadicarAsync(99,100);Assert.True(fuente.success);
        var fx=await PrepararServicioRelacionadoSqlAsync(sql);
        await sql.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2");
        await sql.Db.ExecuteAsync("CREATE TRIGGER fallo_relacion BEFORE INSERT ON ra_entr_relacion_radicados FOR EACH ROW INSERT INTO fallo_inyectado_relacion_ausente VALUES(1)");
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo=fuente.data.ConsecutivoRadicado}];
        var result=await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.False(result.success);Assert.Equal("RAD_TXN_Q04",Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        foreach(var tabla in new[]{"plantilla_prueba","ra_registro_general_radicacion","ra_rad_estados_modulo_radicacion"})Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM {tabla}"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_entr_relacion_radicados"));
        Assert.Empty(fx.RegistroTareaWorkflowRepository.Invocations);
    }

    [BaseLocalRadicacionFact]
    public async Task RelacionadosSqlReal_VariosHijosConservanIdentidadesYUnaRelacionPorDocumento()
    {
        await using var sql=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync(habilitarSelectorEntrante: true);
        var primero=await sql.RadicarAsync(99,100);var segundo=await sql.RadicarAsync(98,100);Assert.True(primero.success);Assert.True(segundo.success);
        var fx=await PrepararServicioRelacionadoSqlAsync(sql);
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo=primero.data.ConsecutivoRadicado},new(){consecutivoRelacionadohijo=segundo.data.ConsecutivoRadicado},new(){consecutivoRelacionadohijo=primero.data.ConsecutivoRadicado}];
        var result=await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);Assert.True(result.success,result.message);
        Assert.Equal(2,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_entr_relacion_radicados"));
        Assert.Equal(2,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(DISTINCT ID_RADICADO_PLANTILLA_HIJO) FROM ra_entr_relacion_radicados"));
        Assert.Equal(3,await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        var hijos=(await sql.Db.QueryAsync<int>("SELECT ID_RADICADO_PLANTILLA_HIJO FROM ra_entr_relacion_radicados ORDER BY ID_RADICADO_PLANTILLA_HIJO")).ToArray();
        Assert.Equal(new[]{primero.data.ReturnRegistraRadicacion.IdRadicado,segundo.data.ReturnRegistraRadicacion.IdRadicado},hijos);
    }

    [BaseLocalRadicacionFact]
    public async Task RelacionadosSqlReal_ReferenciaAmbiguaSeRechazaSinAlta()
    {
        await using var sql=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync(habilitarSelectorEntrante: true);
        var fuente=await sql.RadicarAsync(99,100);Assert.True(fuente.success);var fx=await PrepararServicioRelacionadoSqlAsync(sql);
        await sql.Db.ExecuteAsync("INSERT INTO ra_registro_general_radicacion(system_plantilla_radicado_id_plantilla,id_radicado_plantilla,nombre_plantilla,consecutivo) SELECT system_plantilla_radicado_id_plantilla,id_radicado_plantilla,nombre_plantilla,consecutivo FROM ra_registro_general_radicacion LIMIT 1");
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo=fuente.data.ConsecutivoRadicado}];
        var result=await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.Equal("RADICACION_RELACION_AMBIGUOUS",Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
    }

    [BaseLocalRadicacionFact]
    public async Task RelacionadosSqlReal_ConservaCausaProveedorSinPublicarTabla()
    {
        await using var sql=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync(habilitarSelectorEntrante: true);
        var fuente=await sql.RadicarAsync(99,100);Assert.True(fuente.success);var fx=await PrepararServicioRelacionadoSqlAsync(sql);
        await sql.Db.ExecuteAsync("ALTER TABLE plantilla_prueba RENAME TO documento_retenido");
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo=fuente.data.ConsecutivoRadicado}];
        var accessor=new HttpContextAccessor{HttpContext=new DefaultHttpContext{TraceIdentifier="relacion-sql-causa"}};
        var result=await CrearServicioConContexto(fx,accessor:accessor).RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.Equal("RADICACION_RELACION_QUERY_FAILED",Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        var diagnostico=Assert.IsType<DatabaseOperationDiagnostics>(accessor.HttpContext.Items["RadicadosRelacionadosDiagnostico"]);
        Assert.Equal(1146,Assert.IsType<MySqlException>(diagnostico.Cause).Number);
        Assert.Contains("tabla requerida",result.meta!.Metadata!["TechnicalDetail"]!.ToString());
        Assert.DoesNotContain("plantilla_prueba",System.Text.Json.JsonSerializer.Serialize(result));
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
    }
}
