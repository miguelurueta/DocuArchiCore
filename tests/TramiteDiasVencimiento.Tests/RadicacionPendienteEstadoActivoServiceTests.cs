using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionPendienteEstadoActivoServiceTests
{
    [Fact]
    public async Task SolicitaEstadoActivo_CuandoHayActivo_RetornaContextoDocumental()
    {
        var service = BuildService(out _, out _, out var estadoRepo);
        estadoRepo
            .Setup(r => r.SolicitaEstadoActivo(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<List<RadicacionPendienteEstadoActivoRow>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new RadicacionPendienteEstadoActivoRow
                    {
                        id_estado_radicado = 123,
                        id_radicado = 456,
                        consecutivo_radicado = "RAD-2026-0001",
                        id_tarea_workflow = 789,
                        estado = 0,
                        remitente = "Juan Perez",
                        system_plantilla_radicado_id_Plantilla = 100,
                        tipo_plantilla_radicado = 1,
                        tramite = "Licencia",
                        id_gabinete = 88,
                        nombre_gabinete = "Radicacion",
                        id_tipo_tramite = 77,
                        nombre_tramite = "Licencia",
                        util_estado_pendiente_rad = 1,
                        total_activos = 1
                    }
                ],
                errors = []
            });

        var result = await service.SolicitaEstadoActivo(10, "DA", "req-1");

        Assert.True(result.success);
        Assert.True(result.data.TieneActivoEstado0);
        Assert.Equal("documentos", result.data.DestinoPostRegistro);
        Assert.Equal(123, result.data.IdEstadoRadicado);
        Assert.Equal("RAD-2026-0001", result.data.ConsecutivoRadicado);
        Assert.Equal(789, result.data.IdTareaWorkflow);
        Assert.True(result.data.TieneTramiteDocumentalActivoEstado0);
        Assert.NotNull(result.data.ContextoDocumental);
        Assert.Equal(88, result.data.ContextoDocumental!.IdGabinete);
        Assert.Equal("ok", result.meta!.Status);
    }

    [Fact]
    public async Task SolicitaEstadoActivo_CuandoNoHayActivo_RetornaSuccessFalseContextoLimpio()
    {
        var service = BuildService(out _, out _, out var estadoRepo);
        estadoRepo
            .Setup(r => r.SolicitaEstadoActivo(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<List<RadicacionPendienteEstadoActivoRow>>
            {
                success = true,
                message = "OK",
                data = [],
                errors = []
            });

        var result = await service.SolicitaEstadoActivo(10, "DA", "req-2");

        Assert.True(result.success);
        Assert.False(result.data.TieneActivoEstado0);
        Assert.Equal("resumen", result.data.DestinoPostRegistro);
        Assert.False(result.data.TieneTramiteDocumentalActivoEstado0);
        Assert.Null(result.data.ContextoDocumental);
    }

    [Fact]
    public async Task SolicitaEstadoActivo_CuandoMultiplesActivos_RetornaWarningFuncional()
    {
        var service = BuildService(out _, out _, out var estadoRepo);
        estadoRepo
            .Setup(r => r.SolicitaEstadoActivo(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<List<RadicacionPendienteEstadoActivoRow>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new RadicacionPendienteEstadoActivoRow
                    {
                        id_estado_radicado = 200,
                        estado = 0,
                        system_plantilla_radicado_id_Plantilla = 100,
                        total_activos = 2
                    }
                ],
                errors = []
            });

        var result = await service.SolicitaEstadoActivo(10, "DA", "req-3");

        Assert.True(result.success);
        Assert.Equal("multiple-active-warning", result.meta!.Status);
        Assert.Equal(200, result.data.IdEstadoRadicado);
    }

    [Fact]
    public async Task SolicitaEstadoActivo_CuandoRepositorioFalla_RetornaErrorSanitizadoConRequestId()
    {
        var service = BuildService(out _, out _, out var estadoRepo);
        estadoRepo
            .Setup(r => r.SolicitaEstadoActivo(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<List<RadicacionPendienteEstadoActivoRow>>
            {
                success = false,
                message = "fallo",
                data = [],
                errors =
                [
                    new AppError
                    {
                        Type = "Exception",
                        Message = "SELECT * FROM secreto password=abc",
                        Field = "sql"
                    }
                ]
            });

        var result = await service.SolicitaEstadoActivo(10, "DA", "req-4");

        Assert.False(result.success);
        Assert.Contains("requestId=req-4", result.message);
        Assert.Equal("ERROR", result.meta!.Status);
        var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
        Assert.Equal("Error sanitizado", error.Message);
        Assert.Equal("RADICACION_ACTIVO_REPOSITORY_ERROR", error.Code);
        Assert.NotNull(error.UserMessage);
    }

    [Fact]
    public async Task SolicitaEstadoActivo_CuandoUsuarioRadicadorInvalido_RetornaValidacion()
    {
        var service = BuildService(out var remitRepo, out var plantillaRepo, out var estadoRepo, idUsuarioRadicacion: 0);

        var result = await service.SolicitaEstadoActivo(10, "DA", "req-5");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Field == "usuarioGestion.data.Relacion_Id_Usuario_Radicacion");
        remitRepo.Verify(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"), Times.Once);
        plantillaRepo.Verify(r => r.SolicitaEstructuraPlantillaRadicacionDefault(It.IsAny<string>()), Times.Never);
        estadoRepo.Verify(
            r => r.SolicitaEstadoActivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    private static RadicacionPendienteEstadoActivoService BuildService(
        out Mock<IRemitDestInternoR> remitRepo,
        out Mock<ISystemPlantillaRadicadoR> plantillaRepo,
        out Mock<IRadicacionPendienteEstadoActivoRepository> estadoRepo,
        int idUsuarioRadicacion = 55)
    {
        remitRepo = new Mock<IRemitDestInternoR>();
        plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        estadoRepo = new Mock<IRadicacionPendienteEstadoActivoRepository>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(idUsuarioRadicacion));
        plantillaRepo
            .Setup(r => r.SolicitaEstructuraPlantillaRadicacionDefault("DA"))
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

        return new RadicacionPendienteEstadoActivoService(
            remitRepo.Object,
            plantillaRepo.Object,
            estadoRepo.Object);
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
