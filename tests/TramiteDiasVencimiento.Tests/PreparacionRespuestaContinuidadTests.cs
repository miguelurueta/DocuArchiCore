using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class PreparacionRespuestaContinuidadTests
{
    [Fact]
    public async Task HuellaCanonica_ConservaVersionYEstructuraAnterior()
    {
        var h = new PreparacionHarness();
        var resultado = await h.Get();
        Assert.True(resultado.success);
        // Capturada antes de 2.8/2.9 con IdPropietario=IdResponsable; detecta la omisión de la propiedad.
        Assert.Equal("v1:22DD9779A51DB146B524D24F7EA3A54B8F2A7B1DCF85E1AB6ECCDDD1894C4E4A",
            resultado.data!.ReferenciaPreparacion);
        Assert.Equal("preparacion-v1", resultado.meta!.ResponseVersion);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(22)]
    [InlineData(11)]
    public async Task Huella_UsaResponsableComoPropietarioSinModificarContexto(int? propietarioRecibido)
    {
        var h = new PreparacionHarness();
        h.Contexto.IdPropietario = h.Contexto.IdResponsable;
        var canonica = await h.Get();
        Assert.True(canonica.success);
        h.Contexto.IdPropietario = propietarioRecibido;
        var antes = JsonSerializer.Serialize(h.Contexto);

        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var referencia = json.RootElement.GetProperty("data").GetProperty("referenciaPreparacion").GetString();
        Assert.True(canonica.data!.ReferenciaPreparacion == referencia,
            "La huella debe conservar el propietario canónico obtenido del responsable. Referencia canónica: " + canonica.data.ReferenciaPreparacion);
        Assert.Equal(antes, JsonSerializer.Serialize(h.Contexto));
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
        Assert.Equal(json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString(), response.Headers.GetValues("X-Request-Id").Single());
    }

    [Theory]
    [InlineData("radicado")]
    [InlineData("vencimiento")]
    [InlineData("documento")]
    public async Task Huella_CambioOperativoSigueInvalidandoReferencia(string campo)
    {
        var h = new PreparacionHarness();
        var original = await h.Get();
        if (campo == "radicado") h.Contexto.Radicado = "TEST-OTRO";
        if (campo == "vencimiento") h.Contexto.FechaVence = h.Contexto.FechaVence.AddDays(1);
        if (campo == "documento") h.Html = "<p>segunda versión</p>";
        var modificada = await h.Get();
        Assert.True(original.success);
        Assert.True(modificada.success);
        Assert.NotEqual(original.data!.ReferenciaPreparacion, modificada.data!.ReferenciaPreparacion);
    }

    [Fact]
    public async Task ResponsableActual_PuedePrepararConPropietarioHistoricoDistinto()
    {
        var harness = new PreparacionHarness();
        harness.Contexto.IdPropietario = 22;

        var response = await harness.Get();

        Assert.True(response.success, response.message);
        Assert.Equal(22, harness.Contexto.IdPropietario);
        Assert.Equal(harness.Actor.UsuarioId, harness.Contexto.IdResponsable);
        Assert.Equal(5, response.data!.Contexto.IdRespuestaRadicado);
        Assert.False(response.data.PuedeConfirmar);
    }

    [Theory]
    [InlineData(11, 22)]
    [InlineData(22, 22)]
    [InlineData(99, 22)]
    [InlineData(11, 0)]
    [InlineData(11, -1)]
    public async Task PropiedadHistoricaYMismaArea_NoConcedenResponsabilidad(int propietario, int responsable)
    {
        var h = new PreparacionHarness();
        h.Contexto.IdPropietario = propietario;
        h.Contexto.IdResponsable = responsable;
        var response = await h.Get();
        Assert.Equal("PREPARACION_FORBIDDEN", response.message);
        Assert.Null(response.data);
        Assert.Contains("reason=RESPONSABLE_NO_COINCIDENTE", h.Logs);
        h.IdentidadWorkflow.VerifyNoOtherCalls();
        h.TareasWorkflow.VerifyNoOtherCalls();
        h.Correo.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("sin_permiso", "PERMISO_AUSENTE")]
    [InlineData("identidad_ausente", "IDENTIDAD_NO_HABILITADA")]
    [InlineData("identidad_ajena", "IDENTIDAD_NO_COINCIDENTE")]
    [InlineData("empresa_ajena", "EMPRESA_NO_COINCIDENTE")]
    [InlineData("area_ajena", "AREA_NO_COINCIDENTE")]
    [InlineData("area_incompleta", "AREA_NO_COINCIDENTE")]
    public async Task ControlesDeIdentidad_SeConservanAntesDeAsignacion(string caso, string motivo)
    {
        var h = new PreparacionHarness();
        var actor = caso == "sin_permiso" ? h.Actor with { GestionRespuesta = false }
            : caso == "empresa_ajena" ? h.Actor with { EmpresaId = 99 } : h.Actor;
        if (caso == "identidad_ausente")
            h.Lectura.Setup(x => x.Identidad(11, "DA", It.IsAny<CancellationToken>())).ReturnsAsync((IdentidadPreparacionRow?)null);
        if (caso == "identidad_ajena")
            h.Lectura.Setup(x => x.Identidad(11, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new IdentidadPreparacionRow
                { Id = 99, IdEmpresa = 2, IdArea = 3 });
        if (caso == "area_ajena") h.Contexto.IdArea = 99;
        if (caso == "area_incompleta") h.Contexto.IdArea = 0;
        var result = await h.Service.Preparar(5, 7, actor, "trace499-identidad");
        Assert.Equal("PREPARACION_FORBIDDEN", result.message);
        Assert.Null(result.data);
        Assert.Contains("reason=" + motivo, h.Logs);
        h.IdentidadWorkflow.VerifyNoOtherCalls();
        h.TareasWorkflow.VerifyNoOtherCalls();
        h.Correo.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("alias_ausente", 403, "ALIAS_WORKFLOW_AUSENTE")]
    [InlineData("relacion_ausente", 403, "RELACION_WORKFLOW_AUSENTE")]
    [InlineData("relacion_invalida", 403, "RELACION_WORKFLOW_AUSENTE")]
    [InlineData("relacion_ambigua", 409, "RELACION_WORKFLOW_AMBIGUA")]
    [InlineData("estado_ausente", 403, "ESTADO_WORKFLOW_AUSENTE")]
    [InlineData("estado_ambiguo", 409, "ESTADO_WORKFLOW_AMBIGUO")]
    [InlineData("estado_ajeno", 403, "ASIGNACION_AJENA")]
    [InlineData("estado_sin_usuario", 403, "ASIGNACION_AJENA")]
    [InlineData("ruta_cruzada", 409, "CONTEXTO_WORKFLOW_INCONSISTENTE")]
    [InlineData("tarea_cruzada", 409, "CONTEXTO_WORKFLOW_INCONSISTENTE")]
    public async Task AsignacionReal_ExigeRelacionYEstadoUnivocos(string caso, int status, string motivo)
    {
        var h = new PreparacionHarness();
        h.Contexto.IdPropietario = 22;
        var actor = caso == "alias_ausente" ? h.Actor with { AliasWorkflow = "" } : h.Actor;
        if (caso == "relacion_ausente") h.IdentidadesWorkflow = [];
        if (caso == "relacion_invalida") h.IdentidadesWorkflow = [new() { WorkflowUserId = 0 }];
        if (caso == "relacion_ambigua") h.IdentidadesWorkflow = [new() { WorkflowUserId = 101 }, new() { WorkflowUserId = 102 }];
        if (caso == "estado_ausente") h.EstadosWorkflow = [];
        if (caso == "estado_ambiguo") h.EstadosWorkflow = [new() { StateId = 8 }, new() { StateId = 9 }];
        if (caso == "estado_ajeno") h.EstadosWorkflow[0].WorkflowUserId = 102;
        if (caso == "estado_sin_usuario") h.EstadosWorkflow[0].WorkflowUserId = null;
        if (caso == "ruta_cruzada") h.EstadosWorkflow[0].RouteId = 2;
        if (caso == "tarea_cruzada") h.EstadosWorkflow[0].TaskId = 88;
        var result = await h.Service.Preparar(5, 7, actor, "trace499-asignacion");
        Assert.Equal(status, PreparacionRespuestaErrorResponseFactory.HttpStatus(result));
        Assert.Null(result.data);
        Assert.Contains("reason=" + motivo, h.Logs);
        Assert.DoesNotContain(motivo, JsonSerializer.Serialize(result));
        h.Correo.VerifyNoOtherCalls();
        h.Firmas.VerifyNoOtherCalls();
        h.Tipos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, 409)]
    [InlineData(true, 403)]
    public async Task CruceDeTarea_NoRevelaConflictoAAjenos(bool ajeno, int status)
    {
        var h = new PreparacionHarness();
        if (ajeno) h.Contexto.IdResponsable = 22;
        var result = await h.Service.Preparar(5, 88, h.Actor, "trace499-cruce");
        Assert.Equal(status, PreparacionRespuestaErrorResponseFactory.HttpStatus(result));
        h.TareasWorkflow.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("relacion", false, "Identidad", "DEPENDENCY_TIMEOUT")]
    [InlineData("estado", false, "Contexto", "DEPENDENCY_TIMEOUT")]
    [InlineData("estado", true, "Contexto", null)]
    public async Task HttpProduction_FalloWorkflowConservaCausaYSanitiza(string punto, bool desconocido,
        string operacion, string? codigoTecnico)
    {
        var h = new PreparacionHarness();
        h.Contexto.IdPropietario = 22;
        Exception causa = desconocido ? new Exception(new string('x', 2200) + " password=private499 C:\\privado499\\documento SELECT privado499")
            : new TimeoutException("password=private499 C:\\privado499\\documento SELECT privado499");
        if (punto == "relacion")
            h.IdentidadWorkflow.Setup(x => x.FindByManagementUserAsync(11, "WF", It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        else h.TareasWorkflow.Setup(x => x.FindActiveAsync(7, "WF", It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;
        Assert.Equal("PREPARACION_READ_FAILED", root.GetProperty("message").GetString());
        Assert.Equal("PREPARACION_READ_FAILED", root.GetProperty("errors")[0].GetProperty("Code").GetString());
        var meta = root.GetProperty("meta");
        Assert.Equal("preparacion", meta.GetProperty("Metadata").GetProperty("Stage").GetString());
        Assert.Equal(operacion, meta.GetProperty("Metadata").GetProperty("Operation").GetString());
        if (codigoTecnico is null) Assert.False(meta.GetProperty("Metadata").TryGetProperty("TechnicalCode", out _));
        else Assert.Equal(codigoTecnico, meta.GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        var requestId = meta.GetProperty("RequestId").GetString();
        Assert.Equal(requestId, response.Headers.GetValues("X-Request-Id").Single());
        Assert.Contains(requestId!, h.Logs);
        Assert.Contains("reason=LECTURA_FALLIDA", h.Logs);
        foreach (var privateText in new[] { "private499", "privado499", "SELECT", "password=", "documento", " at " })
            Assert.DoesNotContain(privateText, body + h.Logs);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HttpProduction_AccesoConservaContratoYRechazoNoFiltraMotivo(bool ajeno)
    {
        var h = new PreparacionHarness();
        h.Contexto.IdPropietario = 22;
        if (ajeno) h.Contexto.IdResponsable = 99;
        using var host = await h.Host();
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal(ajeno ? HttpStatusCode.Forbidden : HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
        Assert.Equal(json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString(), response.Headers.GetValues("X-Request-Id").Single());
        if (ajeno)
        {
            Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data").ValueKind);
            Assert.Equal("PREPARACION_FORBIDDEN", json.RootElement.GetProperty("message").GetString());
            Assert.DoesNotContain("RESPONSABLE_NO_COINCIDENTE", body);
        }
        else
        {
            Assert.Equal(5, json.RootElement.GetProperty("data").GetProperty("contexto").GetProperty("idRespuestaRadicado").GetInt64());
            Assert.False(json.RootElement.GetProperty("data").GetProperty("puedeConfirmar").GetBoolean());
        }
    }

    [Fact]
    public async Task Repeticion_PreservaHistoriaYNoInvocaEscrituras()
    {
        var h = new PreparacionHarness();
        h.Contexto.IdPropietario = 22;
        var before = JsonSerializer.Serialize(h.Contexto);
        var first = await h.Get();
        var second = await h.Get();
        Assert.True(first.success);
        Assert.True(second.success);
        Assert.Equal(first.data!.ReferenciaPreparacion, second.data!.ReferenciaPreparacion);
        Assert.Equal(before, JsonSerializer.Serialize(h.Contexto));
        h.TareasWorkflow.Verify(x => x.FindActiveAsync(7, "WF", It.IsAny<CancellationToken>()), Times.Exactly(2));
        h.Lectura.Verify(x => x.Contexto(5, "DA", It.IsAny<CancellationToken>()), Times.Exactly(2));
        Assert.NotEmpty(second.data.Bloqueos);
        Assert.False(second.data.PuedeConfirmar);
    }

    [Fact]
    public async Task CancelacionWorkflow_NoSeConvierteEn403Ni500()
    {
        var h = new PreparacionHarness();
        using var source = new CancellationTokenSource();
        h.TareasWorkflow.Setup(x => x.FindActiveAsync(7, "WF", source.Token)).Returns(() =>
        {
            source.Cancel();
            return Task.FromCanceled<IReadOnlyList<WorkflowPreviewTaskRow>>(source.Token);
        });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => h.Service.Preparar(5, 7, h.Actor, "trace499-cancel", source.Token));
        h.Correo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task IdentidadGestion_ConsultaFiltraActividadYHabilitacionRespuesta()
    {
        QueryOptions? options = null;
        var crud = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        crud.Setup(x => x.GetAllAsync<IdentidadPreparacionRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(query => options = query)
            .ReturnsAsync(new QueryResult<IdentidadPreparacionRow> { Success = true });
        Assert.Null(await new PreparacionRespuestaRepository(crud.Object).Identidad(11, "DA", default));
        Assert.Equal(11, options!.Filters["id_Remit_Dest_Int"]);
        Assert.Equal(1, options.Filters["Estado_Usuario"]);
        Assert.Equal(1, options.Filters["estado_usuario_para_gestion_respuesta"]);
        Assert.Equal("DA", options.DefaultAlias);
        Assert.All(crud.Invocations, invocation => Assert.Equal("GetAllAsync", invocation.Method.Name));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HttpProduction_ResultadoWorkflowFallidoNoSeVuelveDenegacion(bool conCausa)
    {
        var h = new PreparacionHarness();
        var crud = new Mock<IDapperCrudEngine>();
        var failed = new QueryResult<WorkflowPreviewIdentityRow>
            { Success = false, ErrorMessage = "SELECT private499 password=private499 C:\\privado499" };
        if (conCausa)
            typeof(QueryResult<WorkflowPreviewIdentityRow>).GetProperty("Cause",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .SetValue(failed, new TimeoutException("private499"));
        crud.Setup(x => x.GetAllAsync<WorkflowPreviewIdentityRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(failed);
        var service = new PreparacionRespuestaService(h.Lectura.Object, h.Correo.Object, h.Firmas.Object, h.Tipos.Object,
            new PoliticaPreparacionRespuesta(), NullLogger<PreparacionRespuestaService>.Instance,
            new WorkflowPreviewIdentityRepository(crud.Object, new MySqlWorkflowDatabaseDialect()), h.TareasWorkflow.Object);
        using var host = await h.Host(service);
        var response = await host.GetTestClient().GetAsync("/api/gestion-correspondencia/respuestas/5/preparacion?idTareaWf=7");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal("PREPARACION_READ_FAILED", json.RootElement.GetProperty("message").GetString());
        Assert.Equal("Identidad", json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("Operation").GetString());
        if (conCausa) Assert.Equal("DEPENDENCY_TIMEOUT", json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        else Assert.False(json.RootElement.GetProperty("meta").GetProperty("Metadata").TryGetProperty("TechnicalCode", out _));
        Assert.DoesNotContain("private499", body);
        Assert.DoesNotContain("privado499", body);
        h.Correo.VerifyNoOtherCalls();
        h.TareasWorkflow.VerifyNoOtherCalls();
    }
}

public sealed class PreparacionRespuestaComposicionTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DiModular_ResuelveLectoresConAmbosOrdenes(bool workflowPrimero)
    {
        var h = new PreparacionHarness();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(Mock.Of<IDapperCrudEngine>());
        services.AddSingleton(h.Correo.Object);
        services.AddSingleton(h.Firmas.Object);
        services.AddSingleton(h.Tipos.Object);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["DbEngine"] = "mysql" }).Build();
        if (workflowPrimero) DocuArchi.Api.Infrastructure.DependencyInjection.WorkflowTerminarServiceCollectionExtensions.AddWorkflowTerminar(services, config);
        DocuArchi.Api.Infrastructure.DependencyInjection.GestionCorrespondenciaRespuestaServiceCollectionExtensions.AddGestionCorrespondenciaRespuesta(services, config);
        if (!workflowPrimero) DocuArchi.Api.Infrastructure.DependencyInjection.WorkflowTerminarServiceCollectionExtensions.AddWorkflowTerminar(services, config);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();
        Assert.IsType<WorkflowPreviewIdentityRepository>(scope.ServiceProvider.GetRequiredService<IWorkflowPreviewIdentityRepository>());
        Assert.IsType<WorkflowTaskPreviewRepository>(scope.ServiceProvider.GetRequiredService<IWorkflowTaskPreviewRepository>());
        Assert.IsType<PreparacionRespuestaService>(scope.ServiceProvider.GetRequiredService<IPreparacionRespuestaService>());
    }
}
