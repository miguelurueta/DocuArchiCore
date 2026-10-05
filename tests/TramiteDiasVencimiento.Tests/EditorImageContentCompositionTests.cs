using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EditorImageContentCompositionTests
{
    [Fact]
    public void AddGestorDocumental_RegistersImageContentDependenciesExactlyOnce()
    {
        var services = new ServiceCollection();
        services.AddGestorDocumental(new ConfigurationBuilder().Build());

        var repository = Assert.Single(services, x => x.ServiceType == typeof(ISolicitaEditorImageContentRepository));
        var service = Assert.Single(services, x => x.ServiceType == typeof(IServiceSolicitaEditorImageContent));

        Assert.Equal(typeof(SolicitaEditorImageContentRepository), repository.ImplementationType);
        Assert.Equal(typeof(ServiceSolicitaEditorImageContent), service.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, repository.Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, service.Lifetime);
    }
}
