using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalContextReadRepositoryTests
{
    [Fact]
    public async Task SearchDocumentsAsync_UsaMultiValueFiltersParaIdsRespuesta()
    {
        QueryOptions? captured = null;
        var dapper = new Mock<IDapperCrudEngine>();
        dapper
            .Setup(x => x.GetAllAsync<RespuestaHistoricalDocumentReadModel>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(x => captured = x)
            .ReturnsAsync(new QueryResult<RespuestaHistoricalDocumentReadModel>
            {
                Success = true,
                Message = "OK",
                ErrorMessage = string.Empty,
                Data = []
            });

        var repository = new RespuestaHistoricalContextReadRepository(
            dapper.Object,
            NullLogger<RespuestaHistoricalContextReadRepository>.Instance);

        var result = await repository.SearchDocumentsAsync(
            [100, 200, 200],
            new RespuestaHistoricalContextQuery { MaxDocumentos = 10 },
            "DA",
            "req-repo");

        Assert.True(result.success);
        Assert.NotNull(captured);
        Assert.Equal("ra_context_history_document_index", captured.TableName);
        Assert.True(captured.MultiValueFilters.ContainsKey("id_respuesta_radicado"));
        Assert.Equal([100L, 200L], captured.MultiValueFilters["id_respuesta_radicado"].Cast<long>());
        Assert.DoesNotContain(captured.RawConditions, x => x.Contains("id_respuesta_radicado IN", StringComparison.OrdinalIgnoreCase));
    }
}
