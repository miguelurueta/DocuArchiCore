using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class CloseRadicationHostingTests
{
    [Fact]
    public async Task ActualApiProgram_ResolvesCloseGraphAndPublishesCanonicalOpenApi()
    {
        // Reuse the actual API factory: isolates runtime directories and removes
        // hosted workers. This test does not invoke Workflow endpoints or login.
        await using var factory = new WorkflowPreviewApiFactory();
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/swagger/radicacion/swagger.json");
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var path = json.RootElement.GetProperty("paths").GetProperty("/api/radicacion/estados/{idEstadoRadicado}/cierre");
        Assert.True(path.TryGetProperty("post",out var post));
        var header=Assert.Single(post.GetProperty("parameters").EnumerateArray(),p=>p.GetProperty("name").GetString()=="Idempotency-Key");
        Assert.Equal("header",header.GetProperty("in").GetString());
        Assert.True(header.GetProperty("required").GetBoolean());
        foreach(var status in new[]{"200","400","401","403","404","409","500","503"})
            Assert.True(post.GetProperty("responses").TryGetProperty(status,out _));
        using var scope=factory.Services.CreateScope();
        Assert.IsType<CloseRadicationService>(scope.ServiceProvider.GetRequiredService<ICloseRadicationService>());
        Assert.IsType<CloseRadicationRepository>(scope.ServiceProvider.GetRequiredService<ICloseRadicationRepository>());
        Assert.IsType<CloseRadicationTopologyGate>(scope.ServiceProvider.GetRequiredService<CloseRadicationTopologyGate>());
    }
}
