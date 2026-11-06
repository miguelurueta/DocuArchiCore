using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.TipoTramite;
using Moq;
using Xunit;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    private static Fixture PrepararFixtureTraspasoWorkflow()
    {
        var fx = PrepararFixtureWorkflow();
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = BuildTipoDocEntrante(1) });
        var alta = RespuestaAltaPrueba(); alta.ReturnRegistraRadicacion.IdEstadoRadicado = 0;
        fx.RegistrarRepo.Setup(r => r.RegistrarRadicacionEntranteAsync(
            It.IsAny<RegistrarRadicacionEntranteRequestDto>(), 55, 10, "DA", It.IsAny<string>(), It.IsAny<int>(), "RADICACION",
            It.IsAny<SystemPlantillaRadicado>(), It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>(),
            It.IsAny<ParametrosRadicadosDto>(), It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<RegistrarRadicacionEntranteResponseDto> { success = true, data = alta });
        return fx;
    }

    [Fact]
    public async Task ModalidadWorkflow_AltaSinEstadoDaEntregaTareaParaContinuarEnWorkflow()
    {
        var fx = PrepararFixtureWorkflow();
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = BuildTipoDocEntrante(1) });
        var alta = RespuestaAltaPrueba();
        alta.ReturnRegistraRadicacion.IdEstadoRadicado = 0;
        fx.RegistrarRepo.Setup(r => r.RegistrarRadicacionEntranteAsync(
            It.IsAny<RegistrarRadicacionEntranteRequestDto>(), 55, 10, "DA", It.IsAny<string>(), It.IsAny<int>(), "RADICACION",
            It.IsAny<SystemPlantillaRadicado>(), It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>(),
            It.IsAny<ParametrosRadicadosDto>(), It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<RegistrarRadicacionEntranteResponseDto> { success = true, data = alta });
        var resultado = await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);
        Assert.True(resultado.success);
        Assert.Equal(0, resultado.data.ReturnRegistraRadicacion.IdEstadoRadicado);
        Assert.True(resultado.data.MetadataOperativa.TryGetValue("idTareaWorkflow", out var tarea), "Falta la tarea de continuidad Workflow después del alta modalidad1.");
        Assert.True(Convert.ToInt64(tarea) > 0);
        Assert.True((bool)resultado.data.MetadataOperativa["traspasoWorkflowConfirmado"]!);
        var creacion = Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations);
        Assert.Equal("RegistrarTareaWorkflowSinSeleccionAsync", creacion.Method.Name);
        Assert.Equal(901, creacion.Arguments[5]);
        Assert.Equal(18, creacion.Arguments[4]);
        Assert.Equal(0, creacion.Arguments[9]);
        Assert.DoesNotContain(fx.RaRadEstadosModuloRadicacionRepository.Invocations, x => x.Method.Name is "ActualizaVinculosWorkflowRadicacion" or "ConfirmarVinculoWorkflowRadicacionAsync");
    }

    [Theory]
    [InlineData("cuenta")]
    [InlineData("ruta")]
    [InlineData("identidad")]
    public async Task ModalidadWorkflow_RechazaContextoIncompatibleAntesDelAlta(string caso)
    {
        var fx = PrepararFixtureTraspasoWorkflow();
        if (caso == "cuenta")
        {
            var cuenta = BuildUsuarioWorkflow(901, 7); cuenta.ESTADO_USUARIO = 0;
            fx.UsuarioWorkflowRepository.Setup(r => r.SolicitaEstructuraIdUsuarioWorkflowId(901, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
                .ReturnsAsync(new MiApp.Repository.ErrorController.AppResponse<MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow> { Success = true, Data = cuenta });
        }
        if (caso == "ruta")
        {
            var tipo = BuildTipoDocEntrante(1); tipo.id_ruta = 2;
            fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
                .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = tipo });
        }
        if (caso == "identidad") fx.IdentityRepo.Setup(r => r.FindByManagementUserAsync(10, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewIdentityRow>());
        var result = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);
        Assert.False(result.success); ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("desconocida")]
    [InlineData("sin-causa")]
    [InlineData("rollback")]
    [InlineData("commit")]
    public async Task ModalidadWorkflow_HttpProductionComunicaFalloParcialSinFiltrarCausa(string caso)
    {
        var fx = PrepararFixtureTraspasoWorkflow();
        const string privado = "SELECT password FROM private_table; C:\\private\\secret.txt; token=secret-token; PRIVATE_DOCUMENT_SENTINEL";
        fx.RaRadEstadosModuloRadicacionRepository.As<ITraspasoAutomaticoWorkflowRadicacion>()
            .Setup(r => r.ConfirmarTraspasoAutomaticoWorkflowAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<Func<long, Task<AppResponses<RegistroTareaWorkflowResultDto>>>>(), It.IsAny<DatabaseOperationDiagnostics>()))
            .Returns((string a, int b, int c, int d, string e, string f, int g, int h,
                Func<long, Task<AppResponses<RegistroTareaWorkflowResultDto>>> crear, DatabaseOperationDiagnostics diagnostico) =>
            {
                if (caso == "commit") diagnostico.AttemptCommit();
                diagnostico.Capture("confirmar-vinculos-traspaso", caso == "sin-causa" ? null : caso == "desconocida" ? new InvalidOperationException(new string('x', 1400) + privado) : new TimeoutException(privado));
                if (caso == "rollback") diagnostico.CaptureSecondary("rollback-traspaso-da", new InvalidOperationException(privado));
                return Task.FromResult(new AppResponses<RegistroTareaWorkflowResultDto> { success = false, data = null!, errors = [] });
            });
        var (app, cliente, logs) = await IniciarHostPropietario(fx); await using var lifetime = app; using var http = cliente;
        using var response = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", BuildRequest());
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var texto = await response.Content.ReadAsStringAsync(); using var json = JsonDocument.Parse(texto);
        var root = json.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("RADICACION_TRASPASO_WORKFLOW_FALLIDO", root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(77, root.GetProperty("data").GetProperty("ReturnRegistraRadicacion").GetProperty("IdRadicado").GetInt32());
        Assert.Equal(0, root.GetProperty("data").GetProperty("ReturnRegistraRadicacion").GetProperty("IdEstadoRadicado").GetInt32());
        var meta = root.GetProperty("meta"); var metadata = meta.GetProperty("Metadata");
        Assert.True(metadata.GetProperty("AltaRadicacionConfirmada").GetBoolean());
        Assert.Equal("confirmar-traspaso-modalidad-workflow", metadata.GetProperty("Operation").GetString());
        if (caso == "commit") Assert.Equal("RADICACION_TRASPASO_COMMIT_OUTCOME_UNKNOWN", metadata.GetProperty("TechnicalCode").GetString());
        if (caso is "desconocida" or "sin-causa") Assert.Contains("causa más precisa", metadata.GetProperty("TechnicalDetail").GetString());
        if (caso == "rollback") Assert.Equal("rollback-workflow-radicacion", metadata.GetProperty("SecondaryErrors")[0].GetProperty("Operation").GetString());
        var log = Assert.Single(logs.Entries);
        Assert.Null(log.Exception);
        Assert.Equal(meta.GetProperty("RequestId").GetString(), log.Fields["RequestId"]);
        Assert.Equal(metadata.GetProperty("Stage").GetString(), log.Fields["Stage"]);
        Assert.Equal(metadata.GetProperty("Operation").GetString(), log.Fields["Operation"]);
        Assert.Equal("RADICACION_TRASPASO_WORKFLOW_FALLIDO", log.Fields["ErrorCode"]);
        Assert.True(Convert.ToInt64(log.Fields["DurationMs"]) >= 0);
        Assert.Equal(10, log.Fields["UsuarioId"]);
        foreach (var valor in new[] { "private_table", "secret.txt", "secret-token", "SELECT password", "PRIVATE_DOCUMENT_SENTINEL", "System.TimeoutException" })
        { Assert.DoesNotContain(valor, texto); Assert.DoesNotContain(valor, log.Message); }
    }

    [Fact]
    public async Task ModalidadWorkflow_HttpProductionConservaContratoDeAltaExitosa()
    {
        var fx = PrepararFixtureTraspasoWorkflow();
        var (app, cliente, logs) = await IniciarHostPropietario(fx); await using var lifetime = app; using var http = cliente;
        using var response = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", BuildRequest());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(0, doc.RootElement.GetProperty("data").GetProperty("ReturnRegistraRadicacion").GetProperty("IdEstadoRadicado").GetInt32());
        Assert.Equal(321, doc.RootElement.GetProperty("data").GetProperty("MetadataOperativa").GetProperty("idTareaWorkflow").GetInt64());
        Assert.Empty(logs.Entries);
    }
}
