extern alias DocuArchiApi;

using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ResolucionDocumental;
using Moq;
using Xunit;
using ComposicionConsultaPrevia = DocuArchiApi::DocuArchi.Api.Infrastructure.DependencyInjection.ConsultaPreviaRadicadoServiceCollectionExtensions;

namespace TramiteDiasVencimiento.Tests.Radicacion.ResolucionDocumental;

public sealed class ResolucionDocumentalServiceTests
{
    private static readonly string SecretoFabricado = "pwd=" + new string('x', 40);

    [Fact]
    public void ComposicionRealResuelveServicioYRepositorioSinAbrirConexion()
    {
        var servicios = new ServiceCollection();
        var configuracion = new ConfigurationBuilder().Build();
        servicios.AddSingleton<IConfiguration>(configuracion);
        servicios.AddLogging();
        servicios.AddSingleton(Mock.Of<IDbConnectionFactory>());
        servicios.AddSingleton(Mock.Of<IDapperCrudEngine>());
        servicios.AddSingleton(Mock.Of<ISystemPlantillaRadicadoR>());
        ComposicionConsultaPrevia.AddConsultaPreviaRadicado(servicios, configuracion);
        using var contenedor = servicios.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var ambito = contenedor.CreateScope();
        Assert.IsType<ResolucionDocumentoRadicacionRepository>(ambito.ServiceProvider.GetRequiredService<IResolucionDocumentoRadicacionRepository>());
        Assert.IsType<ResolucionDocumentoRadicacionService>(ambito.ServiceProvider.GetRequiredService<IResolucionDocumentoRadicacionService>());
    }

    [Fact]
    public async Task CancelacionEntreEtapasNoPublicaExitoNiError()
    {
        using var cancelacion = new CancellationTokenSource();
        var repositorio = new Mock<IResolucionDocumentoRadicacionRepository>();
        repositorio.Setup(r => r.ConsultarTablaPlantillaRadicacionAsync(11, "DA", It.IsAny<DatabaseOperationDiagnostics>(),
            null, null, false, It.IsAny<CancellationToken>())).Returns(() =>
        {
            cancelacion.Cancel();
            return Task.FromResult(new ResultadoResolucionDocumental<PlantillaDocumentalRadicacion> { Valor = new() { IdPlantilla = 11 } });
        });
        var logger = new RegistroDocumentalCapturado();
        var servicio = new ResolucionDocumentoRadicacionService(repositorio.Object, Mock.Of<ISystemPlantillaRadicadoR>(), logger);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => servicio.ResolverTablaPlantillaRadicacionAsync(
            11, "DA", 27, "cancelar", cancellationToken: cancelacion.Token));
        Assert.Empty(logger.Eventos);
    }

    [Fact]
    public async Task CausaNoClasificadaDelSelectorSeConservaSinDeclararlaAusente()
    {
        var causa = new InvalidOperationException(SecretoFabricado);
        var selector = new Mock<ISystemPlantillaRadicadoR>();
        selector.Setup(s => s.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante,
            It.IsAny<DatabaseOperationDiagnostics>())).ThrowsAsync(causa);
        var captura = new DatabaseOperationDiagnostics();
        var logger = new RegistroDocumentalCapturado();
        var servicio = new ResolucionDocumentoRadicacionService(Mock.Of<IResolucionDocumentoRadicacionRepository>(), selector.Object, logger);
        var respuesta = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Entrante,
            27, "correlacion:001", diagnostico: captura);
        Assert.False(respuesta.success);
        Assert.Same(causa, captura.Cause);
        Assert.Equal("DOCUMENTAL_CAUSA_NO_CLASIFICADA", respuesta.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal(respuesta.meta.Metadata["Operation"], Assert.Single(logger.Eventos)["Operation"]);
        Assert.Equal("correlacion:001", respuesta.meta.RequestId);
        Assert.DoesNotContain(SecretoFabricado, JsonSerializer.Serialize(respuesta));
    }

    [Fact]
    public void ConexionConOtroPuertoNoAcreditaAliasAunqueCoincidaServidorYBase()
    {
        var fabrica = new Mock<IDbConnectionFactory>();
        fabrica.Setup(f => f.ProviderBsd()).Returns("mysql");
        fabrica.Setup(f => f.GetAvailableAliases()).Returns(["DA"]);
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
            { ["ConnectionStrings:MySqlConnection_DA"] = "Server=localhost;Database=base_prueba;Port=3306" }).Build();
        var conexion = new Mock<IDbConnection>();
        conexion.SetupGet(c => c.State).Returns(ConnectionState.Open);
        conexion.SetupGet(c => c.Database).Returns("base_prueba");
        conexion.SetupGet(c => c.ConnectionString).Returns("Server=localhost;Database=base_prueba;Port=3307");
        var repo = new ResolucionDocumentoRadicacionRepository(fabrica.Object, Mock.Of<IDapperCrudEngine>(), configuracion);
        Assert.False(repo.ValidarConexionContextoDocumental("DA", conexion.Object));
        fabrica.Verify(f => f.GetOpenConnectionAsync(It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData(MotivoResolucionDocumental.ReferenciaNoEncontrada, "DOCUMENTAL_REFERENCIA_NO_ENCONTRADA", 404)]
    [InlineData(MotivoResolucionDocumental.ReferenciaAmbigua, "DOCUMENTAL_REFERENCIA_AMBIGUA", 409)]
    [InlineData(MotivoResolucionDocumental.ReferenciaHuerfana, "DOCUMENTAL_REFERENCIA_HUERFANA", 409)]
    [InlineData(MotivoResolucionDocumental.IdentidadInconsistente, "DOCUMENTAL_IDENTIDAD_INCONSISTENTE", 409)]
    public async Task MotivoInternoConservaCodigoMensajeYCorrelacion(MotivoResolucionDocumental motivo, string codigo, int http)
    {
        var repositorio = CrearRepositorio(motivo);
        var logger = new RegistroDocumentalCapturado();
        var servicio = new ResolucionDocumentoRadicacionService(repositorio.Object, Mock.Of<ISystemPlantillaRadicadoR>(), logger);
        var respuesta = await servicio.ResolverIdentidadDocumentoRadicacionAsync("E-1", "DA", 27, "trace:001");
        Assert.False(respuesta.success);
        Assert.Equal(codigo, Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
        Assert.Equal("trace:001", respuesta.meta!.RequestId);
        Assert.Equal(http, respuesta.meta.Metadata!["SuggestedHttpStatus"]);
        Assert.Equal("trace:001", Assert.Single(logger.Eventos)["RequestId"]);
        Assert.DoesNotContain("TechnicalCode", respuesta.message);
    }

    [Fact]
    public async Task CausaPrimariaYFalloDelLoggerNoSeReemplazanNiSeSerializan()
    {
        var repositorio = CrearRepositorio(MotivoResolucionDocumental.FalloConsulta);
        var causa = new TimeoutException(SecretoFabricado + " SELECT contenido FROM documentos");
        repositorio.Setup(r => r.ConsultarIdentidadDocumentoRadicacionAsync(It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<DatabaseOperationDiagnostics>(), null, null, null, null, false, It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        var captura = new DatabaseOperationDiagnostics();
        var servicio = new ResolucionDocumentoRadicacionService(repositorio.Object, Mock.Of<ISystemPlantillaRadicadoR>(), new RegistroDocumentalCapturado { Fallar = true });
        var respuesta = await servicio.ResolverIdentidadDocumentoRadicacionAsync("E-1", "DA", 27, "r-1", diagnostico: captura);
        Assert.Same(causa, captura.Cause);
        Assert.Single(captura.Secondary);
        Assert.Equal("DOCUMENTAL_CONSULTA_TIMEOUT", respuesta.meta!.Metadata!["TechnicalCode"]);
        var json = JsonSerializer.Serialize(respuesta);
        Assert.DoesNotContain(SecretoFabricado, json);
        Assert.DoesNotContain("SELECT", json);
        Assert.DoesNotContain("TimeoutException", json);
        Assert.DoesNotContain("StackTrace", json);
        Assert.False(respuesta.success);
    }

    [Fact]
    public async Task FalloSinExcepcionDistingueCausaNoDisponible()
    {
        var servicio = new ResolucionDocumentoRadicacionService(CrearRepositorio(MotivoResolucionDocumental.FalloConsulta).Object,
            Mock.Of<ISystemPlantillaRadicadoR>(), NullLogger<ResolucionDocumentoRadicacionService>.Instance);
        var captura = new DatabaseOperationDiagnostics();
        var respuesta = await servicio.ResolverIdentidadDocumentoRadicacionAsync("E-1", "DA", 27, "r-2", diagnostico: captura);
        Assert.False(respuesta.success);
        Assert.True(captura.Failed);
        Assert.Null(captura.Cause);
        Assert.Equal("DOCUMENTAL_CAUSA_NO_DISPONIBLE", respuesta.meta!.Metadata!["TechnicalCode"]);
        Assert.Contains("sin una causa", Assert.IsType<string>(respuesta.meta.Metadata["TechnicalDetail"]));
    }

    [Fact]
    public async Task TablaNoConsultaIdentidadYCancelacionNoSeConvierteEnError()
    {
        var repositorio = new Mock<IResolucionDocumentoRadicacionRepository>(MockBehavior.Strict);
        repositorio.Setup(r => r.ConsultarTablaPlantillaRadicacionAsync(55, "DA", It.IsAny<DatabaseOperationDiagnostics>(), null, null, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultadoResolucionDocumental<PlantillaDocumentalRadicacion> { Valor = new() { IdPlantilla = 55, Tabla = "historico", Activa = false }, Motivo = MotivoResolucionDocumental.Ninguno });
        var servicio = new ResolucionDocumentoRadicacionService(repositorio.Object, Mock.Of<ISystemPlantillaRadicadoR>(), NullLogger<ResolucionDocumentoRadicacionService>.Instance);
        var respuesta = await servicio.ResolverTablaPlantillaRadicacionAsync(55, "DA", 27, "historico");
        Assert.True(respuesta.success);
        Assert.False(respuesta.data!.Activa);
        repositorio.Verify(r => r.ConsultarTablaPlantillaRadicacionAsync(55, "DA", It.IsAny<DatabaseOperationDiagnostics>(), null, null, false, It.IsAny<CancellationToken>()), Times.Once);
        repositorio.VerifyNoOtherCalls();
        using var cancelacion = new CancellationTokenSource();
        cancelacion.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => servicio.ResolverTablaPlantillaRadicacionAsync(55, "DA", 27, "cancelado", cancellationToken: cancelacion.Token));
        repositorio.Verify(r => r.ConsultarTablaPlantillaRadicacionAsync(55, "DA", It.IsAny<DatabaseOperationDiagnostics>(), null, null, false, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SelectorOperativoSeDelegaPorDireccionSinConsultarRepositorioDeIdentidad()
    {
        var selector = new Mock<ISystemPlantillaRadicadoR>(MockBehavior.Strict);
        selector.Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Saliente, It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<SystemPlantillaRadicado> { success = true,
                data = new() { id_Plantilla = 22, Nombre_Plantilla_Radicado = "rad_dos", Tipo_Plantilla = "RADICACION SALIENTE" } });
        var repositorio = new Mock<IResolucionDocumentoRadicacionRepository>(MockBehavior.Strict);
        var servicio = new ResolucionDocumentoRadicacionService(repositorio.Object, selector.Object, NullLogger<ResolucionDocumentoRadicacionService>.Instance);
        var respuesta = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Saliente, 27, "s-1");
        Assert.True(respuesta.success);
        Assert.Equal(22, respuesta.data!.id_Plantilla);
        selector.VerifyAll();
        repositorio.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RecursosInvalidosEInputInvalidoNoAbrenConexion()
    {
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(f => f.GetAvailableAliases()).Returns(["DA"]);
        var repo = new ResolucionDocumentoRadicacionRepository(fabrica.Object, Mock.Of<IDapperCrudEngine>(), new ConfigurationBuilder().Build());
        var captura = new DatabaseOperationDiagnostics();
        var entrada = await repo.ConsultarTablaPlantillaRadicacionAsync(0, "DA", captura);
        Assert.Equal(MotivoResolucionDocumental.EntradaInvalida, entrada.Motivo);
        var invalido = await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", captura, bloquear: true);
        Assert.Equal(MotivoResolucionDocumental.ContextoInvalido, invalido.Motivo);
        fabrica.Verify(f => f.GetOpenConnectionAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ConsultaYCierreFallidosConservanPrimariaYSecundaria()
    {
        var primaria = new TimeoutException("fallo controlado");
        var conexion = new Mock<IDbConnection>();
        conexion.SetupGet(c => c.State).Returns(ConnectionState.Open);
        conexion.Setup(c => c.CreateCommand()).Throws(primaria);
        conexion.Setup(c => c.Dispose()).Throws(new InvalidOperationException("cierre controlado"));
        var fabrica = new Mock<IDbConnectionFactory>();
        fabrica.Setup(f => f.ProviderBsd()).Returns("mysql");
        fabrica.Setup(f => f.GetAvailableAliases()).Returns(["DA"]);
        fabrica.Setup(f => f.GetOpenConnectionAsync("DA")).ReturnsAsync(conexion.Object);
        var repo = new ResolucionDocumentoRadicacionRepository(fabrica.Object, Mock.Of<IDapperCrudEngine>(), new ConfigurationBuilder().Build());
        var captura = new DatabaseOperationDiagnostics();
        var resultado = await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", captura);
        Assert.Equal(MotivoResolucionDocumental.FalloConsulta, resultado.Motivo);
        Assert.Same(primaria, captura.Cause);
        Assert.Single(captura.Secondary);
    }

    [Fact]
    public async Task HttpProductionSerializaProyeccionSeguraYLogsCorrelacionados()
    {
        var logger = new RegistroDocumentalCapturado();
        var repositorio = CrearRepositorio(MotivoResolucionDocumental.FalloConsulta);
        repositorio.Setup(r => r.ConsultarIdentidadDocumentoRadicacionAsync(It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<DatabaseOperationDiagnostics>(), null, null, null, null, false, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TimeoutException(SecretoFabricado + " C:\\privado\\archivo.pdf SELECT documento"));
        using var servidor = new TestServer(new WebHostBuilder().UseEnvironment("Production").ConfigureServices(services =>
        {
            services.AddRouting();
            services.AddLogging();
            ComposicionConsultaPrevia.AddConsultaPreviaRadicado(services, new ConfigurationBuilder().Build());
            services.RemoveAll<IResolucionDocumentoRadicacionRepository>();
            services.AddSingleton(repositorio.Object);
            services.AddSingleton(Mock.Of<ISystemPlantillaRadicadoR>());
            services.AddSingleton<ILogger<ResolucionDocumentoRadicacionService>>(logger);
        }).Configure(app =>
        {
            app.Run(async context =>
            {
                var service = context.RequestServices.GetRequiredService<IResolucionDocumentoRadicacionService>();
                var respuesta = await service.ResolverIdentidadDocumentoRadicacionAsync("E-1", "DA", 27, context.TraceIdentifier);
                context.Response.Headers["X-Correlation-ID"] = respuesta.meta!.RequestId;
                context.Response.StatusCode = (int)respuesta.meta.Metadata!["SuggestedHttpStatus"]!;
                await context.Response.WriteAsJsonAsync(respuesta, new JsonSerializerOptions { PropertyNamingPolicy = null });
            });
        }));
        using var client = servidor.CreateClient();
        using var response = await client.GetAsync("/integration-only-resolver");
        var text = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(text);
        Assert.Equal(500, (int)response.StatusCode);
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        var meta = json.RootElement.GetProperty("meta");
        Assert.Equal(response.Headers.GetValues("X-Correlation-ID").Single(), meta.GetProperty("RequestId").GetString());
        Assert.Equal("DOCUMENTAL_CONSULTA_TIMEOUT", meta.GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        foreach (var field in new[] { "Stage", "Operation", "TechnicalCode", "TechnicalDetail" }) Assert.True(meta.GetProperty("Metadata").TryGetProperty(field, out _));
        Assert.DoesNotContain(SecretoFabricado, text);
        Assert.DoesNotContain("SELECT", text);
        Assert.DoesNotContain("privado", text);
        Assert.DoesNotContain("TimeoutException", text);
        Assert.Equal(meta.GetProperty("RequestId").GetString(), Assert.Single(logger.Eventos)["RequestId"]);
    }

    private static Mock<IResolucionDocumentoRadicacionRepository> CrearRepositorio(MotivoResolucionDocumental motivo)
    {
        var repositorio = new Mock<IResolucionDocumentoRadicacionRepository>();
        repositorio.Setup(r => r.ConsultarIdentidadDocumentoRadicacionAsync(It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<DatabaseOperationDiagnostics>(), null, null, null, null, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultadoResolucionDocumental<IdentidadDocumentalRadicacion> { Motivo = motivo });
        return repositorio;
    }

    private sealed class RegistroDocumentalCapturado : ILogger<ResolucionDocumentoRadicacionService>
    {
        public List<Dictionary<string, object?>> Eventos { get; } = [];
        public bool Fallar { get; init; }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (Fallar) throw new InvalidOperationException("fallo controlado del logger");
            Assert.Null(exception);
            Eventos.Add(((IEnumerable<KeyValuePair<string, object?>>)(object)state!).ToDictionary(x => x.Key, x => x.Value));
        }
    }
}
