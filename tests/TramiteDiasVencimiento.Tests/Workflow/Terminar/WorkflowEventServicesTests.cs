using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowEventServicesTests
{
    [Fact]
    public async Task Catalog_RejectsPluginEvenWhenApproved()
    {
        var catalog = new WorkflowEventCatalog(new StubCatalogRepository([
            CatalogEntry(isPlugin: true)
        ]));

        var result = await catalog.ResolveAsync(
            CreateContext(),
            WorkflowEventPhase.AfterTransition,
            WorkflowEventCapability.Integration,
            CancellationToken.None);

        Assert.False(result.CanExecute);
        Assert.Equal(WorkflowEventCatalogResolutionStatus.ConfigurationInvalid, result.Status);
        Assert.Contains(result.Violations, violation => violation.Code == "WORKFLOW_EVENT_CONFIGURATION_INVALID");
    }

    [Fact]
    public async Task Catalog_ReturnsApprovedEntriesForRequiredCapability()
    {
        var catalog = new WorkflowEventCatalog(new StubCatalogRepository([
            CatalogEntry(capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Integration })
        ]));

        var result = await catalog.ResolveAsync(
            CreateContext(),
            WorkflowEventPhase.AfterTransition,
            WorkflowEventCapability.Integration,
            CancellationToken.None);

        Assert.True(result.CanExecute);
        Assert.Single(result.Entries);
    }

    [Fact]
    public async Task BeforePipeline_ReturnsConfiguredVeto()
    {
        var registry = new WorkflowEventHandlerRegistry(
            [new StubBeforeHandler(BeforeTransitionResult.Veto(new WorkflowEventViolation(
                "WORKFLOW_BEFORE_EVENT_VETOED",
                "Validación previa rechazada.")))],
            [],
            []);
        var pipeline = new WorkflowBeforeTransitionPipeline(registry);

        var result = await pipeline.ValidateAsync(
            CreateContext(),
            [CatalogEntry(
                phase: WorkflowEventPhase.BeforeTransition,
                capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Validation })],
            CancellationToken.None);

        Assert.False(result.Allowed);
        Assert.Equal("WORKFLOW_BEFORE_EVENT_VETOED", result.Violations.Single().Code);
    }

    [Fact]
    public async Task BeforePipeline_PropagatesCancellationBeforeMutation()
    {
        var registry = new WorkflowEventHandlerRegistry(
            [new StubBeforeHandler(BeforeTransitionResult.Allow())],
            [],
            []);
        var pipeline = new WorkflowBeforeTransitionPipeline(registry);
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(() => pipeline.ValidateAsync(
            CreateContext(),
            [CatalogEntry(
                phase: WorkflowEventPhase.BeforeTransition,
                capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Validation })],
            source.Token));
    }

    [Fact]
    public async Task BeforePipeline_ReturnsSanitizedVetoWhenConfiguredHandlerIsMissing()
    {
        var pipeline = new WorkflowBeforeTransitionPipeline(new WorkflowEventHandlerRegistry([], [], []));

        var result = await pipeline.ValidateAsync(
            CreateContext(),
            [CatalogEntry(
                phase: WorkflowEventPhase.BeforeTransition,
                capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Validation })],
            CancellationToken.None);

        Assert.False(result.Allowed);
        Assert.Equal("WORKFLOW_EVENT_CONFIGURATION_INVALID", result.Violations.Single().Code);
        Assert.DoesNotContain("SQL", result.Violations.Single().UserMessage, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Password", result.Violations.Single().UserMessage, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("stack", result.Violations.Single().UserMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OutboxIntentFactory_CreatesOnlyPosteriorMinimalPayload()
    {
        var factory = new WorkflowOutboxIntentFactory();

        var intents = factory.CreatePosteriorIntents(
            CreateContext(),
            [
                CatalogEntry(),
                CatalogEntry(
                    eventName: "Before",
                    phase: WorkflowEventPhase.BeforeTransition,
                    capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Validation })
            ],
            DateTimeOffset.UtcNow);

        var intent = Assert.Single(intents);
        Assert.Equal(WorkflowEventPhase.AfterTransition, intent.Phase);
        Assert.Contains("\"taskId\":101", intent.PayloadJson, StringComparison.Ordinal);
        Assert.DoesNotContain("password", intent.PayloadJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("connection", intent.PayloadJson, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OutboxIntentFactory_CreatesAfterFinalizationWithNeutralStateIdentity()
    {
        var factory = new WorkflowOutboxIntentFactory();
        var context = CreateContext() with
        {
            SuccessorTaskId = null,
            IdempotencyKey = new WorkflowIdempotencyKey(101, 27, WorkflowTransitionOperation.Final, "req-1"),
            CreatedStateId = 205
        };

        var intent = Assert.Single(factory.CreatePosteriorIntents(
            context,
            [CatalogEntry(
                eventName: "FinalizationCompleted",
                phase: WorkflowEventPhase.AfterFinalization,
                capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Integration })],
            DateTimeOffset.UtcNow));

        Assert.Equal(WorkflowEventPhase.AfterFinalization, intent.Phase);
        Assert.Contains("\"successorTaskId\":null", intent.PayloadJson, StringComparison.Ordinal);
        Assert.Contains("\"createdStateId\":205", intent.PayloadJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dispatcher_MarksSucceededWhenHandlerSucceeds()
    {
        var repository = new StubOutboxRepository(CreateMessage());
        var registry = new WorkflowEventHandlerRegistry(
            [],
            [new StubAfterHandler(WorkflowEventDispatchResult.Success())],
            []);
        var dispatcher = new WorkflowOutboxDispatcher(repository, registry);

        var result = await dispatcher.DispatchNextAsync("worker-1", CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result!.Succeeded);
        Assert.True(repository.MarkedSucceeded);
        Assert.False(repository.MarkedRetry);
        Assert.False(repository.MarkedDeadLetter);
    }

    [Fact]
    public async Task Dispatcher_DeadLettersMissingHandler()
    {
        var repository = new StubOutboxRepository(CreateMessage(handlerKey: "missing"));
        var dispatcher = new WorkflowOutboxDispatcher(
            repository,
            new WorkflowEventHandlerRegistry([], [], []));

        var result = await dispatcher.DispatchNextAsync("worker-1", CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result!.Succeeded);
        Assert.False(result.Retryable);
        Assert.True(repository.MarkedDeadLetter);
    }

    [Fact]
    public async Task Dispatcher_MarksRetryWithSanitizedResultWhenHandlerThrows()
    {
        var repository = new StubOutboxRepository(CreateMessage());
        var dispatcher = new WorkflowOutboxDispatcher(
            repository,
            new WorkflowEventHandlerRegistry([], [new ThrowingAfterHandler()], []));

        var result = await dispatcher.DispatchNextAsync("worker-1", CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result!.Succeeded);
        Assert.True(result.Retryable);
        Assert.Equal("WORKFLOW_EVENT_HANDLER_UNEXPECTED_ERROR", result.Code);
        Assert.Equal("Unexpected handler error.", result.SanitizedDetail);
        Assert.True(repository.MarkedRetry);
        Assert.False(repository.MarkedDeadLetter);
    }

    [Fact]
    public async Task Dispatcher_PropagatesCancellationWithoutMarkingMessage()
    {
        var repository = new StubOutboxRepository(CreateMessage());
        var dispatcher = new WorkflowOutboxDispatcher(
            repository,
            new WorkflowEventHandlerRegistry([], [new CancelingAfterHandler()], []));

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            dispatcher.DispatchNextAsync("worker-1", CancellationToken.None));

        Assert.False(repository.MarkedSucceeded);
        Assert.False(repository.MarkedRetry);
        Assert.False(repository.MarkedDeadLetter);
    }

    [Fact]
    public async Task Dispatcher_ReturnsNullWhenNoMessageIsClaimed()
    {
        var repository = new StubOutboxRepository(null);
        var dispatcher = new WorkflowOutboxDispatcher(repository, new WorkflowEventHandlerRegistry([], [], []));

        var result = await dispatcher.DispatchNextAsync("worker-1", CancellationToken.None);

        Assert.Null(result);
        Assert.False(repository.MarkedSucceeded);
        Assert.False(repository.MarkedRetry);
        Assert.False(repository.MarkedDeadLetter);
    }

    [Fact]
    public async Task Dispatcher_ConcurrentWorkersExecuteTheSameLeasedMessageOnlyOnce()
    {
        var repository = new SingleClaimOutboxRepository(CreateMessage());
        var handler = new CountingAfterHandler();
        var dispatcher = new WorkflowOutboxDispatcher(
            repository,
            new WorkflowEventHandlerRegistry([], [handler], []));

        var results = await Task.WhenAll(
            dispatcher.DispatchNextAsync("worker-1", CancellationToken.None),
            dispatcher.DispatchNextAsync("worker-2", CancellationToken.None));

        Assert.Single(results, static result => result is { Succeeded: true });
        Assert.Equal(1, handler.ExecuteCount);
        Assert.Equal(1, repository.SucceededCount);
        Assert.Equal(2, repository.ClaimAttempts);
    }

    private static WorkflowEventContext CreateContext() =>
        new(
            TransitionId: 9001,
            TaskId: 101,
            SuccessorTaskId: 102,
            ConnectorId: 19,
            WorkflowUserId: 27,
            WorkflowAlias: "WF",
            RadicacionAlias: "DA",
            IdempotencyKey: new WorkflowIdempotencyKey(101, 27, WorkflowTransitionOperation.Normal, "req-1"),
            RequestId: "req-1",
            ContractVersion: 1);

    private static WorkflowEventCatalogEntry CatalogEntry(
        string eventName = "TransitionCompleted",
        WorkflowEventPhase phase = WorkflowEventPhase.AfterTransition,
        WorkflowEventApprovalState approvalState = WorkflowEventApprovalState.Approved,
        bool featureFlagEnabled = true,
        bool isPlugin = false,
        IReadOnlySet<WorkflowEventCapability>? capabilities = null) =>
        new(
            eventName,
            1,
            phase,
            approvalState,
            "handler",
            "workflow",
            capabilities ?? new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Integration },
            featureFlagEnabled,
            isPlugin,
            isPlugin ? "hash" : null);

    private static WorkflowOutboxMessage CreateMessage(string handlerKey = "handler") =>
        new(
            Guid.NewGuid(),
            "TransitionCompleted",
            1,
            WorkflowEventPhase.AfterTransition,
            handlerKey,
            """{"taskId":101}""",
            "TransitionCompleted:1:9001:req-1",
            "req-1",
            WorkflowOutboxState.Pending,
            0,
            null,
            null,
            null,
            null,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);

    private sealed class StubCatalogRepository : IWorkflowEventCatalogRepository
    {
        private readonly IReadOnlyList<WorkflowEventCatalogEntry> _entries;

        public StubCatalogRepository(IReadOnlyList<WorkflowEventCatalogEntry> entries)
        {
            _entries = entries;
        }

        public Task<IReadOnlyList<WorkflowEventCatalogEntry>> GetConfiguredEventsAsync(
            WorkflowEventContext context,
            WorkflowEventPhase phase,
            CancellationToken cancellationToken) =>
            Task.FromResult(_entries);
    }

    private sealed class StubBeforeHandler : IBeforeTransitionHandler
    {
        private readonly BeforeTransitionResult _result;

        public StubBeforeHandler(BeforeTransitionResult result)
        {
            _result = result;
        }

        public string HandlerKey => "handler";

        public Task<BeforeTransitionResult> ValidateAsync(
            WorkflowEventContext context,
            CancellationToken cancellationToken) =>
            Task.FromResult(_result);
    }

    private sealed class StubAfterHandler : IAfterTransitionHandler
    {
        private readonly WorkflowEventDispatchResult _result;

        public StubAfterHandler(WorkflowEventDispatchResult result)
        {
            _result = result;
        }

        public string HandlerKey => "handler";

        public Task<WorkflowEventDispatchResult> ExecuteAsync(
            WorkflowOutboxMessage message,
            CancellationToken cancellationToken) =>
            Task.FromResult(_result);
    }

    private sealed class CountingAfterHandler : IAfterTransitionHandler
    {
        private int _executeCount;

        public string HandlerKey => "handler";
        public int ExecuteCount => _executeCount;

        public Task<WorkflowEventDispatchResult> ExecuteAsync(
            WorkflowOutboxMessage message,
            CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _executeCount);
            return Task.FromResult(WorkflowEventDispatchResult.Success());
        }
    }

    private sealed class ThrowingAfterHandler : IAfterTransitionHandler
    {
        public string HandlerKey => "handler";

        public Task<WorkflowEventDispatchResult> ExecuteAsync(
            WorkflowOutboxMessage message,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("SQL Server=secret; Password=hidden");
    }

    private sealed class CancelingAfterHandler : IAfterTransitionHandler
    {
        public string HandlerKey => "handler";

        public Task<WorkflowEventDispatchResult> ExecuteAsync(
            WorkflowOutboxMessage message,
            CancellationToken cancellationToken) =>
            throw new OperationCanceledException(cancellationToken);
    }

    private sealed class StubOutboxRepository : IWorkflowOutboxRepository
    {
        private readonly WorkflowOutboxMessage? _message;

        public StubOutboxRepository(WorkflowOutboxMessage? message)
        {
            _message = message;
        }

        public bool MarkedSucceeded { get; private set; }
        public bool MarkedRetry { get; private set; }
        public bool MarkedDeadLetter { get; private set; }

        public Task PersistAsync(
            IReadOnlyList<WorkflowOutboxIntent> intents,
            WorkflowTransitionScope scope,
            CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<WorkflowOutboxClaim?> ClaimNextAsync(
            string leaseOwner,
            TimeSpan leaseDuration,
            CancellationToken cancellationToken) =>
            Task.FromResult(_message is null
                ? null
                : new WorkflowOutboxClaim(_message, leaseOwner, DateTimeOffset.UtcNow.Add(leaseDuration)));

        public Task MarkSucceededAsync(
            WorkflowOutboxClaim claim,
            WorkflowEventDispatchResult result,
            CancellationToken cancellationToken)
        {
            MarkedSucceeded = true;
            return Task.CompletedTask;
        }

        public Task MarkRetryAsync(
            WorkflowOutboxClaim claim,
            WorkflowEventDispatchResult result,
            DateTimeOffset nextAttemptAtUtc,
            CancellationToken cancellationToken)
        {
            MarkedRetry = true;
            return Task.CompletedTask;
        }

        public Task MarkDeadLetterAsync(
            WorkflowOutboxClaim claim,
            WorkflowEventDispatchResult result,
            CancellationToken cancellationToken)
        {
            MarkedDeadLetter = true;
            return Task.CompletedTask;
        }
    }

    private sealed class SingleClaimOutboxRepository : IWorkflowOutboxRepository
    {
        private readonly WorkflowOutboxMessage _message;
        private int _available = 1;
        private int _claimAttempts;
        private int _succeededCount;

        public SingleClaimOutboxRepository(WorkflowOutboxMessage message)
        {
            _message = message;
        }

        public int ClaimAttempts => _claimAttempts;
        public int SucceededCount => _succeededCount;

        public Task PersistAsync(
            IReadOnlyList<WorkflowOutboxIntent> intents,
            WorkflowTransitionScope scope,
            CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<WorkflowOutboxClaim?> ClaimNextAsync(
            string leaseOwner,
            TimeSpan leaseDuration,
            CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _claimAttempts);
            if (Interlocked.Exchange(ref _available, 0) == 0)
            {
                return Task.FromResult<WorkflowOutboxClaim?>(null);
            }

            return Task.FromResult<WorkflowOutboxClaim?>(new WorkflowOutboxClaim(
                _message,
                leaseOwner,
                DateTimeOffset.UtcNow.Add(leaseDuration)));
        }

        public Task MarkSucceededAsync(
            WorkflowOutboxClaim claim,
            WorkflowEventDispatchResult result,
            CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _succeededCount);
            return Task.CompletedTask;
        }

        public Task MarkRetryAsync(
            WorkflowOutboxClaim claim,
            WorkflowEventDispatchResult result,
            DateTimeOffset nextAttemptAtUtc,
            CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task MarkDeadLetterAsync(
            WorkflowOutboxClaim claim,
            WorkflowEventDispatchResult result,
            CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
