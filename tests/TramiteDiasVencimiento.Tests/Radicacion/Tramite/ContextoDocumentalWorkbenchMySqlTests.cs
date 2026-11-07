using Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ContextoDocumentalWorkbenchMySqlTests
{
    [BaseLocalRadicacionFact]
    public async Task ContextoWorkbench_MysqlAltaActivoYTomaConservanClaveDireccionYCatalogoDeLaMismaClasificacion()
    {
        await using var fixture=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
        var db=fixture.Db;
        await db.ExecuteAsync("""
            ALTER TABLE system_plantilla_radicado ADD util_estado_pendiente_rad INT DEFAULT 1;
            ALTER TABLE tipo_doc_entrante ADD Descripcion_Doc VARCHAR(60) DEFAULT 'Tramite propio',
                ADD id_gabinete INT DEFAULT 7,ADD nombre_gabinete_workflow VARCHAR(60) DEFAULT 'Gabinete propio',
                ADD tipo_tramite INT DEFAULT 1,ADD nombre_tramite VARCHAR(60) DEFAULT 'Tramite propio',ADD id_ruta INT DEFAULT 9,
                ADD ID_WF_FLUJOS_TRABAJO INT DEFAULT 0,ADD ID_RA_WF_GRUPOS_WORKFLOW_TRAMITE INT DEFAULT 0,
                ADD codigo_gabinete_workflow INT DEFAULT 7,ADD activo_modulo_respuesta INT DEFAULT 0;
            INSERT INTO tipo_doc_entrante(id_Tipo_Doc_Entrante,system_plantilla_radicado_id_plantilla,util_tipo_modulo_envio,requiere_respuesta)
                VALUES(303,100,3,0);
            CREATE TABLE tipo_doc_series(Id_Tipo_Doc_Series INT PRIMARY KEY,Descripcion_Documento VARCHAR(60));
            INSERT INTO tipo_doc_series VALUES(44,'Documento primero'),(45,'Documento segundo');
            CREATE TABLE ra_dig_tipos_docum_lista_chequeo(tipo_doc_entrante_id_Tipo_Doc_Entrante INT,
                tipo_doc_saliente_id_Tip_Doc_Saliente INT,tipo_doc_series_Id_Tipo_Doc_Series INT,OBLIGATORIO INT,UNICO INT);
            INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES(302,NULL,44,1,1),(303,NULL,45,0,0);
            """);
        var alta=await fixture.RadicarAsync(55,100);
        Assert.True(alta.success);
        var idEstado=alta.data.ReturnRegistraRadicacion.IdEstadoRadicado;
        Assert.True(idEstado>0);
        Assert.Equal(302,alta.data.ContextoDocumental!.IdTipoTramite);
        Assert.Equal(1,alta.data.TipoPlantillaId);
        Assert.Null(alta.data.IdTareaWorkflow);
        var engine=new DapperCrudEngine(fixture.Fabrica);
        var activoRepo=new RadicacionPendienteEstadoActivoRepository(engine);
        var activo=Assert.Single((await activoRepo.SolicitaEstadoActivo(100,55,"DA")).data);
        Assert.Equal(302,activo.id_tipo_tramite);
        Assert.Equal(1,activo.tipo_plantilla_radicado);
        Assert.Equal(idEstado,activo.id_estado_radicado);
        var enviado=await new EnviarRadicadoPendienteRepository(engine).EnviaPendiente(idEstado,100,55,"DA");
        Assert.True(enviado.success);Assert.Equal(1,enviado.data);
        var tomaRepo=new TomarRadicadoPendienteRepository(engine,fixture.Fabrica);
        var pendiente=await tomaRepo.SolicitaRegistro(idEstado,"DA");
        Assert.True(pendiente.success);
        Assert.Equal(302,pendiente.data.IdTipoDocEntrante);
        Assert.Equal(1,pendiente.data.IdTipoTramite);
        Assert.Equal(1,pendiente.data.TipoPlantillaRadicado);
        var tomado=await tomaRepo.TomaPendiente(idEstado,100,55,(long?)null,"DA");
        Assert.True(tomado.success);Assert.Equal(1,tomado.data);
        Assert.Equal(302,Assert.Single((await activoRepo.SolicitaEstadoActivo(100,55,"DA")).data).id_tipo_tramite);
        var tipologias=new SolicitaListaTipologiasDocumentalesRepository(engine,NullLogger<SolicitaListaTipologiasDocumentalesRepository>.Instance);
        Assert.Equal(44,Assert.Single(await tipologias.SolicitaDetallePorTramiteAsync(302,true,"DA","ctx-302")).Id);
        Assert.Equal(45,Assert.Single(await tipologias.SolicitaDetallePorTramiteAsync(303,true,"DA","ctx-303")).Id);
        Assert.Equal(2,await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM tipo_doc_entrante WHERE tipo_tramite=1"));
        Assert.Equal(1,await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
        Assert.Equal(1,await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
    }

    [BaseLocalRadicacionFact]
    public async Task ContextoWorkbench_MysqlModalidadWorkflowDirectoNoFabricaEstadoNiContextoRadicacion()
    {
        await using var fixture=await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
        var alta=await fixture.RadicarAsync(55,100,moduloEnvio:1);
        Assert.True(alta.success);
        Assert.Equal(0,alta.data.ReturnRegistraRadicacion.IdEstadoRadicado);
        Assert.Null(alta.data.ContextoDocumental);Assert.Null(alta.data.EstadoActual);
        Assert.False(alta.data.RequiereGestionDocumental);
        Assert.False(alta.data.TieneTramiteDocumentalActivoEstado0);
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
    }
}
