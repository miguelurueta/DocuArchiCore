using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminarDependencyInjectionTests
{
    [Fact]
    public void AddWorkflowTerminar_RegistraContratosModulares()
    {
        var services = new ServiceCollection();
        services.AddWorkflowTerminar(new ConfigurationBuilder().Build());
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ITransitionConnectorRepository)
            && descriptor.ImplementationType == typeof(TransitionConnectorRepository)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ITransitionConnectorResolver)
            && descriptor.ImplementationType == typeof(TransitionConnectorResolver)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ITransitionRuleValidator)
            && descriptor.ImplementationType == typeof(TransitionRuleValidator)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
    }
}
