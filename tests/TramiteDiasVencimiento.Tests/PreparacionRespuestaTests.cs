extern alias DocuArchiApi;

using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Common;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.Firmas;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.GestionCorrespondencia.PlantillaValidacion.SolicitaCorreoElectronicoRemitente;
using MiApp.Repository.Repositorio.GestionCorrespondencia.TiposRespuesta;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class PreparacionRespuestaTests
{
    [Theory]
    [InlineData(0, 0, false, true, false)]
    [InlineData(1, 0, true, false, false)]
    [InlineData(0, 1, false, true, true)]
    [InlineData(1, 1, true, false, true)]
    [InlineData(0, null, false, true, false)]
    [InlineData(1, null, true, false, false)]
    public void Matriz_CanalFirmaYCorreoCertificadoSonIndependientes(int canal, int? firma, bool correo, bool centro, bool exigeFirma)
    {
        var resolver = new PoliticaPreparacionRespuesta();
        var a = resolver.Resolver(new() { Canal = canal, FirmaDigital = firma, CorreoCertificado = 0 });
        var b = resolver.Resolver(new() { Canal = canal, FirmaDigital = firma, CorreoCertificado = 1 });
        Assert.Equal(correo, a.Politica.EnvioElectronico.ValorInicial);
        Assert.Equal(correo, a.Politica.EnvioElectronico.Obligatoria);
        Assert.Equal(!correo, a.Politica.EnvioElectronico.Editable);
        Assert.Equal(centro, a.Politica.CentroEnvio.ValorInicial);
        Assert.Equal(centro, a.Politica.CentroEnvio.Obligatoria);
        Assert.Equal(exigeFirma, a.Politica.FirmaDigitalPdf.Obligatoria);
        Assert.False(a.Politica.FirmaDigitalPdf.Editable);
        Assert.Equal(a.Politica.EnvioElectronico, b.Politica.EnvioElectronico);
        Assert.Equal(a.Politica.FirmaDigitalPdf, b.Politica.FirmaDigitalPdf);
        Assert.Equal(a.Politica.CentroEnvio, b.Politica.CentroEnvio);
        Assert.False(a.Politica.CanalElectronicoOperativo);
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData(2, 0, 0)]
    [InlineData(-1, 0, 0)]
    [InlineData(0, 7, 0)]
    [InlineData(0, 0, 7)]
    public void Matriz_DesconocidosNoSeVuelvenPermisivos(int? canal, int? firma, int? certificado)
    {
        var result = new PoliticaPreparacionRespuesta().Resolver(new() { Canal = canal, FirmaDigital = firma, CorreoCertificado = certificado });
        Assert.NotEmpty(result.Bloqueos);
        if (canal is not (0 or 1))
        {
            Assert.False(result.Politica.EnvioElectronico.Editable);
            Assert.False(result.Politica.CentroEnvio.Editable);
        }
    }

    [Theory]
    [InlineData("otro_usuario")]
    [InlineData("otra_area")]
    [InlineData("otra_empresa")]
    [InlineData("sin_permiso")]
    [InlineData("otra_tarea")]
    public async Task Servicio_RechazaContextoAntesDeCorreoYFirmas(string caso)
    {
        var h = new PreparacionHarness();
        if (caso == "otro_usuario") h.Contexto.IdResponsable = 99;
        if (caso == "otra_area") h.Contexto.IdArea = 99;
        var actor = caso == "otra_empresa" ? h.Actor with { EmpresaId = 99 }
            : caso == "sin_permiso" ? h.Actor with { GestionRespuesta = false } : h.Actor;
        var result = await h.Service.Preparar(5, caso == "otra_tarea" ? 99 : 7, actor, "trace472");
        Assert.False(result.success);
        Assert.Null(result.data);
        Assert.Equal(caso == "otra_tarea" ? 409 : 403, PreparacionRespuestaErrorResponseFactory.HttpStatus(result));
        h.Correo.VerifyNoOtherCalls();
        h.Firmas.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null, "AUSENTE")]
    [InlineData("invalido", "INVALIDO")]
    [InlineData("destinatario@example.test", "VALIDO")]
    public async Task Servicio_CorreoSoloLecturaYReferenciaCambiaTrasCorreccionExterna(string? valor, string estado)
    {
        var h = new PreparacionHarness();
        h.Email = valor;
        var first = await h.Get();
        Assert.True(first.success);
        Assert.Equal(estado, first.data!.CorreoPrincipal.Estado);
        Assert.True(first.data.CorreoPrincipal.SoloLectura);
        Assert.False(first.data.PuedeConfirmar);
        h.Email = "corregido@example.test";
        var second = await h.Get();
        Assert.True(second.success);
        Assert.NotEqual(first.data.ReferenciaPreparacion, second.data!.ReferenciaPreparacion);
        Assert.DoesNotContain(second.data.Bloqueos, x => x.Code == "PREPARACION_CORREO_PRINCIPAL_NO_DISPONIBLE");
        h.Lectura.Verify(x => x.Contexto(5, "DA", It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Theory]
    [InlineData(0, false, "PENDIENTE")]
    [InlineData(1, true, "APROBACION_NO_VERIFICADA")]
    [InlineData(4, true, "ANULADA")]
    [InlineData(2, true, "DESFAVORABLE")]
    [InlineData(3, true, "ARCHIVADA")]
    [InlineData(9, true, "DESCONOCIDA")]
    public async Task Aprobacion_FechaNoEsAprobacionDeVersion(int estado, bool fecha, string esperado)
    {
        var h = new PreparacionHarness();
        h.Requests = [new() { Id = 4, Estado = estado, FechaDecision = fecha ? new DateTime(2026, 1, 1) : null }];
        var result = await h.Get();
        Assert.True(result.success);
        Assert.Equal(esperado, Assert.Single(result.data!.Aprobacion.Solicitudes).Estado);
        Assert.False(result.data.Aprobacion.Solicitudes[0].VersionDocumentoVerificada);
        Assert.Null(result.data.Aprobacion.Requerida);
        Assert.NotEmpty(result.data.Bloqueos);
        Assert.False(result.data.PuedeConfirmar);
    }

    [Fact]
    public async Task Aprobacion_PendienteEntreMultiplesNoSeOcultaConDecisionConFecha()
    {
        var h = new PreparacionHarness();
        h.Requests = [new() { Id = 4, Estado = 4, FechaDecision = DateTime.UtcNow }, new() { Id = 5, Estado = 0 }];
        var result = await h.Get();
        Assert.Equal("PENDIENTE", result.data!.Aprobacion.Estado);
        Assert.Contains(result.data.Bloqueos, x => x.Code == "PREPARACION_APROBACION_PENDIENTE");
    }

    [Fact]
    public async Task Firmante_RevocadoNoSeleccionadoYSinCertificadoDefault()
    {
        var h = new PreparacionHarness { PreviousSigner = 88 };
        var result = await h.Get();
        Assert.Null(result.data!.FirmanteSeleccionadoId);
        h.PreviousSigner = 11;
        var approved = await h.Get();
        Assert.Equal(11, approved.data!.FirmanteSeleccionadoId);
        h.PreviousSigner = null;
        Assert.Null((await h.Get()).data!.FirmanteSeleccionadoId);
    }

    [Fact]
    public async Task Documento_EditarContenidoSinCambiarFechaTambienCambiaReferencia()
    {
        var h = new PreparacionHarness();
        var before = await h.Get();
        h.Html = "<p>segunda versión</p>";
        var after = await h.Get();
        Assert.NotEqual(before.data!.ReferenciaPreparacion, after.data!.ReferenciaPreparacion);
        Assert.DoesNotContain("segunda versión", JsonSerializer.Serialize(after));
    }

    [Fact]
    public async Task CatalogoVacioYSinFirmantesSonBloqueosYNoIdsFabricados()
    {
        var h = new PreparacionHarness();
        h.Lectura.Setup(x => x.Identidad(11, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new IdentidadPreparacionRow
            { Id = 11, IdEmpresa = 2, IdArea = 3 });
        h.Firmas.Setup(x => x.SolicitaListaFirmasAutorizadasDocumentoAsync(11, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new List<FirmaPermitidaSolicitudRow>());
        h.Tipos.Setup(x => x.SolicitaListaTiposRespuestaAsync("DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new List<ResponseDropdownDto>());
        var response = await h.Get();
        Assert.True(response.success);
        Assert.Empty(response.data!.Firmantes);
        Assert.Empty(response.data.TiposRespuesta);
        Assert.Null(response.data.FirmanteSeleccionadoId);
        Assert.Contains(response.data.Bloqueos, x => x.Code == "PREPARACION_SIN_FIRMANTES");
        Assert.Contains(response.data.Bloqueos, x => x.Code == "PREPARACION_TIPOS_VACIOS");
    }

    [Fact]
    public void DiModular_ConstruyeServicioScopedConRepositoriosDeLectura()
    {
        var h = new PreparacionHarness();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(Mock.Of<IDapperCrudEngine>());
        services.AddSingleton(h.Correo.Object);
        services.AddSingleton(h.Firmas.Object);
        services.AddSingleton(h.Tipos.Object);
        services.AddSingleton(h.IdentidadWorkflow.Object);
        services.AddSingleton(h.TareasWorkflow.Object);
        DocuArchiApi::DocuArchi.Api.Infrastructure.DependencyInjection.GestionCorrespondenciaRespuestaServiceCollectionExtensions
            .AddGestionCorrespondenciaRespuesta(services, new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();
        var first = scope1.ServiceProvider.GetRequiredService<IPreparacionRespuestaService>();
        Assert.Same(first, scope1.ServiceProvider.GetRequiredService<IPreparacionRespuestaService>());
        Assert.NotSame(first, scope2.ServiceProvider.GetRequiredService<IPreparacionRespuestaService>());
    }

    [Fact]
    public async Task Repositorio_PrimariaSinResultadosNoInvocaEscriturasNiFallback()
    {
        var crud = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        QueryOptions? query = null;
        crud.Setup(x => x.GetAllAsync<ContextoPreparacionRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => query = x).ReturnsAsync(new QueryResult<ContextoPreparacionRow> { Success = true });
        var repo = new PreparacionRespuestaRepository(crud.Object);
        Assert.Null(await repo.Contexto(5, "DA", default));
        Assert.Equal(5L, query!.Filters["ID_RESPUESTA_RADICADO"]);
        Assert.Contains("system_plantilla_radicado_id_plantilla AS IdPlantilla", query.Columns);
        Assert.Contains("codigo_dest_externo AS IdDestinatario", query.Columns);
        Assert.All(crud.Invocations, x => Assert.Equal("GetAllAsync", x.Method.Name));
        crud.Verify(x => x.GetAllAsync<ContextoPreparacionRow>(It.IsAny<QueryOptions>()), Times.Once);
        crud.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Repositorio_FalloSinExcepcionNoEsListaVaciaExitosa()
    {
        var crud = new Mock<IDapperCrudEngine>();
        crud.Setup(x => x.GetAllAsync<ContextoPreparacionRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<ContextoPreparacionRow> { Success = false, ErrorMessage = "SELECT private-sentinel FROM x password=secret" });
        var exception = await Assert.ThrowsAsync<LecturaPreparacionException>(() =>
            new PreparacionRespuestaRepository(crud.Object).Contexto(5, "DA", default));
        Assert.Equal(LecturaPreparacion.Contexto, exception.Operation);
        Assert.DoesNotContain("private-sentinel", exception.Message);
    }

    [Fact]
    public async Task SobrecargaTipos_PreservaLegacyYDistingueFalloParaPreparacion()
    {
        var crud = new Mock<IDapperCrudEngine>();
        crud.Setup(x => x.GetAllAsync<ResponseDropdownDto>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<ResponseDropdownDto> { Success = false, ErrorMessage = "private-sentinel" });
        var repo = new SolicitaListaTiposRespuestaRepository(crud.Object, Mock.Of<ILogger<SolicitaListaTiposRespuestaRepository>>());
        Assert.Empty(await repo.SolicitaListaTiposRespuestaAsync("DA"));
        var diagnostic = new DatabaseOperationDiagnostics();
        Assert.Empty(await repo.SolicitaListaTiposRespuestaAsync("DA", diagnostic));
        Assert.True(diagnostic.Failed);
        Assert.Throws<DatabaseOperationDiagnosticException>(diagnostic.ThrowIfFailed);
    }

    [Theory]
    [InlineData("tipos")]
    [InlineData("firmas")]
    [InlineData("correo")]
    public async Task Servicio_FallosSinExcepcionSePropaganConOperacion(string stage)
    {
        var h = new PreparacionHarness { FailStage = stage };
        var result = await h.Get();
        Assert.False(result.success);
        Assert.Equal(500, PreparacionRespuestaErrorResponseFactory.HttpStatus(result));
        Assert.Equal(stage switch { "tipos" => "Tipos", "firmas" => "Firmas", _ => "Correo" }, result.meta!.Metadata!["Operation"]);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(result) + h.Logs);
    }

    [Theory]
    [InlineData(false, "DEPENDENCY_TIMEOUT")]
    [InlineData(true, null)]
    public async Task HttpProduction_RespuestaSerializadaCorrelacionYCausaSanitizada(bool unknown, string? technical)
    {
        var h = new PreparacionHarness();
        h.Lectura.Setup(x => x.Contexto(5, "DA", It.IsAny<CancellationToken>())).ThrowsAsync(
            new LecturaPreparacionException(LecturaPreparacion.Contexto, unknown
                ? new Exception(new string('x', 2000) + "password=private-sentinel C:\\private\\document.pdf SELECT private-sentinel")
                : new TimeoutException("password=private-sentinel C:\\private\\document.pdf SELECT private-sentinel")));
        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("PREPARACION_READ_FAILED", root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        var meta = root.GetProperty("meta");
        var requestId = meta.GetProperty("RequestId").GetString();
        Assert.Equal(requestId, response.Headers.GetValues("X-Request-Id").Single());
        Assert.Contains(requestId!, h.Logs);
        Assert.Equal("Contexto", meta.GetProperty("Metadata").GetProperty("Operation").GetString());
        if (technical is not null) Assert.Equal(technical, meta.GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        else Assert.False(meta.GetProperty("Metadata").TryGetProperty("TechnicalCode", out _));
        Assert.DoesNotContain("private-sentinel", body + h.Logs);
        Assert.DoesNotContain("document.pdf", body + h.Logs);
        Assert.DoesNotContain("SELECT", body + h.Logs);
    }

    [Fact]
    public async Task HttpProduction_ContratoSinAdjuntosYConfirmacionDeshabilitada()
    {
        var h = new PreparacionHarness();
        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(5L, data.GetProperty("contexto").GetProperty("idRespuestaRadicado").GetInt64());
        Assert.False(data.GetProperty("puedeConfirmar").GetBoolean());
        Assert.True(data.GetProperty("correoPrincipal").GetProperty("soloLectura").GetBoolean());
        Assert.False(data.TryGetProperty("adjuntos", out _));
        Assert.False(data.TryGetProperty("cantidadAdjuntos", out _));
        Assert.False(data.TryGetProperty("operationId", out _));
    }

    [Theory]
    [InlineData("idTareaWf=texto")]
    [InlineData("idTareaWf=0")]
    [InlineData("")]
    public async Task HttpProduction_RequestInvalidoConservaEnvelope(string query)
    {
        var h = new PreparacionHarness();
        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?" + query);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("PREPARACION_REQUEST_INVALID", json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString()));
        h.Lectura.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task OpenApi_DescribePermisosEstadosYConsultaSinEfectos()
    {
        using var host = await new PreparacionHarness().Host();
        var response = await host.GetTestClient().GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var operation = doc.RootElement.GetProperty("paths")
            .GetProperty("/api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion").GetProperty("get");
        Assert.Contains("sin escrituras", operation.GetProperty("summary").GetString());
        Assert.Contains("ra.gestion.respuesta", operation.GetProperty("description").GetString());
        Assert.True(operation.GetProperty("security")[0].TryGetProperty("Bearer", out _));
        foreach (var code in new[] { "200", "400", "401", "403", "409", "500" })
            Assert.True(operation.GetProperty("responses").TryGetProperty(code, out _));
    }

    [Fact]
    public async Task HttpProduction_AnonimoEsRechazadoAntesDelServicio()
    {
        var h = new PreparacionHarness();
        using var host = await h.Host();
        var client = host.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Test-Anonymous", "true");
        var response = await client.GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        h.Lectura.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task HttpProduction_FalloSinExcepcionConservaOperacionYCorrelacion()
    {
        var h = new PreparacionHarness { FailStage = "correo" };
        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var meta = json.RootElement.GetProperty("meta");
        Assert.Equal("Correo", meta.GetProperty("Metadata").GetProperty("Operation").GetString());
        Assert.False(meta.GetProperty("Metadata").TryGetProperty("TechnicalCode", out _));
        Assert.Equal(meta.GetProperty("RequestId").GetString(), response.Headers.GetValues("X-Request-Id").Single());
        Assert.Contains(meta.GetProperty("RequestId").GetString()!, h.Logs);
        Assert.Equal("PREPARACION_READ_FAILED", json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
    }
}

internal sealed class PreparacionHarness
{
    public Mock<IPreparacionRespuestaRepository> Lectura { get; } = new();
    public Mock<ISolicitaCorreoElectronicoRemitenteRepository> Correo { get; } = new();
    public Mock<ISolicitaListaFirmasAutorizadasDocumentoRepository> Firmas { get; } = new();
    public Mock<ISolicitaListaTiposRespuestaRepository> Tipos { get; } = new();
    public Mock<IWorkflowPreviewIdentityRepository> IdentidadWorkflow { get; } = new();
    public Mock<IWorkflowTaskPreviewRepository> TareasWorkflow { get; } = new();
    public IReadOnlyList<WorkflowPreviewIdentityRow> IdentidadesWorkflow { get; set; } =
        [new() { WorkflowUserId = 101, WorkflowRouteId = 1 }];
    public IReadOnlyList<WorkflowPreviewTaskRow> EstadosWorkflow { get; set; } =
        [new() { StateId = 9, TaskId = 7, RouteId = 1, WorkflowUserId = 101 }];
    public ContextoPreparacionRow Contexto { get; } = new() { IdRespuesta = 5, IdTarea = 7, IdRuta = 1, IdResponsable = 11,
        IdPropietario = 11, IdArea = 3, IdPlantilla = 1, IdDestinatario = 2, Radicado = "TEST-5", FechaVence = new(2026, 12, 1) };
    public ActorPreparacion Actor { get; } = new(11, 2, "DA", true) { AliasWorkflow = "WF" };
    public string? Email { get; set; } = "destino@example.test";
    public long? PreviousSigner { get; set; }
    public string Html { get; set; } = "<p>primera versión</p>";
    public string? FailStage { get; set; }
    public IReadOnlyList<SolicitudPreparacionRow> Requests { get; set; } = [];
    public PreparacionRespuestaService Service { get; }
    public string Logs => string.Join("\n", logs);
    private readonly List<string> logs = [];

    public PreparacionHarness()
    {
        Lectura.Setup(x => x.Contexto(5, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(() => Contexto);
        Lectura.Setup(x => x.Identidad(11, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new IdentidadPreparacionRow
            { Id = 11, IdEmpresa = 2, IdArea = 3, Nombre = "Principal", Cargo = "Gestor" });
        IdentidadWorkflow.Setup(x => x.FindByManagementUserAsync(11, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => IdentidadesWorkflow);
        TareasWorkflow.Setup(x => x.FindActiveAsync(7, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => EstadosWorkflow);
        Lectura.Setup(x => x.Politica(It.IsAny<ContextoPreparacionRow>(), 2, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PoliticaPreparacionRow { Canal = 0, FirmaDigital = 0, CorreoCertificado = 0 });
        Lectura.Setup(x => x.Solicitudes(5, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(() => Requests);
        Lectura.Setup(x => x.UltimoFirmante(5, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(() => PreviousSigner);
        Lectura.Setup(x => x.Documentos(5, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(() =>
            new RaEditorDocument[] { new() { DocumentId = 1, DocumentHtml = Html, UpdatedAt = new DateTime(2026, 1, 1) } });
        Correo.Setup(x => x.SolicitaCorreoElectronicoRemitenteAsync(1, 2, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync((long _, long _, string _, DatabaseOperationDiagnostics d) =>
            {
                if (FailStage == "correo") d.Capture("read-primary-email", null);
                return new AppResponses<string> { success = true, data = Email ?? "", meta = new() { Status = string.IsNullOrEmpty(Email) ? "empty" : "success" } };
            });
        Firmas.Setup(x => x.SolicitaListaFirmasAutorizadasDocumentoAsync(11, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync((long _, string _, DatabaseOperationDiagnostics d) =>
            {
                if (FailStage == "firmas") d.Capture("read-authorized-signers", null);
                return new List<FirmaPermitidaSolicitudRow> { new() { Id = 12, NombreRemitente = "Delegado", CargoRemite = "Jefe" } };
            });
        Tipos.Setup(x => x.SolicitaListaTiposRespuestaAsync("DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync((string _, DatabaseOperationDiagnostics d) =>
            {
                if (FailStage == "tipos") d.Capture("read-response-types", null);
                return new List<ResponseDropdownDto> { new() { Id = 1, Descripcion = "Respuesta" } };
            });
        var logger = new Mock<ILogger<PreparacionRespuestaService>>();
        logger.Setup(x => x.Log(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception?>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()))
            .Callback(new InvocationAction(x => logs.Add(x.Arguments[2].ToString()!)));
        Service = new(Lectura.Object, Correo.Object, Firmas.Object, Tipos.Object, new PoliticaPreparacionRespuesta(),
            logger.Object, IdentidadWorkflow.Object, TareasWorkflow.Object);
    }

    public Task<AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaDto?>> Get()
        => Service.Preparar(5, 7, Actor, "trace472");

    public async Task<IHost> Host(IPreparacionRespuestaService? service = null, ActorPreparacion? actor = null) => await new HostBuilder().ConfigureWebHost(web => web.UseTestServer()
        .UseEnvironment(Environments.Production).ConfigureServices(services =>
        {
            services.AddLogging();
            services.AddHttpContextAccessor();
            if (actor is null) services.AddScoped<ICurrentUserService, CurrentUserService>();
            else
            {
                var user = new Mock<ICurrentUserService>();
                user.SetupGet(x => x.UsuarioIdInt).Returns(actor.UsuarioId);
                user.SetupGet(x => x.Alias).Returns(actor.Alias);
                user.Setup(x => x.GetClaimValue("emp")).Returns(actor.EmpresaId.ToString());
                user.Setup(x => x.GetClaimValue("defaulaliaswf")).Returns(actor.AliasWorkflow);
                user.Setup(x => x.HasPermission("ra.gestion.respuesta")).Returns(actor.GestionRespuesta);
                services.AddSingleton(user.Object);
            }
            services.AddSingleton<IPreparacionRespuestaService>(service ?? Service);
            services.AddAuthentication("Scrum472").AddScheme<AuthenticationSchemeOptions, PreparacionAuthentication>("Scrum472", _ => { });
            services.AddAuthorization();
            services.AddControllers().AddApplicationPart(typeof(DocuArchiApi::DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaController).Assembly)
                .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo { Title = "Preparación SCRUM-472", Version = "v1" });
                options.DocInclusionPredicate((_, api) => api.ActionDescriptor.RouteValues["controller"] == "PreparacionRespuesta");
                options.OperationFilter<DocuArchiApi::DocuArchi.Api.Infrastructure.Swagger.PreparacionRespuestaOperationFilter>();
                options.DocumentFilter<DocuArchiApi::DocuArchi.Api.Infrastructure.Swagger.PreparacionRespuestaSecurityFilter>();
                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme { Type = Microsoft.OpenApi.SecuritySchemeType.Http, Scheme = "bearer" });
            });
        }).Configure(app => { app.UseRouting(); app.UseSwagger(); app.UseAuthentication(); app.UseAuthorization(); app.UseEndpoints(x => x.MapControllers()); })).StartAsync();
}

public sealed class PreparacionAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(Request.Headers.ContainsKey("X-Test-Anonymous")
        ? AuthenticateResult.NoResult() : AuthenticateResult.Success(new AuthenticationTicket(
        new ClaimsPrincipal(new ClaimsIdentity([new("usuarioid", "11"), new("emp", "2"), new("defaulalias", "DA"), new("defaulaliaswf", "WF"),
            new("perm", "ra.gestion.respuesta")], Scheme.Name)), Scheme.Name)));
}
