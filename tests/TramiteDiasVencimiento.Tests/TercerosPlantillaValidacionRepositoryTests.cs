using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaValidacionRepositoryTests
{
    [Fact]
    public async Task CrearRegistroAsync_MarcaIdentificacionComoUnicaAunqueMetadataUnicoNoEsteActiva()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.InsertDynamicWithValidationAsync(
                It.IsAny<QueryOptions>(),
                "7",
                true,
                "id_Dest_Ext"))
            .Callback<QueryOptions, string, bool, string>((options, _, _, _) => captured = options)
            .ReturnsAsync(new QueryResult<int> { Success = true, Message = "YES", Data = [10] });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.CrearRegistroAsync(
            "destinatario_externo",
            "id_Dest_Ext",
            new Dictionary<string, object?> { ["IDENTIFICACION"] = "900123456", ["NOMBRE"] = "ACME" },
            CamposBase(),
            "DA",
            "7");

        Assert.True(result.Success);
        Assert.NotNull(captured);
        Assert.Contains(captured!.CampoParameterRegla, x =>
            x.Nombre == "IDENTIFICACION" &&
            x.CampoTipo.EsUnico);
        Assert.Contains(captured.CampoParameterRegla, x =>
            x.Nombre == "NOMBRE" &&
            !x.CampoTipo.EsUnico);
    }

    [Fact]
    public async Task CrearRegistroAsync_CuandoNoVieneIdentificacion_MarcaNombreComoUnicoExacto()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.InsertDynamicWithValidationAsync(
                It.IsAny<QueryOptions>(),
                "7",
                true,
                "id_Dest_Ext"))
            .Callback<QueryOptions, string, bool, string>((options, _, _, _) => captured = options)
            .ReturnsAsync(new QueryResult<int> { Success = true, Message = "YES", Data = [10] });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.CrearRegistroAsync(
            "destinatario_externo",
            "id_Dest_Ext",
            new Dictionary<string, object?> { ["NOMBRE"] = "ACME" },
            CamposBase(identificacionObligatoria: false),
            "DA",
            "7");

        Assert.True(result.Success);
        Assert.NotNull(captured);
        Assert.Contains(captured!.CampoParameterRegla, x =>
            x.Nombre == "NOMBRE" &&
            x.CampoTipo.EsUnico);
    }

    [Fact]
    public async Task ActualizarRegistroAsync_UsaFiltroPrimaryKeyYReglasUnicasExcluyendoRegistroActual()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.UpdateDynamicWithValidationAsync(
                It.IsAny<QueryOptions>(),
                "7"))
            .Callback<QueryOptions, string>((options, _) => captured = options)
            .ReturnsAsync(new QueryResult<bool> { Success = true, Message = "YES", Data = [true], TotalRecords = 1 });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.ActualizarRegistroAsync(
            "destinatario_externo",
            "id_Dest_Ext",
            10,
            new Dictionary<string, object?> { ["IDENTIFICACION"] = "900123456", ["NOMBRE"] = "ACME EDITADO" },
            CamposBase(),
            "DA",
            "7");

        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("destinatario_externo", captured!.TableName);
        Assert.Equal(10, captured.Filters["id_Dest_Ext"]);
        Assert.Equal("900123456", captured.ReglasValidacionCampo["IDENTIFICACION"]);
        Assert.Contains(captured.CampoParameterRegla, x =>
            x.Nombre == "IDENTIFICACION" &&
            x.CampoTipo.EsUnico);
    }

    private static List<CAMPOS_PLANTILLA_VALIDACION_PQR> CamposBase(bool identificacionObligatoria = true)
    {
        return
        [
            new()
            {
                Nombre_Campo = "id_Dest_Ext",
                Tipo_Campo = "INT",
                IDENTI_CAMPO = 1
            },
            new()
            {
                Nombre_Campo = "IDENTIFICACION",
                Tipo_Campo = "VARCHAR(100)",
                Campo_Iidenti_pqr = 1,
                Obligatorio_Campo = identificacionObligatoria ? 1 : 0,
                Unico_campo = 0
            },
            new()
            {
                Nombre_Campo = "NOMBRE",
                Tipo_Campo = "VARCHAR(100)",
                Campo_nombre_pqr = 1,
                Obligatorio_Campo = 1,
                Unico_campo = 0
            }
        ];
    }
}
