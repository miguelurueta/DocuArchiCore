using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowRadicacionManualCompositionTests
{
    [Theory]
    [InlineData("mysql")]
    [InlineData("sqlserver")]
    public void ComposicionRegistraContextoManualYStoreSinConsultarLaBase(string motor)
    {
        var crud = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        crud.As<IDapperCrudTransactionalEngine>();
        var services = new ServiceCollection();
        services.AddSingleton(crud.Object);
        services.AddSingleton(new Mock<MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService>().Object);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["DbEngine"] = motor }).Build();
        services.AddWorkflowTerminar(config);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        Assert.IsType<WorkflowRadicacionManualContextRepository>(scope.ServiceProvider.GetRequiredService<IWorkflowRadicacionManualContextRepository>());
        Assert.IsType<DapperCrudWorkflowRadicacionTransitionStore>(scope.ServiceProvider.GetRequiredService<IWorkflowRadicacionTransitionStore>());
        Assert.IsType<MiApp.Services.Service.Workflow.Terminar.ValidadorActividadVirtualOrigenWorkflow>(
            scope.ServiceProvider.GetRequiredService<MiApp.Services.Service.Workflow.Terminar.IValidadorActividadVirtualOrigenWorkflow>());
        crud.VerifyNoOtherCalls();
    }
}
