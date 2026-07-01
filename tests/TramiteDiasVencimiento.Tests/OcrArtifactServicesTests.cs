using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

public sealed class OcrArtifactServicesTests : IDisposable
{
    private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), "ocr-artifacts-" + Guid.NewGuid().ToString("N"));

    public OcrArtifactServicesTests()
    {
        Directory.CreateDirectory(_tempRoot);
    }

    [Fact]
    public void DeliveryPolicy_PdfNormal_NoSolicitaPdfa()
    {
        var policy = new OcrPdfDeliveryPolicy(NullLogger<OcrPdfDeliveryPolicy>.Instance);
        var artifact = BuildDescriptor(OcrArtifactTypes.OcrPdf);

        var result = policy.Resolve(new OcrPdfDeliveryPolicyRequest
        {
            OcrJobId = 10,
            OperationId = "op-1",
            StableSourceId = "src-1",
            OutputPdfMode = "pdf"
        }, new[] { artifact });

        Assert.Equal("ready", result.Status);
        Assert.False(result.PdfaRequested);
        Assert.False(result.PdfaReady);
        Assert.Single(result.Artifacts);
    }

    [Fact]
    public void DeliveryPolicy_PdfaRequeridoYValido_RetornaPdfaReady()
    {
        var policy = new OcrPdfDeliveryPolicy(NullLogger<OcrPdfDeliveryPolicy>.Instance);

        var result = policy.Resolve(new OcrPdfDeliveryPolicyRequest
        {
            OcrJobId = 10,
            OperationId = "op-1",
            StableSourceId = "src-1",
            OutputPdfMode = "pdfa",
            ValidatePdfa = true,
            PdfaValidation = new OcrPdfaValidationResult { IsValid = true, PdfaVersion = "pdfa-2" }
        }, new[] { BuildDescriptor(OcrArtifactTypes.PdfaPdf) });

        Assert.Equal("pdfa_ready", result.Status);
        Assert.True(result.PdfaRequested);
        Assert.True(result.PdfaReady);
        Assert.False(result.HasAlert);
    }

    [Fact]
    public void DeliveryPolicy_FalloPdfaConFailJob_FallaJob()
    {
        var policy = new OcrPdfDeliveryPolicy(NullLogger<OcrPdfDeliveryPolicy>.Instance);

        var result = policy.Resolve(BuildPdfaFailedRequest(OcrPdfaFailureActions.FailJob), new[]
        {
            BuildDescriptor(OcrArtifactTypes.OcrPdf),
            BuildDescriptor(OcrArtifactTypes.PlainText)
        });

        Assert.Equal("failed", result.Status);
        Assert.Equal("OCR_PDFA_VALIDATION_FAILED", result.ErrorCode);
        Assert.False(result.PdfaReady);
    }

    [Fact]
    public void DeliveryPolicy_FalloPdfaConDeliverPdfWithAlert_EntregaPdfConAlerta()
    {
        var policy = new OcrPdfDeliveryPolicy(NullLogger<OcrPdfDeliveryPolicy>.Instance);

        var result = policy.Resolve(BuildPdfaFailedRequest(OcrPdfaFailureActions.DeliverPdfWithAlert), new[]
        {
            BuildDescriptor(OcrArtifactTypes.OcrPdf),
            BuildDescriptor(OcrArtifactTypes.PlainText)
        });

        Assert.Equal("ready_with_alert", result.Status);
        Assert.True(result.HasAlert);
        Assert.Equal("pdfa_validation_failed", result.AlertCode);
        Assert.Contains(result.Artifacts, a => a.ArtifactType == OcrArtifactTypes.OcrPdf);
    }

    [Fact]
    public void DeliveryPolicy_FalloPdfaConKeepTextOnly_ConservaTextoYReporte()
    {
        var policy = new OcrPdfDeliveryPolicy(NullLogger<OcrPdfDeliveryPolicy>.Instance);

        var result = policy.Resolve(BuildPdfaFailedRequest(OcrPdfaFailureActions.KeepTextOnly), new[]
        {
            BuildDescriptor(OcrArtifactTypes.OcrPdf),
            BuildDescriptor(OcrArtifactTypes.PlainText),
            BuildDescriptor(OcrArtifactTypes.QualityReport)
        });

        Assert.Equal("text_only", result.Status);
        Assert.True(result.HasAlert);
        Assert.DoesNotContain(result.Artifacts, a => a.ArtifactType == OcrArtifactTypes.OcrPdf);
        Assert.Contains(result.Artifacts, a => a.ArtifactType == OcrArtifactTypes.PlainText);
        Assert.Contains(result.Artifacts, a => a.ArtifactType == OcrArtifactTypes.QualityReport);
    }

    [Theory]
    [InlineData("success_minimal", true, false, false)]
    [InlineData("failure_diagnostic", false, true, false)]
    [InlineData("audit_full", true, true, true)]
    public void RetentionPolicy_ResuelvePoliticasEsperadas(
        string retentionPolicy,
        bool jobSucceeded,
        bool keepStdoutLog,
        bool keepTemporaryFiles)
    {
        var resolver = new OcrRetentionPolicyResolver();

        var decision = resolver.Resolve(retentionPolicy, jobSucceeded);

        Assert.Equal(retentionPolicy, decision.RetentionPolicy);
        Assert.True(decision.KeepOcrPdf);
        Assert.Equal(keepStdoutLog, decision.KeepStdoutLog);
        Assert.Equal(keepTemporaryFiles, decision.KeepTemporaryFiles);
    }

    [Fact]
    public async Task ArtifactStore_RegistraArtefactoConHashSinExponerRutaPublica()
    {
        var artifactPath = Path.Combine(_tempRoot, "ocr.txt");
        await File.WriteAllTextAsync(artifactPath, "texto OCR");
        var repository = new InMemoryOcrArtifactRepository();
        var store = new OcrArtifactStore(repository, Options.Create(BuildOptions()), NullLogger<OcrArtifactStore>.Instance);

        var result = await store.StoreAsync(new OcrArtifactStoreRequest
        {
            OcrJobId = 77,
            OperationId = "op-77",
            StableSourceId = "src-77",
            ArtifactType = OcrArtifactTypes.PlainText,
            SourceFilePath = artifactPath,
            RetentionPolicy = "audit_full",
            MimeType = "text/plain",
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.True(result.Success);
        Assert.NotNull(result.Artifact);
        Assert.Equal(1, result.Artifact.ArtifactId);
        Assert.False(result.Artifact.IsPubliclyAddressable);
        Assert.False(string.IsNullOrWhiteSpace(result.Artifact.ArtifactHash));
        Assert.Equal((ulong)new FileInfo(result.Artifact.InternalPath).Length, result.Artifact.SizeBytes);
        Assert.Equal("FileSystem", result.Artifact.StorageProvider);
        Assert.Equal("OCR_ARTIFACTS", result.Artifact.StorageRootKey);
        Assert.Contains("/DOCUMENT_PROCESSING/0000000077/", result.Artifact.RelativePath);
        Assert.True(File.Exists(result.Artifact.InternalPath));
        Assert.Single(repository.Artifacts);
    }

    [Fact]
    public async Task TextChunkService_CreaChunksDeterministicos()
    {
        var repository = new InMemoryOcrTextChunkRepository();
        var service = new OcrTextChunkService(
            repository,
            Options.Create(new RespuestaHistoricalOcrOptions
            {
                TextChunking = new OcrTextChunkOptions
                {
                    Enabled = true,
                    MaxCharsPerChunk = 10,
                    OverlapChars = 0
                }
            }),
            NullLogger<OcrTextChunkService>.Instance);

        var result = await service.ChunkAsync(77, 1, "0123456789ABCDEFGHIJ", "DA", "tester");

        Assert.True(result.Success);
        Assert.Equal(2, result.ChunkCount);
        Assert.Equal(20, result.CoveredCharacters);
        Assert.Equal("0123456789", repository.Chunks[0].ChunkText);
        Assert.Equal("ABCDEFGHIJ", repository.Chunks[1].ChunkText);
        Assert.Equal(0, repository.Chunks[0].ChunkIndex);
        Assert.Equal(10, repository.Chunks[1].CharStart);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    private static OcrPdfDeliveryPolicyRequest BuildPdfaFailedRequest(string action)
    {
        return new OcrPdfDeliveryPolicyRequest
        {
            OcrJobId = 10,
            OperationId = "op-1",
            StableSourceId = "src-1",
            OutputPdfMode = "pdfa",
            ValidatePdfa = true,
            PdfaFailureAction = action,
            PdfaValidation = new OcrPdfaValidationResult
            {
                IsValid = false,
                ErrorCode = "VALIDATION_FAILED"
            }
        };
    }

    private static OcrArtifactDescriptor BuildDescriptor(string artifactType)
    {
        return new OcrArtifactDescriptor
        {
            ArtifactId = 1,
            OcrJobId = 10,
            ArtifactType = artifactType,
            InternalPath = @"C:\internal\artifact.bin",
            ArtifactHash = "abc",
            SizeBytes = 10,
            RetentionPolicy = "default",
            CreatedAt = DateTime.UtcNow
        };
    }

    private RespuestaHistoricalOcrOptions BuildOptions()
    {
        return new RespuestaHistoricalOcrOptions
        {
            ArtifactsRootPath = _tempRoot,
            ArtifactStorage = new OcrArtifactStorageOptions
            {
                Provider = "FileSystem",
                RootKey = "OCR_ARTIFACTS",
                RootPath = _tempRoot,
                RelativeBasePath = "OCR",
                CreateDirectories = true,
                WriteManifest = true
            }
        };
    }

    private sealed class InMemoryOcrArtifactRepository : IOcrArtifactRepository
    {
        public List<OcrArtifact> Artifacts { get; } = new();

        public Task<long> CreateArtifactAsync(OcrArtifact artifact, string defaultDbAlias, string usuario)
        {
            artifact.Id = Artifacts.Count + 1;
            Artifacts.Add(artifact);
            return Task.FromResult(artifact.Id);
        }

        public Task<IReadOnlyList<OcrArtifact>> ListByJobAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OcrArtifact>>(Artifacts.Where(a => a.OcrJobId == ocrJobId).ToList());
        }
    }

    private sealed class InMemoryOcrTextChunkRepository : IOcrTextChunkRepository
    {
        public List<OcrTextChunk> Chunks { get; } = new();

        public Task<IReadOnlyList<long>> CreateManyAsync(IReadOnlyList<OcrTextChunk> chunks, string defaultDbAlias, string usuario)
        {
            foreach (var chunk in chunks)
            {
                chunk.Id = Chunks.Count + 1;
                Chunks.Add(chunk);
            }

            return Task.FromResult<IReadOnlyList<long>>(Chunks.Select(x => x.Id).ToList());
        }

        public Task<IReadOnlyList<OcrTextChunk>> ListByOcrJobAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OcrTextChunk>>(Chunks.Where(x => x.OcrJobId == ocrJobId).ToList());
        }

        public Task<int> CountByOcrJobAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult(Chunks.Count(x => x.OcrJobId == ocrJobId));
        }

        public Task<IReadOnlyList<OcrTextChunk>> ListPageByOcrJobAsync(
            long ocrJobId,
            int page,
            int pageSize,
            string defaultDbAlias)
        {
            var rows = Chunks
                .Where(x => x.OcrJobId == ocrJobId)
                .OrderBy(x => x.ChunkIndex)
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyList<OcrTextChunk>>(rows);
        }
    }
}
