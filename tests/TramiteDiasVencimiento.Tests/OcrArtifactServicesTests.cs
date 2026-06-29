using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using Microsoft.Extensions.Logging.Abstractions;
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
        var store = new OcrArtifactStore(repository, NullLogger<OcrArtifactStore>.Instance);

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
        Assert.Equal((ulong)new FileInfo(artifactPath).Length, result.Artifact.SizeBytes);
        Assert.Single(repository.Artifacts);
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
}
