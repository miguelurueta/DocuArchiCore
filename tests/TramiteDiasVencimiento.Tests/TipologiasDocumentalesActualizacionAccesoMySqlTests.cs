using System.Data;
using Dapper;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionAccesoMySqlTests
{
    [DockerRequiredFact]
    public async Task Workflow_real_acredita_tarea_en_ambos_estados_propietario_contexto_y_relacion_documental()
    {
        await using var fixture = await Fixture.CrearAsync();
        foreach (var seleccionada in new[] { false, true })
        {
            await fixture.Documental.ExecuteAsync("UPDATE estados_tarea_workflow SET FECHA_SELECCION=@Fecha", new { Fecha = seleccionada ? DateTime.Today : (DateTime?)null });
            using var td = fixture.Documental.BeginTransaction();
            using var tw = fixture.Workflow.BeginTransaction();
            var resultado = await fixture.Servicio("WORKFLOW").AutorizarDocumentoAsync(Solicitud("WORKFLOW"), 123, fixture.Documental, td, fixture.Workflow, tw, default);
            Assert.Equal(93, resultado.Actor.UsuarioGestionId);
            Assert.Equal(71, resultado.Actor.UsuarioModuloId);
            Assert.Equal(177, resultado.Contexto.IdTareaWorkflow);
            Assert.Equal(12, resultado.Contexto.IdRutaWorkflow);
            Assert.Equal(3, resultado.Contexto.IdTramite);
            Assert.True(resultado.Contexto.EsEntrante);
            Assert.Equal(123, resultado.Documento.Documento.IdDocumento);
            Assert.Equal(456, resultado.Documento.Inventario.IdRegistroProduccionDocumental);
            if (seleccionada) await fixture.ComprobarBloqueoAsync("UPDATE estados_tarea_workflow SET Id_Usuario=72 WHERE id_Estado=2",
                "UPDATE remit_dest_interno SET Relacion_Workflow=72 WHERE Id_Remit_Dest_Int=93");
            tw.Rollback(); td.Rollback();
        }
        await fixture.Documental.ExecuteAsync("UPDATE estados_tarea_workflow SET Id_Usuario=NULL, ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=71");
        using (var td = fixture.Documental.BeginTransaction())
        using (var tw = fixture.Workflow.BeginTransaction())
        {
            Assert.Equal(71, (await fixture.Servicio("WORKFLOW").AutorizarDocumentoAsync(Solicitud("WORKFLOW"), 123, fixture.Documental, td, fixture.Workflow, tw, default)).Actor.UsuarioModuloId);
            tw.Rollback(); td.Rollback();
        }
        await fixture.Documental.ExecuteAsync("UPDATE estados_tarea_workflow SET Id_Usuario=72, ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=71");
        await fixture.ComprobarRechazoAsync("WORKFLOW", "TIPDOC-UPD-ACCESS-DENIED");
        await fixture.Documental.ExecuteAsync("UPDATE estados_tarea_workflow SET Id_Usuario=71, ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0; UPDATE gab_sintetico SET ENLASE='RAD-AJENO'");
        await fixture.ComprobarRechazoAsync("WORKFLOW", "TIPDOC-UPD-DOCUMENT-NOT-FOUND");
        await fixture.Documental.ExecuteAsync("UPDATE gab_sintetico SET ENLASE='RAD-SINTETICO'; UPDATE configuracion_listado_ruta SET Nombre_Campo='TRAMITE;libre'");
        await fixture.ComprobarRechazoAsync("WORKFLOW", "TIPDOC-UPD-CONFIGURATION-INVALID");
        await fixture.Documental.ExecuteAsync("UPDATE configuracion_listado_ruta SET Nombre_Campo='TRAMITE'; ALTER TABLE grupos_workflow ENGINE=MyISAM");
        await fixture.ComprobarRechazoAsync("WORKFLOW", "TIPDOC-UPD-CONFIGURATION-INVALID");
        await fixture.Documental.ExecuteAsync("ALTER TABLE grupos_workflow ENGINE=InnoDB; ALTER TABLE estados_tarea_workflow DROP COLUMN ID_USUARIO_WORKFLOW_FLUJO_TRABAJO");
        using (var td = fixture.Documental.BeginTransaction())
        using (var tw = fixture.Workflow.BeginTransaction())
        {
            var causa = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Servicio("WORKFLOW").AutorizarDocumentoAsync(Solicitud("WORKFLOW"), 123, fixture.Documental, td, fixture.Workflow, tw, default));
            Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", causa.Codigo);
            Assert.Equal("1054", causa.CodigoTecnico);
            Assert.IsType<MySqlException>(causa.InnerException);
            tw.Rollback(); td.Rollback();
        }
        Assert.Equal(45, await fixture.Documental.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico"));
        Assert.Equal(0, await fixture.Documental.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
    }

    [DockerRequiredFact]
    public async Task Radicacion_real_distingue_actor_direccion_multiplicidad_y_documento_ajeno_sin_fallback_WF()
    {
        await using var fixture = await Fixture.CrearAsync();
        using (var td = fixture.Documental.BeginTransaction())
        {
            var resultado = await fixture.Servicio("RADICACION").AutorizarDocumentoAsync(Solicitud("RADICACION"), 123, fixture.Documental, td, null, null, default);
            Assert.Equal(81, resultado.Actor.UsuarioModuloId);
            Assert.Null(resultado.Actor.AliasWorkflow);
            Assert.Null(resultado.Contexto.IdTareaWorkflow);
            Assert.Equal(3, resultado.Contexto.IdTramite);
            Assert.True(resultado.Contexto.EsEntrante);
            await fixture.ComprobarBloqueoAsync("UPDATE ra_rad_estados_modulo_radicacion SET id_usuario_radicado=82 WHERE id_estado=1");
            td.Rollback();
        }
        await fixture.Documental.ExecuteAsync("INSERT INTO ra_rad_estados_modulo_radicacion VALUES (2,'RAD-SINTETICO',81,4)");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-CONTEXT-AMBIGUOUS");
        using (var td = fixture.Documental.BeginTransaction())
        {
            var saliente = await fixture.Servicio("RADICACION").AutorizarDocumentoAsync(Solicitud("RADICACION", "saliente"), 123, fixture.Documental, td, null, null, default);
            Assert.Equal(4, saliente.Contexto.IdTramite);
            Assert.False(saliente.Contexto.EsEntrante);
            td.Rollback();
        }
        await fixture.Documental.ExecuteAsync("INSERT INTO ra_rad_estados_modulo_radicacion VALUES (3,'RAD-SINTETICO',81,4)");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-CONTEXT-AMBIGUOUS", "saliente");
        await fixture.Documental.ExecuteAsync("DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado>1; UPDATE ra_rad_estados_modulo_radicacion SET id_usuario_radicado=82");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-ACCESS-DENIED");
        await fixture.Documental.ExecuteAsync("UPDATE ra_rad_estados_modulo_radicacion SET id_usuario_radicado=81; UPDATE remit_dest_interno SET Relacion_Id_Usuario_Radicacion=82");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-ACCESS-DENIED");
        await fixture.Documental.ExecuteAsync("UPDATE remit_dest_interno SET Relacion_Id_Usuario_Radicacion=81; UPDATE tipo_doc_entrante SET tipo_tramite_entrante_saliente=NULL WHERE id_Tipo_Doc_Entrante=3");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-CONFIGURATION-INVALID");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-CONFIGURATION-INVALID", "entrante");
        await fixture.Documental.ExecuteAsync("UPDATE tipo_doc_entrante SET tipo_tramite_entrante_saliente=1 WHERE id_Tipo_Doc_Entrante=3; UPDATE gab_sintetico SET ENLASE='RAD-AJENO'");
        await fixture.ComprobarRechazoAsync("RADICACION", "TIPDOC-UPD-DOCUMENT-NOT-FOUND");
        Assert.Equal(45, await fixture.Documental.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico"));
        Assert.Equal(0, await fixture.Documental.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
    }

    private static ActualizarTipologiaWorkflowRadicacionRequestDto Solicitud(string contexto, string? tipo = null) => new()
    {
        Contexto = contexto, NombreGabinete = "gab_sintetico", IdTipologiaDocumental = 45,
        IdTareaWf = contexto == "WORKFLOW" ? 177 : null, Radicado = contexto == "RADICACION" ? "RAD-SINTETICO" : null, Tipo = tipo
    };

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly MySqlContainer _contenedor;
        public MySqlConnection Documental { get; }
        public MySqlConnection Workflow { get; }
        private readonly DapperCrudEngine _motor;

        private Fixture(MySqlContainer contenedor, MySqlConnection documental, MySqlConnection workflow)
        {
            _contenedor = contenedor; Documental = documental; Workflow = workflow;
            var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
            fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
            _motor = new DapperCrudEngine(fabrica.Object);
        }

        public AutorizacionActualizacionTipologiaService Servicio(string contexto) => new(
            TipologiasDocumentalesActualizacionAutorizacionTests.Usuario(contexto == "WORKFLOW" ? "wf.documentos.cambiar-tipologia" : "ra.documentos.cambiar-tipologia"),
            new ContextoActualizacionTipologiaRepository(_motor), new DocumentoInventarioTipologiaRepository(_motor));

        public async Task ComprobarRechazoAsync(string contexto, string codigo, string? tipo = null)
        {
            using var td = Documental.BeginTransaction();
            using var tw = contexto == "WORKFLOW" ? Workflow.BeginTransaction() : null;
            var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Servicio(contexto).AutorizarDocumentoAsync(Solicitud(contexto, tipo), 123, Documental, td, contexto == "WORKFLOW" ? Workflow : null, tw, default));
            Assert.Equal(codigo, fallo.Codigo);
            tw?.Rollback(); td.Rollback();
        }

        public async Task ComprobarBloqueoAsync(params string[] actualizaciones)
        {
            using var participante = new MySqlConnection(_contenedor.GetConnectionString());
            await participante.OpenAsync();
            await participante.ExecuteAsync("SET SESSION innodb_lock_wait_timeout=1");
            foreach (var actualizacion in actualizaciones)
            {
                var fallo = await Assert.ThrowsAsync<MySqlException>(() => participante.ExecuteAsync(actualizacion));
                Assert.Equal(1205, fallo.Number);
            }
        }

        public static async Task<Fixture> CrearAsync()
        {
            var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
            MySqlConnection? documental = null;
            MySqlConnection? workflow = null;
            try
            {
                using var limite = new CancellationTokenSource(TimeSpan.FromMinutes(3));
                await contenedor.StartAsync(limite.Token);
                documental = new MySqlConnection(contenedor.GetConnectionString());
                workflow = new MySqlConnection(contenedor.GetConnectionString());
                await documental.OpenAsync(limite.Token); await workflow.OpenAsync(limite.Token);
                var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
                foreach (var archivo in new[] { "schema.sql", "seed.sql", "autorizacion-schema.sql" })
                    await documental.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, archivo)));
                return new(contenedor, documental, workflow);
            }
            catch
            {
                if (workflow is not null) await workflow.DisposeAsync();
                if (documental is not null) await documental.DisposeAsync();
                await contenedor.DisposeAsync();
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            await Workflow.DisposeAsync(); await Documental.DisposeAsync(); await _contenedor.DisposeAsync();
        }
    }
}
