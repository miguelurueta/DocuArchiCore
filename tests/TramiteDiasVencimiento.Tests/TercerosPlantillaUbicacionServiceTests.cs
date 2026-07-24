using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion.Errors;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaUbicacionServiceTests
{
    [Fact]
    public async Task ObtenerMetadataFormularioAsync_CuandoUbicacionNoHabilitada_RetornaMetadataDeshabilitada()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        repository.Setup(x => x.ObtenerEstadoUbicacionAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = false });

        var service = CrearService(repository);

        var result = await service.ObtenerMetadataFormularioAsync(
            794,
            CamposUbicacion(),
            new Dictionary<string, object?>(),
            "DA",
            "req-347-disabled");

        Assert.True(result.success);
        Assert.False(result.data.Habilitada);
        Assert.Empty(result.data.Campos);
        repository.Verify(x => x.ObtenerPaisesAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerMetadataFormularioAsync_CuandoUbicacionHabilitada_RetornaCamposCascadaConSeleccionActual()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        repository.Setup(x => x.ObtenerEstadoUbicacionAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });
        repository.Setup(x => x.ObtenerPaisesAsync("DA"))
            .ReturnsAsync(new AppResponse<List<TerceroCampoOpcionDto>>
            {
                Success = true,
                Data = [new() { Id = 1, Valor = "Colombia" }]
            });
        repository.Setup(x => x.ObtenerDepartamentosPorPaisAsync(1, "DA"))
            .ReturnsAsync(new AppResponse<List<TerceroCampoOpcionDto>>
            {
                Success = true,
                Data = [new() { Id = 5, Valor = "Antioquia" }]
            });
        repository.Setup(x => x.ObtenerMunicipiosPorDepartamentoAsync(5, "DA"))
            .ReturnsAsync(new AppResponse<List<TerceroCampoOpcionDto>>
            {
                Success = true,
                Data = [new() { Id = 9, Valor = "Medellin" }]
            });

        var valores = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["Pais"] = "Colombia",
            ["Departemento"] = "Antioquia",
            ["Ciudad"] = "Medellin"
        };

        var service = CrearService(repository);

        var result = await service.ObtenerMetadataFormularioAsync(
            794,
            CamposUbicacion(),
            valores,
            "DA",
            "req-347-enabled");

        Assert.True(result.success);
        Assert.True(result.data.Habilitada);
        Assert.Equal(["Pais", "Departemento", "Ciudad"], result.data.CamposRequeridos);
        Assert.Equal(3, result.data.Campos.Count);
        Assert.Equal(1, result.data.Campos.Single(x => x.NombreCanonico == "pais").IdValorActual);
        Assert.Equal(5, result.data.Campos.Single(x => x.NombreCanonico == "departamento").IdValorActual);
        Assert.Equal("Departemento", result.data.Campos.Single(x => x.NombreCanonico == "departamento").NombreCampoLegacy);
        Assert.Equal("Departamento", result.data.Campos.Single(x => x.NombreCanonico == "departamento").Etiqueta);
        Assert.Equal(9, result.data.Campos.Single(x => x.NombreCanonico == "municipio").IdValorActual);
        Assert.Equal("idPais", result.data.Campos.Single(x => x.NombreCanonico == "departamento").Dependencia?.ParametroPadre);
        Assert.Equal("idDepartamento", result.data.Campos.Single(x => x.NombreCanonico == "municipio").Dependencia?.ParametroPadre);
    }

    [Fact]
    public async Task ObtenerPaisesAsync_CuandoGateDeshabilitado_RetornaDisabled()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        repository.Setup(x => x.ObtenerEstadoUbicacionAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = false });

        var service = CrearService(repository);

        var result = await service.ObtenerPaisesAsync(794, "DA", "req-347-gate");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.UbicacionDisabled, result.meta?.Status);
        repository.Verify(x => x.ObtenerPaisesAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerPaisesAsync_CuandoIdScriptInvalido_RetornaErrorFuncionalConRequestId()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        var service = CrearService(repository);

        var result = await service.ObtenerPaisesAsync(0, "DA", "req-348-invalid-id");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.UbicacionValidation, result.meta?.Status);
        Assert.Equal("req-348-invalid-id", result.meta?.RequestId);
        repository.Verify(x => x.ObtenerEstadoUbicacionAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerDepartamentosPorPaisAsync_CuandoIdPaisInvalido_RetornaErrorFuncional()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        var service = CrearService(repository);

        var result = await service.ObtenerDepartamentosPorPaisAsync(794, 0, "DA", "req-348-idpais");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.UbicacionValidation, result.meta?.Status);
        Assert.Equal("req-348-idpais", result.meta?.RequestId);
        repository.Verify(x => x.ObtenerDepartamentosPorPaisAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerMunicipiosPorDepartamentoAsync_CuandoIdDepartamentoInvalido_RetornaErrorFuncional()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        var service = CrearService(repository);

        var result = await service.ObtenerMunicipiosPorDepartamentoAsync(794, 0, "DA", "req-348-iddepartamento");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.UbicacionValidation, result.meta?.Status);
        Assert.Equal("req-348-iddepartamento", result.meta?.RequestId);
        repository.Verify(x => x.ObtenerMunicipiosPorDepartamentoAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerMetadataFormularioAsync_CuandoUbicacionHabilitadaSinCamposVisibles_RetornaErrorControlado()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        repository.Setup(x => x.ObtenerEstadoUbicacionAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });

        var service = CrearService(repository);

        var result = await service.ObtenerMetadataFormularioAsync(
            794,
            [new CAMPOS_PLANTILLA_VALIDACION_PQR { Nombre_Campo = "Pais", Visible_Campo = 0, Obligatorio_Campo = 1 }],
            new Dictionary<string, object?>(),
            "DA",
            "req-348-metadata");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.UbicacionCampoNoConfigurado, result.meta?.Status);
        Assert.Equal("req-348-metadata", result.meta?.RequestId);
        repository.Verify(x => x.ObtenerPaisesAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ObtenerMetadataFormularioAsync_CuandoValorHistoricoNoExiste_NoInventaId()
    {
        var repository = new Mock<ITercerosPlantillaUbicacionRepository>();
        repository.Setup(x => x.ObtenerEstadoUbicacionAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });
        repository.Setup(x => x.ObtenerPaisesAsync("DA"))
            .ReturnsAsync(new AppResponse<List<TerceroCampoOpcionDto>>
            {
                Success = true,
                Data = [new() { Id = 1, Valor = "Colombia" }]
            });

        var valores = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["Pais"] = "Atlantis"
        };

        var service = CrearService(repository);

        var result = await service.ObtenerMetadataFormularioAsync(
            794,
            CamposUbicacion(),
            valores,
            "DA",
            "req-348-historico");

        Assert.True(result.success);
        var pais = result.data.Campos.Single(x => x.NombreCanonico == "pais");
        Assert.Equal("Atlantis", pais.ValorActual);
        Assert.Null(pais.IdValorActual);
        Assert.DoesNotContain(pais.Opciones, x => x.Seleccionado);
    }

    private static TercerosPlantillaUbicacionService CrearService(Mock<ITercerosPlantillaUbicacionRepository> repository)
    {
        return new TercerosPlantillaUbicacionService(
            repository.Object,
            NullLogger<TercerosPlantillaUbicacionService>.Instance);
    }

    private static List<CAMPOS_PLANTILLA_VALIDACION_PQR> CamposUbicacion()
    {
        return
        [
            new() { Nombre_Campo = "Pais", Visible_Campo = 1, Obligatorio_Campo = 1, Orden_Campos = 1 },
            new() { Nombre_Campo = "Departemento", Aleas_Campo_pqr = "Departamento", Visible_Campo = 1, Obligatorio_Campo = 1, Orden_Campos = 2 },
            new() { Nombre_Campo = "Ciudad", Visible_Campo = 1, Obligatorio_Campo = 1, Orden_Campos = 3 }
        ];
    }
}
