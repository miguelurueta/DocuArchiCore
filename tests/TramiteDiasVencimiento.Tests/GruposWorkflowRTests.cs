using MiApp.Models.Models.Workflow.Grupo;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class GruposWorkflowRTests
{
    [Fact]
    public async Task SolicitaIdActividadRelacionadaGrupo_UsaColumnaRealIdActividad()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;

        dapper
            .Setup(d => d.GetAllAsync<GruposWorkflow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => captured = q)
            .ReturnsAsync(new QueryResult<GruposWorkflow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new GruposWorkflow
                    {
                        Id_Grupo = 7,
                        Rutas_Workflow_id_Ruta = 1,
                        Nombre_Grupo = "Grupo pruebas",
                        Fecha_Creacion = DateTime.UtcNow,
                        Estado_Grupo = 1,
                        id_Actividad = 44
                    }
                ]
            });

        var repository = new GruposWorkflowR(dapper.Object);

        var result = await repository.SolicitaIdActividadRelacionadaGrupo(7, "WF");

        Assert.True(result.Success);
        Assert.NotNull(captured);
        Assert.Equal("grupos_workflow", captured!.TableName);
        Assert.Equal(7, captured.Filters["Id_Grupo"]);
        Assert.Equal(["id_Actividad"], captured.Columns);
        Assert.DoesNotContain("Id_Actvidad", captured.Columns);
    }
}
