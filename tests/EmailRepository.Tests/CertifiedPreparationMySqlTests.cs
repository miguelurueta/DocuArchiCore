using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.Email;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using Xunit;

public sealed class CertifiedPreparationMySqlTests
{
    [DockerFact]
    public async Task PreparationIsAtomicAcrossProcessesAndFailures()
    {
        var supplied = Environment.GetEnvironmentVariable("EMAIL_TEST_MYSQL_CONNECTION");
        await using var container = string.IsNullOrWhiteSpace(supplied)
            ? new MySqlBuilder().WithImage("mysql:8.0").WithDatabase("email_s248_persistence").Build() : null;
        if (container is not null) { await container.StartAsync(); supplied = container.GetConnectionString(); }
        var settings = new MySqlConnectionStringBuilder(supplied);
        Assert.Equal("127.0.0.1", settings.Server);
        Assert.StartsWith("email_s248_", settings.Database);
        Assert.NotEqual(3306u, settings.Port);
        Assert.NotEqual(33460u, settings.Port);
        if (container is null) Assert.Equal("1", Environment.GetEnvironmentVariable("SCRUM248_MYSQL_DISPOSABLE"));
        await using var database = new MySqlConnection(supplied);
        await database.OpenAsync();
        await CreateSchema(database);
        var config = Configuration(supplied!);
        var repository = Repository(config);

        // Simultaneous OS processes share one gate, database and observed Outbox version.
        var racing = await CreateOutbox(repository, "two-processes");
        await CompetingProcesses(supplied!, racing);
        Assert.Equal(1L, await Count(database, racing.IdEmailOutbox));
        Assert.Equal(("ENVIANDO", 1), await State(database, racing.IdEmailOutbox));
        var replay = await Prepare(repository, racing);
        Assert.True(replay.success);
        Assert.False(replay.data);
        Assert.Equal(1L, await Count(database, racing.IdEmailOutbox));

        // A prepared batch retains every supplied row without inventing a remote identity.
        var batch = await CreateOutbox(repository, "batch");
        var prepared = await repository.PrepararEnvioCertificadoAtomicoAsync(batch,
            [CertifiedPreparationUnitTests.Evidence(batch, "first@example.invalid"), CertifiedPreparationUnitTests.Evidence(batch, "second@example.invalid")],
            "PUBLICADO", 0, "fixture");
        Assert.True(prepared.success && prepared.data);
        Assert.Equal(2L, await Count(database, batch.IdEmailOutbox));
        using (var legal = new MySqlCommand("SELECT COUNT(*) FROM ra_email_evidencia_certificada WHERE id_email_outbox=@id " +
            "AND (certimail_message_id IS NOT NULL OR ruta_acuse_pdf IS NOT NULL OR ruta_cadena_custodia_xml IS NOT NULL " +
            "OR fecha_envio IS NOT NULL OR fecha_entrega IS NOT NULL OR fecha_apertura IS NOT NULL OR fecha_estampado_legal IS NOT NULL)", database))
        { legal.Parameters.AddWithValue("@id", batch.IdEmailOutbox); Assert.Equal(0L, Convert.ToInt64(await legal.ExecuteScalarAsync())); }

        // An inactive historical row is a conflict, not permission to recreate evidence.
        var conflict = await CreateOutbox(repository, "existing-evidence");
        var historical = CertifiedPreparationUnitTests.Evidence(conflict);
        var saved = await repository.RegistrarEvidenciaCertificadaAsync(historical, "fixture");
        Assert.True(saved.success);
        using (var deactivate = new MySqlCommand("UPDATE ra_email_evidencia_certificada SET estado=0 WHERE id_email_evidencia_certificada=@id", database))
        { deactivate.Parameters.AddWithValue("@id", saved.data); Assert.Equal(1, await deactivate.ExecuteNonQueryAsync()); }
        var denied = await Prepare(repository, conflict);
        Assert.False(denied.success);
        Assert.Equal("EMAIL_CERTIFIED_EVIDENCE_CONFLICT", Assert.IsAssignableFrom<AppError>(Assert.Single(denied.errors!)).Code);
        Assert.Equal(("PUBLICADO", 0), await State(database, conflict.IdEmailOutbox));
        Assert.Equal(1L, await Count(database, conflict.IdEmailOutbox));

        // Audit boundary: legacy CRUD is not idempotent and can bypass the prepared parent.
        // This is a characterization, not approval to use this writer in the certified flow.
        var bypass = await CreateOutbox(repository, "legacy-writer-audit");
        var protectedPreparation = await Prepare(repository, bypass);
        Assert.True(protectedPreparation.success && protectedPreparation.data);
        var repeated = CertifiedPreparationUnitTests.Evidence(bypass);
        var legacyFirst = await repository.RegistrarEvidenciaCertificadaAsync(repeated, "fixture");
        var legacySecond = await repository.RegistrarEvidenciaCertificadaAsync(repeated, "fixture");
        Assert.True(legacyFirst.success && legacySecond.success);
        Assert.Equal(3L, await Count(database, bypass.IdEmailOutbox));
        Assert.Equal(("ENVIANDO", 1), await State(database, bypass.IdEmailOutbox));
        repeated.IdEmailEvidenciaCertificada = legacyFirst.data;
        repeated.EstadoEvidencia = "PENDIENTE";
        var update = await repository.ActualizarEvidenciaCertificadaAsync(repeated, "fixture");
        Assert.True(update.success && update.data);
        Assert.Equal(3L, await Count(database, bypass.IdEmailOutbox));

        // Fail the second insert after the first succeeded inside the transaction.
        var rollback = await CreateOutbox(repository, "rollback");
        await Execute(database, "ALTER TABLE ra_email_evidencia_certificada MODIFY destinatario_certificado VARCHAR(40) NOT NULL");
        try
        {
            var failed = await repository.PrepararEnvioCertificadoAtomicoAsync(rollback,
                [CertifiedPreparationUnitTests.Evidence(rollback, "short@example.invalid"),
                 CertifiedPreparationUnitTests.Evidence(rollback, "address-intentionally-longer-than-forty-characters@example.invalid")],
                "PUBLICADO", 0, "fixture");
            Assert.False(failed.success);
            Assert.Equal("EMAIL_CERTIFIED_PREPARATION_FAILED", Assert.IsAssignableFrom<AppError>(Assert.Single(failed.errors!)).Code);
            Assert.Equal(("PUBLICADO", 0), await State(database, rollback.IdEmailOutbox));
            Assert.Equal(0L, await Count(database, rollback.IdEmailOutbox));
            Assert.DoesNotContain("Data too long", JsonSerializer.Serialize(failed));
        }
        finally { await Execute(database, "ALTER TABLE ra_email_evidencia_certificada MODIFY destinatario_certificado VARCHAR(300) NOT NULL"); }

        // Company-scoped key or persisted sender mismatch cannot obtain the claim.
        foreach (var variant in new[] { "company", "sender" })
        {
            var original = await CreateOutbox(repository, variant);
            var tampered = JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(original))!;
            if (variant == "company") tampered.IdempotencyKey = "email:empresa:2:" + new string('A', 64);
            else tampered.FromEmail = "different-sender@example.invalid";
            var result = await Prepare(repository, tampered);
            Assert.True(result.success);
            Assert.False(result.data);
            Assert.Equal(("PUBLICADO", 0), await State(database, original.IdEmailOutbox));
            Assert.Equal(0L, await Count(database, original.IdEmailOutbox));
        }

        var noReservation = CertifiedPreparationUnitTests.Outbox(0, "missing-operation-reservation");
        var noReservationSaved = await repository.RegistrarOutboxAsync(noReservation, "fixture"); Assert.True(noReservationSaved.success);
        noReservation.IdEmailOutbox = noReservationSaved.data;
        var noReservationClaim = await Prepare(repository, noReservation);
        Assert.True(noReservationClaim.success && !noReservationClaim.data);
        Assert.Equal(("PUBLICADO", 0), await State(database, noReservation.IdEmailOutbox));
        Assert.Equal(0L, await Count(database, noReservation.IdEmailOutbox));

        // Same numeric parent in a different configured database does not match its snapshot.
        var otherName = settings.Database + "_other";
        Assert.Matches("\\Aemail_s248_[a-z0-9_]+\\z", otherName);
        await Execute(database, "CREATE DATABASE `" + otherName + "`");
        try
        {
            var otherSettings = new MySqlConnectionStringBuilder(supplied) { Database = otherName };
            await using var other = new MySqlConnection(otherSettings.ConnectionString); await other.OpenAsync();
            await CreateSchema(other);
            var both = Configuration(supplied!, otherSettings.ConnectionString);
            var otherRepository = Repository(both);
            var a = await CreateOutbox(repository, "isolation-main");
            var b = CertifiedPreparationUnitTests.Outbox(0, "isolation-other"); b.IdempotencyKey = "email:empresa:2:" + new string('B', 64);
            var inserted = await otherRepository.RegistrarOutboxAsync(b, "other"); Assert.True(inserted.success); b.IdEmailOutbox = inserted.data;
            await CreateReservation(otherRepository, b, "other");
            var wrong = JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(a))!; wrong.IdEmailOutbox = b.IdEmailOutbox;
            var blocked = await otherRepository.PrepararEnvioCertificadoAtomicoAsync(wrong, [CertifiedPreparationUnitTests.Evidence(wrong)], "PUBLICADO", 0, "other");
            Assert.True(blocked.success && !blocked.data);
            Assert.Equal(("PUBLICADO", 0), await State(other, b.IdEmailOutbox));
            Assert.Equal(0L, await Count(other, b.IdEmailOutbox));
            var own = await otherRepository.PrepararEnvioCertificadoAtomicoAsync(b, [CertifiedPreparationUnitTests.Evidence(b)], "PUBLICADO", 0, "other");
            Assert.True(own.success && own.data);
            Assert.Equal(("PUBLICADO", 0), await State(database, a.IdEmailOutbox));
        }
        finally { await Execute(database, "DROP DATABASE `" + otherName + "`"); }
    }

    private static async Task CreateSchema(MySqlConnection database)
    {
        foreach (var file in new[] { "empresa-fixture.sql", "schema.sql", "seed.sql" })
            await Execute(database, await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", file)));
        await Execute(database, await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "001-adjuntos-correo.sql")));
        await Execute(database, "INSERT INTO ra_email_proveedor (codigo,descripcion_proveedor,permite_certificado) VALUES ('CERTIMAIL','Synthetic fixture',1); " +
            "INSERT INTO ra_email_tipo_envio (codigo,descripcion_tipo_envio) VALUES ('CERTIFICADO','Synthetic fixture');");
    }

    private static IConfiguration Configuration(string main, string? other = null) => new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    { ["DbEngine"] = "mysql", ["ConnectionStrings:MySqlConnection_fixture"] = main, ["ConnectionStrings:MySqlConnection_other"] = other }).Build();

    private static RepositorioCorreo Repository(IConfiguration config) => new(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "fixture")), NullLogger<RepositorioCorreo>.Instance);

    private static async Task<RaEmailOutbox> CreateOutbox(RepositorioCorreo repository, string label)
    {
        var outbox = CertifiedPreparationUnitTests.Outbox(0, label);
        var result = await repository.RegistrarOutboxAsync(outbox, "fixture");
        Assert.True(result.success, result.message);
        outbox.IdEmailOutbox = result.data;
        await CreateReservation(repository, outbox, "fixture");
        return outbox;
    }

    private static async Task CreateReservation(RepositorioCorreo repository, RaEmailOutbox outbox, string alias)
    {
        var saved = await repository.RegistrarIdempotenciaAsync(new RaEmailIdempotencia
        {
            IdEmailOutbox = outbox.IdEmailOutbox, IdempotencyKey = outbox.IdempotencyKey!, MessageId = outbox.MessageId,
            CorrelationId = outbox.CorrelationId, Estado = 1
        }, alias);
        Assert.True(saved.success, saved.message);
    }

    private static Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>> Prepare(RepositorioCorreo repository, RaEmailOutbox outbox)
        => repository.PrepararEnvioCertificadoAtomicoAsync(outbox, [CertifiedPreparationUnitTests.Evidence(outbox)], "PUBLICADO", 0, "fixture");

    private static async Task Execute(MySqlConnection database, string sql)
    { using var command = new MySqlCommand(sql, database); await command.ExecuteNonQueryAsync(); }

    private static async Task<long> Count(MySqlConnection database, int id)
    { using var command = new MySqlCommand("SELECT COUNT(*) FROM ra_email_evidencia_certificada WHERE id_email_outbox=@id", database); command.Parameters.AddWithValue("@id", id); return Convert.ToInt64(await command.ExecuteScalarAsync()); }

    private static async Task<(string, int)> State(MySqlConnection database, int id)
    {
        using var command = new MySqlCommand("SELECT estado_envio,intento FROM ra_email_outbox WHERE id_email_outbox=@id", database);
        command.Parameters.AddWithValue("@id", id); using var reader = await command.ExecuteReaderAsync(); Assert.True(await reader.ReadAsync());
        return (reader.GetString(0), reader.GetInt32(1));
    }

    private static async Task CompetingProcesses(string connection, RaEmailOutbox outbox)
    {
        var root = FindRoot();
        var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
        var helper = Path.Combine(root, "tests/EmailCertifiedPreparation.Probe/bin", configuration, "net10.0/EmailCertifiedPreparation.Probe.dll");
        Assert.True(File.Exists(helper), "Build the isolated test probe before running the MySQL fixture.");
        var folder = Path.Combine(root, ".local/r/scrum248-tests/" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
        var gate = Path.Combine(folder, "go");
        var paths = Enumerable.Range(0, 2).Select(i => Path.Combine(folder, i + ".json")).ToArray();
        var processes = new List<Process>();
        try
        {
            foreach (var path in paths)
            {
                await File.WriteAllTextAsync(path, JsonSerializer.Serialize(new { Outbox = outbox, Evidence = new[] { CertifiedPreparationUnitTests.Evidence(outbox) }, Gate = gate }));
                var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
                start.ArgumentList.Add(helper); start.ArgumentList.Add(path);
                start.Environment["SCRUM248_MYSQL_CONNECTION"] = connection; start.Environment["SCRUM248_MYSQL_DISPOSABLE"] = "1";
                processes.Add(Process.Start(start)!);
            }
            Assert.Equal(2, processes.Select(p => p.Id).Distinct().Count());
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(35));
            while (paths.Any(p => !File.Exists(p + ".ready")))
            {
                Assert.All(processes, p => Assert.False(p.HasExited, "Preparation child exited before the shared gate."));
                await Task.Delay(20, timeout.Token);
            }
            await File.WriteAllTextAsync(gate, "go");
            var winners = 0;
            foreach (var process in processes)
            {
                await process.WaitForExitAsync(timeout.Token);
                Assert.Equal(0, process.ExitCode);
                using var result = JsonDocument.Parse(await process.StandardOutput.ReadToEndAsync());
                Assert.True(result.RootElement.GetProperty("success").GetBoolean());
                if (result.RootElement.GetProperty("data").GetBoolean()) winners++;
            }
            Assert.Equal(1, winners);
        }
        finally
        {
            foreach (var process in processes)
            { if (!process.HasExited) { process.Kill(); await process.WaitForExitAsync(); } process.Dispose(); }
        }
    }

    private static string FindRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null && !File.Exists(Path.Combine(current.FullName, "DocuArchiCore.csproj"))) current = current.Parent;
        return current?.FullName ?? throw new InvalidOperationException("Test repository root not found.");
    }
}
