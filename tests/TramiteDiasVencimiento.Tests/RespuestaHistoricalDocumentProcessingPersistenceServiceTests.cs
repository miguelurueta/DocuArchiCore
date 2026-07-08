using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Mappers;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Persistence;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalDocumentProcessingPersistenceServiceTests
{
    [Fact]
    public async Task PersistAsync_ReadyConTextoValido_PersisteFragmentoConHashes()
    {
        var documentIndex = new Mock<IRespuestaHistoricalDocumentIndexRepository>(MockBehavior.Strict);
        var events = new Mock<IRespuestaHistoricalContextEventRepository>(MockBehavior.Strict);

        documentIndex
            .Setup(x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.stable_source_id == "respuesta:615:doc:10"
                    && r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.Ready
                    && r.fragment_count == 1),
                "DA",
                "req-324"))
            .ReturnsAsync(Ok(1));

        documentIndex
            .Setup(x => x.ExistsFragmentHashAsync(It.IsAny<string>(), "DA", "req-324"))
            .ReturnsAsync(Ok(false));

        documentIndex
            .Setup(x => x.InsertFragmentAsync(
                It.Is<RespuestaHistoricalDocumentFragmentRecord>(r =>
                    r.document_context_id == 77
                    && r.stable_source_id == "respuesta:615:doc:10"
                    && !string.IsNullOrWhiteSpace(r.stable_source_hash)
                    && !string.IsNullOrWhiteSpace(r.fragment_hash)
                    && r.sequence == 1),
                "DA",
                "req-324"))
            .ReturnsAsync(Ok(1));

        events
            .Setup(x => x.InsertAsync(It.IsAny<RespuestaHistoricalContextEventRecord>(), "DA", "req-324"))
            .ReturnsAsync(Ok(1));

        var service = CreateService(documentIndex.Object, events.Object);

        var result = await service.PersistAsync(new RespuestaHistoricalDocumentProcessingPersistenceRequest
        {
            IdRespuestaRadicado = 615,
            DocumentContextId = 77,
            OperationId = "op-324",
            StableSourceId = "respuesta:615:doc:10",
            DocprocJobId = 900,
            ProcessorType = DocumentProcessingProcessors.Ocr,
            ProcessorJobId = 901,
            DocumentProcessingStatus = DocumentProcessingStatuses.Ready,
            ExtractedText = "Texto documental valido para persistir como fragmento de contexto historico.",
            UsuarioId = 44,
            RequestId = "req-324",
            DefaultDbAlias = "DA"
        }, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(RespuestaHistoricalDocumentExtractionStatuses.Ready, result.ExtractionStatus);
        Assert.Equal(1, result.FragmentCount);
        documentIndex.VerifyAll();
        events.Verify(x => x.InsertAsync(It.IsAny<RespuestaHistoricalContextEventRecord>(), "DA", "req-324"), Times.AtLeast(3));
    }

    [Fact]
    public async Task PersistAsync_LowQuality_NoPersisteFragmentos()
    {
        var documentIndex = new Mock<IRespuestaHistoricalDocumentIndexRepository>(MockBehavior.Strict);
        var events = new Mock<IRespuestaHistoricalContextEventRepository>(MockBehavior.Strict);

        documentIndex
            .Setup(x => x.UpdateExtractionAsync(
                It.Is<RespuestaHistoricalDocumentIndexRecord>(r =>
                    r.extraction_status == RespuestaHistoricalDocumentExtractionStatuses.LowQuality
                    && r.fragment_count == 0),
                "DA",
                "req-low"))
            .ReturnsAsync(Ok(1));

        events
            .Setup(x => x.InsertAsync(It.IsAny<RespuestaHistoricalContextEventRecord>(), "DA", "req-low"))
            .ReturnsAsync(Ok(1));

        var service = CreateService(documentIndex.Object, events.Object);

        var result = await service.PersistAsync(new RespuestaHistoricalDocumentProcessingPersistenceRequest
        {
            IdRespuestaRadicado = 615,
            DocumentContextId = 77,
            OperationId = "op-low",
            StableSourceId = "respuesta:615:doc:low",
            DocumentProcessingStatus = DocumentProcessingStatuses.LowQuality,
            ExtractedText = "Texto documental de baja calidad que no debe fragmentarse.",
            UsuarioId = 44,
            RequestId = "req-low",
            DefaultDbAlias = "DA"
        }, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(RespuestaHistoricalDocumentExtractionStatuses.LowQuality, result.ExtractionStatus);
        Assert.Equal(0, result.FragmentCount);
        documentIndex.Verify(x => x.InsertFragmentAsync(It.IsAny<RespuestaHistoricalDocumentFragmentRecord>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        documentIndex.Verify(x => x.ExistsFragmentHashAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    private static RespuestaHistoricalDocumentProcessingPersistenceService CreateService(
        IRespuestaHistoricalDocumentIndexRepository documentIndex,
        IRespuestaHistoricalContextEventRepository events)
    {
        return new RespuestaHistoricalDocumentProcessingPersistenceService(
            documentIndex,
            events,
            new RespuestaHistoricalDocumentProcessingResultMapper(),
            new RespuestaHistoricalDocumentFragmentQualityGuard(),
            NullLogger<RespuestaHistoricalDocumentProcessingPersistenceService>.Instance);
    }

    private static AppResponses<T> Ok<T>(T data)
    {
        return new AppResponses<T>
        {
            success = true,
            message = "OK",
            data = data,
            meta = new AppMeta { Status = "success", RequestId = "test" },
            errors = []
        };
    }
}
