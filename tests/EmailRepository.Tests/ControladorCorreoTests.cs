using DocuArchi.Api.Controllers.Email.Despacho;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace EmailRepository.Tests;

public sealed class ControladorCorreoTests
{
    [Fact]
    public async Task EnviarAsync_delega_con_alias_y_request_id()
    {
        var service = new Mock<IServiceDespachoCorreo>();
        service.Setup(s => s.SolicitarEnvioAsync(It.IsAny<SolicitudEnvioCorreoDto>(), "db-main", 7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Success());
        var controller = Create(service, claimSuccess: true);
        controller.Request.Headers["x-request-id"] = "external-1";

        var result = await controller.EnviarAsync(ValidRequest(), CancellationToken.None);

        Assert.IsType<OkObjectResult>(result.Result);
        service.VerifyAll();
        var response = (AppResponses<RespuestaEnvioCorreoDto>)((OkObjectResult)result.Result!).Value!;
        Assert.False(string.IsNullOrWhiteSpace(response.meta?.RequestId));
    }

    [Fact]
    public async Task EnviarAsync_rechaza_claim_ausente_sin_invocar_service()
    {
        var service = new Mock<IServiceDespachoCorreo>();
        var controller = Create(service, claimSuccess: false);

        var result = await controller.EnviarAsync(ValidRequest(), CancellationToken.None);

        Assert.Equal(StatusCodes.Status401Unauthorized, ((ObjectResult)result.Result!).StatusCode);
        service.Verify(s => s.SolicitarEnvioAsync(It.IsAny<SolicitudEnvioCorreoDto>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EnviarAsync_rechaza_request_null()
    {
        var controller = Create(new Mock<IServiceDespachoCorreo>(), claimSuccess: true);
        var result = await controller.EnviarAsync(null, CancellationToken.None);
        Assert.Equal(StatusCodes.Status400BadRequest, ((ObjectResult)result.Result!).StatusCode);
    }

    [Fact]
    public async Task EnviarAsync_rechaza_crlf_antes_del_service()
    {
        var service = new Mock<IServiceDespachoCorreo>();
        var controller = Create(service, claimSuccess: true);
        var request = ValidRequest("hola\r\nX-Injected: yes");
        var result = await controller.EnviarAsync(request, CancellationToken.None);
        Assert.Equal(StatusCodes.Status400BadRequest, ((ObjectResult)result.Result!).StatusCode);
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task EnviarAsync_sanitiza_excepcion_tecnica()
    {
        var service = new Mock<IServiceDespachoCorreo>();
        service.Setup(s => s.SolicitarEnvioAsync(It.IsAny<SolicitudEnvioCorreoDto>(), It.IsAny<string>(), 7, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("secret sql connection string"));
        var controller = Create(service, claimSuccess: true);
        var result = await controller.EnviarAsync(ValidRequest(), CancellationToken.None);
        var response = (AppResponses<RespuestaEnvioCorreoDto>)((ObjectResult)result.Result!).Value!;
        Assert.Equal(StatusCodes.Status500InternalServerError, ((ObjectResult)result.Result!).StatusCode);
        Assert.DoesNotContain("secret sql", response.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret sql", response.errors![0].ToString(), StringComparison.OrdinalIgnoreCase);
    }

    private static ControladorCorreo Create(Mock<IServiceDespachoCorreo> service, bool claimSuccess)
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = claimSuccess, ClaimValue = claimSuccess ? "db-main" : null });
        if (claimSuccess)
            claim.Setup(c => c.ValidateClaim<string>("emp"))
                .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "7" });
        var controller = new ControladorCorreo(service.Object, claim.Object, NullLogger<ControladorCorreo>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        return controller;
    }

    private static SolicitudEnvioCorreoDto ValidRequest(string subject = "Subject") => new()
    {
        CodigoProceso = "PROC", EntidadNegocio = "entity", IdEntidadNegocio = "1", CorrelationId = "corr", IdempotencyKey = "idem",
        FromEmail = "from@example.com", To = [new CorreoDestinatarioDto { Email = "to@example.com" }], Subject = subject, TextBody = "Body"
    };

    private static AppResponses<RespuestaEnvioCorreoDto> Success() => new()
    {
        success = true, message = "OK", data = new RespuestaEnvioCorreoDto
        {
            IdEmailOutbox = 1, MessageId = "msg", CorrelationId = "corr", CodigoProceso = "PROC", EntidadNegocio = "entity",
            IdEntidadNegocio = "1", ProveedorEnvio = "AZURE_ACS", TipoEnvio = "NORMAL", EstadoEnvio = "EN_COLA"
        }, errors = []
    };
}
