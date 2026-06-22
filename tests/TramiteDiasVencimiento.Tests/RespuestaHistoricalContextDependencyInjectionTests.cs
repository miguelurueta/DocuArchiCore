using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalContextDependencyInjectionTests
{
    [Fact]
    public void AddRespuestaHistoricalContext_RegistraServiceYRepository()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddRespuestaHistoricalContext(configuration);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextService)
            && x.ImplementationType == typeof(RespuestaHistoricalContextService)
            && x.Lifetime == ServiceLifetime.Scoped);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IRespuestaHistoricalContextReadRepository)
            && x.ImplementationType == typeof(RespuestaHistoricalContextReadRepository)
            && x.Lifetime == ServiceLifetime.Scoped);
    }
}
