using DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Core;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaPreviaRadicadoAutocompleteControllerTests
{
    [Fact]
    public async Task GetAutocompleteAsync_ClaimsValidos_Retorna200YDelega()
    {
        var service = new Mock<IConsultaPreviaRadicadoService>();
        var request = new ConsultaPreviaRadicadoAutocompleteRequestDto
        {
            Tipo = "entrante",
            Texto = "AB"
        };
        service.Setup(item => item.GetAutocompleteAsync(
                10, "placa", request, "DA", 5, "req-406", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>
            {
                success = true,
                data = new ConsultaPreviaRadicadoAutocompleteResponseDto
                {
                    NombreCanonico = "placa",
                    Items = [new ConsultaPreviaRadicadoAutocompleteItemDto { Value = "ABC", Label = "ABC" }]
                },
                errors = []
            });
        var controller = BuildController(Claims("DA", "5"), service.Object);

        var action = await controller.GetAutocompleteAsync(
            10, "placa", request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        Assert.True(Assert.IsType<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>(ok.Value).success);
        service.VerifyAll();
    }

    [Fact]
    public async Task GetAutocompleteAsync_UsuarioClaimInvalido_Retorna400SinServicio()
    {
        var service = new Mock<IConsultaPreviaRadicadoService>(MockBehavior.Strict);
        var controller = BuildController(Claims("DA", "invalido"), service.Object);

        var action = await controller.GetAutocompleteAsync(
            10,
            "placa",
            new ConsultaPreviaRadicadoAutocompleteRequestDto { Tipo = "entrante", Texto = "AB" },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var payload = Assert.IsType<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>(badRequest.Value);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.AutocompleteClaimRequired, payload.meta?.Status);
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAutocompleteAsync_Excepcion_Retorna500Sanitizado()
    {
        var service = new Mock<IConsultaPreviaRadicadoService>();
        service.Setup(item => item.GetAutocompleteAsync(
                It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ConsultaPreviaRadicadoAutocompleteRequestDto>(),
                It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("SELECT secreto FROM C:\\datos\\db.txt"));
        var controller = BuildController(Claims("DA", "5"), service.Object);

        var action = await controller.GetAutocompleteAsync(
            10,
            "placa",
            new ConsultaPreviaRadicadoAutocompleteRequestDto { Tipo = "entrante", Texto = "AB" },
            CancellationToken.None);

        var error = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(500, error.StatusCode);
        var payload = Assert.IsType<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>(error.Value);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.AutocompleteUnexpected, payload.meta?.Status);
        Assert.DoesNotContain("secreto", payload.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Controller_MantieneAuthorizePara401DelMiddleware()
    {
        Assert.NotNull(Attribute.GetCustomAttribute(
            typeof(ConsultaPreviaRadicadoController), typeof(AuthorizeAttribute)));
    }

    private static ConsultaPreviaRadicadoController BuildController(
        IClaimValidationService claims,
        IConsultaPreviaRadicadoService service)
    {
        var controller = new ConsultaPreviaRadicadoController(
            claims, service, new ConsultaPreviaRadicadoErrorResponseFactory());
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { TraceIdentifier = "req-406" }
        };
        return controller;
    }

    private static IClaimValidationService Claims(string alias, string usuarioId)
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(item => item.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias });
        claims.Setup(item => item.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = usuarioId });
        return claims.Object;
    }
}
