using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class GestorDocumentalDependencyInjectionTests
{
    [Fact]
    public void AddGestorDocumental_RegistraGrafoDeGuardadoDeImagen()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddGestorDocumental(configuration);

        AssertScoped<IGuardaEditorImageRepository, GuardaEditorImageRepository>(services);
        AssertScoped<IServiceGuardaEditorImage, ServiceGuardaEditorImage>(services);
    }

    private static void AssertScoped<TService, TImplementation>(IServiceCollection services)
    {
        var descriptor = Assert.Single(
            services,
            item => item.ServiceType == typeof(TService));

        Assert.Equal(typeof(TImplementation), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }
}
