using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos;
using DocuArchi.Api.Infrastructure.Observability;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class InstrumentoArchivisticoRetencionTests
{
    [Fact]
    public void Rules_Trd_CalculaGestionYCentralEnSecuenciaLegacy()
    {
        var result = InstrumentoArchivisticoRetencionRules.Calculate(
            10, 1, 20, null, new DateTime(2024, 2, 29),
            new InstrumentoRetencionConfigurationRow { TiempoRetencionGestion = 2, TiempoRetencionCentral = 3 });

        Assert.Equal(new DateTime(2026, 2, 28), result.FechaRetencionGestion);
        Assert.Equal(new DateTime(2029, 2, 28), result.FechaRetencionCentral);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void Rules_Tvd_CalculaSoloCentralDesdeFechaBase()
    {
        var result = InstrumentoArchivisticoRetencionRules.Calculate(
            10, 2, 20, 30, new DateTime(2024, 1, 15),
            new InstrumentoRetencionConfigurationRow { TiempoRetencionGestion = 7, TiempoRetencionCentral = 4 });

        Assert.Null(result.FechaRetencionGestion);
        Assert.Equal(new DateTime(2028, 1, 15), result.FechaRetencionCentral);
    }

    [Fact]
    public void Rules_SinTiempoObligatorio_RetornaWarningSinInventarFechas()
    {
        var result = InstrumentoArchivisticoRetencionRules.Calculate(
            10, 1, 20, null, new DateTime(2024, 1, 15), new InstrumentoRetencionConfigurationRow());

        Assert.Null(result.FechaRetencionGestion);
        Assert.Null(result.FechaRetencionCentral);
        Assert.Equal(InstrumentoArchivisticoRetencionRules.MissingConfigurationWarning, Assert.Single(result.Warnings));
    }

    [Fact]
    public async Task Service_FechaInvalida_Retorna400SinRepositorio()
    {
        var repository = new Mock<IInstrumentoArchivisticoRetencionRepository>(MockBehavior.Strict);
        var service = CreateService(repository.Object);

        var response = await service.CalculateAsync(1, 2, null, "15/01/2024", "DA", 7, "req-400");

        Assert.False(response.success);
        Assert.Equal(400, InstrumentoArchivisticoErrorResponseFactory.ResolveHttpStatus(
            response.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>().Single().Code));
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Service_Subserie_ValidaPrimeroQueSeriePertenezcaAlInstrumento()
    {
        var repository = new Mock<IInstrumentoArchivisticoRetencionRepository>();
        repository.Setup(x => x.GetInstrumentAsync(1, "DA"))
            .ReturnsAsync(new InstrumentoRetencionInstrumentRow { IdInstrumento = 1, IdTipoInstrumento = 1 });
        repository.Setup(x => x.GetSeriesRetentionAsync(1, 2, "DA"))
            .ReturnsAsync((InstrumentoRetencionConfigurationRow?)null);

        var response = await CreateService(repository.Object)
            .CalculateAsync(1, 2, 3, "2024-01-15", "DA", 7, "req-scope");

        Assert.False(response.success);
        repository.Verify(x => x.GetSubSeriesRetentionAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Repository_Serie_UsaAliasYFiltrosParametrizadosDeInstrumento()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<InstrumentoRetencionConfigurationRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => captured = x)
            .ReturnsAsync(new QueryResult<InstrumentoRetencionConfigurationRow> { Success = true, Data = [] });

        await new InstrumentoArchivisticoRetencionRepository(engine.Object).GetSeriesRetentionAsync(8, 9, "EMPRESA");

        Assert.Equal("series_documentales", captured!.TableName);
        Assert.Equal("EMPRESA", captured.DefaultAlias);
        Assert.Equal(8, captured.Filters["Ra_registro_instrumento_archivistico_id_instrumento"]);
        Assert.Equal(9, captured.Filters["Id_Series"]);
        Assert.Empty(captured.RawConditions);
    }

    [Fact]
    public async Task Service_ErrorRepositorio_Retorna500Sanitizado()
    {
        var repository = new Mock<IInstrumentoArchivisticoRetencionRepository>();
        repository.Setup(x => x.GetInstrumentAsync(1, "DA"))
            .ThrowsAsync(new InvalidOperationException("SELECT password=secret C:\\private\\db.sql"));

        var response = await CreateService(repository.Object)
            .CalculateAsync(1, 2, null, "2024-01-15", "DA", 7, "req-500");
        var json = JsonSerializer.Serialize(response);

        Assert.Equal(500, InstrumentoArchivisticoErrorResponseFactory.ResolveHttpStatus(
            response.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>().Single().Code));
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SELECT", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Service_PreservedRepositoryCauseDoesNotLeakToLoggerOrChangeResponse()
    {
        var capture=new CloseRadicationHttpTests.CaptureProvider("InstrumentoArchivisticoRetencion");
        using var loggerFactory=LoggerFactory.Create(builder=>builder.ClearProviders().AddProvider(capture));
        var logger=loggerFactory.CreateLogger<InstrumentoArchivisticoRetencionService>();
        var failure=new InvalidOperationException("INSTRUMENTO_RETENCION_REPOSITORY_FAILED",
            new IOException("password=private-sentinel SELECT personal_data C:\\private-sentinel\\document.xml"));
        var repository=new Mock<IInstrumentoArchivisticoRetencionRepository>();
        repository.Setup(x=>x.GetInstrumentAsync(1,"DA")).ThrowsAsync(failure);
        var response=await CreateService(repository.Object,logger).CalculateAsync(1,2,null,"2024-01-15","DA",7,"req-safe-retention");
        repository.Setup(x=>x.GetInstrumentAsync(1,"DA")).ThrowsAsync(new InvalidOperationException("INSTRUMENTO_RETENCION_REPOSITORY_FAILED"));
        var baseline=await CreateService(repository.Object).CalculateAsync(1,2,null,"2024-01-15","DA",7,"req-safe-retention");
        Assert.Equal(JsonSerializer.Serialize(baseline),JsonSerializer.Serialize(response));
        var entry=Assert.Single(capture.Entries);Assert.Null(entry.Exception);Assert.DoesNotContain("private-sentinel",entry.Message);
        Assert.Equal("req-safe-retention",entry.Fields["RequestId"]);
    }

    [Fact]
    public async Task Service_InstrumentoFueraDelScope_Retorna404AntesDeConsultarRetencion()
    {
        var retention = new Mock<IInstrumentoArchivisticoRetencionRepository>(MockBehavior.Strict);
        var instruments = new Mock<IInstrumentoArchivisticoRepository>();
        instruments.Setup(x => x.GetByIdAsync(1, "DA"))
            .ReturnsAsync(new InstrumentoArchivisticoRow { IdInstrumento = 1, IdOrganigrama = 9 });
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(x => x.ResolveAsync("DA"))
            .ReturnsAsync(new InstrumentoArchivisticoScope(false, 7, "AREAS_AUTORIZADAS", [10]));
        var service = new InstrumentoArchivisticoRetencionService(
            retention.Object, instruments.Object, scope.Object,
            Mock.Of<ILogger<InstrumentoArchivisticoRetencionService>>());

        var response = await service.CalculateAsync(1, 2, null, "2024-01-15", "DA", 7, "req-hidden");

        Assert.False(response.success);
        Assert.Equal(InstrumentoArchivisticoErrorCatalog.NotFound,
            response.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>().Single().Code);
        retention.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Controller_PropagaContextoBackendSinValidarPermisoManager()
    {
        var retention = new Mock<IInstrumentoArchivisticoRetencionService>();
        retention.Setup(x => x.CalculateAsync(1, 2, null, "2024-01-15", "DA", 7, "corr-123"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRetencionDto>
            { success = true, data = new(), meta = new() { Status = "success", RequestId = "corr-123" } });
        var current = new Mock<ICurrentUserService>(MockBehavior.Strict);
        current.Setup(x => x.ResolveAliasOrThrow()).Returns("DA");
        current.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(7);
        var correlation = new Mock<IRequestCorrelationContext>();
        correlation.SetupGet(x => x.RequestId).Returns("corr-123");
        var controller = new InstrumentosArchivisticosController(
            Mock.Of<IInstrumentoArchivisticoQueryService>(), Mock.Of<IInstrumentoArchivisticoCicloService>(),
            current.Object, Mock.Of<ILogger<InstrumentosArchivisticosController>>(), retention.Object, correlation.Object)
        { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };

        var result = await controller.GetRetention(1, 2, null, "2024-01-15");

        Assert.Equal(200, Assert.IsType<ObjectResult>(result.Result).StatusCode);
        current.Verify(x => x.ResolveAliasOrThrow(), Times.Once);
        current.Verify(x => x.ResolveUsuarioIdOrThrow(), Times.Once);
        current.VerifyNoOtherCalls();
    }

    [Fact]
    public void Correlation_UsaHeaderSeguroYLoReplicaEnRespuesta()
    {
        var http = new DefaultHttpContext();
        http.Request.Headers["X-Correlation-ID"] = "scrum398-abc";
        var accessor = new HttpContextAccessor { HttpContext = http };

        var requestId = new RequestCorrelationContext(accessor).RequestId;

        Assert.Equal("scrum398-abc", requestId);
        Assert.Equal(requestId, http.TraceIdentifier);
        Assert.Equal(requestId, http.Response.Headers["X-Correlation-ID"]);
    }

    [Fact]
    public void DependencyInjection_RegistraRetencionYCorrelacionComoScoped()
    {
        var services = new ServiceCollection();
        services.AddInstrumentosArchivisticos(new ConfigurationBuilder().Build());

        AssertScoped<IInstrumentoArchivisticoRetencionRepository, InstrumentoArchivisticoRetencionRepository>(services);
        AssertScoped<IInstrumentoArchivisticoRetencionService, InstrumentoArchivisticoRetencionService>(services);
        AssertScoped<IRequestCorrelationContext, RequestCorrelationContext>(services);
    }

    private static void AssertScoped<TService, TImplementation>(IServiceCollection services)
    {
        var descriptor = Assert.Single(services.Where(x => x.ServiceType == typeof(TService)));
        Assert.Equal(typeof(TImplementation), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    private static InstrumentoArchivisticoRetencionService CreateService(
        IInstrumentoArchivisticoRetencionRepository repository, ILogger<InstrumentoArchivisticoRetencionService>? logger=null)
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
        return new InstrumentoArchivisticoRetencionService(
            repository,
            instruments.Object,
            scope.Object,
            logger??Mock.Of<ILogger<InstrumentoArchivisticoRetencionService>>());
    }
}
