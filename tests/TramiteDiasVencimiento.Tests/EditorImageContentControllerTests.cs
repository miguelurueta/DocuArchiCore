using System.Reflection;
using DocuArchi.Api.Controllers.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.GestorDocumental.Editor;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EditorImageContentControllerTests
{
    private const string Uid = "b0c1f720b7af4c7c9c4f73f9b4f1b0aa";

    [Fact]
    public void Contract_HasExactRouteVerbAndAuthorization()
    {
        var type = typeof(SolicitaEditorImageContentController);
        Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("api/gestor-documental/editor/images", type.GetCustomAttribute<RouteAttribute>()!.Template);

        var method = type.GetMethod(nameof(SolicitaEditorImageContentController.GetContent))!;
        Assert.Equal("{imageUid}/content", method.GetCustomAttribute<HttpGetAttribute>()!.Template);
    }

    [Fact]
    public async Task GetContent_ValidImage_ReturnsExactBinaryAndHeaders()
    {
        var bytes = new byte[] { 1, 2, 3 };
        var controller = Controller(Success(bytes));

        var result = await controller.GetContent(Uid, CancellationToken.None);

        var file = Assert.IsType<FileContentResult>(result);
        Assert.Same(bytes, file.FileContents);
        Assert.Equal("image/png", file.ContentType);
        Assert.Equal(3, controller.Response.ContentLength);
        Assert.Equal("inline", controller.Response.Headers["Content-Disposition"]);
        Assert.Equal($"\"{Uid}\"", controller.Response.Headers.ETag);
        Assert.Equal("nosniff", controller.Response.Headers["X-Content-Type-Options"]);
        Assert.Equal("private, no-cache", controller.Response.Headers.CacheControl);
        Assert.Equal("default-src 'none'; sandbox", controller.Response.Headers.ContentSecurityPolicy);
    }

    [Fact]
    public async Task GetContent_MatchingEtag_Returns304AfterServiceValidation()
    {
        var service = Success([1]);
        var controller = Controller(service);
        controller.Request.Headers.IfNoneMatch = $"\"{Uid}\"";

        var result = await controller.GetContent(Uid, CancellationToken.None);

        Assert.Equal(StatusCodes.Status304NotModified, Assert.IsType<StatusCodeResult>(result).StatusCode);
        service.Verify(x => x.GetAsync(Uid, "company-db", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetContent_NotFound_ReturnsSafeEnvelope()
    {
        var service = new Mock<IServiceSolicitaEditorImageContent>();
        service.Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EditorImageContentResult
            {
                Status = EditorImageContentStatus.NotFound,
                ErrorCode = EditorImageContentErrorCatalog.NotFound
            });

        var result = await Controller(service).GetContent(Uid, CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
        var payload = Assert.IsType<AppResponses<object?>>(response.Value);
        Assert.False(payload.success);
        Assert.Equal("not_found", payload.meta!.Status);
        Assert.Equal(EditorImageContentErrorCatalog.NotFound,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(payload.errors![0]).Code);
    }

    [Fact]
    public async Task GetContent_InvalidClaim_DoesNotCallService()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = false });
        var service = new Mock<IServiceSolicitaEditorImageContent>(MockBehavior.Strict);
        var controller = Controller(service, claim);

        var response = Assert.IsType<ObjectResult>(await controller.GetContent(Uid, CancellationToken.None));

        Assert.Equal(StatusCodes.Status400BadRequest, response.StatusCode);
        var payload = Assert.IsType<AppResponses<object?>>(response.Value);
        Assert.Equal(EditorImageContentErrorCatalog.ClaimInvalid,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(payload.errors![0]).Code);
    }

    private static Mock<IServiceSolicitaEditorImageContent> Success(byte[] bytes)
    {
        var service = new Mock<IServiceSolicitaEditorImageContent>();
        service.Setup(x => x.GetAsync(Uid, "company-db", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EditorImageContentResult
            {
                Status = EditorImageContentStatus.Success,
                ImageUid = Uid,
                ContentType = "image/png",
                StorageTypeCode = "db",
                PersistedFileSize = bytes.Length,
                Bytes = bytes
            });
        return service;
    }

    private static SolicitaEditorImageContentController Controller(
        Mock<IServiceSolicitaEditorImageContent> service,
        Mock<IClaimValidationService>? claim = null)
    {
        if (claim is null)
        {
            claim = new Mock<IClaimValidationService>();
            claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
                .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "company-db" });
        }

        return new SolicitaEditorImageContentController(
            claim.Object,
            service.Object,
            NullLogger<SolicitaEditorImageContentController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = "req-411" }
            }
        };
    }
}
