using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Services.Service.Workflow.RutaTrabajo;
using MiApp.Services.Service.Radicacion.Tramite.Configuracion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionServiceCollectionExtensionsTests
{
    [Fact]
    public void AddRadicacionPendientes_RegistraResolucionNeutralDeRutaWorkflow()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddRadicacionPendientes(configuration);

        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowRouteLookupRepository)
            && descriptor.ImplementationType == typeof(WorkflowRouteLookupRepository)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowRouteLookupService)
            && descriptor.ImplementationType == typeof(WorkflowRouteLookupService)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
    }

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
