using System.Text;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Office;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalDocumentExtractionServiceTests : IDisposable
{
    private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), "docuarchi-context-history-extract-tests", Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task RunBatchAsync_CuandoForceNoTieneReason_RetornaErrorSinLeerIndice()
    {
        var documentIndex = new Mock<IRespuestaHistoricalDocumentIndexRepository>(MockBehavior.Strict);
        var service = CreateService(documentIndex: documentIndex);

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-force",
            Force = true,
            Documents = [new() { StableSourceId = "historico:principal:10:gab:15416" }]
        });

        Assert.False(result.success);
        Assert.Equal("failed", result.meta?.Status);
        Assert.Contains(result.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_DOC_REASON_REQUIRED");
        documentIndex.Verify(
            x => x.GetByStableSourceIdAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task RunBatchAsync_ExtraeTxtYActualizaIndiceSinExponerRuta()
    {
        var stableSourceId = "historico:principal:10:gab:15416";
        var finalFolder = Path.Combine(_tempRoot, "gab2", "00015");
        Directory.CreateDirectory(finalFolder);
        File.WriteAllText(Path.Combine(finalFolder, "DIG00015416.txt"), new string('A', 620));

        var documentIndex = BuildDocumentIndex(stableSourceId);
        var events = BuildEventRepository();
        var operations = BuildOperationRepository();
        var service = CreateService(
            documentIndex: documentIndex,
            events: events,
            operations: operations,
            locationRepository: BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1).Object,
            routeRepository: BuildRouteRepository(Route(_tempRoot, orden: 1, id: 10)).Object);

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-txt",
            OperationId = "op-txt",
            Documents = [new() { StableSourceId = stableSourceId }],
            FragmentMaxChars = 20
        });

        Assert.True(result.success);
        Assert.Equal("success", result.data.MetaStatus);
        Assert.Equal(1, result.data.ReadyCount);
        Assert.Equal(1, result.data.ProcessedCount);
        Assert.Equal(3, result.data.Items[0].FragmentCount);
        Assert.DoesNotContain(_tempRoot, result.message, StringComparison.OrdinalIgnoreCase);

        documentIndex.Verify(
            x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.stable_source_id == stableSourceId
                    && r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.Ready
                    && r.fragment_count == 3
                    && !string.IsNullOrWhiteSpace(r.content_hash)
                    && !string.IsNullOrWhiteSpace(r.fragments_json)),
                "DA",
                "req-txt"),
            Times.Once);
        documentIndex.Verify(
            x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), "DA", "req-txt"),
            Times.Exactly(3));
        events.Verify(
            x => x.InsertAsync(
                It.Is<RespuestaHistoricalContextEventRecord>(r => r.event_type == "document_extraction" && r.event_status == RespuestaHistoricalDocumentExtractionStatuses.Ready),
                "DA",
                "req-txt"),
            Times.Once);
        operations.Verify(
            x => x.InsertAsync(
                It.Is<RespuestaHistoricalIndexOperationRecord>(r => r.operation_type == "document_extraction" && r.operation_id == "op-txt"),
                "DA",
                "req-txt"),
            Times.Once);
    }

    [Fact]
    public async Task RunBatchAsync_CuandoArchivoEsImagen_DejaPendienteOcr()
    {
        var stableSourceId = "historico:principal:10:gab:15416";
        var finalFolder = Path.Combine(_tempRoot, "gab2", "00015");
        Directory.CreateDirectory(finalFolder);
        File.WriteAllText(Path.Combine(finalFolder, "DIG00015416.tif"), "tif-content");

        var documentIndex = BuildDocumentIndex(stableSourceId);
        var service = CreateService(
            documentIndex: documentIndex,
            events: BuildEventRepository(),
            operations: BuildOperationRepository(),
            locationRepository: BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1).Object,
            routeRepository: BuildRouteRepository(Route(_tempRoot, orden: 1, id: 10)).Object);

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-tif",
            OperationId = "op-tif",
            Documents = [new() { StableSourceId = stableSourceId }]
        });

        Assert.True(result.success);
        Assert.Equal(1, result.data.PendingOcrCount);
        Assert.Equal(RespuestaHistoricalDocumentExtractionStatuses.PendingOcr, result.data.Items[0].ExtractionStatus);
        documentIndex.Verify(
            x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.PendingOcr
                    && r.fragment_count == 0),
                "DA",
                "req-tif"),
            Times.Once);
        documentIndex.Verify(
            x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task RunBatchAsync_CuandoIncludeOcrYMotorDeshabilitado_MantienePendingOcrConCodigoOperativo()
    {
        var stableSourceId = "historico:principal:10:gab:15416";
        var finalFolder = Path.Combine(_tempRoot, "gab2", "00015");
        Directory.CreateDirectory(finalFolder);
        File.WriteAllText(Path.Combine(finalFolder, "DIG00015416.tif"), "tif-content");

        var ocr = new Mock<IRespuestaHistoricalOcrEngine>();
        ocr.Setup(x => x.ExtractAsync(
                It.IsAny<RespuestaHistoricalOcrRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(RespuestaHistoricalOcrResult.Fail(
                "CTX_HIST_OCR_DISABLED",
                "OCR deshabilitado por configuracion",
                "TesseractLocal",
                "spa+eng",
                5,
                retryable: false));

        var documentIndex = BuildDocumentIndex(stableSourceId);
        var events = BuildEventRepository();
        var service = CreateService(
            documentIndex: documentIndex,
            events: events,
            operations: BuildOperationRepository(),
            locationRepository: BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1).Object,
            routeRepository: BuildRouteRepository(Route(_tempRoot, orden: 1, id: 10)).Object,
            ocrEngine: ocr.Object);

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-ocr-disabled",
            OperationId = "op-ocr-disabled",
            IncludeOcr = true,
            Documents = [new() { StableSourceId = stableSourceId }]
        });

        Assert.True(result.success);
        Assert.Equal(1, result.data.PendingOcrCount);
        Assert.Equal(1, result.data.OcrProcessedCount);
        Assert.Equal(1, result.data.OcrPendingCount);
        Assert.True(result.data.Items[0].OcrAttempted);
        Assert.Equal("CTX_HIST_OCR_DISABLED", result.data.Items[0].ErrorCode);
        documentIndex.Verify(
            x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.PendingOcr
                    && r.extraction_error_code == "CTX_HIST_OCR_DISABLED"
                    && r.fragment_count == 0
                    && r.metadata_json != null
                    && r.metadata_json.Contains("TesseractLocal")),
                "DA",
                "req-ocr-disabled"),
            Times.Once);
        documentIndex.Verify(
            x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
        events.Verify(
            x => x.InsertAsync(
                It.Is<RespuestaHistoricalContextEventRecord>(r => r.event_type == "document_extraction_ocr" && r.event_status == "ocr_started"),
                "DA",
                "req-ocr-disabled"),
            Times.Once);
        events.Verify(
            x => x.InsertAsync(
                It.Is<RespuestaHistoricalContextEventRecord>(r => r.event_type == "document_extraction_ocr" && r.error_code == "CTX_HIST_OCR_DISABLED"),
                "DA",
                "req-ocr-disabled"),
            Times.Once);
    }

    [Fact]
    public async Task OcrEngine_CuandoPdfYOcrMyPdfNoExiste_RetornaCodigoOperativo()
    {
        var pdfPath = Path.Combine(_tempRoot, "digitalizado.pdf");
        Directory.CreateDirectory(_tempRoot);
        await File.WriteAllTextAsync(pdfPath, "%PDF-1.4");

        var engine = new TesseractRespuestaHistoricalOcrEngine(
            Options.Create(new RespuestaHistoricalOcrOptions
            {
                Enabled = true,
                Provider = "OcrMyPdfLocal",
                OcrMyPdfExecutablePath = Path.Combine(_tempRoot, "missing-ocrmypdf.exe"),
                ArtifactsRootPath = Path.Combine(_tempRoot, "artifacts"),
                Languages = "eng"
            }),
            NullLogger<TesseractRespuestaHistoricalOcrEngine>.Instance);

        var result = await engine.ExtractAsync(new RespuestaHistoricalOcrRequest
        {
            FilePath = pdfPath,
            Extension = ".pdf",
            RequestId = "req-ocrmypdf-missing",
            StableSourceId = "historico:principal:615:CORRESPO:9706",
            DocumentContextId = 4,
            IdDocumento = 9706,
            Gabinete = "CORRESPO"
        });

        Assert.False(result.Success);
        Assert.Equal("OcrMyPdfLocal", result.Provider);
        Assert.Equal("CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND", result.ErrorCode);
        Assert.True(result.IsRetryable);
    }

    [Fact]
    public async Task RunBatchAsync_CuandoTextoExtraidoEsIlegible_DejaPendienteOcrSinFragmentos()
    {
        var stableSourceId = "historico:principal:10:gab:15416";
        var finalFolder = Path.Combine(_tempRoot, "gab2", "00015");
        Directory.CreateDirectory(finalFolder);
        File.WriteAllText(Path.Combine(finalFolder, "DIG00015416.txt"), string.Concat(Enumerable.Repeat("ï¡ï¢ï£ï¤ï¥ï¦ ", 40)));

        var documentIndex = BuildDocumentIndex(stableSourceId);
        documentIndex
            .Setup(x => x.CountFragmentsByDocumentContextIdsAsync(
                It.Is<IReadOnlyCollection<long>>(ids => ids.Contains(123)),
                "DA",
                "req-low-quality"))
            .ReturnsAsync(Success(1, "success", "req"));
        var events = BuildEventRepository();
        var service = CreateService(
            documentIndex: documentIndex,
            events: events,
            operations: BuildOperationRepository(),
            locationRepository: BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1).Object,
            routeRepository: BuildRouteRepository(Route(_tempRoot, orden: 1, id: 10)).Object);

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-low-quality",
            OperationId = "op-low-quality",
            Documents = [new() { StableSourceId = stableSourceId }]
        });

        Assert.True(result.success);
        Assert.Equal(1, result.data.PendingOcrCount);
        Assert.Equal(0, result.data.ReadyCount);
        Assert.Equal(RespuestaHistoricalDocumentExtractionStatuses.PendingOcr, result.data.Items[0].ExtractionStatus);
        Assert.Equal("CTX_HIST_DOC_LOW_TEXT_QUALITY", result.data.Items[0].ErrorCode);
        Assert.Equal(0, result.data.Items[0].FragmentCount);
        documentIndex.Verify(
            x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.PendingOcr
                    && r.extraction_error_code == "CTX_HIST_DOC_LOW_TEXT_QUALITY"
                    && r.fragment_count == 0
                    && string.IsNullOrWhiteSpace(r.fragments_json)),
                "DA",
                "req-low-quality"),
            Times.Once);
        documentIndex.Verify(
            x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
        documentIndex.Verify(
            x => x.DeleteFragmentsByDocumentContextIdAsync(123, "DA", "req-low-quality"),
            Times.Once);
        events.Verify(
            x => x.InsertAsync(
                It.Is<RespuestaHistoricalContextEventRecord>(r =>
                    r.event_type == "document_extraction"
                    && r.event_status == RespuestaHistoricalDocumentExtractionStatuses.PendingOcr
                    && r.error_code == "CTX_HIST_DOC_LOW_TEXT_QUALITY"),
                "DA",
                "req-low-quality"),
            Times.Once);
    }

    [Fact]
    public async Task RunBatchAsync_ExtraeDocxYGeneraFragmentos()
    {
        var stableSourceId = "historico:principal:10:gab:15416";
        var finalFolder = Path.Combine(_tempRoot, "gab2", "00015");
        Directory.CreateDirectory(finalFolder);
        WriteDocx(
            Path.Combine(finalFolder, "DIG00015416.docx"),
            "Primer parrafo de contexto historico para prueba office.",
            "Segundo parrafo con suficiente texto extraible para generar fragmentos reales.");

        var documentIndex = BuildDocumentIndex(stableSourceId);
        var service = CreateService(
            documentIndex: documentIndex,
            events: BuildEventRepository(),
            operations: BuildOperationRepository(),
            locationRepository: BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1).Object,
            routeRepository: BuildRouteRepository(Route(_tempRoot, orden: 1, id: 10)).Object,
            officeTextExtractor: CreateOfficeTextExtractor());

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-docx",
            OperationId = "op-docx",
            Documents = [new() { StableSourceId = stableSourceId }],
            FragmentMaxChars = 80
        });

        Assert.True(result.success);
        Assert.Equal(1, result.data.ReadyCount);
        Assert.Equal(RespuestaHistoricalDocumentExtractionStatuses.Ready, result.data.Items[0].ExtractionStatus);
        Assert.True(result.data.Items[0].FragmentCount > 0);
        documentIndex.Verify(
            x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.Ready
                    && r.extension == ".docx"
                    && r.fragment_count > 0),
                "DA",
                "req-docx"),
            Times.Once);
        documentIndex.Verify(
            x => x.InsertFragmentAsync(
                It.Is<RespuestaHistoricalDocumentFragmentRecord>(r =>
                    r.fragment_text.Contains("contexto historico", StringComparison.OrdinalIgnoreCase)),
                "DA",
                "req-docx"),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task RunBatchAsync_CuandoDocLegacySinLibreOffice_DejaUnsupported()
    {
        var stableSourceId = "historico:principal:10:gab:15416";
        var finalFolder = Path.Combine(_tempRoot, "gab2", "00015");
        Directory.CreateDirectory(finalFolder);
        File.WriteAllBytes(Path.Combine(finalFolder, "DIG00015416.doc"), [0xD0, 0xCF, 0x11, 0xE0]);

        var documentIndex = BuildDocumentIndex(stableSourceId);
        var service = CreateService(
            documentIndex: documentIndex,
            events: BuildEventRepository(),
            operations: BuildOperationRepository(),
            locationRepository: BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1).Object,
            routeRepository: BuildRouteRepository(Route(_tempRoot, orden: 1, id: 10)).Object,
            officeTextExtractor: CreateOfficeTextExtractor());

        var result = await service.RunBatchAsync(new RespuestaHistoricalDocumentExtractionOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-doc",
            OperationId = "op-doc",
            Documents = [new() { StableSourceId = stableSourceId }]
        });

        Assert.True(result.success);
        Assert.Equal(1, result.data.UnsupportedCount);
        Assert.Equal(RespuestaHistoricalDocumentExtractionStatuses.Unsupported, result.data.Items[0].ExtractionStatus);
        Assert.Equal("CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE", result.data.Items[0].ErrorCode);
        documentIndex.Verify(
            x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.Unsupported
                    && r.extraction_error_code == "CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE"
                    && r.fragment_count == 0),
                "DA",
                "req-doc"),
            Times.Once);
        documentIndex.Verify(
            x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    private static RespuestaHistoricalDocumentExtractionService CreateService(
        Mock<IRespuestaHistoricalDocumentIndexRepository>? documentIndex = null,
        Mock<IRespuestaHistoricalContextEventRepository>? events = null,
        Mock<IRespuestaHistoricalIndexOperationRepository>? operations = null,
        IReemplazoPdfDocumentLocationRepository? locationRepository = null,
        IStorageRouteRepository? routeRepository = null,
        IRespuestaHistoricalOfficeTextExtractor? officeTextExtractor = null,
        IRespuestaHistoricalOcrEngine? ocrEngine = null)
    {
        documentIndex ??= new Mock<IRespuestaHistoricalDocumentIndexRepository>();
        events ??= new Mock<IRespuestaHistoricalContextEventRepository>();
        operations ??= new Mock<IRespuestaHistoricalIndexOperationRepository>();

        return new RespuestaHistoricalDocumentExtractionService(
            documentIndex.Object,
            events.Object,
            operations.Object,
            locationRepository ?? Mock.Of<IReemplazoPdfDocumentLocationRepository>(),
            routeRepository ?? Mock.Of<IStorageRouteRepository>(),
            new StorageFolderLegacyPolicy(),
            new StoragePathResolver(),
            officeTextExtractor ?? Mock.Of<IRespuestaHistoricalOfficeTextExtractor>(),
            ocrEngine ?? Mock.Of<IRespuestaHistoricalOcrEngine>(),
            NullLogger<RespuestaHistoricalDocumentExtractionService>.Instance);
    }

    private static IRespuestaHistoricalOfficeTextExtractor CreateOfficeTextExtractor()
    {
        var options = Options.Create(new RespuestaHistoricalOfficeExtractionOptions
        {
            EnableDocxExtraction = true,
            EnableXlsxExtraction = true,
            EnableLegacyDocConversion = false,
            CleanupArtifacts = true
        });

        return new RespuestaHistoricalOfficeTextExtractor(
            new RespuestaHistoricalLibreOfficeDocConverter(
                options,
                NullLogger<RespuestaHistoricalLibreOfficeDocConverter>.Instance),
            options,
            NullLogger<RespuestaHistoricalOfficeTextExtractor>.Instance);
    }

    private static void WriteDocx(string filePath, params string[] paragraphs)
    {
        using var archive = System.IO.Compression.ZipFile.Open(filePath, System.IO.Compression.ZipArchiveMode.Create);
        var document = archive.CreateEntry("word/document.xml");
        using var writer = new StreamWriter(document.Open(), Encoding.UTF8);
        writer.Write("""
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:body>
""");
        foreach (var paragraph in paragraphs)
        {
            writer.Write("<w:p><w:r><w:t>");
            writer.Write(System.Security.SecurityElement.Escape(paragraph));
            writer.WriteLine("</w:t></w:r></w:p>");
        }
        writer.Write("""
  </w:body>
</w:document>
""");
    }

    private static Mock<IRespuestaHistoricalDocumentIndexRepository> BuildDocumentIndex(string stableSourceId)
    {
        var repository = new Mock<IRespuestaHistoricalDocumentIndexRepository>();
        repository
            .Setup(x => x.GetByStableSourceIdAsync(stableSourceId, "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(new List<RespuestaHistoricalDocumentIndexRecord>
            {
                new()
                {
                    id = 123,
                    stable_source_id = stableSourceId,
                    source_type = "principal",
                    id_respuesta_radicado = 10,
                    id_documento = 15416,
                    gabinete = "gab",
                    extraction_status = "pending",
                    version = 1
                }
            }, "success", "req"));
        repository
            .Setup(x => x.UpdateExtractionAsync(It.IsAny<RespuestaHistoricalDocumentIndexRecord>(), "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(1, "success", "req"));
        repository
            .Setup(x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(1, "success", "req"));
        repository
            .Setup(x => x.CountFragmentsByDocumentContextIdsAsync(It.IsAny<IReadOnlyCollection<long>>(), "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(0, "success", "req"));
        repository
            .Setup(x => x.DeleteFragmentsByDocumentContextIdAsync(It.IsAny<long>(), "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(1, "success", "req"));
        return repository;
    }

    private static Mock<IRespuestaHistoricalContextEventRepository> BuildEventRepository()
    {
        var repository = new Mock<IRespuestaHistoricalContextEventRepository>();
        repository
            .Setup(x => x.InsertAsync(It.IsAny<RespuestaHistoricalContextEventRecord>(), "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(1, "success", "req"));
        return repository;
    }

    private static Mock<IRespuestaHistoricalIndexOperationRepository> BuildOperationRepository()
    {
        var repository = new Mock<IRespuestaHistoricalIndexOperationRepository>();
        repository
            .Setup(x => x.InsertAsync(It.IsAny<RespuestaHistoricalIndexOperationRecord>(), "DA", It.IsAny<string>()))
            .ReturnsAsync(Success(1, "success", "req"));
        return repository;
    }

    private static Mock<IReemplazoPdfDocumentLocationRepository> BuildLocationRepository(long idDocumento, int disco, int carpeta, int paginas)
    {
        var repository = new Mock<IReemplazoPdfDocumentLocationRepository>();
        repository.Setup(x => x.GetLocationByIdAsync("gab", idDocumento, "DA"))
            .ReturnsAsync(new StorageDocumentLocationModel
            {
                IdAlmacen = idDocumento,
                Disco = disco,
                Carpeta = carpeta,
                Paginas = paginas
            });
        return repository;
    }

    private static Mock<IStorageRouteRepository> BuildRouteRepository(params StorageRouteModel[] routes)
    {
        var repository = new Mock<IStorageRouteRepository>();
        repository.Setup(x => x.GetRoutesAsync("gab", "DA")).ReturnsAsync(routes);
        return repository;
    }

    private static StorageRouteModel Route(string root, int orden, int id)
    {
        return new StorageRouteModel
        {
            NombreGabinete = "gab",
            RutaAlmacenamiento = root,
            OrdenRuta = orden,
            IdRuta = id
        };
    }

    private static AppResponses<T> Success<T>(T data, string status, string requestId)
    {
        return new AppResponses<T>
        {
            success = true,
            message = "OK",
            data = data,
            meta = new AppMeta { Status = status, RequestId = requestId },
            errors = []
        };
    }
}
