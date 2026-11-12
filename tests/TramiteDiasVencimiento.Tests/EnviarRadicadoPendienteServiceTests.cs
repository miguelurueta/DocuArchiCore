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

public sealed class EnviarRadicadoPendienteServiceTests
{
    [Fact]
    public async Task EnviaPendiente_CuandoEstadoCeroActualizaUno_RetornaSuccess()
    {
        var service = BuildService(out _, out _, out var repository);
        repository
            .Setup(r => r.EnviaPendiente(99, 100, 55, "DA"))
            .ReturnsAsync(new AppResponses<int> { success = true, message = "OK", data = 1, errors = [] });

        var result = await service.EnviaPendiente(99, 10, "DA", new EnviarRadicadoPendienteRequestDto(), "req-1");

        Assert.True(result.success);
        Assert.Equal(99, result.data.IdEstadoRadicado);
        Assert.Equal(0, result.data.EstadoAnterior);
        Assert.Equal(1, result.data.EstadoActual);
        Assert.False(result.data.TieneTramiteDocumentalActivoEstado0);
        Assert.Equal("resumen", result.data.DestinoPostRegistro);
        Assert.Equal("req-1", result.meta!.RequestId);
    }

    [Fact]
    public async Task EnviaPendiente_CuandoRegistroYaPendiente_RetornaErrorFuncionalSinUpdate()
    {
        var service = BuildService(out _, out _, out var repository, estado: 1);

        var result = await service.EnviaPendiente(99, 10, "DA", null, "req-2");

        Assert.False(result.success);
        Assert.Contains("RADICACION_ENVIAR_PENDIENTE_ALREADY_PENDING", result.message);
        repository.Verify(r => r.EnviaPendiente(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EnviaPendiente_CuandoEstadoDistintoDeCeroOUno_RetornaErrorFuncionalSinUpdate()
    {
        var service = BuildService(out _, out _, out var repository, estado: 3);

        var result = await service.EnviaPendiente(99, 10, "DA", null, "req-3");

        Assert.False(result.success);
        Assert.Contains("RADICACION_ENVIAR_PENDIENTE_INVALID_STATE", result.message);
        repository.Verify(r => r.EnviaPendiente(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EnviaPendiente_CuandoEsDeOtroUsuario_RetornaForbiddenSinUpdate()
    {
        var service = BuildService(out _, out _, out var repository, idUsuarioRegistro: 77);

        var result = await service.EnviaPendiente(99, 10, "DA", null, "req-4");

        Assert.False(result.success);
        Assert.Contains("RADICACION_ENVIAR_PENDIENTE_FORBIDDEN", result.message);
        repository.Verify(r => r.EnviaPendiente(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EnviaPendiente_CuandoRepositorioActualizaCero_RetornaErrorConcurrencia()
    {
        var service = BuildService(out _, out _, out var repository);
        repository
            .Setup(r => r.EnviaPendiente(99, 100, 55, "DA"))
            .ReturnsAsync(new AppResponses<int> { success = true, message = "Sin filas actualizadas", data = 0, errors = [] });

        var result = await service.EnviaPendiente(99, 10, "DA", null, "req-5");

        Assert.False(result.success);
        Assert.Contains("RADICACION_ENVIAR_PENDIENTE_CONCURRENCY", result.message);
        Assert.Equal("ERROR", result.meta!.Status);
    }

    [Fact]
    public async Task EnviaPendiente_CuandoRepositorioFalla_SanitizaError()
    {
        var service = BuildService(out _, out _, out var repository);
        repository
            .Setup(r => r.EnviaPendiente(99, 100, 55, "DA"))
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
                        Code = "RAW",
                        Message = "UPDATE tabla SET password='x'",
                        UserMessage = "No fue posible actualizar"
                    }
                ]
            });

        var result = await service.EnviaPendiente(99, 10, "DA", null, "req-6");

        Assert.False(result.success);
        var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
        Assert.Equal("Error sanitizado", error.Message);
        Assert.Equal("req-6", result.meta!.RequestId);
    }

    private static EnviarRadicadoPendienteService BuildService(
        out Mock<IRemitDestInternoR> remitRepo,
        out Mock<ISystemPlantillaRadicadoR> plantillaRepo,
        out Mock<IEnviarRadicadoPendienteRepository> repository,
        int estado = 0,
        int idUsuarioRegistro = 55)
    {
        remitRepo = new Mock<IRemitDestInternoR>();
        plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        repository = new Mock<IEnviarRadicadoPendienteRepository>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));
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
        repository
            .Setup(r => r.SolicitaRegistro(99, "DA"))
            .ReturnsAsync(new AppResponses<EnviarRadicadoPendienteRegistroRow>
            {
                success = true,
                message = "OK",
                data = new EnviarRadicadoPendienteRegistroRow
                {
                    IdEstadoRadicado = 99,
                    ConsecutivoRadicado = "RAD-99",
                    Estado = estado,
                    IdUsuarioRadicador = idUsuarioRegistro,
                    IdPlantilla = 100
                },
                errors = []
            });

        return new EnviarRadicadoPendienteService(
            remitRepo.Object,
            plantillaRepo.Object,
            repository.Object);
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
