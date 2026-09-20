using DocuArchi.Api.Controllers.GestorDocumental.EliminarDocumento;
using DocuArchi.Api.Infrastructure.Features;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Errors;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.SessionHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteDocumentoControllerTests
    {
        [Fact]
        public async Task ShouldReturnBadRequest_WhenAliasClaimMissing()
        {
            var claimValidation = new Mock<IClaimValidationService>();
            claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
                .Returns(new ClaimValidationResult<string>
                {
                    Success = false,
                    Response = new AppResponses<string> { success = false, message = "missing alias" }
                });

            var controller = BuildController(claimValidation.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task ShouldReturnBadRequest_WhenIdAlmacenIsInvalid()
        {
            var controller = BuildController(Mock.Of<IClaimValidationService>());
            var result = await controller.EliminarDocumento(0, "GAB1", "GD_PRODUCCION");

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(badRequest.Value);
            Assert.False(body.success);
            Assert.Equal("validation", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnBadRequest_WhenNombreGabineteMissing()
        {
            var controller = BuildController(BuildValidClaimValidation().Object);
            var result = await controller.EliminarDocumento(123, string.Empty, "GD_PRODUCCION");

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(badRequest.Value);
            Assert.False(body.success);
            Assert.Equal("validation", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnBadRequest_WhenSourceModuleIsInvalid()
        {
            var controller = BuildController(BuildValidClaimValidation().Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "INVALID");

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(badRequest.Value);
            Assert.False(body.success);
            Assert.Equal("validation", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnBadRequest_WhenFeatureToggleDisabled()
        {
            var claimValidation = BuildValidClaimValidation();
            var featureToggle = new Mock<IFeatureToggleService>();
            featureToggle.Setup(x => x.IsEnabledAsync("DELETE_STORAGE_ENGINE_V2")).ReturnsAsync(false);

            var controller = BuildController(claimValidation.Object, featureToggle: featureToggle.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(badRequest.Value);
            Assert.False(body.success);
            Assert.Equal("feature_disabled", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldGenerateRequestId_WhenHeaderMissing()
        {
            var claimValidation = BuildValidClaimValidation();
            StorageDeleteRequest? capturedRequest = null;

            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .Callback<StorageDeleteRequest>(req => capturedRequest = req)
                .ReturnsAsync(new AppResponses<StorageDeleteResult?>
                {
                    success = true,
                    message = "YES",
                    data = new StorageDeleteResult
                    {
                        IdAlmacen = 123,
                        Deleted = false,
                        RequestId = "generated-in-usecase"
                    }
                });

            var controller = BuildController(claimValidation.Object, useCase: useCase.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(capturedRequest);
            Assert.False(string.IsNullOrWhiteSpace(capturedRequest!.RequestId));
            Assert.Equal("GAB1", capturedRequest.NombreGabinete);
            Assert.Equal("PRODUCCION", capturedRequest.SourceModule);
            Assert.Equal("WF", capturedRequest.WorkflowDbAlias);
        }

        [Fact]
        public async Task ShouldUseRequestIdHeader_WhenProvided()
        {
            var claimValidation = BuildValidClaimValidation();
            StorageDeleteRequest? capturedRequest = null;

            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .Callback<StorageDeleteRequest>(req => capturedRequest = req)
                .ReturnsAsync(new AppResponses<StorageDeleteResult?>
                {
                    success = true,
                    message = "YES",
                    data = new StorageDeleteResult
                    {
                        IdAlmacen = 123,
                        Deleted = false,
                        RequestId = "req-header-1"
                    }
                });

            var controller = BuildController(claimValidation.Object, useCase: useCase.Object);
            controller.ControllerContext.HttpContext.Request.Headers["X-Request-Id"] = "req-header-1";

            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(capturedRequest);
            Assert.Equal("req-header-1", capturedRequest!.RequestId);
        }

        [Fact]
        public async Task ShouldAcceptDaConsultaLibre_WhenSourceModuleIsValid()
        {
            var claimValidation = BuildValidClaimValidation();
            StorageDeleteRequest? capturedRequest = null;

            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .Callback<StorageDeleteRequest>(req => capturedRequest = req)
                .ReturnsAsync(new AppResponses<StorageDeleteResult?>
                {
                    success = true,
                    message = "YES",
                    data = new StorageDeleteResult
                    {
                        IdAlmacen = 123,
                        Deleted = false,
                        RequestId = "req-da"
                    }
                });

            var controller = BuildController(claimValidation.Object, useCase: useCase.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", DeleteSourceModuleCatalog.DaConsultaLibre);

            Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(capturedRequest);
            Assert.Equal(DeleteSourceModuleCatalog.DaConsultaLibre, capturedRequest!.SourceModule);
        }

        [Theory]
        [InlineData("GD_PRODUCCION", "PRODUCCION")]
        [InlineData("PRODUCCION", "PRODUCCION")]
        [InlineData("DA_CONSULTA_LIBRE", "DOCUARCHI")]
        [InlineData("DOCUARCHI", "DOCUARCHI")]
        [InlineData("Workflow", "WORKFLOW")]
        [InlineData("WORKFLOW DOCUMENTAL", "WORKFLOW")]
        [InlineData("WF", "WORKFLOW")]
        [InlineData("RADICACION", "PRODUCCION")]
        [InlineData("RADICACIÓN", "PRODUCCION")]
        public async Task ShouldNormalizeValidSourceModuleAliases(string sourceModule, string expected)
        {
            var claimValidation = BuildValidClaimValidation();
            StorageDeleteRequest? capturedRequest = null;

            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .Callback<StorageDeleteRequest>(req => capturedRequest = req)
                .ReturnsAsync(new AppResponses<StorageDeleteResult?>
                {
                    success = true,
                    message = "YES",
                    data = new StorageDeleteResult { IdAlmacen = 123, RequestId = "req-alias" }
                });

            var controller = BuildController(claimValidation.Object, useCase: useCase.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", sourceModule);

            Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(capturedRequest);
            Assert.Equal(expected, capturedRequest!.SourceModule);
        }

        [Fact]
        public async Task ShouldRejectUnknownSourceModule_WhenSourceModuleIsDelete()
        {
            var controller = BuildController(BuildValidClaimValidation().Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "DESCONOCIDO");

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(badRequest.Value);
            Assert.False(body.success);
            Assert.Equal("validation", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnNotFound_WhenUseCaseReturnsNotFound()
        {
            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .ReturnsAsync(DeleteErrorResponseFactory.Build<StorageDeleteResult>(
                    DeleteErrorCatalog.NotFound,
                    "req-not-found",
                    "idAlmacen",
                    "No existe"));

            var controller = BuildController(BuildValidClaimValidation().Object, useCase: useCase.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(notFound.Value);
            Assert.False(body.success);
            Assert.Equal("not_found", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnConflictObjectResult_WhenUseCaseReturnsConflict()
        {
            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .ReturnsAsync(DeleteErrorResponseFactory.Build<StorageDeleteResult>(
                    DeleteErrorCatalog.AlreadyRemoved,
                    "req-conflict",
                    "idAlmacen",
                    "Documento ya eliminado"));

            var controller = BuildController(BuildValidClaimValidation().Object, useCase: useCase.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            var conflict = Assert.IsType<ObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(conflict.Value);
            Assert.Equal(StatusCodes.Status409Conflict, conflict.StatusCode);
            Assert.False(body.success);
            Assert.Equal("business", body.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnInternalServerErrorObjectResult_WhenUseCaseReturnsTechnicalError()
        {
            var useCase = new Mock<IEliminarDocumentoUseCase>();
            useCase.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRequest>()))
                .ReturnsAsync(DeleteErrorResponseFactory.Build<StorageDeleteResult>(
                    DeleteErrorCatalog.DbMutationFailed,
                    "req-error",
                    "db",
                    "Error DB"));

            var controller = BuildController(BuildValidClaimValidation().Object, useCase: useCase.Object);
            var result = await controller.EliminarDocumento(123, "GAB1", "GD_PRODUCCION");

            var serverError = Assert.IsType<ObjectResult>(result.Result);
            var body = Assert.IsType<AppResponses<StorageDeleteResult?>>(serverError.Value);
            Assert.Equal(StatusCodes.Status500InternalServerError, serverError.StatusCode);
            Assert.False(body.success);
            Assert.Equal("error", body.meta?.Status);
        }

        private static Mock<IClaimValidationService> BuildValidClaimValidation()
        {
            var claimValidation = new Mock<IClaimValidationService>();
            claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
                .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
            claimValidation.Setup(x => x.ValidateClaim<string>("usuarioid"))
                .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "99" });
            return claimValidation;
        }

        private static DeleteDocumentoController BuildController(
            IClaimValidationService claimValidationService,
            IEliminarDocumentoUseCase? useCase = null,
            IFeatureToggleService? featureToggle = null)
        {
            useCase ??= Mock.Of<IEliminarDocumentoUseCase>();
            featureToggle ??= Mock.Of<IFeatureToggleService>(
                x => x.IsEnabledAsync("DELETE_STORAGE_ENGINE_V2") == Task.FromResult(true));

            var ipHelper = new Mock<IIpHelper>();
            ipHelper.Setup(x => x.ObtenerDireccionIP(It.IsAny<HttpContext>())).Returns("10.0.0.10");

            var controller = new DeleteDocumentoController(
                claimValidationService,
                useCase,
                featureToggle,
                ipHelper.Object,
                Mock.Of<ILogger<DeleteDocumentoController>>());

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            controller.ControllerContext.HttpContext.User = new System.Security.Claims.ClaimsPrincipal(
                new System.Security.Claims.ClaimsIdentity(
                [
                    new System.Security.Claims.Claim("defaulaliaswf", "WF")
                ]));

            return controller;
        }
    }
}
