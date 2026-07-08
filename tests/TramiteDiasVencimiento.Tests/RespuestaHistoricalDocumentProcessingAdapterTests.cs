using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Mappers;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Requests;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalDocumentProcessingAdapterTests
{
    [Fact]
    public void RequestFactory_FromDocumentIndex_CreaStoredDocumentConMetadataFuncional()
    {
        var factory = new RespuestaHistoricalDocumentProcessingRequestFactory();
        var record = new RespuestaHistoricalDocumentIndexRecord
        {
            stable_source_id = "respuesta:615:anexo:10:doc:777",
            source_type = "respuesta-anexo",
            id_respuesta_radicado = 615,
            id_anexo_respuesta = 10,
            id_documento = 777,
            gabinete = "CORRESPO"
        };
        var options = new RespuestaHistoricalDocumentExtractionOptions
        {
            OperationId = "ctxhist-scrum-323",
            RequestId = "req-323",
            DefaultDbAlias = "tenant-main",
            UsuarioId = 44
        };

        var request = factory.FromDocumentIndex(record, options);
        var docproc = factory.ToDocumentProcessingRequest(request);

        Assert.Equal(DocumentProcessingSources.StoredDocument, docproc.Source);
        Assert.Equal(record.stable_source_id, docproc.StableSourceId);
        Assert.Equal("CORRESPO", docproc.StoredDocument?.Gabinete);
        Assert.Equal(777, docproc.StoredDocument?.IdDocumento);
        Assert.Equal("tenant-main", docproc.DefaultDbAlias);
        Assert.Equal(44, docproc.UsuarioId);
        Assert.Equal("44", docproc.Usuario);
        Assert.Equal("615", docproc.Metadata?["id_respuesta_radicado"]);
        Assert.Equal("10", docproc.Metadata?["id_anexo_respuesta"]);
        Assert.Equal("ctxhist-scrum-323", docproc.Metadata?["operation_id"]);
        Assert.Equal("ctxhist-scrum-323", docproc.Metadata?["operationId"]);
    }

    [Theory]
    [InlineData(DocumentProcessingStatuses.Ready, RespuestaHistoricalDocumentExtractionStatuses.Ready)]
    [InlineData(DocumentProcessingStatuses.Queued, RespuestaHistoricalDocumentExtractionStatuses.PendingOcr)]
    [InlineData(DocumentProcessingStatuses.Processing, RespuestaHistoricalDocumentExtractionStatuses.PendingOcr)]
    [InlineData(DocumentProcessingStatuses.RetryPending, RespuestaHistoricalDocumentExtractionStatuses.PendingOcr)]
    [InlineData(DocumentProcessingStatuses.LowQuality, RespuestaHistoricalDocumentExtractionStatuses.PendingOcr)]
    [InlineData("warning", RespuestaHistoricalDocumentExtractionStatuses.PendingOcr)]
    [InlineData("pending_dependency", RespuestaHistoricalDocumentExtractionStatuses.PendingOcr)]
    [InlineData(DocumentProcessingStatuses.Unsupported, RespuestaHistoricalDocumentExtractionStatuses.Unsupported)]
    [InlineData(DocumentProcessingStatuses.Cancelled, RespuestaHistoricalDocumentExtractionStatuses.Failed)]
    [InlineData("skipped_duplicate", RespuestaHistoricalDocumentExtractionStatuses.SkippedDuplicate)]
    public void ResultMapper_MapStatus_RespetaEstadosHistoricosExistentes(string docprocStatus, string expected)
    {
        var mapper = new RespuestaHistoricalDocumentProcessingResultMapper();

        var result = mapper.MapStatus(docprocStatus);

        Assert.Equal(expected, result);
    }
}
