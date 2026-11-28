using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

public sealed partial class WorkflowTerminationPolicyGatewayTests
{
    [Fact]
    public async Task ResolveAsync_ContextoInvalido_FallaCerradoSinConsultarPersistencia()
    {
        var fixture = new Fixture();
        var request = fixture.ValidRequest(radicacionStateId: 0);

        var result = await fixture.Gateway.ResolveAsync(request, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, result.ErrorCode);
        fixture.Authorization.VerifyNoOtherCalls();
        fixture.Tasks.VerifyNoOtherCalls();
        fixture.Radicacion.VerifyNoOtherCalls();
        fixture.Managed.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_AutorizacionNoVigente_FallaCerradoAntesDeConsultarTarea()
    {
        var fixture = new Fixture();
        fixture.Authorization
            .Setup(service => service.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Denied));

        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.AccessDenied, result.ErrorCode);
        fixture.Tasks.VerifyNoOtherCalls();
        fixture.Radicacion.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ResolveAsync_SinTareaUnicaActiva_FallaCerrado(int taskCount)
    {
        var fixture = new Fixture();
        fixture.SetupAuthorized();
        var tasks = Enumerable.Range(0, taskCount)
            .Select(_ => fixture.ValidTask())
            .ToArray();
        fixture.Tasks
            .Setup(repository => repository.FindSelectedActiveAsync(501, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(tasks);

        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, result.ErrorCode);
        fixture.Radicacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_TareaDeOtroUsuario_DeniegaAcceso()
    {
        var fixture = new Fixture();
        fixture.SetupAuthorized();
        var task = fixture.ValidTask();
        task.WorkflowUserId = 99;
        task.FlowWorkflowUserId = 99;
        fixture.SetupTasks(task);

        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.AccessDenied, result.ErrorCode);
        fixture.Radicacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_RadicadoNoPerteneceATarea_FallaCerrado()
    {
        var fixture = new Fixture();
        fixture.SetupAuthorized();
        fixture.SetupTasks(fixture.ValidTask());
        fixture.SetupRadicacion(radicacionStateId: 1000);

        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, result.ErrorCode);
        fixture.Managed.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(WorkflowRadicacionPreparationStatus.Missing)]
    [InlineData(WorkflowRadicacionPreparationStatus.Ambiguous)]
    public async Task ResolveAsync_RelacionRadicacionNoUnica_FallaCerrado(
        WorkflowRadicacionPreparationStatus status)
    {
        var fixture = new Fixture();
        fixture.SetupAuthorized();
        fixture.SetupTasks(fixture.ValidTask());
        fixture.Radicacion
            .Setup(repository => repository.ResolveAsync(
                true, 501, 0, 0, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowRadicacionPreparationResult(status, null));

        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, result.ErrorCode);
        fixture.Managed.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_SeleccionConectorValida_DevuelveUriCanonicaSinEscrituras()
    {
        var fixture = new Fixture();
        fixture.SetupReady();

        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal("501", result.TaskId);
        Assert.Equal(900, result.TokenVersion);
        Assert.Equal("/api/workflow/tareas/501/transiciones", result.TransitionsPreviewUri);
        Assert.Null(result.CommandUri);
        fixture.Managed.VerifyNoOtherCalls();
        fixture.Radicacion.Verify(repository => repository.ResolveAsync(
            true, 501, 0, 0, "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResolveAsync_DestinoGestionado_DelegaUnaVezConContextoAutorizado()
    {
        var fixture = new Fixture();
        fixture.SetupReady();
        var request = fixture.ValidRequest(RadicationCompletionMode.WorkflowManagedDestination);
        fixture.Managed
            .Setup(resolver => resolver.ResolveAsync(
                request,
                It.Is<WorkflowPreviewIdentity>(identity => identity.WorkflowUserId == 11),
                It.Is<WorkflowPreviewTaskRow>(task => task.TaskId == 501),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = true,
                TaskId = "501",
                DestinationLabel = "Gestión",
                PreviewToken = "opaque-token",
                CommandUri = "/api/workflow/tareas/501/terminaciones"
            });

        var result = await fixture.Gateway.ResolveAsync(request, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal("opaque-token", result.PreviewToken);
        fixture.Managed.VerifyAll();
    }

    [Fact]
    public async Task ResolveAsync_DestinoGestionadoSinCapacidad_FallaCerrado()
    {
        var fixture = new Fixture(useUnavailableManagedResolver: true);
        fixture.SetupReady();
        var request = fixture.ValidRequest(RadicationCompletionMode.WorkflowManagedDestination);

        var result = await fixture.Gateway.ResolveAsync(request, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, result.ErrorCode);
    }

    [Fact]
    public async Task ResolveAsync_Cancelado_PropagaCancelacionSinConvertirlaEnErrorFuncional()
    {
        var fixture = new Fixture();
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            fixture.Gateway.ResolveAsync(fixture.ValidRequest(), source.Token));
    }

    private sealed class Fixture
    {
        public Fixture(bool useUnavailableManagedResolver = false)
        {
            var managedResolver = useUnavailableManagedResolver
                ? new UnavailableWorkflowManagedDestinationPolicyResolver()
                : Managed.Object;
            Gateway = new WorkflowTerminationPolicyGateway(
                Authorization.Object,
                Tasks.Object,
                Radicacion.Object,
                managedResolver,
                NullLogger<WorkflowTerminationPolicyGateway>.Instance);
        }

        public Mock<IWorkflowPreviewAuthorizationService> Authorization { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowTaskPreviewRepository> Tasks { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowRadicacionPreparationRepository> Radicacion { get; } = new(MockBehavior.Strict);
        public Mock<IWorkflowManagedDestinationPolicyResolver> Managed { get; } = new(MockBehavior.Strict);
        public WorkflowTerminationPolicyGateway Gateway { get; }

        public WorkflowTerminationPolicyRequest ValidRequest(
            RadicationCompletionMode mode = RadicationCompletionMode.WorkflowConnectorSelection,
            long radicacionStateId = 99) => new()
        {
            IdEstadoRadicado = radicacionStateId,
            IdTareaWorkflow = 501,
            IdPlantilla = 100,
            IdTipoDocEntrante = 9,
            IdUsuarioGestion = 7,
            DefaultRadicacionAlias = "DA",
            DefaultWorkflowAlias = "WF",
            RequestId = "request-417",
            Mode = mode
        };

        public WorkflowPreviewTaskRow ValidTask() => new()
        {
            StateId = 900,
            TaskId = 501,
            RouteId = 3,
            ActivityId = 4,
            WorkflowUserId = 11,
            FlowWorkflowUserId = 11
        };

        public void SetupAuthorized()
        {
            Authorization
                .Setup(service => service.ResolveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WorkflowPreviewAuthorizationResult(
                    WorkflowPreviewAuthorizationStatus.Authorized,
                    new WorkflowPreviewIdentity(7, 11, 2, 3, "WF")));
        }

        public void SetupTasks(WorkflowPreviewTaskRow task)
        {
            Tasks
                .Setup(repository => repository.FindSelectedActiveAsync(501, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync([task]);
            Tasks
                .Setup(repository => repository.FindActiveAsync(501, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync([task]);
        }

        public void SetupRadicacion(long radicacionStateId = 99)
        {
            Radicacion
                .Setup(repository => repository.ResolveAsync(
                    true, 501, 0, 0, "DA", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WorkflowRadicacionPreparationResult(
                    WorkflowRadicacionPreparationStatus.Ready,
                    new TrustedRadicacionStateTransition(radicacionStateId, 501, 0, 0)));
        }

        public void SetupReady()
        {
            SetupAuthorized();
            SetupTasks(ValidTask());
            SetupRadicacion();
        }
    }
}
