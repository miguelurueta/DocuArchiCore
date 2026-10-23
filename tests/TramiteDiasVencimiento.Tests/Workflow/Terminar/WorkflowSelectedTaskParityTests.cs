using System.Text.Json;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowSelectedTaskParityTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task SelectedReadsShareQueryAndPreserveCardinality(int count)
    {
        QueryOptions? previewQuery = null;
        QueryOptions? preparationQuery = null;
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<WorkflowPreviewTaskRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => previewQuery = x)
            .ReturnsAsync(new QueryResult<WorkflowPreviewTaskRow>
            {
                Success = true,
                Data = Enumerable.Range(0, count).Select(i => new WorkflowPreviewTaskRow
                {
                    StateId = 100 + i, TaskId = 501, RouteId = 7, RouteName = "_CONTABILIDAD",
                    ActivityId = 10, FlowId = 3, FlowActivityId = 20, FlowWorkflowUserId = 99
                }).ToList()
            });
        engine.Setup(x => x.GetAllAsync<WorkflowTerminationPreparationTask>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => preparationQuery = x)
            .ReturnsAsync(new QueryResult<WorkflowTerminationPreparationTask>
            {
                Success = true,
                Data = Enumerable.Range(0, count).Select(i => new WorkflowTerminationPreparationTask
                {
                    StateId = 100 + i, TaskId = 501, RouteId = 7, RouteName = "_CONTABILIDAD",
                    ActivityId = 10, FlowId = 3, FlowActivityId = 20, FlowWorkflowUserId = 99,
                    DataExtensionId = 8
                }).ToList()
            });
        var dialect = new MySqlWorkflowDatabaseDialect();

        var preview = await new WorkflowTaskPreviewRepository(engine.Object, dialect)
            .FindSelectedActiveAsync(501, "WF", CancellationToken.None);
        var preparation = await new WorkflowTerminationPreparationTaskRepository(engine.Object, dialect)
            .FindSelectedActiveAsync(501, "WF", CancellationToken.None);

        Assert.Equal(count, preview.Count);
        Assert.Equal(count, preparation.Count);
        Assert.Equal(JsonSerializer.Serialize(previewQuery), JsonSerializer.Serialize(preparationQuery));
        Assert.NotNull(previewQuery);
        Assert.Equal(2, previewQuery.Limit);
        Assert.Equal(501L, previewQuery.RawParameters["TaskId"]);
        Assert.Contains("AND etw.FECHA_SELECCION IS NOT NULL", previewQuery.RawConditions);
        Assert.Contains("AND etw.FECHA_FIN IS NULL", previewQuery.RawConditions);
        Assert.Contains("AND etw.ESTADO_TAREA = 0", previewQuery.RawConditions);
        foreach (var field in new[] { "StateId", "TaskId", "RouteId", "RouteName", "ActivityId", "FlowId", "FlowActivityId", "FlowWorkflowUserId", "DataExtensionId" })
            Assert.Contains(" AS " + field, previewQuery.RawSelect);
        Assert.Contains(previewQuery.Joins, x => x.Contains("itw.Rutas_Workflow_id_Ruta = etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta"));
        Assert.Contains(previewQuery.Joins, x => x.Contains("law.RUTAS_WORKFLOW_ID_RUTA = etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta"));
        Assert.Equal(preview.Select(x => (x.StateId, x.FlowId, x.FlowActivityId, x.FlowWorkflowUserId, (string?)x.RouteName)),
            preparation.Select(x => (x.StateId, (int?)x.FlowId, x.FlowActivityId, x.FlowWorkflowUserId, x.RouteName)));
    }

    [Fact]
    public async Task ManagedPreparationStillDoesNotRequireSelection()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<WorkflowTerminationPreparationTask>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => captured = x)
            .ReturnsAsync(new QueryResult<WorkflowTerminationPreparationTask> { Success = true, Data = [] });

        await new WorkflowTerminationPreparationTaskRepository(engine.Object, new MySqlWorkflowDatabaseDialect())
            .FindActiveAsync(501, "WF", CancellationToken.None);

        Assert.NotNull(captured);
        Assert.DoesNotContain(captured.AdvancedFilters, x => x.Column == "FECHA_SELECCION");
        Assert.Contains(captured.AdvancedFilters, x => x.Column == "FECHA_FIN" && x.Operators == "IS NULL");
        Assert.Equal(0, captured.Filters["ESTADO_TAREA"]);
    }

    [Fact]
    public async Task FailedReadsAreNotReportedAsEmptySuccessfulTasks()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<WorkflowPreviewTaskRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowPreviewTaskRow> { Success = false, Data = [] });
        engine.Setup(x => x.GetAllAsync<WorkflowTerminationPreparationTask>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowTerminationPreparationTask> { Success = false, Data = [] });
        var dialect = new MySqlWorkflowDatabaseDialect();

        await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() =>
            new WorkflowTaskPreviewRepository(engine.Object, dialect).FindSelectedActiveAsync(501, "WF", CancellationToken.None));
        await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() =>
            new WorkflowTerminationPreparationTaskRepository(engine.Object, dialect).FindSelectedActiveAsync(501, "WF", CancellationToken.None));
    }
}
