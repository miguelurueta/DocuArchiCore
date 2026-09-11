using DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class InstrumentoArchivisticoScopeTests
{
    [Fact]
    public async Task Manager_ResuelveScopeGlobal_SinConsultarOrganigrama()
    {
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_MANAGER_GESTION)).Returns(true);
        var repository = new Mock<IInstrumentoArchivisticoRepository>(MockBehavior.Strict);

        var result = await new InstrumentoArchivisticoScopePolicy(current.Object, repository.Object).ResolveAsync("DA");

        Assert.True(result.EsGlobal);
        Assert.Null(result.IdOrganigrama);
        Assert.Equal("GLOBAL", result.ScopeEfectivo);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task NoManager_UsaOrganigramaActivoResueltoPorBackend()
    {
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_MANAGER_GESTION)).Returns(false);
        current.Setup(x => x.GetClaimValue("scope")).Returns("GLOBAL");
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetActiveOrganigramaAsync("DA")).ReturnsAsync(7);

        var result = await new InstrumentoArchivisticoScopePolicy(current.Object, repository.Object).ResolveAsync("DA");

        Assert.False(result.EsGlobal);
        Assert.Equal(7, result.IdOrganigrama);
        Assert.Equal("ORGANIGRAMA", result.ScopeEfectivo);
        repository.Verify(x => x.GetActiveOrganigramaAsync("DA"), Times.Once);
    }

    [Fact]
    public async Task NoManager_SinOrganigramaActivo_FallaDeFormaControlada()
    {
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.HasPermission(It.IsAny<string>())).Returns(false);
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetActiveOrganigramaAsync("DA")).ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            new InstrumentoArchivisticoScopePolicy(current.Object, repository.Object).ResolveAsync("DA"));
    }
}

public sealed class InstrumentoArchivisticoQueryTests
{
    [Fact]
    public async Task ListAsync_FiltraPorScopeBackend_YMapeaTrdTvdDesconocido()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.ListAsync(7, true, "DA")).ReturnsAsync(
        [
            Row(1, 1, 7, 1),
            Row(2, 2, 7, 1),
            Row(3, 99, 7, 1)
        ]);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "ORGANIGRAMA"));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListAsync(true, "DA", "req-list");

        Assert.True(response.success);
        Assert.Equal(["TRD", "TVD", "DESCONOCIDO"], response.data.Select(x => x.TipoInstrumento));
        Assert.All(response.data, item =>
        {
            Assert.True(item.Activo);
            Assert.Equal(7, item.IdOrganigrama);
            Assert.Equal("ORGANIGRAMA", item.ScopeEfectivo);
        });
    }

    [Fact]
    public async Task Repository_ListAsync_ConstruyeFiltrosSoloActivosYOrganigrama()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoArchivisticoRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(value => captured = value)
            .ReturnsAsync(new QueryResult<InstrumentoArchivisticoRow> { Success = true, Data = [] });

        await new InstrumentoArchivisticoRepository(engine.Object).ListAsync(7, true, "DA");

        Assert.NotNull(captured);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.Equal(1, captured.Filters["Estado_instrumento"]);
        Assert.Equal(7, captured.Filters["registro_organigrama_ID_ORGANIGRAMA"]);
    }

    [Fact]
    public async Task GetByIdAsync_IdInvalido_RetornaContrato400ConRequestId()
    {
        var service = BuildService();

        var response = await service.GetByIdAsync(0, "DA", "req-invalid");

        Assert.False(response.success);
        Assert.Equal("req-invalid", response.meta?.RequestId);
        Assert.Equal("invalid_request", response.meta?.Status);
        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Equal(InstrumentoArchivisticoErrorCatalog.IdInvalid, error.Code);
        Assert.Equal(400, InstrumentoArchivisticoErrorResponseFactory.ResolveHttpStatus(error.Code));
    }

    [Fact]
    public async Task GetByIdAsync_FueraDelOrganigrama_RetornaNotFoundSanitizado()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(8, "DA")).ReturnsAsync(Row(8, 1, 9, 1));
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "ORGANIGRAMA"));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .GetByIdAsync(8, "DA", "req-not-found");

        Assert.False(response.success);
        Assert.Equal("not_found", response.meta?.Status);
        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Equal(InstrumentoArchivisticoErrorCatalog.NotFound, error.Code);
        Assert.DoesNotContain("SELECT", System.Text.Json.JsonSerializer.Serialize(response), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RepositoryError_NoExponeSqlPasswordStackNiRuta()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.ListAsync(It.IsAny<int?>(), true, "DA"))
            .ThrowsAsync(new InvalidOperationException("SELECT * FROM users password=secret C:\\private\\db.sql at Demo.Run()"));
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(true, null, "GLOBAL"));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListAsync(true, "DA", "req-safe");
        var serialized = System.Text.Json.JsonSerializer.Serialize(response);

        Assert.False(response.success);
        Assert.Contains(InstrumentoArchivisticoErrorCatalog.ListFailed, serialized);
        Assert.DoesNotContain("SELECT", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("C:\\private", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Demo.Run", serialized, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Controller_IdInvalido_UsaHttp400()
    {
        var response = InstrumentoArchivisticoErrorResponseFactory.Build<InstrumentoArchivisticoDetalleDto>(
            InstrumentoArchivisticoErrorCatalog.IdInvalid, "req-controller");
        var service = new Mock<IInstrumentoArchivisticoQueryService>();
        service.Setup(x => x.GetByIdAsync(0, "DA", It.IsAny<string>())).ReturnsAsync(response);
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.ResolveAliasOrThrow()).Returns("DA");
        var controller = new InstrumentosArchivisticosController(service.Object, current.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = await controller.GetById(0);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
    }

    private static InstrumentoArchivisticoQueryService BuildService()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        return new InstrumentoArchivisticoQueryService(repository.Object, policy.Object);
    }

    private static InstrumentoArchivisticoRow Row(int id, int type, int organigrama, int active) => new()
    {
        IdInstrumento = id,
        NombreInstrumento = $"Instrumento {id}",
        IdTipoInstrumento = type,
        IdOrganigrama = organigrama,
        EstadoInstrumento = active,
        Descripcion = "Descripción"
    };
}
