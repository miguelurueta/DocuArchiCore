using System.Data;
using Dapper;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class TransitionConnectorCanonicalValidationTests
{
    private static readonly TransitionResolutionContext Route = new(100, 71, 22, 33, null, 0, 999, "WF") { StateId = 9 };
    private static readonly TransitionResolutionContext Flow = Route with { WorkflowId = 5, SourceFlowActivityId = 88 };

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    [InlineData(5)]
    public async Task InvalidDynamicEvidenceRejectsWithoutReadingConnectors(int? dynamicFlow)
    {
        var tasks = Tasks(Route);
        tasks.Setup(x => x.ResolveConnectorSourceAsync(100, "_TEST", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewSourceRow { FlowId = dynamicFlow } });
        await Reject(Route, tasks);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task MissingOrAmbiguousDynamicEvidenceRejects(int count)
    {
        var tasks = Tasks(Route);
        tasks.Setup(x => x.ResolveConnectorSourceAsync(100, "_TEST", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Range(0, count).Select(_ => new WorkflowPreviewSourceRow { FlowId = 0 }).ToArray());
        await Reject(Route, tasks);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    public async Task NullOrNegativeStateFlowIsNotRoute(int? stateFlow)
    {
        var tasks = Tasks(Route);
        var row = TaskRow(Route);
        row.FlowId = stateFlow;
        tasks.Setup(x => x.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { row });
        await Reject(Route, tasks);
    }

    [Theory]
    [InlineData(88, 6, 33)]
    [InlineData(89, 5, 33)]
    [InlineData(88, 5, 34)]
    [InlineData(88, null, 33)]
    public async Task FlowActivityMustMatchAllThreeIdentifiers(int activity, int? flow, int workflowActivity)
    {
        var tasks = Tasks(Flow);
        tasks.Setup(x => x.FindFlowActivityAsync(88, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowFlowActivityRow { FlowActivityId = activity, FlowId = flow, ActivityId = workflowActivity } });
        await Reject(Flow, tasks);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task FlowActivityMustBeUnique(int count)
    {
        var tasks = Tasks(Flow);
        tasks.Setup(x => x.FindFlowActivityAsync(88, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Range(0, count).Select(_ => new WorkflowFlowActivityRow { FlowActivityId = 88, FlowId = 5, ActivityId = 33 }).ToArray());
        await Reject(Flow, tasks);
    }

    [Fact]
    public async Task ValidFlowWithoutConnectorsDoesNotFallBackToRoute()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(x => x.GetFlowConnectorsAsync(5, 88, 71, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<FlowTransitionConnectorRecord>());
        var result = await Create(repository.Object, Tasks(Flow)).ResolveSelectionAsync(Flow, CancellationToken.None);
        Assert.Equal(TransitionConnectorSelectionStatus.Success, result.Status);
        Assert.Equal(ConnectorSource.Flujo, result.Source);
        Assert.Empty(result.Connectors);
        repository.Verify(x => x.GetFlowConnectorsAsync(5, 88, 71, "WF", It.IsAny<CancellationToken>()), Times.Once);
        repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("destination")]
    [InlineData("name")]
    [InlineData("priority")]
    [InlineData("email")]
    [InlineData("authorization")]
    [InlineData("signatureAuthorization")]
    [InlineData("copy")]
    [InlineData("caseFile")]
    [InlineData("signature")]
    [InlineData("balance")]
    public async Task ConflictingDuplicateRejectsEntireCollectionInEitherOrder(string field)
    {
        var changed = RouteRow(1, "Destino");
        switch (field)
        {
            case "destination": changed.Id_Actividad_Siguiente++; break;
            case "name": changed.DestinationActivityName = "Otro"; break;
            case "priority": changed.Prioridad_Actividad++; break;
            case "email": changed.Estado_evia_correo = 1; break;
            case "authorization": changed.Estado_soicita_autorizacion = 1; break;
            case "signatureAuthorization": changed.Estado_soicita_autorizacion_firma_digital = 1; break;
            case "copy": changed.Estado_copia_estructura = 1; break;
            case "caseFile": changed.Estado_asigna_expediente = 1; break;
            case "signature": changed.estado_firma_digital = 1; break;
            case "balance": changed.estado_valida_balanceo = 1; break;
        }
        foreach (var rows in new[] { new[] { RouteRow(1, "Destino"), changed }, new[] { changed, RouteRow(1, "Destino") } })
        {
            var result = await ResolveRoute(rows);
            Assert.Equal(TransitionConnectorSelectionStatus.ConfigurationIncomplete, result.Status);
            Assert.Empty(result.Connectors);
        }
    }

    [Fact]
    public async Task EquivalentDuplicatesCollapseWhileDistinctIdsAndOrdinalOrderSurvivePermutations()
    {
        var rows = new[] { RouteRow(4, "á"), RouteRow(3, "a"), RouteRow(2, "Z"), RouteRow(1, "Z"), RouteRow(1, " Z ") };
        rows[0].Prioridad_Actividad = 0;
        rows[3].Prioridad_Actividad = rows[4].Prioridad_Actividad = 999;
        foreach (var permutation in new[] { rows, rows.Reverse().ToArray(), rows.Skip(2).Concat(rows.Take(2)).ToArray() })
        {
            var result = await ResolveRoute(permutation);
            Assert.Equal(TransitionConnectorSelectionStatus.Success, result.Status);
            Assert.Equal(new long[] { 1, 2, 3, 4 }, result.Connectors.Select(x => x.Id));
        }
    }

    [Theory]
    [InlineData(null, 0, true)]
    [InlineData(71, 71, true)]
    [InlineData(null, 71, false)]
    [InlineData(0, 71, false)]
    [InlineData(72, 72, false)]
    public async Task FlowSourceUserNormalizationPreservesAuthorizationScope(int? firstUser, int? secondUser, bool valid)
    {
        var first = FlowRow(firstUser);
        var second = FlowRow(secondUser);
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(x => x.GetFlowConnectorsAsync(5, 88, 71, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { first, second });
        var result = await Create(repository.Object, Tasks(Flow)).ResolveSelectionAsync(Flow, CancellationToken.None);
        Assert.Equal(valid ? TransitionConnectorSelectionStatus.Success : TransitionConnectorSelectionStatus.ConfigurationIncomplete, result.Status);
        Assert.Equal(valid ? 1 : 0, result.Connectors.Count);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public async Task NonBinaryFlagRejects(int value)
    {
        var row = RouteRow(1, "Destino");
        row.Estado_soicita_autorizacion = value;
        Assert.Equal(TransitionConnectorSelectionStatus.ConfigurationIncomplete, (await ResolveRoute(row)).Status);
    }

    [Fact]
    public void DapperPreservesDatabaseNullInsteadOfMaterializingRouteZero()
    {
        var table = new DataTable();
        table.Columns.Add("FlowId", typeof(int));
        table.Rows.Add(DBNull.Value);
        using var reader = table.CreateDataReader();
        Assert.True(reader.Read());
        Assert.Null(reader.GetRowParser<WorkflowPreviewSourceRow>()(reader).FlowId);
        Assert.Null(reader.GetRowParser<WorkflowPreviewTaskRow>()(reader).FlowId);
    }

    private static RouteTransitionConnectorRecord RouteRow(uint id, string name) => new()
    {
        id_actividades_disponibles_envio = id, id_Ruta = 22, Listado_Actividades_Workflow_Id_Actividad = 33,
        Id_Actividad_Siguiente = 44, DestinationActivityName = name
    };

    private static FlowTransitionConnectorRecord FlowRow(int? sourceUser) => new()
    {
        ID_REGISTRO_ACTIVIDAD_ENVIO = 1, wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = 5,
        ID_ACTIVIDAD_FUENTE = 33, ID_ACTIVIDAD_DESTINO = 44, IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = 88,
        IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = 89, ID_USUARIO_WORKFLOW_FUENTE = sourceUser,
        DestinationActivityName = "Destino"
    };

    private static async Task<TransitionConnectorSelectionResult> ResolveRoute(params RouteTransitionConnectorRecord[] rows)
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(x => x.GetRouteConnectorsAsync(22, 33, 4, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(rows);
        return await Create(repository.Object, Tasks(Route)).ResolveSelectionAsync(Route, CancellationToken.None);
    }

    private static async Task Reject(TransitionResolutionContext context, Mock<IWorkflowTaskPreviewRepository> tasks)
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var result = await Create(repository.Object, tasks).ResolveSelectionAsync(context, CancellationToken.None);
        Assert.Equal(TransitionConnectorSelectionStatus.ConfigurationIncomplete, result.Status);
        Assert.Null(result.Source);
        Assert.Empty(result.Connectors);
        repository.VerifyNoOtherCalls();
    }

    private static WorkflowPreviewTaskRow TaskRow(TransitionResolutionContext context) => new()
    {
        TaskId = 100, StateId = 9, WorkflowUserId = 71, RouteId = 22, ActivityId = 33,
        RouteName = "_TEST", FlowId = context.WorkflowId, FlowActivityId = context.SourceFlowActivityId.GetValueOrDefault()
    };

    private static Mock<IWorkflowTaskPreviewRepository> Tasks(TransitionResolutionContext context)
    {
        var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        tasks.Setup(x => x.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { TaskRow(context) });
        tasks.Setup(x => x.ResolveConnectorSourceAsync(100, "_TEST", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewSourceRow { FlowId = context.WorkflowId } });
        tasks.Setup(x => x.FindFlowActivityAsync(88, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowFlowActivityRow { FlowActivityId = 88, FlowId = 5, ActivityId = 33 } });
        return tasks;
    }

    private static TransitionConnectorResolver Create(ITransitionConnectorRepository repository, Mock<IWorkflowTaskPreviewRepository> tasks)
    {
        var authorization = new Mock<IWorkflowPreviewAuthorizationService>();
        authorization.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(1, 71, 4, 22, "WF")));
        return new(repository, authorization.Object, tasks.Object);
    }
}
