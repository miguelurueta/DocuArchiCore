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
    public async Task GetContextAsync_CuandoUsuarioEsInvalido_RetornaErrorValidacion()
    {
        var repository = new Mock<IRespuestaHistoricalContextReadRepository>(MockBehavior.Strict);
        var service = CreateService(repository);

        var result = await service.GetContextAsync(
            new RespuestaHistoricalContextRequestDto { IdTareaWf = 10 },
            "DA",
            0,
            "req-user");

        Assert.False(result.success);
        Assert.Equal("invalid", result.meta?.Status);
        Assert.Contains(result.errors?.OfType<AppError>() ?? [], x => x.Code == "CTX_HIST_INVALID_USER");
        repository.VerifyNoOtherCalls();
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
        Assert.NotEmpty(result.data.Fuentes);
        Assert.True(result.data.SourceCoverage.UsaSoloReadModel);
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

    [Fact]
    public async Task GetContextAsync_CuandoIncluyeFlagsFalse_OmiteResumenYFragmentos()
    {
        var repository = new Mock<IRespuestaHistoricalContextReadRepository>();
        repository
            .Setup(x => x.SearchContextAsync(It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-flags"))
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
                        ContextStatus = "ready",
                        SummaryText = "Resumen respuesta"
                    }
                ],
                errors = []
            });

        repository
            .Setup(x => x.SearchDocumentsAsync(It.IsAny<IReadOnlyCollection<long>>(), It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-flags"))
            .ReturnsAsync(new AppResponses<List<RespuestaHistoricalDocumentReadModel>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new RespuestaHistoricalDocumentReadModel
                    {
                        Id = 9,
                        IdRespuestaRadicado = 100,
                        StableSourceId = "doc-100-9",
                        SourceType = "documento",
                        IdDocumento = 9,
                        ExtractionStatus = "ready",
                        SummaryText = "Resumen documento",
                        FragmentsJson = "[\"fragmento\"]"
                    }
                ],
                errors = []
            });

        var service = CreateService(repository);

        var result = await service.GetContextAsync(
            new RespuestaHistoricalContextRequestDto
            {
                IdRespuestaRadicado = 100,
                IncluirResumen = false,
                IncluirFragmentos = false
            },
            "DA",
            1,
            "req-flags");

        Assert.True(result.success);
        Assert.Null(result.data.Respuestas.Single().SummaryText);
        Assert.Null(result.data.Documentos.Single().SummaryText);
        Assert.Empty(result.data.Documentos.Single().Fragmentos);
        Assert.True(result.data.SourceCoverage.ResumenOmitido);
        Assert.True(result.data.SourceCoverage.FragmentosOmitidos);
        Assert.NotEmpty(result.data.Fuentes);
    }

    [Fact]
    public async Task GetContextAsync_CuandoReadModelVieneFailed_PublicaPartial()
    {
        var repository = new Mock<IRespuestaHistoricalContextReadRepository>();
        repository
            .Setup(x => x.SearchContextAsync(It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-failed"))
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
                        ContextStatus = "failed"
                    }
                ],
                errors = []
            });

        repository
            .Setup(x => x.SearchDocumentsAsync(It.IsAny<IReadOnlyCollection<long>>(), It.IsAny<RespuestaHistoricalContextQuery>(), "DA", "req-failed"))
            .ReturnsAsync(new AppResponses<List<RespuestaHistoricalDocumentReadModel>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            });

        var service = CreateService(repository);

        var result = await service.GetContextAsync(
            new RespuestaHistoricalContextRequestDto { IdRespuestaRadicado = 100 },
            "DA",
            1,
            "req-failed");

        Assert.True(result.success);
        Assert.Equal("partial", result.data.ContextStatus);
    }

    private static RespuestaHistoricalContextService CreateService(Mock<IRespuestaHistoricalContextReadRepository>? repository = null)
    {
        repository ??= new Mock<IRespuestaHistoricalContextReadRepository>();

        return new RespuestaHistoricalContextService(
            repository.Object,
            NullLogger<RespuestaHistoricalContextService>.Instance);
    }
}
