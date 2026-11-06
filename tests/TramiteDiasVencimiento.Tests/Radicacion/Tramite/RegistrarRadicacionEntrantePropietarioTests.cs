using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.Models.Models.Workflow.Grupo;
using MiApp.Models.Models.Workflow.Usuario;
using MiApp.Models.Models.Workflow.Flujo;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    private static RegistrarRadicacionEntranteResponseDto RespuestaAltaPrueba() => new()
    {
        ConsecutivoRadicado = "RAD-TEST-1",
        ReturnRegistraRadicacion = new() { ConsecutivoRadicado = "RAD-TEST-1", IdRadicado = 77, IdEstadoRadicado = 444 }
    };

    private static Fixture PrepararFixtureWorkflow()
    {
        var fx = BuildFixture(RespuestaAltaPrueba());
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = BuildTipoDocEntrante(utilTipoModuloEnvio: 2) });
        fx.ValidaPreRegistroWorkflowService.Setup(r => r.ValidaPreRegistroWorkflowAsync(It.IsAny<RegistrarRadicacionEntranteRequestDto>(), "DA", It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<ValidaPreRegistroWorkflowResultDto>
            { success = true, data = new() { NombreRuta = "RUTA-1", RutaWorkflow = BuildRutaWorkflow(), Relaciones = [] }, errors = [] });
        fx.GruposWorkflowRepository.Setup(r => r.ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<GruposWorkflow> { Success = true, Data = BuildGrupoWorkflow(18) });
        fx.RemitRepo.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(33, "DA"))
            .ReturnsAsync(new AppResponses<RemitDestInterno> { success = true, data = BuildRemitDestInterno(66, 902) });
        return fx;
    }

    private static RegistrarRadicacionEntranteService CrearServicioConContexto(Fixture fx,
        ICurrentUserService? usuario = null, ILogger<RegistrarRadicacionEntranteService>? logger = null,
        IHttpContextAccessor? accessor = null) => new(
            fx.RelojOperativo ?? new MiApp.Services.Service.DateHelper.DateHelper(), fx.DetalleRepo.Object, fx.RemitRepo.Object, fx.PlantillaRepo.Object, fx.RepositorioConDiagnostico ?? fx.RegistrarRepo.Object,
            fx.ConfiguracionPlantillaService.Object, fx.ParametrosService.Object, fx.TipoDocEntranteRepo.Object,
            fx.ValidaCamposRadicacionService.Object, fx.ValidaPreRegistroWorkflowService.Object,
            fx.SolicitaDatosActividadInicioFlujoRepository.Object, fx.ConfirmacionVinculoConDiagnostico ?? fx.RaRadEstadosModuloRadicacionRepository.Object,
            usuario ?? fx.CurrentUserService.Object, fx.SolicitaEstructuraRutaWorkflowService.Object,
            fx.SolicitaExistenciaRadicadoRutaWorkflowService.Object, fx.RegistroTareaWorkflowRepository.Object,
            fx.UsuarioWorkflowRepository.Object, fx.GruposWorkflowRepository.Object, logger: logger,
            identidadWorkflowRepository: fx.IdentityRepo.Object, httpContextAccessor: accessor, expedienteRepository: fx.RepositorioExpediente);

    private static void ComprobarSinEscrituras(Fixture fx)
    {
        Assert.DoesNotContain(fx.RegistrarRepo.Invocations, x => x.Method.Name == "RegistrarRadicacionEntranteAsync");
        Assert.Empty(fx.RegistroTareaWorkflowRepository.Invocations);
        Assert.Empty(fx.RaRadEstadosModuloRadicacionRepository.Invocations);
    }

    [Theory]
    [InlineData(10, 33, 901, 7, 18)]
    [InlineData(10, 10, 901, 7, 18)]
    [InlineData(10, 34, 901, 7, 18)]
    [InlineData(20, 33, 905, 8, 28)]
    public async Task PropietarioInicial_FuentesDiferencialesConservanActorYDestinatario(
        int actorGestion, int destinatario, int actorWorkflow, int grupoActor, int actividadActor)
    {
        var fx = PrepararFixtureWorkflow();
        var actor = BuildRemitDestInterno(55, actorWorkflow);
        actor.Id_Remit_Dest_Int = actorGestion;
        var cuenta = BuildUsuarioWorkflow(actorWorkflow, grupoActor);
        cuenta.Relacion_Gestion = actorGestion;
        var grupo = BuildGrupoWorkflow(actividadActor);
        grupo.Id_Grupo = grupoActor;
        fx.RemitRepo.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(actorGestion, "DA"))
            .ReturnsAsync(new AppResponses<RemitDestInterno> { success = true, data = actor });
        fx.IdentityRepo.Setup(r => r.FindByManagementUserAsync(actorGestion, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewIdentityRow { WorkflowUserId = actorWorkflow, WorkflowGroupId = grupoActor, WorkflowRouteId = 1 } });
        fx.UsuarioWorkflowRepository.Setup(r => r.SolicitaEstructuraIdUsuarioWorkflowId(actorWorkflow, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<UsuarioWorkflow> { Success = true, Data = cuenta });
        fx.GruposWorkflowRepository.Setup(r => r.ConsultarGrupoConActividadEnRutaHabilitadaAsync(grupoActor, 1, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<GruposWorkflow> { Success = true, Data = grupo });
        fx.ParametrosService.Setup(r => r.SolicitaParametrosRadicados(destinatario, 302, 55, "DA"))
            .ReturnsAsync(new AppResponses<ParametrosRadicadosDto> { success = true, data = BuildParametros() });
        fx.RegistrarRepo.Setup(r => r.RegistrarRadicacionEntranteAsync(
            It.IsAny<RegistrarRadicacionEntranteRequestDto>(), 55, actorGestion, "DA", It.IsAny<string>(), 1, "RADICACION",
            It.IsAny<SystemPlantillaRadicado>(), It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>(), It.IsAny<ParametrosRadicadosDto>(), It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<RegistrarRadicacionEntranteResponseDto> { success = true, data = RespuestaAltaPrueba() });
        var request = BuildRequest();
        request.Destinatario.id_Remit_Dest_Int = destinatario;

        var resultado = await fx.Service.RegistrarRadicacionEntranteAsync(request, actorGestion, "DA", "127.0.0.1", 1);

        Assert.True(resultado.success);
        var alta = Assert.Single(fx.RegistrarRepo.Invocations);
        Assert.Equal(destinatario, Assert.IsType<RegistrarRadicacionEntranteRequestDto>(alta.Arguments[0]).Destinatario.id_Remit_Dest_Int);
        Assert.Equal(55, alta.Arguments[1]);
        Assert.Equal(actorGestion, alta.Arguments[2]);
        var tarea = Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations);
        Assert.Equal(1, tarea.Arguments[0]);
        Assert.Equal("RUTA-1", tarea.Arguments[1]);
        Assert.Equal(actividadActor, tarea.Arguments[4]);
        Assert.Equal(actorWorkflow, tarea.Arguments[5]);
        Assert.Equal(0, tarea.Arguments[8]);
        Assert.Equal(1, tarea.Arguments[9]);
        Assert.Equal(0, tarea.Arguments[11]);
        Assert.Equal(destinatario, request.Destinatario.id_Remit_Dest_Int);
        if (actorGestion != destinatario)
            fx.RemitRepo.Verify(r => r.SolicitaEstructuraIdUsuarioGestion(destinatario, "DA"), Times.Never);
    }

    [Theory]
    [InlineData("sin-relacion", "ACTOR_SIN_RELACION")]
    [InlineData("sin-identidad", "IDENTIDAD_AUSENTE")]
    [InlineData("ambigua", "IDENTIDAD_AMBIGUA")]
    [InlineData("cruzada-directa", "RELACION_CRUZADA")]
    [InlineData("cruzada-inversa", "RELACION_CRUZADA")]
    [InlineData("bloqueada", "CUENTA_NO_HABILITADA")]
    [InlineData("vencida", "CUENTA_NO_HABILITADA")]
    [InlineData("ruta-distinta", "RUTA_INCOMPATIBLE")]
    [InlineData("grupo-ausente", "GRUPO_ACTIVIDAD_INVALIDOS")]
    [InlineData("grupo-cruzado", "GRUPO_ACTIVIDAD_INVALIDOS")]
    [InlineData("grupo-bloqueado", "GRUPO_ACTIVIDAD_INVALIDOS")]
    [InlineData("actividad-ausente", "GRUPO_ACTIVIDAD_INVALIDOS")]
    public async Task PropietarioInicial_RechazaConfiguracionAntesDeEscribir(string caso, string motivo)
    {
        var fx = PrepararFixtureWorkflow();
        var actor = BuildRemitDestInterno(55, caso == "sin-relacion" ? 0 : caso == "cruzada-directa" ? 902 : 901);
        fx.RemitRepo.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(new AppResponses<RemitDestInterno> { success = true, data = actor });
        var identidad = new WorkflowPreviewIdentityRow { WorkflowUserId = 901, WorkflowGroupId = 7, WorkflowRouteId = caso == "ruta-distinta" ? 2 : 1 };
        fx.IdentityRepo.Setup(r => r.FindByManagementUserAsync(10, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(caso == "sin-identidad" ? [] : caso == "ambigua" ? [identidad, identidad] : [identidad]);
        var cuenta = BuildUsuarioWorkflow(901, 7);
        cuenta.Relacion_Gestion = caso == "cruzada-inversa" ? 20 : 10;
        cuenta.ESTADO_USUARIO = caso == "bloqueada" ? 0 : 1;
        cuenta.fecha_limite_acceso = caso == "vencida" ? DateTime.Now.AddDays(-1) : DateTime.Now.AddDays(1);
        cuenta.Grupos_Workflow_Rutas_Workflow_id_Ruta = identidad.WorkflowRouteId;
        fx.UsuarioWorkflowRepository.Setup(r => r.SolicitaEstructuraIdUsuarioWorkflowId(901, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<UsuarioWorkflow> { Success = true, Data = cuenta });
        var grupo = BuildGrupoWorkflow(caso == "actividad-ausente" ? 0 : 18);
        grupo.Id_Grupo = caso == "grupo-cruzado" ? 9 : 7;
        grupo.Estado_Grupo = caso == "grupo-bloqueado" ? 0 : 1;
        fx.GruposWorkflowRepository.Setup(r => r.ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<GruposWorkflow> { Success = true, Data = caso == "grupo-ausente" ? null : grupo });

        var resultado = await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);

        Assert.False(resultado.success);
        Assert.Equal("RADICACION_PROPIETARIO_INICIAL_" + motivo, Assert.IsType<AppError>(Assert.Single(resultado.errors!)).Code);
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    public async Task PropietarioInicial_CuentaVigenteHastaHoyONullPermiteAlta(int dias)
    {
        var fx = PrepararFixtureWorkflow();
        var cuenta = BuildUsuarioWorkflow(901, 7);
        cuenta.fecha_limite_acceso = dias == -1 ? null : DateTime.Now.Date.AddDays(dias);
        fx.UsuarioWorkflowRepository.Setup(r => r.SolicitaEstructuraIdUsuarioWorkflowId(901, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<UsuarioWorkflow> { Success = true, Data = cuenta });
        Assert.True((await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1)).success);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(901, true)]
    [InlineData(902, false)]
    public async Task PropietarioInicial_ConservaUsuarioEspecificoORechazaIncompatibilidad(int usuarioFlujo, bool permitido)
    {
        var fx = PrepararFixtureWorkflow();
        var inicio = BuildActividadInicioFlujo();
        inicio.IdUsuarioWorkflowFlujoTrabajo = usuarioFlujo;
        fx.SolicitaDatosActividadInicioFlujoRepository.Setup(r => r.SolicitaDatosActividadInicioFlujoAsync(99, "WF"))
            .ReturnsAsync(new AppResponses<SolicitaDatosActividadInicioFlujo> { success = true, data = inicio });
        var request = BuildRequest();
        request.RE_flujo_trabajo = new() { id_tipo_flujo_workflow = 99 };
        var resultado = await fx.Service.RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.Equal(permitido, resultado.success);
        Assert.Equal(usuarioFlujo, inicio.IdUsuarioWorkflowFlujoTrabajo);
        if (permitido)
        {
            var tarea = Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations);
            Assert.Equal(901, tarea.Arguments[5]);
            Assert.Equal(99, tarea.Arguments[6]);
            Assert.Equal(inicio.IdRegistroActividadFlujoTrabajo, tarea.Arguments[7]);
            Assert.NotEqual(inicio.IdActividadFlujoTrabajo, tarea.Arguments[7]);
            Assert.Equal(usuarioFlujo, tarea.Arguments[8]);
            Assert.Equal(1, tarea.Arguments[9]);
            Assert.Equal(0, tarea.Arguments[11]);
        }
        else ComprobarSinEscrituras(fx);
    }

    [Fact]
    public async Task PropietarioInicial_ModalidadTresNoExigeIdentidadNiGrupoNuevos()
    {
        var fx = BuildFixture(RespuestaAltaPrueba());
        fx.RemitRepo.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(new AppResponses<RemitDestInterno> { success = true, data = BuildRemitDestInterno(55, 0) });
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = BuildTipoDocEntrante(utilTipoModuloEnvio: 3) });
        Assert.True((await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1)).success);
        Assert.Empty(fx.IdentityRepo.Invocations);
        Assert.Empty(fx.UsuarioWorkflowRepository.Invocations);
        Assert.Empty(fx.GruposWorkflowRepository.Invocations);
    }

    [Theory]
    [InlineData(10, false, true)]
    [InlineData(33, false, false)]
    [InlineData(50, false, false)]
    [InlineData(10, true, false)]
    public async Task PropietarioInicial_AutorizaMismaIdentidadYRechazaDestinatarioTerceroOInconsistencia(
        int consumidorGestion, bool propietarioInconsistente, bool permitido)
    {
        var fx = PrepararFixtureWorkflow();
        Assert.True((await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1)).success);
        var creada = Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations);
        var usuario = new Mock<ICurrentUserService>();
        usuario.SetupGet(x => x.UsuarioIdInt).Returns(consumidorGestion);
        usuario.Setup(x => x.GetClaimValue("defaulaliaswf")).Returns("WF");
        if (consumidorGestion != 10)
            fx.IdentityRepo.Setup(x => x.FindByManagementUserAsync(consumidorGestion, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new[] { new WorkflowPreviewIdentityRow { WorkflowUserId = consumidorGestion == 33 ? 902 : 903, WorkflowGroupId = 17, WorkflowRouteId = 1 } });
        var autorizacion = new WorkflowPreviewAuthorizationService(usuario.Object, fx.IdentityRepo.Object);
        var tareas = new Mock<IWorkflowTaskPreviewRepository>();
        tareas.Setup(x => x.FindSelectedActiveAsync(321, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewTaskRow { StateId = 1, TaskId = 321,
                RouteId = (int)creada.Arguments[0], ActivityId = (int)creada.Arguments[4],
                WorkflowUserId = (int)creada.Arguments[5], FlowWorkflowUserId = propietarioInconsistente ? 902 : (int)creada.Arguments[8] } });
        var radicacion = new Mock<IWorkflowRadicacionPreparationRepository>();
        radicacion.Setup(x => x.ResolveAsync(true, 321, 0, 0, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowRadicacionPreparationResult(WorkflowRadicacionPreparationStatus.Ready,
                new TrustedRadicacionStateTransition(444, 321, 0, 0)));
        var gateway = new WorkflowTerminationPolicyGateway(autorizacion, tareas.Object, radicacion.Object,
            Mock.Of<IWorkflowManagedDestinationPolicyResolver>(), NullLogger<WorkflowTerminationPolicyGateway>.Instance);
        var resultado = await gateway.ResolveAsync(new WorkflowTerminationPolicyRequest { IdEstadoRadicado = 444,
            IdTareaWorkflow = 321, IdPlantilla = 100, IdTipoDocEntrante = 302, IdUsuarioGestion = consumidorGestion,
            DefaultRadicacionAlias = "DA", DefaultWorkflowAlias = "WF", RequestId = "scrum485-authorization",
            Mode = RadicationCompletionMode.WorkflowConnectorSelection }, CancellationToken.None);
        Assert.Equal(permitido, resultado.Success);
        if (!permitido)
        {
            Assert.Equal(RadicationCompletionPolicyErrorCatalog.AccessDenied, resultado.ErrorCode);
            Assert.Empty(radicacion.Invocations);
        }
    }

    [Fact]
    public async Task PropietarioInicial_QueryDelServidorYModalidadBackendPrevalecenSobreHintDelBody()
    {
        var fx = PrepararFixtureWorkflow();
        var request = BuildRequest();
        request.tipoModuloRadicacion = 3;
        Assert.True((await fx.Service.RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1)).success);
        Assert.Equal(901, Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations).Arguments[5]);
        var canonico = Assert.IsType<RegistrarRadicacionEntranteRequestDto>(Assert.Single(fx.RegistrarRepo.Invocations).Arguments[0]);
        Assert.Equal(1, canonico.tipoModuloRadicacion);
        Assert.Equal(3, request.tipoModuloRadicacion);
    }

    [Fact]
    public async Task PropietarioInicial_AliasWorkflowAusenteFallaAntesDeEscribir()
    {
        var fx = PrepararFixtureWorkflow();
        fx.CurrentUserService.Setup(x => x.GetClaimValue("defaulaliaswf")).Returns((string?)null);
        Assert.False((await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1)).success);
        ComprobarSinEscrituras(fx);
        Assert.Empty(fx.IdentityRepo.Invocations);
    }
}
