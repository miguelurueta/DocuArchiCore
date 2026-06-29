using DocuArchi.Api.Controllers.GestorDocumental.TipologiasDocumentales;
using MiApp.DTOs.DTOs.Common;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitaListaTipologiasDocumentalesControllerTests
{
    [Fact]
    public async Task Get_CuandoClaimAliasEsInvalido_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = false, ClaimValue = null, Response = Validation<string>("defaulalias") });

        var service = new Mock<IServiceSolicitaListaTipologiasDocumentales>();
        var controller = BuildController(claimValidation.Object, service.Object);

        var result = await controller.Get(new SolicitaListaTipologiasDocumentalesRequest { Contexto = "TRD_SERIE", IdSerie = 10 });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        service.Verify(s => s.SolicitaListaTipologiasDocumentalesAsync(
            It.IsAny<SolicitaListaTipologiasDocumentalesRequest>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int?>(),
            It.IsAny<string?>()), Times.Never);
    }

    [Fact]
    public async Task Get_CuandoServiceRetornaSuccess_RetornaOk()
    {
        var claimValidation = ValidClaims();
        var service = new Mock<IServiceSolicitaListaTipologiasDocumentales>();
        service.Setup(s => s.SolicitaListaTipologiasDocumentalesAsync(
                It.IsAny<SolicitaListaTipologiasDocumentalesRequest>(),
                "DA",
                It.IsAny<string>(),
                12,
                It.IsAny<string?>()))
            .ReturnsAsync(new AppResponses<List<ResponseDropdownDto>>
            {
                success = true,
                message = "YES",
                data = [new ResponseDropdownDto { Id = 9, Descripcion = "Acta" }],
                meta = new AppMeta { Status = "success", Total = 1 },
                errors = []
            });

        var controller = BuildController(claimValidation.Object, service.Object);

        var result = await controller.Get(new SolicitaListaTipologiasDocumentalesRequest { Contexto = "TRD_SERIE", IdSerie = 10 });

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Get_CuandoServiceRetornaFalse_RetornaBadRequest()
    {
        var claimValidation = ValidClaims();
        var service = new Mock<IServiceSolicitaListaTipologiasDocumentales>();
        service.Setup(s => s.SolicitaListaTipologiasDocumentalesAsync(
                It.IsAny<SolicitaListaTipologiasDocumentalesRequest>(),
                "DA",
                It.IsAny<string>(),
                12,
                It.IsAny<string?>()))
            .ReturnsAsync(new AppResponses<List<ResponseDropdownDto>>
            {
                success = false,
                message = "Contexto invalido",
                data = [],
                meta = new AppMeta { Status = "error" },
                errors = []
            });

        var controller = BuildController(claimValidation.Object, service.Object);

        var result = await controller.Get(new SolicitaListaTipologiasDocumentalesRequest { Contexto = "NOPE" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    private static SolicitaListaTipologiasDocumentalesController BuildController(
        IClaimValidationService claimValidation,
        IServiceSolicitaListaTipologiasDocumentales service)
    {
        return new SolicitaListaTipologiasDocumentalesController(
            claimValidation,
            service,
            Mock.Of<ILogger<SolicitaListaTipologiasDocumentalesController>>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = "req-1" }
            }
        };
    }

    private static Mock<IClaimValidationService> ValidClaims()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA", Response = null });
        claimValidation.Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "12", Response = null });
        return claimValidation;
    }

    private static AppResponses<T> Validation<T>(string field)
    {
        return new AppResponses<T>
        {
            success = false,
            message = "Validation",
            data = default!,
            meta = new AppMeta { Status = "error" },
            errors = [new AppError { Type = "Validation", Field = field, Message = "Claim invalido" }]
        };
    }
}
