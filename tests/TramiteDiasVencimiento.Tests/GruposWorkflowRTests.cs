using MiApp.Models.Models.Workflow.Grupo;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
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

    [Theory]
    [InlineData("valido")]
    [InlineData("ausente")]
    [InlineData("proveedor")]
    [InlineData("sin-causa")]
    [InlineData("ambiguo")]
    public async Task ConsultarContextoInicial_ConservaFiltrosCardinalidadYCausa(string caso)
    {
        var crud = new Mock<IDapperCrudEngine>();
        QueryOptions? consulta = null;
        var causa = new TimeoutException("SELECT secret FROM private_table");
        var grupo = new GruposWorkflow { Id_Grupo = 7, Rutas_Workflow_id_Ruta = 1, Nombre_Grupo = "fixture", Estado_Grupo = 1, id_Actividad = 18 };
        var filas = new QueryResult<GruposWorkflow>
            {
                Success = caso is not ("proveedor" or "sin-causa"),
                Data = caso == "valido" ? [grupo] : caso == "ambiguo" ? [grupo, grupo] : []
            };
        typeof(QueryResult<GruposWorkflow>).GetProperty("Cause", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(filas, caso == "proveedor" ? causa : null);
        crud.Setup(x => x.GetAllAsync<GruposWorkflow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => consulta = q)
            .ReturnsAsync(filas);
        var diagnostico = new DatabaseOperationDiagnostics();
        var resultado = await new GruposWorkflowR(crud.Object)
            .ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", diagnostico);

        Assert.NotNull(consulta);
        Assert.Equal("WF", consulta.DefaultAlias);
        Assert.Equal(7, consulta.Filters["grupo.Id_Grupo"]);
        Assert.Equal(1, consulta.Filters["grupo.Rutas_Workflow_id_Ruta"]);
        Assert.Equal(1, consulta.Filters["grupo.Estado_Grupo"]);
        Assert.Equal(1, consulta.Filters["ruta.Estado_Ruta"]);
        Assert.Equal(2, consulta.Limit);
        Assert.Equal(2, consulta.Joins.Count);
        Assert.Contains(consulta.Joins, join => join.Contains("actividad.Rutas_Workflow_id_Ruta = grupo.Rutas_Workflow_id_Ruta"));
        Assert.Equal(caso is "valido" or "ausente", resultado.Success);
        Assert.Equal(caso is "proveedor" or "sin-causa" or "ambiguo", diagnostico.Failed);
        if (caso == "valido") Assert.Same(grupo, resultado.Data);
        else Assert.Null(resultado.Data);
        if (caso == "proveedor") Assert.Same(causa, diagnostico.Cause);
        Assert.DoesNotContain("private_table", resultado.Message);
    }
}
