using DocuArchi.Api.Controllers.GestorDocumental.Documentos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.VisualizacionDocumento;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.GestorDocumental.Documentos.VisualizacionDocumento;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class VisualizacionDocumentoControllerTests
    {
        [Fact]
        public async Task Resolve_ShouldReturnBadRequest_WhenAliasClaimIsMissing()
        {
            var claims = new Mock<IClaimValidationService>();
            claims.Setup(x => x.ValidateClaim<string>("defaulalias"))
                .Returns(new ClaimValidationResult<string>
                {
                    Success = false,
                    Response = new AppResponses<string> { success = false, message = "missing alias" }
                });

            var controller = BuildController(claims.Object, Mock.Of<IVisualizacionDocumentoService>());

            var result = await controller.Resolve(Request());

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Resolve_ShouldReturnBadRequest_WhenServiceReturnsValidation()
        {
            var serviceResponse = new AppResponses<VisualizacionDocumentoResponseDto?>
            {
                success = false,
                message = "Resolve visualizacion fallo: archivo fisico no encontrado",
                meta = new AppMeta { Status = "validation" },
                errors = []
            };

            var service = new Mock<IVisualizacionDocumentoService>();
            service.Setup(x => x.ResolveAsync(It.IsAny<VisualizacionDocumentoRequestDto>(), "DA", 169))
                .ReturnsAsync(serviceResponse);

            var controller = BuildController(BuildClaims().Object, service.Object);

            var result = await controller.Resolve(Request());

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<VisualizacionDocumentoResponseDto?>>(badRequest.Value);
            Assert.False(body.success);
            Assert.Equal("validation", body.meta?.Status);
        }

        [Fact]
        public async Task Resolve_ShouldReturnOkAndAbsoluteUrl_WhenServiceReturnsTemporalUrl()
        {
            var service = new Mock<IVisualizacionDocumentoService>();
            service.Setup(x => x.ResolveAsync(It.IsAny<VisualizacionDocumentoRequestDto>(), "DA", 169))
                .ReturnsAsync(new AppResponses<VisualizacionDocumentoResponseDto?>
                {
                    success = true,
                    message = "OK",
                    meta = new AppMeta { Status = "success" },
                    data = new VisualizacionDocumentoResponseDto
                    {
                        IdDocumento = 15416,
                        NombreGabinete = "gab",
                        FileName = "DIG00015416.pdf",
                        ContentType = "application/pdf",
                        Origen = "ORIGINAL",
                        UrlTemporal = "/api/gestor-documental/documentos/visualizacion/download/token",
                        ExpiresAt = DateTime.UtcNow.AddMinutes(15)
                    },
                    errors = []
                });

            var controller = BuildController(BuildClaims().Object, service.Object);

            var result = await controller.Resolve(Request());

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<VisualizacionDocumentoResponseDto?>>(ok.Value);
            Assert.True(body.success);
            Assert.Equal("https://localhost/api/gestor-documental/documentos/visualizacion/download/token", body.data!.UrlTemporalAbsoluta);
        }

        private static VisualizacionDocumentoController BuildController(
            IClaimValidationService claims,
            IVisualizacionDocumentoService service)
        {
            var controller = new VisualizacionDocumentoController(claims, service)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext()
                }
            };

            controller.Request.Scheme = "https";
            controller.Request.Host = new HostString("localhost");
            return controller;
        }

        private static Mock<IClaimValidationService> BuildClaims()
        {
            var claims = new Mock<IClaimValidationService>();
            claims.Setup(x => x.ValidateClaim<string>("defaulalias"))
                .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
            claims.Setup(x => x.ValidateClaim<string>("usuarioid"))
                .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "169" });
            return claims;
        }

        private static VisualizacionDocumentoRequestDto Request()
        {
            return new VisualizacionDocumentoRequestDto
            {
                NombreGabinete = "gab",
                IdDocumento = 15416
            };
        }
    }
}
