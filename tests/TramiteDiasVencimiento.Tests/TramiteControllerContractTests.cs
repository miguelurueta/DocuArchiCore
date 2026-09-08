using DocuArchi.Api.Controllers.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TramiteControllerContractTests
{
    [Fact]
    public async Task ApListaRadicadosPendientes_CuandoClaimsValidosYServiceOk_RetornaOkConTablaDinamica()
    {
        var claimService = BuildClaimService("DA", "10");
        var listaService = new Mock<IListaRadicadosPendientesService>();
        listaService
            .Setup(s => s.SolicitaListaRadicadosPendientes(10, "DA"))
            .ReturnsAsync(new AppResponses<DynamicUiTableDto>
            {
                success = true,
                message = "OK",
                data = new DynamicUiTableDto
                {
                    TableId = "lista-radicados-pendientes",
                    Rows =
                    [
                        new UiRowDto
                        {
                            Id = "1",
                            Values = new Dictionary<string, object?>
                            {
                                ["id_estado_radicado"] = 1L
                            }
                        }
                    ]
                },
                errors = []
            });

        var controller = BuildController(claimService.Object, listaService.Object);

        var result = await controller.ApListaRadicadosPendientes();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<DynamicUiTableDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.NotNull(payload.data);
        Assert.Equal("lista-radicados-pendientes", payload.data.TableId);
    }

    [Fact]
    public async Task ApListaRadicadosPendientes_CuandoFaltaAliasClaim_RetornaBadRequest()
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                ClaimValue = null,
                Response = new AppResponses<string> { success = false, message = "sin alias", data = string.Empty }
            });

        var controller = BuildController(claimService.Object, Mock.Of<IListaRadicadosPendientesService>());

        var result = await controller.ApListaRadicadosPendientes();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task ApListaRadicadosPendientes_Post_CuandoClaimsValidos_DelegaRequestAppTable()
    {
        var claimService = BuildClaimService("DA", "10");
        var listaService = new Mock<IListaRadicadosPendientesService>();
        var request = new DynamicUiTableQueryRequestDto
        {
            Page = 2,
            PageSize = 10,
            Search = "RAD",
            SortField = "tramite",
            SortDir = "asc"
        };

        listaService
            .Setup(s => s.SolicitaListaRadicadosPendientes(10, "DA", request))
            .ReturnsAsync(new AppResponses<DynamicUiTableDto>
            {
                success = true,
                message = "OK",
                data = new DynamicUiTableDto
                {
                    TableId = "lista-radicados-pendientes",
                    Pagination = new PaginationDto
                    {
                        Page = 2,
                        PageSize = 10,
                        Total = 25
                    }
                },
                errors = []
            });

        var controller = BuildController(claimService.Object, listaService.Object);

        var result = await controller.ApListaRadicadosPendientes(request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<DynamicUiTableDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(25, payload.data.Pagination!.Total);
        listaService.Verify(s => s.SolicitaListaRadicadosPendientes(10, "DA", request), Times.Once);
    }

    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoFechaBaseViene_DelegaAlServiceConFechaBase()
    {
        var claimService = BuildClaimService("DA", "10");
        var fechaBase = new DateTime(2026, 7, 16);
        var fechaService = new Mock<IFechaLimiteRespuestaService>();
        fechaService
            .Setup(s => s.SolicitaFechaLimiteRespuesta(200, "DA", fechaBase))
            .ReturnsAsync(new AppResponses<FechaLimiteRespuestaDto>
            {
                success = true,
                message = "OK",
                data = new FechaLimiteRespuestaDto
                {
                    IdTipoTramite = 200,
                    IdPlantilla = 100,
                    DiasVencimiento = 1,
                    FechaLimiteRespuesta = "2026-07-17"
                },
                errors = []
            });

        var controller = BuildController(
            claimService.Object,
            Mock.Of<IListaRadicadosPendientesService>(),
            fechaService.Object);

        var result = await controller.SolicitaFechaLimiteRespuesta(200, fechaBase);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<FechaLimiteRespuestaDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal("2026-07-17", payload.data.FechaLimiteRespuesta);
        fechaService.Verify(s => s.SolicitaFechaLimiteRespuesta(200, "DA", fechaBase), Times.Once);
    }

    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoFechaBaseNoViene_ConservaCompatibilidad()
    {
        var claimService = BuildClaimService("DA", "10");
        var fechaService = new Mock<IFechaLimiteRespuestaService>();
        fechaService
            .Setup(s => s.SolicitaFechaLimiteRespuesta(200, "DA", null))
            .ReturnsAsync(new AppResponses<FechaLimiteRespuestaDto>
            {
                success = true,
                message = "OK",
                data = new FechaLimiteRespuestaDto
                {
                    IdTipoTramite = 200,
                    IdPlantilla = 100,
                    DiasVencimiento = 1,
                    FechaLimiteRespuesta = "2026-07-17"
                },
                errors = []
            });

        var controller = BuildController(
            claimService.Object,
            Mock.Of<IListaRadicadosPendientesService>(),
            fechaService.Object);

        var result = await controller.SolicitaFechaLimiteRespuesta(200);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<FechaLimiteRespuestaDto>>(ok.Value);
        Assert.True(payload.success);
        fechaService.Verify(s => s.SolicitaFechaLimiteRespuesta(200, "DA", null), Times.Once);
    }

    [Fact]
    public async Task ApListaRadicadosPendientes_CuandoUsuarioIdNoEsEntero_RetornaErrorSanitizadoConRequestId()
    {
        var claimService = BuildClaimService("DA", "abc");
        var controller = BuildController(claimService.Object, Mock.Of<IListaRadicadosPendientesService>());

        var result = await controller.ApListaRadicadosPendientes();

        var status = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, status.StatusCode);
        var payload = Assert.IsType<AppResponses<DynamicUiTableDto>>(status.Value);
        Assert.False(payload.success);
        Assert.Equal("Error inesperado al consultar radicados pendientes", payload.message);
        Assert.NotNull(payload.meta?.RequestId);
    }

    private static TramiteController BuildController(
        IClaimValidationService claimService,
        IListaRadicadosPendientesService listaService,
        IFechaLimiteRespuestaService? fechaLimiteRespuestaService = null)
        => new(
            claimService,
            Mock.Of<IFlujosRelacionadosTramiteService>(),
            Mock.Of<IRelacionTipoRestriccionService>(),
            Mock.Of<ITotalDiasVencimientoTramiteService>(),
            Mock.Of<IListaDiasFeriadosTramiteService>(),
            fechaLimiteRespuestaService ?? Mock.Of<IFechaLimiteRespuestaService>(),
            listaService);

    private static Mock<IClaimValidationService> BuildClaimService(string alias, string usuarioId)
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias });
        claimService
            .Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = usuarioId });
        return claimService;
    }
}
