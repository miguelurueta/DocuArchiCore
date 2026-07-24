using System.Reflection;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.PlantillaRadicado;
using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.DTOs.DTOs.Utilidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaUbicacionContractTests
{
    [Fact]
    public void Controller_ExponeAtributosYContratosSwaggerDeUbicacion()
    {
        var controller = typeof(TercerosPlantillaValidacionController);

        Assert.NotNull(controller.GetCustomAttribute<ApiControllerAttribute>());
        Assert.NotNull(controller.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("api/PlantillaRadicado/terceros", controller.GetCustomAttribute<RouteAttribute>()?.Template);

        AssertEndpoint(
            nameof(TercerosPlantillaValidacionController.ObtenerPaisesUbicacion),
            "ubicacion/paises",
            typeof(AppResponses<List<TerceroCampoOpcionDto>>));
        AssertEndpoint(
            nameof(TercerosPlantillaValidacionController.ObtenerDepartamentosUbicacion),
            "ubicacion/departamentos",
            typeof(AppResponses<List<TerceroCampoOpcionDto>>));
        AssertEndpoint(
            nameof(TercerosPlantillaValidacionController.ObtenerMunicipiosUbicacion),
            "ubicacion/municipios",
            typeof(AppResponses<List<TerceroCampoOpcionDto>>));
    }

    [Fact]
    public void FormularioResponse_MantieneContratoUbicacionModernoYCompatibilidadLegacy()
    {
        var response = new AppResponses<TerceroFormularioResponseDto>
        {
            success = true,
            message = "OK",
            data = new TerceroFormularioResponseDto
            {
                IdScript = 798,
                NombrePlantillaValidacion = "destinatario_externo",
                CampoPrimaryKey = "id_Dest_Ext",
                Ubicacion = new TerceroUbicacionMetadataDto
                {
                    Habilitada = true,
                    CamposRequeridos = ["Pais", "Departemento", "Ciudad"],
                    Campos =
                    [
                        new TerceroCampoSeleccionDto
                        {
                            NombreCampoLegacy = "Departemento",
                            NombreCanonico = "departamento",
                            Etiqueta = "Departamento",
                            Control = "select",
                            ValorActual = "Antioquia",
                            IdValorActual = 1191,
                            Dependencia = new TerceroCampoDependenciaDto
                            {
                                CampoPadreCanonico = "pais",
                                EndpointOpciones = "/api/PlantillaRadicado/terceros/ubicacion/departamentos",
                                ParametroPadre = "idPais"
                            },
                            Opciones = [new TerceroCampoOpcionDto { Id = 1191, Valor = "Antioquia", Seleccionado = true }]
                        }
                    ]
                }
            },
            meta = new AppMeta { Status = "OK", RequestId = "req-scrum-348" },
            errors = Array.Empty<object>()
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        Assert.Contains("\"ubicacion\":", json);
        Assert.Contains("\"nombreCampoLegacy\":\"Departemento\"", json);
        Assert.Contains("\"nombreCanonico\":\"departamento\"", json);
        Assert.Contains("\"etiqueta\":\"Departamento\"", json);
        Assert.Contains("\"control\":\"select\"", json);
        Assert.Contains("\"endpointOpciones\":\"/api/PlantillaRadicado/terceros/ubicacion/departamentos\"", json);
        Assert.DoesNotContain("Class_config_general_service_drowlist", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ilist_row_drowlist", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("drow_name_controls_destino", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("campo_tip", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DtosDeUbicacion_UsanNombresModernos()
    {
        var dtoTypes = new[]
        {
            typeof(TerceroUbicacionMetadataDto),
            typeof(TerceroCampoSeleccionDto),
            typeof(TerceroCampoOpcionDto),
            typeof(TerceroCampoDependenciaDto)
        };

        foreach (var type in dtoTypes)
        {
            Assert.DoesNotContain("drow", type.Name, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Departemento", type.Name, StringComparison.OrdinalIgnoreCase);

            foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                Assert.DoesNotContain("drow", property.Name, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("campo_tip", property.Name, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    private static void AssertEndpoint(string methodName, string route, Type responseType)
    {
        var method = typeof(TercerosPlantillaValidacionController).GetMethod(methodName);

        Assert.NotNull(method);
        Assert.Equal(route, method!.GetCustomAttribute<HttpGetAttribute>()?.Template);

        var responseTypes = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        Assert.Contains(responseTypes, x => x.Type == responseType && x.StatusCode == StatusCodes.Status200OK);
        Assert.Contains(responseTypes, x => x.Type == responseType && x.StatusCode == StatusCodes.Status400BadRequest);
        Assert.Contains(responseTypes, x => x.Type == responseType && x.StatusCode == StatusCodes.Status500InternalServerError);
    }
}
