using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ContextoDocumentalWorkflowRepositoryTests
{
    [Fact]
    public async Task ResolveWorkflowTask_UsaFuenteCanonicaSinHistorialNiLimit()
    {
        var engine = new Mock<IDapperCrudEngine>();
        QueryOptions? taskPlan = null;
        engine.Setup(x => x.GetAllAsync<WorkflowRouteRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowRouteRow>
            {
                Success = true,
                Data = [new WorkflowRouteRow { RouteName = "CORRESP" }]
            });
        engine.Setup(x => x.GetAllAsync<WorkflowTaskRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(plan => taskPlan = plan)
            .ReturnsAsync(new QueryResult<WorkflowTaskRow>
            {
                Success = true,
                Data =
                [
                    new WorkflowTaskRow
                    {
                        IdTareaWorkflow = 933,
                        Radicado = "R-1",
                        IdGabinete = 8,
                        IdActividad = 17,
                        IdUsuarioWorkflow = 41,
                        EstadoTarea = 0,
                        EstadoModuloRadicado = 1,
                        EstadoActividadModuloRadicado = 0,
                        TipoActividad = "NORMAL"
                    }
                ]
            });

        var result = await new ContextoDocumentalRepository(engine.Object).ResolveWorkflowTaskAsync(
            "R-1", 9, 933, "WF", CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.Ready, result.Status);
        Assert.NotNull(taskPlan);
        Assert.Equal("estados_tarea_workflow etw", taskPlan!.TableName);
        Assert.Null(taskPlan.Limit);
        Assert.Equal(3, taskPlan.Joins.Count);
        Assert.Contains("INNER JOIN DAT_ADIC_TARCORRESP DAT", taskPlan.Joins[0]);
        Assert.Contains("listado_actividades_workflow", taskPlan.Joins[1]);
        Assert.Contains("actividades_generales_workflow", taskPlan.Joins[2]);
        Assert.DoesNotContain("wf_gestion_tarea_usuario", taskPlan.TableName, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("wf_gestion_tarea_usuario", taskPlan.Joins[0], StringComparison.OrdinalIgnoreCase);
        Assert.Equal(933, taskPlan.Filters["etw.Inicio_Tareas_Workflow_id_Tarea"]);
        Assert.Equal(0, taskPlan.Filters["etw.ESTADO_TAREA"]);
        Assert.DoesNotContain("DAT.estado_modulo_radicado", taskPlan.Filters.Keys);
        Assert.Equal(0, taskPlan.Filters["etw.ESTADO_ACTIVIDA_MODULO_RAD"]);
        Assert.Contains(taskPlan.AdvancedFilters, filter => filter.Column == "etw.Fecha_Seleccion" && filter.Operators == "IS NULL");
        Assert.Contains(taskPlan.AdvancedFilters, filter => filter.Column == "etw.Fecha_Fin" && filter.Operators == "IS NULL");
    }

    [Fact]
    public async Task ResolveWorkflowTask_DuplicidadRetornaAmbiguous()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<WorkflowRouteRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowRouteRow>
            {
                Success = true,
                Data = [new WorkflowRouteRow { RouteName = "CORRESP" }]
            });
        var row = new WorkflowTaskRow { IdTareaWorkflow = 933, Radicado = "R-1" };
        engine.Setup(x => x.GetAllAsync<WorkflowTaskRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowTaskRow> { Success = true, Data = [row, row] });

        var result = await new ContextoDocumentalRepository(engine.Object).ResolveWorkflowTaskAsync(
            "R-1", 9, 933, "WF", CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.Ambiguous, result.Status);
    }

    [Theory]
    [InlineData("RUTA-MALA")]
    [InlineData("RUTA;DROP")]
    public async Task ResolveWorkflowTask_RutaInseguraNoConsultaTarea(string route)
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<WorkflowRouteRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowRouteRow>
            {
                Success = true,
                Data = [new WorkflowRouteRow { RouteName = route }]
            });

        var result = await new ContextoDocumentalRepository(engine.Object).ResolveWorkflowTaskAsync(
            "R-1", 9, 933, "WF", CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.InvalidConfiguration, result.Status);
        engine.Verify(x => x.GetAllAsync<WorkflowTaskRow>(It.IsAny<QueryOptions>()), Times.Never);
    }
}
