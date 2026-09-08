using DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta;
using MiApp.DTOs.DTOs.Common;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class DocumentosAdjuntosRespuestaControllerTests
{
    [Fact]
    public async Task Get_CuandoServiceRetornaDatos_RetornaOkConContratoPaginado()
    {
        var claimValidation = Claims("WF", "77");
        var service = new Mock<IServiceSolicitaDocumentosAdjuntosRespuestaRadicado>();
        service.Setup(s => s.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
                2200466700018,
                77,
                "WF",
                It.Is<DocumentoAdjuntoRespuestaRadicadoQueryDto>(q =>
                    q.Page == 2 &&
                    q.PageSize == 10 &&
                    q.SortField == "nombreArchivo" &&
                    q.SortDir == "ASC" &&
                    q.IncludeTotal)))
            .ReturnsAsync(new AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>
            {
                success = true,
                message = "YES",
                data = new DocumentoAdjuntoRespuestaRadicadoListDto
                {
                    IdRespuestaRadicado = 2200466700018,
                    Page = 2,
                    PageSize = 10,
                    TotalRecords = 1,
                    Items =
                    [
                        new DocumentoAdjuntoRespuestaRadicadoItemDto
                        {
                            IdAnexoRespuesta = 5,
                            IdRespuestaRadicado = 2200466700018,
                            IdImagen = 10,
                            Gabinete = "G",
                            NombreArchivo = "a.pdf",
                            TipoAdjunto = "AnexoRespuesta",
                            PermiteVisualizar = true,
                            PermiteEliminar = true
                        }
                    ]
                },
                meta = new AppMeta { Status = "success", Total = 1, Page = 2, PageSize = 10 },
                errors = []
            });

        var controller = Create(claimValidation, service);

        var result = await controller.Get(2200466700018, 2, 10, "nombreArchivo", "ASC", true);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>>(ok.Value);
        Assert.Equal(1, payload.data.TotalRecords);
        var item = Assert.Single(payload.data.Items);
        Assert.Equal("a.pdf", item.NombreArchivo);
    }

    [Fact]
    public async Task Get_CuandoServiceRetornaForbidden_Retorna403()
    {
        var claimValidation = Claims("WF", "77");
        var service = new Mock<IServiceSolicitaDocumentosAdjuntosRespuestaRadicado>();
        service.Setup(s => s.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
                It.IsAny<long>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<DocumentoAdjuntoRespuestaRadicadoQueryDto>()))
            .ReturnsAsync(new AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>
            {
                success = false,
                message = "Usuario sin acceso a la respuesta radicada",
                data = new DocumentoAdjuntoRespuestaRadicadoListDto(),
                meta = new AppMeta { Status = "forbidden" },
                errors = []
            });

        var controller = Create(claimValidation, service);

        var result = await controller.Get(10);

        var status = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, status.StatusCode);
    }

    [Fact]
    public async Task Get_CuandoUsuarioIdNoEsNumerico_RetornaBadRequest()
    {
        var claimValidation = Claims("WF", "abc");
        var service = new Mock<IServiceSolicitaDocumentosAdjuntosRespuestaRadicado>();
        var controller = Create(claimValidation, service);

        var result = await controller.Get(10);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        service.Verify(s => s.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(
            It.IsAny<long>(),
            It.IsAny<int>(),
            It.IsAny<string>(),
            It.IsAny<DocumentoAdjuntoRespuestaRadicadoQueryDto>()), Times.Never);
    }

    private static Mock<IClaimValidationService> Claims(string alias, string usuarioId)
    {
        var claimValidation = new Mock<IClaimValidationService>();
        claimValidation.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias, Response = null });
        claimValidation.Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = usuarioId, Response = null });
        return claimValidation;
    }

    private static DocumentosAdjuntosRespuestaController Create(
        Mock<IClaimValidationService> claimValidation,
        Mock<IServiceSolicitaDocumentosAdjuntosRespuestaRadicado> service)
    {
        var logger = new Mock<ILogger<DocumentosAdjuntosRespuestaController>>();
        return new DocumentosAdjuntosRespuestaController(claimValidation.Object, service.Object, logger.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
    }
}
