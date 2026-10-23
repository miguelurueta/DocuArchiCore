using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar.Errors;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowSecondaryFailureTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task RollbackAndDisposeNeverReplacePrimaryForEitherProvider(bool sqlServer, bool cancellation)
    {
        Exception primary = cancellation ? new OperationCanceledException("private-primary") : new InvalidOperationException("private-primary");
        IWorkflowTransitionUnitOfWork uow;
        if (sqlServer)
        {
            var session = new Mock<IWorkflowSqlServerTransactionSession>();
            session.SetupGet(x => x.Connection).Returns(Mock.Of<IDbConnection>());
            session.SetupGet(x => x.Transaction).Returns(Mock.Of<IDbTransaction>());
            session.Setup(x => x.RollbackAsync(CancellationToken.None)).ThrowsAsync(new IOException("private-rollback"));
            session.Setup(x => x.DisposeAsync()).Returns(ValueTask.FromException(new IOException("private-dispose")));
            var factory = new Mock<IWorkflowSqlServerTransactionSessionFactory>();
            factory.Setup(x => x.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);
            uow = new SqlServerWorkflowTransitionUnitOfWork(factory.Object);
        }
        else
        {
            var session = new Mock<IWorkflowMySqlTransactionSession>();
            session.SetupGet(x => x.Connection).Returns(Mock.Of<IDbConnection>());
            session.SetupGet(x => x.Transaction).Returns(Mock.Of<IDbTransaction>());
            session.Setup(x => x.RollbackAsync(CancellationToken.None)).ThrowsAsync(new IOException("private-rollback"));
            session.Setup(x => x.DisposeAsync()).Returns(ValueTask.FromException(new IOException("private-dispose")));
            var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>();
            factory.Setup(x => x.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);
            uow = new MySqlWorkflowTransitionUnitOfWork(factory.Object);
        }
        var endpoint = new MySqlEndpointIdentity("localhost", 3306, "mysql");
        var topology = new WorkflowAtomicTopology("WF", "wf", endpoint, null, null, null, false, true, true, true, true);
        var actual = await Record.ExceptionAsync(() => uow.ExecuteAsync<int>(topology, (_, _) => Task.FromException<int>(primary), CancellationToken.None));
        Assert.Same(primary, actual);
        var diagnostic = WorkflowTerminationDiagnostics.FromException(actual!);
        Assert.True(diagnostic.RollbackFailed);
        Assert.True(diagnostic.CleanupFailed);
        Assert.DoesNotContain("private-", System.Text.Json.JsonSerializer.Serialize(WorkflowTerminationDiagnostics.ToMetadata(diagnostic)));
    }
}
