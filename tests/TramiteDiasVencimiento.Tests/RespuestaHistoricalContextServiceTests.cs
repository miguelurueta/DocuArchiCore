using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Consulta;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalContextServiceTests
{
    [Fact]
    public async Task GetContextAsync_CuandoRequestEsNulo_RetornaErrorValidacion()
    {
        var service = CreateService();

        var result = await service.GetContextAsync(null, "DA", 1, "req-1");

        Assert.False(result.success);
        Assert.Equal("invalid", result.meta?.Status);
        Assert.Contains(result.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_INVALID_REQUEST");
    }

    [Fact]
    public async Task GetContextAsync_CuandoNoTieneFiltros_RetornaErrorValidacion()
    {
        var service = CreateService();

        var result = await service.GetContextAsync(new RespuestaHistoricalContextRequestDto(), "DA", 1, "req-2");

        Assert.False(result.success);
        Assert.Equal("invalid", result.meta?.Status);
    }

    [Fact]
    public async Task GetContextAsync_CuandoSoloTramiteDocumento_AplicaLimitesYAdvertencia()
    {
        var repository = new Mock<IRespuestaHistoricalContextReadRepository>();
        repository
            .Setup(x => x.SearchContextAsync(It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-3"))
            .ReturnsAsync(new AppResponses<List<RespuestaHistoricalContextReadModel>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new RespuestaHistoricalContextReadModel
                    {
                        Id = 1,
                        IdRespuestaRadicado = 100,
                        TramiteDocumento = "ACCION_TUTELA",
                        ContextStatus = "ready"
                    }
                ],
                errors = []
            });

        repository
            .Setup(x => x.SearchDocumentsAsync(It.IsAny<IReadOnlyCollection<long>>(), It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-3"))
            .ReturnsAsync(new AppResponses<List<RespuestaHistoricalDocumentReadModel>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            });

        var service = CreateService(repository);

        var result = await service.GetContextAsync(
            new RespuestaHistoricalContextRequestDto
            {
                TramiteDocumento = "ACCION_TUTELA",
                MaxRespuestas = 50,
                MaxDocumentos = 80
            },
            "DA",
            1,
            "req-3");

        Assert.True(result.success);
        Assert.Equal("ready", result.data.ContextStatus);
        Assert.Equal(5, result.data.Limits.MaxRespuestasAplicado);
        Assert.Equal(10, result.data.Limits.MaxDocumentosAplicado);
        Assert.Contains(result.data.Warnings, x => x.Contains("TRAMITE_DOCUMENTO"));
    }

    [Fact]
    public async Task GetContextAsync_CuandoReadModelNoTieneResultados_RetornaEmptySuccess()
    {
        var repository = new Mock<IRespuestaHistoricalContextReadRepository>();
        repository
            .Setup(x => x.SearchContextAsync(It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-4"))
            .ReturnsAsync(new AppResponses<List<RespuestaHistoricalContextReadModel>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            });

        var service = CreateService(repository);

        var result = await service.GetContextAsync(
            new RespuestaHistoricalContextRequestDto { IdTareaWf = 10 },
            "DA",
            1,
            "req-4");

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Equal("empty", result.data.ContextStatus);
        Assert.Empty(result.data.Respuestas);
    }

    private static RespuestaHistoricalContextService CreateService(Mock<IRespuestaHistoricalContextReadRepository>? repository = null)
    {
        repository ??= new Mock<IRespuestaHistoricalContextReadRepository>();

        return new RespuestaHistoricalContextService(
            repository.Object,
            NullLogger<RespuestaHistoricalContextService>.Instance);
    }
}
