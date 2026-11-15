using System.Data.Common;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Query;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Estructura;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Detalle;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Fields;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Query;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Pruebas controladas de límites y propagación. No son E2E con API y MySQL reales.
public sealed class ConsultaPreviaResolucion492Tests
{
    [Theory]
    [InlineData(10L, 5L, "saliente", ConsultaPreviaRadicadoErrorCatalog.QueryTipoInvalido, 1)]
    [InlineData(2147483648L, 5L, "entrante", ConsultaPreviaRadicadoErrorCatalog.QueryIdPlantillaInvalido, 0)]
    [InlineData(10L, 2147483648L, "entrante", ConsultaPreviaRadicadoErrorCatalog.QueryClaimRequired, 0)]
    public async Task Query_ContextoInvalidoNoAlcanzaPersistencia(long plantilla, long actor, string tipo, string codigo, int resoluciones)
    {
        var resolver = ConsultaPreviaDependenciasPrueba.CrearResolucion();
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>(MockBehavior.Strict);
        var repo = new Mock<IConsultaPreviaRadicadoRepository>(MockBehavior.Strict);
        var servicio = new ConsultaPreviaRadicadoQueryService(estructura.Object, repo.Object,
            new(), new ConsultaPreviaRadicadoFieldResolver(), resolver);
        var respuesta = await servicio.QueryAsync(new() { IdPlantilla = plantilla, Tipo = tipo, Page = 1, PageSize = 25 },
            "DA", actor, "492:query", default);
        Assert.False(respuesta.success);
        Assert.Equal(codigo, respuesta.meta?.Status);
        Assert.Equal(resoluciones, resolver.TablasConsultadas);
        Assert.Empty(estructura.Invocations);
        Assert.Empty(repo.Invocations);
    }

    [Fact]
    public async Task Query_InactivaResueltaSeTransportaUnaVezSinIndiceDocumental()
    {
        var resolver = ConsultaPreviaDependenciasPrueba.CrearResolucion();
        resolver.Activa = false;
        var estructura = EstructuraValida();
        var repo = new Mock<IConsultaPreviaRadicadoRepository>();
        ConsultaPreviaRadicadoQuery? plan = null;
        repo.Setup(r => r.QueryRadicadosAsync(It.IsAny<ConsultaPreviaRadicadoQuery>(), "DA", "492:query", default))
            .Callback<ConsultaPreviaRadicadoQuery, string, string, CancellationToken>((q, _, _, _) => plan = q)
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult { Total = 0, Rows = [] });
        var servicio = new ConsultaPreviaRadicadoQueryService(estructura.Object, repo.Object,
            new(), new ConsultaPreviaRadicadoFieldResolver(), resolver);
        var respuesta = await servicio.QueryAsync(new() { IdPlantilla = 10, Tipo = "entrante", Page = 1, PageSize = 25 },
            "DA", 5, "492:query", default);
        Assert.True(respuesta.success);
        Assert.NotNull(plan);
        Assert.False(plan.PlantillaResuelta!.Activa);
        Assert.Equal(ConsultaPreviaDependenciasPrueba.Tabla, plan.PlantillaResuelta.Tabla);
        Assert.Equal("DA", plan.AliasResuelto);
        Assert.Equal(1, resolver.TablasConsultadas);
        Assert.Equal(0, resolver.IdentidadesConsultadas);
    }

    [Theory]
    [InlineData(11, DireccionPlantillaRadicacion.Entrante)]
    [InlineData(10, DireccionPlantillaRadicacion.Saliente)]
    public async Task Detalle_IdentidadAjenaEs404SinConsultarFilas(int plantilla, DireccionPlantillaRadicacion direccion)
    {
        var resolver = ConsultaPreviaDependenciasPrueba.CrearResolucion();
        resolver.PlantillaIdentidad = plantilla;
        resolver.Direccion = direccion;
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>(MockBehavior.Strict);
        var repo = new Mock<IConsultaPreviaRadicadoRepository>(MockBehavior.Strict);
        var servicio = new ConsultaPreviaRadicadoDetalleService(estructura.Object, repo.Object, new(), resolucion: resolver);
        var respuesta = await servicio.GetDetalleAsync("RAD-492", 10, "entrante", "DA", 5, "492:detalle", default);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.DetalleNotFound, respuesta.meta?.Status);
        Assert.Equal(404, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(respuesta.meta?.Status));
        Assert.Equal(1, resolver.IdentidadesConsultadas);
        Assert.Equal(0, resolver.TablasConsultadas);
        Assert.Empty(estructura.Invocations);
        Assert.Empty(repo.Invocations);
    }

    [Theory]
    [InlineData(60, 1)]
    [InlineData(61, 0)]
    public async Task Detalle_LimitePublicadoNoSeAmpliaPorCapacidadInterna(int longitud, int llamadas)
    {
        var resolver = ConsultaPreviaDependenciasPrueba.CrearResolucion();
        var repo = new Mock<IConsultaPreviaRadicadoRepository>();
        repo.Setup(r => r.GetDetalleRadicadoAsync(It.IsAny<ConsultaPreviaRadicadoDetalleQuery>(), "DA", "492:detalle", default))
            .ReturnsAsync(new ConsultaPreviaRadicadoDetalleResult { Found = false });
        var servicio = new ConsultaPreviaRadicadoDetalleService(EstructuraValida().Object, repo.Object, new(), resolucion: resolver);
        var respuesta = await servicio.GetDetalleAsync(new string('9', longitud), 10, "entrante", "DA", 5, "492:detalle", default);
        Assert.False(respuesta.success);
        Assert.Equal(llamadas, resolver.IdentidadesConsultadas);
        Assert.Equal(longitud == 60 ? ConsultaPreviaRadicadoErrorCatalog.DetalleNotFound
            : ConsultaPreviaRadicadoErrorCatalog.DetalleRadicadoInvalido, respuesta.meta?.Status);
    }

    [Theory]
    [InlineData("OTRO", "tabla_492", MotivoResolucionDocumental.ContextoInvalido)]
    [InlineData("DA", "tabla;DROP", MotivoResolucionDocumental.IdentidadInconsistente)]
    public async Task Fuente_ContextoAportadoNoPermiteCruzarAliasNiInyectarTabla(string aliasResuelto, string tabla, MotivoResolucionDocumental motivo)
    {
        var fuente = new FuenteDocumentalConsultaPreviaRepository(Mock.Of<IDbConnectionFactory>(),
            Mock.Of<IResolucionDocumentoRadicacionRepository>());
        var diagnostico = new DatabaseOperationDiagnostics();
        var fallo = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => fuente.AcreditarPlantillaConsultaPreviaAsync(
            10, "entrante", "DA", new() { IdPlantilla = 10, Tabla = tabla, Direccion = DireccionPlantillaRadicacion.Entrante },
            aliasResuelto, diagnostico, default));
        Assert.Same(diagnostico, fallo.Diagnostic);
        Assert.EndsWith(motivo.ToString(), diagnostico.Operation);
    }

    [Fact]
    public async Task Fuente_TransicionResuelvePorIdSinElegirTablaFija()
    {
        var resolucion = new Mock<IResolucionDocumentoRadicacionRepository>();
        var diagnostico = new DatabaseOperationDiagnostics();
        var plantilla = new PlantillaDocumentalRadicacion
            { IdPlantilla = 69, Tabla = "OTRA_TABLA_492", Direccion = DireccionPlantillaRadicacion.Saliente };
        resolucion.Setup(r => r.ConsultarTablaPlantillaRadicacionAsync(69, "DA", diagnostico, null, null, false, default))
            .ReturnsAsync(new ResultadoResolucionDocumental<PlantillaDocumentalRadicacion> { Valor = plantilla });
        var fuente = new FuenteDocumentalConsultaPreviaRepository(Mock.Of<IDbConnectionFactory>(), resolucion.Object);
        Assert.Same(plantilla, await fuente.AcreditarPlantillaConsultaPreviaAsync(69, "saliente", "DA", null, null, diagnostico, default));
        resolucion.VerifyAll();
        Assert.Single(resolucion.Invocations);
    }

    [Fact]
    public async Task Repository_ComposicionIncompletaFallaSinEjecutarSql()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repo = new ConsultaPreviaRadicadoRepository(motor.Object);
        await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.QueryRadicadosAsync(new() { IdPlantilla = 10 }, "DA", "492", default));
        Assert.Empty(motor.Invocations);
    }

    [Fact]
    public async Task Query_CanceladaNoResuelveNiConsulta()
    {
        var resolver = ConsultaPreviaDependenciasPrueba.CrearResolucion();
        var servicio = new ConsultaPreviaRadicadoQueryService(EstructuraValida().Object,
            Mock.Of<IConsultaPreviaRadicadoRepository>(), new(), new ConsultaPreviaRadicadoFieldResolver(), resolver);
        using var cancelacion = new CancellationTokenSource();
        cancelacion.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => servicio.QueryAsync(
            new() { IdPlantilla = 10, Tipo = "entrante", Page = 1, PageSize = 25 }, "DA", 5, "492", cancelacion.Token));
        Assert.Equal(0, resolver.TablasConsultadas);
    }

    [Theory]
    [InlineData("timeout", "DOCUMENTAL_CONSULTA_TIMEOUT")]
    [InlineData("db", "DB_1146")]
    [InlineData("desconocida", "DOCUMENTAL_CAUSA_NO_CLASIFICADA")]
    [InlineData("ausente", "DOCUMENTAL_CAUSA_NO_DISPONIBLE")]
    public void Fabrica_ConservaCausaSinPublicarlaYLoggingSecundarioNoLaReemplaza(string caso, string codigoTecnico)
    {
        const string secreto = "SENSIBLE_492";
        var texto = new string('x', 600) + " password=" + secreto + " SELECT * FROM tabla_privada C:\\privado\\archivo.pdf";
        Exception? causa = caso switch
        {
            "timeout" => new InvalidOperationException(texto, new TimeoutException(texto)),
            "db" => new ProveedorPrueba(texto),
            "desconocida" => new InvalidOperationException(texto),
            _ => null
        };
        var diagnostico = new DatabaseOperationDiagnostics();
        diagnostico.Capture("read-consulta-previa-query", causa);
        var fabrica = new ConsultaPreviaRadicadoErrorResponseFactory();
        var respuesta = fabrica.CrearFalloLecturaConsultaPrevia<object>(ConsultaPreviaRadicadoErrorCatalog.QueryRepositoryError,
            "repository", "492:correlacion", "query", new DatabaseOperationDiagnosticException(diagnostico), logger: new LoggerFallido());
        var captura = fabrica.ObtenerDiagnosticoLecturaConsultaPrevia(respuesta);
        Assert.Same(diagnostico, captura!.Diagnostic);
        Assert.Same(causa, captura.InnerException);
        Assert.Single(diagnostico.Secondary);
        Assert.Equal(codigoTecnico, respuesta.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("492:correlacion", respuesta.meta.RequestId);
        var json = JsonSerializer.Serialize(respuesta);
        Assert.DoesNotContain(secreto, json);
        Assert.DoesNotContain("tabla_privada", json);
        Assert.DoesNotContain("archivo.pdf", json);
        Assert.DoesNotContain("Diagnostic", json);
        Assert.Equal(500, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(respuesta.meta.Status));
    }

    [Fact]
    public async Task Estructura_QueryConservaCausaPrincipalEnMismoScope()
    {
        var causa = new TimeoutException("password=NO_PUBLICAR_492");
        var diagnostico = new DatabaseOperationDiagnostics();
        diagnostico.Capture("read-consulta-previa-estructura", causa);
        var repo = new Mock<IConsultaPreviaRadicadoEstructuraRepository>();
        repo.Setup(r => r.GetCamposEstructuraAsync(It.IsAny<ConsultaPreviaRadicadoEstructuraQuery>(), "DA", "492:scope", default))
            .ThrowsAsync(new DatabaseOperationDiagnosticException(diagnostico));
        var fabrica = new ConsultaPreviaRadicadoErrorResponseFactory();
        var estructura = new ConsultaPreviaRadicadoEstructuraService(repo.Object, fabrica);
        var servicio = new ConsultaPreviaRadicadoQueryService(estructura, Mock.Of<IConsultaPreviaRadicadoRepository>(),
            fabrica, new ConsultaPreviaRadicadoFieldResolver(), ConsultaPreviaDependenciasPrueba.CrearResolucion());
        var respuesta = await servicio.QueryAsync(new() { IdPlantilla = 10, Tipo = "entrante", Page = 1, PageSize = 25 },
            "DA", 5, "492:scope", default);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.QueryRepositoryError, respuesta.meta?.Status);
        Assert.Equal("DOCUMENTAL_CONSULTA_TIMEOUT", respuesta.meta!.Metadata!["TechnicalCode"]);
        Assert.Same(causa, fabrica.ObtenerDiagnosticoLecturaConsultaPrevia(respuesta)!.InnerException);
        Assert.DoesNotContain("NO_PUBLICAR_492", JsonSerializer.Serialize(respuesta));
    }

    private static Mock<IConsultaPreviaRadicadoEstructuraService> EstructuraValida()
    {
        var mock = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        mock.Setup(s => s.GetEstructuraAsync(10, "entrante", "DA", 5, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto> { success = true, data = new()
                { IdPlantilla = 10, Tipo = "entrante", Campos = [new() { NombreCanonico = "radicado", NombreCampo = "CONSECUTIVO_RADICADO", Visible = true, EsFijo = true }] } });
        return mock;
    }
    private sealed class ProveedorPrueba(string texto) : DbException(texto) { public override int ErrorCode => 1146; }
    private sealed class LoggerFallido : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => throw new InvalidOperationException("Fallo secundario del registro");
    }
}
