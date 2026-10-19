using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowPreviewServiceTests
{
    [Fact]
    public async Task ConsultarAsync_InvalidId_DoesNotAuthorizeOrRead()
    {
        var harness = Harness();
        var result = await harness.Service.ConsultarAsync(0, CancellationToken.None);
        Assert.Equal(WorkflowPreviewServiceStatus.InvalidTaskId, result.Status);
        harness.Authorization.VerifyNoOtherCalls();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ConsultarAsync_DifferentOwner_DeniesBeforeConnectorReads()
    {
        var harness = Harness();
        Authorize(harness);
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ReturnsAsync([Task(owner: 99)]);

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.Equal(WorkflowPreviewServiceStatus.AccessDenied, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ConsultarAsync_MissingActiveTask_ReturnsNotFound()
    {
        var harness = Harness();
        Authorize(harness);
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ReturnsAsync([]);

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.Equal(WorkflowPreviewServiceStatus.TaskNotFoundOrInactive, result.Status);
    }

    [Fact]
    public async Task ConsultarAsync_RouteSource_ReturnsSafeSortedPreviewAndStateToken()
    {
        var harness = Harness();
        Authorize(harness);
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ReturnsAsync([Task()]);
        harness.Tasks.Setup(value => value.ResolveConnectorSourceAsync(501, "RAD", "WF", CancellationToken.None))
            .ReturnsAsync([new WorkflowPreviewSourceRow { FlowId = 0 }]);
        harness.Connectors.Setup(value => value.FindRouteAsync(9, 12, 4, "WF", CancellationToken.None))
            .ReturnsAsync([
                Route(2, "Zeta"),
                Route(1, "Alfa", authorization: 1)
            ]);

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(900, result.Data!.TokenVersion);
        Assert.Equal(["Alfa", "Zeta"], result.Data.Transiciones.Select(value => value.Destino.NombreActividad));
        Assert.Equal("Ruta", result.Data.Transiciones[0].ConnectorSource);
        Assert.Equal("AUTHORIZATION_REQUIRED", Assert.Single(result.Data.Transiciones[0].Requisitos).Codigo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ConsultarAsync_InvalidStateId_FailsClosedBeforeConnectorReads(long stateId)
    {
        var harness = Harness();
        Authorize(harness);
        var task = Task();
        task.StateId = stateId;
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ReturnsAsync([task]);

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.Equal(WorkflowPreviewServiceStatus.ConfigurationIncomplete, result.Status);
        Assert.Null(result.Data);
        harness.Tasks.Verify(value => value.ResolveConnectorSourceAsync(
            It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ConsultarAsync_TokenIsStableAndChangesExactlyWithStateId()
    {
        var harness = Harness();
        Authorize(harness);
        var first = Task();
        first.StateId = 92731;
        var second = Task();
        second.StateId = 92732;
        harness.Tasks.SetupSequence(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ReturnsAsync([first]).ReturnsAsync([first])
            .ReturnsAsync([first]).ReturnsAsync([first])
            .ReturnsAsync([second]).ReturnsAsync([second]);
        harness.Tasks.Setup(value => value.ResolveConnectorSourceAsync(501, "RAD", "WF", CancellationToken.None))
            .ReturnsAsync([new WorkflowPreviewSourceRow { FlowId = 0 }]);
        harness.Connectors.Setup(value => value.FindRouteAsync(9, 12, 4, "WF", CancellationToken.None))
            .ReturnsAsync([Route(1, "Destino")]);

        var firstResult = await harness.Service.ConsultarAsync(501, CancellationToken.None);
        var repeatedResult = await harness.Service.ConsultarAsync(501, CancellationToken.None);
        var changedResult = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.Equal(92731, firstResult.Data!.TokenVersion);
        Assert.Equal(firstResult.Data.TokenVersion, repeatedResult.Data!.TokenVersion);
        Assert.Equal(92732, changedResult.Data!.TokenVersion);
    }

    [Fact]
    public async Task ConsultarAsync_FlowSource_UsesFlowRepositoryAndSupportsEmptyResult()
    {
        var harness = Harness();
        Authorize(harness);
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ReturnsAsync([Task(flowActivityId: 88)]);
        harness.Tasks.Setup(value => value.ResolveConnectorSourceAsync(501, "RAD", "WF", CancellationToken.None))
            .ReturnsAsync([new WorkflowPreviewSourceRow { FlowId = 33 }]);
        harness.Connectors.Setup(value => value.FindFlowAsync(33, 88, 71, "WF", CancellationToken.None))
            .ReturnsAsync([]);

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!.Transiciones);
        harness.Connectors.Verify(value => value.FindRouteAsync(
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConsultarAsync_InvalidConnectorFlags_ReturnsConfigurationIncomplete()
    {
        var harness = Harness();
        Authorize(harness);
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None)).ReturnsAsync([Task()]);
        harness.Tasks.Setup(value => value.ResolveConnectorSourceAsync(501, "RAD", "WF", CancellationToken.None))
            .ReturnsAsync([new WorkflowPreviewSourceRow { FlowId = 0 }]);
        harness.Connectors.Setup(value => value.FindRouteAsync(9, 12, 4, "WF", CancellationToken.None))
            .ReturnsAsync([Route(1, "Destino", authorization: 2)]);

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.Equal(WorkflowPreviewServiceStatus.ConfigurationIncomplete, result.Status);
    }

    [Fact]
    public async Task ConsultarAsync_RepositoryFailure_IsSanitizedAsUnexpected()
    {
        var harness = Harness();
        Authorize(harness);
        harness.Tasks.Setup(value => value.FindSelectedActiveAsync(501, "WF", CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("server=db;password=secret; SELECT *"));

        var result = await harness.Service.ConsultarAsync(501, CancellationToken.None);

        Assert.Equal(WorkflowPreviewServiceStatus.UnexpectedFailure, result.Status);
    }

    [Fact]
    public async Task ConsultarAsync_TwentyConcurrentReaders_KeepResponsesIsolated()
    {
        var authorization = new Mock<IWorkflowPreviewAuthorizationService>();
        authorization.Setup(value => value.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(
                WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(10, 71, 4, 9, "WF")));
        var tasks = new Mock<IWorkflowTaskPreviewRepository>();
        tasks.Setup(value => value.FindSelectedActiveAsync(It.IsAny<long>(), "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync((long id, string alias, CancellationToken cancellationToken) =>
            {
                var row = Task();
                row.TaskId = id;
                row.StateId = 1000 + id;
                return [row];
            });
        tasks.Setup(value => value.ResolveConnectorSourceAsync(It.IsAny<long>(), "RAD", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new WorkflowPreviewSourceRow { FlowId = 0 }]);
        var connectors = new Mock<IWorkflowConnectorPreviewRepository>();
        connectors.Setup(value => value.FindRouteAsync(9, 12, 4, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([Route(1, "Destino")]);
        var mapper = new MapperConfiguration(options => options.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var service = new ConsultarTransicionesDisponiblesService(
            authorization.Object, tasks.Object, PreviewCanonicalFixture.Create(authorization.Object, tasks.Object, connectors.Object), mapper,
            NullLogger<ConsultarTransicionesDisponiblesService>.Instance);

        var results = await System.Threading.Tasks.Task.WhenAll(Enumerable.Range(1, 20)
            .Select(index => service.ConsultarAsync(500 + index, CancellationToken.None)));

        Assert.All(results, result => Assert.True(result.IsSuccess));
        Assert.Equal(20, results.Select(result => result.Data!.IdTarea).Distinct().Count());
        Assert.Equal(20, results.Select(result => result.Data!.TokenVersion).Distinct().Count());
        Assert.All(results, result => Assert.Equal(1000 + result.Data!.IdTarea, result.Data.TokenVersion));
        connectors.Verify(value => value.FindRouteAsync(9, 12, 4, "WF", It.IsAny<CancellationToken>()), Times.Exactly(20));
    }

    private static PreviewHarness Harness()
    {
        var authorization = new Mock<IWorkflowPreviewAuthorizationService>(MockBehavior.Strict);
        var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        tasks.Setup(x => x.FindFlowActivityAsync(88, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowFlowActivityRow { FlowActivityId = 88, FlowId = 33, ActivityId = 12 } });
        var connectors = new Mock<IWorkflowConnectorPreviewRepository>(MockBehavior.Strict);
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        return new(authorization, tasks, connectors,
            new ConsultarTransicionesDisponiblesService(
                authorization.Object, tasks.Object, PreviewCanonicalFixture.Create(authorization.Object, tasks.Object, connectors.Object), mapper,
                NullLogger<ConsultarTransicionesDisponiblesService>.Instance));
    }

    private static void Authorize(PreviewHarness harness) =>
        harness.Authorization.Setup(value => value.ResolveAsync(CancellationToken.None))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(
                WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(10, 71, 4, 9, "WF")));

    private static WorkflowPreviewTaskRow Task(int owner = 71, int flowActivityId = 0) => new()
    {
        StateId = 900,
        TaskId = 501,
        RouteId = 9,
        RouteName = "RAD",
        ActivityId = 12,
        ActivityName = "Revisar",
        WorkflowUserId = owner,
        FlowId = flowActivityId > 0 ? 33 : 0,
        FlowActivityId = flowActivityId
    };

    private static WorkflowPreviewRouteConnectorRow Route(long id, string name, int authorization = 0) => new()
    {
        ConnectorId = id,
        DestinationActivityId = checked((int)id + 20),
        DestinationActivityName = name,
        RequiresAuthorization = authorization
    };

    private sealed record PreviewHarness(
        Mock<IWorkflowPreviewAuthorizationService> Authorization,
        Mock<IWorkflowTaskPreviewRepository> Tasks,
        Mock<IWorkflowConnectorPreviewRepository> Connectors,
        ConsultarTransicionesDisponiblesService Service);
}
