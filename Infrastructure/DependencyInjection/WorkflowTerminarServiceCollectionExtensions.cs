using Microsoft.Extensions.DependencyInjection.Extensions;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;

namespace DocuArchiCore.Infrastructure.DependencyInjection;

public static class WorkflowTerminarServiceCollectionExtensions
{
    public static IServiceCollection AddWorkflowTerminar(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddScoped<ICurrentUserService, CurrentUserService>();
        services.TryAddScoped<IWorkflowDatabaseDialect, MySqlWorkflowDatabaseDialect>();
        services.TryAddScoped<IWorkflowPreviewIdentityRepository, WorkflowPreviewIdentityRepository>();
        services.TryAddScoped<IWorkflowTaskPreviewRepository, WorkflowTaskPreviewRepository>();
        services.TryAddScoped<IWorkflowConnectorPreviewRepository, WorkflowConnectorPreviewRepository>();
        services.TryAddScoped<IWorkflowPreviewAuthorizationService, WorkflowPreviewAuthorizationService>();
        services.TryAddScoped<IConsultarTransicionesDisponiblesService, ConsultarTransicionesDisponiblesService>();
        return services;
    }
}
