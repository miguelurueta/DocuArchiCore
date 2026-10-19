using DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
        current.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(22);
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetUserPrimaryAreaAsync(22, "DA")).ReturnsAsync(new UserPrimaryAreaRow { IdArea = 10, IdOrganigrama = 7, EstadoArea = 1, EstadoPublicoArea = 1 });
        repository.Setup(x => x.GetAuthorizedAreaIdsAsync(22, 7, "DA")).ReturnsAsync([10, 11]);

        var result = await new InstrumentoArchivisticoScopePolicy(current.Object, repository.Object).ResolveAsync("DA");

        Assert.False(result.EsGlobal);
        Assert.Equal(7, result.IdOrganigrama);
        Assert.Equal("AREAS_AUTORIZADAS", result.ScopeEfectivo);
        Assert.Equal([10, 11], result.AuthorizedAreaIds);
        repository.Verify(x => x.GetUserPrimaryAreaAsync(22, "DA"), Times.Once);
    }

    [Fact]
    public async Task NoManager_SinOrganigramaActivo_FallaDeFormaControlada()
    {
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.HasPermission(It.IsAny<string>())).Returns(false);
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetUserPrimaryAreaAsync(It.IsAny<int>(), "DA")).ReturnsAsync((UserPrimaryAreaRow?)null);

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
        var controller = new InstrumentosArchivisticosController(service.Object, Mock.Of<IInstrumentoArchivisticoCicloService>(), current.Object, Mock.Of<ILogger<InstrumentosArchivisticosController>>())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = await controller.GetById(0);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
    }

    [Fact]
    public async Task ListSeriesAsync_Manager_FiltraAreaSolicitada_YMapeaContrato()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(5, "DA")).ReturnsAsync(Row(5, 1, 7, 1));
        repository.Setup(x => x.ListForCreationAsync(7, 10, "DA")).ReturnsAsync([Row(5, 1, 7, 1)]);
        repository.Setup(x => x.ListSeriesAsync(5, 10, null, "DA")).ReturnsAsync(
        [
            SeriesRow(1, 10, 5, 10, 1),
            SeriesRow(2, 20, 5, 10, 0)
        ]);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(true, null, "GLOBAL"));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSeriesAsync(5, 10, "DA", "req-series-manager");

        Assert.True(response.success);
        Assert.Equal([10, 10], response.data.Select(x => x.IdArea));
        Assert.Equal(["10", "20"], response.data.Select(x => x.CodigoSerie));
        Assert.Equal([true, false], response.data.Select(x => x.Seleccionable));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task ListSeriesAsync_Restringido_AplicaMismasAreasATrdYTvd(int tipoInstrumento)
    {
        var areas = new[] { 10, 11 };
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(5, "DA")).ReturnsAsync(Row(5, tipoInstrumento, 7, 1));
        repository.Setup(x => x.ListForCreationAsync(7, 10, "DA")).ReturnsAsync([Row(5, 1, 7, 1)]);
        repository.Setup(x => x.ListSeriesAsync(5, 10, areas, "DA")).ReturnsAsync([SeriesRow(1, 7, 5, 10, 1)]);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "AREAS_AUTORIZADAS", areas));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSeriesAsync(5, 10, "DA", $"req-{tipoInstrumento}");

        Assert.True(response.success);
        Assert.Single(response.data);
        repository.Verify(x => x.ListSeriesAsync(5, 10, areas, "DA"), Times.Once);
    }

    [Fact]
    public async Task Repository_ListSeries_UsaInstrumentoYAreasComoParametros()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoArchivisticoSerieRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(value => captured = value)
            .ReturnsAsync(new QueryResult<InstrumentoArchivisticoSerieRow> { Success = true, Data = [] });

        await new InstrumentoArchivisticoRepository(engine.Object).ListSeriesAsync(5, [10, 11], "DA");

        Assert.NotNull(captured);
        Assert.Equal(5, captured.Filters["Ra_registro_instrumento_archivistico_id_instrumento"]);
        Assert.Equal([10, 11], Assert.IsType<int[]>(captured.RawParameters["AuthorizedAreaIds"]));
        Assert.Contains("IN @AuthorizedAreaIds", Assert.Single(captured.RawConditions));
    }

    [Fact]
    public void ListSeries_ContratoAceptaAreaYValidaSuAlcanceEnServidor()
    {
        var method = typeof(InstrumentosArchivisticosController).GetMethod(nameof(InstrumentosArchivisticosController.ListSeries));
        Assert.NotNull(method);
        Assert.Equal(2, method!.GetParameters().Length);
        Assert.Equal("areaId", method.GetParameters()[1].Name);
        var parameter = method.GetParameters()[0];
        Assert.Equal("idInstrumento", parameter.Name);
        Assert.Equal(typeof(int), parameter.ParameterType);
        var serviceMethod = typeof(IInstrumentoArchivisticoQueryService).GetMethod(nameof(IInstrumentoArchivisticoQueryService.ListSeriesAsync));
        Assert.NotNull(serviceMethod);
        Assert.Contains(serviceMethod!.GetParameters(), x => x.Name == "idArea");

        var dtoProperties = typeof(InstrumentoArchivisticoSerieDto).GetProperties().ToDictionary(x => x.Name, x => x.PropertyType);
        Assert.Equal(typeof(int), dtoProperties[nameof(InstrumentoArchivisticoSerieDto.IdSerie)]);
        Assert.Equal(typeof(string), dtoProperties[nameof(InstrumentoArchivisticoSerieDto.CodigoSerie)]);
        Assert.Equal(typeof(string), dtoProperties[nameof(InstrumentoArchivisticoSerieDto.NombreSerie)]);
        Assert.Equal(typeof(int), dtoProperties[nameof(InstrumentoArchivisticoSerieDto.IdInstrumento)]);
        Assert.Equal(typeof(int?), dtoProperties[nameof(InstrumentoArchivisticoSerieDto.IdArea)]);
        Assert.Equal(typeof(bool), dtoProperties[nameof(InstrumentoArchivisticoSerieDto.Seleccionable)]);
    }

    [Fact]
    public async Task Repository_AreasAutorizadas_UnePrincipalYAdicionales_DeduplicaYLimitaOrganigrama()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine.SetupSequence(x => x.GetAllAsync<UserAreaRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<UserAreaRow> { Success = true, Data = [new() { IdArea = 10 }] })
            .ReturnsAsync(new QueryResult<UserAreaRow> { Success = true, Data = [new() { IdArea = 10 }, new() { IdArea = 11 }, new() { IdArea = 99 }] })
            .ReturnsAsync(new QueryResult<UserAreaRow> { Success = true, Data = [new() { IdArea = 10 }, new() { IdArea = 11 }] });

        var result = await new InstrumentoArchivisticoRepository(engine.Object)
            .GetAuthorizedAreaIdsAsync(22, 7, "DA");

        Assert.Equal([10, 11], result);
    }

    [Fact]
    public async Task Repository_ListSeries_Manager_NoAgregaFiltroDeArea()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoArchivisticoSerieRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => captured = x)
            .ReturnsAsync(new QueryResult<InstrumentoArchivisticoSerieRow> { Success = true, Data = [] });

        await new InstrumentoArchivisticoRepository(engine.Object).ListSeriesAsync(5, null, "DA");

        Assert.NotNull(captured);
        Assert.Empty(captured.RawConditions);
        Assert.Empty(captured.RawParameters);
    }

    [Fact]
    public async Task ListSeriesAsync_IdInvalido_NoConsultaDependencias()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>(MockBehavior.Strict);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>(MockBehavior.Strict);

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSeriesAsync(0, 10, "DA", "req-invalid-series");

        Assert.False(response.success);
        Assert.Equal(InstrumentoArchivisticoErrorCatalog.IdInvalid, Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        repository.VerifyNoOtherCalls();
        policy.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ListSeriesAsync_InstrumentoFueraDelOrganigrama_Retorna404()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(5, "DA")).ReturnsAsync(Row(5, 1, 8, 1));
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "AREAS_AUTORIZADAS", [10]));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSeriesAsync(5, 10, "DA", "req-outside");

        Assert.False(response.success);
        Assert.Equal(InstrumentoArchivisticoErrorCatalog.NotFound, Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        repository.Verify(x => x.ListSeriesAsync(It.IsAny<int>(), It.IsAny<IReadOnlyCollection<int>?>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ListSeriesAsync_AutorizadoSinCoincidencias_RetornaListaVacia()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(5, "DA")).ReturnsAsync(Row(5, 2, 7, 1));
        repository.Setup(x => x.ListForCreationAsync(7, 10, "DA")).ReturnsAsync([Row(5, 1, 7, 1)]);
        repository.Setup(x => x.ListSeriesAsync(5, 10, It.IsAny<IReadOnlyCollection<int>>(), "DA")).ReturnsAsync([]);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "AREAS_AUTORIZADAS", [10]));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSeriesAsync(5, 10, "DA", "req-empty");

        Assert.True(response.success);
        Assert.Empty(response.data);
    }

    [Fact]
    public async Task ListSeriesAsync_ErrorRepository_NoExponeDetalleTecnico()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(5, "DA")).ReturnsAsync(Row(5, 1, 7, 1));
        repository.Setup(x => x.ListForCreationAsync(7, 10, "DA")).ReturnsAsync([Row(5, 1, 7, 1)]);
        repository.Setup(x => x.ListSeriesAsync(5, 10, null, "DA"))
            .ThrowsAsync(new InvalidOperationException("SELECT password=secret C:\\private\\series.sql at Demo.Run()"));
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(true, null, "GLOBAL"));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSeriesAsync(5, 10, "DA", "req-safe-series");
        var json = System.Text.Json.JsonSerializer.Serialize(response);

        Assert.False(response.success);
        Assert.Contains(InstrumentoArchivisticoErrorCatalog.SeriesListFailed, json);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SELECT", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void SubSeriesDto_ExponeContratoJsonExacto()
    {
        var dto = new InstrumentoArchivisticoSubSerieDto
        {
            IdSubSerie = 31,
            CodigoSubSerie = "01.02",
            NombreSubSerie = "Contratos",
            IdSerie = 20,
            IdInstrumento = 10,
            Seleccionable = true
        };

        using var json = System.Text.Json.JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(dto));
        var properties = json.RootElement.EnumerateObject().Select(x => x.Name).Order().ToArray();

        Assert.Equal([
            "codigoSubSerie", "idInstrumento", "idSerie", "idSubSerie", "nombreSubSerie", "seleccionable"
        ], properties);
    }

    [Fact]
    public async Task ListSubSeriesAsync_MapeaCodigoFallbackEstadoYTotal()
    {
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(10, "DA")).ReturnsAsync(Row(10, 1, 7, 1));
        repository.Setup(x => x.GetSeriesAsync(10, 20, null, "DA"))
            .ReturnsAsync(SeriesRow(20, 2, 10, 5, 1));
        repository.Setup(x => x.ListForCreationAsync(7, 5, "DA")).ReturnsAsync([Row(10, 1, 7, 1)]);
        repository.Setup(x => x.ListSubSeriesAsync(10, 20, "DA")).ReturnsAsync([
            new InstrumentoArchivisticoSubSerieRow { IdSubSerie = 31, ConsecutivoSubSerie = 3, CodigoArbitrario = " A-3 ", NombreSubSerie = "Activa", IdSerie = 20, IdInstrumento = 10, EstadoSubSerie = 1, EstadoPublicoSubSerie = 1 },
            new InstrumentoArchivisticoSubSerieRow { IdSubSerie = 32, ConsecutivoSubSerie = 4, CodigoArbitrario = " ", NombreSubSerie = "No pública", IdSerie = 20, IdInstrumento = 10, EstadoSubSerie = 1, EstadoPublicoSubSerie = 0 }
        ]);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(true, null, "GLOBAL"));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSubSeriesAsync(10, 20, "DA", "req-subseries");

        Assert.True(response.success);
        Assert.Equal(["A-3", "4"], response.data.Select(x => x.CodigoSubSerie));
        Assert.Equal([true, false], response.data.Select(x => x.Seleccionable));
        Assert.Equal(2, response.meta?.Total);
    }

    [Fact]
    public async Task ListSubSeriesAsync_SerieFueraDeAreas_Retorna404SinListar()
    {
        var areas = new[] { 11 };
        var repository = new Mock<IInstrumentoArchivisticoRepository>();
        repository.Setup(x => x.GetByIdAsync(10, "DA")).ReturnsAsync(Row(10, 2, 7, 1));
        repository.Setup(x => x.GetSeriesAsync(10, 20, areas, "DA"))
            .ReturnsAsync((InstrumentoArchivisticoSerieRow?)null);
        var policy = new Mock<IInstrumentoArchivisticoScopePolicy>();
        policy.Setup(x => x.ResolveAsync("DA"))
            .ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "AREAS_AUTORIZADAS", areas));

        var response = await new InstrumentoArchivisticoQueryService(repository.Object, policy.Object)
            .ListSubSeriesAsync(10, 20, "DA", "req-denied");

        Assert.False(response.success);
        Assert.Equal(InstrumentoArchivisticoErrorCatalog.SeriesNotFound,
            Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        repository.Verify(x => x.ListSubSeriesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Repository_SubSeries_UsaRelacionCompletaYOrdenPorNombre()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoArchivisticoSubSerieRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => captured = x)
            .ReturnsAsync(new QueryResult<InstrumentoArchivisticoSubSerieRow> { Success = true, Data = [] });

        await new InstrumentoArchivisticoRepository(engine.Object).ListSubSeriesAsync(10, 20, "DA");

        Assert.Equal("subseries_documentales", captured!.TableName);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.Equal(10, captured.Filters["Ra_registro_instrumento_archivistico_id_instrumento"]);
        Assert.Equal(20, captured.Filters["Series_Documentales_Id_Series"]);
        Assert.Equal(["Nombre_Subserie", "Id_SubSeries"], captured.OrderByFields.Select(x => x.Column));
        Assert.All(captured.OrderByFields, field => Assert.Equal("ASC", field.Direction));
    }

    [Fact]
    public void ListSubSeries_ContratoUsaRutaCanonicaYEstadosCompletos()
    {
        var method = typeof(InstrumentosArchivisticosController)
            .GetMethod(nameof(InstrumentosArchivisticosController.ListSubSeries));

        Assert.NotNull(method);
        Assert.Equal(["idInstrumento", "idSerie"], method!.GetParameters().Select(x => x.Name));
        var route = Assert.IsType<HttpGetAttribute>(method.GetCustomAttributes(typeof(HttpGetAttribute), false).Single());
        Assert.Equal("{idInstrumento:int}/series/{idSerie:int}/subseries", route.Template);
        var statuses = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), false)
            .Cast<ProducesResponseTypeAttribute>().Select(x => x.StatusCode).Order().ToArray();
        Assert.Equal([200, 400, 401, 403, 404, 500], statuses);
    }

    [Fact]
    public void DependencyInjection_RegistraGrafoDeInstrumentos()
    {
        var services = new ServiceCollection();
        services.AddInstrumentosArchivisticos(new ConfigurationBuilder().Build());

        Assert.Contains(services, x => x.ServiceType == typeof(IInstrumentoArchivisticoRepository) && x.ImplementationType == typeof(InstrumentoArchivisticoRepository));
        Assert.Contains(services, x => x.ServiceType == typeof(IInstrumentoArchivisticoScopePolicy) && x.ImplementationType == typeof(InstrumentoArchivisticoScopePolicy));
        Assert.Contains(services, x => x.ServiceType == typeof(IInstrumentoArchivisticoQueryService) && x.ImplementationType == typeof(InstrumentoArchivisticoQueryService));
    }

    [Fact]
    public async Task ListSeries_ObservabilidadIncluyeCamposPermitidosSinSecretos()
    {
        var service = new Mock<IInstrumentoArchivisticoQueryService>();
        service.Setup(x => x.ListSeriesAsync(9, 10, "DA", "req-observe")).ReturnsAsync(new AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>
        {
            success = true, message = "OK", data = [], errors = [], meta = new AppMeta { Status = "success", RequestId = "req-observe" }
        });
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.ResolveAliasOrThrow()).Returns("DA");
        current.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(136);
        var logger = new Mock<ILogger<InstrumentosArchivisticosController>>();
        var controller = new InstrumentosArchivisticosController(service.Object, Mock.Of<IInstrumentoArchivisticoCicloService>(), current.Object, logger.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { TraceIdentifier = "req-observe" } }
        };

        await controller.ListSeries(9, 10);

        logger.Verify(x => x.Log(
            LogLevel.Information,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((state, _) =>
                state.ToString()!.Contains("req-observe") &&
                state.ToString()!.Contains("136") &&
                state.ToString()!.Contains("completed") &&
                state.ToString()!.Contains("NONE") &&
                !state.ToString()!.Contains("DA") &&
                !state.ToString()!.Contains("password", StringComparison.OrdinalIgnoreCase)),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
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

    private static InstrumentoArchivisticoSerieRow SeriesRow(int id, int code, int instrument, int area, int active) => new()
    {
        IdSerie = id,
        ConsecutivoSerie = code,
        NombreSerie = $"Serie {id}",
        IdInstrumento = instrument,
        IdArea = area,
        EstadoPublicoSerie = active
    };
}
