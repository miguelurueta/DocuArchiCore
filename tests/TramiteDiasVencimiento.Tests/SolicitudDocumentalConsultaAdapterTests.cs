using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitudDocumentalConsultaAdapterTests
{
    [Theory]
    [InlineData("RADICACION", "RADICADO")]
    [InlineData("RADICACION", "ENLASE")]
    [InlineData("WORKFLOW", "ENLASE")]
    public async Task ConsultaUsaContextoCanonicoAntesDelListado(string origen, string campo)
    {
        var contexto = CrearContexto(origen);
        var resuelto = CrearResuelto(campo, origen == "WORKFLOW" ? 3 : null);
        var esperado = CrearListado();
        var orden = new List<string>();
        ListaDocumentosRadicadosTreeQueryRequestDto? enviado = null;
        var contextos = new Mock<IContextoDocumentalRadicadoService>(MockBehavior.Strict);
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        contextos.Setup(x => x.ResolveAsync(contexto, It.IsAny<CancellationToken>()))
            .Callback(() => orden.Add("context"))
            .ReturnsAsync(resuelto);
        documentos.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "documentada"))
            .Callback<ListaDocumentosRadicadosTreeQueryRequestDto, string>((query, _) =>
            { enviado = query; orden.Add("read-rows"); })
            .ReturnsAsync(esperado);

        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(contexto, 3, 17);

        Assert.True(resultado.Exitoso);
        Assert.Equal(new[] { "context", "read-rows" }, orden);
        Assert.Same(resuelto, resultado.Contexto);
        Assert.Same(esperado, resultado.Listado);
        Assert.NotNull(enviado);
        Assert.Equal("CANONICO", enviado.NombreGabinete);
        Assert.Equal("RAD-PERSISTIDO", enviado.Radicado);
        Assert.Equal(campo, enviado.CampoRadicado);
        Assert.Equal("CONSULTA", enviado.SourceModule);
        Assert.Equal("documentsOnly", enviado.DocumentRelationScope);
        Assert.Equal(origen, enviado.ResolutionSource);
        Assert.Equal(3, enviado.Page);
        Assert.Equal(17, enviado.PageSize);
        Assert.Empty(enviado.StructuredFilters);
        Assert.False(enviado.IncludeConfig);
        Assert.Equal(true, enviado.EnablePagination);
        Assert.Equal(false, enviado.EnableColumnFilters);
        Assert.Equal(resuelto.Data!.IdTareaWorkflow, enviado.IdTareaWorkflow);
        documentos.VerifyAll();
        contextos.VerifyAll();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task ContextoFallidoOSinDataImpideListado(bool exito, bool conData)
    {
        var causa = new InvalidOperationException("internal-context-cause");
        var resuelto = new ContextoDocumentalServiceResult(exito, 403, "DENIED",
            conData ? CrearResuelto().Data : null, causa);
        var contextos = new Mock<IContextoDocumentalRadicadoService>();
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        contextos.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(resuelto);

        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20);

        Assert.False(resultado.Exitoso);
        Assert.Equal("context", resultado.Etapa);
        Assert.Same(resuelto, resultado.Contexto);
        Assert.Same(causa, resultado.Causa);
        documentos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("", "ENLASE", "RAD-PERSISTIDO")]
    [InlineData("CANONICO", "", "RAD-PERSISTIDO")]
    [InlineData("CANONICO", "NUMERORADICA", "RAD-PERSISTIDO")]
    [InlineData("CANONICO", "ENLASE", "")]
    public async Task ContextoCanonicoIncompletoNoSeSustituyePorDatosDeEntrada(
        string gabinete, string campo, string radicado)
    {
        var contextos = new Mock<IContextoDocumentalRadicadoService>();
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        contextos.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, "OK", new()
            { NombreGabinete = gabinete, CampoRadicado = campo, Radicado = radicado }));

        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20);

        Assert.False(resultado.Exitoso);
        Assert.Equal(ContextoDocumentalErrorCatalog.ConfigurationInvalid, resultado.Contexto?.Code);
        documentos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 20, "RADICACION")]
    [InlineData(1, 0, "RADICACION")]
    [InlineData(-1, 20, "WORKFLOW")]
    [InlineData(1, 20, "MIGRACION")]
    public async Task EntradaInternaInvalidaNoInvocaDependencias(int pagina, int tamano, string origen)
    {
        var contextos = new Mock<IContextoDocumentalRadicadoService>(MockBehavior.Strict);
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(origen), pagina, tamano);
        Assert.False(resultado.Exitoso);
        Assert.Equal("validate", resultado.Etapa);
        contextos.VerifyNoOtherCalls();
        documentos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ContextoNullNoInvocaDependencias()
    {
        var contextos = new Mock<IContextoDocumentalRadicadoService>(MockBehavior.Strict);
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(null, 1, 20);
        Assert.False(resultado.Exitoso);
        contextos.VerifyNoOtherCalls();
        documentos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FalloLegacyODataNullNoSeConvierteEnEmpty(bool exitoLegacy)
    {
        var legacy = new ResultadoLecturaListadoDocumental
        { success = exitoLegacy, data = null!, message = "raw-secret", CodigoResultado = 987,
            MensajeOrigen = @"C:\private\original.pdf", errors = ["provider-secret"] };
        var contextos = CrearResolutor();
        var documentos = new Mock<IListaDocumentosRadicadosRepository>();
        documentos.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
            It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), It.IsAny<string>())).ReturnsAsync(legacy);

        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20);

        Assert.False(resultado.Exitoso);
        Assert.Equal("read-rows", resultado.Etapa);
        Assert.Same(legacy, resultado.Listado);
        Assert.Equal(987, Assert.IsType<ResultadoLecturaListadoDocumental>(resultado.Listado).CodigoResultado);
        var json = JsonSerializer.Serialize(resultado);
        Assert.DoesNotContain("raw-secret", json);
        Assert.DoesNotContain("provider-secret", json);
        Assert.DoesNotContain("private", json);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExcepcionConservaInstanciaYCadenaEnEtapaCorrecta(bool desdeContexto)
    {
        var causa = new InvalidOperationException("raw-secret", new Exception("inner-secret"));
        var contextos = CrearResolutor();
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        if (desdeContexto)
            contextos.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(causa);
        else
            documentos.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), It.IsAny<string>())).ThrowsAsync(causa);

        var resultado = await new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
            .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20);

        Assert.False(resultado.Exitoso);
        Assert.Equal(desdeContexto ? "context" : "read-rows", resultado.Etapa);
        Assert.Same(causa, resultado.Causa);
        Assert.Same(causa.InnerException, resultado.Causa!.InnerException);
        Assert.DoesNotContain("secret", JsonSerializer.Serialize(resultado));
        if (desdeContexto) documentos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancelacionPreviaNoIniciaLecturas()
    {
        using var cancelacion = new CancellationTokenSource();
        cancelacion.Cancel();
        var contextos = new Mock<IContextoDocumentalRadicadoService>(MockBehavior.Strict);
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
                .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20, cancelacion.Token));
        contextos.VerifyNoOtherCalls();
        documentos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancelacionTrasResolverImpideListadoYPropagaToken()
    {
        using var cancelacion = new CancellationTokenSource();
        var contextos = new Mock<IContextoDocumentalRadicadoService>();
        var documentos = new Mock<IListaDocumentosRadicadosRepository>(MockBehavior.Strict);
        contextos.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), cancelacion.Token))
            .Callback(() => cancelacion.Cancel()).ReturnsAsync(CrearResuelto());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
                .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20, cancelacion.Token));
        contextos.VerifyAll();
        documentos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancelacionDuranteListadoNoDevuelveExito()
    {
        using var cancelacion = new CancellationTokenSource();
        var contextos = CrearResolutor();
        var documentos = new Mock<IListaDocumentosRadicadosRepository>();
        documentos.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), It.IsAny<string>()))
            .ReturnsAsync(() => { cancelacion.Cancel(); return CrearListado(); });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new SolicitudDocumentalConsultaAdapter(contextos.Object, documentos.Object)
                .ConsultarDocumentosRelacionadosSolicitudAsync(CrearContexto(), 1, 20, cancelacion.Token));
    }

    private static ContextoDocumentalRequest CrearContexto(string origen = "RADICACION") =>
        new("RAD-ENTRADA", null, origen, origen == "WORKFLOW" ? null : "entrante",
            origen == "WORKFLOW" ? 2 : null, origen == "WORKFLOW" ? 3 : null,
            141, " documentada ", origen == "WORKFLOW" ? "workflow-servidor" : null,
            "req-431", "actor", origen == "WORKFLOW" ? null : 141,
            origen == "WORKFLOW" ? "GESTION_RESPUESTA" : null);

    private static ContextoDocumentalServiceResult CrearResuelto(string campo = "ENLASE", int? tareaWorkflow = null) =>
        new(true, 200, "OK", new ContextoDocumentalRadicadoDto
        { NombreGabinete = "CANONICO", CampoRadicado = campo, Radicado = "RAD-PERSISTIDO", IdTareaWorkflow = tareaWorkflow });

    private static AppResponses<ListaDocumentosRadicadosQueryResultDto> CrearListado() =>
        new() { success = true, data = new() { TotalRecords = 1, Rows = [new() { ID = 10 }] } };

    private static Mock<IContextoDocumentalRadicadoService> CrearResolutor()
    {
        var mock = new Mock<IContextoDocumentalRadicadoService>();
        mock.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearResuelto());
        return mock;
    }
}
