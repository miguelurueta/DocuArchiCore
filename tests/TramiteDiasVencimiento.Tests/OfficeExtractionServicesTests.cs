using System.IO.Compression;
using ClosedXML.Excel;
using MiApp.DTOs.DTOs.DocumentProcessing.Office;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Artifacts;
using MiApp.Services.Service.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Conversion;
using MiApp.Services.Service.DocumentProcessing.Office.Extraction;
using MiApp.Services.Service.DocumentProcessing.Office.Quality;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Office;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OfficeExtractionServicesTests : IDisposable
{
    private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), "office-extraction-" + Guid.NewGuid().ToString("N"));

    public OfficeExtractionServicesTests()
    {
        Directory.CreateDirectory(_tempRoot);
    }

    [Fact]
    public async Task TextExtractor_DocxExtraeTextoConProveedorDirecto()
    {
        var path = Path.Combine(_tempRoot, "entrada.docx");
        CreateDocx(path, "Texto conocido SCRUM-311");
        var extractor = BuildTextExtractor();

        var result = await extractor.ExtractAsync(BuildTextRequest(path, "docx"));

        Assert.True(result.Success);
        Assert.Equal("OpenXmlDirect", result.Provider);
        Assert.Contains("Texto conocido SCRUM-311", result.Text);
        Assert.False(result.UsedLegacyConversion);
    }

    [Fact]
    public async Task TextExtractor_XlsxExtraeTextoYCuentaHojas()
    {
        var path = Path.Combine(_tempRoot, "entrada.xlsx");
        using (var workbook = new XLWorkbook())
        {
            workbook.AddWorksheet("Uno").Cell(1, 1).Value = "valor hoja uno";
            workbook.AddWorksheet("Dos").Cell(1, 1).Value = "valor hoja dos";
            workbook.SaveAs(path);
        }

        var extractor = BuildTextExtractor();
        var result = await extractor.ExtractAsync(BuildTextRequest(path, "xlsx"));

        Assert.True(result.Success);
        Assert.Equal("ClosedXmlDirect", result.Provider);
        Assert.Equal(2, result.SheetCount);
        Assert.Contains("valor hoja uno", result.Text);
        Assert.Contains("valor hoja dos", result.Text);
    }

    [Theory]
    [InlineData("txt", "PlainTextDirect")]
    [InlineData("csv", "DelimitedTextDirect")]
    [InlineData("tsv", "DelimitedTextDirect")]
    public async Task TextExtractor_TextoPlanoExtraeConEncodingControlado(string extension, string provider)
    {
        var path = Path.Combine(_tempRoot, "entrada." + extension);
        await File.WriteAllTextAsync(path, "columna uno,columna dos");
        var extractor = BuildTextExtractor();

        var result = await extractor.ExtractAsync(BuildTextRequest(path, extension));

        Assert.True(result.Success);
        Assert.Equal(provider, result.Provider);
        Assert.Contains("columna uno", result.Text);
    }

    [Fact]
    public async Task TextExtractor_DocLegacySinLibreOfficeQuedaConverterUnavailable()
    {
        var path = Path.Combine(_tempRoot, "entrada.doc");
        await File.WriteAllTextAsync(path, "legacy");
        var extractor = BuildTextExtractor();

        var result = await extractor.ExtractAsync(BuildTextRequest(path, "doc"));

        Assert.False(result.Success);
        Assert.Equal(OfficeJobStatuses.ConverterUnavailable, result.TerminalStatus);
        Assert.Equal(OfficeErrorCodes.LegacyConverterUnavailable, result.ErrorCode);
    }

    [Fact]
    public void QualityEvaluator_TextoVacioQuedaLowQuality()
    {
        var evaluator = new OfficeTextQualityEvaluator();

        var result = evaluator.Evaluate(new OfficeTextQualityRequest { Text = " " });

        Assert.False(result.IsValid);
        Assert.Equal(OfficeErrorCodes.TextQualityLow, result.ErrorCode);
    }

    [Fact]
    public async Task ExtractionService_GuardaPlainTextFisicoYChunksOffice()
    {
        var inputPath = Path.Combine(_tempRoot, "entrada.txt");
        await File.WriteAllTextAsync(inputPath, "texto extraido para persistencia office");
        var jobRepository = new InMemoryOfficeJobRepository();
        var artifactRepository = new InMemoryOfficeArtifactRepository();
        var chunkRepository = new InMemoryOfficeTextChunkRepository();
        var options = Options.Create(new RespuestaHistoricalOfficeExtractionOptions
        {
            ArtifactsRoot = _tempRoot,
            ArtifactStorage = new OfficeArtifactStorageOptions
            {
                RootPath = _tempRoot,
                RelativeBasePath = "OFFICE",
                CreateDirectories = true
            },
            TextChunking = new OfficeTextChunkOptions
            {
                Enabled = true,
                MaxCharsPerChunk = 10,
                OverlapChars = 0
            }
        });

        var service = new OfficeExtractionService(
            new StaticOfficeConfigurationResolver(),
            jobRepository,
            BuildTextExtractor(),
            new OfficeTextQualityEvaluator(),
            new OfficeArtifactStore(artifactRepository, options, NullLogger<OfficeArtifactStore>.Instance),
            new OfficeTextChunkService(chunkRepository, options, NullLogger<OfficeTextChunkService>.Instance),
            NullLogger<OfficeExtractionService>.Instance);

        var result = await service.ExtractAsync(new OfficeExtractionRequest
        {
            OperationId = "op-311",
            StableSourceId = "src-311",
            InputFilePath = inputPath,
            FileExtension = "txt",
            DefaultDbAlias = "DA",
            Usuario = "tester",
            RequestId = "req-311"
        });

        Assert.True(result.Success);
        Assert.Equal(OfficeJobStatuses.Ready, result.Status);
        Assert.Equal(1, result.OfficeJobId);
        Assert.Equal(4, result.ChunkCount);
        Assert.Single(artifactRepository.Artifacts);
        Assert.Equal(OfficeArtifactTypes.PlainText, artifactRepository.Artifacts[0].ArtifactType);
        Assert.EndsWith("plain_text.txt", artifactRepository.Artifacts[0].ArtifactPath, StringComparison.OrdinalIgnoreCase);
        Assert.True(File.Exists(artifactRepository.Artifacts[0].ArtifactPath));
        Assert.Equal(4, chunkRepository.Chunks.Count);
        Assert.Equal("ready", jobRepository.Jobs[0].Status);
        Assert.Equal(result.TextLength, jobRepository.Jobs[0].TextLength);
    }

    [Fact]
    public async Task DocumentConversion_ModeNoneNoGeneraPdf()
    {
        var inputPath = Path.Combine(_tempRoot, "entrada.docx");
        CreateDocx(inputPath, "sin conversion");
        var service = BuildConversionService(new FakeDocumentConverter(), new FakePdfaValidator(false));

        var result = await service.ConvertAsync(new OfficeConversionRequest
        {
            OfficeJobId = 1,
            OperationId = "op-312",
            StableSourceId = "src-312",
            InputFilePath = inputPath,
            InputExtension = "docx",
            OutputDocumentMode = "none",
            ArtifactsRoot = _tempRoot
        });

        Assert.False(result.Success);
        Assert.Equal(OfficeErrorCodes.ConversionDisabled, result.ErrorCode);
        Assert.Null(result.OutputFilePath);
    }

    [Fact]
    public async Task DocumentConversion_PdfaSinValidadorNoSimulaExito()
    {
        var inputPath = Path.Combine(_tempRoot, "entrada.docx");
        CreateDocx(inputPath, "pdfa");
        var service = BuildConversionService(new FakeDocumentConverter(success: true), new FakePdfaValidator(isAvailable: false));

        var result = await service.ConvertAsync(new OfficeConversionRequest
        {
            OfficeJobId = 2,
            OperationId = "op-312",
            StableSourceId = "src-312",
            InputFilePath = inputPath,
            InputExtension = "docx",
            OutputDocumentMode = "pdfa",
            PdfaVersion = "PDF/A-2b",
            ArtifactsRoot = _tempRoot
        });

        Assert.False(result.Success);
        Assert.True(result.PdfaRequested);
        Assert.False(result.PdfaValidated);
        Assert.Equal(OfficeErrorCodes.PdfaUnavailable, result.ErrorCode);
        Assert.True(File.Exists(result.ManifestPath));
    }

    [Fact]
    public async Task DocumentConversion_ConverterNoConfiguradoQuedaUnavailable()
    {
        var inputPath = Path.Combine(_tempRoot, "entrada.docx");
        CreateDocx(inputPath, "pdf");
        var service = BuildConversionService(new FakeDocumentConverter(success: false, OfficeErrorCodes.ConverterUnavailable), new FakePdfaValidator(false));

        var result = await service.ConvertAsync(new OfficeConversionRequest
        {
            OfficeJobId = 3,
            OperationId = "op-312",
            StableSourceId = "src-312",
            InputFilePath = inputPath,
            InputExtension = "docx",
            OutputDocumentMode = "pdf",
            ArtifactsRoot = _tempRoot,
            ConverterExecutablePath = Path.Combine(_tempRoot, "missing-soffice.exe")
        });

        Assert.False(result.Success);
        Assert.Equal(OfficeJobStatuses.ConverterUnavailable, result.Status);
        Assert.Equal(OfficeErrorCodes.ConverterUnavailable, result.ErrorCode);
    }

    [Fact]
    public async Task DocumentConversion_PdfaValidoMarcaValidated()
    {
        var inputPath = Path.Combine(_tempRoot, "entrada.docx");
        CreateDocx(inputPath, "pdfa valido");
        var service = BuildConversionService(new FakeDocumentConverter(success: true), new FakePdfaValidator(isAvailable: true, isValid: true));

        var result = await service.ConvertAsync(new OfficeConversionRequest
        {
            OfficeJobId = 4,
            OperationId = "op-312",
            StableSourceId = "src-312",
            InputFilePath = inputPath,
            InputExtension = "docx",
            OutputDocumentMode = "pdfa",
            PdfaVersion = "PDF/A-2b",
            ArtifactsRoot = _tempRoot
        });

        Assert.True(result.Success);
        Assert.True(result.PdfaValidated);
        Assert.Equal(OfficeJobStatuses.ConversionCompleted, result.Status);
        Assert.True(File.Exists(result.PdfaValidationReportPath));
    }

    [Fact]
    public async Task DocumentConversion_PdfaInvalidoRetornaValidationFailed()
    {
        var inputPath = Path.Combine(_tempRoot, "entrada.docx");
        CreateDocx(inputPath, "pdfa invalido");
        var service = BuildConversionService(new FakeDocumentConverter(success: true), new FakePdfaValidator(isAvailable: true, isValid: false));

        var result = await service.ConvertAsync(new OfficeConversionRequest
        {
            OfficeJobId = 5,
            OperationId = "op-312",
            StableSourceId = "src-312",
            InputFilePath = inputPath,
            InputExtension = "docx",
            OutputDocumentMode = "pdfa",
            PdfaVersion = "PDF/A-2b",
            ArtifactsRoot = _tempRoot
        });

        Assert.False(result.Success);
        Assert.False(result.PdfaValidated);
        Assert.Equal(OfficeErrorCodes.PdfaValidationFailed, result.ErrorCode);
        Assert.True(File.Exists(result.PdfaValidationReportPath));
        Assert.True(File.Exists(result.ManifestPath));
    }

    [Fact]
    public void RetentionPolicyResolver_ConservaLogsDeFallo()
    {
        var resolver = new OfficeRetentionPolicyResolver();

        var decision = resolver.Resolve(new OfficeRetentionPolicyRequest
        {
            ArtifactType = OfficeArtifactTypes.ConversionStderrLog,
            RetentionPolicy = "success_minimal",
            IsFailureArtifact = true,
            CreatedAt = new DateTime(2026, 7, 2, 0, 0, 0, DateTimeKind.Utc)
        });

        Assert.Equal("failure_diagnostic", decision.EffectiveRetentionPolicy);
        Assert.False(decision.IsTemporary);
        Assert.Null(decision.ExpiresAt);
        Assert.True(decision.PreserveFailureLogs);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    private static OfficeTextExtractor BuildTextExtractor()
    {
        return new OfficeTextExtractor(
            new DisabledLegacyConverter(),
            NullLogger<OfficeTextExtractor>.Instance);
    }

    private static OfficeDocumentConversionService BuildConversionService(
        IOfficeDocumentConverter converter,
        IOfficePdfaValidator validator)
    {
        return new OfficeDocumentConversionService(
            converter,
            validator,
            NullLogger<OfficeDocumentConversionService>.Instance);
    }

    private static OfficeTextExtractionRequest BuildTextRequest(string path, string extension)
    {
        return new OfficeTextExtractionRequest
        {
            OperationId = "op-1",
            StableSourceId = "src-1",
            RequestId = "req-1",
            FilePath = path,
            Extension = extension,
            MaxChars = 120_000,
            EnableLegacyConversion = false
        };
    }

    private static void CreateDocx(string path, string text)
    {
        using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("word/document.xml");
        using var writer = new StreamWriter(entry.Open());
        writer.Write($"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
              <w:body><w:p><w:r><w:t>{text}</w:t></w:r></w:p></w:body>
            </w:document>
            """);
    }

    private sealed class DisabledLegacyConverter : IOfficeLegacyConverter
    {
        public Task<OfficeLegacyConversionResult> ConvertToDocxAsync(
            OfficeTextExtractionRequest request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(OfficeLegacyConversionResult.Fail(
                OfficeErrorCodes.LegacyConverterUnavailable,
                "LibreOffice no configurado.",
                OfficeJobStatuses.ConverterUnavailable));
        }
    }

    private sealed class FakeDocumentConverter : IOfficeDocumentConverter
    {
        private readonly bool _success;
        private readonly string? _errorCode;

        public FakeDocumentConverter(bool success = true, string? errorCode = null)
        {
            _success = success;
            _errorCode = errorCode;
        }

        public async Task<OfficeDocumentConverterResult> ConvertAsync(
            OfficeDocumentConverterRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!_success)
            {
                return new OfficeDocumentConverterResult
                {
                    Success = false,
                    ErrorCode = _errorCode ?? OfficeErrorCodes.ConversionFailed,
                    ErrorMessage = "conversion fake failed"
                };
            }

            Directory.CreateDirectory(request.OutputDirectory);
            var outputPath = Path.Combine(request.OutputDirectory, "entrada.pdf");
            await File.WriteAllTextAsync(outputPath, "%PDF fake", cancellationToken);
            await File.WriteAllTextAsync(request.StdoutLogPath, "stdout", cancellationToken);
            await File.WriteAllTextAsync(request.StderrLogPath, string.Empty, cancellationToken);
            return new OfficeDocumentConverterResult
            {
                Success = true,
                OutputFilePath = outputPath,
                OutputMimeType = "application/pdf"
            };
        }
    }

    private sealed class FakePdfaValidator : IOfficePdfaValidator
    {
        private readonly bool _isAvailable;
        private readonly bool _isValid;

        public FakePdfaValidator(bool isAvailable, bool isValid = false)
        {
            _isAvailable = isAvailable;
            _isValid = isValid;
        }

        public async Task<OfficePdfaValidationResult> ValidateAsync(
            OfficePdfaValidationRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!_isAvailable)
            {
                return new OfficePdfaValidationResult
                {
                    IsAvailable = false,
                    IsValid = false,
                    ErrorCode = OfficeErrorCodes.PdfaUnavailable,
                    ErrorMessage = "validator unavailable"
                };
            }

            await File.WriteAllTextAsync(request.ReportPath, _isValid ? "valid" : "invalid", cancellationToken);
            return new OfficePdfaValidationResult
            {
                IsAvailable = true,
                IsValid = _isValid,
                ReportPath = request.ReportPath,
                ErrorCode = _isValid ? null : OfficeErrorCodes.PdfaValidationFailed,
                ErrorMessage = _isValid ? null : "invalid pdfa"
            };
        }
    }

    private sealed class StaticOfficeConfigurationResolver : IOfficeConfigurationResolver
    {
        public Task<ResolveOfficeConfigurationResponseDto> ResolveAsync(
            ResolveOfficeConfigurationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ResolveOfficeConfigurationResponseDto
            {
                Success = true,
                Provider = "PlainTextDirect",
                ProfileKey = "test",
                ProfileConfigId = 10,
                Snapshot = new OfficeConfigurationSnapshotDto
                {
                    Provider = "PlainTextDirect",
                    ProfileKey = "test",
                    MaxChars = 120_000,
                    EnableTextExtraction = true,
                    EnableLegacyConversion = false,
                    ArtifactPolicy = "default",
                    ResolvedAt = DateTime.UtcNow
                }
            });
        }

        public Task<CreateOfficeJobResponseDto> CreatePreparedJobAsync(
            CreateOfficeJobRequestDto request,
            string usuario,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class InMemoryOfficeJobRepository : IOfficeJobRepository
    {
        public List<OfficeJob> Jobs { get; } = new();

        public Task<long> CreatePreparedJobAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            return CreateQueuedJobAsync(job, defaultDbAlias, usuario);
        }

        public Task<long> CreateQueuedJobAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            job.Id = Jobs.Count + 1;
            Jobs.Add(job);
            return Task.FromResult(job.Id);
        }

        public Task<IReadOnlyList<OfficeJob>> ListPendingAsync(string defaultDbAlias, int maxBatchSize)
        {
            return Task.FromResult<IReadOnlyList<OfficeJob>>(Jobs.Where(x => x.Status == "queued").Take(maxBatchSize).ToList());
        }

        public Task<OfficeJob?> GetByIdAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(x => x.Id == officeJobId));
        }

        public Task<bool> TryStartAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            job.Status = OfficeJobStatuses.Processing;
            job.StartedAt = DateTime.UtcNow;
            job.AttemptCount++;
            return Task.FromResult(true);
        }

        public Task<bool> CompleteAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == job.Id);
            if (current != null)
            {
                current.Status = job.Status;
                current.TextLength = job.TextLength;
                current.PageCount = job.PageCount;
                current.FinishedAt = job.FinishedAt;
            }

            return Task.FromResult(true);
        }

        public Task<bool> FailAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == job.Id);
            if (current != null)
            {
                current.Status = job.Status;
                current.ErrorCode = job.ErrorCode;
                current.ErrorMessage = job.ErrorMessage;
                current.FinishedAt = job.FinishedAt;
            }

            return Task.FromResult(true);
        }

        public Task<bool> ScheduleRetryAsync(long officeJobId, string reason, bool forceRetryReady, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == officeJobId);
            if (current == null)
            {
                return Task.FromResult(false);
            }

            if (current.Status == OfficeJobStatuses.Failed || (forceRetryReady && current.Status == OfficeJobStatuses.Ready))
            {
                current.Status = OfficeJobStatuses.RetryPending;
                current.ErrorCode = "OFFICE_RETRY_SCHEDULED";
                current.ErrorMessage = reason;
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public Task<bool> CancelAsync(long officeJobId, string reason, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == officeJobId);
            if (current == null || (current.Status != OfficeJobStatuses.Queued && current.Status != OfficeJobStatuses.RetryPending))
            {
                return Task.FromResult(false);
            }

            current.Status = OfficeJobStatuses.Cancelled;
            current.ErrorCode = "OFFICE_JOB_CANCELLED";
            current.ErrorMessage = reason;
            current.FinishedAt = DateTime.UtcNow;
            return Task.FromResult(true);
        }

        public Task<IReadOnlyList<OfficeJob>> QueryOperationalAsync(
            string defaultDbAlias,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            string? status = null,
            string? provider = null,
            string? errorCode = null,
            string? operationId = null,
            string? stableSourceId = null)
        {
            var query = Jobs.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(provider))
            {
                query = query.Where(x => x.Provider == provider);
            }

            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                query = query.Where(x => x.ErrorCode == errorCode);
            }

            return Task.FromResult<IReadOnlyList<OfficeJob>>(query.ToList());
        }
    }

    private sealed class InMemoryOfficeArtifactRepository : IOfficeArtifactRepository
    {
        public List<OfficeArtifact> Artifacts { get; } = new();

        public Task<long> CreateArtifactAsync(OfficeArtifact artifact, string defaultDbAlias, string usuario)
        {
            artifact.Id = Artifacts.Count + 1;
            Artifacts.Add(artifact);
            return Task.FromResult(artifact.Id);
        }

        public Task<IReadOnlyList<OfficeArtifact>> ListByJobAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OfficeArtifact>>(Artifacts.Where(x => x.OfficeJobId == officeJobId).ToList());
        }
    }

    private sealed class InMemoryOfficeTextChunkRepository : IOfficeTextChunkRepository
    {
        public List<OfficeTextChunk> Chunks { get; } = new();

        public Task<IReadOnlyList<long>> CreateManyAsync(IReadOnlyList<OfficeTextChunk> chunks, string defaultDbAlias, string usuario)
        {
            foreach (var chunk in chunks)
            {
                chunk.Id = Chunks.Count + 1;
                Chunks.Add(chunk);
            }

            return Task.FromResult<IReadOnlyList<long>>(Chunks.Select(x => x.Id).ToList());
        }

        public Task<IReadOnlyList<OfficeTextChunk>> ListByOfficeJobAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OfficeTextChunk>>(Chunks.Where(x => x.OfficeJobId == officeJobId).ToList());
        }

        public Task<int> CountByOfficeJobAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult(Chunks.Count(x => x.OfficeJobId == officeJobId));
        }
    }
}
