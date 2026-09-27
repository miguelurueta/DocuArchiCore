using System.Text.Json;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionPendienteEstadoActivoContractTests
{
    [Fact]
    public void EstadoActivo_ContratoJsonExponeRutaEfectivaRaizYMantieneAliasLegado()
    {
        var response = new AppResponses<RadicacionPendienteEstadoActivoDto>
        {
            success = true,
            message = "OK",
            errors = [],
            data = new RadicacionPendienteEstadoActivoDto
            {
                IdTareaWorkflow = 789,
                IdRutaWorkflow = 34,
                ContextoDocumental = new RadicacionPendienteContextoDocumentalDto
                {
                    IdTipoTramite = 1,
                    TipoPlantillaTramite = "RADICACION ENTRANTE",
                    IdRutaWorkflow = 34,
                    IdRutaWorkflowConfigurada = 12
                }
            }
        };

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = null
        }));
        var data = document.RootElement.GetProperty("data");
        var contexto = data.GetProperty("ContextoDocumental");

        Assert.Equal(789, data.GetProperty("IdTareaWorkflow").GetInt64());
        Assert.Equal(34, data.GetProperty("IdRutaWorkflow").GetInt32());
        Assert.Equal(1, contexto.GetProperty("IdTipoTramite").GetInt64());
        Assert.Equal("RADICACION ENTRANTE", contexto.GetProperty("TipoPlantillaTramite").GetString());
        // Alias publicado durante la transición compatible; no es destino de nuevos consumidores.
        Assert.Equal(34, contexto.GetProperty("IdRutaWorkflow").GetInt32());
        Assert.Equal(12, contexto.GetProperty("IdRutaWorkflowConfigurada").GetInt32());
    }
}
