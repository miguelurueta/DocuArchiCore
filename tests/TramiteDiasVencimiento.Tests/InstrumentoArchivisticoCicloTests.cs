using System.Text.Json;
using System.Text.Json.Serialization;
using DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class InstrumentoArchivisticoCicloTests
{
    [Fact]
    public void Dto_ExponeSoloCamposRespaldadosPorDatosReales()
    {
        var properties = typeof(CicloArchivoDto).GetProperties().ToDictionary(x => x.Name, x => x.PropertyType);

        Assert.Equal(5, properties.Count);
        Assert.Equal(typeof(int), properties[nameof(CicloArchivoDto.IdCiclo)]);
        Assert.Equal(typeof(string), properties[nameof(CicloArchivoDto.NombreCiclo)]);
        Assert.Equal(typeof(int), properties[nameof(CicloArchivoDto.IdInstrumento)]);
        Assert.Equal(typeof(int), properties[nameof(CicloArchivoDto.IdTipoInstrumento)]);
        Assert.Equal(typeof(string), properties[nameof(CicloArchivoDto.TipoInstrumento)]);
        Assert.DoesNotContain("Activo", properties.Keys);
        Assert.All(typeof(CicloArchivoDto).GetProperties(), property =>
            Assert.NotNull(property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false).SingleOrDefault()));
    }

    [Fact]
    public async Task Repository_ResuelveInstrumentoPorIdYAlias()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoArchivisticoCicloContextRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<InstrumentoArchivisticoCicloContextRow>
            {
                Success = true,
                Data = [new() { IdInstrumento = 8, IdTipoInstrumento = 2 }]
            });

        var result = await new InstrumentoArchivisticoCicloRepository(engine.Object).GetInstrumentAsync(8, "EMPRESA");

        Assert.NotNull(result);
        Assert.Equal(2, result.IdTipoInstrumento);
        Assert.Equal("ra_registro_instrumento_archivistico", captured!.TableName);
        Assert.Equal("EMPRESA", captured.DefaultAlias);
        Assert.Equal(8, captured.Filters["id_instrumento"]);
        Assert.Equal(1, captured.Limit);
    }

    [Fact]
    public async Task Repository_ListaCiclosConFiltroParametrizadoPorTipo()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoArchivisticoCicloRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<InstrumentoArchivisticoCicloRow> { Success = true, Data = [] });

        var result = await new InstrumentoArchivisticoCicloRepository(engine.Object).ListCyclesAsync(2, "EMPRESA");

        Assert.Empty(result);
        Assert.Equal("ra_de_tipos_ciclos_archivo", captured!.TableName);
        Assert.Equal("EMPRESA", captured.DefaultAlias);
        Assert.Equal(2, captured.Filters["estado_ciclo_archivo"]);
        Assert.Empty(captured.RawConditions);
        Assert.Empty(captured.RawParameters);
        Assert.Equal("Id_tipos_ciclo_archivo", Assert.Single(captured.OrderByFields).Column);
    }

    [Fact]
    public async Task Service_IdInvalido_Retorna400SinConsultarRepositorio()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>(MockBehavior.Strict);

        var response = await CreateService(repository.Object)
            .ListCyclesAsync(0, "EMPRESA", "req-400");

        AssertError(response, InstrumentoArchivisticoErrorCatalog.IdInvalid, "invalid_request", "req-400", 400);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Service_InstrumentoInexistente_Retorna404()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.GetInstrumentAsync(99, "EMPRESA"))
            .ReturnsAsync((InstrumentoArchivisticoCicloContextRow?)null);

        var response = await CreateService(repository.Object)
            .ListCyclesAsync(99, "EMPRESA", "req-404");

        AssertError(response, InstrumentoArchivisticoErrorCatalog.NotFound, "not_found", "req-404", 404);
        repository.Verify(x => x.ListCyclesAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData(1, "TRD")]
    [InlineData(2, "TVD")]
    public async Task Service_MapeaCiclosRealesConTipoResuelto(int idTipo, string tipo)
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.GetInstrumentAsync(5, "EMPRESA"))
            .ReturnsAsync(new InstrumentoArchivisticoCicloContextRow { IdInstrumento = 5, IdTipoInstrumento = idTipo });
        repository.Setup(x => x.ListCyclesAsync(idTipo, "EMPRESA"))
            .ReturnsAsync([new InstrumentoArchivisticoCicloRow { IdCiclo = 7, NombreCiclo = "Archivo Central" }]);

        var response = await CreateService(repository.Object)
            .ListCyclesAsync(5, "EMPRESA", $"req-{tipo}");

        Assert.True(response.success);
        var item = Assert.Single(response.data);
        Assert.Equal(7, item.IdCiclo);
        Assert.Equal("Archivo Central", item.NombreCiclo);
        Assert.Equal(5, item.IdInstrumento);
        Assert.Equal(idTipo, item.IdTipoInstrumento);
        Assert.Equal(tipo, item.TipoInstrumento);
        Assert.Equal(1, response.meta?.Total);
    }

    [Fact]
    public async Task Service_SinCiclos_Retorna200ConColeccionVacia()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.GetInstrumentAsync(10, "EMPRESA"))
            .ReturnsAsync(new InstrumentoArchivisticoCicloContextRow { IdInstrumento = 10, IdTipoInstrumento = 3 });
        repository.Setup(x => x.ListCyclesAsync(3, "EMPRESA")).ReturnsAsync([]);

        var response = await CreateService(repository.Object)
            .ListCyclesAsync(10, "EMPRESA", "req-empty");

        Assert.True(response.success);
        Assert.Empty(response.data);
        Assert.Equal(0, response.meta?.Total);
    }

    [Fact]
    public async Task Service_ErrorInfraestructura_Retorna500Sanitizado()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.GetInstrumentAsync(5, "EMPRESA"))
            .ThrowsAsync(new InvalidOperationException("SELECT password=secret C:\\private\\db.sql at Demo.Run()"));

        var response = await CreateService(repository.Object)
            .ListCyclesAsync(5, "EMPRESA", "req-500");
        var json = JsonSerializer.Serialize(response);

        AssertError(response, InstrumentoArchivisticoErrorCatalog.CyclesListFailed, "error", "req-500", 500);
        Assert.DoesNotContain("SELECT", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Service_InstrumentoFueraDelScope_Retorna404AntesDeConsultarCiclos()
    {
        var cycles = new Mock<IInstrumentoArchivisticoCicloRepository>(MockBehavior.Strict);
        var instruments = new Mock<IInstrumentoArchivisticoRepository>();
        instruments.Setup(x => x.GetByIdAsync(5, "EMPRESA"))
            .ReturnsAsync(new InstrumentoArchivisticoRow { IdInstrumento = 5, IdOrganigrama = 9 });
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(x => x.ResolveAsync("EMPRESA"))
            .ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "AREAS_AUTORIZADAS", [10]));

        var response = await new InstrumentoArchivisticoCicloService(cycles.Object, instruments.Object, scope.Object)
            .ListCyclesAsync(5, "EMPRESA", "req-hidden");

        AssertError(response, InstrumentoArchivisticoErrorCatalog.NotFound, "not_found", "req-hidden", 404);
        cycles.VerifyNoOtherCalls();
    }

    [Fact]
    public void Controller_ContratoEsGetAutorizadoYSoloAceptaIdInstrumento()
    {
        Assert.NotNull(typeof(InstrumentosArchivisticosController).GetCustomAttributes(typeof(AuthorizeAttribute), true).SingleOrDefault());
        var method = typeof(InstrumentosArchivisticosController).GetMethod(nameof(InstrumentosArchivisticosController.ListCycles));
        Assert.NotNull(method);
        var parameter = Assert.Single(method!.GetParameters());
        Assert.Equal("idInstrumento", parameter.Name);
        Assert.Equal(typeof(int), parameter.ParameterType);
        var route = Assert.IsType<HttpGetAttribute>(method.GetCustomAttributes(typeof(HttpGetAttribute), false).Single());
        Assert.Equal("{idInstrumento:int}/ciclos", route.Template);
        var statuses = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), false)
            .Cast<ProducesResponseTypeAttribute>().Select(x => x.StatusCode).Order().ToArray();
        Assert.Equal([200, 400, 401, 404, 500], statuses);
    }

    [Fact]
    public async Task Controller_PropagaAliasBackendYRetornaStatusDelContrato()
    {
        var cycles = new Mock<IInstrumentoArchivisticoCicloService>();
        cycles.Setup(x => x.ListCyclesAsync(0, "EMPRESA", "req-controller"))
            .ReturnsAsync(InstrumentoArchivisticoErrorResponseFactory.Build<List<CicloArchivoDto>>(
                InstrumentoArchivisticoErrorCatalog.IdInvalid, "req-controller"));
        var current = new Mock<ICurrentUserService>();
        current.Setup(x => x.ResolveAliasOrThrow()).Returns("EMPRESA");
        current.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(136);
        var controller = new InstrumentosArchivisticosController(
            Mock.Of<IInstrumentoArchivisticoQueryService>(), cycles.Object, current.Object,
            Mock.Of<ILogger<InstrumentosArchivisticosController>>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = "req-controller" }
            }
        };

        var result = await controller.ListCycles(0);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(400, objectResult.StatusCode);
        cycles.Verify(x => x.ListCyclesAsync(0, "EMPRESA", "req-controller"), Times.Once);
    }

    [Fact]
    public void DependencyInjection_RegistraRepositorioYServicioDeCiclos()
    {
        var services = new ServiceCollection();
        services.AddInstrumentosArchivisticos(new ConfigurationBuilder().Build());

        Assert.Contains(services, x => x.ServiceType == typeof(IInstrumentoArchivisticoCicloRepository)
            && x.ImplementationType == typeof(InstrumentoArchivisticoCicloRepository));
        Assert.Contains(services, x => x.ServiceType == typeof(IInstrumentoArchivisticoCicloService)
            && x.ImplementationType == typeof(InstrumentoArchivisticoCicloService));
    }

    private static void AssertError<T>(
        MiApp.DTOs.DTOs.Utilidades.AppResponses<T> response,
        string code,
        string status,
        string requestId,
        int httpStatus)
    {
        Assert.False(response.success);
        Assert.Equal(status, response.meta?.Status);
        Assert.Equal(requestId, response.meta?.RequestId);
        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Equal(code, error.Code);
        Assert.Equal(error.Message, error.UserMessage);
        Assert.Equal(httpStatus, InstrumentoArchivisticoErrorResponseFactory.ResolveHttpStatus(code));
    }

    private static InstrumentoArchivisticoCicloService CreateService(
        IInstrumentoArchivisticoCicloRepository repository)
    {
        var instruments = new Mock<IInstrumentoArchivisticoRepository>();
        instruments.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<string>()))
            .ReturnsAsync((int id, string _) => new InstrumentoArchivisticoRow
            {
                IdInstrumento = id,
                IdOrganigrama = 7,
                EstadoInstrumento = 1
            });
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(x => x.ResolveAsync(It.IsAny<string>()))
            .ReturnsAsync(new InstrumentoArchivisticoScope(true, null, "GLOBAL"));
        instruments.Setup(x => x.ListSeriesAsync(It.IsAny<int>(), null, It.IsAny<string>()))
            .ReturnsAsync([new InstrumentoArchivisticoSerieRow { IdSerie = 1, IdArea = 10 }]);
        return new InstrumentoArchivisticoCicloService(repository, instruments.Object, scope.Object);
    }
}
