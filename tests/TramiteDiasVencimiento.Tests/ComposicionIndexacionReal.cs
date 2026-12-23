using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.DocumentExtraction;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using MiApp.Services.Service.Workflow.BandejaCorrespondencia;

namespace TramiteDiasVencimiento.Tests;

// Composición reutilizable de integración. Todas las dependencias son implementaciones productivas.
internal sealed record EscenarioIndexacionReal(SolicitudDocumentalContextIndexingService Indexador,
    SolicitudDocumentalContextService Consulta, ContextoDocumentalRadicadoService Contextos,
    SolicitudDocumentalContextIndexRepository Indices, SolicitudDocumentalContextEventRepository Eventos,
    StorageProcessingIdentityResolver Identidades, PreparacionDocumentoProcesamientoRepository Preparaciones,
    DisponibilidadPersistidaProcesamientoService Disponibilidad, IHttpContextAccessor Http, SolicitudDocumentalExtractionService Extraccion);

internal static class ComposicionIndexacionReal
{
    internal static EscenarioIndexacionReal CrearEscenarioIndexacionReal(IConfiguration configuracion, ClaimsPrincipal actor, string scope, bool habilitarPreparacion)
    {
        var conexiones = new DbConnectionFactoryImpl(configuracion, "DA"); var motor = new DapperCrudEngine(conexiones);
        var http = new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = actor } };
        var actual = new CurrentUserService(http);
        var workflow = new WorkflowInboxContextResolverService(new RemitDestInternoR(new EntidadBuilder(), motor), new UsuarioWorkflowR(motor),
            new SolicitaEstructuraRutaWorkflowRepository(motor), new GruposWorkflowR(motor), new SolicitaConfiguracionListaUsuarioWorkflowRepository(motor), actual);
        var contextoRepository = new ContextoDocumentalRepository(motor);
        var contextos = new ContextoDocumentalRadicadoService([new RadicacionContextResolver(contextoRepository),
            new WorkflowContextResolver(contextoRepository, workflow, NullLogger<WorkflowContextResolver>.Instance)], NullLogger<ContextoDocumentalRadicadoService>.Instance);
        var listado = new ListaDocumentosRadicadosRepository(motor);
        var opciones = Options.Create(new StorageProcessingOptions { Enabled = habilitarPreparacion, BaseScopes = new() { ["DA"] = scope } });
        var identidadDocumento = new StorageProcessingIdentityResolver(conexiones, new StorageRouteRepository(motor), opciones);
        var consultas = new SolicitudDocumentalContextService(new SolicitudDocumentalConsultaAdapter(contextos, listado), contextos,
            new SolicitudDocumentalContextRepository(motor), new PreparacionRespuestaRepository(motor), contextoRepository, listado,
            new StorageProcessingReadAuthorizationRepository(motor, conexiones), identidadDocumento,
            new(NullLogger<SolicitudDocumentalContextErrorResponseFactory>.Instance), NullLogger<SolicitudDocumentalContextService>.Instance);
        var persistenciaComun = new StorageProcessingStore(conexiones, motor);
        var preparaciones = new PreparacionDocumentoProcesamientoRepository(persistenciaComun);
        var disponibilidad = new DisponibilidadPersistidaProcesamientoService(new StorageProcessingIntentRepository(persistenciaComun),
            new StorageProcessingPolicyRepository(persistenciaComun), new StorageProcessingDispatchRepository(persistenciaComun),
            new DocumentProcessingRepository(motor, conexiones), new StorageProcessingTextQueryRepository(persistenciaComun, motor), opciones, preparaciones);
        var indices = new SolicitudDocumentalContextIndexRepository(conexiones, motor);
        var eventos = new SolicitudDocumentalContextEventRepository(conexiones, motor);
        var lectorPreparado = new StorageProcessingPreparedTextReadService(disponibilidad, new StorageProcessingIntentRepository(persistenciaComun),
            new StorageProcessingDispatchRepository(persistenciaComun), new DocumentProcessingRepository(motor, conexiones),
            new StorageProcessingTextQueryRepository(persistenciaComun, motor), new StorageProcessingReadAuthorizationRepository(motor, conexiones));
        var extraccion = new SolicitudDocumentalExtractionService(consultas, indices, identidadDocumento, disponibilidad,
            lectorPreparado, opciones, NullLogger<SolicitudDocumentalExtractionService>.Instance);
        var indexador = new SolicitudDocumentalContextIndexingService(consultas, identidadDocumento, disponibilidad, preparaciones,
            indices, eventos, new ReferenciaTareaIndexacionRepository(motor), workflow, opciones, NullLogger<SolicitudDocumentalContextIndexingService>.Instance, extraccion);
        return new(indexador, consultas, contextos, indices, eventos, identidadDocumento, preparaciones, disponibilidad, http, extraccion);
    }
}
