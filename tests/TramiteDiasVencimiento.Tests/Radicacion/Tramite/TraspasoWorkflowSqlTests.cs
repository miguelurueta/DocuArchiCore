using Dapper;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    private static async Task<AltaRadicacionActivoUnicoMySqlTests.Fixture> PrepararTraspasoSqlAsync(bool respuesta)
    {
        var sql = await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
        try
        {
            await sql.Db.ExecuteAsync(EsquemaIdentidadYTarea485);
            await sql.Db.ExecuteAsync("""
                ALTER TABLE tipo_doc_entrante ADD estado_tipo_documento INT DEFAULT 1, ADD tipo_tramite INT DEFAULT 1;
                UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=1,requiere_respuesta=@respuesta;
                ALTER TABLE ra_registro_general_radicacion CHANGE fixture_id id_registro_general_radicado BIGINT AUTO_INCREMENT;
                ALTER TABLE ra_registro_general_radicacion CHANGE nombre_plantilla Nombre_plantilla_radicado TEXT, CHANGE consecutivo Consecutivo_Rad TEXT;
                ALTER TABLE DAT_ADIC_TARTEST ADD RADICADO VARCHAR(100);
                ALTER TABLE ESTADOS_TAREA_WORKFLOW ADD id_Estado BIGINT AUTO_INCREMENT PRIMARY KEY;
                """, new { respuesta = respuesta ? 1 : 0 });
            return sql;
        }
        catch { await sql.DisposeAsync(); throw; }
    }

    private static Task<AppResponses<RegistroTareaWorkflowResultDto>> ConfirmarTraspasoSqlAsync(
        AltaRadicacionActivoUnicoMySqlTests.Fixture sql, RegistrarRadicacionEntranteResponseDto alta,
        DatabaseOperationDiagnostics diagnostico, int radicador = 55)
    {
        var da = new RaRadEstadosModuloRadicacionR(Mock.Of<MiApp.Repository.DataAccess.IDapperCrudEngine>(), sql.Fabrica);
        var wf = new RegistroRadicadoTareaWorkflowRepository(sql.Fabrica);
        return da.ConfirmarTraspasoAutomaticoWorkflowAsync("DA",100,alta.ReturnRegistraRadicacion.IdRadicado,302,
            "plantilla_prueba",alta.ReturnRegistraRadicacion.ConsecutivoRadicado,radicador,1,
            async esperada => { var diagnosticoWf=new DatabaseOperationDiagnostics(); var tarea=await wf.RegistrarTareaWorkflowSinSeleccionAsync(1,"TEST",1,null,18,901,0,0,0,0,0,0,
                [new RelacionCamposRutaWorklflowDto { NombreCampoPlantilla="Consecutivo_Rad",NombreCampoRuta="RADICADO",
                    DatoCampoPlantilla=alta.ReturnRegistraRadicacion.ConsecutivoRadicado,TipoCampoRuta="VARCHAR",DimensionCampoRuta="100" }],
                DateTime.Now,"WF",diagnosticoWf,esperada); diagnosticoWf.ThrowIfFailed(); return tarea; },diagnostico);
    }

    [BaseLocalRadicacionFact]
    public async Task TraspasoWorkflowSql_ConcurrenciaRecuperaUnaTareaSinEstadoDaNiSeleccion()
    {
        await using var sql=await PrepararTraspasoSqlAsync(true);
        var alta=await sql.RadicarAsync(55,100,true,1);
        Assert.True(alta.success,alta.message);
        Assert.Equal(0,alta.data.ReturnRegistraRadicacion.IdEstadoRadicado);
        Assert.Equal(4,await sql.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        var resultados=await Task.WhenAll(Enumerable.Range(0,4).Select(async _=>{var d=new DatabaseOperationDiagnostics();var r=await ConfirmarTraspasoSqlAsync(sql,alta.data,d);Assert.True(r.success,d.Cause?.ToString()??r.message);return r;}));
        Assert.All(resultados,r=>Assert.True(r.success,r.message));
        Assert.Single(resultados.Select(r=>r.data.idTareaWorkflow).Distinct());
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM inicio_tareas_workflow"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        Assert.Equal(resultados[0].data.idTareaWorkflow,await sql.Db.ExecuteScalarAsync<long>("SELECT ID_TAREA_WF FROM ra_respuesta_radicado"));
        var estado=await sql.Db.QuerySingleAsync<(int Usuario,int Actividad,int Marcador,DateTime? Seleccion)>(
            "SELECT Id_Usuario,Id_Actividad,ESTADO_ACTIVIDA_MODULO_RAD,FECHA_SELECCION FROM estados_tarea_workflow");
        Assert.Equal((901,18,0,(DateTime?)null),estado);
        // Una operación posterior de Workflow no debe impedir recuperar el vínculo inicial.
        await sql.Db.ExecuteAsync("INSERT INTO estados_tarea_workflow(Inicio_Tareas_Workflow_id_Tarea,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,Id_Usuario,Id_Actividad,ESTADO_ACTIVIDA_MODULO_RAD) SELECT id_Tarea,1,999,999,0 FROM inicio_tareas_workflow");
        Assert.True((await ConfirmarTraspasoSqlAsync(sql,alta.data,new())).success);
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM inicio_tareas_workflow"));
    }

    [BaseLocalRadicacionFact]
    public async Task TraspasoWorkflowSql_FalloDaDespuesDelCommitWorkflowRecuperaLaMismaTarea()
    {
        await using var sql=await PrepararTraspasoSqlAsync(true);
        var alta=await sql.RadicarAsync(55,100,true,1); Assert.True(alta.success,alta.message);
        await sql.Db.ExecuteAsync("CREATE TRIGGER fallo_traspaso BEFORE UPDATE ON ra_respuesta_radicado FOR EACH ROW INSERT INTO fallo_inyectado_tabla_ausente VALUES(1)");
        var diagnostico=new DatabaseOperationDiagnostics();
        Assert.False((await ConfirmarTraspasoSqlAsync(sql,alta.data,diagnostico)).success);
        Assert.True(diagnostico.Failed); Assert.NotNull(diagnostico.Cause);
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM inicio_tareas_workflow"));
        var tarea=await sql.Db.ExecuteScalarAsync<long>("SELECT id_Tarea FROM inicio_tareas_workflow");
        Assert.Equal(4,await sql.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT IFNULL(ID_TAREA_WF,0) FROM ra_respuesta_radicado"));
        await sql.Db.ExecuteAsync("DROP TRIGGER fallo_traspaso");
        var recuperada=await ConfirmarTraspasoSqlAsync(sql,alta.data,new());
        Assert.True(recuperada.success,recuperada.message); Assert.Equal(tarea,recuperada.data.idTareaWorkflow);
        Assert.Equal(1,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM inicio_tareas_workflow"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
    }

    [BaseLocalRadicacionFact]
    public async Task TraspasoWorkflowSql_SinRespuestaNoLaInventaYRechazaPropietarioAjeno()
    {
        await using var sql=await PrepararTraspasoSqlAsync(false);
        var alta=await sql.RadicarAsync(55,100,false,1); Assert.True(alta.success,alta.message);
        Assert.False((await ConfirmarTraspasoSqlAsync(sql,alta.data,new(),99)).success);
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM inicio_tareas_workflow"));
        var d=new DatabaseOperationDiagnostics(); Assert.True((await ConfirmarTraspasoSqlAsync(sql,alta.data,d)).success,d.Cause?.ToString());
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
        Assert.Equal(0,await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
    }
}
