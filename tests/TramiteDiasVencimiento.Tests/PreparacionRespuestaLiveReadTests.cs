using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.Firmas;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.GestionCorrespondencia.PlantillaValidacion.SolicitaCorreoElectronicoRemitente;
using MiApp.Repository.Repositorio.GestionCorrespondencia.TiposRespuesta;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Xunit;
using Microsoft.AspNetCore.TestHost;

namespace TramiteDiasVencimiento.Tests;

// Solo lecturas de Development. Identidad controlada por el harness, datos/consultas/servicio reales.
// No sustituye E2E con login/JWT, ni certifica Production o una versión aprobada del documento.
public sealed class PreparacionRespuestaLiveReadTests
{
    [Fact]
    public async Task ConsultaReal_SinEscriturasYConReferenciaEstable()
    {
        var connectionString = Environment.GetEnvironmentVariable("SCRUM472_READ_CONNECTION");
        Assert.False(string.IsNullOrWhiteSpace(connectionString), "Configurar SCRUM472_READ_CONNECTION para lectura real autorizada; no ejecutar como prueba simulada.");
        var workflowConnection = Environment.GetEnvironmentVariable("SCRUM472_WORKFLOW_READ_CONNECTION");
        Assert.False(string.IsNullOrWhiteSpace(workflowConnection), "Configurar SCRUM472_WORKFLOW_READ_CONNECTION para acreditar la asignacion vigente sin usar conexiones implicitas.");
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            { ["DbEngine"] = "mysql", ["ConnectionStrings:MySqlConnection_DA"] = connectionString,
                ["ConnectionStrings:MySqlConnection_WF"] = workflowConnection }).Build();
        var factory = new DbConnectionFactoryImpl(config);
        using var connection = await factory.GetOpenConnectionAsync("DA");
        // Únicamente identificadores de un contexto existente consistente; nunca imprimir datos de la fila.
        var candidate = await connection.QueryFirstOrDefaultAsync<ContextoReal>("""
            SELECT r.ID_RESPUESTA_RADICADO AS Respuesta, r.ID_TAREA_WF AS Tarea,
                   u.id_Remit_Dest_Int AS Usuario, u.Empresa_Gestion_Documental_id_empresa AS Empresa
            FROM ra_respuesta_radicado r
            INNER JOIN remit_dest_interno u ON u.id_Remit_Dest_Int = r.ID_REMIT_DEST_INT
            INNER JOIN system_plantilla_radicado p ON p.id_Plantilla=r.system_plantilla_radicado_id_plantilla
            WHERE r.ID_TAREA_WF > 0 AND r.ID_RUTA_WF > 0 AND r.RADICADO IS NOT NULL
              AND u.Estado_Usuario=1 AND u.estado_usuario_para_gestion_respuesta=1
              AND u.Areas_Dep_Radicacion_id_Areas_Dep=r.ID_AREA
              AND u.Empresa_Gestion_Documental_id_empresa=p.EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA
              AND p.Estado_Plantilla=1
            ORDER BY r.ID_RESPUESTA_RADICADO DESC LIMIT 1
            """);
        Assert.NotNull(candidate);
        var crud = new DapperCrudEngine(factory);
        var read = new PreparacionRespuestaRepository(crud);
        var service = new PreparacionRespuestaService(read,
            new SolicitaCorreoElectronicoRemitenteRepository(factory, NullLogger<SolicitaCorreoElectronicoRemitenteRepository>.Instance),
            new SolicitaListaFirmasAutorizadasDocumentoRepository(crud, NullLogger<SolicitaListaFirmasAutorizadasDocumentoRepository>.Instance),
            new SolicitaListaTiposRespuestaRepository(crud, NullLogger<SolicitaListaTiposRespuestaRepository>.Instance),
            new PoliticaPreparacionRespuesta(), NullLogger<PreparacionRespuestaService>.Instance,
            new WorkflowPreviewIdentityRepository(crud, new MySqlWorkflowDatabaseDialect()),
            new WorkflowTaskPreviewRepository(crud, new MySqlWorkflowDatabaseDialect()));
        var actor = new ActorPreparacion(candidate.Usuario, candidate.Empresa, "DA", true) { AliasWorkflow = "WF" };
        var before = await connection.QuerySingleAsync<byte[]>("SELECT MD5(CONCAT_WS('|', ID_TAREA_WF, ID_RUTA_WF, ID_REMIT_DEST_INT, ID_AREA, COALESCE(UPDATED_AT,''))) FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=@respuesta", new { candidate.Respuesta });
        var response = await service.Preparar(candidate.Respuesta, candidate.Tarea, actor, "read-only-472");
        Assert.True(response.success, "Lectura real falló: " + response.message + "; operación: " + response.meta?.Metadata?.GetValueOrDefault("Operation"));
        Assert.NotNull(response.data);
        Assert.False(response.data.PuedeConfirmar);
        Assert.True(response.data.CorreoPrincipal.SoloLectura);
        var second = await service.Preparar(candidate.Respuesta, candidate.Tarea, actor, "read-only-472-second");
        Assert.True(second.success);
        Assert.Equal(response.data.ReferenciaPreparacion, second.data!.ReferenciaPreparacion);
        var after = await connection.QuerySingleAsync<byte[]>("SELECT MD5(CONCAT_WS('|', ID_TAREA_WF, ID_RUTA_WF, ID_REMIT_DEST_INT, ID_AREA, COALESCE(UPDATED_AT,''))) FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=@respuesta", new { candidate.Respuesta });
        Assert.Equal(before, after);
        var denied = await service.Preparar(candidate.Respuesta, candidate.Tarea, actor with { EmpresaId = -1 }, "read-only-472-denied");
        Assert.False(denied.success);
        Assert.Null(denied.data);
        // Serializar el contrato real en memoria, sin conservar correo/nombre/radicado en resultados.
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(response));
        var data = json.RootElement.GetProperty("data");
        Assert.True(data.TryGetProperty("referenciaPreparacion", out _));
        Assert.False(data.TryGetProperty("adjuntos", out _));
        using var host = await new PreparacionHarness().Host(service, actor);
        var http = await host.GetTestClient().GetAsync($"/api/gestion-correspondencia/respuestas/{candidate.Respuesta}/preparacion?idTareaWf={candidate.Tarea}");
        Assert.Equal(System.Net.HttpStatusCode.OK, http.StatusCode);
        using var httpJson = JsonDocument.Parse(await http.Content.ReadAsStringAsync());
        Assert.Equal(response.data.ReferenciaPreparacion,
            httpJson.RootElement.GetProperty("data").GetProperty("referenciaPreparacion").GetString());
        // Ausencia de plantilla/configuración es distinguible sin cambiar el consumidor legacy.
        var emailRepo = new SolicitaCorreoElectronicoRemitenteRepository(factory, NullLogger<SolicitaCorreoElectronicoRemitenteRepository>.Instance);
        var diagnostic = new DatabaseOperationDiagnostics();
        var detailed = await emailRepo.SolicitaCorreoElectronicoRemitenteAsync(int.MaxValue, int.MaxValue, "DA", diagnostic);
        var legacy = await emailRepo.SolicitaCorreoElectronicoRemitenteAsync(int.MaxValue, int.MaxValue, "DA");
        Assert.True(detailed.success);
        Assert.False(diagnostic.Failed);
        Assert.Equal("configuration_missing", detailed.meta!.Status);
        Assert.Equal("empty", legacy.meta!.Status);
    }

    private sealed class ContextoReal
    {
        public long Respuesta { get; set; }
        public long Tarea { get; set; }
        public int Usuario { get; set; }
        public int Empresa { get; set; }
    }
}
