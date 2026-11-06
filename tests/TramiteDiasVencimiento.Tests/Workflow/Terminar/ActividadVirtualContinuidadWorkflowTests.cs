using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Services.Service.Mapping;
using System.Text.Json;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class ActividadVirtualContinuidadWorkflowTests
{
    [Theory]
    [InlineData(false, 200)]
    [InlineData(true, 409)]
    public async Task GetProductionConservaContratoYCorrelacionParaOrigenVirtual(bool grupoInvalido, int http)
    {
        var h = Crear(WorkflowNormalDestinationPolicy.ResponsibleUser);
        if (grupoInvalido)
            h.Destinos.Setup(x => x.ResolveAsync(It.IsAny<WorkflowVirtualDestinationKind>(), 1114, 9, "WF", "DA", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WorkflowVirtualDestinationResult(WorkflowVirtualDestinationStatus.Ready, 179, 86, 128));
        var mapper = new MapperConfiguration(x => x.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var service = new ConsultarTransicionesDisponiblesService(h.Autorizacion.Object, h.Tareas.Object, h.Resolver,
            mapper, NullLogger<ConsultarTransicionesDisponiblesService>.Instance);
        using var original = new Scrum428HttpFactory(WorkflowFailureCause.Unsatisfied);
        using var factory = original.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IConsultarTransicionesDisponiblesService>();
            s.AddSingleton<IConsultarTransicionesDisponiblesService>(service);
        }));
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        client.DefaultRequestHeaders.Add("X-Correlation-ID", "scrum487-virtual-http");
        using var response = await client.GetAsync("/api/workflow/tareas/1114/transiciones");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(http, (int)response.StatusCode);
        using var parsed = JsonDocument.Parse(body);
        var json = parsed.RootElement;
        Assert.Equal(!grupoInvalido, json.GetProperty("success").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("meta").GetProperty("RequestId").GetString()));
        Assert.DoesNotContain("private-sentinel", body);
        if (grupoInvalido)
            Assert.Equal("WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE", json.GetProperty("errors")[0].GetProperty("Code").GetString());
        else
        {
            Assert.Equal(128, json.GetProperty("data").GetProperty("RutaEfectiva").GetProperty("IdActividadActual").GetInt32());
            Assert.Equal(259, json.GetProperty("data").GetProperty("Transiciones")[0].GetProperty("IdConector").GetInt64());
        }
    }
    [Theory]
    [InlineData(WorkflowNormalDestinationPolicy.ResponsibleUser, WorkflowVirtualDestinationKind.ResponsibleUser)]
    [InlineData(WorkflowNormalDestinationPolicy.FilingResponsibleUser, WorkflowVirtualDestinationKind.FilingResponsibleUser)]
    public async Task ActividadEfectivaDistintaContinuaPorNodoVirtualAcreditado(
        WorkflowNormalDestinationPolicy politica, WorkflowVirtualDestinationKind tipo)
    {
        var h = Crear(politica);
        var result = await h.Resolver.ResolveSelectionAsync(h.Contexto, CancellationToken.None);
        Assert.Equal(TransitionConnectorSelectionStatus.Success, result.Status);
        var connector = Assert.Single(result.Connectors);
        Assert.Equal(130, connector.SourceActivityId);
        Assert.Equal(179, connector.SourceFlowActivityId);
        Assert.Equal(128, h.Contexto.SourceActivityId);
        h.Destinos.Verify(x => x.ResolveAsync(tipo, 1114, 9, "WF", "DA", It.IsAny<CancellationToken>()), Times.Once);
        h.Conectores.Verify(x => x.GetFlowConnectorsAsync(22, 179, 179, "WF", It.IsAny<CancellationToken>()), Times.Once);
        h.Conectores.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("ordinary")]
    [InlineData("missing_policy")]
    [InlineData("user")]
    [InlineData("group")]
    [InlineData("activity")]
    [InlineData("missing")]
    [InlineData("ambiguous")]
    [InlineData("alias")]
    [InlineData("route")]
    [InlineData("owner")]
    [InlineData("flow_owner")]
    [InlineData("node_flow")]
    [InlineData("node_id")]
    public async Task DiferenciaNoAcreditadaRechazaAntesDeConsultarConectores(string inconsistencia)
    {
        var h = Crear(inconsistencia == "ordinary" ? WorkflowNormalDestinationPolicy.Ordinary : WorkflowNormalDestinationPolicy.ResponsibleUser);
        if (inconsistencia == "missing_policy")
            h.Politicas.Setup(x => x.ResolveAsync(130, "WF", It.IsAny<CancellationToken>())).ReturnsAsync((ResolvedWorkflowActivityPolicy?)null);
        var destino = new WorkflowVirtualDestinationResult(WorkflowVirtualDestinationStatus.Ready, 179, 85, 128);
        destino = inconsistencia switch
        {
            "user" => destino with { WorkflowUserId = 180 },
            "group" => destino with { WorkflowGroupId = 86 },
            "activity" => destino with { ActivityId = 129 },
            "missing" => destino with { Status = WorkflowVirtualDestinationStatus.Missing },
            "ambiguous" => destino with { Status = WorkflowVirtualDestinationStatus.Ambiguous },
            _ => destino
        };
        h.Destinos.Setup(x => x.ResolveAsync(It.IsAny<WorkflowVirtualDestinationKind>(), 1114, 9, "WF", "DA", It.IsAny<CancellationToken>())).ReturnsAsync(destino);
        if (inconsistencia == "alias") h.Usuario.Setup(x => x.GetClaimValue("defaulalias")).Returns((string?)null);
        if (inconsistencia == "route") h.Identidad = h.Identidad with { WorkflowRouteId = 10 };
        if (inconsistencia == "owner") h.Tarea.WorkflowUserId = 180;
        if (inconsistencia == "flow_owner") h.Tarea.FlowWorkflowUserId = 180;
        if (inconsistencia == "node_flow") h.Nodo.FlowId = 23;
        if (inconsistencia == "node_id") h.Nodo.FlowActivityId = 180;
        h.Autorizacion.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
            new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized, h.Identidad));

        var result = await h.Resolver.ResolveSelectionAsync(h.Contexto, CancellationToken.None);
        Assert.NotEqual(TransitionConnectorSelectionStatus.Success, result.Status);
        Assert.Empty(result.Connectors);
        h.Conectores.Verify(x => x.GetFlowConnectorsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConectorDebePertenecerAlOrigenConfiguradoAunqueElVirtualSeaValido()
    {
        var h = Crear(WorkflowNormalDestinationPolicy.ResponsibleUser);
        h.Conector.ID_ACTIVIDAD_FUENTE = 128;
        var result = await h.Resolver.ResolveSelectionAsync(h.Contexto, CancellationToken.None);
        Assert.Equal(TransitionConnectorSelectionStatus.ConfigurationIncomplete, result.Status);
        Assert.Empty(result.Connectors);
    }

    [Fact]
    public async Task FalloDeConsultaVirtualConservaRechazoYDiagnosticoSinDevolverConectores()
    {
        var h = Crear(WorkflowNormalDestinationPolicy.ResponsibleUser);
        h.Destinos.Setup(x => x.ResolveAsync(It.IsAny<WorkflowVirtualDestinationKind>(), 1114, 9, "WF", "DA", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("private-sentinel"));
        var result = await h.Resolver.ResolveSelectionAsync(h.Contexto, CancellationToken.None);
        Assert.Equal(TransitionConnectorSelectionStatus.UnexpectedFailure, result.Status);
        Assert.NotNull(result.Diagnostic);
        Assert.Empty(result.Connectors);
        h.Conectores.Verify(x => x.GetFlowConnectorsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CancelacionNoSeConvierteEnConfiguracionIncompleta()
    {
        var h = Crear(WorkflowNormalDestinationPolicy.ResponsibleUser);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => h.Resolver.ResolveSelectionAsync(h.Contexto, cts.Token));
        h.Destinos.VerifyNoOtherCalls();
    }

    private static Escenario Crear(WorkflowNormalDestinationPolicy politica)
    {
        var h = new Escenario();
        h.Usuario.Setup(x => x.GetClaimValue("defaulalias")).Returns("DA");
        h.Politicas.Setup(x => x.ResolveAsync(130, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(
            new ResolvedWorkflowActivityPolicy(new WorkflowActivityMetadata(130, 5, "SUPERVISOR", "USUARIORESPONSABLE", 0, false), politica));
        h.Destinos.Setup(x => x.ResolveAsync(It.IsAny<WorkflowVirtualDestinationKind>(), 1114, 9, "WF", "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowVirtualDestinationResult(WorkflowVirtualDestinationStatus.Ready, 179, 85, 128));
        h.Autorizacion.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
            new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized, h.Identidad));
        h.Tareas.Setup(x => x.FindSelectedActiveAsync(1114, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { h.Tarea });
        h.Tareas.Setup(x => x.ResolveConnectorSourceAsync(1114, "CONTABILIDADCCV", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewSourceRow { FlowId = 22 } });
        h.Tareas.Setup(x => x.FindFlowActivityAsync(179, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { h.Nodo });
        h.Conectores.Setup(x => x.GetFlowConnectorsAsync(22, 179, 179, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { h.Conector });
        h.Resolver = new(h.Conectores.Object, h.Autorizacion.Object, h.Tareas.Object,
            new ValidadorActividadVirtualOrigenWorkflow(h.Politicas.Object, h.Destinos.Object, h.Usuario.Object));
        return h;
    }

    private sealed class Escenario
    {
        public TransitionResolutionContext Contexto { get; } = new(1114, 179, 9, 128, 179, 22, null, "WF") { StateId = 2797 };
        public WorkflowPreviewIdentity Identidad { get; set; } = new(700, 179, 85, 9, "WF");
        public WorkflowPreviewTaskRow Tarea { get; } = new() { TaskId = 1114, StateId = 2797, RouteId = 9, ActivityId = 128, ActivityName = "AUXILIAR DE CONTRATACION",
            RouteName = "CONTABILIDADCCV", WorkflowUserId = 179, FlowId = 22, FlowActivityId = 179, FlowWorkflowUserId = 179 };
        public WorkflowFlowActivityRow Nodo { get; } = new() { FlowId = 22, FlowActivityId = 179, ActivityId = 130 };
        public FlowTransitionConnectorRecord Conector { get; } = new() { ID_REGISTRO_ACTIVIDAD_ENVIO = 259,
            wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = 22, ID_ACTIVIDAD_FUENTE = 130, ID_ACTIVIDAD_DESTINO = 131,
            IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = 179, IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = 180, DestinationActivityName = "SIGUIENTE" };
        public Mock<ICurrentUserService> Usuario { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowActivityDestinationPolicyResolver> Politicas { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowVirtualDestinationRepository> Destinos { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowPreviewAuthorizationService> Autorizacion { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowTaskPreviewRepository> Tareas { get; } = new(MockBehavior.Strict);
        public Mock<ITransitionConnectorRepository> Conectores { get; } = new(MockBehavior.Strict);
        public TransitionConnectorResolver Resolver { get; set; } = null!;
    }
}
