using DocuArchi.Api.Controllers.GestorDocumental.ConfiguracionUpload;
using MiApp.DTOs.DTOs.GestorDocumental.ConfiguracionUpload;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.GestorDocumental.ConfiguracionUpload;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitaEstructuraConfiguracionUploadControllerTests
{
    [Fact]
    public async Task Get_CuandoClaimEsInvalido_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                ClaimValue = null,
                Response = new AppResponses<string>
                {
                    success = false,
                    message = "No claim",
                    data = string.Empty,
                    errors = []
                }
            });

        var service = new Mock<IServiceSolicitaEstructuraConfiguracionUpload>();
        var controller = CreateController(claimValidation.Object, service.Object);

        var action = await controller.Get("WF");

        Assert.IsType<BadRequestObjectResult>(action.Result);
        service.Verify(
            s => s.SolicitaEstructuraConfiguracionUploadNameProcesoAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>()),
            Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Get_CuandoNameProcesoInvalido_RetornaBadRequest(string? nameProceso)
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = "db1",
                Response = null
            });

        var service = new Mock<IServiceSolicitaEstructuraConfiguracionUpload>();
        var controller = CreateController(claimValidation.Object, service.Object);

        var action = await controller.Get(nameProceso);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var response = Assert.IsType<AppResponses<List<ConfiguracionUploadResponseDto>>>(badRequest.Value);
        Assert.False(response.success);
        Assert.Equal("validation", response.meta?.Status);
        service.Verify(
            s => s.SolicitaEstructuraConfiguracionUploadNameProcesoAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>()),
            Times.Never);
    }

    [Fact]
    public async Task Get_CuandoServiceError_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = "db1",
                Response = null
            });

        var service = new Mock<IServiceSolicitaEstructuraConfiguracionUpload>();
        service.Setup(s => s.SolicitaEstructuraConfiguracionUploadNameProcesoAsync("WF", "db1", "test-request"))
            .ReturnsAsync(new AppResponses<List<ConfiguracionUploadResponseDto>>
            {
                success = false,
                message = "fail",
                data = [],
                errors = []
            });

        var controller = CreateController(claimValidation.Object, service.Object);

        var action = await controller.Get("WF");

        Assert.IsType<BadRequestObjectResult>(action.Result);
    }

    [Fact]
    public async Task Get_CuandoServiceOk_RetornaOk()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = "db1",
                Response = null
            });

        var service = new Mock<IServiceSolicitaEstructuraConfiguracionUpload>();
        service.Setup(s => s.SolicitaEstructuraConfiguracionUploadNameProcesoAsync("WF", "db1", "test-request"))
            .ReturnsAsync(new AppResponses<List<ConfiguracionUploadResponseDto>>
            {
                success = true,
                message = "YES",
                data = [],
                errors = []
            });

        var controller = CreateController(claimValidation.Object, service.Object);

        var action = await controller.Get("WF");

        Assert.IsType<OkObjectResult>(action.Result);
    }

    [Fact]
    public async Task Get_CuandoFrontendEnviaNameProcesoCorrespoPorQuery_RetornaContratoUsable()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = "DA",
                Response = null
            });

        var expected = new List<ConfiguracionUploadResponseDto>
        {
            new()
            {
                IdConfigUploadGestion = 3,
                ExtensionUpload = ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
                LengUpload = 600000000,
                NameProceso = "CORRESPO",
                EstadoProceso = 1
            }
        };

        var service = new Mock<IServiceSolicitaEstructuraConfiguracionUpload>();
        service.Setup(s => s.SolicitaEstructuraConfiguracionUploadNameProcesoAsync("CORRESPO", "DA", "test-request"))
            .ReturnsAsync(new AppResponses<List<ConfiguracionUploadResponseDto>>
            {
                success = true,
                message = "YES",
                data = expected,
                errors = []
            });

        var controller = CreateController(claimValidation.Object, service.Object);

        var action = await controller.Get("CORRESPO");

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var response = Assert.IsType<AppResponses<List<ConfiguracionUploadResponseDto>>>(ok.Value);
        Assert.True(response.success);
        Assert.Equal("YES", response.message);
        Assert.Single(response.data);
        Assert.Equal(3, response.data[0].IdConfigUploadGestion);
        Assert.Equal("CORRESPO", response.data[0].NameProceso);
        Assert.Equal(".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX", response.data[0].ExtensionUpload);
        Assert.Equal(600000000, response.data[0].LengUpload);
        Assert.Equal(1, response.data[0].EstadoProceso);
    }

    private static SolicitaEstructuraConfiguracionUploadController CreateController(
        IClaimValidationService claimValidationService,
        IServiceSolicitaEstructuraConfiguracionUpload service)
    {
        var controller = new SolicitaEstructuraConfiguracionUploadController(
            claimValidationService,
            service,
            Mock.Of<ILogger<SolicitaEstructuraConfiguracionUploadController>>());

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                TraceIdentifier = "test-request"
            }
        };

        return controller;
    }
}
