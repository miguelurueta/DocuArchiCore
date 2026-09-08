using DocuArchi.Api.Controllers.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionPendientesControllerTests
{
    [Fact]
    public async Task EstadoActivo_CuandoClaimsValidos_RetornaOk()
    {
        var claimService = BuildClaimService("DA", "10", "WF");
        var estadoService = new Mock<IRadicacionPendienteEstadoActivoService>();
        estadoService
            .Setup(s => s.SolicitaEstadoActivo(10, "DA", It.IsAny<string>(), "WF"))
            .ReturnsAsync(new AppResponses<RadicacionPendienteEstadoActivoDto>
            {
                success = true,
                message = "OK",
                data = new RadicacionPendienteEstadoActivoDto
                {
                    TieneActivoEstado0 = true,
                    DestinoPostRegistro = "documentos",
                    TieneTramiteDocumentalActivoEstado0 = true
                },
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            estadoService.Object,
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EstadoActivo();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<RadicacionPendienteEstadoActivoDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.True(payload.data.TieneActivoEstado0);
        Assert.Equal("documentos", payload.data.DestinoPostRegistro);
        estadoService.Verify(s => s.SolicitaEstadoActivo(10, "DA", It.IsAny<string>(), "WF"), Times.Once);
    }

    [Fact]
    public async Task EstadoActivo_CuandoFaltaAlias_RetornaBadRequest()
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

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EstadoActivo();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task EstadoActivo_CuandoUsuarioIdNoNumerico_RetornaErrorControlado()
    {
        var claimService = BuildClaimService("DA", "abc");
        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EstadoActivo();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<RadicacionPendienteEstadoActivoDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.NotNull(payload.meta?.RequestId);
        Assert.Contains("RADICACION_ACTIVO_CLAIM_INVALID", payload.message);
    }

    [Fact]
    public async Task EstadoActivo_CuandoServiceRetornaError_RetornaBadRequest()
    {
        var claimService = BuildClaimService("DA", "10");
        var estadoService = new Mock<IRadicacionPendienteEstadoActivoService>();
        estadoService
            .Setup(s => s.SolicitaEstadoActivo(10, "DA", It.IsAny<string>(), null))
            .ReturnsAsync(new AppResponses<RadicacionPendienteEstadoActivoDto>
            {
                success = false,
                message = "validacion",
                data = null!,
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            estadoService.Object,
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EstadoActivo();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Contador_CuandoClaimsValidos_RetornaOk()
    {
        var claimService = BuildClaimService("DA", "10");
        var contadorService = new Mock<IRadicacionPendientesContadorService>();
        contadorService
            .Setup(s => s.SolicitaTotalPendientes(10, "DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<RadicacionPendientesContadorDto>
            {
                success = true,
                message = "YES",
                data = new RadicacionPendientesContadorDto
                {
                    TotalPendientes = 7
                },
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            contadorService.Object,
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.Contador();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<RadicacionPendientesContadorDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(7, payload.data.TotalPendientes);
    }

    [Fact]
    public async Task Contador_CuandoUsuarioIdNoNumerico_RetornaErrorControlado()
    {
        var claimService = BuildClaimService("DA", "abc");
        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.Contador();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<RadicacionPendientesContadorDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.NotNull(payload.meta?.RequestId);
        Assert.Contains("RADICACION_CONTADOR_CLAIM_INVALID", payload.message);
    }

    [Fact]
    public async Task Contador_CuandoServiceRetornaError_RetornaBadRequest()
    {
        var claimService = BuildClaimService("DA", "10");
        var contadorService = new Mock<IRadicacionPendientesContadorService>();
        contadorService
            .Setup(s => s.SolicitaTotalPendientes(10, "DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<RadicacionPendientesContadorDto>
            {
                success = false,
                message = "validacion",
                data = null!,
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            contadorService.Object,
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.Contador();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task EnviarPendiente_CuandoClaimsValidos_RetornaOk()
    {
        var claimService = BuildClaimService("DA", "10");
        var enviarService = new Mock<IEnviarRadicadoPendienteService>();
        enviarService
            .Setup(s => s.EnviaPendiente(99, 10, "DA", It.IsAny<EnviarRadicadoPendienteRequestDto?>(), It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<EnviarRadicadoPendienteResponseDto>
            {
                success = true,
                message = "OK",
                data = new EnviarRadicadoPendienteResponseDto
                {
                    IdEstadoRadicado = 99,
                    ConsecutivoRadicado = "RAD-99",
                    EstadoAnterior = 0,
                    EstadoActual = 1,
                    DestinoPostRegistro = "resumen",
                    TieneTramiteDocumentalActivoEstado0 = false
                },
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            enviarService.Object,
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EnviarPendiente(99, new EnviarRadicadoPendienteRequestDto { Motivo = "ok" });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<EnviarRadicadoPendienteResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(1, payload.data.EstadoActual);
        Assert.Equal("resumen", payload.data.DestinoPostRegistro);
    }

    [Fact]
    public async Task EnviarPendiente_CuandoUsuarioIdNoNumerico_RetornaErrorControlado()
    {
        var claimService = BuildClaimService("DA", "abc");
        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EnviarPendiente(99, null);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<EnviarRadicadoPendienteResponseDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.Contains("RADICACION_ENVIAR_PENDIENTE_CLAIM_INVALID", payload.message);
        Assert.NotNull(payload.meta?.RequestId);
    }

    [Fact]
    public async Task EnviarPendiente_CuandoServiceRetornaError_RetornaBadRequest()
    {
        var claimService = BuildClaimService("DA", "10");
        var enviarService = new Mock<IEnviarRadicadoPendienteService>();
        enviarService
            .Setup(s => s.EnviaPendiente(99, 10, "DA", It.IsAny<EnviarRadicadoPendienteRequestDto?>(), It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<EnviarRadicadoPendienteResponseDto>
            {
                success = false,
                message = "validacion",
                data = null!,
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            enviarService.Object,
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.EnviarPendiente(99, null);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task TomarPendiente_CuandoClaimsValidos_RetornaOk()
    {
        var claimService = BuildClaimService("DA", "10", "WF");
        var tomarService = new Mock<ITomarRadicadoPendienteService>();
        tomarService
            .Setup(s => s.TomaPendiente(99, 10, "DA", "WF", It.IsAny<TomarRadicadoPendienteRequestDto?>(), It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<TomarRadicadoPendienteResponseDto>
            {
                success = true,
                message = "OK",
                data = new TomarRadicadoPendienteResponseDto
                {
                    IdEstadoRadicado = 99,
                    ConsecutivoRadicado = "RAD-99",
                    IdTareaWorkflow = 123,
                    EstadoAnterior = 1,
                    EstadoActual = 0,
                    DestinoPostRegistro = "documentos",
                    TieneTramiteDocumentalActivoEstado0 = true
                },
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            tomarService.Object);

        var result = await controller.TomarPendiente(99, new TomarRadicadoPendienteRequestDto { IdTareaWorkflow = 123 });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TomarRadicadoPendienteResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(0, payload.data.EstadoActual);
        Assert.Equal("documentos", payload.data.DestinoPostRegistro);
    }

    [Fact]
    public async Task TomarPendiente_CuandoUsuarioIdNoNumerico_RetornaErrorControlado()
    {
        var claimService = BuildClaimService("DA", "abc", "WF");
        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            Mock.Of<ITomarRadicadoPendienteService>());

        var result = await controller.TomarPendiente(99, null);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TomarRadicadoPendienteResponseDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.Contains("RADICACION_TOMAR_PENDIENTE_CLAIM_INVALID", payload.message);
        Assert.NotNull(payload.meta?.RequestId);
    }

    [Fact]
    public async Task TomarPendiente_CuandoServiceRetornaError_RetornaBadRequest()
    {
        var claimService = BuildClaimService("DA", "10", "WF");
        var tomarService = new Mock<ITomarRadicadoPendienteService>();
        tomarService
            .Setup(s => s.TomaPendiente(99, 10, "DA", "WF", It.IsAny<TomarRadicadoPendienteRequestDto?>(), It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<TomarRadicadoPendienteResponseDto>
            {
                success = false,
                message = "validacion",
                data = null!,
                errors = []
            });

        var controller = new RadicacionPendientesController(
            claimService.Object,
            Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),
            Mock.Of<IEnviarRadicadoPendienteService>(),
            tomarService.Object);

        var result = await controller.TomarPendiente(99, null);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    private static Mock<IClaimValidationService> BuildClaimService(string alias, string usuarioId, string? aliasWorkflow = null)
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias });
        claimService
            .Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = usuarioId });
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulaliaswf"))
            .Returns(new ClaimValidationResult<string> { Success = !string.IsNullOrWhiteSpace(aliasWorkflow), ClaimValue = aliasWorkflow });
        return claimService;
    }
}
