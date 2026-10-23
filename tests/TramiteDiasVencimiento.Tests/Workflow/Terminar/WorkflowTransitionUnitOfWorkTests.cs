using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTransitionUnitOfWorkTests
{

    [Fact]
    public async Task Scrum428_RollbackFailureRetainsOriginalExceptionAndSafeSecondaryEvidence()
    {
        var primary = new InvalidOperationException("private-primary");
        var session = CreateSession();
        session.Setup(x => x.RollbackAsync(CancellationToken.None)).ThrowsAsync(new IOException("private-secondary"));
        var uow = new MySqlWorkflowTransitionUnitOfWork(CreateFactory(session.Object).Object);
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => uow.ExecuteAsync(
            CreateEligibleTopology(), (_, _) => Task.FromException<int>(primary), CancellationToken.None));
        Assert.Same(primary, actual);
        Assert.True(actual.Data[WorkflowFailureEvidence.RollbackFailedKey] is true);
        var diagnostic = MiApp.Services.Service.Workflow.Terminar.Errors.WorkflowTerminationDiagnostics.FromException(actual);
        Assert.True(diagnostic.RollbackFailed);
        Assert.DoesNotContain("private-", System.Text.Json.JsonSerializer.Serialize(
            MiApp.Services.Service.Workflow.Terminar.Errors.WorkflowTerminationDiagnostics.ToMetadata(diagnostic)));
    }

    [Fact]
    public async Task ExecuteAsync_ProvidesOneConnectionAndTransactionToEveryOperationThenCommits()
    {
        var session = CreateSession();
        var factory = CreateFactory(session.Object);
        var unitOfWork = new MySqlWorkflowTransitionUnitOfWork(factory.Object);
        var observedScopes = new List<WorkflowTransitionScope>();

        var result = await unitOfWork.ExecuteAsync(
            CreateEligibleTopology(),
            async (scope, cancellationToken) =>
            {
                await CaptureAsync(scope, observedScopes, cancellationToken);
                await CaptureAsync(scope, observedScopes, cancellationToken);
                await CaptureAsync(scope, observedScopes, cancellationToken);
                return "confirmed";
            },
            CancellationToken.None);

        Assert.Equal("confirmed", result);
        Assert.Equal(3, observedScopes.Count);
        Assert.All(observedScopes, scope =>
        {
            Assert.Same(session.Object.Connection, scope.Connection);
            Assert.Same(session.Object.Transaction, scope.Transaction);
        });
        Assert.Same(observedScopes[0], observedScopes[1]);
        Assert.Same(observedScopes[1], observedScopes[2]);
        factory.Verify(value => value.OpenAsync("WF", It.IsAny<CancellationToken>()), Times.Once);
        session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        session.Verify(value => value.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
        session.Verify(value => value.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_RollsBackWhenAnOperationFails()
    {
        var session = CreateSession();
        var unitOfWork = new MySqlWorkflowTransitionUnitOfWork(CreateFactory(session.Object).Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            unitOfWork.ExecuteAsync(
                CreateEligibleTopology(),
                (_, _) => Task.FromException<int>(new InvalidOperationException("induced failure")),
                CancellationToken.None));

        session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        session.Verify(value => value.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_RollsBackWhenCancellationOccursDuringAnOperation()
    {
        var session = CreateSession();
        var unitOfWork = new MySqlWorkflowTransitionUnitOfWork(CreateFactory(session.Object).Object);
        using var cancellation = new CancellationTokenSource();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            unitOfWork.ExecuteAsync(
                CreateEligibleTopology(),
                (_, _) =>
                {
                    cancellation.Cancel();
                    return Task.FromCanceled<int>(cancellation.Token);
                },
                cancellation.Token));

        session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        session.Verify(value => value.DisposeAsync(), Times.Once);
    }

    private static Task CaptureAsync(
        WorkflowTransitionScope scope,
        ICollection<WorkflowTransitionScope> observedScopes,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        observedScopes.Add(scope);
        return Task.CompletedTask;
    }

    private static Mock<IWorkflowMySqlTransactionSession> CreateSession()
    {
        var connection = new Mock<IDbConnection>(MockBehavior.Strict).Object;
        var transaction = new Mock<IDbTransaction>(MockBehavior.Strict).Object;
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);

        session.SetupGet(value => value.Connection).Returns(connection);
        session.SetupGet(value => value.Transaction).Returns(transaction);
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        session.Setup(value => value.RollbackAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);

        return session;
    }

    private static Mock<IWorkflowMySqlTransactionSessionFactory> CreateFactory(
        IWorkflowMySqlTransactionSession session)
    {
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);
        return factory;
    }

    private static WorkflowAtomicTopology CreateEligibleTopology() => new(
        WorkflowAlias: "WF",
        WorkflowSchema: "trusted_wf_schema",
        WorkflowEndpoint: new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        RadicacionAlias: "DA",
        RadicacionSchema: "trusted_da_schema",
        RadicacionEndpoint: new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        RequiresRadicacionUpdate: true,
        WorkflowTableIsInnoDb: true,
        RadicacionTableIsInnoDb: true,
        HasCrossSchemaWritePrivilege: true,
        IdempotencySchemaContractSatisfied: true);
}
