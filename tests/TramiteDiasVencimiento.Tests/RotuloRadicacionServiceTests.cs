using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RotuloRadicacionServiceTests
{
    [Fact]
    public async Task GeneraPdf_CuandoDatosValidos_RetornaPdfConNombreConsecutivo()
    {
        var service = BuildService(out _, out var repository, out var generator);
        repository
            .Setup(r => r.SolicitaDatosRotulo(99, 55, "DA"))
            .ReturnsAsync(new AppResponses<RotuloRadicacionData>
            {
                success = true,
                message = "OK",
                data = new RotuloRadicacionData
                {
                    IdEstadoRadicado = 99,
                    IdPlantilla = 67,
                    ConsecutivoRadicado = "2200466700018",
                    NombrePlantillaRadicado = "RAD_GESTION",
                    Campos = []
                },
                errors = []
            });
        generator
            .Setup(g => g.Generate(It.IsAny<RotuloRadicacionData>()))
            .Returns([(byte)'%', (byte)'P', (byte)'D', (byte)'F', 1, 2, 3]);

        var result = await service.GeneraPdf(99, 10, "DA", "req-1");

        Assert.True(result.success);
        Assert.Equal("application/pdf", result.data.ContentType);
        Assert.Equal("rotulo-2200466700018.pdf", result.data.FileName);
        Assert.Equal("req-1", result.meta!.RequestId);
    }

    [Fact]
    public async Task GeneraPdf_CuandoUsuarioRadicadorNoExiste_NoConsultaRepositorio()
    {
        var service = BuildService(out var remitRepository, out var repository, out _);
        remitRepository
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(new AppResponses<RemitDestInterno>
            {
                success = true,
                message = "OK",
                data = BuildUsuarioGestion(0),
                errors = []
            });

        var result = await service.GeneraPdf(99, 10, "DA", "req-2");

        Assert.False(result.success);
        Assert.Contains("RADICACION_ROTULO_USER_CONTEXT", result.message);
        repository.Verify(
            r => r.SolicitaDatosRotulo(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task GeneraPdf_CuandoGeneratorNoProducePdf_RetornaErrorFuncional()
    {
        var service = BuildService(out _, out var repository, out var generator);
        repository
            .Setup(r => r.SolicitaDatosRotulo(99, 55, "DA"))
            .ReturnsAsync(new AppResponses<RotuloRadicacionData>
            {
                success = true,
                message = "OK",
                data = new RotuloRadicacionData
                {
                    IdEstadoRadicado = 99,
                    IdPlantilla = 67,
                    ConsecutivoRadicado = "RAD-99",
                    NombrePlantillaRadicado = "RAD_GESTION",
                    Campos = []
                },
                errors = []
            });
        generator
            .Setup(g => g.Generate(It.IsAny<RotuloRadicacionData>()))
            .Returns([1, 2, 3]);

        var result = await service.GeneraPdf(99, 10, "DA", "req-3");

        Assert.False(result.success);
        Assert.Contains("RADICACION_ROTULO_PDF_INVALID", result.message);
    }

    private static RotuloRadicacionService BuildService(
        out Mock<IRemitDestInternoR> remitRepository,
        out Mock<IRotuloRadicacionRepository> repository,
        out Mock<IRotuloRadicacionPdfGenerator> generator)
    {
        remitRepository = new Mock<IRemitDestInternoR>();
        repository = new Mock<IRotuloRadicacionRepository>();
        generator = new Mock<IRotuloRadicacionPdfGenerator>();

        remitRepository
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(new AppResponses<RemitDestInterno>
            {
                success = true,
                message = "OK",
                data = BuildUsuarioGestion(55),
                errors = []
            });

        return new RotuloRadicacionService(
            remitRepository.Object,
            repository.Object,
            generator.Object);
    }

    private static RemitDestInterno BuildUsuarioGestion(int idUsuarioRadicacion) => new()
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
    };
}
