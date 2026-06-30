using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using MiApp.Services.Service.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrConfigurationResolver)
            && d.ImplementationType == typeof(OcrConfigurationResolver)
            && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IOcrArtifactStore)
            && d.ImplementationType == typeof(OcrArtifactStore)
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
}
