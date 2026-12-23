using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestionCorrespondencia.GestionSolicitud.AgentContext;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.DocumentExtraction;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.Workflow.BandejaCorrespondencia;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// HTTP Production con JWT firmado y dependencias de persistencia dobladas.
// No representa E2E sobre datos reales; no se sustituye Dapper con mocks.
public sealed class SolicitudDocumentalContextHttpTests
{
    private const string Ruta = "/api/GestionCorrespondencia/solicitudes/contexto-documental";
    private const string RequestRa = "{\"radicado\":\"RAD-431\",\"resolutionSource\":\"RADICACION\"}";
    private const string Privado = "CANARY_PRIVADO password=secreto SELECT dato FROM privada D:\\privado\\archivo.pdf " ;

    [Theory]
    [InlineData("")]
    [InlineData(",\"idRespuestaRadicado\":null")]
    public async Task Radicacion_sin_id_respuesta_conserva_recorrido_y_devuelve_partial(string campo)
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync(RequestRa[..^1] + campo + "}");
        var json = await LeerAsync(http, 200);
        Assert.Equal("partial", json.GetProperty("data").GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.Equal("agent-context-v1", json.GetProperty("data").GetProperty("agentContext").GetProperty("schemaVersion").GetString());
        var doc = Assert.Single(json.GetProperty("data").GetProperty("documents").EnumerateArray());
        Assert.Equal(64, doc.GetProperty("stableSourceId").GetString()!.Length);
        Assert.Empty(doc.GetProperty("fragments").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, doc.GetProperty("summary").ValueKind);
        Assert.Equal(JsonValueKind.Null, doc.GetProperty("sourceVersion").ValueKind);
        Assert.Equal("policy_disabled", doc.GetProperty("availabilityReason").GetString());
        Assert.Equal("no-store", http.Headers.CacheControl!.ToString());
        Assert.Equal("scrum431-http", http.Headers.GetValues("X-Request-Id").Single());
        Assert.DoesNotContain("Gabinete", json.GetRawText());
        h.Respuestas.Verify(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal(Environments.Production, h.App.Environment.EnvironmentName);
    }

    [Fact]
    public async Task Workflow_sin_id_respuesta_delega_referencias_y_estado_operativo()
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":2,\"idTareaWorkflow\":44}");
        await LeerAsync(http, 200);
        h.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.ResolutionSource == "WORKFLOW"
            && r.IdRutaWorkflow == 2 && r.IdTareaWorkflow == 44 && r.WorkflowAccessMode == "GESTION_RESPUESTA"), It.IsAny<CancellationToken>()), Times.Exactly(4));
    }

    [Theory]
    [InlineData("{\"resolutionSource\":\"GESTION_RESPUESTA\",\"radicado\":\"RAD-431\"}")]
    [InlineData("{\"idRespuestaRadicado\":431}")]
    [InlineData("{\"idRespuestaRadicado\":431,\"radicado\":\"RAD-431\",\"resolutionSource\":\"RADICACION\"}")]
    public async Task Respuesta_es_fuente_adicional_y_id_es_opcional(string entrada)
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync(entrada);
        var json = await LeerAsync(http, 200);
        Assert.Equal("partial", json.GetProperty("data").GetProperty("agentContext").GetProperty("contextStatus").GetString());
        h.Respuestas.Verify(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()), Times.Exactly(4));
        h.Documentos.Verify(d => d.SolicitaDocumentosRelacionadosAsync(It.Is<ListaDocumentosRadicadosTreeQueryRequestDto>(r => r.NombreGabinete == "gab431"
            && r.CampoRadicado == "ENLASE" && r.Radicado == "RAD-431" && r.Page == 1 && r.PageSize == 201
            && r.DocumentRelationScope == "documentsOnly" && r.StructuredFilters.Count == 0), "DA"), Times.Exactly(2));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"idRespuestaRadicado\":0}")]
    [InlineData("{\"idRespuestaRadicado\":-1}")]
    [InlineData("{\"idRespuestaRadicado\":4294967296}")]
    [InlineData("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"OTRO\"}")]
    [InlineData("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":1,\"idTareaWorkflow\":2147483648}")]
    [InlineData("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":1,\"idTareaWorkflow\":2,\"workflowAccessMode\":\"OTRO\"}")]
    [InlineData("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"RADICACION\",\"limits\":null}")]
    [InlineData("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"RADICACION\",\"limits\":{\"maxDocuments\":101}}")]
    [InlineData("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"RADICACION\",\"defaulalias\":\"otra\"}")]
    [InlineData("{\"idRespuestaRadicado\":\"no-numero\"}")]
    [InlineData("{mal-json")]
    public async Task Request_invalido_es_400_sanitizado_sin_consultas(string entrada)
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync(entrada);
        var json = await LeerAsync(http, 400);
        Assert.Equal("SOL_CTX_INVALID_REQUEST", json.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Empty(h.Documentos.Invocations);
        Assert.Empty(h.Respuestas.Invocations);
        Assert.Empty(h.Contextos.Invocations);
    }

    [Theory]
    [InlineData("defaulalias")]
    [InlineData("usuarioid")]
    [InlineData("IdUsuarioDa")]
    public async Task Claims_obligatorios_ausentes_son_403_sin_lectura(string omitido)
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync(RequestRa, omitido: omitido);
        await LeerAsync(http, 403);
        Assert.Empty(h.Documentos.Invocations);
    }

    [Fact]
    public async Task Sin_token_es_401_contractual_sin_invocar_servicio()
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync(RequestRa, autenticado: false);
        await LeerAsync(http, 401);
        Assert.Equal("Bearer", Assert.Single(http.Headers.WwwAuthenticate).Scheme);
        Assert.Empty(h.Documentos.Invocations);
    }

    [Theory]
    [InlineData(403, "SOL_CTX_FORBIDDEN")]
    [InlineData(404, "SOL_CTX_NOT_FOUND")]
    [InlineData(409, "SOL_CTX_AMBIGUOUS")]
    public async Task Respuesta_rechazada_no_consulta_documentos(int estado, string codigo)
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(estado == 404 ? [] : estado == 409 ? [Host431.FilaRespuesta(), Host431.FilaRespuesta()] : [Host431.FilaRespuesta(otroResponsable: true)]);
        using var http = await h.EnviarAsync("{\"resolutionSource\":\"GESTION_RESPUESTA\",\"radicado\":\"RAD-431\"}");
        var json = await LeerAsync(http, estado);
        Assert.Equal(codigo, json.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Empty(h.Documentos.Invocations);
    }

    [Theory]
    [InlineData("emp")]
    [InlineData("perm")]
    public async Task Respuesta_exige_empresa_y_permiso_sin_convertir_existencia_en_acceso(string omitido)
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}", omitido: omitido);
        await LeerAsync(http, 403);
        Assert.Empty(h.Respuestas.Invocations);
        Assert.Empty(h.Documentos.Invocations);
    }

    [Fact]
    public async Task Identificador_discordante_no_hace_fallback()
    {
        await using var h = await Host431.CrearAsync();
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431,\"radicado\":\"OTRO\"}");
        await LeerAsync(http, 409);
        Assert.Empty(h.Documentos.Invocations);
        Assert.Empty(h.Contextos.Invocations);
    }

    [Fact]
    public async Task Inventario_vacio_acreditado_es_empty()
    {
        await using var h = await Host431.CrearAsync();
        h.ConfigurarListado([]);
        using var http = await h.EnviarAsync(RequestRa);
        var json = await LeerAsync(http, 200);
        var datos = json.GetProperty("data");
        Assert.Equal("empty", datos.GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.True(datos.GetProperty("sourceCoverage").GetProperty("inventoryComplete").GetBoolean());
        Assert.Empty(datos.GetProperty("documents").EnumerateArray());
    }

    [Fact]
    public async Task Documentos_ocultos_no_aparecen_en_conteos_ni_fuentes()
    {
        await using var h = await Host431.CrearAsync();
        h.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab431", 7, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        using var http = await h.EnviarAsync(RequestRa);
        var json = await LeerAsync(http, 200);
        Assert.Equal(0, json.GetProperty("data").GetProperty("sourceCoverage").GetProperty("authorizedDocumentsEvaluated").GetInt32());
        Assert.Empty(json.GetProperty("data").GetProperty("agentContext").GetProperty("sources").EnumerateArray());
    }

    [Fact]
    public async Task Limite_salida_no_cambia_cobertura_y_no_fabrica_ready()
    {
        await using var h = await Host431.CrearAsync();
        h.ConfigurarListado([Host431.FilaDocumento(7), Host431.FilaDocumento(8)]);
        using var http = await h.EnviarAsync(RequestRa[..^1] + ",\"limits\":{\"maxDocuments\":1}}");
        var json = await LeerAsync(http, 200);
        var datos = json.GetProperty("data");
        Assert.Single(datos.GetProperty("documents").EnumerateArray());
        Assert.Equal(2, datos.GetProperty("sourceCoverage").GetProperty("authorizedDocumentsEvaluated").GetInt32());
        Assert.True(datos.GetProperty("agentContext").GetProperty("limits").GetProperty("truncated").GetBoolean());
    }

    [Fact]
    public async Task Inventario_incompleto_sin_visibles_no_es_empty()
    {
        await using var h = await Host431.CrearAsync();
        h.ConfigurarListado([], total: 300);
        using var http = await h.EnviarAsync(RequestRa);
        var json = await LeerAsync(http, 200);
        Assert.Equal("partial", json.GetProperty("data").GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.False(json.GetProperty("data").GetProperty("sourceCoverage").GetProperty("inventoryComplete").GetBoolean());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Causa_conocida_o_desconocida_no_filtra_secretos_en_Production(bool conocida)
    {
        await using var h = await Host431.CrearAsync();
        Exception causa = conocida ? new TimeoutException(Privado + new string('x', 20000) + "CANARY_FINAL") : new InvalidOperationException(Privado);
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}");
        var json = await LeerAsync(http, 500);
        var metadata = json.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal(conocida ? "TIMEOUT" : null, metadata.GetProperty("TechnicalCode").GetString());
        Assert.Equal("context", metadata.GetProperty("Stage").GetString());
        Assert.DoesNotContain("CANARY", json.GetRawText());
        Assert.DoesNotContain("CANARY", string.Join('\n', h.Logs));
        Assert.Contains(h.Logs, x => x.Contains("requestId=scrum431-http") && x.Contains("stage=context") && x.Contains("durationMs="));
    }

    [Theory]
    [InlineData(55)]
    [InlineData(-55)]
    public async Task Resultado_fallido_sin_excepcion_conserva_codigo_motor_y_no_serializa_mensaje(int codigo)
    {
        await using var h = await Host431.CrearAsync();
        var diagnostico = new DatabaseOperationDiagnostics(); diagnostico.Capture("read-rows", null);
        h.Documentos.Setup(d => d.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new ResultadoLecturaListadoDocumental { success = false, DiagnosticoInterno = diagnostico, CodigoResultado = codigo, MensajeOrigen = Privado });
        using var http = await h.EnviarAsync(RequestRa);
        var json = await LeerAsync(http, 500);
        Assert.Equal("RESULTADO_" + codigo, json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY", json.GetRawText());
    }

    [Fact]
    public async Task Fallo_secundario_no_reemplaza_causa_principal()
    {
        await using var h = await Host431.CrearAsync();
        var diagnostico = new DatabaseOperationDiagnostics(); diagnostico.Capture("read-rows", new TimeoutException(Privado));
        diagnostico.CaptureSecondary("cleanup", new InvalidOperationException(Privado));
        var causa = new DatabaseOperationDiagnosticException(diagnostico);
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}");
        var json = await LeerAsync(http, 500);
        var metadata = json.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("TIMEOUT", metadata.GetProperty("TechnicalCode").GetString());
        Assert.Equal(1, metadata.GetProperty("SecondaryFailureCount").GetInt32());
        Assert.DoesNotContain("CANARY", json.GetRawText());
    }

    [Fact]
    public async Task Identidad_Workflow_preserva_excepcion_disponible_hasta_HTTP_sin_cambiar_el_rechazo()
    {
        await using var h = await Host431.CrearAsync();
        var gestion = new Mock<MiApp.Services.Service.Usuario.IRemitDestInternoR>();
        gestion.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(11, "DA")).ThrowsAsync(new TimeoutException(Privado));
        var usuarioActual = new Mock<MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService>();
        usuarioActual.Setup(u => u.GetClaimValue("defaulalias")).Returns("DA");
        usuarioActual.Setup(u => u.GetClaimValue("defaulaliaswf")).Returns("WF");
        var identidad = new WorkflowInboxContextResolverService(gestion.Object,
            Mock.Of<MiApp.Repository.Repositorio.Workflow.usuario.IUsuarioWorkflowR>(),
            Mock.Of<MiApp.Repository.Repositorio.Workflow.RutaTrabajo.ISolicitaEstructuraRutaWorkflowRepository>(),
            Mock.Of<MiApp.Repository.Repositorio.Workflow.Grupo.IGruposWorkflowR>(),
            Mock.Of<MiApp.Repository.Repositorio.Workflow.usuario.ISolicitaConfiguracionListaUsuarioWorkflowRepository>(), usuarioActual.Object);
        var real = new ContextoDocumentalRadicadoService([new WorkflowContextResolver(Mock.Of<IContextoDocumentalRepository>(),
            identidad, NullLogger<WorkflowContextResolver>.Instance)], NullLogger<ContextoDocumentalRadicadoService>.Instance);
        h.Contextos.Setup(c => c.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .Returns((ContextoDocumentalRequest r, CancellationToken ct) => real.ResolveAsync(r, ct));
        using var http = await h.EnviarAsync("{\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":2,\"idTareaWorkflow\":44}");
        var json = await LeerAsync(http, 403);
        Assert.Equal("TIMEOUT", json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY", json.GetRawText());
        Assert.Empty(h.Documentos.Invocations);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task Repositorio_contexto_preserva_causa_o_codigo_de_resultado_en_HTTP(bool workflow, bool conCausa)
    {
        await using var h = await Host431.CrearAsync();
        var motor = new Mock<IDapperCrudEngine>();
        Exception? causa = conCausa ? new TimeoutException(Privado) : null;
        motor.Setup(m => m.GetAllAsync<It.IsAnyType>(It.IsAny<QueryOptions>())).Returns(new InvocationFunc(invocacion =>
        {
            var tipoResultado = typeof(QueryResult<>).MakeGenericType(invocacion.Method.GetGenericArguments()[0]);
            var resultado = Activator.CreateInstance(tipoResultado)!;
            tipoResultado.GetProperty("ErrorCode")!.SetValue(resultado, 78);
            tipoResultado.GetProperty("ErrorMessage")!.SetValue(resultado, Privado);
            tipoResultado.GetProperty("Cause", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(resultado, causa);
            return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(tipoResultado).Invoke(null, [resultado])!;
        }));
        var repositorio = new ContextoDocumentalRepository(motor.Object);
        var identidad = new Mock<IWorkflowInboxContextResolverService>();
        identidad.Setup(i => i.ResolveAsync(11)).ReturnsAsync(new AppResponses<WorkflowInboxResolvedContextDto>
            { success = true, data = new() { IdRutaWorkflow = 2, NombreRuta = "ruta431", IdUsuarioWorkflow = 11, IdActividad = 4 } });
        IContextoDocumentalResolver resolutor = workflow ? new WorkflowContextResolver(repositorio, identidad.Object,
            NullLogger<WorkflowContextResolver>.Instance) : new RadicacionContextResolver(repositorio);
        var real = new ContextoDocumentalRadicadoService([resolutor], NullLogger<ContextoDocumentalRadicadoService>.Instance);
        h.Contextos.Setup(c => c.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .Returns((ContextoDocumentalRequest r, CancellationToken ct) => real.ResolveAsync(r, ct));
        using var http = await h.EnviarAsync(workflow
            ? "{\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":2,\"idTareaWorkflow\":44}" : RequestRa);
        var json = await LeerAsync(http, 500);
        Assert.Equal(conCausa ? "TIMEOUT" : "RESULTADO_78", json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY", json.GetRawText());
        Assert.Empty(h.Documentos.Invocations);
    }

    [Fact]
    public async Task Respuesta_descarta_metadata_legacy_y_reutiliza_Workflow_explicito()
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SolicitudRespuestaContextoRow { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11,
                IdArea = 4, IdRutaWorkflow = 999, IdTareaWorkflow = 888, GabineteOrigen = "gabinete_incorrecto", IdDocumentoOrigen = -1 }]);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431,\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":2,\"idTareaWorkflow\":44}");
        var json = await LeerAsync(http, 200);
        Assert.Equal("partial", json.GetProperty("data").GetProperty("agentContext").GetProperty("contextStatus").GetString());
        h.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.ResolutionSource == "WORKFLOW"
            && r.IdRutaWorkflow == 2 && r.IdTareaWorkflow == 44 && r.WorkflowAccessMode == "GESTION_RESPUESTA"), It.IsAny<CancellationToken>()), Times.Exactly(4));
    }

    [Fact]
    public async Task Respuesta_sin_referencias_documentales_ni_Workflow_reutiliza_Radicacion_acreditada()
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SolicitudRespuestaContextoRow { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4 }]);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}");
        await LeerAsync(http, 200);
        h.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.ResolutionSource == "RADICACION"
            && r.IdRutaWorkflow == null && r.IdTareaWorkflow == null), It.IsAny<CancellationToken>()), Times.Exactly(4));
    }

    [Fact]
    public async Task Metadata_legacy_cambiante_no_altera_el_contexto_RA_ni_la_revalidacion_de_respuesta()
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.SetupSequence(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new() { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4,
                IdRutaWorkflow = 999, IdTareaWorkflow = 888, GabineteOrigen = "gabinete_incorrecto", IdDocumentoOrigen = -1 }])
            .ReturnsAsync([new() { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4,
                IdRutaWorkflow = null, IdTareaWorkflow = 123, GabineteOrigen = "otro_gabinete", IdDocumentoOrigen = 999 }])
            .ReturnsAsync([new() { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4,
                IdRutaWorkflow = -5, IdTareaWorkflow = null, GabineteOrigen = null, IdDocumentoOrigen = 0 }])
            .ReturnsAsync([new() { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4,
                IdRutaWorkflow = 7, IdTareaWorkflow = -11, GabineteOrigen = "tercer_gabinete", IdDocumentoOrigen = 101 }]);
        using var http = await h.EnviarAsync("{\"resolutionSource\":\"RADICACION\",\"radicado\":\"RAD-431\",\"idRespuestaRadicado\":431}");
        var json = await LeerAsync(http, 200);
        Assert.Single(json.GetProperty("data").GetProperty("documents").EnumerateArray());
        h.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.ResolutionSource == "RADICACION"
            && r.IdRutaWorkflow == null && r.IdTareaWorkflow == null), It.IsAny<CancellationToken>()), Times.Exactly(4));
        h.Respuestas.Verify(r => r.ConsultarContextosRespuestaAsync(null, 431, "DA", It.IsAny<CancellationToken>()), Times.Exactly(4));
    }

    [Fact]
    public async Task Respuesta_usa_Workflow_del_request_GestionRespuesta_sin_tomar_referencias_legacy()
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new() { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4,
                IdRutaWorkflow = -1, IdTareaWorkflow = 999, GabineteOrigen = "ignorar", IdDocumentoOrigen = -1 }]);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431,\"idRutaWorkflow\":2,\"idTareaWorkflow\":44}");
        await LeerAsync(http, 200);
        h.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.ResolutionSource == "WORKFLOW"
            && r.IdRutaWorkflow == 2 && r.IdTareaWorkflow == 44), It.IsAny<CancellationToken>()), Times.Exactly(4));
    }

    [Fact]
    public async Task Respuesta_sin_referencias_explicitas_no_deduce_Workflow_desde_columnas_descartadas()
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new() { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11, IdArea = 4,
                IdRutaWorkflow = 999, IdTareaWorkflow = 888, GabineteOrigen = "ignorar", IdDocumentoOrigen = -1 }]);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}");
        await LeerAsync(http, 200);
        h.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.ResolutionSource == "RADICACION"
            && r.IdRutaWorkflow == null && r.IdTareaWorkflow == null), It.IsAny<CancellationToken>()), Times.Exactly(4));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Resolucion_alternativa_no_oculta_denegacion_ni_su_causa(bool workflow)
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SolicitudRespuestaContextoRow { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = 11,
                IdArea = 4, IdRutaWorkflow = workflow ? 2 : null, IdTareaWorkflow = workflow ? 44 : null }]);
        h.Contextos.Setup(c => c.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(false, 403, "GD_DOCUMENT_CONTEXT_FORBIDDEN", null, new TimeoutException(Privado)));
        using var http = await h.EnviarAsync(workflow
            ? "{\"idRespuestaRadicado\":431,\"radicado\":\"RAD-431\",\"resolutionSource\":\"WORKFLOW\",\"idRutaWorkflow\":2,\"idTareaWorkflow\":44}"
            : "{\"idRespuestaRadicado\":431}");
        var json = await LeerAsync(http, 403);
        Assert.Equal("TIMEOUT", json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY", json.GetRawText());
        Assert.Empty(h.Documentos.Invocations);
        Assert.Single(h.Contextos.Invocations);
    }

    [Fact]
    public async Task Imagen_legacy_descartada_no_impide_empty_de_listado_acreditado()
    {
        await using var h = await Host431.CrearAsync();
        h.ConfigurarListado([]);
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}");
        var json = await LeerAsync(http, 200);
        Assert.Equal("empty", json.GetProperty("data").GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.True(json.GetProperty("data").GetProperty("sourceCoverage").GetProperty("inventoryComplete").GetBoolean());
    }

    [Fact]
    public async Task Scope_no_configurado_publica_causa_controlada_sin_filtrar_mensaje()
    {
        await using var h = await Host431.CrearAsync();
        h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StorageProcessingException("STORAGE_PROCESSING_SCOPE_MISSING", new Exception(Privado)));
        using var http = await h.EnviarAsync("{\"idRespuestaRadicado\":431}");
        var json = await LeerAsync(http, 500);
        Assert.Equal("STORAGE_PROCESSING_SCOPE_MISSING", json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY", json.GetRawText());
    }

    [Fact]
    public async Task Revocacion_antes_de_entrega_rechaza_documentos_y_conteos()
    {
        await using var h = await Host431.CrearAsync();
        h.Autorizacion.SetupSequence(a => a.PuedeLeerDocumentoAsync(31, "gab431", 7, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(true).ReturnsAsync(false);
        using var http = await h.EnviarAsync(RequestRa);
        var json = await LeerAsync(http, 403);
        Assert.Empty(json.GetProperty("data").GetProperty("documents").EnumerateArray());
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta, int estado)
    {
        var contenido = await respuesta.Content.ReadAsStringAsync();
        Assert.True((int)respuesta.StatusCode == estado, $"HTTP esperado {estado}; obtenido {(int)respuesta.StatusCode}: {contenido}");
        using var json = JsonDocument.Parse(contenido);
        Assert.Equal("scrum431-http", json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString());
        return json.RootElement.Clone();
    }

    internal sealed class Host431 : IAsyncDisposable
    {
        private const string Clave = "scrum431-clave-sintetica-solo-pruebas-2026-contrato";
        public WebApplication App = null!;
        public HttpClient Cliente = null!;
        public Mock<IContextoDocumentalRadicadoService> Contextos = new();
        public Mock<ISolicitudDocumentalContextRepository> Respuestas = new();
        public Mock<IListaDocumentosRadicadosRepository> Documentos = new();
        public Mock<IStorageProcessingReadAuthorizationRepository> Autorizacion = new();
        public ConcurrentQueue<string> Logs = new();
        public ConcurrentQueue<Exception> ExcepcionesPropias = new();
        public string Correlacion = "scrum431-http";
        public Mock<ISolicitudDocumentalContextIndexRepository> Indices = new();
        public Mock<IDisponibilidadPersistidaProcesamientoService> Disponibilidad = new();
        public Mock<IStorageProcessingPreparedTextReadService> Lector = new();

        public static async Task<Host431> CrearAsync()
        {
            var h = new Host431();
            h.Contextos.Setup(c => c.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, "GD_DOCUMENT_CONTEXT_READY", new() { Radicado = "RAD-431", NombreGabinete = "gab431", CampoRadicado = "ENLASE" }));
            h.Respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>())).ReturnsAsync([FilaRespuesta()]);
            h.ConfigurarListado([FilaDocumento(7)]);
            h.Autorizacion.Setup(a => a.ConsultarGabineteVisibleAsync("DA", 31, "gab431", It.IsAny<CancellationToken>())).ReturnsAsync("gab431");
            h.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab431", It.IsAny<long>(), "DA", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var identidad = new Mock<IPreparacionRespuestaRepository>();
            identidad.Setup(i => i.Identidad(11, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new IdentidadPreparacionRow { Id = 11, IdArea = 4, IdEmpresa = 2 });
            var configuracion = new Mock<IContextoDocumentalRepository>();
            configuracion.Setup(c => c.HasDocumentRelationFieldAsync("gab431", "DA", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var identidadDoc = new Mock<IStorageProcessingIdentityResolver>();
            identidadDoc.Setup(i => i.ResolveAsync(It.Is<string>(a => a.Equals("DA", StringComparison.OrdinalIgnoreCase)), "gab431", It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .Returns((string _, string _, long id, CancellationToken _) => Task.FromResult(new StorageProcessingIdentity(new("DA", "scope431"), "gab431", id)));
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
            builder.WebHost.UseTestServer(); builder.Logging.ClearProviders(); builder.Logging.AddProvider(new Log431(h.Logs, h.ExcepcionesPropias));
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
                o.TokenValidationParameters = new() { ValidateIssuer = false, ValidateAudience = false, ValidateLifetime = true,
                    ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Clave)), ClockSkew = TimeSpan.Zero });
            builder.Services.AddAuthorization();
            builder.Services.AddControllers().AddApplicationPart(typeof(SolicitudDocumentalContextController).Assembly)
                .ConfigureApplicationPartManager(m => m.FeatureProviders.Add(new SoloController431()));
            builder.Services.AgregarContextoDocumentalSolicitud(new ConfigurationBuilder().Build());
            builder.Services.Configure<StorageProcessingOptions>(o => o.BaseScopes["DA"] = "scope431");
            h.Disponibilidad.Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new DisponibilidadPersistidaDocumento("excluded", "policy_disabled", null, null, [], false, "sello431"));
            builder.Services.AddSingleton(h.Indices.Object); builder.Services.AddSingleton(h.Disponibilidad.Object);
            builder.Services.AddSingleton(h.Lector.Object);
            builder.Services.AddSingleton(h.Contextos.Object); builder.Services.AddSingleton(h.Respuestas.Object);
            builder.Services.AddSingleton(h.Documentos.Object); builder.Services.AddSingleton(h.Autorizacion.Object);
            builder.Services.AddSingleton(identidad.Object); builder.Services.AddSingleton(configuracion.Object); builder.Services.AddSingleton(identidadDoc.Object);
            h.App = builder.Build();
            h.App.Use(async (context, next) => { context.TraceIdentifier = h.Correlacion; await next(); });
            h.App.UseAuthentication(); h.App.UseAuthorization(); h.App.MapControllers();
            await h.App.StartAsync(); h.Cliente = h.App.GetTestClient(); return h;
        }

        public void ConfigurarPreparado(string estado = "ready", params long[] documentos)
        {
            if (documentos.Length == 0) documentos = [7];
            ConfigurarListado(documentos.Select(FilaDocumento).ToArray());
            var persistido = new SolicitudContextoPersistido
            {
                Contexto = new() { Id = 1, ContextVersion = 1 },
                Documentos = documentos.Select(id => new SolicitudDocumentoFila
                {
                    Id = 500 + id, ContextId = 1, IdDocumento = id, Gabinete = "gab431",
                    SourceKey = StorageProcessingCanonicalIdentity.Document(new(new("DA", "scope431"), "gab431", id)).Digest,
                    StableSourceId = StorageProcessingCanonicalIdentity.Document(new(new("DA", "scope431"), "gab431", id)).Digest,
                    SourceVersion = "v435", ExtractionRef = "e435", ExtractionStatus = estado, ContextVersion = 1
                }).ToArray(),
                Fragmentos = documentos.SelectMany(id => new[] { 0, 1 }.Select(n => new SolicitudFragmentoFila
                {
                    DocumentContextId = 500 + id, FragmentId = $"fragmento435-{id}-{n}", SourceFileRef = (40 + id).ToString(),
                    ExtractionRef = "e435", PageNumber = n == 0 ? 1 : null, SelectionOrder = n
                })).ToArray()
            };
            Indices.Setup(i => i.ConsultarContextoAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(persistido);
            Disponibilidad.Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
                .Returns((StorageProcessingIdentity id, int _, CancellationToken _) => Task.FromResult(new DisponibilidadPersistidaDocumento(
                    estado, estado == "ready" ? null : "incomplete_persisted_result", "v435", "e435",
                    [new($"fragmento435-{id.DocumentId}-0", (40 + id.DocumentId).ToString(), 1, 0),
                     new($"fragmento435-{id.DocumentId}-1", (40 + id.DocumentId).ToString(), null, 1)], false, "sello435-" + id.DocumentId)));
            Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), 31, "v435", "e435", It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
                .Returns((StorageProcessingIdentity id, long _, string _, string _, IReadOnlyList<string> refs, CancellationToken _) =>
                    Task.FromResult<IReadOnlyList<StorageProcessingQueryChunk>>(refs.Select((r, n) => new StorageProcessingQueryChunk
                    { ReferenceKey = r, ManifestFileId = 40 + id.DocumentId, PageNumber = r.EndsWith("-0") ? 1 : null, Text = $"Texto preparado de prueba {id.DocumentId}/{n}" }).ToArray()));
        }

        public void ConfigurarListado(ListaDocumentosRadicadosLegacyRowDto[] filas, int? total = null) => Documentos
            .Setup(d => d.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new AppResponses<ListaDocumentosRadicadosQueryResultDto> { success = true, data = new() { Rows = filas, TotalRecords = total ?? filas.Length } });

        public async Task<HttpResponseMessage> EnviarAsync(string json, bool autenticado = true, string? omitido = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, Ruta) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
            if (autenticado)
            {
                var claims = new[] { new Claim("usuarioid", "11"), new Claim("defaulalias", "DA"), new Claim("IdUsuarioDa", "31"),
                    new Claim("IdUsuarioRadicador", "11"), new Claim("defaulaliaswf", "WF"), new Claim("login", "usuario431"),
                    new Claim("emp", "2"), new Claim("perm", "ra.gestion.respuesta") }.Where(c => c.Type != omitido);
                var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddMinutes(5), signingCredentials:
                    new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Clave)), SecurityAlgorithms.HmacSha256));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
            }
            return await Cliente.SendAsync(request);
        }

        public static SolicitudRespuestaContextoRow FilaRespuesta(bool otroResponsable = false) => new()
        { IdRespuestaRadicado = 431, Radicado = "RAD-431", IdResponsable = otroResponsable ? 99 : 11, IdArea = 4, GabineteOrigen = "gab431", IdDocumentoOrigen = 7 };
        public static ListaDocumentosRadicadosLegacyRowDto FilaDocumento(long id) => new() { ID = id, ENLASE = "RAD-431" };
        public async ValueTask DisposeAsync() { Cliente.Dispose(); await App.DisposeAsync(); }
    }

    private sealed class SoloController431 : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        { foreach (var tipo in feature.Controllers.Where(t => t.AsType() != typeof(SolicitudDocumentalContextController)).ToArray()) feature.Controllers.Remove(tipo); }
    }
    private sealed class Log431(ConcurrentQueue<string> mensajes, ConcurrentQueue<Exception> excepciones) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new Captura(mensajes, excepciones, categoryName);
        public void Dispose() { }
        private sealed class Captura(ConcurrentQueue<string> mensajes, ConcurrentQueue<Exception> excepciones, string categoria) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                mensajes.Enqueue(formatter(state, exception));
                if (exception is not null && categoria.StartsWith("MiApp.Services", StringComparison.Ordinal)) excepciones.Enqueue(exception);
            }
        }
    }
}
