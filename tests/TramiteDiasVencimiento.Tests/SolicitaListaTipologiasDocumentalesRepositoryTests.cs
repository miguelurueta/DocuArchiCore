using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitaListaTipologiasDocumentalesRepositoryTests
{
    [Fact]
    public async Task SolicitaPoliticaGlobalAsync_UsaQueryOptionsParametrizado()
    {
        var engine = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        engine.Setup(e => e.GetAllAsync<SolicitaListaTipologiasDocumentalesRepository.ConfiguracionTipologiaGlobalRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(o => captured = o)
            .ReturnsAsync(new QueryResult<SolicitaListaTipologiasDocumentalesRepository.ConfiguracionTipologiaGlobalRow>
            {
                Success = true,
                Data = [new SolicitaListaTipologiasDocumentalesRepository.ConfiguracionTipologiaGlobalRow { RequiereTipologia = 1 }]
            });
        var repository = new SolicitaListaTipologiasDocumentalesRepository(engine.Object, Mock.Of<ILogger<SolicitaListaTipologiasDocumentalesRepository>>());

        var result = await repository.SolicitaPoliticaGlobalAsync(9, false, "DA", "req-1");

        Assert.True(result);
        Assert.Equal("RA_DIG_CONFIG_DIGITALIZACION", captured!.TableName);
        Assert.Equal(9L, captured.Filters["tipo_doc_saliente_id_Tip_Doc_Saliente"]);
        Assert.Equal(1, captured.Limit);
    }
    [Fact]
    public async Task SolicitaIdRutaWorkflowPorTareaAsync_ConstruyeQueryOptionsEsperado()
    {
        var engine = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        engine.Setup(e => e.GetAllAsync<SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow>
            {
                Success = true,
                Data =
                [
                    new SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow { IdRutaWf = 7 }
                ]
            });

        var repository = new SolicitaListaTipologiasDocumentalesRepository(
            engine.Object,
            Mock.Of<ILogger<SolicitaListaTipologiasDocumentalesRepository>>());

        var result = await repository.SolicitaIdRutaWorkflowPorTareaAsync(123, "WF", "req-1");

        Assert.Equal(7, result);
        Assert.NotNull(captured);
        Assert.Equal("INICIO_TAREAS_WORKFLOW", captured!.TableName);
        Assert.Equal("WF", captured.DefaultAlias);
        Assert.Contains("Rutas_Workflow_id_Ruta AS IdRutaWf", captured.Columns);
        Assert.Equal(123L, captured.Filters["ID_TAREA"]);
        Assert.Equal(1, captured.Limit);
    }

    [Fact]
    public async Task SolicitaIdRutaWorkflowPorTareaAsync_SinDato_RetornaNull()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(e => e.GetAllAsync<SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow>
            {
                Success = true,
                Data = []
            });

        var repository = new SolicitaListaTipologiasDocumentalesRepository(
            engine.Object,
            Mock.Of<ILogger<SolicitaListaTipologiasDocumentalesRepository>>());

        var result = await repository.SolicitaIdRutaWorkflowPorTareaAsync(123, "WF", "req-1");

        Assert.Null(result);
    }

    [Fact]
    public async Task SolicitaIdRutaWorkflowPorTareaAsync_ErrorEngine_PropagaErrorSanitizable()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(e => e.GetAllAsync<SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<SolicitaListaTipologiasDocumentalesRepository.RutaWorkflowTareaRow>
            {
                Success = false,
                ErrorMessage = "No fue posible resolver ruta workflow"
            });

        var repository = new SolicitaListaTipologiasDocumentalesRepository(
            engine.Object,
            Mock.Of<ILogger<SolicitaListaTipologiasDocumentalesRepository>>());

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            repository.SolicitaIdRutaWorkflowPorTareaAsync(123, "WF", "req-1"));

        Assert.Contains("ruta workflow", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
