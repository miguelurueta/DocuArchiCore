using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalContextPersistenceRepositoryTests
{
    [Fact]
    public async Task InsertOperation_CuandoForceSinReason_RetornaValidacionSinInvocarEngine()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new RespuestaHistoricalIndexOperationRepository(
            engine.Object,
            NullLogger<RespuestaHistoricalIndexOperationRepository>.Instance);

        var result = await repository.InsertAsync(
            new RespuestaHistoricalIndexOperationRecord
            {
                operation_id = "op-1",
                operation_type = "backfill",
                force = true
            },
            "DA",
            "req-1");

        Assert.False(result.success);
        Assert.Equal("validation_error", result.meta?.Status);
        engine.Verify(
            x => x.InsertAsync(
                It.IsAny<QueryOptions>(),
                It.IsAny<RespuestaHistoricalIndexOperationRecord>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task InsertEvent_CuandoOperationIdVacio_RetornaValidacionSinInvocarEngine()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new RespuestaHistoricalContextEventRepository(
            engine.Object,
            NullLogger<RespuestaHistoricalContextEventRepository>.Instance);

        var result = await repository.InsertAsync(
            new RespuestaHistoricalContextEventRecord
            {
                event_type = "document_indexed"
            },
            "DA",
            "req-2");

        Assert.False(result.success);
        Assert.Equal("validation_error", result.meta?.Status);
        engine.Verify(
            x => x.InsertAsync(
                It.IsAny<QueryOptions>(),
                It.IsAny<RespuestaHistoricalContextEventRecord>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }
}
