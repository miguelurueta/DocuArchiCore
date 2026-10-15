using AutoMapper;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MiApp.Services.Service.Workflow.Terminar;
using Microsoft.Extensions.Hosting;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminarDependencyInjectionTests
{
    [Fact]
    public async Task AddWorkflowTerminar_WhenEmailRolloutIsDisabled_ResolvesNoOpDispatcher()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DbEngine"] = "mysql",
                ["EmailDispatch:EnableDispatchService"] = "false",
                ["WorkflowTermination:ManagedDestinationPreviewToken:TimeToLive"] = "00:05:00",
                ["WorkflowTermination:ManagedDestinationPreviewToken:SharedKeyRingConfirmed"] = "true"
            })
            .Build();

        services.AddLogging();
        services.AddScoped<IMapper>(_ => new Mock<IMapper>().Object);
        services.AddSingleton<IConfiguration>(configuration);
        services.AddScoped<IDbConnectionFactory>(_ => new Mock<IDbConnectionFactory>().Object);
        services.AddScoped<IDapperCrudEngine>(_ => new Mock<IDapperCrudEngine>().Object);
        services.AddScoped<IDapperCrudTransactionalEngine>(_ => new Mock<IDapperCrudTransactionalEngine>().Object);
        services.AddScoped<ICurrentUserService>(_ => new Mock<ICurrentUserService>().Object);
        services.AddWorkflowTerminar(configuration);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IWorkflowTaskNotificationDispatcher>();

        var result = await dispatcher.DispatchAsync(
            new MiApp.Models.Models.Workflow.Terminar.TrustedWorkflowTaskNotificationReference(100, 205, true),
            "WF",
            10,
            CancellationToken.None);

        Assert.IsType<DisabledWorkflowTaskNotificationDispatcher>(dispatcher);
        Assert.Equal(
            MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationStatus.NotRequested,
            result.Status);
        Assert.Null(result.WarningCode);
        Assert.DoesNotContain(services, descriptor =>
            descriptor.ServiceType == typeof(IServiceDespachoCorreo));
        Assert.DoesNotContain(services, descriptor =>
            descriptor.ServiceType == typeof(IHostedService)
            && descriptor.ImplementationType?.Namespace?.Contains(
                ".Workflow.",
                StringComparison.Ordinal) == true);
    }

    [Fact]
    public void AddWorkflowTerminar_RegistraContratosModulares()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DbEngine"] = "mysql",
                ["EmailDispatch:EnableDispatchService"] = "true",
                ["WorkflowTermination:ManagedDestinationPreviewToken:TimeToLive"] = "00:05:00",
                ["WorkflowTermination:ManagedDestinationPreviewToken:SharedKeyRingConfirmed"] = "true"
            })
            .Build();
        services.AddLogging();
        services.AddScoped<IMapper>(_ => new Mock<IMapper>().Object);
        services.AddSingleton<IConfiguration>(configuration);
        services.AddScoped<IDbConnectionFactory>(_ => new Mock<IDbConnectionFactory>().Object);
        services.AddScoped<IDapperCrudEngine>(_ => new Mock<IDapperCrudEngine>().Object);
        services.AddScoped<IDapperCrudTransactionalEngine>(_ => new Mock<IDapperCrudTransactionalEngine>().Object);
        services.AddScoped<ICurrentUserService>(_ => new Mock<ICurrentUserService>().Object);
        services.AddScoped<IServicioColaCorreo>(_ => new Mock<IServicioColaCorreo>().Object);
        services.AddEmailDispatchEngine(configuration);
        services.AddWorkflowTerminar(configuration);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ITransitionConnectorRepository)
            && descriptor.ImplementationType == typeof(TransitionConnectorRepository)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ITransitionConnectorResolver)
            && descriptor.ImplementationType == typeof(TransitionConnectorResolver)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ITransitionRuleValidator)
            && descriptor.ImplementationType == typeof(TransitionRuleValidator)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowActivityMetadataRepository)
            && descriptor.ImplementationType == typeof(WorkflowActivityMetadataRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowActivityDestinationPolicyResolver)
            && descriptor.ImplementationType == typeof(WorkflowActivityDestinationPolicyResolver));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowDocumentRequirementEvaluator)
            && descriptor.ImplementationType == typeof(WorkflowDocumentRequirementEvaluator));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowRadicacionPreparationRepository)
            && descriptor.ImplementationType == typeof(WorkflowRadicacionPreparationRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowSuccessorDestinationRepository)
            && descriptor.ImplementationType == typeof(WorkflowSuccessorDestinationRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowSuccessorDestinationResolver)
            && descriptor.ImplementationType == typeof(WorkflowSuccessorDestinationResolver));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowTerminationPreparationTaskRepository)
            && descriptor.ImplementationType == typeof(WorkflowTerminationPreparationTaskRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowTerminationPreparationResolver)
            && descriptor.ImplementationType == typeof(WorkflowTerminationPreparationResolver));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowAtomicTopologyGate)
            && descriptor.ImplementationType == typeof(WorkflowAtomicTopologyGate));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowDatabaseDialect)
            && descriptor.ImplementationType == typeof(MySqlWorkflowDatabaseDialect));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowPreviewIdentityRepository)
            && descriptor.ImplementationType == typeof(WorkflowPreviewIdentityRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowTaskPreviewRepository)
            && descriptor.ImplementationType == typeof(WorkflowTaskPreviewRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowConnectorPreviewRepository)
            && descriptor.ImplementationType == typeof(WorkflowConnectorPreviewRepository));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowPreviewAuthorizationService)
            && descriptor.ImplementationType == typeof(WorkflowPreviewAuthorizationService));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IConsultarTransicionesDisponiblesService)
            && descriptor.ImplementationType == typeof(ConsultarTransicionesDisponiblesService));
        Assert.Single(services, descriptor => descriptor.ServiceType == typeof(ICurrentUserService));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowTransitionUnitOfWork)
            && descriptor.ImplementationType == typeof(MySqlWorkflowTransitionUnitOfWork));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ICompleteWorkflowTaskService)
            && descriptor.ImplementationType == typeof(CompleteWorkflowTaskService));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowEventCatalogRepository)
            && descriptor.ImplementationType == typeof(DisabledWorkflowEventCatalogRepository)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowOutboxRepository)
            && descriptor.ImplementationType == typeof(DisabledWorkflowOutboxRepository)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowEventCatalog)
            && descriptor.ImplementationType == typeof(WorkflowEventCatalog));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowBeforeTransitionPipeline)
            && descriptor.ImplementationType == typeof(WorkflowBeforeTransitionPipeline));
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IWorkflowOutboxDispatcher)
            && descriptor.ImplementationType == typeof(WorkflowOutboxDispatcher));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowTaskNotificationDispatcher)
            && descriptor.ImplementationType == typeof(WorkflowTaskNotificationDispatcher)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowTaskNotificationContextRepository)
            && descriptor.ImplementationType == typeof(WorkflowTaskNotificationContextRepository));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowTaskNotificationRecipientRepository)
            && descriptor.ImplementationType == typeof(WorkflowTaskNotificationRecipientRepository));
        Assert.DoesNotContain(services, descriptor =>
            descriptor.ServiceType == typeof(IHostedService)
            && descriptor.ImplementationType?.Namespace?.Contains(
                ".Workflow.",
                StringComparison.Ordinal) == true);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();

        Assert.IsType<CompleteWorkflowTaskService>(scope.ServiceProvider.GetRequiredService<ICompleteWorkflowTaskService>());
        Assert.IsType<WorkflowAtomicTopologyGate>(scope.ServiceProvider.GetRequiredService<IWorkflowAtomicTopologyGate>());
        Assert.IsType<MySqlWorkflowTransitionUnitOfWork>(scope.ServiceProvider.GetRequiredService<IWorkflowTransitionUnitOfWork>());
        Assert.IsType<DapperCrudWorkflowIdempotencyStore>(scope.ServiceProvider.GetRequiredService<IWorkflowIdempotencyStore>());
        Assert.IsType<DapperCrudWorkflowTaskTransitionStore>(scope.ServiceProvider.GetRequiredService<IWorkflowTaskTransitionStore>());
        Assert.IsType<DapperCrudWorkflowSuccessorTaskStore>(scope.ServiceProvider.GetRequiredService<IWorkflowSuccessorTaskStore>());
        Assert.Same(
            scope.ServiceProvider.GetRequiredService<IWorkflowSuccessorTaskStore>(),
            scope.ServiceProvider.GetRequiredService<IWorkflowStateStore>());
        Assert.Same(
            scope.ServiceProvider.GetRequiredService<IWorkflowSuccessorTaskRepository>(),
            scope.ServiceProvider.GetRequiredService<IWorkflowStateRepository>());
        Assert.IsType<DapperCrudWorkflowRadicacionTransitionStore>(scope.ServiceProvider.GetRequiredService<IWorkflowRadicacionTransitionStore>());
        Assert.IsType<DapperCrudWorkflowTerminationAuditStore>(scope.ServiceProvider.GetRequiredService<IWorkflowTerminationAuditStore>());
        Assert.IsType<WorkflowDocumentRequirementEvaluator>(scope.ServiceProvider.GetRequiredService<IWorkflowDocumentRequirementEvaluator>());
        Assert.IsType<WorkflowRadicacionPreparationRepository>(scope.ServiceProvider.GetRequiredService<IWorkflowRadicacionPreparationRepository>());
        Assert.IsType<WorkflowTerminationPreparationResolver>(scope.ServiceProvider.GetRequiredService<IWorkflowTerminationPreparationResolver>());
        Assert.IsType<MySqlWorkflowDatabaseDialect>(scope.ServiceProvider.GetRequiredService<IWorkflowDatabaseDialect>());
        Assert.IsType<WorkflowEventCatalog>(scope.ServiceProvider.GetRequiredService<IWorkflowEventCatalog>());
        Assert.IsType<DisabledWorkflowEventCatalogRepository>(scope.ServiceProvider.GetRequiredService<IWorkflowEventCatalogRepository>());
        Assert.IsType<DisabledWorkflowOutboxRepository>(scope.ServiceProvider.GetRequiredService<IWorkflowOutboxRepository>());
        Assert.IsType<WorkflowBeforeTransitionPipeline>(scope.ServiceProvider.GetRequiredService<IWorkflowBeforeTransitionPipeline>());
        Assert.IsType<WorkflowOutboxDispatcher>(scope.ServiceProvider.GetRequiredService<IWorkflowOutboxDispatcher>());
        Assert.IsType<WorkflowTaskNotificationDispatcher>(
            scope.ServiceProvider.GetRequiredService<IWorkflowTaskNotificationDispatcher>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("postgresql")]
    public void AddWorkflowTerminar_RejectsMissingOrUnsupportedEngine(string? engine)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["DbEngine"] = engine })
            .Build();

        Assert.Throws<InvalidOperationException>(() =>
            new ServiceCollection().AddWorkflowTerminar(configuration));
    }

    [Theory]
    [InlineData("mysql", typeof(MySqlWorkflowDatabaseDialect))]
    [InlineData("sqlserver", typeof(SqlServerWorkflowDatabaseDialect))]
    public void AddWorkflowTerminar_SelectsSingleConfiguredDialect(string engine, Type expectedDialect)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DbEngine"] = engine,
                ["EmailDispatch:EnableDispatchService"] = "false",
                ["WorkflowTermination:ManagedDestinationPreviewToken:TimeToLive"] = "00:05:00",
                ["WorkflowTermination:ManagedDestinationPreviewToken:SharedKeyRingConfirmed"] = "true"
            })
            .Build();
        var services = new ServiceCollection();

        services.AddWorkflowTerminar(configuration);

        var descriptor = Assert.Single(services, value =>
            value.ServiceType == typeof(IWorkflowDatabaseDialect));
        Assert.Equal(expectedDialect, descriptor.ImplementationType);
    }
}
