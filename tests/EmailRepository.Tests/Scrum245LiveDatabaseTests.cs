using System.Text.Json;
using Dapper;
using MiApp.Repository.Repositorio.DataAccess;
using Microsoft.Extensions.Configuration;
using Xunit;

public sealed class Scrum245LiveDatabaseTests
{
    [Scrum245DatabaseFact]
    public async Task VerifyPersistedSenderAndNoDuplicateOutbox()
    {
        var reportPath = Environment.GetEnvironmentVariable("SCRUM_245_LIVE_REPORT")!;
        using var report = JsonDocument.Parse(await File.ReadAllTextAsync(reportPath));
        var data = report.RootElement;
        Assert.True(data.GetProperty("success").GetBoolean(), "Run HTTP checks successfully before database verification.");
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !Directory.Exists(Path.Combine(root.FullName, "Tools", "e2e-agent"))) root = root.Parent;
        Assert.NotNull(root);
        var apiPath = Path.GetFullPath(Path.Combine(root!.FullName, "..", "DocuArchi.Api"));
        var config = new ConfigurationBuilder().SetBasePath(apiPath).AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json", optional: true).AddEnvironmentVariables().Build();
        var alias = data.GetProperty("alias").GetString()!;
        using var db = await new DbConnectionFactoryImpl(config, alias).GetOpenConnectionAsync(alias);
        var message = data.GetProperty("messageId").GetString()!;
        var correlation = data.GetProperty("correlationId").GetString()!;
        var company = data.GetProperty("company").GetInt32();
        var row = await db.QuerySingleAsync<SenderRow>(
            "SELECT from_email AS FromEmail, from_name AS FromName, idempotency_key AS IdempotencyKey FROM ra_email_outbox WHERE message_id = @message", new { message });
        Assert.Equal(data.GetProperty("expectedFrom").GetString(), row.FromEmail);
        Assert.Equal(data.GetProperty("expectedName").GetString(), row.FromName);
        var configured = await db.QuerySingleAsync<SenderRow>(
            "SELECT from_email AS FromEmail, nombre_remitente AS FromName FROM ra_email_configuracion_empresa WHERE id_empresa = @company AND estado = 1 AND from_email = @sender",
            new { company, sender = row.FromEmail });
        Assert.Equal(configured.FromEmail, row.FromEmail);
        Assert.Equal(configured.FromName, row.FromName);
        Assert.StartsWith($"email:empresa:{company}:", row.IdempotencyKey);
        var outboxCount = await db.ExecuteScalarAsync<long>(
            "SELECT COUNT(*) FROM ra_email_outbox WHERE correlation_id = @correlation", new { correlation });
        Assert.Equal(1, outboxCount);
        var reservations = await db.ExecuteScalarAsync<long>(
            "SELECT COUNT(*) FROM ra_email_idempotencia WHERE idempotency_key = @key", new { key = row.IdempotencyKey });
        Assert.Equal(1, reservations);
        var historicalKeys = await db.ExecuteScalarAsync<long>(
            "SELECT COUNT(*) FROM ra_email_idempotencia WHERE idempotency_key NOT LIKE 'email:empresa:%'");
        var verification = new { verifiedAt = DateTime.UtcNow, company, messageId = message, senderMatchesConfiguration = true,
            outboxCount, reservations, historicalUnscopedKeys = historicalKeys, readOnly = true };
        await File.WriteAllTextAsync(Path.Combine(Path.GetDirectoryName(reportPath)!, "scrum245-database-verification.json"),
            JsonSerializer.Serialize(verification, new JsonSerializerOptions { WriteIndented = true }));
    }
    private sealed class SenderRow
    {
        public string FromEmail { get; set; } = "";
        public string? FromName { get; set; }
        public string IdempotencyKey { get; set; } = "";
    }
}

public sealed class Scrum245DatabaseFactAttribute : FactAttribute
{
    public Scrum245DatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM_245_LIVE_REPORT")))
            Skip = "Requires a completed live HTTP report; database verification is opt-in and read-only.";
    }
}
