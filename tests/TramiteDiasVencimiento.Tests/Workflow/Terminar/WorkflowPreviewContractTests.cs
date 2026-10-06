using System.Reflection;
using AutoMapper;
using DocuArchiCore.Controllers.Workflow.Terminar;
using DocuArchiCore.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar.Errors;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowPreviewContractTests
{
    [Fact]
    public void PublicDto_OmitsForbiddenTechnicalFieldsAndMappingIsValid()
    {
        var names = typeof(WorkflowTransitionConnectorDto).GetProperties().Select(value => value.Name).ToArray();
        Assert.DoesNotContain(names, value => value.Contains("Priority", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(names, value => value.Contains("TransitionKind", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(names, value => value.Contains("Anexo", StringComparison.OrdinalIgnoreCase));

        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        var mapped = mapper.Map<WorkflowTransitionConnectorDto>(new WorkflowPreviewConnector(
            7, ConnectorSource.Ruta, 9, "Destino", [new WorkflowPreviewRequirement("SAFE", "Seguro")]));
        Assert.Equal("Ruta", mapped.ConnectorSource);
        Assert.Equal("Destino", mapped.Destino.NombreActividad);
        Assert.Equal("ConfiguracionWorkflow", Assert.Single(mapped.Requisitos).Procedencia);
    }

    [Fact]
    public void ErrorFactory_UsesStableUniqueCodesAndNeverIncludesRawFailureDetails()
    {
        Assert.Equal(WorkflowPreviewErrorCatalog.All.Count, WorkflowPreviewErrorCatalog.All.Select(value => value.Code).Distinct().Count());
        var response = WorkflowPreviewErrorResponseFactory.Create<object>(
            new WorkflowPreviewServiceResult(WorkflowPreviewServiceStatus.UnexpectedFailure),
            "server=db;password=secret;SELECT");

        var serialized = System.Text.Json.JsonSerializer.Serialize(response);
        Assert.DoesNotContain("password", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SELECT", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(WorkflowPreviewErrorCatalog.Unexpected, Assert.IsType<AppError>(Assert.Single(response.errors!)).Code);
        Assert.Matches("^[A-Za-z0-9_-]{8,96}$", response.meta!.RequestId!);
    }

    [Fact]
    public void Controller_DeclaresAuthenticatedGetRouteAndExactSignature()
    {
        var type = typeof(WorkflowTransitionPreviewController);
        Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("api/workflow/tareas", type.GetCustomAttribute<RouteAttribute>()!.Template);
        var method = type.GetMethod(nameof(WorkflowTransitionPreviewController.GetAsync))!;
        Assert.Equal("{idTarea:long}/transiciones", method.GetCustomAttribute<HttpGetAttribute>()!.Template);
        Assert.Equal([typeof(long), typeof(CancellationToken)], method.GetParameters().Select(value => value.ParameterType));
    }

    [Theory]
    [InlineData(WorkflowPreviewServiceStatus.InvalidTaskId, 400)]
    [InlineData(WorkflowPreviewServiceStatus.AccessDenied, 403)]
    [InlineData(WorkflowPreviewServiceStatus.TaskNotFoundOrInactive, 404)]
    [InlineData(WorkflowPreviewServiceStatus.ConfigurationIncomplete, 409)]
    [InlineData(WorkflowPreviewServiceStatus.UnexpectedFailure, 500)]
    public async Task Controller_MapsServiceStatusToHttp(WorkflowPreviewServiceStatus status, int expected)
    {
        var service = new Mock<IConsultarTransicionesDisponiblesService>(MockBehavior.Strict);
        service.Setup(value => value.ConsultarAsync(501, CancellationToken.None))
            .ReturnsAsync(new WorkflowPreviewServiceResult(status));
        var controller = new WorkflowTransitionPreviewController(service.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = await controller.GetAsync(501, CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(expected, response.StatusCode);
        Assert.False(Assert.IsType<AppResponses<WorkflowTransitionPreviewDto>>(response.Value).success);
    }

    [Fact]
    public void AddWorkflowTerminar_RegistersPreviewGraphAsScoped()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();

        services.AddWorkflowTerminar(configuration);

        AssertScoped<IWorkflowPreviewIdentityRepository, WorkflowPreviewIdentityRepository>(services);
        AssertScoped<IWorkflowTaskPreviewRepository, WorkflowTaskPreviewRepository>(services);
        AssertScoped<IWorkflowConnectorPreviewRepository, WorkflowConnectorPreviewRepository>(services);
        AssertScoped<IWorkflowPreviewAuthorizationService, WorkflowPreviewAuthorizationService>(services);
        AssertScoped<IConsultarTransicionesDisponiblesService, ConsultarTransicionesDisponiblesService>(services);
    }

    private static void AssertScoped<TService, TImplementation>(IEnumerable<ServiceDescriptor> services) =>
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(TService)
            && descriptor.ImplementationType == typeof(TImplementation)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
}
