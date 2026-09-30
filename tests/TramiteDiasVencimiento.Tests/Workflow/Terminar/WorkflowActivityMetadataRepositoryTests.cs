using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowActivityMetadataRepositoryTests
{
    [Fact]
    public async Task ResolveFinalByRouteAsync_ReturnsTheUniqueCanonicalActivity()
    {
        var (repository, captured) = CreateRepository(CreateActivity(91));

        var result = await repository.ResolveFinalByRouteAsync(22, "WF", CancellationToken.None);

        Assert.True(result.IsFound);
        Assert.Equal(91, result.Activity!.ActivityId);
        Assert.Equal(1, result.MatchCount);
        AssertCanonicalFinalQuery(Assert.Single(captured));
    }

    [Fact]
    public async Task ResolveFinalByRouteAsync_ReturnsMissingWithoutSelectingAnotherActivity()
    {
        var (repository, captured) = CreateRepository();

        var result = await repository.ResolveFinalByRouteAsync(22, "WF", CancellationToken.None);

        Assert.Equal(WorkflowFinalActivityResolutionStatus.Missing, result.Status);
        Assert.Null(result.Activity);
        Assert.Equal(0, result.MatchCount);
        AssertCanonicalFinalQuery(Assert.Single(captured));
    }

    [Fact]
    public async Task ResolveFinalByRouteAsync_ReturnsAmbiguousWithoutSelectingTheFirstActivity()
    {
        var (repository, captured) = CreateRepository(CreateActivity(91), CreateActivity(92));

        var result = await repository.ResolveFinalByRouteAsync(22, "WF", CancellationToken.None);

        Assert.Equal(WorkflowFinalActivityResolutionStatus.Ambiguous, result.Status);
        Assert.Null(result.Activity);
        Assert.Equal(2, result.MatchCount);
        AssertCanonicalFinalQuery(Assert.Single(captured));
    }

    [Fact]
    public async Task ResolveFinalByRouteAsync_RejectsInvalidTrustedScopeBeforeQuery()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new WorkflowActivityMetadataRepository(
            engine.Object,
            new MySqlWorkflowDatabaseDialect());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            repository.ResolveFinalByRouteAsync(0, "WF", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            repository.ResolveFinalByRouteAsync(22, " ", CancellationToken.None));
        engine.VerifyNoOtherCalls();
    }

    private static (WorkflowActivityMetadataRepository Repository, List<QueryOptions> Captured)
        CreateRepository(params WorkflowActivityMetadata[] rows)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        engine.Setup(value => value.GetAllAsync<WorkflowActivityMetadata>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(captured.Add)
            .ReturnsAsync(new QueryResult<WorkflowActivityMetadata>
            {
                Success = true,
                Data = rows.ToList()
            });

        return (
            new WorkflowActivityMetadataRepository(engine.Object, new MySqlWorkflowDatabaseDialect()),
            captured);
    }

    private static WorkflowActivityMetadata CreateActivity(int activityId) =>
        new(activityId, 2, "NORMAL", "NORMAL", 0, true);

    private static void AssertCanonicalFinalQuery(QueryOptions query)
    {
        Assert.Equal("WF", query.DefaultAlias);
        Assert.Equal(22, query.Filters["Rutas_Workflow_id_Ruta"]);
        Assert.Equal(1, query.Filters["actividad_final"]);
        Assert.Equal(2, query.Limit);
        Assert.Contains("listado_actividades_workflow", query.TableName, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ACTIVIDAD_FINAL = 1", query.RawSelect, StringComparison.OrdinalIgnoreCase);
    }
}
