using DocuArchi.Api.Infrastructure.DependencyInjection;
using DocuArchi.Api.Infrastructure.HostedServices;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using MiApp.Services.Service.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Artifacts;
using MiApp.Services.Service.DocumentProcessing.Office.Conversion;
using MiApp.Services.Service.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Extraction;
using MiApp.Services.Service.DocumentProcessing.Office.Quality;
using MiApp.Services.Service.DocumentProcessing.Office.Workers;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OcrDependencyInjectionTests
{
    [Fact]
    public void AddRespuestaHistoricalContext_RegistraServiciosOcr()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RespuestaHistoricalContext:DocumentExtraction:Ocr:Provider"] = "TesseractLocal"
            })
            .Build();

        services.AddLogging();
        services.AddRespuestaHistoricalContext(configuration);

        Assert.Contains(services, d => d.ServiceType == typeof(IOcrConfigurationRepository)
            && d.ImplementationType == typeof(OcrConfigurationRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrJobRepository)
            && d.ImplementationType == typeof(OcrJobRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrArtifactRepository)
            && d.ImplementationType == typeof(OcrArtifactRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrTextChunkRepository)
            && d.ImplementationType == typeof(OcrTextChunkRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrConfigurationResolver)
            && d.ImplementationType == typeof(OcrConfigurationResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrArtifactStore)
            && d.ImplementationType == typeof(OcrArtifactStore)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrTextChunkService)
            && d.ImplementationType == typeof(OcrTextChunkService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingOcrTextReadService)
            && d.ImplementationType == typeof(DocumentProcessingOcrTextReadService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrPdfaValidator)
            && d.ImplementationType == typeof(OcrPdfaValidator)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrRetentionPolicyResolver)
            && d.ImplementationType == typeof(OcrRetentionPolicyResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrPdfDeliveryPolicy)
            && d.ImplementationType == typeof(OcrPdfDeliveryPolicy)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrJobQueueService)
            && d.ImplementationType == typeof(OcrJobQueueService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrJobWorker)
            && d.ImplementationType == typeof(OcrJobWorker)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrJobProcessor)
            && d.ImplementationType == typeof(OcrDeferredJobProcessor)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrOperationalReportService)
            && d.ImplementationType == typeof(OcrOperationalReportService)
            && d.Lifetime == ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddDocumentProcessing_RegistraIntegracionOcr()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddDocumentProcessing(configuration);

        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingRepository)
            && d.ImplementationType == typeof(DocumentProcessingRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeConfigurationRepository)
            && d.ImplementationType == typeof(OfficeConfigurationRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeJobRepository)
            && d.ImplementationType == typeof(OfficeJobRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeArtifactRepository)
            && d.ImplementationType == typeof(OfficeArtifactRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeTextChunkRepository)
            && d.ImplementationType == typeof(OfficeTextChunkRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeConfigurationResolver)
            && d.ImplementationType == typeof(OfficeConfigurationResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeLegacyConverter)
            && d.ImplementationType == typeof(OfficeLegacyConverter)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeTextExtractor)
            && d.ImplementationType == typeof(OfficeTextExtractor)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeTextQualityEvaluator)
            && d.ImplementationType == typeof(OfficeTextQualityEvaluator)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeArtifactStore)
            && d.ImplementationType == typeof(OfficeArtifactStore)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeTextChunkService)
            && d.ImplementationType == typeof(OfficeTextChunkService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeDocumentConverter)
            && d.ImplementationType == typeof(LibreOfficeDocumentConverter)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficePdfaValidator)
            && d.ImplementationType == typeof(ExternalProcessOfficePdfaValidator)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeDocumentConversionService)
            && d.ImplementationType == typeof(OfficeDocumentConversionService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeRetentionPolicyResolver)
            && d.ImplementationType == typeof(OfficeRetentionPolicyResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeExtractionService)
            && d.ImplementationType == typeof(OfficeExtractionService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrArtifactRepository)
            && d.ImplementationType == typeof(OcrArtifactRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrTextChunkRepository)
            && d.ImplementationType == typeof(OcrTextChunkRepository)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingService)
            && d.ImplementationType == typeof(DocumentProcessingService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingSourceResolver)
            && d.ImplementationType == typeof(TemporaryUploadDocumentProcessingSourceResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingSourceResolver)
            && d.ImplementationType == typeof(StoredDocumentProcessingSourceResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingSourceResolver)
            && d.ImplementationType == typeof(PhysicalPathDocumentProcessingSourceResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingStoredDocumentResolver)
            && d.ImplementationType == typeof(StoredDocumentDocumentProcessingResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingOcrTextReadService)
            && d.ImplementationType == typeof(DocumentProcessingOcrTextReadService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrDocumentProcessorAdapter)
            && d.ImplementationType == typeof(OcrDocumentProcessorAdapter)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeDocumentProcessorAdapter)
            && d.ImplementationType == typeof(OfficeDocumentProcessorAdapter)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrArtifactReflectionService)
            && d.ImplementationType == typeof(OcrArtifactReflectionService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeArtifactReflectionService)
            && d.ImplementationType == typeof(OfficeArtifactReflectionService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingOcrWorkerCoordinator)
            && d.ImplementationType == typeof(DocumentProcessingOcrWorkerCoordinator)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentProcessingOfficeWorkerCoordinator)
            && d.ImplementationType == typeof(DocumentProcessingOfficeWorkerCoordinator)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrJobProcessor)
            && d.ImplementationType == typeof(DocumentProcessingOcrJobProcessor)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeJobQueueService)
            && d.ImplementationType == typeof(OfficeJobQueueService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeJobWorker)
            && d.ImplementationType == typeof(OfficeJobWorker)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeJobProcessor)
            && d.ImplementationType == typeof(OfficeJobProcessor)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOfficeOperationalReportService)
            && d.ImplementationType == typeof(OfficeOperationalReportService)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IHostedService)
            && d.ImplementationType == typeof(OcrWorkerHostedService));
        Assert.Contains(services, d => d.ServiceType == typeof(IHostedService)
            && d.ImplementationType == typeof(OfficeWorkerHostedService));
    }

    [Fact]
    public void AddDocumentProcessing_RegistraHostedWorkerProductivo()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DocumentProcessing:OcrWorker:Enabled"] = "true",
                ["DocumentProcessing:OcrWorker:DefaultDbAlias"] = "DA"
            })
            .Build();

        services.AddDocumentProcessing(configuration);

        Assert.Contains(services, d => d.ServiceType == typeof(IHostedService)
            && d.ImplementationType == typeof(OcrWorkerHostedService));
        Assert.Contains(services, d => d.ServiceType == typeof(IHostedService)
            && d.ImplementationType == typeof(OfficeWorkerHostedService));
    }
}
