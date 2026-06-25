using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Indexacion;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Backfill;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Incremental;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Indexacion;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalIndexacionAdminServiceTests
{
    [Fact]
    public async Task StartBackfillAsync_CuandoForceNoTieneReason_RechazaSinEjecutarBackfill()
    {
        var backfill = new Mock<IRespuestaHistoricalBackfillService>(MockBehavior.Strict);
        var service = CreateService(backfill: backfill);

        var result = await service.StartBackfillAsync(
            new RespuestaHistoricalBackfillRequestDto
            {
                Force = true,
                BatchSize = 100
            },
            new RespuestaHistoricalIndexacionAdminContext
            {
                RequestId = "req-force",
                DefaultDbAlias = "DA",
                UsuarioId = 10
            });

        Assert.False(result.success);
        Assert.Equal("failed", result.meta?.Status);
        Assert.Contains(result.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_INDEX_INVALID_REQUEST");
        backfill.Verify(
            x => x.RunBatchAsync(It.IsAny<MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico.RespuestaHistoricalBackfillOptions>()),
            Times.Never);
    }

    private static RespuestaHistoricalContextIndexacionAdminService CreateService(
        Mock<IRespuestaHistoricalBackfillService>? backfill = null,
        Mock<IRespuestaHistoricalIncrementalService>? incremental = null,
        Mock<IRespuestaHistoricalIndexOperationRepository>? operations = null,
        Mock<IRespuestaHistoricalContextEventRepository>? events = null,
        Mock<IRespuestaHistoricalContextCheckpointRepository>? checkpoints = null,
        Mock<IRespuestaHistoricalDocumentIndexRepository>? documents = null,
        Mock<IRespuestaHistoricalDocumentExtractionAdminService>? documentExtraction = null)
    {
        backfill ??= new Mock<IRespuestaHistoricalBackfillService>();
        incremental ??= new Mock<IRespuestaHistoricalIncrementalService>();
        operations ??= new Mock<IRespuestaHistoricalIndexOperationRepository>();
        events ??= new Mock<IRespuestaHistoricalContextEventRepository>();
        checkpoints ??= new Mock<IRespuestaHistoricalContextCheckpointRepository>();
        documents ??= new Mock<IRespuestaHistoricalDocumentIndexRepository>();
        documentExtraction ??= new Mock<IRespuestaHistoricalDocumentExtractionAdminService>();

        return new RespuestaHistoricalContextIndexacionAdminService(
            backfill.Object,
            incremental.Object,
            operations.Object,
            events.Object,
            checkpoints.Object,
            documents.Object,
            documentExtraction.Object,
            NullLogger<RespuestaHistoricalContextIndexacionAdminService>.Instance);
    }
}
