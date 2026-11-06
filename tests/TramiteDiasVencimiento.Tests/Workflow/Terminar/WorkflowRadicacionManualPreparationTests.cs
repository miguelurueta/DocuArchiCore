using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar.Errors;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed partial class WorkflowTerminationPreparationResolverTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scrum487_RutaDelActorIncompatibleSoloRechazaEnvioInicialDA(bool inicialDA)
    {
        var repository = CrearRepositorioManual(inicialDA ? [CrearVinculoManual()] : [], [9]);
        var actual = await CreateHarness(CreateTask(), manualContextRepository: repository.Object, actorRouteId: 99)
            .Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(inicialDA ? WorkflowTerminationPreparationStatus.ConfigurationIncomplete
            : WorkflowTerminationPreparationStatus.Ready, actual.Status);
        Assert.Null(actual.RadicacionTransition);
        if (inicialDA) Assert.Equal(WorkflowFailureCause.RadicacionConfigurationInvalid, actual.Diagnostic!.Cause);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(0, true)]
    public async Task Scrum487_CambioEntreVinculoBasicoYAutorizacionNoPreparaEnvio(int nuevoEstado, bool otraFila)
    {
        var vinculo = CrearVinculoManual();
        var repository = CrearRepositorioManual([vinculo], [9]);
        repository.Setup(x => x.ConsultarVinculosRadicacionAsync(100, 71, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([vinculo with { Estado = nuevoEstado, IdEstadoRadicado = otraFila ? 802 : 801 }]);
        var actual = await CreateHarness(CreateTask() with { RadicacionActivityState = 1 },
            manualContextRepository: repository.Object).Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(WorkflowTerminationPreparationStatus.ConcurrencyConflict, actual.Status);
        Assert.Equal(WorkflowFailureCause.RadicacionContextChanged, actual.Diagnostic!.Cause);
        Assert.Null(actual.RadicacionTransition);
        Assert.Null(actual.StateInstruction);
    }

    [Theory]
    [InlineData(false, false, 0)]
    [InlineData(false, false, 1)]
    [InlineData(false, true, 0)]
    [InlineData(false, true, 1)]
    [InlineData(true, false, 0)]
    [InlineData(true, false, 1)]
    [InlineData(true, true, 0)]
    [InlineData(true, true, 1)]
    public async Task Scrum487_InicialRutaOFlujoNormalOFinalPreparaDA(bool flujo, bool final, int marcador)
    {
        var task = CreateTask() with { RadicacionActivityState = marcador,
            FlowId = flujo ? 39 : 0, FlowActivityId = flujo ? 177 : 0 };
        var connector = flujo ? CreateFlowConnector() : CreateConnector();
        var repository = CrearRepositorioManual([CrearVinculoManual()], [task.StateId]);
        var harness = CreateHarness(task, connector: connector,
            finalActivityId: final ? connector.DestinationActivityId : 99, manualContextRepository: repository.Object);

        var actual = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, actual.Status);
        Assert.Equal(WorkflowTerminationPreparationKind.ManualConnector, actual.Kind);
        Assert.Equal(final ? WorkflowTransitionOperation.Final : WorkflowTransitionOperation.Normal, actual.Operation);
        Assert.True(actual.RequiresRadicacionUpdate);
        Assert.Equal("DA", actual.RadicacionAlias);
        var transicion = actual.RadicacionTransition!;
        Assert.Equal(801, transicion.RadicacionStateId);
        Assert.Equal(task.TaskId, transicion.WorkflowTaskId);
        Assert.Equal(0, transicion.ExpectedState);
        Assert.Equal(2, transicion.TargetState);
        Assert.False(transicion.BindLegacyResponse);
        Assert.Equal(task.StateId, transicion.ContextoInicialManual!.IdEstadoWorkflowInicial);
        Assert.Equal(71, transicion.ContextoInicialManual.IdUsuarioGestion);
        Assert.Equal(CrearVinculoManual(), transicion.ContextoInicialManual.Vinculo);
        Assert.Equal(0, actual.StateInstruction!.RadicacionActivityState);
        Assert.Equal(connector.DestinationActivityId, actual.StateInstruction.ActivityId);
        if (final)
        {
            Assert.Null(actual.Successor);
            Assert.Null(actual.StateInstruction.WorkflowUserId);
            Assert.Equal(0, actual.StateInstruction.FlowId);
        }
        else Assert.Equal(task.FlowId, actual.Successor!.FlowId);
        repository.Verify(x => x.ConsultarVinculosRadicacionAsync(100, 71, "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("pendiente", WorkflowFailureCause.RadicacionPending)]
    [InlineData("enviado-inicial", WorkflowFailureCause.RadicacionInitialContextInvalid)]
    [InlineData("duplicado", WorkflowFailureCause.RadicacionLinkAmbiguous)]
    [InlineData("sin-vinculo", WorkflowFailureCause.RadicacionLinkMissing)]
    [InlineData("otro-radicador", WorkflowFailureCause.RadicacionOwnerMismatch)]
    [InlineData("relacion-inversa", WorkflowFailureCause.RadicacionOwnerMismatch)]
    [InlineData("sin-permiso", WorkflowFailureCause.RadicacionOwnerMismatch)]
    [InlineData("plantilla-cruzada", WorkflowFailureCause.RadicacionConfigurationInvalid)]
    [InlineData("plantilla-ausente", WorkflowFailureCause.RadicacionConfigurationInvalid)]
    [InlineData("tipo-inhabilitado", WorkflowFailureCause.RadicacionConfigurationInvalid)]
    [InlineData("ruta-cruzada", WorkflowFailureCause.RadicacionConfigurationInvalid)]
    [InlineData("modulo3", WorkflowFailureCause.RadicacionConfigurationInvalid)]
    [InlineData("gestionado", WorkflowFailureCause.RadicacionConfigurationInvalid)]
    [InlineData("historial-ambiguo", WorkflowFailureCause.RadicacionInitialContextInvalid)]
    [InlineData("historial-ausente", WorkflowFailureCause.RadicacionInitialContextInvalid)]
    public async Task Scrum487_ContextoInvalidoRechazaConMotivoSinPlan(string escenario, WorkflowFailureCause causa)
    {
        var vinculo = escenario switch
        {
            "pendiente" => CrearVinculoManual() with { Estado = 1 },
            "enviado-inicial" => CrearVinculoManual() with { Estado = 2 },
            "otro-radicador" => CrearVinculoManual() with { IdRadicadorDelActor = 28 },
            "relacion-inversa" => CrearVinculoManual() with { IdGestionDelRadicador = 72 },
            "sin-permiso" => CrearVinculoManual() with { PermisoRadicar = 0 },
            "plantilla-cruzada" => CrearVinculoManual() with { IdPlantillaDelTipo = 8 },
            "plantilla-ausente" => CrearVinculoManual() with { IdPlantillaExistente = 0 },
            "tipo-inhabilitado" => CrearVinculoManual() with { TipoDocumentoHabilitado = 0 },
            "ruta-cruzada" => CrearVinculoManual() with { RutaConfigurada = 98 },
            "modulo3" => CrearVinculoManual() with { ModuloEnvio = 3 },
            "gestionado" => CrearVinculoManual() with { RequiereRespuesta = 1 },
            _ => CrearVinculoManual()
        };
        IReadOnlyList<ContextoRadicacionManual> filas = escenario == "duplicado" ? [vinculo, vinculo with { IdEstadoRadicado = 802 }]
            : escenario == "sin-vinculo" ? [] : [vinculo];
        IReadOnlyList<long> estados = escenario == "historial-ausente" ? [] : escenario == "historial-ambiguo" ? [8, 9] : [9];
        var repository = CrearRepositorioManual(filas, estados);
        var harness = CreateHarness(CreateTask() with { RadicacionActivityState = 1 }, manualContextRepository: repository.Object);

        var actual = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(causa == WorkflowFailureCause.RadicacionOwnerMismatch ? WorkflowTerminationPreparationStatus.AccessDenied
            : WorkflowTerminationPreparationStatus.ConfigurationIncomplete, actual.Status);
        Assert.Equal(causa, actual.Diagnostic!.Cause);
        Assert.Null(actual.RadicacionTransition);
        Assert.Null(actual.StateInstruction);
        Assert.False(actual.RequiresRadicacionUpdate);
        Assert.StartsWith("WORKFLOW_RADICACION_", (string)WorkflowTerminationDiagnostics.ToMetadata(actual.Diagnostic)["TechnicalCode"]!);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scrum487_WorkflowPuroOActividadPosteriorNoActualizaDA(bool posterior)
    {
        var repository = CrearRepositorioManual(posterior ? [CrearVinculoManual() with { Estado = 2, IdRadicadorDelActor = 0 } ] : [], [7, 8]);
        var harness = CreateHarness(CreateTask(), manualContextRepository: repository.Object);
        var actual = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, actual.Status);
        Assert.False(actual.RequiresRadicacionUpdate);
        Assert.Null(actual.RadicacionAlias);
        Assert.Null(actual.RadicacionTransition);
        repository.Verify(x => x.ConsultarVinculosRadicacionAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        if (!posterior) repository.Verify(x => x.ConsultarPrimerosEstadosWorkflowAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(0, WorkflowTerminationPreparationStatus.Ready)]
    [InlineData(1, WorkflowTerminationPreparationStatus.ConfigurationIncomplete)]
    public async Task Scrum487_SinAliasDAPreservaWorkflowPeroNoAutorizaMarcador(int marcador, WorkflowTerminationPreparationStatus estado)
    {
        var repository = new Mock<IWorkflowRadicacionManualContextRepository>(MockBehavior.Strict);
        var harness = CreateHarness(CreateTask() with { RadicacionActivityState = marcador },
            manualContextRepository: repository.Object, hasRadicacionAlias: false);
        var actual = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(estado, actual.Status);
        Assert.Null(actual.RadicacionTransition);
        repository.VerifyNoOtherCalls();
    }

    internal static IWorkflowTerminationPreparationResolver CrearPreparacionConFalloRadicacion(WorkflowFailureCause causa)
    {
        var filas = causa == WorkflowFailureCause.RadicacionLinkMissing ? Array.Empty<ContextoRadicacionManual>()
            : new[] { CrearVinculoManual() with { Estado = causa == WorkflowFailureCause.RadicacionPending ? 1 : 0,
                IdRadicadorDelActor = causa == WorkflowFailureCause.RadicacionOwnerMismatch ? 0 : 27 } };
        var repository = CrearRepositorioManual(filas, [9]);
        return CreateHarness(CreateTask() with { RadicacionActivityState = 1 }, manualContextRepository: repository.Object).Resolver;
    }

    internal static ContextoRadicacionManual CrearVinculoManual() => new()
    {
        IdEstadoRadicado = 801, IdTareaWorkflow = 100, Estado = 0, IdRadicador = 27,
        IdPlantilla = 5, IdTipoDocumento = 6, IdPlantillaDelTipo = 5, ModuloEnvio = 2,
        RequiereRespuesta = 0, TipoDocumentoHabilitado = 1, TipoTramite = 1,
        IdPlantillaExistente = 5, IdRadicadorDelActor = 27, IdGestionDelRadicador = 71,
        PermisoRadicar = 1, RutaConfigurada = 22
    };

    private static Mock<IWorkflowRadicacionManualContextRepository> CrearRepositorioManual(
        IReadOnlyList<ContextoRadicacionManual> filas, IReadOnlyList<long> estados)
    {
        var repository = new Mock<IWorkflowRadicacionManualContextRepository>(MockBehavior.Strict);
        repository.Setup(x => x.ConsultarVinculosBasicosRadicacionAsync(100, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(filas);
        repository.Setup(x => x.ConsultarVinculosRadicacionAsync(100, 71, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(filas);
        repository.Setup(x => x.ConsultarPrimerosEstadosWorkflowAsync(100, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(estados);
        return repository;
    }
}
