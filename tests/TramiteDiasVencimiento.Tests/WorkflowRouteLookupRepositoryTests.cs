using MiApp.Models.Models.Workflow.RutaTrabajo;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class WorkflowRouteLookupRepositoryTests
{
    [Fact]
    public async Task ResolveByTaskAsync_ConsultaRutaEfectivaConAliasWorkflow()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine
            .Setup(e => e.GetAllAsync<InicioTareasWorkflow>(It.Is<QueryOptions>(options =>
                options.TableName == "INICIO_TAREAS_WORKFLOW"
                && options.DefaultAlias == "WF"
                && options.Limit == 1
                && options.Filters != null
                && (long)options.Filters["ID_TAREA"] == 789
                && options.Columns != null
                && options.Columns.Single() == "Rutas_Workflow_id_Ruta")))
            .ReturnsAsync(new QueryResult<InicioTareasWorkflow>
            {
                Success = true,
                Data = [new InicioTareasWorkflow { ID_TAREA = 789, Rutas_Workflow_id_Ruta = 34 }]
            });
        var repository = new WorkflowRouteLookupRepository(engine.Object);

        var result = await repository.ResolveByTaskAsync(789, " WF ");

        Assert.Equal(34, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ResolveByTaskAsync_NormalizaRutaNoValidaANull(int route)
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine
            .Setup(e => e.GetAllAsync<InicioTareasWorkflow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<InicioTareasWorkflow>
            {
                Success = true,
                Data = [new InicioTareasWorkflow { Rutas_Workflow_id_Ruta = route }]
            });
        var repository = new WorkflowRouteLookupRepository(engine.Object);

        var result = await repository.ResolveByTaskAsync(789, "WF");

        Assert.Null(result);
    }
}
