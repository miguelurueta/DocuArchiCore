using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OcrProcedenciaPaginasTests
{
    [Fact]
    public async Task Fragmentacion_respeta_pagina_vacia_offsets_solapamiento_y_hash()
    {
        var (servicio, repo, filas) = CrearServicio(5, 2);
        const string texto = "ABCDEFGH12345678";
        var resultado = await servicio.CrearFragmentosPorPaginaAsync(1, 2, texto,
            [new(1, 0, 8), new(2, 8, 0), new(3, 8, 8)], "DA", "actor");
        Assert.True(resultado.Success);
        Assert.Equal(new int?[] { 1, 1, 3, 3 }, filas.Select(f => f.PageNumber));
        Assert.Equal(new[] { 0, 3, 8, 11 }, filas.Select(f => f.CharStart!.Value));
        Assert.Equal(new[] { 5, 8, 13, 16 }, filas.Select(f => f.CharEnd!.Value));
        Assert.Equal(Enumerable.Range(0, 4), filas.Select(f => f.ChunkIndex));
        Assert.All(filas, f => {
            Assert.Equal(texto.Substring(f.CharStart!.Value, f.CharEnd!.Value - f.CharStart.Value), f.ChunkText);
            Assert.Equal(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(f.ChunkText))).ToLowerInvariant(), f.ChunkHash);
        });
        repo.Verify(r => r.CreateManyAsync(It.IsAny<IReadOnlyList<OcrTextChunk>>(), "DA", "actor"), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Procedencia_ausente_conserva_null_sin_deducir_pagina_de_indice(bool contratoHistorico)
    {
        var (servicio, _, filas) = CrearServicio(3, 1);
        const string texto = "AB\fCDEF";
        var resultado = contratoHistorico
            ? await servicio.ChunkAsync(1, 2, texto, "DA", "actor")
            : await servicio.CrearFragmentosPorPaginaAsync(1, 2, texto, [], "DA", "actor");
        Assert.True(resultado.Success); Assert.True(filas.Count > 1);
        Assert.All(filas, f => Assert.Null(f.PageNumber));
        Assert.Equal(new[] { 0, 2, 4 }, filas.Select(f => f.CharStart!.Value));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task Mapa_incoherente_rechaza_antes_de_persistir(int variante)
    {
        var (servicio, repo, filas) = CrearServicio(10, 0);
        TramoPaginaOcr[] mapa = variante switch {
            0 => [new(0, 0, 5)],
            1 => [new(1, 0, 2), new(1, 2, 3)],
            2 => [new(1, 0, 3), new(2, 2, 3)],
            _ => [new(1, 0, 4)]
        };
        var resultado = await servicio.CrearFragmentosPorPaginaAsync(1, 2, "ABCDE", mapa, "DA", "actor");
        Assert.False(resultado.Success); Assert.Equal("OCR_CHUNK_PAGE_MAP_INVALID", resultado.ErrorCode);
        Assert.Empty(filas); repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Pagina_vacia_no_fabrica_chunk_y_cancelacion_no_escribe()
    {
        var (servicio, repo, filas) = CrearServicio(10, 0);
        Assert.True((await servicio.CrearFragmentosPorPaginaAsync(1, 2, "", [new(1, 0, 0)], "DA", "actor")).Success);
        Assert.Empty(filas);
        using var cancelacion = new CancellationTokenSource(); cancelacion.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => servicio.CrearFragmentosPorPaginaAsync(1, 2, "texto", [new(1, 0, 5)], "DA", "actor", cancelacion.Token));
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Pdf_real_con_pagina_vacia_conserva_pagina_fisica_y_texto_historico()
    {
        var ruta = CrearPdf();
        try {
            var lectura = ProcedenciaPaginasOcr.ExtraerTextoPdfPorPaginas(ruta, 1000);
            Assert.Equal(new[] { 1, 2, 3 }, lectura.Paginas.Select(p => p.NumeroPagina));
            Assert.Equal(0, lectura.Paginas[1].LongitudCaracteres);
            Assert.Contains("PAGINA UNO", lectura.Texto); Assert.Contains("PAGINA TRES", lectura.Texto);
            Assert.Equal(lectura.Texto.Length, lectura.Paginas.Sum(p => p.LongitudCaracteres));
            Assert.Equal(lectura.Texto.IndexOf("PAGINA TRES", StringComparison.Ordinal), lectura.Paginas[2].InicioCaracter);
            var (servicio, _, filas) = CrearServicio(1000, 0);
            Assert.True((await servicio.CrearFragmentosPorPaginaAsync(1, 2, lectura.Texto, lectura.Paginas, "DA", "actor")).Success);
            Assert.Equal(new int?[] { 1, 3 }, filas.Select(f => f.PageNumber));
            Assert.Equal(lectura.Texto, string.Concat(filas.Select(f => f.ChunkText)));
            var recortado = ProcedenciaPaginasOcr.ExtraerTextoPdfPorPaginas(ruta, 5);
            Assert.Equal(lectura.Texto[..5], recortado.Texto);
            Assert.Equal(1, Assert.Single(recortado.Paginas).NumeroPagina);
            Assert.Equal(5, recortado.Paginas[0].LongitudCaracteres);
        }
        finally { File.Delete(ruta); }
    }

    [Fact]
    public async Task Tsv_real_acredita_paginas_y_separadores_sin_desplazar_vacia_intermedia()
    {
        const string texto = "UNO\n\f\fTRES\n\f";
        const string tsv = "level\tpage_num\tblock_num\n1\t1\t0\n1\t2\t0\n1\t3\t0\n";
        var mapa = ProcedenciaPaginasOcr.ObtenerPaginasTesseract(texto, tsv);
        Assert.NotNull(mapa); Assert.Equal(new[] { 1, 2, 3 }, mapa.Select(p => p.NumeroPagina));
        var (servicio, _, filas) = CrearServicio(100, 0);
        Assert.True((await servicio.CrearFragmentosPorPaginaAsync(1, 2, texto, mapa, "DA", "actor")).Success);
        Assert.Equal(new int?[] { 1, 3 }, filas.Select(f => f.PageNumber));
        Assert.Equal(texto.IndexOf("TRES", StringComparison.Ordinal), filas[1].CharStart);
    }

    [Theory]
    [InlineData("texto", "")]
    [InlineData("UNO\fDOS", "level\tpage_num\tblock_num\n1\t1\t0\n")]
    [InlineData("UNO\fDOS", "level\tpage_num\tblock_num\n1\t1\t0\n1\t3\t0\n")]
    public void Tsv_sin_procedencia_coherente_no_inventa_paginas(string texto, string tsv)
        => Assert.Null(ProcedenciaPaginasOcr.ObtenerPaginasTesseract(texto, tsv));

    [Fact]
    public void Metadata_interna_no_amplia_json_y_tsv_unipagina_acredita_uno()
    {
        const string texto = "TEXTO\n\f";
        var mapa = ProcedenciaPaginasOcr.ObtenerPaginasTesseract(texto, "level\tpage_num\tblock_num\n1\t1\t0\n");
        Assert.NotNull(mapa); Assert.Equal(1, Assert.Single(mapa).NumeroPagina);
        var resultado = RespuestaHistoricalOcrResult.Ok(texto, "TesseractLocal", "spa", 90, 1);
        resultado.Paginas = mapa;
        Assert.DoesNotContain("Paginas", JsonSerializer.Serialize(resultado));
    }

    [Fact]
    public async Task Implementacion_legacy_no_descarta_paginas_silenciosamente()
    {
        IOcrTextChunkService legacy = new FragmentadorAnterior();
        var conocido = await legacy.CrearFragmentosPorPaginaAsync(1, 2, "texto", [new(1, 0, 5)], "DA", "actor");
        Assert.False(conocido.Success); Assert.Equal("OCR_CHUNK_PAGE_MAP_UNSUPPORTED", conocido.ErrorCode);
        Assert.True((await legacy.CrearFragmentosPorPaginaAsync(1, 2, "texto", null, "DA", "actor")).Success);
    }

    private sealed class FragmentadorAnterior : IOcrTextChunkService
    {
        public Task<OcrTextChunkResult> ChunkAsync(long ocrJobId, long artifactId, string text, string defaultDbAlias, string usuario, CancellationToken cancellationToken = default)
            => Task.FromResult(new OcrTextChunkResult { Success = true });
    }

    private static (OcrTextChunkService Servicio, Mock<IOcrTextChunkRepository> Repo, List<OcrTextChunk> Filas) CrearServicio(int maximo, int overlap)
    {
        var filas = new List<OcrTextChunk>(); var repo = new Mock<IOcrTextChunkRepository>(MockBehavior.Strict);
        repo.Setup(r => r.CreateManyAsync(It.IsAny<IReadOnlyList<OcrTextChunk>>(), "DA", "actor"))
            .Callback<IReadOnlyList<OcrTextChunk>, string, string>((chunks, _, _) => filas.AddRange(chunks))
            .ReturnsAsync((IReadOnlyList<long>)[]);
        var opciones = Options.Create(new RespuestaHistoricalOcrOptions { TextChunking = new() { Enabled = true, MaxCharsPerChunk = maximo, OverlapChars = overlap } });
        return (new(repo.Object, opciones, NullLogger<OcrTextChunkService>.Instance), repo, filas);
    }

    private static string CrearPdf()
    {
        var ruta = Path.Combine(Path.GetTempPath(), "scrum433-paginas-" + Guid.NewGuid().ToString("N") + ".pdf");
        using var pdf = new PdfDocument(new PdfWriter(ruta));
        var fuente = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        for (var numero = 1; numero <= 3; numero++) {
            var pagina = pdf.AddNewPage();
            if (numero == 2) continue;
            new PdfCanvas(pagina).BeginText().SetFontAndSize(fuente, 12).MoveText(36, 700)
                .ShowText(numero == 1 ? "PAGINA UNO" : "PAGINA TRES").EndText();
        }
        return ruta;
    }
}
