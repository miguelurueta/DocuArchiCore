using DocuArchi.Api.Controllers.Radicacion.Tramite;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TomarRadicadoPendienteControllerDiagnosticTests
{
    [Fact]
    public async Task BoundaryExceptionPreservesAvailableCauseAndOriginal500()
    {
        var claims=new Mock<IClaimValidationService>();
        claims.Setup(x=>x.ValidateClaim<string>(It.IsAny<string>())).Throws(new TimeoutException("password=private-sentinel"));
        var controller=new RadicacionPendientesController(claims.Object,Mock.Of<IRadicacionPendienteEstadoActivoService>(),
            Mock.Of<IRadicacionPendientesContadorService>(),Mock.Of<IEnviarRadicadoPendienteService>(),Mock.Of<ITomarRadicadoPendienteService>());
        controller.ControllerContext=new ControllerContext{HttpContext=new DefaultHttpContext{TraceIdentifier="boundary-request"}};
        var result=await controller.TomarPendiente(99,null);
        var status=Assert.IsType<ObjectResult>(result.Result);Assert.Equal(500,status.StatusCode);
        var body=Assert.IsType<AppResponses<TomarRadicadoPendienteResponseDto>>(status.Value);
        Assert.Equal("boundary-request",body.meta!.RequestId);
        Assert.EndsWith("DB_TIMEOUT",body.meta.Metadata!["TechnicalCode"]!.ToString());
        Assert.Equal("take-pending-http",body.meta.Metadata["Operation"]);
        Assert.DoesNotContain("private-sentinel",System.Text.Json.JsonSerializer.Serialize(body));
    }
}
