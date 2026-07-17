using Microsoft.Extensions.Options;
using MiApp.Services.Service.Radicacion.Tramite.Configuracion;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionCampoFijoPolicyServiceTests
{
    [Theory]
    [InlineData("ASUNTO", "Asunto")]
    [InlineData("asunto", "Asunto")]
    [InlineData("ANEXOS_COR", "Anexos_Cor")]
    [InlineData("Anexos_Cor", "Anexos_Cor")]
    public void Canonicalizar_CuandoCampoTieneEquivalente_RetornaNombreCanonico(
        string nombreCampo,
        string esperado)
    {
        var service = new RadicacionCampoFijoPolicyService();

        var result = service.Canonicalizar(nombreCampo);

        Assert.Equal(esperado, result);
    }

    [Fact]
    public void ResolverMaxLengthFuncional_CuandoNoHayConfiguracion_UsaDefaults()
    {
        var service = new RadicacionCampoFijoPolicyService();

        Assert.Equal(60, service.ResolverMaxLengthFuncional("ASUNTO"));
        Assert.Equal(60, service.ResolverMaxLengthFuncional("ANEXOS_COR"));
    }

    [Fact]
    public void ResolverMaxLengthFuncional_CuandoHayConfiguracionValida_UsaConfiguracion()
    {
        var service = new RadicacionCampoFijoPolicyService(
            new StaticOptionsMonitor<RadicacionCamposFijosOptions>(
                new RadicacionCamposFijosOptions
                {
                    ["Asunto"] = new()
                    {
                        Alias = "Asunto configurable",
                        MaxLength = 90,
                        Equivalentes = ["ASUNTO"]
                    }
                }));

        Assert.Equal(90, service.ResolverMaxLengthFuncional("ASUNTO"));
        Assert.Equal("Asunto configurable", service.ResolverAlias("Asunto"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ResolverMaxLengthFuncional_CuandoConfiguracionEsInvalida_UsaDefault(int maxLength)
    {
        var service = new RadicacionCampoFijoPolicyService(
            new StaticOptionsMonitor<RadicacionCamposFijosOptions>(
                new RadicacionCamposFijosOptions
                {
                    ["Anexos_Cor"] = new()
                    {
                        Alias = "Anexos",
                        MaxLength = maxLength,
                        Equivalentes = ["ANEXOS_COR"]
                    }
                }));

        Assert.Equal(60, service.ResolverMaxLengthFuncional("ANEXOS_COR"));
    }

    [Fact]
    public void ResolverMaxLengthFuncional_CuandoCampoNoEstaGobernado_RetornaNull()
    {
        var service = new RadicacionCampoFijoPolicyService();

        Assert.Null(service.ResolverMaxLengthFuncional("CampoDinamico"));
    }

    private sealed class StaticOptionsMonitor<T>(T value) : IOptionsMonitor<T>
    {
        public T CurrentValue { get; } = value;

        public T Get(string? name)
        {
            return CurrentValue;
        }

        public IDisposable? OnChange(Action<T, string?> listener)
        {
            return null;
        }
    }
}
