using System.Security.Claims;
using DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta.AgentContext;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Indexacion;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Indexacion;
using MiApp.Services.Service.Seguridad.Autorizacion.Claims;
using MiApp.Services.Service.Seguridad.Autorizacion.Constructoras;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalIndexacionPermissionTests
{
    [Theory]
    [InlineData(DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO)]
    [InlineData(DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR)]
    public async Task Estado_CuandoTienePermisoConsultaUOperar_DevuelveOk(string permission)
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        service
            .Setup(x => x.GetStatusAsync(It.IsAny<RespuestaHistoricalIndexacionAdminContext>(), It.IsAny<RespuestaHistoricalIndexacionStatusRequestDto>()))
            .ReturnsAsync(Success(new RespuestaHistoricalIndexacionStatusResponseDto()));

        var controller = CreateController(service, [permission]);

        var result = await controller.Estado();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AppResponses<RespuestaHistoricalIndexacionStatusResponseDto>>(ok.Value);
        Assert.True(response.success);
        service.Verify(x => x.GetStatusAsync(It.IsAny<RespuestaHistoricalIndexacionAdminContext>(), It.IsAny<RespuestaHistoricalIndexacionStatusRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task Estado_CuandoNoTienePermisoContextoHistorico_DevuelveForbidden()
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        var controller = CreateController(service, []);

        var result = await controller.Estado();

        AssertForbidden<RespuestaHistoricalIndexacionStatusResponseDto>(result.Result);
        service.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_REINDEXAR)]
    [InlineData(DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR)]
    public async Task Reindexar_CuandoTienePermisoReindexarUOperar_DevuelveOk(string permission)
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        service
            .Setup(x => x.ReindexAsync(It.IsAny<RespuestaHistoricalReindexRequestDto>(), It.IsAny<RespuestaHistoricalIndexacionAdminContext>()))
            .ReturnsAsync(Success(new RespuestaHistoricalIndexacionOperationResponseDto()));

        var controller = CreateController(service, [permission]);

        var result = await controller.Reindexar(new RespuestaHistoricalReindexRequestDto { IdRespuestaRadicado = 615, Force = true, Reason = "test" });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>>(ok.Value);
        Assert.True(response.success);
        service.Verify(x => x.ReindexAsync(It.IsAny<RespuestaHistoricalReindexRequestDto>(), It.IsAny<RespuestaHistoricalIndexacionAdminContext>()), Times.Once);
    }

    [Fact]
    public async Task Reindexar_CuandoSoloTienePermisoEstado_DevuelveForbidden()
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        var controller = CreateController(service, [DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO]);

        var result = await controller.Reindexar(new RespuestaHistoricalReindexRequestDto { IdRespuestaRadicado = 615 });

        AssertForbidden<RespuestaHistoricalIndexacionOperationResponseDto>(result.Result);
        service.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("backfill")]
    [InlineData("reconciliar")]
    [InlineData("reintentar-fallidos")]
    public async Task OperacionesMutables_CuandoSoloTienePermisoReindexar_DevuelvenForbidden(string endpoint)
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        var controller = CreateController(service, [DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_REINDEXAR]);

        ActionResult<AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>> result = endpoint switch
        {
            "backfill" => await controller.Backfill(new RespuestaHistoricalBackfillRequestDto()),
            "reconciliar" => await controller.Reconciliar(new RespuestaHistoricalReconcileRequestDto { DesdeIdRespuestaRadicado = 1, HastaIdRespuestaRadicado = 14 }),
            "reintentar-fallidos" => await controller.ReintentarFallidos(new RespuestaHistoricalRetryFailedRequestDto()),
            _ => throw new InvalidOperationException(endpoint)
        };

        AssertForbidden<RespuestaHistoricalIndexacionOperationResponseDto>(result.Result);
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ExtraerDocumentos_CuandoTienePermisoOperar_DelegaServicioDocumental()
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        var documentExtraction = new Mock<IRespuestaHistoricalDocumentExtractionAdminService>(MockBehavior.Strict);
        documentExtraction
            .Setup(x => x.RunAsync(It.IsAny<RespuestaHistoricalDocumentExtractionRunRequestDto>(), It.IsAny<RespuestaHistoricalIndexacionAdminContext>()))
            .ReturnsAsync(Success(new RespuestaHistoricalDocumentExtractionRunResponseDto()));

        var controller = CreateController(service, [DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR], documentExtraction: documentExtraction);

        var result = await controller.ExtraerDocumentos(new RespuestaHistoricalDocumentExtractionRunRequestDto { IdRespuestaRadicado = 615 });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>>(ok.Value);
        Assert.True(response.success);
        documentExtraction.Verify(x => x.RunAsync(It.IsAny<RespuestaHistoricalDocumentExtractionRunRequestDto>(), It.IsAny<RespuestaHistoricalIndexacionAdminContext>()), Times.Once);
    }

    [Fact]
    public async Task Backfill_CuandoTienePermisoOperar_DelegatesServiceValidation()
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        service
            .Setup(x => x.StartBackfillAsync(It.IsAny<RespuestaHistoricalBackfillRequestDto>(), It.IsAny<RespuestaHistoricalIndexacionAdminContext>()))
            .ReturnsAsync(ValidationFailure("CTX_HIST_INDEX_INVALID_REQUEST"));

        var controller = CreateController(service, [DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR]);

        var result = await controller.Backfill(new RespuestaHistoricalBackfillRequestDto { Force = true });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>>(badRequest.Value);
        Assert.False(response.success);
        Assert.Contains(response.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_INDEX_INVALID_REQUEST");
        service.Verify(x => x.StartBackfillAsync(It.IsAny<RespuestaHistoricalBackfillRequestDto>(), It.IsAny<RespuestaHistoricalIndexacionAdminContext>()), Times.Once);
    }

    [Fact]
    public async Task Estado_CuandoFaltaDefaulalias_DevuelveErrorClaim()
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        var controller = CreateController(service, [DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO], alias: "");

        var result = await controller.Estado();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<AppResponses<RespuestaHistoricalIndexacionStatusResponseDto>>(badRequest.Value);
        Assert.False(response.success);
        Assert.Contains(response.errors?.OfType<AppError>() ?? [], x => x.Field == "defaulalias");
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Estado_CuandoFaltaUsuarioid_DevuelveErrorClaim()
    {
        var service = new Mock<IRespuestaHistoricalContextIndexacionAdminService>(MockBehavior.Strict);
        var controller = CreateController(service, [DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO], usuarioId: "");

        var result = await controller.Estado();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<AppResponses<RespuestaHistoricalIndexacionStatusResponseDto>>(badRequest.Value);
        Assert.False(response.success);
        Assert.Contains(response.errors?.OfType<AppError>() ?? [], x => x.Field == "usuarioid");
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public void GestionDocumentalClaimsBuilder_CuandoFlagsContextoHistoricoEstanActivos_EmiteClaimsPerm()
    {
        var builder = new GestionDocumentalClaimsBuilder();

        var claims = builder.Build(new RemitDestInternoPerfilProduccion
        {
            UTIL_GCOR_CTX_HIST_INDEX_ESTADO = 1,
            UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR = 1,
            UTIL_GCOR_CTX_HIST_INDEX_OPERAR = 1
        }).ToList();

        Assert.Contains(claims, x => x.Type == DocuArchiClaimTypes.permisos && x.Value == DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO);
        Assert.Contains(claims, x => x.Type == DocuArchiClaimTypes.permisos && x.Value == DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_REINDEXAR);
        Assert.Contains(claims, x => x.Type == DocuArchiClaimTypes.permisos && x.Value == DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR);
        Assert.Equal(claims.Count, claims.Select(x => $"{x.Type}:{x.Value}").Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void GestionDocumentalClaimsBuilder_CuandoFlagsContextoHistoricoEstanInactivos_NoEmiteClaims()
    {
        var builder = new GestionDocumentalClaimsBuilder();

        var claims = builder.Build(new RemitDestInternoPerfilProduccion()).ToList();

        Assert.DoesNotContain(claims, x => x.Value.StartsWith("gcor.ctxhist.index.", StringComparison.OrdinalIgnoreCase));
    }

    private static RespuestaHistoricalContextIndexacionController CreateController(
        Mock<IRespuestaHistoricalContextIndexacionAdminService> service,
        IEnumerable<string> permissions,
        string alias = "DA",
        string usuarioId = "141",
        Mock<IRespuestaHistoricalDocumentExtractionAdminService>? documentExtraction = null)
    {
        var claims = permissions.Select(x => new Claim(DocuArchiClaimTypes.permisos, x)).ToList();
        var identity = new ClaimsIdentity(claims, "test");
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(identity),
            TraceIdentifier = "req-test"
        };

        var claimValidation = new Mock<IClaimValidationService>(MockBehavior.Strict);
        SetupClaimValidation<RespuestaHistoricalIndexacionStatusResponseDto>(claimValidation, "defaulalias", alias);
        SetupClaimValidation<RespuestaHistoricalIndexacionStatusResponseDto>(claimValidation, "usuarioid", usuarioId);
        SetupClaimValidation<RespuestaHistoricalIndexacionOperationResponseDto>(claimValidation, "defaulalias", alias);
        SetupClaimValidation<RespuestaHistoricalIndexacionOperationResponseDto>(claimValidation, "usuarioid", usuarioId);
        SetupClaimValidation<RespuestaHistoricalDocumentExtractionRunResponseDto>(claimValidation, "defaulalias", alias);
        SetupClaimValidation<RespuestaHistoricalDocumentExtractionRunResponseDto>(claimValidation, "usuarioid", usuarioId);

        documentExtraction ??= new Mock<IRespuestaHistoricalDocumentExtractionAdminService>();

        return new RespuestaHistoricalContextIndexacionController(
            claimValidation.Object,
            service.Object,
            documentExtraction.Object,
            NullLogger<RespuestaHistoricalContextIndexacionController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };
    }

    private static void SetupClaimValidation<T>(
        Mock<IClaimValidationService> claimValidation,
        string claimName,
        string value)
    {
        claimValidation
            .Setup(x => x.ValidateClaim<T>(claimName))
            .Returns(() => string.IsNullOrWhiteSpace(value)
                ? new ClaimValidationResult<T>
                {
                    Success = false,
                    Response = new AppResponses<T>
                    {
                        success = false,
                        message = $"No se encontró el claim '{claimName}'.",
                        errors =
                        [
                            new AppError
                            {
                                Type = "Claim",
                                Field = claimName,
                                Message = $"El claim '{claimName}' es requerido para continuar."
                            }
                        ]
                    }
                }
                : new ClaimValidationResult<T>
                {
                    Success = true,
                    ClaimValue = value
                });
    }

    private static AppResponses<T> Success<T>(T data)
    {
        return new AppResponses<T>
        {
            success = true,
            message = "OK",
            data = data,
            meta = new AppMeta { Status = "success", RequestId = "req-test" },
            errors = []
        };
    }

    private static AppResponses<RespuestaHistoricalIndexacionOperationResponseDto> ValidationFailure(string code)
    {
        return new AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>
        {
            success = false,
            message = "invalid",
            meta = new AppMeta { Status = "failed", RequestId = "req-test" },
            errors =
            [
                new AppError
                {
                    Type = "Validation",
                    Code = code,
                    Field = "reason",
                    Message = "invalid"
                }
            ]
        };
    }

    private static void AssertForbidden<T>(ActionResult? result)
    {
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status403Forbidden, objectResult.StatusCode);
        var response = Assert.IsType<AppResponses<T>>(objectResult.Value);
        Assert.False(response.success);
        Assert.Contains(response.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_INDEX_FORBIDDEN");
    }
}
