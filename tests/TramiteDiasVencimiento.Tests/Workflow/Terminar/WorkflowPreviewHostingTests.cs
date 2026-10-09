extern alias DocuArchiApi;

using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowPreviewHostingTests : IClassFixture<WorkflowPreviewApiFactory>
{
    private readonly WorkflowPreviewApiFactory factory;

    public WorkflowPreviewHostingTests(WorkflowPreviewApiFactory factory) =>
        this.factory = factory;

    [Fact]
    public async Task SwaggerWorkflow_PublishesPreviewGetFromDocuArchiApi()
    {
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        using var response = await client.GetAsync("/swagger/workflow/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        var endpoint = paths.GetProperty("/api/workflow/tareas/{idTarea}/transiciones");
        Assert.True(endpoint.TryGetProperty("get", out _));
    }

    [Fact]
    public async Task PreviewGet_WithoutAuthentication_Returns401()
    {
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var response = await client.GetAsync("/api/workflow/tareas/501/transiciones");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

public sealed class WorkflowPreviewApiFactory : WebApplicationFactory<DocuArchiApi::Program>
{
    private readonly string runtimeRoot = Path.Combine(
        Path.GetTempPath(),
        "docuarchi-workflow-preview-tests",
        Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DbEngine"] = "mysql",
                ["EmailDispatch:EnableDispatchService"] = "false",
                ["RuntimePaths:Root"] = runtimeRoot,
                ["StoragePaths:Logs"] = Path.Combine(runtimeRoot, "logs"),
                ["DataProtection:KeysPath"] = Path.Combine(runtimeRoot, "keys")
            });
        });
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IHostedService>();
        });
    }
}
