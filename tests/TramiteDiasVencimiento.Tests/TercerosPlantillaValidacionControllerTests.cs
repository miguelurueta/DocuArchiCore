using DocuArchi.Api.Controllers.Radicacion.PlantillaRadicado;
using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaValidacionControllerTests
{
    [Fact]
    public async Task ObtenerFormulario_CuandoClaimFalta_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                ClaimValue = null,
                Response = new AppResponses<string> { success = false, message = "sin alias", data = string.Empty }
            });

        var controller = CrearController(claim, new Mock<ITercerosPlantillaValidacionService>());

        var result = await controller.ObtenerFormulario(new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task ObtenerFormulario_CuandoServiceOk_RetornaOk()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var service = new Mock<ITercerosPlantillaValidacionService>();
        service.Setup(x => x.ObtenerFormularioAsync(
                It.IsAny<TerceroFormularioRequestDto>(),
                "DA",
                It.IsAny<string>(),
                null))
            .ReturnsAsync(new AppResponses<TerceroFormularioResponseDto>
            {
                success = true,
                message = "YES",
                data = new TerceroFormularioResponseDto
                {
                    IdScript = 794,
                    NombrePlantillaValidacion = "destinatario_externo",
                    CampoPrimaryKey = "id_Dest_Ext"
                },
                errors = Array.Empty<object>()
            });

        var controller = CrearController(claim, service);

        var result = await controller.ObtenerFormulario(new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TerceroFormularioResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(794, payload.data.IdScript);
    }

    private static TercerosPlantillaValidacionController CrearController(
        Mock<IClaimValidationService> claim,
        Mock<ITercerosPlantillaValidacionService> service)
    {
        var controller = new TercerosPlantillaValidacionController(
            claim.Object,
            service.Object,
            NullLogger<TercerosPlantillaValidacionController>.Instance);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                TraceIdentifier = "req-controller-332"
            }
        };

        return controller;
    }
}
