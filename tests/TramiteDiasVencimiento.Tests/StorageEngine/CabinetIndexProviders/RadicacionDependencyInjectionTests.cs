using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.CabinetIndexProviders
{
    public sealed class RadicacionDependencyInjectionTests
    {
        [Fact]
        public void AddStorageEngine_ShouldRegisterRadicacionSourceServicesAndRepositories()
        {
            var services = new ServiceCollection();
            var configuration = new ConfigurationBuilder().Build();

            services.AddStorageEngine(configuration);

            Assert.Contains(services, descriptor =>
                descriptor.ServiceType == typeof(IRadicacionCabinetIndexSourceService)
                && descriptor.ImplementationType == typeof(RadicacionCabinetIndexSourceService)
                && descriptor.Lifetime == ServiceLifetime.Scoped);

            Assert.Contains(services, descriptor =>
                descriptor.ServiceType == typeof(IRadicacionExpedienteValueRepository)
                && descriptor.ImplementationType == typeof(RadicacionExpedienteValueRepository)
                && descriptor.Lifetime == ServiceLifetime.Scoped);

            Assert.Contains(services, descriptor =>
                descriptor.ServiceType == typeof(IRadicacionDocumentoOrigenIndexRepository)
                && descriptor.ImplementationType == typeof(RadicacionDocumentoOrigenIndexRepository)
                && descriptor.Lifetime == ServiceLifetime.Scoped);

            Assert.Contains(services, descriptor =>
                descriptor.ServiceType == typeof(IRadicacionLegacySourceRepository)
                && descriptor.ImplementationType == typeof(RadicacionLegacySourceRepository)
                && descriptor.Lifetime == ServiceLifetime.Scoped);

            Assert.Contains(services, descriptor =>
                descriptor.ServiceType == typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.IStorageCabinetIndexProvider)
                && descriptor.ImplementationType == typeof(RadicacionCabinetIndexProvider)
                && descriptor.Lifetime == ServiceLifetime.Scoped);
        }
    }
}
