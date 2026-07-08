using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Backfill;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Consulta;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Adapters;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Mappers;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Persistence;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Requests;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Office;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Incremental;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Indexacion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalContextDependencyInjectionTests
{
    [Fact]
    public void AddRespuestaHistoricalContext_RegistraServiceYRepository()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddRespuestaHistoricalContext(configuration);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextService)
            && x.ImplementationType == typeof(RespuestaHistoricalContextService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextIndexacionAdminService)
            && x.ImplementationType == typeof(RespuestaHistoricalContextIndexacionAdminService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalDocumentExtractionAdminService)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentExtractionAdminService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalDocumentExtractionService)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentExtractionService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalOfficeTextExtractor)
            && x.ImplementationType == typeof(RespuestaHistoricalOfficeTextExtractor)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalLegacyDocConverter)
            && x.ImplementationType == typeof(RespuestaHistoricalLibreOfficeDocConverter)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalOcrEngine)
            && x.ImplementationType == typeof(TesseractRespuestaHistoricalOcrEngine)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(RespuestaHistoricalDocumentProcessingRequestFactory)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentProcessingRequestFactory)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(RespuestaHistoricalDocumentProcessingResultMapper)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentProcessingResultMapper)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(RespuestaHistoricalDocumentFragmentQualityGuard)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentFragmentQualityGuard)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalDocumentProcessingPersistenceService)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentProcessingPersistenceService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalDocumentProcessingAdapter)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentProcessingAdapter)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalBackfillService)
            && x.ImplementationType == typeof(RespuestaHistoricalBackfillService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalIncrementalService)
            && x.ImplementationType == typeof(RespuestaHistoricalIncrementalService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextReadRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalContextReadRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalBackfillSourceRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalBackfillSourceRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalIncrementalSourceRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalIncrementalSourceRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextIndexRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalContextIndexRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalDocumentIndexRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalDocumentIndexRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextEventRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalContextEventRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalIndexOperationRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalIndexOperationRepository)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextCheckpointRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalContextCheckpointRepository)
            && x.Lifetime == ServiceLifetime.Scoped);
    }
}
