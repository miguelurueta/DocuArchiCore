using System.Net;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteDetailHttpTests
{
    private static async Task<(WebApplication App, HttpClient Client)> Start(ExpedienteDetailTestFixture fixture,
        MiApp.Repository.Repositorio.GestorDocumental.Expedientes.IExpedienteRepository? repository = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        builder.Logging.AddProvider(fixture.Capture);
        builder.Services.AddControllers().AddApplicationPart(typeof(DetalleExpedientesController).Assembly)
            .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication("ContractTest").AddScheme<AuthenticationSchemeOptions,
            CloseRadicationHttpTests.ContractAuthentication>("ContractTest", _ => { });
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton<IExpedienteService>(services => fixture.Service(repository,
            services.GetRequiredService<ILogger<ExpedienteService>>()));
        var app = builder.Build();
        app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
        await app.StartAsync();
        Assert.True(app.Environment.IsProduction());
        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var client = new HttpClient { BaseAddress = new Uri(address) };
        client.DefaultRequestHeaders.Add("Authorization", "ContractTest");
        return (app, client);
    }

    [Theory]
    [InlineData("success", 200, "OK")]
    [InlineData("invalid", 400, "EXPEDIENTE_ID_INVALID")]
    [InlineData("missing", 404, "EXPEDIENTE_NOT_FOUND")]
    [InlineData("no-auth", 401, null)]
    [InlineData("known", 400, "EXPEDIENTE_READ_FAILED")]
    [InlineData("message-only", 400, "EXPEDIENTE_READ_FAILED")]
    [InlineData("relation", 400, "EXPEDIENTE_READ_FAILED")]
    [InlineData("unknown", 400, "EXPEDIENTE_READ_FAILED")]
    public async Task Http_PreservesContractAndProductionDiagnosticsWithoutConsole(string scenario, int status, string? code)
    {
        using var fixture = new ExpedienteDetailTestFixture();
        if (scenario == "missing") fixture.Intercept = _ => new(true, []);
        if (scenario == "known") fixture.Intercept = _ => new(false, [], Cause: ExpedienteDetailTestFixture.Provider(1054));
        if (scenario == "message-only") fixture.Intercept = _ => new(false, [], ErrorMessage: "SELECT " + ExpedienteDetailTestFixture.Secret);
        if (scenario == "relation") fixture.Intercept = query => query.TableName == "areas_depart_radicacion"
            ? new(false, [], Cause: new IOException(ExpedienteDetailTestFixture.Secret)) : new(true, [fixture.Row]);
        var mock = new Mock<MiApp.Repository.Repositorio.GestorDocumental.Expedientes.IExpedienteRepository>();
        mock.Setup(x => x.GetByIdAsync(648, "da")).ThrowsAsync(new Exception(ExpedienteDetailTestFixture.Secret));
        var (app, client) = await Start(fixture, scenario == "unknown" ? mock.Object : null);
        await using var lifetime = app; using var http = client;
        try
        {
            if (scenario == "no-auth") client.DefaultRequestHeaders.Remove("Authorization");
            using var response = await client.GetAsync("/api/gestion-expedientes/" + (scenario == "invalid" ? "0" : "648"));
            Assert.Equal(status, (int)response.StatusCode);
            if (code is null) { Assert.Empty(fixture.Queries); return; }
            var text = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, text);
            using var json = JsonDocument.Parse(text);
            var root = json.RootElement;
            Assert.Equal(code, root.GetProperty("message").GetString());
            Assert.Equal(scenario == "success", root.GetProperty("success").GetBoolean());
            var meta = root.GetProperty("meta");
            Assert.False(string.IsNullOrWhiteSpace(meta.GetProperty("RequestId").GetString()));
            if (code != "EXPEDIENTE_READ_FAILED")
            {
                Assert.True(!meta.TryGetProperty("Metadata", out var absent) || absent.ValueKind == JsonValueKind.Null);
                if (scenario == "success")
                {
                    Assert.Equal(31, root.GetProperty("data").EnumerateObject().Count());
                    Assert.Equal(2, root.GetProperty("data").GetProperty("estadoPublico").GetInt32());
                    Assert.Equal(7, root.GetProperty("data").GetProperty("idTipoExpediente").GetInt32());
                    Assert.False(root.GetProperty("data").TryGetProperty("fechaRegistro", out _));
                }
            }
            else
            {
                Assert.Equal(code, root.GetProperty("errors")[0].GetProperty("Code").GetString());
                Assert.Equal("No fue posible consultar el expediente.", root.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
                var diagnostic = meta.GetProperty("Metadata");
                var entry = Assert.Single(fixture.Capture.Entries);
                Assert.Null(entry.Exception);
                Assert.Equal(meta.GetProperty("RequestId").GetString(), entry.Fields["RequestId"]);
                foreach (var key in new[] { "Stage", "Operation", "TechnicalCode", "TechnicalDetail" })
                    Assert.Equal(diagnostic.GetProperty(key).GetString(), entry.Fields[key]);
                Assert.DoesNotContain(ExpedienteDetailTestFixture.Secret, entry.Message);
                Assert.Equal(scenario == "relation" ? "relation" : "read", diagnostic.GetProperty("Stage").GetString());
            }
            ExpedienteDetailTestFixture.Save("http-" + scenario + ".json", new
            {
                scenario, status, response = root.Clone(), environment = "Production", consoleLogging = false,
                persistence = "explicit interface doubles", log = fixture.Capture.Entries.SingleOrDefault()
            });
        }
        finally { await app.StopAsync(); }
    }
}
