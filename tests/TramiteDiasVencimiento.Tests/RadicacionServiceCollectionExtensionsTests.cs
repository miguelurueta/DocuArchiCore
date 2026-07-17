using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Services.Service.Radicacion.Tramite.Configuracion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionServiceCollectionExtensionsTests
{
    [Fact]
    public void AddRadicacionCore_RegistraPoliticaCamposFijosConConfiguracion()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Radicacion:CamposFijos:Asunto:Alias"] = "Asunto",
                ["Radicacion:CamposFijos:Asunto:MaxLength"] = "70",
                ["Radicacion:CamposFijos:Asunto:Equivalentes:0"] = "ASUNTO"
            })
            .Build();

        var services = new ServiceCollection();

        services.AddRadicacionCore(configuration);

        using var provider = services.BuildServiceProvider();
        var policy = provider.GetRequiredService<IRadicacionCampoFijoPolicyService>();

        Assert.Equal(70, policy.ResolverMaxLengthFuncional("ASUNTO"));
    }
}
