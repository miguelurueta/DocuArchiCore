using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowRadicacionManualContextRepositoryTests
{
    [Fact]
    public async Task ExcepcionDeLecturaConservaOperacionYCausaInternaSinMensajeCrudo()
    {
        var cause = new TimeoutException("private-sentinel");
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<ContextoRadicacionManual>(It.IsAny<QueryOptions>())).ThrowsAsync(cause);
        var repository = new WorkflowRadicacionManualContextRepository(engine.Object, new MySqlWorkflowDatabaseDialect());
        var exception = await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() =>
            repository.ConsultarVinculosBasicosRadicacionAsync(100, "DA", CancellationToken.None));
        Assert.Equal(WorkflowFailureOperation.ReadRadicacion, exception.Operation);
        Assert.Same(cause, exception.InnerException);
        Assert.DoesNotContain("private-sentinel", exception.Message);
    }

    [Fact]
    public async Task CancelacionDeLecturaNoSeTransformaEnFalloDePersistencia()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new WorkflowRadicacionManualContextRepository(engine.Object, new MySqlWorkflowDatabaseDialect());
        using var cancellation = new CancellationTokenSource();cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.ConsultarVinculosBasicosRadicacionAsync(100, "DA", cancellation.Token));
        engine.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LecturaBasicaNoConsultaConfiguracionYNoFiltraEstado()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<ContextoRadicacionManual>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<ContextoRadicacionManual> { Success = true, Data = [] });
        var repository = new WorkflowRadicacionManualContextRepository(engine.Object, new MySqlWorkflowDatabaseDialect());
        Assert.Empty(await repository.ConsultarVinculosBasicosRadicacionAsync(100, "DA", CancellationToken.None));
        Assert.True(captured!.Joins is null || captured.Joins.Count == 0);
        Assert.Single(captured.Filters);
        Assert.Equal(100L, captured.Filters["id_tarea_workflow"]);
        Assert.Equal(2, captured.Limit);
        Assert.DoesNotContain("tipo_doc_entrante", captured.RawSelect);
    }

    [Fact]
    public async Task ConsultarVinculosNoFiltraEstadoNiOcultaRelacionesIncompletas()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var rows = new[] { new ContextoRadicacionManual { IdEstadoRadicado = 6, Estado = 1 }, new() { IdEstadoRadicado = 7, Estado = 2 } };
        engine.Setup(x => x.GetAllAsync<ContextoRadicacionManual>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<ContextoRadicacionManual> { Success = true, Data = rows });
        var repository = new WorkflowRadicacionManualContextRepository(engine.Object, new MySqlWorkflowDatabaseDialect());
        var actual = await repository.ConsultarVinculosRadicacionAsync(100, 71, "DA", CancellationToken.None);
        Assert.Equal(rows, actual);
        Assert.Equal("DA", captured!.DefaultAlias);
        Assert.Equal(2, captured.Limit);
        Assert.Equal(100L, captured.RawParameters["IdTarea"]);
        Assert.Equal(71, captured.RawParameters["IdUsuarioGestion"]);
        Assert.Equal("WHERE e.id_tarea_workflow = @IdTarea", Assert.Single(captured.RawConditions));
        Assert.DoesNotContain(captured.RawConditions, condition => condition.Contains("estado =", StringComparison.OrdinalIgnoreCase));
        Assert.All(captured.Joins, join => Assert.StartsWith("LEFT JOIN", join));
        Assert.Contains("PermisoRadicar", captured.RawSelect);
        Assert.Contains("IdRadicadorDelActor", captured.RawSelect);
    }

    [Fact]
    public async Task ConsultarVinculosResultadoFallidoNoSeConvierteEnAusencia()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<ContextoRadicacionManual>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<ContextoRadicacionManual> { Success = false, Data = [], Message = "private-sentinel" });
        var repository = new WorkflowRadicacionManualContextRepository(engine.Object, new MySqlWorkflowDatabaseDialect());
        var exception = await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() =>
            repository.ConsultarVinculosRadicacionAsync(100, 71, "DA", CancellationToken.None));
        Assert.Equal(WorkflowFailureOperation.ReadRadicacion, exception.Operation);
        Assert.DoesNotContain("private-sentinel", exception.Message);
    }

    [Fact]
    public async Task ConsultarEstadosUsaHistorialAscendenteSinFiltroDeActivoOSeleccion()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<WorkflowRadicacionManualContextRepository.IdentificadorEstadoWorkflow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<WorkflowRadicacionManualContextRepository.IdentificadorEstadoWorkflow>
            { Success = true, Data = [new() { IdEstado = 9 }, new() { IdEstado = 10 }] });
        var repository = new WorkflowRadicacionManualContextRepository(engine.Object, new SqlServerWorkflowDatabaseDialect());
        var result = await repository.ConsultarPrimerosEstadosWorkflowAsync(100, "WF", CancellationToken.None);
        Assert.Equal(new long[] { 9, 10 }, result);
        Assert.Equal("wf.estados_tarea_workflow", captured!.TableName);
        Assert.Equal("WF", captured.DefaultAlias);
        Assert.Single(captured.Filters);
        Assert.Equal("ASC", Assert.Single(captured.OrderByFields).Direction);
        Assert.Equal(2, captured.Limit);
    }
}
