using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AgentContextHistoricalHttpTests
{
    public const string Endpoint = "/api/GestionCorrespondencia/respuestas/contexto-historico";
    internal static async Task<JsonElement> Read(AgentContext430Fixture f, object? body = null, string alias = "da", int daUser = 42)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint) {
            Content = JsonContent.Create(body ?? new { idRespuestaRadicado = 101, incluirResumen = true, incluirFragmentos = true }) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", f.Token(alias, daUser: daUser));
        request.Headers.Add("X-Request-Id", "scrum430-shared-request");
        using var response = await f.Client.SendAsync(request);
        Assert.Contains((int)response.StatusCode, new[] { 200, 400 });
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.Clone();
    }
    internal static async Task<(string Status, string? Text, bool Truncated)> Resolve(AgentContext430Fixture f, JsonElement common, string alias = "da", int daUser = 42)
    {
        using var scope = f.App!.Services.CreateScope();
        var accessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
        accessor.HttpContext = new DefaultHttpContext { User = f.ValidatedPrincipal(alias, daUser) };
        try {
            var source = common.GetProperty("sources")[0];
            var result = await scope.ServiceProvider.GetRequiredService<IAgentContextSourceResolver>().ResolveAsync(
                common.GetProperty("contextRequestId").GetString()!, source.GetProperty("sourceType").GetString()!,
                source.GetProperty("stableSourceId").GetString()!, source.GetProperty("fragmentId").GetString()!);
            return (result.Status, result.Text, result.Truncated);
        } finally { accessor.HttpContext = null; }
    }
    [Scrum430MySqlFact]
    public async Task Production_RealHttp_ImmutableCalls_ExactSource_StableAliases_AndNodeConsumer()
    {
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync(); await f.PrepareCommonAsync(); await f.StartAsync(true);
        var first = await Read(f); Assert.True(first.GetProperty("success").GetBoolean());
        var common = first.GetProperty("data").GetProperty("AgentContext");
        Assert.Equal("agent-context-v1", common.GetProperty("schemaVersion").GetString());
        Assert.Equal("scrum430-shared-request", common.GetProperty("requestId").GetString());
        Assert.Single(common.GetProperty("sources").EnumerateArray());
        var source = common.GetProperty("sources")[0];
        Assert.Equal("synthetic-fragment-1", source.GetProperty("fragmentId").GetString());
        Assert.Equal("v1", source.GetProperty("sourceVersion").GetString());
        Assert.Equal("baja", source.GetProperty("confidence").GetString());
        Assert.Equal(("resolved", "Synthetic fragment", false), await Resolve(f, common));
        var second = (await Read(f)).GetProperty("data").GetProperty("AgentContext");
        Assert.NotEqual(common.GetProperty("contextRequestId").GetString(), second.GetProperty("contextRequestId").GetString());
        Assert.Equal(2, await f.ScalarAsync<int>("SELECT COUNT(*) FROM ra_context_history_call_evidence"));
        Assert.DoesNotContain("Synthetic fragment", await f.ScalarAsync<string>("SELECT reference_set_json FROM ra_context_history_call_evidence LIMIT 1"));
        var same = (await Read(f, alias: "same")).GetProperty("data").GetProperty("AgentContext");
        var other = (await Read(f, alias: "other")).GetProperty("data").GetProperty("AgentContext");
        Assert.Equal(source.GetProperty("stableSourceId").GetString(), same.GetProperty("sources")[0].GetProperty("stableSourceId").GetString());
        Assert.NotEqual(source.GetProperty("stableSourceId").GetString(), other.GetProperty("sources")[0].GetProperty("stableSourceId").GetString());
        Assert.Equal("source_not_found", (await Resolve(f, common, "other")).Status);
        var root = ResolverRaizRepositorio();
        var node = new ProcessStartInfo("node") { WorkingDirectory = root, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        node.ArgumentList.Add("--test"); node.ArgumentList.Add("--test-reporter=tap"); node.ArgumentList.Add("Tools/e2e-agent/test/scrum430AgentContext.live.e2e.test.js");
        node.Environment["SCRUM430_E2E_URL"] = f.Client.BaseAddress!.ToString();
        node.Environment["SCRUM430_E2E_TOKEN"] = f.Token();
        node.Environment["SCRUM430_E2E_DENIED_TOKEN"] = f.Token(daUser: 99);
        using var process = Process.Start(node)!;
        var stdout = process.StandardOutput.ReadToEndAsync(); var stderr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        var output = await stdout; var error = await stderr;
        Assert.True(process.ExitCode == 0, "Node live consumer failed: " + output + error);
        Assert.Contains("# pass 1", output);
        var retained = await f.ScalarAsync<int>("SELECT COUNT(*) FROM ra_context_history_call_evidence");
        await f.StartAsync(false);
        Assert.False((await Read(f)).GetProperty("data").TryGetProperty("AgentContext", out _));
        Assert.Equal(retained, await f.ScalarAsync<int>("SELECT COUNT(*) FROM ra_context_history_call_evidence"));
    }
    private static string ResolverRaizRepositorio()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if ((Directory.Exists(Path.Combine(directory.FullName, ".git")) || File.Exists(Path.Combine(directory.FullName, ".git")))
                && File.Exists(Path.Combine(directory.FullName, "Tools/e2e-agent/test/scrum430AgentContext.live.e2e.test.js")))
                return directory.FullName;
        throw new InvalidOperationException("REPOSITORY_NODE_CONSUMER_NOT_FOUND");
    }

    [Scrum430MySqlFact]
    public async Task RealDatabase_Revocation_Reindex_Delete_Expiry_AndTampering_DenyOldReferences()
    {
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync(); await f.PrepareCommonAsync(); await f.StartAsync(true);
        var common = (await Read(f)).GetProperty("data").GetProperty("AgentContext");
        await f.SqlAsync("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0");
        Assert.Equal("access_denied", (await Resolve(f, common)).Status);
        var denied = await Read(f); Assert.False(denied.GetProperty("success").GetBoolean());
        Assert.Empty(denied.GetProperty("data").GetProperty("AgentContext").GetProperty("sources").EnumerateArray());
        await f.SqlAsync("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=1");
        Assert.Equal("resolved", (await Resolve(f, common)).Status);
        await f.SqlAsync("INSERT INTO relacion_usu_grup VALUES(42,7)");
        await f.SqlAsync("INSERT INTO permisos_grupos_gabinetes VALUES(7,'G',0)");
        Assert.Equal("access_denied", (await Resolve(f, common)).Status);
        await f.SqlAsync("DELETE FROM relacion_usu_grup");
        await f.SqlAsync("INSERT INTO permisos_usuarios_gabinetes VALUES(42,'G',0)");
        Assert.Equal("access_denied", (await Resolve(f, common)).Status);
        await f.SqlAsync("DELETE FROM permisos_usuarios_gabinetes WHERE CONSULTA_IMAGEN=0");
        await f.SqlAsync("UPDATE ra_context_history_document_index SET metadata_json=@meta", new { meta = "{\"sourceVersion\":\"v2\",\"extractionRef\":\"synthetic-extraction-2\"}" });
        Assert.Equal(("source_not_found", (string?)null, false), await Resolve(f, common));
        await f.SqlAsync("UPDATE ra_context_history_document_index SET metadata_json=@meta", new { meta = "{\"sourceVersion\":\"v1\",\"extractionRef\":\"synthetic-extraction-1\"}" });
        await f.SqlAsync("UPDATE ra_context_history_call_evidence SET truncated=1");
        Assert.Equal(("truncated_context", "Synthetic fragment", true), await Resolve(f, common));
        await f.SqlAsync("DELETE FROM G WHERE ID=1"); Assert.Equal("access_denied", (await Resolve(f, common)).Status);
        await f.SqlAsync("INSERT INTO G VALUES(1)");
        await f.SqlAsync("UPDATE ra_context_history_call_evidence SET expires_at='2000-01-01'");
        Assert.Equal("source_not_found", (await Resolve(f, common)).Status);
        await f.SqlAsync("UPDATE ra_context_history_call_evidence SET expires_at='2099-01-01',payload_digest=REPEAT('0',64)");
        Assert.Equal("source_not_found", (await Resolve(f, common)).Status);
    }
    [Scrum430MySqlFact]
    public async Task LegacyMissingProvenance_OmittedFragments_AndEmpty_AreConservative()
    {
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync();
        await f.ScriptAsync("01-call-evidence-mysql51.sql"); await f.StartAsync(true);
        var legacy = (await Read(f)).GetProperty("data").GetProperty("AgentContext");
        Assert.Equal("partial", legacy.GetProperty("contextStatus").GetString()); Assert.Empty(legacy.GetProperty("sources").EnumerateArray());
        Assert.Contains("source_not_found", legacy.GetProperty("warnings").EnumerateArray().Select(x => x.GetString()));
        var omitted = (await Read(f, new { idRespuestaRadicado = 101, incluirFragmentos = false })).GetProperty("data").GetProperty("AgentContext");
        Assert.Empty(omitted.GetProperty("sources").EnumerateArray());
        var empty = (await Read(f, new { idRespuestaRadicado = 9999 })).GetProperty("data").GetProperty("AgentContext");
        Assert.Equal("empty", empty.GetProperty("contextStatus").GetString());
    }
    [Scrum430MySqlFact]
    public async Task RealPreparedStates_ReadyPartialStale_AndMalformedFragments_RemainConservative()
    {
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync(); await f.PrepareCommonAsync(); await f.StartAsync(true);
        Assert.Equal("ready", (await Read(f)).GetProperty("data").GetProperty("AgentContext").GetProperty("contextStatus").GetString());
        await f.SqlAsync("UPDATE ra_context_history_document_index SET extraction_status='pending_ocr'");
        Assert.Equal("partial", (await Read(f)).GetProperty("data").GetProperty("AgentContext").GetProperty("contextStatus").GetString());
        await f.SqlAsync("UPDATE ra_context_history_context_index SET context_status='stale'");
        Assert.Equal("stale", (await Read(f)).GetProperty("data").GetProperty("AgentContext").GetProperty("contextStatus").GetString());
        await f.SqlAsync("UPDATE ra_context_history_context_index SET context_status='ready'");
        await f.SqlAsync("UPDATE ra_context_history_document_index SET fragments_json=@fragments,extraction_status='ready'", new {
            fragments = "[{\"FragmentId\":\"duplicate\",\"Text\":\"first\"},{\"FragmentId\":\"duplicate\",\"Text\":\"second\"}]"
        });
        var duplicate = (await Read(f)).GetProperty("data").GetProperty("AgentContext");
        Assert.Equal("partial", duplicate.GetProperty("contextStatus").GetString()); Assert.Empty(duplicate.GetProperty("sources").EnumerateArray());
    }
    [Scrum430MySqlFact]
    public async Task RealMigration_PreservesOtherData_AndRollbackBlocksPopulatedEvidence()
    {
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync(); await f.PrepareCommonAsync(); await f.StartAsync(true);
        await Assert.ThrowsAsync<MySql.Data.MySqlClient.MySqlException>(() => f.ScriptAsync("01-call-evidence-mysql51.sql"));
        await f.SqlAsync("CREATE TABLE synthetic_evidence_dependency (id BIGINT UNSIGNED, FOREIGN KEY(id) REFERENCES ra_context_history_call_evidence(id)) ENGINE=InnoDB", alias: "other");
        await f.ScriptAsync("02-down-empty-mysql51.sql", "other");
        Assert.Equal(1, await f.ScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_context_history_call_evidence'", "other"));
        await f.SqlAsync("DROP TABLE synthetic_evidence_dependency", alias: "other");
        await f.ScriptAsync("02-down-empty-mysql51.sql", "other");
        Assert.Equal(0, await f.ScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_context_history_call_evidence'", "other"));
        Assert.Equal(1, await f.ScalarAsync<int>("SELECT COUNT(*) FROM G", "other"));
        Assert.True((await Read(f)).GetProperty("success").GetBoolean());
        await f.ScriptAsync("02-down-empty-mysql51.sql");
        Assert.Equal(1, await f.ScalarAsync<int>("SELECT COUNT(*) FROM ra_context_history_call_evidence"));
        Assert.Equal(1, await f.ScalarAsync<int>("SELECT COUNT(*) FROM G"));
    }
}
