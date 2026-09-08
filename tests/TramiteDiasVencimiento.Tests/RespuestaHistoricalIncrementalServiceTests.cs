using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Incremental;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalIncrementalServiceTests
{
    [Fact]
    public async Task RunIncrementalBatchAsync_CuandoForceNoTieneReason_RetornaErrorSinLeerFuente()
    {
        var source = new Mock<IRespuestaHistoricalIncrementalSourceRepository>(MockBehavior.Strict);
        var service = CreateService(incrementalSource: source);

        var result = await service.RunIncrementalBatchAsync(new RespuestaHistoricalIncrementalOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-force",
            Force = true,
            BatchSize = 100
        });

        Assert.False(result.success);
        Assert.Equal("failed", result.meta?.Status);
        Assert.Contains(result.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_INCREMENTAL_REASON_REQUIRED");
        source.Verify(
            x => x.GetNewByIdBatchAsync(It.IsAny<RespuestaHistoricalIncrementalOptions>()),
            Times.Never);
        source.Verify(
            x => x.GetUpdatedAtBatchAsync(It.IsAny<RespuestaHistoricalIncrementalOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task RunIncrementalBatchAsync_SinUpdatedAtConfiable_UsaModoPorIdMasReconciliacion()
    {
        var source = new Mock<IRespuestaHistoricalIncrementalSourceRepository>();
        var documents = new Mock<IRespuestaHistoricalBackfillSourceRepository>();
        var documentIndex = new Mock<IRespuestaHistoricalDocumentIndexRepository>();
        var checkpoint = new Mock<IRespuestaHistoricalContextCheckpointRepository>();

        checkpoint
            .Setup(x => x.GetByProcessAsync("respuesta_historical_incremental", "id_respuesta_radicado", "DA", "req-id"))
            .ReturnsAsync(Success(new List<RespuestaHistoricalContextCheckpointRecord>
            {
                new()
                {
                    process_name = "respuesta_historical_incremental",
                    checkpoint_type = "id_respuesta_radicado",
                    last_id_respuesta_radicado = 10,
                    created_at = DateTime.UtcNow
                }
            }, "success", "req-id"));

        source
            .Setup(x => x.GetNewByIdBatchAsync(It.Is<RespuestaHistoricalIncrementalOptions>(
                o => o.DesdeIdRespuestaRadicado == 10
                    && o.Mode == RespuestaHistoricalIncrementalModes.ByIdPlusReconciliation
                    && o.Capability == RespuestaHistoricalIncrementalCapabilities.InsertOnly)))
            .ReturnsAsync(Success(new List<RespuestaHistoricalIncrementalSourceRow>
            {
                new()
                {
                    IdRespuestaRadicado = 11,
                    FechaRespuesta = new DateTime(2026, 6, 23),
                    IdImagenRespuesta = 900,
                    SourceUpdatedAt = new DateTime(2026, 6, 23, 1, 0, 0, DateTimeKind.Utc)
                }
            }, "success", "req-id"));

        documents
            .Setup(x => x.ResolveDocumentsAsync(
                It.Is<RespuestaHistoricalBackfillSourceRow>(r => r.IdRespuestaRadicado == 11),
                "DA",
                "req-id"))
            .ReturnsAsync(Success(new List<RespuestaHistoricalBackfillDocumentCandidate>
            {
                new()
                {
                    SourceType = "principal",
                    IdRespuestaRadicado = 11,
                    IdDocumento = 900,
                    Gabinete = "IMP03GESTIONTMP",
                    StableSourceId = "historico:principal:11:IMP03GESTIONTMP:900",
                    ContentHash = "hash-11"
                }
            }, "success", "req-id"));

        documentIndex
            .Setup(x => x.GetByStableSourceIdAsync("historico:principal:11:IMP03GESTIONTMP:900", "DA", "req-id"))
            .ReturnsAsync(Success(new List<RespuestaHistoricalDocumentIndexRecord>
            {
                new()
                {
                    stable_source_id = "historico:principal:11:IMP03GESTIONTMP:900",
                    content_hash = "hash-11"
                }
            }, "success", "req-id"));

        var service = CreateService(
            incrementalSource: source,
            documentSource: documents,
            documentIndex: documentIndex,
            checkpoint: checkpoint);

        var result = await service.RunIncrementalBatchAsync(new RespuestaHistoricalIncrementalOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-id",
            OperationId = "op-id",
            DryRun = true,
            BatchSize = 100,
            SourceHasReliableUpdatedAt = false
        });

        Assert.True(result.success);
        Assert.Equal(RespuestaHistoricalIncrementalModes.ByIdPlusReconciliation, result.data.Mode);
        Assert.Equal(RespuestaHistoricalIncrementalCapabilities.InsertOnly, result.data.Capability);
        Assert.Equal(1, result.data.DetectedCount);
        Assert.Equal(1, result.data.SkippedSameHashCount);
        Assert.Equal(0, result.data.UpdatedCount);
        source.Verify(
            x => x.GetUpdatedAtBatchAsync(It.IsAny<RespuestaHistoricalIncrementalOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task RunIncrementalBatchAsync_ConUpdatedAtConfiable_UsaModoPorFecha()
    {
        var source = new Mock<IRespuestaHistoricalIncrementalSourceRepository>();
        var checkpoint = new Mock<IRespuestaHistoricalContextCheckpointRepository>();

        checkpoint
            .Setup(x => x.GetByProcessAsync("respuesta_historical_incremental", "updated_at", "DA", "req-date"))
            .ReturnsAsync(Success(new List<RespuestaHistoricalContextCheckpointRecord>(), "empty", "req-date"));

        source
            .Setup(x => x.GetUpdatedAtBatchAsync(It.Is<RespuestaHistoricalIncrementalOptions>(
                o => o.Mode == RespuestaHistoricalIncrementalModes.ByUpdatedAt
                    && o.Capability == RespuestaHistoricalIncrementalCapabilities.UpdatedAtIncremental
                    && o.UpdatedAtColumnName == "UPDATED_AT")))
            .ReturnsAsync(Success(new List<RespuestaHistoricalIncrementalSourceRow>(), "empty", "req-date"));

        var service = CreateService(incrementalSource: source, checkpoint: checkpoint);

        var result = await service.RunIncrementalBatchAsync(new RespuestaHistoricalIncrementalOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-date",
            OperationId = "op-date",
            DryRun = true,
            BatchSize = 100,
            SourceHasReliableUpdatedAt = true,
            UpdatedAtColumnName = "UPDATED_AT"
        });

        Assert.True(result.success);
        Assert.Equal("empty", result.data.MetaStatus);
        Assert.Equal(RespuestaHistoricalIncrementalModes.ByUpdatedAt, result.data.Mode);
        Assert.Equal(RespuestaHistoricalIncrementalCapabilities.UpdatedAtIncremental, result.data.Capability);
        source.Verify(
            x => x.GetNewByIdBatchAsync(It.IsAny<RespuestaHistoricalIncrementalOptions>()),
            Times.Never);
    }

    private static RespuestaHistoricalIncrementalService CreateService(
        Mock<IRespuestaHistoricalIncrementalSourceRepository>? incrementalSource = null,
        Mock<IRespuestaHistoricalBackfillSourceRepository>? documentSource = null,
        Mock<IRespuestaHistoricalContextIndexRepository>? contextIndex = null,
        Mock<IRespuestaHistoricalDocumentIndexRepository>? documentIndex = null,
        Mock<IRespuestaHistoricalContextEventRepository>? events = null,
        Mock<IRespuestaHistoricalIndexOperationRepository>? operations = null,
        Mock<IRespuestaHistoricalContextCheckpointRepository>? checkpoint = null)
    {
        incrementalSource ??= new Mock<IRespuestaHistoricalIncrementalSourceRepository>();
        documentSource ??= new Mock<IRespuestaHistoricalBackfillSourceRepository>();
        contextIndex ??= new Mock<IRespuestaHistoricalContextIndexRepository>();
        documentIndex ??= new Mock<IRespuestaHistoricalDocumentIndexRepository>();
        events ??= new Mock<IRespuestaHistoricalContextEventRepository>();
        operations ??= new Mock<IRespuestaHistoricalIndexOperationRepository>();
        checkpoint ??= new Mock<IRespuestaHistoricalContextCheckpointRepository>();

        return new RespuestaHistoricalIncrementalService(
            incrementalSource.Object,
            documentSource.Object,
            contextIndex.Object,
            documentIndex.Object,
            events.Object,
            operations.Object,
            checkpoint.Object,
            NullLogger<RespuestaHistoricalIncrementalService>.Instance);
    }

    private static AppResponses<T> Success<T>(T data, string status, string requestId)
    {
        return new AppResponses<T>
        {
            success = true,
            message = "OK",
            data = data,
            meta = new AppMeta { Status = status, RequestId = requestId },
            errors = []
        };
    }
}
