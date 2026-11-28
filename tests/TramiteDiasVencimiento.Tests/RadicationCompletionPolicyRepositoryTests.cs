using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RadicationCompletionPolicyRepositoryTests
{
    [Fact]
    public async Task GetAsync_IdentificadorInvalido_NoInvocaMotor()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new RadicationCompletionPolicyRepository(engine.Object);

        var result = await repository.GetAsync(0, "DA", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(
            "RADICACION_COMPLETION_POLICY_NOT_CONFIGURED",
            Assert.IsType<AppError>(result.errors!.Single()).Code);
        engine.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAsync_ConsultaUnaFilaParametrizada_ConservaAliasYFiltro()
    {
        var engine = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        engine
            .Setup(e => e.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<RadicationCompletionPolicyRecord>
            {
                Success = true,
                Data =
                [
                    new RadicationCompletionPolicyRecord
                    {
                        IdEstadoRadicado = 99,
                        IdUsuarioRadicador = 55,
                        IdPlantilla = 100,
                        IdTipoDocEntrante = 9,
                        IdPlantillaTipoDocEntrante = 100,
                        Estado = 0,
                        UtilTipoModuloEnvio = 3
                    }
                ]
            });
        var repository = new RadicationCompletionPolicyRepository(engine.Object);

        var result = await repository.GetAsync(99, "DA", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal(99, result.data.IdEstadoRadicado);
        Assert.NotNull(captured);
        Assert.Equal("ra_rad_estados_modulo_radicacion", captured!.TableName);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.Equal(2, captured.Limit);
        Assert.Equal(99L, captured.Filters!["id_estado_radicado"]);
        Assert.Contains("LEFT JOIN tipo_doc_entrante", captured.Joins!.Single());
    }

    [Fact]
    public async Task GetAsync_MultiplesFilas_RetornaAmbiguedadSinElegirLaPrimera()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine
            .Setup(e => e.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RadicationCompletionPolicyRecord>
            {
                Success = true,
                Data =
                [
                    new RadicationCompletionPolicyRecord { IdEstadoRadicado = 99 },
                    new RadicationCompletionPolicyRecord { IdEstadoRadicado = 99 }
                ]
            });
        var repository = new RadicationCompletionPolicyRepository(engine.Object);

        var result = await repository.GetAsync(99, "DA", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(
            "RADICACION_COMPLETION_POLICY_AMBIGUOUS",
            Assert.IsType<AppError>(result.errors!.Single()).Code);
        Assert.Null(result.data);
    }

    [Fact]
    public async Task GetAsync_FallaDelMotor_RetornaErrorSanitizado()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine
            .Setup(e => e.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RadicationCompletionPolicyRecord>
            {
                Success = false,
                ErrorMessage = "detalle-interno-no-exponible"
            });
        var repository = new RadicationCompletionPolicyRepository(engine.Object);

        var result = await repository.GetAsync(99, "DA", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(
            "RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE",
            Assert.IsType<AppError>(result.errors!.Single()).Code);
        Assert.DoesNotContain("detalle-interno-no-exponible", result.message);
    }
}
