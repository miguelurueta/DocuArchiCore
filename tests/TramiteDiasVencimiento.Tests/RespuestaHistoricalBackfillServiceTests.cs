using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Backfill;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalBackfillServiceTests
{
    [Fact]
    public void StableSourceId_DebeSerDeterministicoParaPrincipalYAnexo()
    {
        var principal = RespuestaHistoricalBackfillSourceRepository.BuildMainStableSourceId(
            123,
            "IMP03GESTIONTMP",
            456);

        var anexo = RespuestaHistoricalBackfillSourceRepository.BuildAttachmentStableSourceId(
            123,
            77,
            "GABANEXO",
            890);

        Assert.Equal("historico:principal:123:IMP03GESTIONTMP:456", principal);
        Assert.Equal("historico:anexo:123:77:GABANEXO:890", anexo);
    }

    [Fact]
    public async Task RunBatchAsync_CuandoForceNoTieneReason_RetornaErrorSinLeerFuente()
    {
        var source = new Mock<IRespuestaHistoricalBackfillSourceRepository>(MockBehavior.Strict);
        var service = CreateService(source: source);

        var result = await service.RunBatchAsync(new RespuestaHistoricalBackfillOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-force",
            Force = true,
            BatchSize = 100
        });

        Assert.False(result.success);
        Assert.Equal("failed", result.meta?.Status);
        Assert.Contains(result.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_BACKFILL_REASON_REQUIRED");
        source.Verify(
            x => x.GetEffectiveBatchAsync(It.IsAny<RespuestaHistoricalBackfillOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task RunBatchAsync_DryRunProcesaSoloRespuestaEfectivaYSinPersistir()
    {
        var source = new Mock<IRespuestaHistoricalBackfillSourceRepository>();
        var contextIndex = new Mock<IRespuestaHistoricalContextIndexRepository>(MockBehavior.Strict);
        var documentIndex = new Mock<IRespuestaHistoricalDocumentIndexRepository>(MockBehavior.Strict);
        var events = new Mock<IRespuestaHistoricalContextEventRepository>(MockBehavior.Strict);
        var operations = new Mock<IRespuestaHistoricalIndexOperationRepository>(MockBehavior.Strict);
        var checkpoints = new Mock<IRespuestaHistoricalContextCheckpointRepository>();

        checkpoints
            .Setup(x => x.GetByProcessAsync("respuesta_historical_backfill", "id_respuesta_radicado", "DA", "req-dry"))
            .ReturnsAsync(Success(new List<RespuestaHistoricalContextCheckpointRecord>(), "empty", "req-dry"));

        source
            .Setup(x => x.GetEffectiveBatchAsync(It.Is<RespuestaHistoricalBackfillOptions>(o => o.DefaultDbAlias == "DA")))
            .ReturnsAsync(Success(new List<RespuestaHistoricalBackfillSourceRow>
            {
                new()
                {
                    IdRespuestaRadicado = 10,
                    TramiteDocumento = "TUTELA",
                    FechaRespuesta = null
                },
                new()
                {
                    IdRespuestaRadicado = 11,
                    TramiteDocumento = "TUTELA",
                    Radicado = "RAD-11",
                    FechaRespuesta = new DateTime(2026, 6, 23),
                    IdImagenRespuesta = 900,
                    SourceUpdatedAt = new DateTime(2026, 6, 23, 1, 2, 3, DateTimeKind.Utc)
                }
            }, "OK", "req-dry"));

        source
            .Setup(x => x.ResolveDocumentsAsync(
                It.Is<RespuestaHistoricalBackfillSourceRow>(r => r.IdRespuestaRadicado == 11),
                "DA",
                "req-dry"))
            .ReturnsAsync(Success(new List<RespuestaHistoricalBackfillDocumentCandidate>
            {
                new()
                {
                    SourceType = "principal",
                    IdRespuestaRadicado = 11,
                    IdDocumento = 900,
                    Gabinete = "IMP03GESTIONTMP",
                    StableSourceId = "historico:principal:11:IMP03GESTIONTMP:900"
                },
                new()
                {
                    SourceType = "anexo",
                    IdRespuestaRadicado = 11,
                    IdAnexoRespuesta = 30,
                    IdDocumento = 901,
                    Gabinete = "GABANEXO",
                    StableSourceId = "historico:anexo:11:30:GABANEXO:901"
                }
            }, "OK", "req-dry"));

        var service = CreateService(source, contextIndex, documentIndex, events, operations, checkpoints);

        var result = await service.RunBatchAsync(new RespuestaHistoricalBackfillOptions
        {
            DefaultDbAlias = "DA",
            RequestId = "req-dry",
            OperationId = "op-dry",
            DryRun = true,
            BatchSize = 100
        });

        Assert.True(result.success);
        Assert.Equal("success", result.data.MetaStatus);
        Assert.Equal(2, result.data.ReadCount);
        Assert.Equal(1, result.data.IndexedCount);
        Assert.Equal(1, result.data.SkippedCount);
        Assert.Equal(0, result.data.FailedCount);
        Assert.Equal(1, result.data.MainDocumentCount);
        Assert.Equal(1, result.data.AttachmentCount);
        Assert.Equal(11, result.data.LastIdRespuestaRadicado);

        contextIndex.VerifyNoOtherCalls();
        documentIndex.VerifyNoOtherCalls();
        events.VerifyNoOtherCalls();
        operations.VerifyNoOtherCalls();
        checkpoints.Verify(
            x => x.InsertAsync(
                It.IsAny<RespuestaHistoricalContextCheckpointRecord>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    private static RespuestaHistoricalBackfillService CreateService(
        Mock<IRespuestaHistoricalBackfillSourceRepository>? source = null,
        Mock<IRespuestaHistoricalContextIndexRepository>? contextIndex = null,
        Mock<IRespuestaHistoricalDocumentIndexRepository>? documentIndex = null,
        Mock<IRespuestaHistoricalContextEventRepository>? events = null,
        Mock<IRespuestaHistoricalIndexOperationRepository>? operations = null,
        Mock<IRespuestaHistoricalContextCheckpointRepository>? checkpoints = null)
    {
        source ??= new Mock<IRespuestaHistoricalBackfillSourceRepository>();
        contextIndex ??= new Mock<IRespuestaHistoricalContextIndexRepository>();
        documentIndex ??= new Mock<IRespuestaHistoricalDocumentIndexRepository>();
        events ??= new Mock<IRespuestaHistoricalContextEventRepository>();
        operations ??= new Mock<IRespuestaHistoricalIndexOperationRepository>();
        checkpoints ??= new Mock<IRespuestaHistoricalContextCheckpointRepository>();

        return new RespuestaHistoricalBackfillService(
            source.Object,
            contextIndex.Object,
            documentIndex.Object,
            events.Object,
            operations.Object,
            checkpoints.Object,
            NullLogger<RespuestaHistoricalBackfillService>.Instance);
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
