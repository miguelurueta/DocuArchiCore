using System.Data;
using System.Reflection;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitudContextoPersistenciaTests
{
    private static readonly StorageProcessingScope Ambito = new("DA", "ambito-no-digest-" + new string('a', 90));

    [Fact]
    public void Claves_ConservanAmbitoCompletoYDocumentoComun()
    {
        var primero = SolicitudContextoReglas.ObtenerClaveContexto(Ambito, "RA:123");
        var segundo = SolicitudContextoReglas.ObtenerClaveContexto(Ambito with { ScopeKey = Ambito.ScopeKey + "b" }, "RA:123");
        Assert.NotEqual(primero.Digest, segundo.Digest);
        Assert.Equal(64, SolicitudContextoReglas.ObtenerClaveAmbito(Ambito).Digest.Length);
        Assert.NotEqual(primero.Digest, SolicitudContextoReglas.ObtenerClaveContexto(Ambito, "WF:123").Digest);
        var documento = new StorageProcessingIdentity(Ambito, "gabinete001", 7);
        Assert.Equal(StorageProcessingCanonicalIdentity.Document(documento), StorageProcessingCanonicalIdentity.Document(documento));
    }

    [Theory]
    [InlineData("ready")]
    [InlineData("failed")]
    [InlineData("excluded")]
    [InlineData("unsupported")]
    [InlineData("stale")]
    public void Referencias_RechazanEstadoIncompatibleOAusenciaDeVersion(string estado)
    {
        var entrada = CrearProyeccion(new SolicitudDocumentoProyeccion { Identidad = new(Ambito, "gabinete001", 7), Estado = estado,
            ReferenciaExtraccion = "extraction:1", Fragmentos = [new() { ReferenciaExtraccion = "extraction:1", IdFragmento = "fragment:1" }] });
        Assert.Throws<StorageProcessingException>(() => SolicitudContextoReglas.ValidarProyeccion(Ambito, entrada));
    }

    [Theory]
    [InlineData("otra", "fragment:1", 0, null)]
    [InlineData("extraction:1", "fragment:2", 0, null)]
    [InlineData("extraction:1", "fragment:1", 1, null)]
    [InlineData("extraction:1", "fragment:2", 1, 0)]
    public void Referencias_RechazanExtraccionDuplicadosOrdenYPagina(string extraccion, string id, int orden, int? pagina)
    {
        var entrada = CrearProyeccion(new SolicitudDocumentoProyeccion { Identidad = new(Ambito, "gabinete001", 7), Estado = "ready",
            VersionOrigen = "v1", ReferenciaExtraccion = "extraction:1", Fragmentos = [
                new() { ReferenciaExtraccion = "extraction:1", IdFragmento = "fragment:1", Orden = 0 },
                new() { ReferenciaExtraccion = extraccion, IdFragmento = id, Orden = orden, Pagina = pagina }] });
        Assert.Throws<StorageProcessingException>(() => SolicitudContextoReglas.ValidarProyeccion(Ambito, entrada));
    }

    [Fact]
    public void Referencias_ConservanPaginaDesconocidaSinFabricarTexto()
    {
        var fragmento = new SolicitudFragmentoReferencia { ReferenciaExtraccion = "extraction:1", IdFragmento = "fragment:1" };
        var entrada = CrearProyeccion(new SolicitudDocumentoProyeccion { Identidad = new(Ambito, "gabinete001", 7), Estado = "ready",
            VersionOrigen = "v1", ReferenciaExtraccion = "extraction:1", Fragmentos = [fragmento] });
        SolicitudContextoReglas.ValidarProyeccion(Ambito, entrada);
        Assert.Null(fragmento.Pagina);
        Assert.DoesNotContain(typeof(SolicitudFragmentoFila).GetProperties(), p => p.Name is "Text" or "ChunkText" or "SummaryText");
    }

    [Theory]
    [InlineData("C:\\documento.pdf")]
    [InlineData("https://servidor/archivo?token=secreto")]
    [InlineData("/documentos/original.pdf")]
    [InlineData("file:documento")]
    [InlineData("fragmento\nsecreto")]
    public void Referencias_NoAdmitenRutasUrlsNiControles(string valor) =>
        Assert.ThrowsAny<Exception>(() => SolicitudContextoReglas.ValidarReferencia(valor));

    [Fact]
    public void Inventario_RechazaDocumentosDeOtroAmbitoYDuplicados()
    {
        var ajeno = new SolicitudDocumentoProyeccion { Identidad = new(Ambito with { ScopeKey = "otro" }, "gabinete001", 7) };
        Assert.Throws<StorageProcessingException>(() => SolicitudContextoReglas.ValidarProyeccion(Ambito, CrearProyeccion(ajeno)));
        var propio = new SolicitudDocumentoProyeccion { Identidad = new(Ambito, "gabinete001", 7) };
        Assert.Throws<StorageProcessingException>(() => SolicitudContextoReglas.ValidarProyeccion(Ambito, CrearProyeccion(propio, propio)));
    }

    [Fact]
    public async Task ErrorDeLectura_ConservaCausaPrincipalYRollbackSecundario()
    {
        var (repositorio, motor, transaccion, _) = CrearRepositorio();
        var principal = new InvalidOperationException("password=secreto C:\\privado\\archivo SQL SELECT");
        var secundaria = new InvalidOperationException("rollback privado");
        motor.Setup(m => m.GetAllBeginTransAsync<SolicitudContextoFila>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ThrowsAsync(principal);
        transaccion.Setup(t => t.Rollback()).Throws(secundaria);
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repositorio.ConsultarContextoAsync(Ambito, "RA:123"));
        Assert.Same(principal, error.Diagnostic.Cause);
        Assert.Same(secundaria, error.Diagnostic.Secondary.Single().Cause);
        Assert.DoesNotContain("secreto", error.Message);
        transaccion.Verify(t => t.Commit(), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ResultadoFallido_ConservaCausaDisponibleOSuAusencia(bool conocida)
    {
        var (repositorio, motor, transaccion, _) = CrearRepositorio();
        var causa = conocida ? new InvalidOperationException("diagnostico privado") : null;
        var resultado = new QueryResult<SolicitudContextoFila> { Success = false, ErrorMessage = "mensaje proveedor secreto" };
        typeof(QueryResult<SolicitudContextoFila>).GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(resultado, causa);
        motor.Setup(m => m.GetAllBeginTransAsync<SolicitudContextoFila>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true)).ReturnsAsync(resultado);
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repositorio.ConsultarContextoAsync(Ambito, "RA:123"));
        var controlado = Assert.IsType<StorageProcessingException>(error.Diagnostic.Cause);
        Assert.Equal("SOLICITUD_CONTEXTO_BASE_DATOS_FALLO", controlado.Code);
        Assert.Same(causa, controlado.InnerException);
        Assert.DoesNotContain("secreto", controlado.Message);
        transaccion.Verify(t => t.Rollback(), Times.Once);
    }

    [Fact]
    public async Task CancelacionDuranteLectura_RevierteYConservaToken()
    {
        var (repositorio, motor, transaccion, _) = CrearRepositorio();
        using var cancelacion = new CancellationTokenSource();
        motor.Setup(m => m.GetAllBeginTransAsync<SolicitudContextoFila>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .Returns(() => { cancelacion.Cancel(); throw new OperationCanceledException(cancelacion.Token); });
        var error = await Assert.ThrowsAsync<OperationCanceledException>(() => repositorio.ConsultarContextoAsync(Ambito, "RA:123", cancelacion.Token));
        Assert.Equal(cancelacion.Token, error.CancellationToken);
        Assert.IsType<DatabaseOperationDiagnosticException>(error.InnerException);
        transaccion.Verify(t => t.Rollback(), Times.Once);
        transaccion.Verify(t => t.Commit(), Times.Never);
    }

    private static SolicitudContextoProyeccion CrearProyeccion(params SolicitudDocumentoProyeccion[] documentos) =>
        new() { IdentidadResuelta = "RA:123", EventoOrigen = "evento:1", Documentos = documentos };

    private static (SolicitudDocumentalContextIndexRepository, Mock<IDapperCrudEngine>, Mock<IDbTransaction>, Mock<IDbConnectionFactory>) CrearRepositorio()
    {
        var conexiones = new Mock<IDbConnectionFactory>();
        var conexion = new Mock<IDbConnection>();
        var transaccion = new Mock<IDbTransaction>();
        var motor = new Mock<IDapperCrudEngine>();
        conexiones.Setup(c => c.GetAvailableAliases()).Returns(["DA"]);
        conexiones.Setup(c => c.ProviderBsd()).Returns("mysql");
        conexiones.Setup(c => c.GetOpenConnectionAsync("DA")).ReturnsAsync(conexion.Object);
        conexion.Setup(c => c.BeginTransaction(IsolationLevel.ReadCommitted)).Returns(transaccion.Object);
        return (new(conexiones.Object, motor.Object), motor, transaccion, conexiones);
    }
}
