using MiApp.DTOs.DTOs.Errors;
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

public sealed class RadicacionPendientesContadorServiceTests
{
    [Fact]
    public async Task SolicitaTotalPendientes_CuandoHayPendientes_RetornaTotal()
    {
        var service = BuildService(out _, out _, out var contadorRepo);
        contadorRepo
            .Setup(r => r.SolicitaTotalPendientes(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "YES",
                data = 7,
                errors = []
            });

        var result = await service.SolicitaTotalPendientes(10, "DA", "req-1");

        Assert.True(result.success);
        Assert.Equal("YES", result.message);
        Assert.Equal(7, result.data.TotalPendientes);
        Assert.Equal("ok", result.meta!.Status);
        Assert.Equal("req-1", result.meta.RequestId);
    }

    [Fact]
    public async Task SolicitaTotalPendientes_CuandoCero_RetornaSuccessSinPendientes()
    {
        var service = BuildService(out _, out _, out var contadorRepo);
        contadorRepo
            .Setup(r => r.SolicitaTotalPendientes(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "Sin pendientes",
                data = 0,
                errors = []
            });

        var result = await service.SolicitaTotalPendientes(10, "DA", "req-2");

        Assert.True(result.success);
        Assert.Equal("Sin pendientes", result.message);
        Assert.Equal(0, result.data.TotalPendientes);
    }

    [Fact]
    public async Task SolicitaTotalPendientes_CuandoRepositorioFalla_RetornaErrorSanitizadoConRequestId()
    {
        var service = BuildService(out _, out _, out var contadorRepo);
        contadorRepo
            .Setup(r => r.SolicitaTotalPendientes(100, 55, "DA"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = false,
                message = "fallo",
                data = 0,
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

        var result = await service.SolicitaTotalPendientes(10, "DA", "req-3");

        Assert.False(result.success);
        Assert.Contains("requestId=req-3", result.message);
        Assert.Equal("ERROR", result.meta!.Status);
        var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
        Assert.Equal("Error sanitizado", error.Message);
        Assert.Equal("RADICACION_CONTADOR_REPOSITORY_ERROR", error.Code);
    }

    [Fact]
    public async Task SolicitaTotalPendientes_CuandoUsuarioRadicadorInvalido_RetornaValidacion()
    {
        var service = BuildService(out var remitRepo, out var plantillaRepo, out var contadorRepo, idUsuarioRadicacion: 0);

        var result = await service.SolicitaTotalPendientes(10, "DA", "req-4");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Field == "usuarioGestion.data.Relacion_Id_Usuario_Radicacion");
        remitRepo.Verify(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"), Times.Once);
        plantillaRepo.Verify(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync(It.IsAny<string>(), MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()), Times.Never);
        contadorRepo.Verify(
            r => r.SolicitaTotalPendientes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaTotalPendientes_CuandoPlantillaDefaultNoExiste_RetornaValidacion()
    {
        var service = BuildService(out _, out var plantillaRepo, out var contadorRepo);
        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = false,
                message = "sin plantilla",
                data = null!,
                errors = []
            });

        var result = await service.SolicitaTotalPendientes(10, "DA", "req-5");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Field == "plantilla");
        contadorRepo.Verify(
            r => r.SolicitaTotalPendientes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    private static RadicacionPendientesContadorService BuildService(
        out Mock<IRemitDestInternoR> remitRepo,
        out Mock<ISystemPlantillaRadicadoR> plantillaRepo,
        out Mock<IRadicacionPendientesContadorRepository> contadorRepo,
        int idUsuarioRadicacion = 55)
    {
        remitRepo = new Mock<IRemitDestInternoR>();
        plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        contadorRepo = new Mock<IRadicacionPendientesContadorRepository>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(idUsuarioRadicacion));
        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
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

        return new RadicacionPendientesContadorService(
            remitRepo.Object,
            plantillaRepo.Object,
            contadorRepo.Object);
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
