using DocuArchi.Api.Controllers.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RotuloRadicacionControllerTests
{
    [Fact]
    public async Task ObtenerPdf_CuandoServiceRetornaPdf_RetornaFileConHeaders()
    {
        var claimService = BuildClaimService("DA", "10");
        var service = new Mock<IRotuloRadicacionService>();
        service
            .Setup(s => s.GeneraPdf(99, 10, "DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<RotuloRadicacionPdfResultDto>
            {
                success = true,
                message = "OK",
                data = new RotuloRadicacionPdfResultDto
                {
                    PdfBytes = [(byte)'%', (byte)'P', (byte)'D', (byte)'F'],
                    ContentType = "application/pdf",
                    FileName = "rotulo-2200466700018.pdf",
                    ConsecutivoRadicado = "2200466700018"
                },
                errors = []
            });

        var controller = BuildController(claimService.Object, service.Object);

        var result = await controller.ObtenerPdf(99);

        var file = Assert.IsType<FileContentResult>(result);
        Assert.Equal("application/pdf", file.ContentType);
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());
        Assert.Contains("inline", controller.Response.Headers.ContentDisposition.ToString());
        Assert.Contains("rotulo-2200466700018.pdf", controller.Response.Headers.ContentDisposition.ToString());
    }

    [Fact]
    public async Task ObtenerPdfPorRadicado_CuandoServiceRetornaPdf_RetornaFileConHeaders()
    {
        var claimService = BuildClaimService("DA", "10");
        var service = new Mock<IRotuloRadicacionService>();
        service
            .Setup(s => s.GeneraPdfPorConsecutivo("2600466700021", 10, "DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<RotuloRadicacionPdfResultDto>
            {
                success = true,
                message = "OK",
                data = new RotuloRadicacionPdfResultDto
                {
                    PdfBytes = [(byte)'%', (byte)'P', (byte)'D', (byte)'F'],
                    ContentType = "application/pdf",
                    FileName = "rotulo-2600466700021.pdf",
                    ConsecutivoRadicado = "2600466700021"
                },
                errors = []
            });

        var controller = BuildController(claimService.Object, service.Object);

        var result = await controller.ObtenerPdfPorRadicado("2600466700021");

        var file = Assert.IsType<FileContentResult>(result);
        Assert.Equal("application/pdf", file.ContentType);
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());
        Assert.Contains("inline", controller.Response.Headers.ContentDisposition.ToString());
        Assert.Contains("rotulo-2600466700021.pdf", controller.Response.Headers.ContentDisposition.ToString());
    }

    [Fact]
    public async Task ObtenerPdf_CuandoUsuarioIdNoNumerico_RetornaBadRequest()
    {
        var controller = BuildController(
            BuildClaimService("DA", "abc").Object,
            Mock.Of<IRotuloRadicacionService>());

        var result = await controller.ObtenerPdf(99);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var payload = Assert.IsType<AppResponses<RotuloRadicacionPdfResultDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.Contains("RADICACION_ROTULO_CLAIM_INVALID", payload.message);
    }

    [Fact]
    public async Task ObtenerPdf_CuandoServiceRetornaNotFound_Mapea404()
    {
        var service = new Mock<IRotuloRadicacionService>();
        service
            .Setup(s => s.GeneraPdf(99, 10, "DA", It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<RotuloRadicacionPdfResultDto>
            {
                success = false,
                message = "No existe",
                data = null!,
                errors =
                [
                    new MiApp.DTOs.DTOs.Errors.AppError
                    {
                        Code = "RADICACION_ROTULO_NOT_FOUND",
                        Message = "Error sanitizado",
                        UserMessage = "No fue posible generar el rotulo porque el radicado no existe."
                    }
                ]
            });
        var controller = BuildController(BuildClaimService("DA", "10").Object, service.Object);

        var result = await controller.ObtenerPdf(99);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
    }

    private static RotuloRadicacionController BuildController(
        IClaimValidationService claimValidationService,
        IRotuloRadicacionService service)
    {
        return new RotuloRadicacionController(claimValidationService, service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    private static Mock<IClaimValidationService> BuildClaimService(string alias, string usuarioId)
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias });
        claimService
            .Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = usuarioId });
        return claimService;
    }
}
