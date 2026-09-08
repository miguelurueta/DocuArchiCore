using MiApp.DTOs.DTOs.DocumentProcessing.Office;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Office;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OfficeConfigurationResolverTests
{
    [Fact]
    public async Task ResolveAsync_UsaPerfilDbActivo()
    {
        var repository = new Mock<IOfficeConfigurationRepository>();
        var jobRepository = new Mock<IOfficeJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "docx", null))
            .ReturnsAsync(BuildProfile());
        repository.Setup(r => r.GetActiveEngineAsync("DA", 10))
            .ReturnsAsync(BuildEngine());

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.ResolveAsync(BuildResolveRequest());

        Assert.True(result.Success);
        Assert.False(result.UsedFallback);
        Assert.Equal("OpenXmlDirect", result.Provider);
        Assert.Equal("office-standard", result.ProfileKey);
        Assert.Equal(10, result.EngineConfigId);
        Assert.Equal(20, result.ProfileConfigId);
        Assert.Equal("none", result.Snapshot.OutputDocumentMode);
    }

    [Fact]
    public async Task ResolveAsync_UsaFallbackCuandoNoHayPerfilDb()
    {
        var repository = new Mock<IOfficeConfigurationRepository>();
        var jobRepository = new Mock<IOfficeJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "docx", null))
            .ReturnsAsync((OfficeProfileConfig?)null);

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.ResolveAsync(BuildResolveRequest());

        Assert.True(result.Success);
        Assert.True(result.UsedFallback);
        Assert.Equal("OpenXmlDirect", result.Provider);
        Assert.Equal("appsettings-fallback", result.ProfileKey);
        Assert.Contains("No hay perfil Office activo", result.FallbackReason);
    }

    [Fact]
    public async Task ResolveAsync_PerfilSolicitadoInactivoNoSeUsaYActivaFallback()
    {
        var repository = new Mock<IOfficeConfigurationRepository>();
        var jobRepository = new Mock<IOfficeJobRepository>();

        repository.Setup(r => r.GetActiveProfileAsync("DA", "docx", "perfil-inactivo"))
            .ReturnsAsync((OfficeProfileConfig?)null);

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var request = BuildResolveRequest();
        request.RequestedProfileKey = "perfil-inactivo";

        var result = await resolver.ResolveAsync(request);

        Assert.True(result.Success);
        Assert.True(result.UsedFallback);
        Assert.Contains("solicitado no existe activo", result.FallbackReason);
    }

    [Fact]
    public async Task CreatePreparedJobAsync_PersisteSnapshotSinEjecutarExtraccion()
    {
        var repository = new Mock<IOfficeConfigurationRepository>();
        var jobRepository = new Mock<IOfficeJobRepository>();
        OfficeJob? capturedJob = null;

        repository.Setup(r => r.GetActiveProfileAsync("DA", "docx", null))
            .ReturnsAsync(BuildProfile());
        repository.Setup(r => r.GetActiveEngineAsync("DA", 10))
            .ReturnsAsync(BuildEngine());
        jobRepository.Setup(r => r.CreatePreparedJobAsync(It.IsAny<OfficeJob>(), "DA", "tester"))
            .Callback<OfficeJob, string, string>((job, _, _) => capturedJob = job)
            .ReturnsAsync(99);

        var resolver = BuildResolver(repository.Object, jobRepository.Object);
        var result = await resolver.CreatePreparedJobAsync(new CreateOfficeJobRequestDto
        {
            OperationId = "op-1",
            StableSourceId = "src-1",
            InputFilePath = @"C:\safe\input.docx",
            InputFileHash = "hash-1",
            InputFileSizeBytes = 100,
            FileExtension = "docx",
            DefaultDbAlias = "DA"
        }, "tester");

        Assert.Equal(99, result.OfficeJobId);
        Assert.Equal("prepared", result.Status);
        Assert.NotNull(capturedJob);
        Assert.Equal("prepared", capturedJob!.Status);
        Assert.Contains("\"OutputDocumentMode\":\"none\"", capturedJob.SelectedConfigJson);
    }

    private static OfficeConfigurationResolver BuildResolver(
        IOfficeConfigurationRepository repository,
        IOfficeJobRepository jobRepository)
    {
        var options = Options.Create(new RespuestaHistoricalOfficeExtractionOptions
        {
            EnableDocxExtraction = true,
            EnableXlsxExtraction = true,
            EnableLegacyDocConversion = true,
            LibreOfficeExecutablePath = @"C:\Program Files\LibreOffice\program\soffice.exe",
            ArtifactsRoot = @"C:\DocuArchi\office-artifacts",
            ConversionTimeoutSeconds = 90,
            MaxConvertedFileBytes = 20 * 1024 * 1024,
            CleanupArtifacts = true
        });

        return new OfficeConfigurationResolver(
            repository,
            jobRepository,
            options,
            Mock.Of<ILogger<OfficeConfigurationResolver>>());
    }

    private static ResolveOfficeConfigurationRequestDto BuildResolveRequest()
    {
        return new ResolveOfficeConfigurationRequestDto
        {
            OperationId = "op-1",
            StableSourceId = "src-1",
            FileExtension = "docx",
            DefaultDbAlias = "DA"
        };
    }

    private static OfficeEngineConfig BuildEngine()
    {
        return new OfficeEngineConfig
        {
            Id = 10,
            EngineKey = "openxml-direct",
            Provider = "OpenXmlDirect",
            DisplayName = "OpenXML directo",
            SupportedExtensions = "docx",
            TimeoutSeconds = 60,
            MaxParallelJobs = 2,
            IsActive = true
        };
    }

    private static OfficeProfileConfig BuildProfile()
    {
        return new OfficeProfileConfig
        {
            Id = 20,
            ProfileKey = "office-standard",
            EngineConfigId = 10,
            FileExtensions = "docx,xlsx",
            EnableTextExtraction = true,
            EnableLegacyConversion = false,
            MaxChars = 120_000,
            MaxConvertedFileBytes = 10 * 1024 * 1024,
            OutputDocumentMode = "none",
            ConversionFailureAction = "fail_job",
            ArtifactPolicy = "default",
            IsActive = true
        };
    }
}
