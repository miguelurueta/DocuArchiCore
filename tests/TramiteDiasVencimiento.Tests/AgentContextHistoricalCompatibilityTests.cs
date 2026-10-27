using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AgentContextHistoricalCompatibilityTests
{
    private const string Endpoint = "/api/GestionCorrespondencia/respuestas/contexto-historico";
    [Scrum430MySqlFact]
    public async Task Baseline_RealJwtHttpServiceRepositoryDatabase_PreservesLegacyContract()
    {
        await using var fixture = new AgentContext430Fixture(); await fixture.InitializeAsync(); await fixture.StartAsync();
        fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", fixture.Token());
        var response = await fixture.Client.PostAsJsonAsync(Endpoint, new { idRespuestaRadicado = 101, incluirResumen = true, incluirFragmentos = true });
        Assert.Equal(200, (int)response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var root = json.RootElement;
        Assert.Equal("OK", root.GetProperty("message").GetString()); Assert.True(root.GetProperty("success").GetBoolean());
        var data = root.GetProperty("data");
        Assert.Equal(new[] { "Clasificacion", "ContextStatus", "DatosFaltantes", "Documentos", "Fuentes", "Limits", "RequestId", "Respuestas", "SourceCoverage", "Warnings" }, data.EnumerateObject().Select(p => p.Name).Order().ToArray());
        Assert.False(data.TryGetProperty("AgentContext", out _));
        Assert.Single(data.GetProperty("Documentos").EnumerateArray());
        var invalid = await fixture.Client.PostAsJsonAsync(Endpoint, new { }); Assert.Equal(400, (int)invalid.StatusCode);
        using var invalidJson = JsonDocument.Parse(await invalid.Content.ReadAsStringAsync());
        Assert.Equal("CTX_HIST_FILTER_REQUIRED", invalidJson.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        fixture.Client.DefaultRequestHeaders.Authorization = null;
        Assert.Equal(401, (int)(await fixture.Client.PostAsJsonAsync(Endpoint, new { idRespuestaRadicado = 101 })).StatusCode);
    }
}
