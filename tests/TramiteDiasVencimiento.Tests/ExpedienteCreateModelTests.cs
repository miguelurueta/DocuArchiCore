using System.Reflection;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.Archivo;
using DocuArchi.Api.Controllers.GestorDocumental.EstructuraOrganica;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using DocuArchi.Api.Controllers.Usuarios;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteCreateModelTests
{
    private const string Alias = "DA";
    private const string RequestId = "scrum400-test";

    [Fact]
    public async Task GetAsync_SinPermisoCrear_NoConsultaDependencias()
    {
        var catalogs = new Mock<IExpedienteCatalogService>(MockBehavior.Strict);
        var instruments = new Mock<IInstrumentoArchivisticoQueryService>(MockBehavior.Strict);
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>(MockBehavior.Strict);
        var user = new Mock<ICurrentUserService>();
        user.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_REGISTRA_EXPEDIENTES)).Returns(false);

        var result = await new ExpedienteCreateModelService(catalogs.Object, instruments.Object,
                Mock.Of<IExpedienteCycleContextService>(), scope.Object, user.Object)
            .GetAsync(Alias, RequestId);

        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_CREATE_FORBIDDEN", result.message);
        catalogs.VerifyNoOtherCalls();
        instruments.VerifyNoOtherCalls();
        scope.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAsync_AlcanceRestringido_EntregaDefaultsYCatalogosAutorizados()
    {
        var catalogs = BuildSuccessfulCatalogs();
        var instruments = new Mock<IInstrumentoArchivisticoQueryService>();
        instruments.Setup(x => x.ListAsync(true, Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<InstrumentoArchivisticoDto>>(
            [new InstrumentoArchivisticoDto { IdInstrumento = 7, NombreInstrumento = "TRD 2026", IdTipoInstrumento = 1, TipoInstrumento = "TRD", IdOrganigrama = 4, Activo = true }]));
        var cycleContext = new Mock<IExpedienteCycleContextService>();
        cycleContext.Setup(x => x.ListForInstrumentsAsync(It.IsAny<IReadOnlyList<InstrumentoArchivisticoDto>>(), Alias, RequestId))
            .ReturnsAsync(Ok<IReadOnlyList<CicloArchivoDto>>(
                [new CicloArchivoDto { IdCiclo = 4, NombreCiclo = "Archivo central", IdInstrumento = 7, IdTipoInstrumento = 1, TipoInstrumento = "TRD" }]));
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(x => x.ResolveAsync(Alias)).ReturnsAsync(new InstrumentoArchivisticoScope(false, 4, "AREAS_AUTORIZADAS", [9]));
        var user = new Mock<ICurrentUserService>();
        user.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_REGISTRA_EXPEDIENTES)).Returns(true);
        user.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_MANAGER_GESTION)).Returns(false);
        user.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(77);

        var result = await new ExpedienteCreateModelService(catalogs.Object, instruments.Object,
                cycleContext.Object, scope.Object, user.Object)
            .GetAsync(Alias, RequestId);

        Assert.True(result.success);
        Assert.Equal(4, result.data.Defaults.IdOrganigrama);
        Assert.Equal(9, result.data.Defaults.IdArea);
        Assert.Equal(77, result.data.Defaults.IdResponsable);
        Assert.Equal("AREAS_AUTORIZADAS", result.data.Capabilities.ScopeInstrumentos);
        Assert.False(result.data.Capabilities.PuedeVerInstrumentosGlobales);
        Assert.Single(result.data.TiposExpediente);
        Assert.Single(result.data.InstrumentosIniciales);
        var cycle = Assert.Single(result.data.Ciclos);
        Assert.Equal((7, 4, 1, "TRD"),
            (cycle.IdInstrumento, cycle.IdCiclo, cycle.IdTipoInstrumento, cycle.TipoInstrumento));
        catalogs.Verify(x => x.ListAreasAsync(4, Alias, RequestId), Times.Once);
    }

    [Fact]
    public async Task CycleContext_AgrupaPorTipoYOrdenaPorInstrumentoYCiclo()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.ListCyclesAsync(1, Alias)).ReturnsAsync(
            [new InstrumentoArchivisticoCicloRow { IdCiclo = 4, NombreCiclo = "Archivo central" }]);
        repository.Setup(x => x.ListCyclesAsync(2, Alias)).ReturnsAsync(
            [new InstrumentoArchivisticoCicloRow { IdCiclo = 8, NombreCiclo = "Archivo histórico" }]);
        var service = new ExpedienteCycleContextService(repository.Object);

        var result = await service.ListForInstrumentsAsync(
        [
            Instrument(12, 2, "TVD"),
            Instrument(9, 1, "TRD"),
            Instrument(7, 1, "TRD")
        ], Alias, RequestId);

        Assert.True(result.success);
        Assert.Equal([(7, 4), (9, 4), (12, 8)],
            result.data.Select(x => (x.IdInstrumento, x.IdCiclo)).ToArray());
        Assert.All(result.data, cycle =>
        {
            Assert.True(cycle.IdInstrumento > 0);
            Assert.True(cycle.IdTipoInstrumento > 0);
            Assert.False(string.IsNullOrWhiteSpace(cycle.TipoInstrumento));
        });
        repository.Verify(x => x.ListCyclesAsync(1, Alias), Times.Once);
        repository.Verify(x => x.ListCyclesAsync(2, Alias), Times.Once);
    }

    [Fact]
    public async Task CycleContext_SinInstrumentos_NoConsultaRepositorio()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>(MockBehavior.Strict);

        var result = await new ExpedienteCycleContextService(repository.Object)
            .ListForInstrumentsAsync([], Alias, RequestId);

        Assert.True(result.success);
        Assert.Empty(result.data);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CycleContext_TipoSinCiclos_NoFabricaContexto()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.ListCyclesAsync(2, Alias)).ReturnsAsync([]);

        var result = await new ExpedienteCycleContextService(repository.Object)
            .ListForInstrumentsAsync([Instrument(12, 2, "TVD")], Alias, RequestId);

        Assert.True(result.success);
        Assert.Empty(result.data);
        repository.Verify(x => x.ListCyclesAsync(2, Alias), Times.Once);
    }

    [Fact]
    public async Task CycleContext_ContextoInvalido_FallaSinPublicarCeros()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>(MockBehavior.Strict);

        var result = await new ExpedienteCycleContextService(repository.Object)
            .ListForInstrumentsAsync([Instrument(0, 1, "TRD")], Alias, RequestId);

        Assert.False(result.success);
        Assert.Equal("ARCHIVE_CYCLE_CONTEXT_INVALID", result.message);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CycleContext_FalloRepositorio_RetornaErrorSanitizado()
    {
        var repository = new Mock<IInstrumentoArchivisticoCicloRepository>();
        repository.Setup(x => x.ListCyclesAsync(1, Alias))
            .ThrowsAsync(new InvalidOperationException("SELECT password=secret C:\\private\\query.sql"));

        var result = await new ExpedienteCycleContextService(repository.Object)
            .ListForInstrumentsAsync([Instrument(7, 1, "TRD")], Alias, RequestId);
        var json = JsonSerializer.Serialize(result);

        Assert.False(result.success);
        Assert.Equal("ARCHIVE_CYCLE_CATALOG_FAILED", result.message);
        Assert.DoesNotContain("SELECT", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SearchResponsables_TextoCorto_NoConsultaRepositorio()
    {
        var responsables = new Mock<IResponsableGestionRepository>(MockBehavior.Strict);
        var service = BuildCatalogService(responsables.Object);

        var result = await service.SearchResponsablesAsync("ab", 20, Alias, RequestId);

        Assert.False(result.success);
        Assert.Equal("RESPONSABLE_SEARCH_TEXT_INVALID", result.message);
        responsables.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SearchResponsables_LimitaServidorAMaximoVeinte()
    {
        var responsables = new Mock<IResponsableGestionRepository>();
        responsables.Setup(x => x.SearchAsync("mar", 20, Alias)).ReturnsAsync(
            [new ResponsableGestionRow { Id = 3, Name = "María Pérez", Identification = "123", Position = "Profesional", Area = "Archivo" }]);
        var service = BuildCatalogService(responsables.Object);

        var result = await service.SearchResponsablesAsync(" mar ", 999, Alias, RequestId);

        Assert.True(result.success);
        Assert.Equal("María Pérez", result.data.Single().NombreCompleto);
        responsables.Verify(x => x.SearchAsync("mar", 20, Alias), Times.Once);
    }

    [Fact]
    public void Controllers_ExigenAuthorize()
    {
        var controllers = new[]
        {
            typeof(GestionExpedientesCreateModelController), typeof(ArchivoCatalogosController),
            typeof(EstructuraOrganicaController), typeof(ResponsablesGestionController)
        };
        Assert.All(controllers, type => Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>()));
    }

    [Fact]
    public void ContratoJson_CreateModel_ExponeNombresPublicosYSinColeccionesMasivas()
    {
        var json = JsonSerializer.Serialize(new ExpedienteCreateModelDto
        {
            Capabilities = new ExpedienteCapabilitiesDto { PuedeCrear = true },
            Ciclos =
            [
                new CicloArchivoDto
                {
                    IdCiclo = 4,
                    NombreCiclo = "Archivo central",
                    IdInstrumento = 7,
                    IdTipoInstrumento = 1,
                    TipoInstrumento = "TRD"
                }
            ],
            Defaults = new ExpedienteCreateDefaultsDto { IdOrganigrama = 4, IdArea = 9, IdResponsable = 77 }
        });
        using var document = JsonDocument.Parse(json);
        Assert.True(document.RootElement.GetProperty("capabilities").GetProperty("puedeCrear").GetBoolean());
        Assert.Equal(4, document.RootElement.GetProperty("defaults").GetProperty("idOrganigrama").GetInt32());
        Assert.True(document.RootElement.TryGetProperty("instrumentosIniciales", out _));
        Assert.False(document.RootElement.TryGetProperty("responsables", out _));
        Assert.False(document.RootElement.TryGetProperty("series", out _));
        Assert.False(document.RootElement.TryGetProperty("subseries", out _));
        AssertCycleJsonContract(Assert.Single(document.RootElement.GetProperty("ciclos").EnumerateArray()));
    }

    [Fact]
    public void AddGestionExpedientes_RegistraTodosLosComponentesScrum400ComoScoped()
    {
        var services = new ServiceCollection();
        services.AddGestionExpedientes(new ConfigurationBuilder().Build());
        AssertScoped<IExpedienteTypeCatalogRepository, ExpedienteTypeCatalogRepository>(services);
        AssertScoped<IArchivoCatalogRepository, ArchivoCatalogRepository>(services);
        AssertScoped<IOrganizationalStructureCatalogRepository, OrganizationalStructureCatalogRepository>(services);
        AssertScoped<IResponsableGestionRepository, ResponsableGestionRepository>(services);
        AssertScoped<IExpedienteCatalogService, ExpedienteCatalogService>(services);
        AssertScoped<IExpedienteCycleContextService, ExpedienteCycleContextService>(services);
        AssertScoped<IExpedienteCreateModelService, ExpedienteCreateModelService>(services);
    }

    private static Mock<IExpedienteCatalogService> BuildSuccessfulCatalogs()
    {
        var mock = new Mock<IExpedienteCatalogService>();
        mock.Setup(x => x.ListExpedienteTypesAsync(Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<TipoExpedienteDto>>([new TipoExpedienteDto { IdTipoExpediente = 1, Nombre = "Simple" }]));
        mock.Setup(x => x.ListDocumentUnitTypesAsync(Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<TipoUnidadDocumentalDto>>([]));
        mock.Setup(x => x.ListConservationUnitTypesAsync(Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<UnidadConservacionDto>>([]));
        mock.Setup(x => x.ListFondosAsync(Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<FondoDto>>([]));
        mock.Setup(x => x.ListCyclesAsync(Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<CicloArchivoDto>>([]));
        mock.Setup(x => x.ListOrganigramasAsync(Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<OrganigramaDto>>([]));
        mock.Setup(x => x.ListAreasAsync(4, Alias, RequestId)).ReturnsAsync(Ok<IReadOnlyList<AreaOrganicaDto>>([new AreaOrganicaDto { IdArea = 9, IdOrganigrama = 4, Nombre = "Archivo" }]));
        return mock;
    }

    private static ExpedienteCatalogService BuildCatalogService(IResponsableGestionRepository responsables) => new(
        Mock.Of<IExpedienteTypeCatalogRepository>(), Mock.Of<IArchivoCatalogRepository>(),
        Mock.Of<IOrganizationalStructureCatalogRepository>(), responsables,
        Mock.Of<IInstrumentoArchivisticoScopePolicy>());

    private static InstrumentoArchivisticoDto Instrument(int idInstrumento, int idTipoInstrumento, string tipo) => new()
    {
        IdInstrumento = idInstrumento,
        NombreInstrumento = $"{tipo} {idInstrumento}",
        IdTipoInstrumento = idTipoInstrumento,
        TipoInstrumento = tipo,
        Activo = true
    };

    private static AppResponses<T> Ok<T>(T data) => new() { success = true, message = "OK", data = data, errors = [] };

    internal static void AssertCycleJsonContract(JsonElement cycle)
    {
        Assert.True(cycle.GetProperty("idCiclo").GetInt32() > 0);
        Assert.False(string.IsNullOrWhiteSpace(cycle.GetProperty("nombreCiclo").GetString()));
        Assert.True(cycle.GetProperty("idInstrumento").GetInt32() > 0);
        Assert.True(cycle.GetProperty("idTipoInstrumento").GetInt32() > 0);
        Assert.False(string.IsNullOrWhiteSpace(cycle.GetProperty("tipoInstrumento").GetString()));
        Assert.Equal(5, cycle.EnumerateObject().Count());
    }

    private static void AssertScoped<TService, TImplementation>(IServiceCollection services) =>
        Assert.Contains(services, x => x.ServiceType == typeof(TService)
            && x.ImplementationType == typeof(TImplementation) && x.Lifetime == ServiceLifetime.Scoped);
}
