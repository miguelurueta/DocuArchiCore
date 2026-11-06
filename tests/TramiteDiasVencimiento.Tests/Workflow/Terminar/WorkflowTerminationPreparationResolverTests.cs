using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed partial class WorkflowTerminationPreparationResolverTests
{

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Scrum428_NormalAndFinalPreserveDocumentaryFailure(bool final, bool configuration)
    {
        var harness = CreateHarness(CreateTask(), finalActivityId: final ? 44 : 99);
        var code = configuration ? "WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE" : "WORKFLOW_RULE_VALIDATION_FAILED";
        var cause = configuration ? WorkflowFailureCause.ReaderMissing : WorkflowFailureCause.Unsatisfied;
        harness.Requirements.Setup(x => x.EvaluateAsync(It.IsAny<ResolvedTransitionConnector>(),
            It.IsAny<WorkflowDocumentRequirementContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowDocumentRequirementEvaluationResult(false, new HashSet<string>(),
                [new(code, "private-sentinel", "authorization", "Error")])
                { FailureCauses = new Dictionary<string, WorkflowFailureCause> { ["authorization"] = cause } });
        var actual = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(configuration ? WorkflowTerminationPreparationStatus.ConfigurationIncomplete
            : WorkflowTerminationPreparationStatus.RuleValidationFailed, actual.Status);
        Assert.Equal(code, Assert.Single(actual.RuleViolations).Code);
        Assert.Equal(cause, actual.Diagnostic!.Cause);
        Assert.Null(actual.StateInstruction);
    }

    [Fact]
    public async Task Scrum428_MixedOrInconsistentEvaluationStaysBlockedByConfiguration()
    {
        var harness = CreateHarness(CreateTask());
        harness.Requirements.Setup(x => x.EvaluateAsync(It.IsAny<ResolvedTransitionConnector>(),
            It.IsAny<WorkflowDocumentRequirementContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowDocumentRequirementEvaluationResult(false, new HashSet<string>(),
                [new("WORKFLOW_RULE_VALIDATION_FAILED", "private", "digitalSignature", "Error"),
                 new("WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE", "private", "authorization", "Error")])
                { FailureCauses = new Dictionary<string, WorkflowFailureCause> { ["authorization"] = WorkflowFailureCause.ReaderAmbiguous } });
        var actual = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(WorkflowTerminationPreparationStatus.ConfigurationIncomplete, actual.Status);
        Assert.Equal(2, actual.RuleViolations.Count);
        Assert.Equal(WorkflowFailureCause.ReaderAmbiguous, actual.Diagnostic!.Cause);
    }

    [Fact]
    public async Task ResolveAsync_PreparesOrdinaryManualNormalFromServerFacts()
    {
        var harness = CreateHarness(CreateTask());

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.Equal("WF", result.WorkflowAlias);
        Assert.False(result.RequiresRadicacionUpdate);
        Assert.Equal(44, result.Successor!.ActivityId);
        Assert.Equal(18, result.Successor.WorkflowGroupId);
        Assert.Null(result.Successor.WorkflowUserId);
        Assert.Equal(WorkflowTransitionOperation.Normal, result.Operation);
        Assert.Equal(44, result.StateInstruction!.ActivityId);
    }

    [Fact]
    public async Task ResolveAsync_AcceptsPreviewStateIdWithoutTransformation()
    {
        var task = CreateTask() with { StateId = 92731 };
        var harness = CreateHarness(task);
        var command = CreateCommand() with { TokenVersion = 92731 };

        var result = await harness.Resolver.ResolveAsync(command, CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
    }

    [Fact]
    public async Task ResolveAsync_RejectsObsoleteStateIdBeforeConnectorRead()
    {
        var harness = CreateHarness(CreateTask() with { StateId = 92732 }, setupDownstream: false);

        var result = await harness.Resolver.ResolveAsync(
            CreateCommand() with { TokenVersion = 92731 }, CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.ConcurrencyConflict, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_RejectsTaskClosedAfterPreviewBeforeConnectorRead()
    {
        var harness = CreateHarness(CreateTask() with { StateId = 92731 }, setupDownstream: false, taskFound: false);

        var result = await harness.Resolver.ResolveAsync(
            CreateCommand() with { TokenVersion = 92731 }, CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.TaskNotFoundOrInactive, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_SelectsFourthAuthorizedConnectorAndRejectsUnknownConnector()
    {
        var fourth = CreateConnector();
        var connectors = new[]
        {
            fourth with { Id = 4, DestinationActivityId = 41 },
            fourth with { Id = 5, DestinationActivityId = 42 },
            fourth with { Id = 6, DestinationActivityId = 43 },
            fourth
        };
        var harness = CreateHarness(CreateTask(), connector: fourth, resolvedConnectors: connectors);

        var selected = await harness.Resolver.ResolveAsync(CreateCommand(7), CancellationToken.None);
        var unknown = await harness.Resolver.ResolveAsync(CreateCommand(99), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, selected.Status);
        Assert.Equal(44, selected.Successor!.ActivityId);
        Assert.Equal(WorkflowTerminationPreparationStatus.ConnectorUnavailable, unknown.Status);
    }

    [Fact]
    public async Task ResolveAsync_RejectsDifferentPersistentOwnerBeforeConnectorRead()
    {
        var harness = CreateHarness(CreateTask() with { WorkflowUserId = 72 }, setupDownstream: false);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.AccessDenied, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_RemainsFailClosedWhenDaPolicyIsPresentWithoutStatePlan()
    {
        var harness = CreateHarness(CreateTask() with { RadicacionActivityState = 1 });

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.ConfigurationIncomplete, result.Status);
        Assert.Equal(WorkflowFailureCause.RadicacionConfigurationInvalid, result.Diagnostic!.Cause);
    }

    [Theory]
    [InlineData(WorkflowNormalDestinationPolicy.ResponsibleUser, WorkflowVirtualDestinationKind.ResponsibleUser)]
    [InlineData(WorkflowNormalDestinationPolicy.FilingResponsibleUser, WorkflowVirtualDestinationKind.FilingResponsibleUser)]
    public async Task ResolveAsync_UsesTrustedVirtualDestinationAcrossWfAndDa(
        WorkflowNormalDestinationPolicy policy,
        WorkflowVirtualDestinationKind kind)
    {
        var harness = CreateHarness(CreateTask(), virtualPolicy: policy);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.True(result.UsesVirtualDestinationPolicy);
        Assert.Equal(91, result.Successor!.WorkflowUserId);
        Assert.Null(result.Successor.WorkflowGroupId);
        Assert.Equal(55, result.Successor.ActivityId);
        harness.VirtualDestination.Verify(value => value.ResolveAsync(
            kind, 100, 22, "WF", "DA", It.IsAny<CancellationToken>()), Times.Once);
        harness.Destination.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_RejectsVirtualDestinationWhenAnyPersistedRelationIsMissing()
    {
        var harness = CreateHarness(
            CreateTask(),
            virtualPolicy: WorkflowNormalDestinationPolicy.ResponsibleUser,
            virtualResult: new(WorkflowVirtualDestinationStatus.Missing, 0, 0, 0));

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.ManagedDestinationUnavailable, result.Status);
        harness.Requirements.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(WorkflowNormalDestinationPolicy.ResponsibleUser, WorkflowVirtualDestinationKind.ResponsibleUser)]
    [InlineData(WorkflowNormalDestinationPolicy.FilingResponsibleUser, WorkflowVirtualDestinationKind.FilingResponsibleUser)]
    public async Task ResolveAsync_FlowVirtualDestinationCreatesSuccessorWithResponsibleFlowContext(
        WorkflowNormalDestinationPolicy policy,
        WorkflowVirtualDestinationKind kind)
    {
        var connector = CreateFlowConnector();
        var harness = CreateHarness(
            CreateTask() with { FlowId = 20, FlowActivityId = 39, FlowWorkflowUserId = 71 },
            virtualPolicy: policy,
            connector: connector);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.True(result.UsesVirtualDestinationPolicy);
        Assert.Equal(55, result.Successor!.ActivityId);
        Assert.Equal(20, result.Successor.FlowId);
        Assert.Equal(177, result.Successor.FlowActivityId);
        Assert.Equal(91, result.Successor.FlowWorkflowUserId);
        Assert.Equal(91, result.Successor.WorkflowUserId);
        Assert.Null(result.Successor.WorkflowGroupId);
        harness.Requirements.Verify(value => value.EvaluateAsync(
            It.Is<ResolvedTransitionConnector>(c => c.DestinationActivityId == 130 && c.DestinationFlowActivityId == 177),
            It.Is<WorkflowDocumentRequirementContext>(c => c.DestinationActivityId == 130),
            It.IsAny<CancellationToken>()), Times.Once);
        harness.VirtualDestination.Verify(value => value.ResolveAsync(
            kind,
            100, 22, "WF", "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResolveAsync_RejectsFlowWhenPersistedUsersContradict()
    {
        var harness = CreateHarness(
            CreateTask() with { WorkflowUserId = 72, FlowId = 20, FlowActivityId = 39, FlowWorkflowUserId = 71 },
            setupDownstream: false);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.AccessDenied, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_ClassifiesFinalOnlyWhenConnectorTargetsUniqueRouteFinalActivity()
    {
        var harness = CreateHarness(CreateTask(), finalActivityId: 44);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.Equal(WorkflowTransitionOperation.Final, result.Operation);
        Assert.Null(result.Successor);
        Assert.NotNull(result.StateInstruction);
        Assert.Equal(100, result.ConnectorContext.TaskId);
        Assert.Equal(22, result.StateInstruction!.RouteId);
        Assert.Equal(44, result.StateInstruction.ActivityId);
        Assert.Null(result.StateInstruction.WorkflowUserId);
        Assert.Null(result.StateInstruction.WorkflowGroupId);
        Assert.Equal(WorkflowTransitionOperation.Final, result.StateInstruction.Operation);
        harness.Destination.VerifyNoOtherCalls();
        harness.VirtualDestination.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ResolveAsync_PropagatesEffectiveEmailFlagForNormalAndFinal(
        bool final,
        bool emailEnabled)
    {
        var connector = CreateConnector(emailEnabled);
        var harness = CreateHarness(
            CreateTask(),
            connector: connector,
            finalActivityId: final ? connector.DestinationActivityId : 99);

        var result = await harness.Resolver.ResolveAsync(
            CreateCommand(),
            CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.Equal(
            final ? WorkflowTransitionOperation.Final : WorkflowTransitionOperation.Normal,
            result.Operation);
        Assert.Equal(emailEnabled, result.EmailNotificationEnabled);
    }

    [Theory]
    [InlineData(WorkflowFinalActivityResolutionStatus.Missing, WorkflowTerminationPreparationStatus.FinalActivityMissing)]
    [InlineData(WorkflowFinalActivityResolutionStatus.Ambiguous, WorkflowTerminationPreparationStatus.FinalActivityAmbiguous)]
    public async Task ResolveAsync_RejectsMissingOrAmbiguousFinalActivityBeforeDestinationResolution(
        WorkflowFinalActivityResolutionStatus resolutionStatus,
        WorkflowTerminationPreparationStatus expectedStatus)
    {
        var harness = CreateHarness(CreateTask(), finalResolutionStatus: resolutionStatus);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(expectedStatus, result.Status);
        harness.Destination.VerifyNoOtherCalls();
        harness.VirtualDestination.VerifyNoOtherCalls();
        harness.Requirements.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, false, WorkflowTerminationPreparationStatus.Ready)]
    [InlineData(false, true, WorkflowTerminationPreparationStatus.PreviewTokenInvalid)]
    [InlineData(true, false, WorkflowTerminationPreparationStatus.PreviewTokenInvalid)]
    public async Task ResolveAsync_Managed_RecalculatesFingerprintWithoutReadingConnectors(
        bool invalidToken,
        bool changedFingerprint,
        WorkflowTerminationPreparationStatus expectedStatus)
    {
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
        currentUser.Setup(value => value.GetClaimValue("defaulaliaswf")).Returns("WF");
        currentUser.Setup(value => value.GetClaimValue("defaulalias")).Returns("RAD");
        currentUser.Setup(value => value.GetClaimValue("usuarioid")).Returns("71");
        var tasks = new Mock<IWorkflowTerminationPreparationTaskRepository>(MockBehavior.Strict);
        tasks.Setup(value => value.FindActiveAsync(100, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([CreateTask() with { RadicacionActivityState = 1 }]);
        var connectors = new Mock<ITransitionConnectorResolver>(MockBehavior.Strict);
        var activityMetadata = new Mock<IWorkflowActivityMetadataRepository>(MockBehavior.Strict);
        var activityPolicy = new Mock<IWorkflowActivityDestinationPolicyResolver>(MockBehavior.Strict);
        var destination = new Mock<IWorkflowSuccessorDestinationResolver>(MockBehavior.Strict);
        var virtualDestination = new Mock<IWorkflowVirtualDestinationRepository>(MockBehavior.Strict);
        var requirements = new Mock<IWorkflowDocumentRequirementEvaluator>(MockBehavior.Strict);
        var managed = new Mock<IWorkflowManagedDestinationResolver>(MockBehavior.Strict);
        var tokens = new Mock<IManagedDestinationPreviewTokenService>(MockBehavior.Strict);
        var radicacion = new Mock<IWorkflowRadicacionPreparationRepository>(MockBehavior.Strict);
        var now = DateTimeOffset.UtcNow;
        var payload = new ManagedDestinationPreviewTokenPayload(
            1, "1.0", 801, 100, 9, 71, 71, 22, 33, 91, 12, 44, 601, 41,
            new string('A', 64), now, now.AddMinutes(5));
        tokens.Setup(value => value.Validate("protected-preview"))
            .Returns(new ManagedDestinationPreviewTokenValidation(
                invalidToken ? ManagedDestinationPreviewTokenStatus.Invalid : ManagedDestinationPreviewTokenStatus.Valid,
                invalidToken ? null : payload));
        var plan = new ManagedDestinationSuccessorPlan(22, 44, 91, 12);
        var resolution = new WorkflowManagedDestinationResolution
        {
            Status = WorkflowManagedDestinationStatus.Ready,
            RadicacionStateId = 801,
            TaskId = 100,
            TokenVersion = 9,
            ManagementActorId = 71,
            WorkflowActorId = 71,
            RouteId = 22,
            SourceActivityId = 33,
            ResponseId = 601,
            TemplateId = 41,
            InternalResponsibleId = 81,
            DestinationWorkflowUserId = 91,
            DestinationWorkflowGroupId = 12,
            DestinationActivityId = 44,
            ResponseRequiresBinding = true,
            DestinationLabel = "Destino - Gestión",
            PolicyVersion = "1.0",
            Fingerprint = new string(changedFingerprint ? 'B' : 'A', 64),
            SuccessorPlan = plan
        };
        managed.Setup(value => value.ResolveAsync(
                It.Is<WorkflowManagedDestinationRequest>(request =>
                    request.TemplateId == 41 && request.RadicacionStateId == 801),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(resolution);
        radicacion.Setup(value => value.ResolveAsync(
                true, 100, 0, 2, "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowRadicacionPreparationResult(
                WorkflowRadicacionPreparationStatus.Ready,
                new TrustedRadicacionStateTransition(801, 100, 0, 2)));
        var resolver = new WorkflowTerminationPreparationResolver(
            currentUser.Object, tasks.Object, connectors.Object, activityMetadata.Object,
            activityPolicy.Object, destination.Object, virtualDestination.Object, requirements.Object, ManualAuthorization(),
            managed.Object, tokens.Object, radicacion.Object);
        var command = new CompleteWorkflowTaskCommand(
            100, 71, 9, null, "1.0", "protected-preview",
            new WorkflowIdempotencyKey(100, 71, WorkflowTransitionOperation.Normal, "managed-key"),
            new WorkflowPayloadHash(new string('A', 64)));

        var result = await resolver.ResolveAsync(command, CancellationToken.None);

        Assert.Equal(expectedStatus, result.Status);
        if (!invalidToken && !changedFingerprint)
        {
            Assert.Equal(WorkflowTerminationPreparationKind.ManagedDestination, result.Kind);
            Assert.True(result.IsManagedDestinationPreviewValid);
            Assert.True(result.RequiresRadicacionUpdate);
            Assert.Equal(2, result.RadicacionTransition!.TargetState);
            Assert.True(result.RadicacionTransition.BindLegacyResponse);
            Assert.Equal(601, result.RadicacionTransition.ResponseId);
            Assert.Equal(22, result.RadicacionTransition.WorkflowRouteId);
            Assert.Equal(91, result.Successor!.WorkflowUserId);
            Assert.Null(result.Successor.WorkflowGroupId);
            Assert.Equal(0, result.Successor.RadicacionActivityState);
            Assert.Equal(12, result.ManagedDestinationPlan!.WorkflowGroupId);
        }
        connectors.VerifyNoOtherCalls();
        activityMetadata.VerifyNoOtherCalls();
        requirements.VerifyNoOtherCalls();
    }

    private static Harness CreateHarness(
        WorkflowTerminationPreparationTask task,
        bool setupDownstream = true,
        WorkflowNormalDestinationPolicy virtualPolicy = WorkflowNormalDestinationPolicy.Ordinary,
        WorkflowVirtualDestinationResult? virtualResult = null,
        ResolvedTransitionConnector? connector = null,
        IReadOnlyList<ResolvedTransitionConnector>? resolvedConnectors = null,
        int finalActivityId = 99,
        WorkflowFinalActivityResolutionStatus finalResolutionStatus = WorkflowFinalActivityResolutionStatus.Found,
        bool taskFound = true,
        IWorkflowDocumentRequirementEvaluator? evaluatorOverride = null,
        IWorkflowRadicacionManualContextRepository? manualContextRepository = null,
        bool hasRadicacionAlias = true,
        int actorRouteId = 22)
    {
        connector ??= CreateConnector();
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
        currentUser.Setup(value => value.GetClaimValue("defaulaliaswf")).Returns("WF");
        if (virtualPolicy != WorkflowNormalDestinationPolicy.Ordinary || manualContextRepository is not null)
            currentUser.Setup(value => value.GetClaimValue("defaulalias")).Returns(hasRadicacionAlias ? "DA" : null);
        var tasks = new Mock<IWorkflowTerminationPreparationTaskRepository>(MockBehavior.Strict);
        tasks.Setup(value => value.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskFound ? [task] : []);
        var connectors = new Mock<ITransitionConnectorResolver>(MockBehavior.Strict);
        var activityMetadata = new Mock<IWorkflowActivityMetadataRepository>(MockBehavior.Strict);
        var activityPolicy = new Mock<IWorkflowActivityDestinationPolicyResolver>(MockBehavior.Strict);
        var destination = new Mock<IWorkflowSuccessorDestinationResolver>(MockBehavior.Strict);
        var virtualDestination = new Mock<IWorkflowVirtualDestinationRepository>(MockBehavior.Strict);
        var requirements = new Mock<IWorkflowDocumentRequirementEvaluator>(MockBehavior.Strict);
        if (setupDownstream)
        {
            connectors.Setup(value => value.ResolveSelectionAsync(It.IsAny<TransitionResolutionContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new TransitionConnectorSelectionResult(TransitionConnectorSelectionStatus.Success, connector.Source, resolvedConnectors ?? [connector]));
            WorkflowFinalActivityResolution finalResolution = finalResolutionStatus switch
            {
                WorkflowFinalActivityResolutionStatus.Found => new(
                    finalResolutionStatus,
                    new WorkflowActivityMetadata(finalActivityId, 9, "FINAL", "Final", 0, true),
                    1),
                WorkflowFinalActivityResolutionStatus.Missing => new(finalResolutionStatus, null, 0),
                _ => new(finalResolutionStatus, null, 2)
            };
            activityMetadata.Setup(value => value.ResolveFinalByRouteAsync(22, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(finalResolution);
            if (finalResolutionStatus != WorkflowFinalActivityResolutionStatus.Found)
            {
                return new Harness(
                    new WorkflowTerminationPreparationResolver(
                        currentUser.Object, tasks.Object, connectors.Object, activityMetadata.Object,
                        activityPolicy.Object, destination.Object, virtualDestination.Object, evaluatorOverride ?? requirements.Object, ManualAuthorization()),
                    connectors,
                    virtualDestination,
                    destination,
                    requirements);
            }
            activityPolicy.Setup(value => value.ResolveAsync(connector.DestinationActivityId, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ResolvedWorkflowActivityPolicy(
                    new WorkflowActivityMetadata(connector.DestinationActivityId, 2, "NORMAL", virtualPolicy.ToString(), 0, false),
                    virtualPolicy));
            if (virtualPolicy == WorkflowNormalDestinationPolicy.Ordinary)
            {
                destination.Setup(value => value.ResolveOrdinaryAsync(
                        It.IsAny<ResolvedTransitionConnector>(), 22, "WF", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowSuccessorDestinationResult(
                        WorkflowSuccessorDestinationStatus.Ready, null, 18));
            }
            else
            {
                virtualDestination.Setup(value => value.ResolveAsync(
                        It.IsAny<WorkflowVirtualDestinationKind>(), 100, 22, "WF", "DA", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(virtualResult ?? new(
                        WorkflowVirtualDestinationStatus.Ready, 91, 19, 55));
            }
            if (virtualPolicy == WorkflowNormalDestinationPolicy.Ordinary
                || (virtualResult?.IsReady ?? true))
            {
                requirements.Setup(value => value.EvaluateAsync(
                        It.IsAny<ResolvedTransitionConnector>(),
                        It.IsAny<WorkflowDocumentRequirementContext>(),
                        It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowDocumentRequirementEvaluationResult(
                        true, new HashSet<string>(), []));
            }
        }

        return new Harness(
            new WorkflowTerminationPreparationResolver(
                currentUser.Object, tasks.Object, connectors.Object, activityMetadata.Object, activityPolicy.Object,
                destination.Object, virtualDestination.Object, evaluatorOverride ?? requirements.Object, ManualAuthorization(actorRouteId),
                radicacionManualContextRepository: manualContextRepository),
            connectors,
            virtualDestination,
            destination,
            requirements);
    }

    private static WorkflowTerminationPreparationTask CreateTask() => new(
        9, 100, 22, 33, 71, 0, 0, 0, 0, 0, 0, 5);

    private static CompleteWorkflowTaskCommand CreateCommand(int connectorId = 7) => new(
        100, 71, 9, connectorId, null, null,
        new WorkflowIdempotencyKey(100, 71, WorkflowTransitionOperation.Normal, "key"),
        new WorkflowPayloadHash(new string('A', 64)));

    private static IWorkflowPreviewAuthorizationService ManualAuthorization(int routeId = 22)
    {
        var authorization = new Mock<IWorkflowPreviewAuthorizationService>();
        authorization.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(71, 71, 4, routeId, "WF")));
        return authorization.Object;
    }
    private static ResolvedTransitionConnector CreateConnector(
        bool emailNotificationEnabled = false) => new(
        7, 33, 44, null, null, null, null, 0, ConnectorSource.Ruta, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(), new Dictionary<string, string>())
        {
            EmailNotificationEnabled = emailNotificationEnabled
        });

    private static ResolvedTransitionConnector CreateFlowConnector() => new(
        7, 92, 130, 39, 177, null, null, 0, ConnectorSource.Flujo, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(), new Dictionary<string, string>()));

    private sealed record Harness(
        WorkflowTerminationPreparationResolver Resolver,
        Mock<ITransitionConnectorResolver> Connectors,
        Mock<IWorkflowVirtualDestinationRepository> VirtualDestination,
        Mock<IWorkflowSuccessorDestinationResolver> Destination,
        Mock<IWorkflowDocumentRequirementEvaluator> Requirements);
}
