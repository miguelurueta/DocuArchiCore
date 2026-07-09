using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RotuloRadicacionRepositoryTests
{
    [Fact]
    public async Task SolicitaDatosRotulo_ConfiguraConsultasParametrizadas()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? registroOptions = null;
        QueryOptions? plantillaOptions = null;
        QueryOptions? dinamicaOptions = null;
        QueryOptions? empresaOptions = null;

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionRegistroRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => registroOptions = q)
            .ReturnsAsync(new QueryResult<RotuloRadicacionRegistroRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new RotuloRadicacionRegistroRow
                    {
                        IdEstadoRadicado = 99,
                        IdRadicado = 915,
                        ConsecutivoRadicado = "2200466700018",
                        IdUsuarioRadicador = 55,
                        IdPlantilla = 67,
                        NombrePlantillaRadicado = "RAD_GESTION"
                    }
                ]
            });

        dapper
            .Setup(d => d.GetAllAsync<PlantillaImpresionRadicacion>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => plantillaOptions = q)
            .ReturnsAsync(new QueryResult<PlantillaImpresionRadicacion>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new PlantillaImpresionRadicacion
                    {
                        SystemPlantillaRadicadoIdPlantilla = 67,
                        CampoPlantilla = "ASUNTO",
                        OrdenCampo = 1,
                        EstadoCampo = 1
                    },
                    new PlantillaImpresionRadicacion
                    {
                        SystemPlantillaRadicadoIdPlantilla = 67,
                        CampoPlantilla = "NOMBRE_EMPRESA",
                        OrdenCampo = 2,
                        EstadoCampo = 1
                    }
                ]
            });

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionEmpresaRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => empresaOptions = q)
            .ReturnsAsync(new QueryResult<RotuloRadicacionEmpresaRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new RotuloRadicacionEmpresaRow
                    {
                        NombreEmpresa = "Empresa Demo"
                    }
                ]
            });

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionDynamicValueRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => dinamicaOptions = q)
            .ReturnsAsync(new QueryResult<RotuloRadicacionDynamicValueRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new RotuloRadicacionDynamicValueRow
                    {
                        Campo00 = "Prueba"
                    }
                ]
            });

        var repository = new RotuloRadicacionRepository(dapper.Object);

        var result = await repository.SolicitaDatosRotulo(99, 55, "DA");

        Assert.True(result.success);
        Assert.Equal("Prueba", result.data.Campos[0].Valor);
        Assert.Equal("Empresa Demo", result.data.Campos[1].Valor);
        Assert.NotNull(registroOptions);
        Assert.Equal("ra_rad_estados_modulo_radicacion", registroOptions!.TableName);
        Assert.Equal(99L, registroOptions.RawParameters["idEstadoRadicado"]);
        Assert.Equal(55, registroOptions.RawParameters["idUsuarioRadicador"]);
        Assert.NotNull(plantillaOptions);
        Assert.Equal("plantilla_impresion_radicacion", plantillaOptions!.TableName);
        Assert.Equal(67, plantillaOptions.Filters["System_Plantilla_Radicado_id_Plantilla"]);
        Assert.NotNull(empresaOptions);
        Assert.Equal("Empresa_Radicacion_correspondencia", empresaOptions!.TableName);
        Assert.Contains("Nombre_Empresa AS NombreEmpresa", empresaOptions.RawSelect);
        Assert.NotNull(dinamicaOptions);
        Assert.Equal("RAD_GESTION", dinamicaOptions!.TableName);
        Assert.Equal("2200466700018", dinamicaOptions.Filters["Consecutivo_Rad"]);
        Assert.Contains("ASUNTO AS Campo00", dinamicaOptions.RawSelect);
        Assert.DoesNotContain("NOMBRE_EMPRESA", dinamicaOptions.RawSelect);
    }

    [Fact]
    public async Task SolicitaDatosRotulo_CuandoNombrePlantillaInvalido_NoConsultaTablaDinamica()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionRegistroRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RotuloRadicacionRegistroRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new RotuloRadicacionRegistroRow
                    {
                        IdEstadoRadicado = 99,
                        ConsecutivoRadicado = "2200466700018",
                        IdUsuarioRadicador = 55,
                        IdPlantilla = 67,
                        NombrePlantillaRadicado = "RAD GESTION"
                    }
                ]
            });

        var repository = new RotuloRadicacionRepository(dapper.Object);

        var result = await repository.SolicitaDatosRotulo(99, 55, "DA");

        Assert.False(result.success);
        dapper.Verify(
            d => d.GetAllAsync<RotuloRadicacionDynamicValueRow>(It.IsAny<QueryOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaDatosRotuloPorConsecutivo_CuandoNoExisteEstado_UsaRegistroGeneral()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? estadoOptions = null;
        QueryOptions? registroGeneralOptions = null;
        QueryOptions? plantillaIdOptions = null;

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionRegistroRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => estadoOptions = q)
            .ReturnsAsync(new QueryResult<RotuloRadicacionRegistroRow>
            {
                Success = true,
                Message = "YES",
                Data = []
            });

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionRegistroGeneralRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => registroGeneralOptions = q)
            .ReturnsAsync(new QueryResult<RotuloRadicacionRegistroGeneralRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new RotuloRadicacionRegistroGeneralRow
                    {
                        ConsecutivoRadicado = "2600466700021",
                        CodigoBarras = "2600466700021",
                        NombrePlantillaRadicado = "RAD_GESTION"
                    }
                ]
            });

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionPlantillaIdRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => plantillaIdOptions = q)
            .ReturnsAsync(new QueryResult<RotuloRadicacionPlantillaIdRow>
            {
                Success = true,
                Message = "YES",
                Data = [new RotuloRadicacionPlantillaIdRow { IdPlantilla = 67 }]
            });

        dapper
            .Setup(d => d.GetAllAsync<PlantillaImpresionRadicacion>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<PlantillaImpresionRadicacion>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new PlantillaImpresionRadicacion
                    {
                        SystemPlantillaRadicadoIdPlantilla = 67,
                        CampoPlantilla = "ASUNTO",
                        OrdenCampo = 1,
                        EstadoCampo = 1
                    }
                ]
            });

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionEmpresaRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RotuloRadicacionEmpresaRow>
            {
                Success = true,
                Message = "YES",
                Data = [new RotuloRadicacionEmpresaRow { NombreEmpresa = "Empresa Demo" }]
            });

        dapper
            .Setup(d => d.GetAllAsync<RotuloRadicacionDynamicValueRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RotuloRadicacionDynamicValueRow>
            {
                Success = true,
                Message = "YES",
                Data = [new RotuloRadicacionDynamicValueRow { Campo00 = "Rotulo desde registro general" }]
            });

        var repository = new RotuloRadicacionRepository(dapper.Object);

        var result = await repository.SolicitaDatosRotuloPorConsecutivo("2600466700021", 55, "DA");

        Assert.True(result.success);
        Assert.Equal(0, result.data.IdEstadoRadicado);
        Assert.Equal(67, result.data.IdPlantilla);
        Assert.Equal("2600466700021", result.data.ConsecutivoRadicado);
        Assert.Equal("Rotulo desde registro general", Assert.Single(result.data.Campos).Valor);
        Assert.NotNull(estadoOptions);
        Assert.Equal("ra_rad_estados_modulo_radicacion", estadoOptions!.TableName);
        Assert.NotNull(registroGeneralOptions);
        Assert.Equal("ra_registro_general_radicacion", registroGeneralOptions!.TableName);
        Assert.Equal("2600466700021", registroGeneralOptions.Filters["Consecutivo_Rad"]);
        Assert.NotNull(plantillaIdOptions);
        Assert.Equal("system_plantilla_radicado", plantillaIdOptions!.TableName);
        Assert.Equal("RAD_GESTION", plantillaIdOptions.Filters["Nombre_Plantilla_Radicado"]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("RAD GESTION")]
    [InlineData("RAD-GESTION")]
    [InlineData("RAD;DROP")]
    public void RadicacionDynamicIdentifierValidator_RechazaIdentificadoresInvalidos(string identifier)
    {
        Assert.Throws<InvalidOperationException>(() =>
            RadicacionDynamicIdentifierValidator.Resolve(identifier, "NombrePlantillaRadicado"));
    }
}
