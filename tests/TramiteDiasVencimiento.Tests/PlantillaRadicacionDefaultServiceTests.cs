using DocuArchi.Api.Controllers.Radicacion.PlantillaRadicado;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.PlatillaRadicado;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Services.Service.GestorDocumental.Usuario;
using MiApp.Services.Service.Radicacion.PlantillaRadicado;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class PlantillaRadicacionDefaultServiceTests
{
    [Fact]
    public async Task SolicitarPlantillaDefaultAsync_CuandoExiste_MapeaSoloCamposPublicos()
    {
        var repository = new Mock<ISystemPlantillaRadicadoR>();
        repository
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = BuildPlantilla(),
                errors = []
            });

        var service = new PlantillaRadicacionDefaultService(repository.Object);
        var result = await service.SolicitarPlantillaDefaultAsync("DA", "req-1");

        Assert.True(result.success);
        Assert.Equal("YES", result.message);
        Assert.NotNull(result.data);
        Assert.Equal(67, result.data.IdPlantillaRadicado);
        Assert.Equal("Plantilla Radicacion", result.data.NombrePlantilla);
        Assert.Equal("EXTERNA", result.data.TipoPlantilla);
        Assert.Equal("OK", result.meta?.Status);
        Assert.Equal("req-1", result.meta?.RequestId);
    }

    [Fact]
    public async Task SolicitarPlantillaDefaultAsync_CuandoNoExiste_RetornaErrorFuncional()
    {
        var repository = new Mock<ISystemPlantillaRadicadoR>();
        repository
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = false,
                message = "not found",
                data = null,
                errors = []
            });

        var service = new PlantillaRadicacionDefaultService(repository.Object);
        var result = await service.SolicitarPlantillaDefaultAsync("DA", "req-2");

        Assert.False(result.success);
        Assert.Null(result.data);
        Assert.Equal(PlantillaRadicacionDefaultService.NotFoundCode, result.meta?.Status);
        var error = Assert.Single(result.errors ?? []);
        Assert.Equal(PlantillaRadicacionDefaultService.NotFoundCode, Assert.IsType<AppError>(error).Code);
    }

    [Fact]
    public async Task SolicitarPlantillaDefaultAsync_CuandoAliasVacio_NoConsultaRepository()
    {
        var repository = new Mock<ISystemPlantillaRadicadoR>();
        var service = new PlantillaRadicacionDefaultService(repository.Object);

        var result = await service.SolicitarPlantillaDefaultAsync("", "req-3");

        Assert.False(result.success);
        Assert.Equal(PlantillaRadicacionDefaultService.ClaimRequiredCode, result.meta?.Status);
        repository.Verify(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync(It.IsAny<string>(), MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()), Times.Never);
    }

    [Fact]
    public async Task SolicitarPlantillaDefaultAsync_CuandoRepositoryLanza_SanitizaError()
    {
        var repository = new Mock<ISystemPlantillaRadicadoR>();
        repository
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ThrowsAsync(new InvalidOperationException("server=secret; password=123"));

        var service = new PlantillaRadicacionDefaultService(repository.Object);
        var result = await service.SolicitarPlantillaDefaultAsync("DA", "req-4");

        Assert.False(result.success);
        Assert.Equal(PlantillaRadicacionDefaultService.UnexpectedCode, result.meta?.Status);
        Assert.DoesNotContain("password=123", result.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Controller_CuandoClaimOk_DelegaAlService()
    {
        var claimService = BuildClaimService("DA");
        var defaultService = new Mock<IPlantillaRadicacionDefaultService>();
        defaultService
            .Setup(s => s.SolicitarPlantillaDefaultAsync("DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<PlantillaRadicacionDefaultDto>
            {
                success = true,
                message = "YES",
                data = new PlantillaRadicacionDefaultDto
                {
                    IdPlantillaRadicado = 67,
                    NombrePlantilla = "Plantilla Radicacion",
                    TipoPlantilla = "EXTERNA"
                },
                errors = []
            });

        var controller = BuildController(claimService.Object, defaultService.Object);

        var actionResult = await controller.SolicitaPlantillaDefaultRadicacion();

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AppResponses<PlantillaRadicacionDefaultDto>>(ok.Value);
        Assert.True(response.success);
        Assert.Equal(67, response.data?.IdPlantillaRadicado);
        defaultService.Verify(s => s.SolicitarPlantillaDefaultAsync("DA", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Controller_CuandoFaltaClaim_RetornaBadRequest()
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                ClaimValue = null,
                Response = new AppResponses<string> { success = false, message = "sin alias", data = string.Empty }
            });

        var defaultService = new Mock<IPlantillaRadicacionDefaultService>();
        var controller = BuildController(claimService.Object, defaultService.Object);

        var actionResult = await controller.SolicitaPlantillaDefaultRadicacion();

        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AppResponses<string>>(badRequest.Value);
        Assert.False(response.success);
        defaultService.Verify(s => s.SolicitarPlantillaDefaultAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Controller_CuandoServiceRetornaErrorFuncional_RetornaBadRequest()
    {
        var claimService = BuildClaimService("DA");
        var defaultService = new Mock<IPlantillaRadicacionDefaultService>();
        defaultService
            .Setup(s => s.SolicitarPlantillaDefaultAsync("DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<PlantillaRadicacionDefaultDto>
            {
                success = false,
                message = "Plantilla default no encontrada.",
                data = null,
                meta = new AppMeta { Status = PlantillaRadicacionDefaultService.NotFoundCode, RequestId = "req-5" },
                errors = []
            });

        var controller = BuildController(claimService.Object, defaultService.Object);

        var actionResult = await controller.SolicitaPlantillaDefaultRadicacion();

        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AppResponses<PlantillaRadicacionDefaultDto>>(badRequest.Value);
        Assert.False(response.success);
        Assert.Equal(PlantillaRadicacionDefaultService.NotFoundCode, response.meta?.Status);
    }

    [Fact]
    public void AddRadicacionCore_RegistraPlantillaRadicacionDefaultService()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Mock.Of<ISystemPlantillaRadicadoR>());
        services.AddRadicacionCore(new ConfigurationBuilder().Build());

        using var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IPlantillaRadicacionDefaultService>();

        Assert.IsType<PlantillaRadicacionDefaultService>(service);
    }

    private static Mock<IClaimValidationService> BuildClaimService(string alias)
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias });
        return claimService;
    }

    private static PlantillaRadicacionController BuildController(
        IClaimValidationService claimValidationService,
        IPlantillaRadicacionDefaultService defaultService)
    {
        var controller = new PlantillaRadicacionController(
            Mock.Of<ICurrentUserService>(),
            Mock.Of<IPlantillaRadicacionL>(),
            claimValidationService,
            Mock.Of<MiApp.Repository.Repositorio.Radicador.PlantillaValidacion.IPlantillaValidacionR>(),
            Mock.Of<IPlantillaValidacionL>(),
            Mock.Of<IUsuarioCaracterizacionService>(),
            Mock.Of<IAutoCompleteDestinatarioRestriccionService>(),
            Mock.Of<ICamposDinamicosPlantillaService>(),
            Mock.Of<ISolicitaAutoCompleteTokenRadicadoService>(),
            Mock.Of<ISolicitaAutoCompleteTokenExpedienteRadicadoService>(),
            Mock.Of<IAsignacionCamposValidacionDinamicaService>(),
            defaultService);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                TraceIdentifier = "req-controller"
            }
        };

        return controller;
    }

    private static SystemPlantillaRadicado BuildPlantilla()
    {
        return new SystemPlantillaRadicado
        {
            id_Plantilla = 67,
            Nombre_Plantilla_Radicado = "Plantilla Radicacion",
            Tipo_Plantilla = "EXTERNA",
            Fecha_Creacion = DateTime.UtcNow,
            Estado_Plantilla = 1,
            Consecutivo_Rad = 1,
            Consecutivo_CodBarra = 1,
            util_activo_plantilla_flujo = 1,
            Util_activo_plantilla_default_rad_interno = 0,
            util_evalua_periodo_general = 0,
            utill_evalua_periodo_pqr = 0,
            util_evalua_periodo_interno = 0,
            util_evalua_festivo = 0,
            util_tipo_modulo_envio = 0,
            util_consecutivo_general = 0,
            util_default_simple = 0,
            util_estado_pendiente_rad = 0,
            utilIncuyeConsecutivoArea = 0,
            utilConseTipoRad = 0,
            util_default_radicado = 1
        };
    }
}
