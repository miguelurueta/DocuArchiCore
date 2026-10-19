using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowCanonicalParityTests
{
    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, 0)]
    [InlineData(true, 71)]
    public async Task EveryPreviewConnectorIsPreparedWithSameDestinationSourceAndRules(bool flow, int? sourceUser)
    {
        var h = new Harness(flow, sourceUser);
        var preview = await h.Preview.ConsultarAsync(100, CancellationToken.None);
        Assert.True(preview.IsSuccess);
        Assert.Equal(3, preview.Data!.Transiciones.Count);
        foreach (var shown in preview.Data.Transiciones)
        {
            var result = await h.Preparation.ResolveAsync(Command(shown.IdConector, preview.Data.TokenVersion), CancellationToken.None);
            Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
            var selected = h.Evaluated!;
            Assert.Equal(shown.IdConector, selected.Id);
            Assert.Equal(shown.ConnectorSource, selected.Source.ToString());
            Assert.Equal(shown.Destino.NombreActividad, selected.DestinationActivityName);
            Assert.Equal(selected.DestinationActivityId, result.Successor!.ActivityId);
            Assert.Equal(flow ? 5 : 0, result.Successor.FlowId);
            Assert.Equal(flow ? 89 : 0, result.Successor.FlowActivityId);
            Assert.Equal(selected.Rules.RequiresAuthorization == true,
                shown.Requisitos.Any(x => x.Codigo == "AUTHORIZATION_REQUIRED"));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeleteAndRecreateNeverSubstitutesNewIdEvenWithSameDestinationAndState(bool administrativeGroupChange)
    {
        var h = new Harness();
        var preview = await h.Preview.ConsultarAsync(100, CancellationToken.None);
        Assert.Contains(preview.Data!.Transiciones, x => x.IdConector == 1);
        h.RouteRows.RemoveAll(x => x.id_actividades_disponibles_envio == 1);
        h.RouteRows.Add(Harness.RouteRow(101));
        if (administrativeGroupChange) h.Group = 8;
        var result = await h.Preparation.ResolveAsync(Command(1, preview.Data.TokenVersion), CancellationToken.None);
        Assert.Equal(WorkflowTerminationPreparationStatus.ConnectorUnavailable, result.Status);
        Assert.Null(result.Successor);
        Assert.Null(h.Evaluated);
        h.Metadata.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("name")]
    [InlineData("additionalConnector")]
    [InlineData("authorizedGroup")]
    public async Task PermittedConfigurationChangesKeepOriginalSelectionValid(string change)
    {
        var h = new Harness();
        var preview = await h.Preview.ConsultarAsync(100, CancellationToken.None);
        if (change == "name") h.RouteRows[0].DestinationActivityName = "Nombre actualizado";
        if (change == "additionalConnector") h.RouteRows.Add(Harness.RouteRow(101));
        if (change == "authorizedGroup") h.Group = 8;
        var result = await h.Preparation.ResolveAsync(Command(1, preview.Data!.TokenVersion), CancellationToken.None);
        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.Equal(1, h.Evaluated!.Id);
        Assert.Equal(h.Group, result.ConnectorContext.EffectiveGroupId);
    }

    [Theory]
    [InlineData("authorization", WorkflowTerminationPreparationStatus.AccessDenied)]
    [InlineData("owner", WorkflowTerminationPreparationStatus.AccessDenied)]
    [InlineData("state", WorkflowTerminationPreparationStatus.ConcurrencyConflict)]
    [InlineData("dynamicFlow", WorkflowTerminationPreparationStatus.ConfigurationIncomplete)]
    [InlineData("hiddenConnector", WorkflowTerminationPreparationStatus.ConnectorUnavailable)]
    public async Task InvalidatedSelectionStopsBeforeDestinationAndRequirementEvaluation(string change, WorkflowTerminationPreparationStatus expected)
    {
        var h = new Harness();
        var preview = await h.Preview.ConsultarAsync(100, CancellationToken.None);
        switch (change)
        {
            case "authorization": h.Authorized = false; break;
            case "owner": h.Task.WorkflowUserId = 72; break;
            case "state": h.Task.StateId++; break;
            case "dynamicFlow": h.DynamicFlow = 5; break;
            case "hiddenConnector": h.RouteRows.Clear(); break;
        }
        var result = await h.Preparation.ResolveAsync(Command(1, preview.Data!.TokenVersion), CancellationToken.None);
        Assert.Equal(expected, result.Status);
        Assert.Null(result.Successor);
        Assert.Null(h.Evaluated);
        h.Metadata.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task NewRequirementIsEvaluatedAtConfirmationAndCanReject()
    {
        var h = new Harness();
        var preview = await h.Preview.ConsultarAsync(100, CancellationToken.None);
        h.RouteRows[0].Estado_soicita_autorizacion = 1;
        h.RequirementsAllowed = false;
        var result = await h.Preparation.ResolveAsync(Command(1, preview.Data!.TokenVersion), CancellationToken.None);
        Assert.NotEqual(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.True(h.Evaluated!.Rules.RequiresAuthorization);
        Assert.Null(result.Successor);
    }

    private static CompleteWorkflowTaskCommand Command(long connectorId, long state) => new(
        100, 71, state, connectorId, null, null,
        new WorkflowIdempotencyKey(100, 71, WorkflowTransitionOperation.Normal, "parity"),
        new WorkflowPayloadHash(new string('A', 64)));

    private sealed class Harness
    {
        internal bool Authorized = true;
        internal bool RequirementsAllowed = true;
        internal int Group = 4;
        internal int DynamicFlow;
        internal WorkflowPreviewTaskRow Task;
        internal List<RouteTransitionConnectorRecord> RouteRows = [RouteRow(1), RouteRow(2), RouteRow(3)];
        internal ResolvedTransitionConnector? Evaluated;
        internal readonly Mock<IWorkflowActivityMetadataRepository> Metadata = new(MockBehavior.Strict);
        internal readonly ConsultarTransicionesDisponiblesService Preview;
        internal readonly WorkflowTerminationPreparationResolver Preparation;

        internal Harness(bool flow = false, int? sourceUser = null)
        {
            DynamicFlow = flow ? 5 : 0;
            Task = new() { TaskId = 100, StateId = 9, WorkflowUserId = 71, RouteId = 22, ActivityId = 33,
                RouteName = "_TEST", ActivityName = "Origen", FlowId = DynamicFlow, FlowActivityId = flow ? 88 : 0 };
            var authorization = new Mock<IWorkflowPreviewAuthorizationService>();
            authorization.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(() =>
                new WorkflowPreviewAuthorizationResult(Authorized ? WorkflowPreviewAuthorizationStatus.Authorized : WorkflowPreviewAuthorizationStatus.Denied,
                    Authorized ? new WorkflowPreviewIdentity(1, 71, Group, 22, "WF") : null));
            var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
            tasks.Setup(x => x.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(() => new[] { Task });
            tasks.Setup(x => x.ResolveConnectorSourceAsync(100, "_TEST", "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => new[] { new WorkflowPreviewSourceRow { FlowId = DynamicFlow } });
            tasks.Setup(x => x.FindFlowActivityAsync(88, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new[] { new WorkflowFlowActivityRow { FlowActivityId = 88, FlowId = 5, ActivityId = 33 } });
            var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
            repository.Setup(x => x.GetRouteConnectorsAsync(22, 33, It.Is<int>(g => g == Group), "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => RouteRows.ToArray());
            repository.Setup(x => x.GetFlowConnectorsAsync(5, 88, 71, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => RouteRows.Select(row => new FlowTransitionConnectorRecord
                {
                    ID_REGISTRO_ACTIVIDAD_ENVIO = row.id_actividades_disponibles_envio,
                    wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = 5, ID_ACTIVIDAD_FUENTE = 33, ID_ACTIVIDAD_DESTINO = 44,
                    IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = 88, IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = 89,
                    ID_USUARIO_WORKFLOW_FUENTE = sourceUser, DestinationActivityName = row.DestinationActivityName,
                    Estado_soicita_autorizacion = row.Estado_soicita_autorizacion
                }).ToArray());
            var resolver = new TransitionConnectorResolver(repository.Object, authorization.Object, tasks.Object);
            var mapper = new MapperConfiguration(options => options.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper();
            Preview = new(authorization.Object, tasks.Object, resolver, mapper, NullLogger<ConsultarTransicionesDisponiblesService>.Instance);
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.GetClaimValue("defaulaliaswf")).Returns("WF");
            var preparationTasks = new Mock<IWorkflowTerminationPreparationTaskRepository>(MockBehavior.Strict);
            preparationTasks.Setup(x => x.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => new[] { new WorkflowTerminationPreparationTask(Task.StateId, 100, 22, 33, Task.WorkflowUserId,
                    Task.FlowId.GetValueOrDefault(), Task.FlowActivityId, 0, 0, 0, 0, 5) });
            Metadata.Setup(x => x.ResolveFinalByRouteAsync(22, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WorkflowFinalActivityResolution(WorkflowFinalActivityResolutionStatus.Found,
                    new WorkflowActivityMetadata(99, 9, "FINAL", "Final", 0, true), 1));
            var policy = new Mock<IWorkflowActivityDestinationPolicyResolver>(MockBehavior.Strict);
            policy.Setup(x => x.ResolveAsync(44, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ResolvedWorkflowActivityPolicy(new WorkflowActivityMetadata(44, 2, "NORMAL", "Destino", 0, false),
                    WorkflowNormalDestinationPolicy.Ordinary));
            var destination = new Mock<IWorkflowSuccessorDestinationResolver>(MockBehavior.Strict);
            destination.Setup(x => x.ResolveOrdinaryAsync(It.IsAny<ResolvedTransitionConnector>(), 22, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WorkflowSuccessorDestinationResult(WorkflowSuccessorDestinationStatus.Ready, null, 18));
            var requirements = new Mock<IWorkflowDocumentRequirementEvaluator>(MockBehavior.Strict);
            requirements.Setup(x => x.EvaluateAsync(It.IsAny<ResolvedTransitionConnector>(), It.IsAny<WorkflowDocumentRequirementContext>(), It.IsAny<CancellationToken>()))
                .Callback<ResolvedTransitionConnector, WorkflowDocumentRequirementContext, CancellationToken>((connector, _, _) => Evaluated = connector)
                .ReturnsAsync(() => new WorkflowDocumentRequirementEvaluationResult(RequirementsAllowed, new HashSet<string>(), []));
            Preparation = new(currentUser.Object, preparationTasks.Object, resolver, Metadata.Object, policy.Object,
                destination.Object, Mock.Of<IWorkflowVirtualDestinationRepository>(), requirements.Object, authorization.Object);
        }

        internal static RouteTransitionConnectorRecord RouteRow(uint id) => new()
        {
            id_actividades_disponibles_envio = id, id_Ruta = 22, Listado_Actividades_Workflow_Id_Actividad = 33,
            Id_Actividad_Siguiente = 44, DestinationActivityName = "Destino", Estado_soicita_autorizacion = id == 2 ? 1 : 0
        };
    }
}
