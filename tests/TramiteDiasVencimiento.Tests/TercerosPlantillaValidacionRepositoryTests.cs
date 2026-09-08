using MiApp.DTOs.DTOs.General;
using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaValidacionRepositoryTests
{
    [Fact]
    public async Task SolicitaDatosAutoCompleteTerceroPlantilla_PrimaryKeyVacia_NoConstruyeSelectInvalido()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var repository = new PlantillaValidacionR(dapper.Object);

        var result = await repository.SolicitaDatosAutoCompleteTerceroPlantilla(
            new Class_config_general_service
            {
                TomPParameterTomSelelect = new ParameterTomSelelect
                {
                    NombrePlantillaValidacion = "destinatario_externo",
                    NameCampoPrimary = "",
                    CamposTomList =
                    [
                        new CamposTomList { NombreCampoTomList = "NOMBRE_REMITENTE" },
                        new CamposTomList { NombreCampoTomList = "IDENTIFICACION" }
                    ],
                    CamposTomSelect =
                    [
                        new CamposTomSelect { NombreCampoTomSlect = "NOMBRE_REMITENTE" }
                    ]
                }
            },
            "ACME",
            "DA");

        Assert.False(result.Success);
        Assert.Equal("ERROR_CONFIG", result.Message);
        dapper.Verify(x => x.GetAllAsync<object>(It.IsAny<QueryOptions>()), Times.Never);
    }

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

    [Fact]
    public async Task EliminarRegistroAsync_UsaFiltroPrimaryKeyConQueryOptions()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.DeleteAsync<object>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<bool> { Success = true, Message = "YES", Data = [true], TotalRecords = 1 });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.EliminarRegistroAsync(
            "destinatario_externo",
            "id_Dest_Ext",
            10,
            "DA");

        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("destinatario_externo", captured!.TableName);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.Equal(10, captured.Filters["id_Dest_Ext"]);
    }

    [Fact]
    public async Task TieneGuiasEnvioAsync_ConsultaRaGuiaInternaPorDestinatarioExt()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<object>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<object> { Success = true, Message = "YES", Data = [new object()], TotalRecords = 1 });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.TieneGuiasEnvioAsync(10, "DA");

        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("ra_guia_interna", captured!.TableName);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.Equal(10, captured.Filters["Destinatario_Ext"]);
        Assert.Equal(1, captured.Limit);
    }

    [Fact]
    public async Task SolicitaPlantillasRadicacionConReferenciaAsync_RetornaPlantillasConRelacion()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var captured = new List<QueryOptions>();
        var responses = new Queue<QueryResult<object>>();
        responses.Enqueue(new QueryResult<object>
        {
            Success = true,
            Message = "YES",
            Data = [new Dictionary<string, object> { ["NombrePlantilla"] = "ra_plantilla_radicacion" }]
        });
        responses.Enqueue(new QueryResult<object>
        {
            Success = true,
            Message = "YES",
            Data = [new object()],
            TotalRecords = 1
        });

        dapper.Setup(x => x.GetAllAsync<object>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured.Add(options))
            .ReturnsAsync(() => responses.Dequeue());

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.SolicitaPlantillasRadicacionConReferenciaAsync(794, 10, "DA");

        Assert.True(result.Success);
        Assert.Equal(["ra_plantilla_radicacion"], result.Data);
        Assert.Equal(2, captured.Count);
        Assert.Equal("ra_script_actividades", captured[0].TableName);
        Assert.Equal("DISTINCT NOMBRE_PLANTILLA AS NombrePlantilla", captured[0].RawSelect);
        Assert.Equal(794, captured[0].Filters["Id_Script"]);
        Assert.Equal("ra_plantilla_radicacion", captured[1].TableName);
        Assert.Equal(["Destinatario_Externo_id_Dest_Ext"], captured[1].Columns);
        Assert.Equal(10, captured[1].Filters["Destinatario_Externo_id_Dest_Ext"]);
        Assert.False(captured[1].Filters.ContainsKey("remit_dest_interno_id_remit_dest_int"));
    }

    [Fact]
    public async Task SolicitaOpcionesAutocompleteCampoAsync_UsaQueryOptionsConCampoPermitidoYPrefijo()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<TerceroCampoAutocompleteOptionDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<TerceroCampoAutocompleteOptionDto>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new TerceroCampoAutocompleteOptionDto { IdValue = "ACME", TexValue = "ACME" }
                ],
                TotalRecords = 1
            });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.SolicitaOpcionesAutocompleteCampoAsync(
            "destinatario_externo",
            "NOMBRE",
            "AC",
            10,
            "DA");

        Assert.True(result.Success);
        Assert.Single(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("destinatario_externo", captured!.TableName);
        Assert.Equal("DISTINCT NOMBRE AS IdValue, NOMBRE AS TexValue", captured.RawSelect);
        Assert.Contains(captured.RawConditions, x => x.Contains("NOMBRE LIKE @textoBuscado", StringComparison.Ordinal));
        Assert.Equal("AC%", captured.RawParameters["textoBuscado"]);
        Assert.Equal(10, captured.Limit);
        Assert.Equal("DA", captured.DefaultAlias);
    }

    [Fact]
    public async Task ObtenerPaisesAsync_ConsultaPaisRadicacionActivosOrdenados()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<TerceroCampoOpcionDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<TerceroCampoOpcionDto>
            {
                Success = true,
                Message = "YES",
                Data = [new TerceroCampoOpcionDto { Id = 1, Valor = "Colombia" }],
                TotalRecords = 1
            });

        var repository = new TercerosPlantillaUbicacionRepository(dapper.Object);

        var result = await repository.ObtenerPaisesAsync("DA");

        Assert.True(result.Success);
        Assert.Single(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("pais_radicacion", captured!.TableName);
        Assert.Contains("Id_Pais_Radicacion AS Id", captured.Columns);
        Assert.Contains("Nombre_Pais AS Valor", captured.Columns);
        Assert.Equal(1, captured.Filters["Estado_Pais"]);
        Assert.Equal("Nombre_Pais", captured.OrderByFields.Single().Column);
        Assert.Equal("DA", captured.DefaultAlias);
    }

    [Fact]
    public async Task ObtenerEstadoUbicacionAsync_UsaRawSelectParaCoalesce()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<It.IsAnyType>(It.IsAny<QueryOptions>()))
            .Callback((QueryOptions options) => captured = options)
            .ReturnsAsync((QueryResult<It.IsAnyType>)Activator.CreateInstance(typeof(QueryResult<>).MakeGenericType(typeof(It.IsAnyType)))!);

        dapper.Setup(x => x.GetAllAsync<object>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<object> { Success = true, Message = "YES", Data = [new object()], TotalRecords = 1 });

        var repository = new TercerosPlantillaUbicacionRepository(dapper.Object);

        await repository.ObtenerEstadoUbicacionAsync(794, "DA");

        Assert.NotNull(captured);
        Assert.Equal("relacion_script_plantilla rsp", captured!.TableName);
        Assert.Equal("COALESCE(pv.Habilita_Ubicacion, 0) AS Habilitada", captured.RawSelect);
        Assert.DoesNotContain(captured.Columns, column => column.Contains("COALESCE", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(794, captured.Filters["rsp.script_actividades_id_script"]);
        Assert.Equal(1, captured.Limit);
        Assert.Equal("DA", captured.DefaultAlias);
    }

    [Fact]
    public async Task ObtenerDepartamentosPorPaisAsync_ConsultaDepartRadicacionPorPais()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<TerceroCampoOpcionDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<TerceroCampoOpcionDto>
            {
                Success = true,
                Message = "YES",
                Data = [new TerceroCampoOpcionDto { Id = 5, Valor = "Antioquia" }],
                TotalRecords = 1
            });

        var repository = new TercerosPlantillaUbicacionRepository(dapper.Object);

        var result = await repository.ObtenerDepartamentosPorPaisAsync(1, "DA");

        Assert.True(result.Success);
        Assert.Single(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("depart_radicacion", captured!.TableName);
        Assert.Contains("Id_Depart_Radicacion AS Id", captured.Columns);
        Assert.Contains("Nombre_Departamento AS Valor", captured.Columns);
        Assert.Equal(1, captured.Filters["Pais_Radicacion_Id_Pais_Radicacion"]);
        Assert.Equal("Nombre_Departamento", captured.OrderByFields.Single().Column);
    }

    [Fact]
    public async Task ObtenerMunicipiosPorDepartamentoAsync_ConsultaMunicipioRadicacionPorDepartamento()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<TerceroCampoOpcionDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<TerceroCampoOpcionDto>
            {
                Success = true,
                Message = "YES",
                Data = [new TerceroCampoOpcionDto { Id = 9, Valor = "Medellin" }],
                TotalRecords = 1
            });

        var repository = new TercerosPlantillaUbicacionRepository(dapper.Object);

        var result = await repository.ObtenerMunicipiosPorDepartamentoAsync(5, "DA");

        Assert.True(result.Success);
        Assert.Single(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("municipio_radicacion", captured!.TableName);
        Assert.Contains("id_Municipio_Radicacion AS Id", captured.Columns);
        Assert.Contains("Nombre_Municipio AS Valor", captured.Columns);
        Assert.Equal(5, captured.Filters["Depart_Radicacion_Id_Depart_Radicacion"]);
        Assert.Equal("Nombre_Municipio", captured.OrderByFields.Single().Column);
    }

    [Fact]
    public async Task ExisteRelacionValidacionRadicacionAsync_ConsultaRelacionPorPlantillaYRegistro()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapper.Setup(x => x.GetAllAsync<object>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<object> { Success = true, Message = "YES", Data = [new object()], TotalRecords = 1 });

        var repository = new TercerosPlantillaValidacionRepository(dapper.Object);

        var result = await repository.ExisteRelacionValidacionRadicacionAsync(1, 10, "DA");

        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.NotNull(captured);
        Assert.Equal("ra_relacion_pla_validacion_pla_radicacion", captured!.TableName);
        Assert.Equal(1, captured.Filters["id_plantilla_validacion"]);
        Assert.Equal(10, captured.Filters["id_registro_plantilla_validacion"]);
        Assert.Equal(1, captured.Limit);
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
