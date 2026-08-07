using System.Text.Json;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionPendienteEstadoActivoContractTests
{
    [Fact]
    public void EstadoActivo_ContratoJsonExponeRutasEfectivaYConfiguradaPorSeparado()
    {
        var response = new AppResponses<RadicacionPendienteEstadoActivoDto>
        {
            success = true,
            message = "OK",
            errors = [],
            data = new RadicacionPendienteEstadoActivoDto
            {
                ContextoDocumental = new RadicacionPendienteContextoDocumentalDto
                {
                    IdRutaWorkflow = 34,
                    IdRutaWorkflowConfigurada = 12
                }
            }
        };

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        var contexto = document.RootElement
            .GetProperty("data")
            .GetProperty("contextoDocumental");

        Assert.Equal(34, contexto.GetProperty("idRutaWorkflow").GetInt32());
        Assert.Equal(12, contexto.GetProperty("idRutaWorkflowConfigurada").GetInt32());
    }
}
