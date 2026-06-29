using MiApp.DTOs.DTOs.DocumentProcessing.Ocr;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OcrConfigurationResolverTests
{
    [Fact]
    public async Task ResolveAsync_UsaPerfilDbActivo()
    {
        var repository = new Mock<IOcrConfigurationRepository>();
        var jobRepository = new Mock<IOcrJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "pdf", "pdf", null))
            .ReturnsAsync(BuildProfile(validatePdfa: false));
        repository.Setup(r => r.GetActiveEngineAsync("DA", 10))
            .ReturnsAsync(BuildEngine());

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.ResolveAsync(BuildResolveRequest());

        Assert.True(result.Success);
        Assert.False(result.UsedFallback);
        Assert.Equal("OcrMyPdfLocal", result.Provider);
        Assert.Equal("pdf-standard", result.ProfileKey);
        Assert.Equal(10, result.EngineConfigId);
        Assert.Equal(20, result.ProfileConfigId);
        Assert.Equal("pdf", result.Snapshot.OutputPdfMode);
    }

    [Fact]
    public async Task ResolveAsync_UsaFallbackCuandoNoHayPerfilDb()
    {
        var repository = new Mock<IOcrConfigurationRepository>();
        var jobRepository = new Mock<IOcrJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "pdf", "pdf", null))
            .ReturnsAsync((OcrProfileConfig?)null);

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.ResolveAsync(BuildResolveRequest());

        Assert.True(result.Success);
        Assert.True(result.UsedFallback);
        Assert.Equal("TesseractLocal", result.Provider);
        Assert.Equal("appsettings-fallback", result.ProfileKey);
        Assert.Contains("No hay perfil OCR activo", result.FallbackReason);
    }

    [Fact]
    public async Task ResolveAsync_PerfilSolicitadoInactivoNoSeUsaYActivaFallback()
    {
        var repository = new Mock<IOcrConfigurationRepository>();
        var jobRepository = new Mock<IOcrJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "pdf", "pdf", "perfil-inactivo"))
            .ReturnsAsync((OcrProfileConfig?)null);

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var request = BuildResolveRequest();
        request.RequestedProfileKey = "perfil-inactivo";

        var result = await resolver.ResolveAsync(request);

        Assert.True(result.Success);
        Assert.True(result.UsedFallback);
        Assert.Contains("solicitado no existe activo", result.FallbackReason);
    }

    [Fact]
    public async Task ResolveAsync_ConservaPoliticaPdfaEnSnapshot()
    {
        var repository = new Mock<IOcrConfigurationRepository>();
        var jobRepository = new Mock<IOcrJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "pdf", "pdf", null))
            .ReturnsAsync(BuildProfile(validatePdfa: true));
        repository.Setup(r => r.GetActiveEngineAsync("DA", 10))
            .ReturnsAsync(BuildEngine());

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.ResolveAsync(BuildResolveRequest());

        Assert.True(result.Success);
        Assert.Equal("pdfa", result.Snapshot.OutputPdfMode);
        Assert.Equal("2b", result.Snapshot.PdfaVersion);
        Assert.True(result.Snapshot.ValidatePdfa);
        Assert.Equal("fail_job", result.Snapshot.PdfaFailureAction);
    }

    [Fact]
    public async Task CreatePreparedJobAsync_PersisteSnapshotSinEjecutarOcr()
    {
        var repository = new Mock<IOcrConfigurationRepository>();
        var jobRepository = new Mock<IOcrJobRepository>();
        OcrJob? capturedJob = null;

        repository.Setup(r => r.GetActiveProfileAsync("DA", "pdf", "pdf", null))
            .ReturnsAsync(BuildProfile(validatePdfa: true));
        repository.Setup(r => r.GetActiveEngineAsync("DA", 10))
            .ReturnsAsync(BuildEngine());
        jobRepository.Setup(r => r.CreatePreparedJobAsync(It.IsAny<OcrJob>(), "DA", "tester"))
            .Callback<OcrJob, string, string>((job, _, _) => capturedJob = job)
            .ReturnsAsync(99);

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.CreatePreparedJobAsync(new CreateOcrJobRequestDto
        {
            OperationId = "op-1",
            StableSourceId = "src-1",
            InputFilePath = @"C:\safe\input.pdf",
            InputFileHash = "hash-1",
            InputFileSizeBytes = 100,
            FileExtension = "pdf",
            SourceKind = "pdf",
            DefaultDbAlias = "DA"
        }, "tester");

        Assert.Equal(99, result.OcrJobId);
        Assert.Equal("prepared", result.Status);
        Assert.NotNull(capturedJob);
        Assert.Equal("prepared", capturedJob!.Status);
        Assert.Contains("\"OutputPdfMode\":\"pdfa\"", capturedJob.SelectedConfigJson);
    }

    private static OcrConfigurationResolver BuildResolver(
        IOcrConfigurationRepository repository,
        IOcrJobRepository jobRepository)
    {
        var options = Options.Create(new RespuestaHistoricalOcrOptions
        {
            Provider = "TesseractLocal",
            Languages = "spa+eng",
            TimeoutSeconds = 120,
            MinTextLength = 80,
            MinMeanConfidence = 60,
            OcrMyPdfJobs = 2,
            OcrMyPdfOptimize = 1,
            OcrMyPdfDeskew = true,
            OcrMyPdfForceOcr = true,
            OcrMyPdfRedoOcr = true,
            OcrMyPdfSkipText = true
        });

        return new OcrConfigurationResolver(
            repository,
            jobRepository,
            options,
            Mock.Of<ILogger<OcrConfigurationResolver>>());
    }

    private static ResolveOcrConfigurationRequestDto BuildResolveRequest()
    {
        return new ResolveOcrConfigurationRequestDto
        {
            OperationId = "op-1",
            StableSourceId = "src-1",
            FileExtension = "pdf",
            SourceKind = "pdf",
            DefaultDbAlias = "DA"
        };
    }

    private static OcrEngineConfig BuildEngine()
    {
        return new OcrEngineConfig
        {
            Id = 10,
            EngineKey = "ocrmypdf-local",
            Provider = "OcrMyPdfLocal",
            DisplayName = "OCRmyPDF local",
            Languages = "spa+eng",
            TimeoutSeconds = 180,
            MaxParallelJobs = 2,
            IsActive = true
        };
    }

    private static OcrProfileConfig BuildProfile(bool validatePdfa)
    {
        return new OcrProfileConfig
        {
            Id = 20,
            ProfileKey = "pdf-standard",
            EngineConfigId = 10,
            SourceKind = "pdf",
            FileExtensions = "pdf",
            ForceOcr = true,
            RedoOcr = false,
            SkipText = false,
            Deskew = true,
            OptimizeLevel = 2,
            MinTextLength = 100,
            MinMeanConfidence = 70,
            OutputPdfMode = validatePdfa ? "pdfa" : "pdf",
            PdfaVersion = validatePdfa ? "2b" : null,
            ValidatePdfa = validatePdfa,
            PdfaFailureAction = validatePdfa ? "fail_job" : "fallback_pdf",
            IsActive = true
        };
    }
}
