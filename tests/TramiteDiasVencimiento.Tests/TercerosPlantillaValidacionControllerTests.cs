using DocuArchi.Api.Controllers.Radicacion.PlantillaRadicado;
using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using MiApp.Services.Service.Seguridad.Autorizacion.Claims;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaValidacionControllerTests
{
    [Fact]
    public async Task ObtenerFormulario_CuandoClaimFalta_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                ClaimValue = null,
                Response = new AppResponses<string> { success = false, message = "sin alias", data = string.Empty }
            });

        var controller = CrearController(claim, new Mock<ITercerosPlantillaValidacionService>());

        var result = await controller.ObtenerFormulario(new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task ObtenerFormulario_CuandoServiceOk_RetornaOk()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var service = new Mock<ITercerosPlantillaValidacionService>();
        service.Setup(x => x.ObtenerFormularioAsync(
                It.IsAny<TerceroFormularioRequestDto>(),
                "DA",
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.Is<TerceroPermisosDto>(p => p.PuedeAdicionar && !p.PuedeEditar && !p.PuedeEliminar)))
            .ReturnsAsync(new AppResponses<TerceroFormularioResponseDto>
            {
                success = true,
                message = "YES",
                data = new TerceroFormularioResponseDto
                {
                    IdScript = 794,
                    NombrePlantillaValidacion = "destinatario_externo",
                    CampoPrimaryKey = "id_Dest_Ext"
                },
                errors = Array.Empty<object>()
            });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroAdicionar)).Returns(true);

        var controller = CrearController(claim, service, currentUser);

        var result = await controller.ObtenerFormulario(new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TerceroFormularioResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(794, payload.data.IdScript);
    }

    [Fact]
    public async Task AutocompleteCampo_CuandoClaimFalta_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = false,
                ClaimValue = null,
                Response = new AppResponses<string> { success = false, message = "sin alias", data = string.Empty }
            });

        var controller = CrearController(claim, new Mock<ITercerosPlantillaValidacionService>());

        var result = await controller.AutocompleteCampo(new TerceroCampoAutocompleteRequestDto
        {
            IdScript = 794,
            NombreCampo = "NOMBRE",
            TextoBuscado = "AC"
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task AutocompleteCampo_CuandoServiceOk_RetornaContratoDominio()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroAdicionar)).Returns(true);
        currentUser.SetupGet(x => x.UsuarioIdInt).Returns(7);

        var service = new Mock<ITercerosPlantillaValidacionService>();
        service.Setup(x => x.AutocompleteCampoAsync(
                It.IsAny<TerceroCampoAutocompleteRequestDto>(),
                "DA",
                It.IsAny<string>(),
                7))
            .ReturnsAsync(new AppResponses<List<TerceroCampoAutocompleteOptionDto>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new TerceroCampoAutocompleteOptionDto { IdValue = "ACME", TexValue = "ACME" }
                ],
                errors = Array.Empty<object>()
            });

        var controller = CrearController(claim, service, currentUser);

        var result = await controller.AutocompleteCampo(new TerceroCampoAutocompleteRequestDto
        {
            IdScript = 794,
            NombreCampo = "NOMBRE",
            TextoBuscado = "AC"
        });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<List<TerceroCampoAutocompleteOptionDto>>>(ok.Value);
        Assert.True(payload.success);
        Assert.Single(payload.data);
        Assert.Equal("ACME", payload.data[0].TexValue);
    }

    [Fact]
    public async Task AutocompleteCampo_CuandoNoTienePermisosTercero_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var service = new Mock<ITercerosPlantillaValidacionService>();
        var currentUser = new Mock<ICurrentUserService>();

        var controller = CrearController(claim, service, currentUser);

        var result = await controller.AutocompleteCampo(new TerceroCampoAutocompleteRequestDto
        {
            IdScript = 794,
            NombreCampo = "NOMBRE",
            TextoBuscado = "AC"
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        service.Verify(x => x.AutocompleteCampoAsync(
            It.IsAny<TerceroCampoAutocompleteRequestDto>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerPaisesUbicacion_CuandoServiceOk_RetornaOpciones()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroAdicionar)).Returns(true);
        currentUser.SetupGet(x => x.UsuarioIdInt).Returns(7);

        var ubicacionService = new Mock<ITercerosPlantillaUbicacionService>();
        ubicacionService.Setup(x => x.ObtenerPaisesAsync(794, "DA", It.IsAny<string>(), 7))
            .ReturnsAsync(new AppResponses<List<TerceroCampoOpcionDto>>
            {
                success = true,
                message = "OK",
                data = [new TerceroCampoOpcionDto { Id = 1, Valor = "Colombia" }],
                errors = Array.Empty<object>()
            });

        var controller = CrearController(
            claim,
            new Mock<ITercerosPlantillaValidacionService>(),
            currentUser,
            ubicacionService);

        var result = await controller.ObtenerPaisesUbicacion(794);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<List<TerceroCampoOpcionDto>>>(ok.Value);
        Assert.True(payload.success);
        Assert.Single(payload.data);
        Assert.Equal("Colombia", payload.data[0].Valor);
    }

    [Fact]
    public async Task Crear_CuandoPermisoFalta_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroAdicionar)).Returns(false);

        var controller = CrearController(claim, new Mock<ITercerosPlantillaValidacionService>(), currentUser);

        var result = await controller.Crear(new TerceroGuardarRequestDto
        {
            IdScript = 794,
            Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123" }
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Crear_CuandoServiceOk_RetornaOk()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroAdicionar)).Returns(true);
        currentUser.SetupGet(x => x.UsuarioIdInt).Returns(7);

        var service = new Mock<ITercerosPlantillaValidacionService>();
        service.Setup(x => x.CrearAsync(
                It.IsAny<TerceroGuardarRequestDto>(),
                "DA",
                It.IsAny<string>(),
                7))
            .ReturnsAsync(new AppResponses<TerceroOperacionResponseDto>
            {
                success = true,
                message = "OK",
                data = new TerceroOperacionResponseDto
                {
                    IdScript = 794,
                    IdRegistro = 10,
                    RowTom = new TerceroRowTomDto { IdValue = 10, TexValue = "123 | ACME" }
                },
                errors = Array.Empty<object>()
            });

        var controller = CrearController(claim, service, currentUser);

        var result = await controller.Crear(new TerceroGuardarRequestDto
        {
            IdScript = 794,
            Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME" }
        });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TerceroOperacionResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(10, payload.data.IdRegistro);
    }

    [Fact]
    public async Task Actualizar_CuandoPermisoFalta_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroEditar)).Returns(false);

        var controller = CrearController(claim, new Mock<ITercerosPlantillaValidacionService>(), currentUser);

        var result = await controller.Actualizar(10, new TerceroActualizarRequestDto
        {
            IdScript = 794,
            Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123" }
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Actualizar_CuandoServiceOk_RetornaOk()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroEditar)).Returns(true);
        currentUser.SetupGet(x => x.UsuarioIdInt).Returns(7);

        var service = new Mock<ITercerosPlantillaValidacionService>();
        service.Setup(x => x.ActualizarAsync(
                10,
                It.IsAny<TerceroActualizarRequestDto>(),
                "DA",
                It.IsAny<string>(),
                7))
            .ReturnsAsync(new AppResponses<TerceroOperacionResponseDto>
            {
                success = true,
                message = "OK",
                data = new TerceroOperacionResponseDto
                {
                    IdScript = 794,
                    IdRegistro = 10,
                    RowTom = new TerceroRowTomDto { IdValue = 10, TexValue = "123 | ACME EDITADO" }
                },
                errors = Array.Empty<object>()
            });

        var controller = CrearController(claim, service, currentUser);

        var result = await controller.Actualizar(10, new TerceroActualizarRequestDto
        {
            IdScript = 794,
            Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME EDITADO" }
        });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TerceroOperacionResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(10, payload.data.IdRegistro);
    }

    [Fact]
    public async Task Eliminar_CuandoPermisoFalta_RetornaBadRequest()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroEliminar)).Returns(false);

        var controller = CrearController(claim, new Mock<ITercerosPlantillaValidacionService>(), currentUser);

        var result = await controller.Eliminar(10, new TerceroEliminarRequestDto { IdScript = 794 });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Eliminar_CuandoServiceOk_RetornaOk()
    {
        var claim = new Mock<IClaimValidationService>();
        claim.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.HasPermission(DocuArchiRAClaims.TerceroEliminar)).Returns(true);
        currentUser.SetupGet(x => x.UsuarioIdInt).Returns(7);

        var service = new Mock<ITercerosPlantillaValidacionService>();
        service.Setup(x => x.EliminarAsync(
                10,
                It.IsAny<TerceroEliminarRequestDto>(),
                "DA",
                It.IsAny<string>(),
                7))
            .ReturnsAsync(new AppResponses<TerceroOperacionResponseDto>
            {
                success = true,
                message = "OK",
                data = new TerceroOperacionResponseDto
                {
                    IdScript = 794,
                    IdRegistro = 10,
                    RowTom = new TerceroRowTomDto { IdValue = 10, TexValue = "123 | ACME" }
                },
                errors = Array.Empty<object>()
            });

        var controller = CrearController(claim, service, currentUser);

        var result = await controller.Eliminar(10, new TerceroEliminarRequestDto { IdScript = 794 });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<TerceroOperacionResponseDto>>(ok.Value);
        Assert.True(payload.success);
        Assert.Equal(10, payload.data.IdRegistro);
        Assert.Equal("123 | ACME", payload.data.RowTom.TexValue);
    }

    private static TercerosPlantillaValidacionController CrearController(
        Mock<IClaimValidationService> claim,
        Mock<ITercerosPlantillaValidacionService> service,
        Mock<ICurrentUserService>? currentUser = null,
        Mock<ITercerosPlantillaUbicacionService>? ubicacionService = null)
    {
        var currentUserMock = currentUser ?? new Mock<ICurrentUserService>();
        var permissionService = new TercerosPlantillaValidacionPermissionService(currentUserMock.Object);

        var controller = new TercerosPlantillaValidacionController(
            claim.Object,
            service.Object,
            permissionService,
            currentUserMock.Object,
            NullLogger<TercerosPlantillaValidacionController>.Instance,
            ubicacionService?.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                TraceIdentifier = "req-controller-332"
            }
        };

        return controller;
    }
}
