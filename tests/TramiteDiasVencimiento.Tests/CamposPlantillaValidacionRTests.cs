using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class CamposPlantillaValidacionRTests
{
    [Fact]
    public async Task SolicitaCamposPlantillaValidacionPqr_UsaObligatorioCampoDeLaPlantilla()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;

        dapper
            .Setup(x => x.GetAllAsync<CAMPOS_PLANTILLA_VALIDACION_PQR>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<CAMPOS_PLANTILLA_VALIDACION_PQR>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new CAMPOS_PLANTILLA_VALIDACION_PQR
                    {
                        Nombre_Campo = "Identificacion",
                        Tipo_Campo = "VARCHAR(100)",
                        Obligatorio_Campo = 1
                    }
                ]
            });

        var repository = new CamposPlantillaValidacionR(dapper.Object);

        var result = await repository.SolicitaCamposPlantillaValidacionPqr(794, "DA");

        Assert.True(result.Success);
        Assert.NotNull(captured);
        Assert.Equal("relacion_script_plantilla rsp", captured!.TableName);
        Assert.Contains(
            "INNER JOIN campos_plantilla_validacion cpv",
            captured.Joins.Single());
        Assert.Contains(
            "cpv.Plantilla_Validacion_Id_Plantilla_Validacion",
            captured.Joins.Single());
        Assert.Equal(794, captured.Filters["rsp.script_actividades_id_script"]);
        Assert.False(captured.Filters.ContainsKey("cpv.Visible_Campo"));
        Assert.Contains("cpv.Visible_Campo AS Visible_Campo", captured.Columns);
        Assert.Contains("cpv.Obligatorio_Campo AS Obligatorio_Campo", captured.Columns);
        Assert.DoesNotContain("cpv.Obligatorio_Campo_pqr AS Obligatorio_Campo", captured.Columns);
    }
}
