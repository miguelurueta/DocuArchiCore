using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class TransitionConnectorRepositoryTests
{
    [Fact]
    public async Task GetRouteConnectorsAsync_PreservesScopeWithoutFunctionalLimit()
    {
        QueryOptions? captured = null;
        var engine = Engine<RouteTransitionConnectorRecord>(value => captured = value);
        var repository = new TransitionConnectorRepository(
            engine.Object,
            new MySqlWorkflowDatabaseDialect());

        await repository.GetRouteConnectorsAsync(22, 33, "WF", CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal("WF", captured.DefaultAlias);
        Assert.Equal(22, captured.Filters["id_Ruta"]);
        Assert.Equal(33, captured.Filters["Listado_Actividades_Workflow_Id_Actividad"]);
        Assert.Null(captured.Limit);
        Assert.Empty(captured.RawConditions);
        Assert.Empty(captured.RawParameters);
        engine.VerifyAll();
    }

    [Fact]
    public async Task GetFlowConnectorsAsync_PreservesScopeAndParameterizedUserWithoutFunctionalLimit()
    {
        QueryOptions? captured = null;
        var engine = Engine<FlowTransitionConnectorRecord>(value => captured = value);
        var repository = new TransitionConnectorRepository(
            engine.Object,
            new MySqlWorkflowDatabaseDialect());

        await repository.GetFlowConnectorsAsync(20, 39, 71, "WF", CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal("WF", captured.DefaultAlias);
        Assert.Equal(20, captured.Filters["wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO"]);
        Assert.Equal(39, captured.Filters["IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE"]);
        Assert.Contains(captured.RawConditions,
            value => value.Contains("@WorkflowUserId", StringComparison.Ordinal)
                && !value.Contains("71", StringComparison.Ordinal));
        Assert.Equal(71, captured.RawParameters["WorkflowUserId"]);
        Assert.Null(captured.Limit);
        engine.VerifyAll();
    }

    private static Mock<IDapperCrudEngine> Engine<T>(Action<QueryOptions> capture)
        where T : class
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(value => value.GetAllAsync<T>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(capture)
            .ReturnsAsync(new QueryResult<T> { Success = true, Data = [] });
        return engine;
    }
}
