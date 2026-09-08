using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaValidacionDependencyInjectionTests
{
    [Fact]
    public void AddTercerosPlantillaValidacion_RegistraServiceYRepository()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddTercerosPlantillaValidacion(configuration);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(ITercerosPlantillaValidacionService) &&
            x.ImplementationType == typeof(TercerosPlantillaValidacionService) &&
            x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(ITercerosPlantillaValidacionPermissionService) &&
            x.ImplementationType == typeof(TercerosPlantillaValidacionPermissionService) &&
            x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(ITercerosPlantillaValidacionRepository) &&
            x.ImplementationType == typeof(TercerosPlantillaValidacionRepository) &&
            x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(ITercerosPlantillaUbicacionRepository) &&
            x.ImplementationType == typeof(TercerosPlantillaUbicacionRepository) &&
            x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(ITercerosPlantillaUbicacionService) &&
            x.ImplementationType == typeof(TercerosPlantillaUbicacionService) &&
            x.Lifetime == ServiceLifetime.Scoped);
    }
}
