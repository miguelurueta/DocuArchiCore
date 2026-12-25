using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.DocumentExtraction;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using System.Security.Claims;
using Moq;
using Xunit;
using HostPreparado = TramiteDiasVencimiento.Tests.SolicitudDocumentalContextHttpTests.Host431;

namespace TramiteDiasVencimiento.Tests;

// HTTP serializado Production con orquestador/adaptador/metadata reales y persistencia/lector doblados.
// No representa la E2E con MySQL y login reales que se ejecuta por separado.
public sealed class SolicitudContextoPreparadoHttpTests
{
    private const string Entrada = "{\"radicado\":\"RAD-431\",\"resolutionSource\":\"RADICACION\"}";
    private const string Sensible = "CANARY435 password=secreto SELECT * FROM privada D:\\privado\\archivo.pdf persona@example.invalid ";

    [Theory]
    [InlineData("ready", "ready", 2)]
    [InlineData("partial", "partial", 2)]
    [InlineData("failed", "failed", 0)]
    [InlineData("stale", "stale", 0)]
    [InlineData("unsupported", "partial", 0)]
    [InlineData("excluded", "partial", 0)]
    [InlineData("paused", "partial", 0)]
    [InlineData("processing", "partial", 0)]
    [InlineData("pending", "partial", 0)]
    public async Task Estado_preparado_se_serializa_con_cobertura_exclusiva_y_procedencia(string estado, string contexto, int fragmentos)
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado(estado);
        using var http = await h.EnviarAsync(Entrada); var json = await LeerAsync(http, 200);
        var data = json.GetProperty("data"); var doc = Assert.Single(data.GetProperty("documents").EnumerateArray());
        Assert.Equal("solicitud-document-context-v2", data.GetProperty("schemaVersion").GetString());
        Assert.Equal("agent-context-v1", data.GetProperty("agentContext").GetProperty("schemaVersion").GetString());
        Assert.Equal(contexto, data.GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.Equal(estado, doc.GetProperty("availability").GetString()); Assert.Equal(JsonValueKind.Null, doc.GetProperty("summary").ValueKind);
        Assert.Equal(fragmentos, doc.GetProperty("fragments").GetArrayLength());
        var cobertura = data.GetProperty("sourceCoverage");
        Assert.Equal(1, cobertura.GetProperty("documentsFound").GetInt32());
        Assert.Equal(1, cobertura.GetProperty("documents" + char.ToUpperInvariant(estado[0]) + estado[1..]).GetInt32());
        Assert.Equal(1, Contadores.Sum(c => cobertura.GetProperty(c).GetInt32()));
        if (fragmentos > 0)
        {
            var primero = doc.GetProperty("fragments")[0];
            Assert.Equal("fragmento435-7-0", primero.GetProperty("fragmentId").GetString());
            Assert.Equal("47", primero.GetProperty("sourceFileRef").GetString());
            Assert.Equal(JsonValueKind.Null, doc.GetProperty("fragments")[1].GetProperty("page").ValueKind);
            Assert.Equal(2, data.GetProperty("agentContext").GetProperty("sources").GetArrayLength());
        }
        Assert.Equal(Environments.Production, h.App.Environment.EnvironmentName);
        Assert.DoesNotContain("Texto preparado de prueba", string.Join('\n', h.Logs));
        h.Indices.Verify(i => i.GuardarProyeccionAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudContextoProyeccion>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Omitir_fragmentos_evade_lector_textual_y_conserva_estado_preparado_y_resumen_null()
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado();
        using var http = await h.EnviarAsync(Entrada[..^1] + ",\"incluirFragmentos\":false,\"incluirResumen\":false,\"incluirUrlsTemporales\":false,\"limits\":{\"maxFragmentsPerDocument\":1}}");
        var data = (await LeerAsync(http, 200)).GetProperty("data");
        Assert.Equal("ready", data.GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.False(data.GetProperty("agentContext").GetProperty("limits").GetProperty("truncated").GetBoolean());
        var doc = Assert.Single(data.GetProperty("documents").EnumerateArray());
        Assert.Empty(doc.GetProperty("fragments").EnumerateArray()); Assert.Equal(JsonValueKind.Null, doc.GetProperty("summary").ValueKind);
        Assert.Equal(0, data.GetProperty("sourceCoverage").GetProperty("documentsWithFragments").GetInt32());
        Assert.Equal(0, data.GetProperty("sourceCoverage").GetProperty("unpreparedDocuments").GetInt32());
        h.Lector.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null, 400)]
    [InlineData("usuarioid", 403)]
    public async Task Solicitar_urls_se_rechaza_sin_alterar_precedencia_de_claims(string? omitido, int estado)
    {
        await using var h = await HostPreparado.CrearAsync();
        using var http = await h.EnviarAsync(Entrada[..^1] + ",\"incluirUrlsTemporales\":true}", omitido: omitido);
        await LeerAsync(http, estado); Assert.Empty(h.Documentos.Invocations); Assert.Empty(h.Lector.Invocations);
    }

    [Fact]
    public async Task Cobertura_de_todas_las_fuentes_autorizadas_no_depende_del_limite_de_salida()
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado("ready", 7, 8, 9);
        h.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab431", 8, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        using var http = await h.EnviarAsync(Entrada[..^1] + ",\"limits\":{\"maxDocuments\":1,\"maxFragmentsPerDocument\":1}}");
        var data = (await LeerAsync(http, 200)).GetProperty("data"); var cobertura = data.GetProperty("sourceCoverage");
        Assert.Equal("partial", data.GetProperty("agentContext").GetProperty("contextStatus").GetString());
        Assert.Equal(2, cobertura.GetProperty("documentsFound").GetInt32());
        Assert.Equal(2, cobertura.GetProperty("documentsReady").GetInt32());
        Assert.Equal(2, Contadores.Sum(c => cobertura.GetProperty(c).GetInt32()));
        Assert.Equal(1, cobertura.GetProperty("documentsReturned").GetInt32());
        Assert.Equal(1, cobertura.GetProperty("documentsWithFragments").GetInt32());
        h.Disponibilidad.Verify(d => d.ConsultarDisponibilidadPersistidaAsync(It.Is<StorageProcessingIdentity>(i => i.DocumentId == 8), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Correlacion_con_punto_se_conserva_en_frontera_lector_y_logs()
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado(); h.Correlacion = "scrum435.api:1";
        using var http = await h.EnviarAsync(Entrada); var json = await LeerAsync(http, 200);
        Assert.Equal(h.Correlacion, http.Headers.GetValues("X-Request-Id").Single());
        Assert.Equal(h.Correlacion, json.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.Contains(h.Logs, l => l.Contains("requestId=" + h.Correlacion) && l.Contains("stage=prepared-read"));
    }

    [Theory]
    [InlineData("STORAGE_PROCESSING_OBSERVATION_CONFLICT", 409)]
    [InlineData("STORAGE_PROCESSING_PREPARED_STALE", 409)]
    [InlineData("SOLICITUD_CONTEXTO_REVISION_CONFLICTO", 409)]
    [InlineData("SOLICITUD_INDEXACION_INVENTARIO_CAMBIO", 409)]
    [InlineData("STORAGE_PROCESSING_PREPARED_ARTIFACT_MISSING", 500)]
    [InlineData("STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID", 500)]
    [InlineData("STORAGE_PROCESSING_PREPARED_READ_FAILED", 500)]
    public async Task Causas_preparadas_conservan_codigo_interno_y_diagnostico_seguro_en_Production(string codigo, int estado)
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado();
        h.Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StorageProcessingException(codigo, new InvalidOperationException(string.Concat(Enumerable.Repeat(Sensible, 200)))));
        using var http = await h.EnviarAsync(Entrada); var json = await LeerAsync(http, estado);
        Assert.False(json.GetProperty("success").GetBoolean());
        Assert.Equal(estado == 409 ? "SOL_CTX_REFERENCE_CONFLICT" : "SOL_CTX_READ_FAILED", json.GetProperty("message").GetString());
        var metadata = json.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("prepared-read", metadata.GetProperty("Stage").GetString());
        Assert.Equal("ConsultarContextoPreparadoSolicitud", metadata.GetProperty("Operation").GetString());
        Assert.Equal(codigo, metadata.GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY435", json.GetRawText()); Assert.DoesNotContain("password=", json.GetRawText());
        Assert.DoesNotContain("CANARY435", string.Join('\n', h.Logs));
        Assert.Empty(h.ExcepcionesPropias);
        Assert.Empty(json.GetProperty("data").GetProperty("documents").EnumerateArray());
        Assert.Contains(h.Logs, l => l.Contains("requestId=" + h.Correlacion) && l.Contains("technicalCode=" + codigo));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Causa_conocida_o_desconocida_no_se_convierte_en_texto_publico(bool conocida)
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado();
        Exception causa = conocida ? new TimeoutException(Sensible) : new InvalidOperationException(Sensible);
        h.Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        using var http = await h.EnviarAsync(Entrada); var json = await LeerAsync(http, 500);
        var codigo = json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode");
        if (conocida) Assert.Equal("TIMEOUT", codigo.GetString()); else Assert.Equal(JsonValueKind.Null, codigo.ValueKind);
        Assert.DoesNotContain("CANARY435", json.GetRawText()); Assert.DoesNotContain("CANARY435", string.Join('\n', h.Logs));
        Assert.Empty(h.ExcepcionesPropias);
    }

    [Fact]
    public async Task Modulo_resuelve_orquestador_y_adaptador_en_el_mismo_scope_sin_dependencia_circular()
    {
        await using var h = await HostPreparado.CrearAsync();
        using var scope = h.App.Services.CreateScope();
        var a = scope.ServiceProvider.GetRequiredService<IConsultaContextoPreparadoSolicitudService>();
        Assert.Same(a, scope.ServiceProvider.GetRequiredService<IConsultaContextoPreparadoSolicitudService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ISolicitudDocumentalContextService>());
    }

    private static readonly string[] Contadores = ["documentsReady", "documentsPending", "documentsProcessing", "documentsPaused", "documentsExcluded", "documentsPartial", "documentsFailed", "documentsUnsupported", "documentsStale"];

    [Fact]
    public async Task Cancelacion_del_cliente_no_se_convierte_en_sobre_de_error()
    {
        await using var h = await HostPreparado.CrearAsync();
        using var scope = h.App.Services.CreateScope();
        using var token = new CancellationTokenSource(); token.Cancel();
        var actor = new ClaimsPrincipal(new ClaimsIdentity([new("usuarioid", "11")], "prueba"));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scope.ServiceProvider.GetRequiredService<IConsultaContextoPreparadoSolicitudService>()
            .ConsultarContextoPreparadoSolicitudAsync(new() { Radicado = "RAD-431", ResolutionSource = "RADICACION" }, actor, "scrum435-cancel", token.Token));
        Assert.Empty(h.Documentos.Invocations);
    }

    [Fact]
    public async Task Codigo_interno_desconocido_con_forma_valida_no_publica_su_contenido_en_logs_ni_HTTP()
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado();
        h.Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StorageProcessingException("CANARY435_SECRET_TOKEN"));
        using var http = await h.EnviarAsync(Entrada); var json = await LeerAsync(http, 500);
        Assert.Equal(JsonValueKind.Null, json.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").ValueKind);
        Assert.DoesNotContain("CANARY435", json.GetRawText()); Assert.DoesNotContain("CANARY435", string.Join('\n', h.Logs));
    }

    [Fact]
    public async Task Composicion_conserva_inventario_y_causa_del_lector_preparado()
    {
        await using var h = await HostPreparado.CrearAsync(); h.ConfigurarPreparado();
        using var scope = h.App.Services.CreateScope();
        var actor = new ClaimsPrincipal(new ClaimsIdentity([new("usuarioid", "11"), new("defaulalias", "DA"), new("IdUsuarioDa", "31")], "prueba"));
        var entrada = new SolicitudDocumentalContextRequestDto { Radicado = "RAD-431", ResolutionSource = "RADICACION" };
        var r = await scope.ServiceProvider.GetRequiredService<ISolicitudDocumentalExtractionService>().LeerReferenciasPreparadasAsync(entrada, actor, "scrum435-di");
        Assert.Equal("ready", r.AgentContext.ContextStatus);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage http, int esperado)
    {
        var contenido = await http.Content.ReadAsStringAsync(); Assert.Equal(esperado, (int)http.StatusCode);
        using var json = JsonDocument.Parse(contenido);
        Assert.Equal("no-store", http.Headers.CacheControl!.ToString());
        var r = json.RootElement;
        Assert.Equal(http.Headers.GetValues("X-Request-Id").Single(), r.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.Equal(JsonValueKind.Array, r.GetProperty("errors").ValueKind);
        if (esperado != 200) Assert.False(string.IsNullOrWhiteSpace(r.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        return r.Clone();
    }
}
