using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowPreviewRepositoryTests
{
    [Fact]
    public async Task FindSelectedActiveAsync_UsesActiveTaskPredicatesAndTrustedParameter()
    {
        QueryOptions? captured = null;
        var engine = Engine<WorkflowPreviewTaskRow>(option => captured = option);
        var repository = new WorkflowTaskPreviewRepository(engine.Object, new MySqlWorkflowDatabaseDialect());

        await repository.FindSelectedActiveAsync(501, "WF", CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal("WF", captured.DefaultAlias);
        Assert.Equal(501L, captured.RawParameters["TaskId"]);
        Assert.Contains(captured.RawConditions, value => value.Contains("FECHA_SELECCION IS NOT NULL", StringComparison.Ordinal));
        Assert.Contains(captured.RawConditions, value => value.Contains("FECHA_FIN IS NULL", StringComparison.Ordinal));
        Assert.Contains(captured.RawConditions, value => value.Contains("ESTADO_TAREA = 0", StringComparison.Ordinal));
        Assert.Equal(2, captured.Limit);
        engine.VerifyAll();
    }

    [Fact]
    public async Task FindActiveAsync_LegacyCompatibilityDoesNotRequireSelection()
    {
        QueryOptions? captured = null;
        var engine = Engine<WorkflowPreviewTaskRow>(option => captured = option);
        var repository = new WorkflowTaskPreviewRepository(engine.Object, new MySqlWorkflowDatabaseDialect());

        await repository.FindActiveAsync(501, "WF", CancellationToken.None);

        Assert.NotNull(captured);
        Assert.DoesNotContain(captured.RawConditions,
            value => value.Contains("FECHA_SELECCION", StringComparison.Ordinal));
        Assert.Contains(captured.RawConditions,
            value => value.Contains("FECHA_FIN IS NULL", StringComparison.Ordinal));
        engine.VerifyAll();
    }

    [Fact]
    public async Task ResolveConnectorSourceAsync_RejectsUnsafeDynamicTableBeforeDatabaseAccess()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new WorkflowTaskPreviewRepository(engine.Object, new MySqlWorkflowDatabaseDialect());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            repository.ResolveConnectorSourceAsync(501, "WF; DROP TABLE x", "WF", CancellationToken.None));

        engine.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task FindRouteAsync_ConstrainsGroupActivityRouteAndDestinationRoute()
    {
        QueryOptions? captured = null;
        var engine = Engine<WorkflowPreviewRouteConnectorRow>(option => captured = option);
        var repository = new WorkflowConnectorPreviewRepository(engine.Object, new MySqlWorkflowDatabaseDialect());

        await repository.FindRouteAsync(9, 12, 4, "WF", CancellationToken.None);

        Assert.Equal(4, captured!.RawParameters["WorkflowGroupId"]);
        Assert.Equal(12, captured.RawParameters["SourceActivityId"]);
        Assert.Equal(9, captured.RawParameters["RouteId"]);
        Assert.Contains(captured.RawConditions, value => value.Contains("destino.RUTAS_WORKFLOW_ID_RUTA = @RouteId", StringComparison.Ordinal));
        engine.VerifyAll();
    }

    [Fact]
    public async Task FindFlowAsync_ConstrainsWorkflowSourceActivityAndSourceUser()
    {
        QueryOptions? captured = null;
        var engine = Engine<WorkflowPreviewFlowConnectorRow>(option => captured = option);
        var repository = new WorkflowConnectorPreviewRepository(engine.Object, new MySqlWorkflowDatabaseDialect());

        await repository.FindFlowAsync(33, 44, 71, "WF", CancellationToken.None);

        Assert.Equal(33, captured!.RawParameters["WorkflowId"]);
        Assert.Equal(44, captured.RawParameters["SourceFlowActivityId"]);
        Assert.Equal(71, captured.RawParameters["WorkflowUserId"]);
        Assert.Contains(captured.RawConditions, value => value.Contains("ID_USUARIO_WORKFLOW_FUENTE", StringComparison.Ordinal));
        engine.VerifyAll();
    }

    [Fact]
    public async Task ReadMethods_CanceledTokenNeverQueriesDatabase()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new WorkflowPreviewIdentityRepository(engine.Object, new MySqlWorkflowDatabaseDialect());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.FindByManagementUserAsync(10, "WF", source.Token));

        engine.VerifyNoOtherCalls();
    }

    private static Mock<IDapperCrudEngine> Engine<T>(Action<QueryOptions> capture) where T : class
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(value => value.GetAllAsync<T>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(capture)
            .ReturnsAsync(new QueryResult<T> { Success = true, Data = [] });
        return engine;
    }
}
