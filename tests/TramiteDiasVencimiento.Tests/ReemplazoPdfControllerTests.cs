using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using DocuArchi.Api.Controllers.GestorDocumental.Documentos;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.SessionHelper;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ReemplazoPdfControllerTests
{
    [Fact]
    public async Task Post_CuandoFaltaAlias_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                Response = new AppResponses<string> { success = false, message = "missing alias" }
            });

        var controller = BuildController(claimValidation.Object);
        var result = await controller.Post(BuildRequest());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Post_CuandoServicioOk_RetornaOk()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "tenantA" });
        var service = new Mock<IReemplazoPdfService>();
        service.Setup(x => x.ExecuteAsync(
                It.IsAny<ReemplazarDocumentoPdfRequest>(),
                "tenantA",
                "LUZ.AGUILERA",
                99,
                It.IsAny<string?>()))
            .ReturnsAsync(new AppResponses<ReemplazarDocumentoPdfResponse?>
            {
                success = true,
                message = "OK",
                data = new ReemplazarDocumentoPdfResponse
                {
                    IdDocumento = 10,
                    NombreGabinete = "contabil",
                    RutaArchivoFinal = "D:/imagenes/discos/CONTABIL7/00093/DIG00000010.PDF",
                    RutaRespaldo = "D:/temp/replacement-versions/contabil/10/20260516/DIG00000010.PDF",
                    HashAnteriorSha256 = "aa",
                    HashNuevoSha256 = "bb",
                    RequestId = "req-1"
                }
            });

        var controller = BuildController(
            claimValidation.Object,
            service.Object,
            usuarioId: 99,
            login: "LUZ.AGUILERA");
        var result = await controller.Post(BuildRequest());

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var body = Assert.IsType<AppResponses<ReemplazarDocumentoPdfResponse?>>(ok.Value);
        Assert.True(body.success);
        service.Verify(x => x.ExecuteAsync(
            It.IsAny<ReemplazarDocumentoPdfRequest>(),
            "tenantA",
            "LUZ.AGUILERA",
            99,
            It.IsAny<string?>()), Times.Once);
    }

    [Fact]
    public async Task InitUploadTemporal_CuandoServicioOk_RetornaOk()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        var upload = new Mock<IStorageLargeUploadService>();
        upload.Setup(x => x.InitAsync(It.IsAny<StorageUploadInitRequestDto>(), 141))
            .ReturnsAsync(new StorageUploadInitResult
            {
                RutaTemporalId = "ruta-1",
                ArchivoTemporalId = "archivo-1",
                ChunkSizeBytes = 2097152,
                Estado = StorageTemporaryUploadState.InProgress
            });

        var controller = BuildController(claimValidation.Object, uploadService: upload.Object, usuarioId: 141);
        var result = await controller.InitUploadTemporal(new StorageUploadInitRequestDto
        {
            NombreOriginal = "doc.pdf",
            Extension = ".PDF",
            TamanoBytes = 1024,
            NumeroChunks = 1
        });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var body = Assert.IsType<AppResponses<StorageUploadInitResponseDto?>>(ok.Value);
        Assert.True(body.success);
        Assert.Equal("ruta-1", body.data?.RutaTemporalId);
    }

    [Fact]
    public async Task PostPaginasAnotadas_CuandoServicioOk_RetornaOk()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "tenantA" });
        var annotatedService = new Mock<IReemplazoPaginasPdfAnotadasService>();
        annotatedService.Setup(x => x.ExecuteAsync(
                It.IsAny<ReemplazarPaginasPdfAnotadasRequest>(),
                "tenantA",
                "LUZ.AGUILERA",
                99,
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ReemplazarPaginasPdfAnotadasResponse?>
            {
                success = true,
                message = "OK",
                data = new ReemplazarPaginasPdfAnotadasResponse
                {
                    IdDocumento = 10,
                    NombreGabinete = "contabil",
                    PaginasReemplazadas = [2],
                    RutaArchivoFinal = "D:/imagenes/discos/CONTABIL7/00093/DIG00000010.PDF",
                    RutaRespaldo = "D:/temp/replacement-versions/contabil/10/20260516/DIG00000010.PDF",
                    HashAnteriorSha256 = "aa",
                    HashNuevoSha256 = "bb",
                    RequestId = "req-2"
                }
            });

        var controller = BuildController(
            claimValidation.Object,
            annotatedService: annotatedService.Object,
            usuarioId: 99,
            login: "LUZ.AGUILERA");

        var result = await controller.PostPaginasAnotadas(BuildAnnotatedRequest());

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var body = Assert.IsType<AppResponses<ReemplazarPaginasPdfAnotadasResponse?>>(ok.Value);
        Assert.True(body.success);
        Assert.Equal([2], body.data?.PaginasReemplazadas);
        annotatedService.Verify(x => x.ExecuteAsync(
            It.IsAny<ReemplazarPaginasPdfAnotadasRequest>(),
            "tenantA",
            "LUZ.AGUILERA",
            99,
            It.IsAny<string?>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PostPaginasAnotadas_CuandoFaltaAlias_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                Response = new AppResponses<string> { success = false, message = "missing alias" }
            });

        var controller = BuildController(claimValidation.Object);
        var result = await controller.PostPaginasAnotadas(BuildAnnotatedRequest());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task PostPaginasAnotadas_CuandoUsuarioInvalido_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "tenantA" });
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.ResolveUsuarioIdOrThrow())
            .Throws(new SecurityException("Claim invalido: usuarioid"));

        var controller = BuildController(
            claimValidation.Object,
            currentUserService: currentUser.Object);
        var result = await controller.PostPaginasAnotadas(BuildAnnotatedRequest());

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var body = Assert.IsType<AppResponses<ReemplazarPaginasPdfAnotadasResponse?>>(badRequest.Value);
        Assert.False(body.success);
        Assert.Equal("validation", body.meta?.Status);
    }

    [Fact]
    public async Task PostPaginasAnotadas_CuandoServicioFalla_RetornaBadRequest()
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "tenantA" });
        var annotatedService = new Mock<IReemplazoPaginasPdfAnotadasService>();
        annotatedService.Setup(x => x.ExecuteAsync(
                It.IsAny<ReemplazarPaginasPdfAnotadasRequest>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ReemplazarPaginasPdfAnotadasResponse?>
            {
                success = false,
                message = "validacion fallida",
                data = null
            });

        var controller = BuildController(
            claimValidation.Object,
            annotatedService: annotatedService.Object);
        var result = await controller.PostPaginasAnotadas(BuildAnnotatedRequest());

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var body = Assert.IsType<AppResponses<ReemplazarPaginasPdfAnotadasResponse?>>(badRequest.Value);
        Assert.False(body.success);
        Assert.Equal("validacion fallida", body.message);
    }

    private static ReemplazarDocumentoPdfRequest BuildRequest()
    {
        return new ReemplazarDocumentoPdfRequest
        {
            NombreGabinete = "contabil",
            IdDocumento = 10,
            RutaTemporalId = "usr_10_abc",
            ArchivoTemporalId = "af_abc.pdf",
            Motivo = "ajuste"
        };
    }

    private static ReemplazarPaginasPdfAnotadasRequest BuildAnnotatedRequest()
    {
        return new ReemplazarPaginasPdfAnotadasRequest
        {
            NombreGabinete = "contabil",
            IdDocumento = 10,
            RutaTemporalId = "usr_10_abc",
            Paginas =
            [
                new PaginaPdfAnotadaTemporalDto
                {
                    PageNumber = 2,
                    RutaTemporalId = "usr_10_page2",
                    ArchivoTemporalId = "page-2.pdf",
                    ContentType = "application/pdf"
                }
            ]
        };
    }

    private static ReemplazoPdfController BuildController(
        IClaimValidationService claimValidationService,
        IReemplazoPdfService? service = null,
        IReemplazoPaginasPdfAnotadasService? annotatedService = null,
        IStorageLargeUploadService? uploadService = null,
        ICurrentUserService? currentUserService = null,
        int usuarioId = 1,
        string login = "QA.USER")
    {
        service ??= Mock.Of<IReemplazoPdfService>();
        annotatedService ??= Mock.Of<IReemplazoPaginasPdfAnotadasService>();
        uploadService ??= Mock.Of<IStorageLargeUploadService>();
        if (currentUserService is null)
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(usuarioId);
            currentUser.Setup(x => x.ResolveLoginOrThrow()).Returns(login);
            currentUserService = currentUser.Object;
        }
        var ipHelper = new Mock<IIpHelper>();
        ipHelper.Setup(x => x.ObtenerDireccionIP(It.IsAny<HttpContext>())).Returns("10.0.0.10");

        var controller = new ReemplazoPdfController(
            claimValidationService,
            currentUserService,
            service,
            annotatedService,
            uploadService,
            ipHelper.Object,
            Mock.Of<ILogger<ReemplazoPdfController>>());

        var httpContext = new DefaultHttpContext();

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        return controller;
    }
}
