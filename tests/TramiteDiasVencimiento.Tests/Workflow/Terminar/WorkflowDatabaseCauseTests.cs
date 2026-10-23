using System.Reflection;
using System.Text.Json;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar.Errors;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowDatabaseCauseTests
{
    [Theory]
    [InlineData(1054, "esquema")]
    [InlineData(1142, "acceso")]
    [InlineData(1452, "relación")]
    [InlineData(1062, "unicidad")]
    public async Task FailedQueryResultWithoutThrowRetainsCauseAndSanitizesProvider(int number, string expectedDetail)
    {
        const string secret = "SELECT password='private-sentinel' FROM /private/path";
        var provider = (MySqlException)Activator.CreateInstance(typeof(MySqlException),
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, null, [secret, number], null)!;
        var result = new QueryResult<WorkflowTerminationPreparationTask> { Success = false, ErrorMessage = secret, Message = secret };
        typeof(QueryResult<WorkflowTerminationPreparationTask>).GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(result, provider);
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<WorkflowTerminationPreparationTask>(It.IsAny<QueryOptions>())).ReturnsAsync(result);
        var repository = new WorkflowTerminationPreparationTaskRepository(engine.Object, new MySqlWorkflowDatabaseDialect());
        var actual = await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() => repository.FindActiveAsync(501, "WF", CancellationToken.None));
        Assert.Same(provider, actual.InnerException);
        var metadata = WorkflowTerminationDiagnostics.ToMetadata(WorkflowTerminationDiagnostics.FromException(actual));
        Assert.Equal("WORKFLOW_TASK_QUERY_FAILED", metadata["TechnicalCode"]);
        Assert.Contains(expectedDetail, (string)metadata["TechnicalDetail"]!);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(metadata));
    }
}
