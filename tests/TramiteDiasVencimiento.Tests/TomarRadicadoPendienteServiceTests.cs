using MiApp.Repository.Repositorio.DataAccess;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class TomarRadicadoPendienteServiceTests
{
    [Fact]
    public async Task TomaPendiente_ConTareaExistente_CambiaEstadoUnoACero()
    {
        var service = BuildService(out _, out _, out var repository, out var workflow);
        workflow
            .Setup(w => w.ObtieneOTomaTareaWorkflow(
                It.IsAny<TomarRadicadoPendienteRegistroRow>(),
                10,
                "DA",
                "WF",
                It.IsAny<TomarRadicadoPendienteRequestDto?>(),
                "req-1"))
            .ReturnsAsync(new AppResponses<long> { success = true, message = "OK", data = 123, errors = [] });
        repository
            .Setup(r => r.TomaPendiente(99, 100, 55, 123, "DA"))
            .ReturnsAsync(new AppResponses<int> { success = true, message = "OK", data = 1, errors = [] });

        var result = await service.TomaPendiente(
            99,
            10,
            "DA",
            "WF",
            new TomarRadicadoPendienteRequestDto { IdTareaWorkflow = 123 },
            "req-1");

        Assert.True(result.success);
        Assert.Equal(1, result.data.EstadoAnterior);
        Assert.Equal(0, result.data.EstadoActual);
        Assert.Equal(123, result.data.IdTareaWorkflow);
        Assert.Equal("documentos", result.data.DestinoPostRegistro);
        Assert.True(result.data.TieneTramiteDocumentalActivoEstado0);
        Assert.Equal("req-1", result.data.MetadataOperativa.RequestId);
        Assert.Equal(37, result.data.ContextoDocumental!.IdTipoTramite);
        Assert.Equal("RADICACION ENTRANTE", result.data.ContextoDocumental.TipoPlantillaTramite);
    }

    [Fact]
    public async Task TomaPendiente_SinTareaWorkflow_CreaWorkflowAntesDeActualizar()
    {
        var service = BuildService(out _, out _, out var repository, out var workflow, idTareaWorkflow: 0);
        workflow
            .Setup(w => w.ObtieneOTomaTareaWorkflow(
                It.IsAny<TomarRadicadoPendienteRegistroRow>(),
                10,
                "DA",
                "WF",
                null,
                "req-2"))
            .ReturnsAsync(new AppResponses<long> { success = true, message = "OK", data = 999, errors = [] });
        repository
            .Setup(r => r.TomaPendiente(99, 100, 55, 999, "DA"))
            .ReturnsAsync(new AppResponses<int> { success = true, message = "OK", data = 1, errors = [] });

        var result = await service.TomaPendiente(99, 10, "DA", "WF", null, "req-2");

        Assert.True(result.success);
        Assert.Equal(999, result.data.IdTareaWorkflow);
        Assert.True(result.data.MetadataOperativa.WorkflowFueCreado);
        workflow.VerifyAll();
        repository.Verify(r => r.TomaPendiente(99, 100, 55, 999, "DA"), Times.Once);
    }

    [Fact]
    public async Task TomaPendiente_CuandoYaTieneActivoEstadoCero_BloqueaSinWorkflowNiUpdate()
    {
        var service = BuildService(out _, out _, out var repository, out var workflow);
        repository
            .Setup(r => r.SolicitaActivoExistente(100, 55, 99, "DA"))
            .ReturnsAsync(new AppResponses<TomarRadicadoPendienteActivoRow?>
            {
                success = true,
                message = "OK",
                data = new TomarRadicadoPendienteActivoRow { IdEstadoRadicado = 88 },
                errors = []
            });

        var result = await service.TomaPendiente(99, 10, "DA", "WF", null, "req-3");

        Assert.False(result.success);
        Assert.Contains("RADICACION_TOMAR_PENDIENTE_ACTIVE_EXISTS", result.message);
        workflow.Verify(w => w.ObtieneOTomaTareaWorkflow(
            It.IsAny<TomarRadicadoPendienteRegistroRow>(),
            It.IsAny<int>(),
            It.IsAny<string>(),
            It.IsAny<string?>(),
            It.IsAny<TomarRadicadoPendienteRequestDto?>(),
            It.IsAny<string>()), Times.Never);
        repository.Verify(r => r.TomaPendiente(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task TomaPendiente_CuandoEstadoNoEsUno_RetornaErrorSinUpdate()
    {
        var service = BuildService(out _, out _, out var repository, out _, estado: 0);

        var result = await service.TomaPendiente(99, 10, "DA", "WF", null, "req-4");

        Assert.False(result.success);
        Assert.Contains("RADICACION_TOMAR_PENDIENTE_ALREADY_ACTIVE", result.message);
        repository.Verify(r => r.TomaPendiente(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task TomaPendiente_CuandoWorkflowFalla_NoActualizaEstado()
    {
        var service = BuildService(out _, out _, out var repository, out var workflow, idTareaWorkflow: 0);
        workflow
            .Setup(w => w.ObtieneOTomaTareaWorkflow(
                It.IsAny<TomarRadicadoPendienteRegistroRow>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<TomarRadicadoPendienteRequestDto?>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<long>
            {
                success = false,
                message = "workflow fail",
                data = 0,
                errors =
                [
                    new AppError
                    {
                        Code = "RADICACION_TOMAR_PENDIENTE_WORKFLOW_ERROR",
                        Message = "workflow fail",
                        UserMessage = "workflow fail"
                    }
                ]
            });

        var result = await service.TomaPendiente(99, 10, "DA", "WF", null, "req-5");

        Assert.False(result.success);
        Assert.Contains("RADICACION_TOMAR_PENDIENTE_WORKFLOW_ERROR", result.message);
        repository.Verify(r => r.TomaPendiente(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task TomaPendiente_CuandoUpdateNoAfectaUnaFila_RetornaConcurrencia()
    {
        var service = BuildService(out _, out _, out var repository, out var workflow);
        workflow
            .Setup(w => w.ObtieneOTomaTareaWorkflow(
                It.IsAny<TomarRadicadoPendienteRegistroRow>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<TomarRadicadoPendienteRequestDto?>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<long> { success = true, message = "OK", data = 123, errors = [] });
        repository
            .Setup(r => r.TomaPendiente(99, 100, 55, 123, "DA"))
            .ReturnsAsync(new AppResponses<int> { success = true, message = "Sin filas actualizadas", data = 0, errors = [] });

        var result = await service.TomaPendiente(99, 10, "DA", "WF", null, "req-6");

        Assert.False(result.success);
        Assert.Contains("RADICACION_TOMAR_PENDIENTE_CONCURRENCY", result.message);
        Assert.Equal("ERROR", result.meta!.Status);
    }

    private static TomarRadicadoPendienteService BuildService(
        out Mock<IRemitDestInternoR> remitRepo,
        out Mock<ISystemPlantillaRadicadoR> plantillaRepo,
        out Mock<ITomarRadicadoPendienteRepository> repository,
        out Mock<ITomarRadicadoPendienteWorkflowProvisioner> workflow,
        int estado = 1,
        int idUsuarioRegistro = 55,
        long idTareaWorkflow = 123, int module = 2,
        Microsoft.Extensions.Logging.ILogger<TomarRadicadoPendienteService>? logger = null)
    {
        remitRepo = new Mock<IRemitDestInternoR>();
        plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        repository = new Mock<ITomarRadicadoPendienteRepository>();
        workflow = new Mock<ITomarRadicadoPendienteWorkflowProvisioner>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));
        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = new SystemPlantillaRadicado
                {
                    id_Plantilla = 100,
                    Nombre_Plantilla_Radicado = "Default",
                    Tipo_Plantilla = "GEN"
                },
                errors = []
            });
        repository
            .Setup(r => r.SolicitaRegistro(99, "DA"))
            .ReturnsAsync(new AppResponses<TomarRadicadoPendienteRegistroRow>
            {
                success = true,
                message = "OK",
                data = new TomarRadicadoPendienteRegistroRow
                {
                    UtilTipoModuloEnvio = module,
                    IdEstadoRadicado = 99,
                    IdRadicado = 77,
                    ConsecutivoRadicado = "RAD-99",
                    Estado = estado,
                    IdUsuarioRadicador = idUsuarioRegistro,
                    IdPlantilla = 100,
                    IdTareaWorkflow = idTareaWorkflow,
                    IdGabinete = 7,
                    NombreGabinete = "GAB",
                    IdTipoTramite = 3,
                    IdTipoDocEntrante = 37,
                    TipoPlantillaRadicado = 1,
                    NombreTramite = "Tramite",
                    UtilEstadoPendienteRad = 1
                },
                errors = []
            });
        repository
            .Setup(r => r.SolicitaActivoExistente(100, 55, 99, "DA"))
            .ReturnsAsync(new AppResponses<TomarRadicadoPendienteActivoRow?>
            {
                success = true,
                message = "OK",
                data = null,
                errors = []
            });

        return new TomarRadicadoPendienteService(
            remitRepo.Object,
            plantillaRepo.Object,
            repository.Object,
            workflow.Object, logger);
    }

    private static AppResponses<RemitDestInterno> BuildUsuarioGestionResponse(int idUsuarioRadicacion) =>
        new()
        {
            success = true,
            message = "YES",
            data = new RemitDestInterno
            {
                Id_Remit_Dest_Int = 10,
                Relacion_Id_Usuario_Radicacion = idUsuarioRadicacion,
                Relacion_Workflow = 22,
                Nombre_Remitente = string.Empty,
                Cargo_Remite = string.Empty,
                Login_Usuario = string.Empty,
                Pasw_Usuario = string.Empty,
                Correo_Electronico = string.Empty,
                Telefono_Usuario = string.Empty,
                Firma_Usuario = [],
                Pasw_Encript = string.Empty,
                Relacion_Workflow_Login = string.Empty,
                Relacion_Da_Login = string.Empty,
                Relacion_Login_Radicacion = string.Empty,
                Identificacion = string.Empty,
                Direccion = string.Empty,
                Relacion_Workflow_Login_Extend = string.Empty
            },
            errors = []
        };
}
