using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AgentContextHistoricalErrorHttpTests
{
    [Scrum430MySqlFact]
    public async Task RealDatabaseFailedResult_AndEvidenceWriteFailure_ExposeControlledCauseInProduction()
    {
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync(); await f.PrepareCommonAsync(); await f.StartAsync(true);
        await f.SqlAsync("ALTER TABLE ra_context_history_context_index CHANGE summary_text synthetic_removed_summary LONGTEXT");
        var failed = await AgentContextHistoricalHttpTests.Read(f);
        Assert.False(failed.GetProperty("success").GetBoolean());
        Assert.Equal("CTX_HIST_REPOSITORY_FAILED", failed.GetProperty("errors")[0].GetProperty("Code").GetString());
        AssertDiagnostic(f, failed, "MYSQL_1054");
        Assert.DoesNotContain("synthetic_removed_summary", failed.GetRawText());
        await f.SqlAsync("ALTER TABLE ra_context_history_context_index CHANGE synthetic_removed_summary summary_text LONGTEXT");
        await f.SqlAsync("DROP TABLE ra_context_history_call_evidence");
        var writeFailure = await AgentContextHistoricalHttpTests.Read(f);
        Assert.False(writeFailure.GetProperty("success").GetBoolean());
        Assert.Equal("failed", writeFailure.GetProperty("data").GetProperty("AgentContext").GetProperty("contextStatus").GetString());
        Assert.Empty(writeFailure.GetProperty("data").GetProperty("AgentContext").GetProperty("sources").EnumerateArray());
        AssertDiagnostic(f, writeFailure, "MYSQL_1146");
    }
    [Scrum430MySqlFact]
    public async Task FaultInjection_UnknownAndSecondaryCauses_AreSanitizedBeforeAnyLengthLimit()
    {
        // Fault injection tests the otherwise nondeterministic rollback error path.
        // This is an HTTP contract test, separate from the full real-database E2E.
        var primary = new InvalidOperationException("password=CANARY_PASSWORD; SELECT CANARY_SQL; D:\\CANARY_PATH\\file " + new string('x', 20000) + " CANARY_TAIL");
        var diagnostic = new DatabaseOperationDiagnostics(); diagnostic.Capture("read-context", primary);
        diagnostic.CaptureSecondary("rollback", new TimeoutException("CANARY_SECONDARY"));
        Assert.Same(primary, diagnostic.Cause); Assert.Single(diagnostic.Secondary);
        await using var f = new AgentContext430Fixture(); await f.InitializeAsync();
        await f.StartAsync(configure: services => services.AddScoped<IRespuestaHistoricalContextReadRepository>(_ => new FailedReadRepository(new DatabaseOperationDiagnosticException(diagnostic))));
        var result = await AgentContextHistoricalHttpTests.Read(f);
        AssertDiagnostic(f, result, null);
        var metadata = result.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal(1, metadata.GetProperty("SecondaryFailureCount").GetInt32());
        Assert.False(metadata.TryGetProperty("TechnicalCode", out _)); // secondary timeout cannot replace unknown primary
        Assert.DoesNotContain("CANARY", result.GetRawText());
        Assert.DoesNotContain("CANARY", string.Join('\n', f.Logs.Entries));
        Assert.Equal("CTX_HIST_REPOSITORY_FAILED", result.GetProperty("errors")[0].GetProperty("Code").GetString());
    }
    private static void AssertDiagnostic(AgentContext430Fixture f, JsonElement result, string? code)
    {
        var meta = result.GetProperty("meta");
        Assert.Equal("scrum430-shared-request", meta.GetProperty("RequestId").GetString());
        var metadata = meta.GetProperty("Metadata");
        Assert.Equal("context-read", metadata.GetProperty("Stage").GetString());
        Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("Operation").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("TechnicalDetail").GetString()));
        if (code is not null) Assert.Equal(code, metadata.GetProperty("TechnicalCode").GetString());
        var log = Assert.Single(f.Logs.Entries.Where(x => x.Contains("Context failure requestId=scrum430-shared-request")).TakeLast(1));
        foreach (var field in new[] { "stage=", "operation=", "errorCode=", "metaStatus=", "durationMs=", "usuarioId=1" }) Assert.Contains(field, log);
        foreach (var secret in new[] { "password=", "Server=", "SELECT ", "Synthetic fragment", "at MiApp.", "D:\\" }) {
            Assert.DoesNotContain(secret, result.GetRawText()); Assert.DoesNotContain(secret, string.Join('\n', f.Logs.Entries));
        }
    }
    private sealed class FailedReadRepository(Exception cause) : IRespuestaHistoricalContextReadRepository
    {
        public Task<AppResponses<List<RespuestaHistoricalContextReadModel>>> SearchContextAsync(RespuestaHistoricalContextQuery query, string defaultDbAlias, string requestId) => Task.FromResult(new AppResponses<List<RespuestaHistoricalContextReadModel>> {
            success = false, message = "CANARY_UNSAFE_UPSTREAM", data = [], errors = [new AgentContextReadDiagnostic { Cause = cause, Operation = "read-context" }]
        });
        public Task<AppResponses<List<RespuestaHistoricalDocumentReadModel>>> SearchDocumentsAsync(IReadOnlyCollection<long> ids, RespuestaHistoricalContextQuery query, string defaultDbAlias, string requestId) => throw new InvalidOperationException("Should not query documents after failed context");
    }
}
