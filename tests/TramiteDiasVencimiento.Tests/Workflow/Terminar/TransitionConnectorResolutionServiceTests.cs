using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class TransitionConnectorResolutionServiceTests
{
    [Fact]
    public async Task Scrum428_ResolveAsyncDoesNotTurnFailedQueryIntoAnEmptyConnectorList()
    {
        var repository = new Mock<ITransitionConnectorRepository>();
        repository.Setup(x => x.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new WorkflowPersistenceFailureException(WorkflowFailureOperation.ReadConnectors,
                new TimeoutException("private-sentinel")));
        var context = new TransitionResolutionContext(100, 99, 7, 10, null, null, null, "WF");
        var resolver = TransitionConnectorIdentityTests.Create(repository.Object, context);
        var actual = await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() => resolver.ResolveAsync(context, CancellationToken.None));
        Assert.Equal(WorkflowFailureOperation.ReadConnectors, actual.Operation);
        Assert.Equal(WorkflowFailureCause.Timeout, actual.FailureCause);
    }
    [Fact]
    public async Task ResolveAsync_FlujoConsultaSoloFuenteFlujo()
    {
        var repository = new Mock<ITransitionConnectorRepository>();
        repository.Setup(r => r.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new RouteTransitionConnectorRecord { id_Ruta = 7, DestinationActivityName = "Destino", id_actividades_disponibles_envio = 2, Listado_Actividades_Workflow_Id_Actividad = 10, Id_Actividad_Siguiente = 11, Prioridad_Actividad = 2 }]);
        repository.Setup(r => r.GetFlowConnectorsAsync(3, 20, 99, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new FlowTransitionConnectorRecord { wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = 3, DestinationActivityName = "Destino", ID_REGISTRO_ACTIVIDAD_ENVIO = 1, ID_ACTIVIDAD_FUENTE = 10, ID_ACTIVIDAD_DESTINO = 12, IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = 20, IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = 21 }]);

        var result = await TransitionConnectorIdentityTests.Create(repository.Object, new TransitionResolutionContext(100, 99, 7, 10, 20, 3, null, "WF")).ResolveAsync(
            new TransitionResolutionContext(100, 99, 7, 10, 20, 3, null, "WF"), CancellationToken.None);

        var connector = Assert.Single(result);
        Assert.Equal(ConnectorSource.Flujo, connector.Source);
        Assert.Equal(21, result[0].DestinationFlowActivityId);
        Assert.Null(result[0].DestinationWorkflowUserId);
        Assert.Equal("wf_registro_conectores_actividades_envio_flujo_trabajo", result[0].Rules.Traceability["sourceTable"]);
        repository.Verify(r => r.GetRouteConnectorsAsync(
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResolveAsync_FlujoPreservesPersistedDestinationUser()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(r => r.GetFlowConnectorsAsync(3, 20, 99, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new FlowTransitionConnectorRecord { wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = 3, DestinationActivityName = "Destino",
                ID_REGISTRO_ACTIVIDAD_ENVIO = 1, ID_ACTIVIDAD_FUENTE = 10, ID_ACTIVIDAD_DESTINO = 12,
                IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = 20, IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = 21,
                ID_USUARIO_WORKFLOW_DESTINO = 71
            }]);

        var connector = Assert.Single(await TransitionConnectorIdentityTests.Create(repository.Object, new TransitionResolutionContext(100, 99, 7, 10, 20, 3, null, "WF")).ResolveAsync(
            new TransitionResolutionContext(100, 99, 7, 10, 20, 3, null, "WF"), CancellationToken.None));

        Assert.Equal(71, connector.DestinationWorkflowUserId);
    }

    [Fact]
    public async Task ResolveAsync_RutaConsultaSoloFuenteRuta()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(r => r.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new RouteTransitionConnectorRecord { id_Ruta = 7, DestinationActivityName = "Destino",
                id_actividades_disponibles_envio = 2,
                Listado_Actividades_Workflow_Id_Actividad = 10,
                Id_Actividad_Siguiente = 11,
                Prioridad_Actividad = 2
            }]);

        var result = await TransitionConnectorIdentityTests.Create(repository.Object).ResolveAsync(
            new TransitionResolutionContext(100, 99, 7, 10, null, null, null, "WF"), CancellationToken.None);

        Assert.Equal(ConnectorSource.Ruta, Assert.Single(result).Source);
    }

    [Fact]
    public async Task ResolveAsync_EstadoEnviaCorreoNoBloqueaComoResponse()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(r => r.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new RouteTransitionConnectorRecord { id_Ruta = 7, DestinationActivityName = "Destino",
                id_actividades_disponibles_envio = 2,
                Listado_Actividades_Workflow_Id_Actividad = 10,
                Id_Actividad_Siguiente = 11,
                Prioridad_Actividad = 2,
                Estado_evia_correo = 1
            }]);

        var connector = Assert.Single(await TransitionConnectorIdentityTests.Create(repository.Object).ResolveAsync(
            new TransitionResolutionContext(100, 99, 7, 10, null, null, null, "WF"), CancellationToken.None));

        Assert.False(connector.Rules.RequiresResponse);
        Assert.False(connector.Rules.CopiesCompleteStructure);
        Assert.Equal("true", connector.Rules.Traceability["emailNotification"]);
        Assert.True(connector.Rules.EmailNotificationEnabled);
    }

    [Fact]
    public async Task ResolveAsync_RutaPreservesFourDistinctConnectorsAndDeduplicatesExactIdentity()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(r => r.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                Route(1, 11, 4),
                Route(2, 12, 3),
                Route(3, 13, 2),
                Route(4, 14, 1),
                Route(3, 13, 2)
            ]);

        var result = await TransitionConnectorIdentityTests.Create(repository.Object).ResolveAsync(
            new TransitionResolutionContext(100, 99, 7, 10, null, null, null, "WF"),
            CancellationToken.None);

        Assert.Equal([1, 2, 3, 4], result.Select(value => value.Id));
        Assert.All(result, value => Assert.Equal(ConnectorSource.Ruta, value.Source));
        Assert.Equal(13, result.Single(value => value.Id == 3).DestinationActivityId);
        repository.Verify(r => r.GetFlowConnectorsAsync(
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResolveAsync_FlujoPreservesFourDistinctConnectorsAndDeduplicatesExactIdentity()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(r => r.GetFlowConnectorsAsync(3, 20, 99, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                Flow(1, 21),
                Flow(2, 22),
                Flow(3, 23),
                Flow(4, 24),
                Flow(4, 24)
            ]);

        var result = await TransitionConnectorIdentityTests.Create(repository.Object, new TransitionResolutionContext(100, 99, 7, 10, 20, 3, null, "WF")).ResolveAsync(
            new TransitionResolutionContext(100, 99, 7, 10, 20, 3, null, "WF"),
            CancellationToken.None);

        Assert.Equal([1, 2, 3, 4], result.Select(value => value.Id));
        Assert.All(result, value => Assert.Equal(ConnectorSource.Flujo, value.Source));
        Assert.Equal(24, result.Single(value => value.Id == 4).DestinationFlowActivityId);
        repository.Verify(r => r.GetRouteConnectorsAsync(
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidateAsync_BloqueaRequisitoPendiente()
    {
        var connector = new ResolvedTransitionConnector(1, 10, 11, null, null, null, null, 1, ConnectorSource.Ruta, true,
            new ConnectorRuleSet(true, false, false, false, false, false, false, false, new HashSet<string>(), new Dictionary<string, string>()));

        var result = await new TransitionRuleValidator().ValidateAsync(connector, null, CancellationToken.None);

        Assert.False(result.Allowed);
        Assert.Contains(result.Violations, violation => violation.Code == "WORKFLOW_RULE_VALIDATION_FAILED" && violation.Rule == "response");
        Assert.Contains("response", result.PendingRequirements);
    }

    private static RouteTransitionConnectorRecord Route(int id, int destination, int priority) => new()
    {
        id_Ruta = 7, DestinationActivityName = $"Destino {id}",
        id_actividades_disponibles_envio = checked((uint)id),
        Listado_Actividades_Workflow_Id_Actividad = 10,
        Id_Actividad_Siguiente = checked((uint)destination),
        Prioridad_Actividad = checked((uint)priority)
    };

    private static FlowTransitionConnectorRecord Flow(int id, int destinationFlowActivity) => new()
    {
        wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = 3, DestinationActivityName = $"Destino {id}",
        ID_REGISTRO_ACTIVIDAD_ENVIO = checked((uint)id),
        ID_ACTIVIDAD_FUENTE = 10,
        ID_ACTIVIDAD_DESTINO = 12,
        IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = 20,
        IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = destinationFlowActivity
    };
}
