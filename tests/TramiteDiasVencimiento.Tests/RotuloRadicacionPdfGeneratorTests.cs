using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RotuloRadicacionPdfGeneratorTests
{
    [Fact]
    public void Generate_CuandoDatosValidos_RetornaBytesPdf()
    {
        var generator = new RotuloRadicacionPdfGenerator();
        var data = new RotuloRadicacionData
        {
            IdEstadoRadicado = 10,
            IdPlantilla = 67,
            ConsecutivoRadicado = "2200466700018",
            NombrePlantillaRadicado = "RAD_GESTION",
            CodigoBarras = "12345",
            Campos =
            [
                new RotuloRadicacionCampo
                {
                    CampoPlantilla = "ASUNTO",
                    Valor = "Prueba rotulo",
                    OrdenCampo = 1
                }
            ]
        };

        var bytes = generator.Generate(data);

        Assert.True(bytes.Length > 4);
        Assert.Equal((byte)'%', bytes[0]);
        Assert.Equal((byte)'P', bytes[1]);
        Assert.Equal((byte)'D', bytes[2]);
        Assert.Equal((byte)'F', bytes[3]);
    }
}
