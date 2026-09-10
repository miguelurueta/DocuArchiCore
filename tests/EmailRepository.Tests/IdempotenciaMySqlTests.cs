using System.Diagnostics;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using Xunit;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.Services.Service.Email;

public sealed class DockerFactAttribute : FactAttribute
{
    public DockerFactAttribute()
    {
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EMAIL_TEST_MYSQL_CONNECTION")))
            return;
        try
        {
            using var process = Process.Start(new ProcessStartInfo("docker", "info")
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            });
            if (process is null || !process.WaitForExit(3000) || process.ExitCode != 0)
                Skip = "Docker no disponible: se requiere MySQL real en Testcontainers.";
        }
        catch (System.ComponentModel.Win32Exception)
        {
            Skip = "Docker no instalado: se requiere MySQL real en Testcontainers.";
        }
    }
}

public sealed class IdempotenciaMySqlTests
{
    [DockerFact]
    public async Task UniqueConstraintRejectsConcurrentAndInactiveKeys()
    {
        // The override must point to an empty, disposable database (see Run-LocalMySql.ps1).
        var connectionString = Environment.GetEnvironmentVariable("EMAIL_TEST_MYSQL_CONNECTION");
        await using var mysql = string.IsNullOrWhiteSpace(connectionString)
            ? new MySqlBuilder().WithImage("mysql:8.0").Build() : null;
        if (mysql is not null)
        {
            await mysql.StartAsync();
            connectionString = mysql.GetConnectionString();
        }
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        foreach (var file in new[] { "schema.sql", "seed.sql" })
        {
            using var command = new MySqlCommand(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", file)), connection);
            await command.ExecuteNonQueryAsync();
        }
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DbEngine"] = "mysql",
            ["ConnectionStrings:mysqlconnection_email"] = connectionString
        }).Build();
        RepositorioCorreo Repository() => new(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email")),
            NullLogger<RepositorioCorreo>.Instance);
        var inactive = await Repository().ExisteIdempotenciaAsync(" inactive-key ", "email");
        Assert.True(inactive.success);
        Assert.True(inactive.data);
        var duplicate = await Repository().RegistrarIdempotenciaAsync(new()
        {
            IdempotencyKey = "inactive-key", MessageId = "another", CorrelationId = "test"
        }, "email");
        Assert.False(duplicate.success);
        Assert.Equal("EMAIL_IDEMPOTENCY_DUPLICATE", Assert.IsType<AppError>(Assert.Single(duplicate.errors!)).Code);

        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var writes = Enumerable.Range(0, 8).Select(async i =>
        {
            await gate.Task;
            return await Repository().RegistrarIdempotenciaAsync(new()
            {
                IdempotencyKey = " concurrent-key ", MessageId = $"message-{i}", CorrelationId = "test"
            }, "email");
        }).ToArray();
        gate.SetResult();
        var results = await Task.WhenAll(writes);
        Assert.Single(results, r => r.success);
        Assert.All(results.Where(r => !r.success), r =>
            Assert.Equal("EMAIL_IDEMPOTENCY_DUPLICATE", Assert.IsType<AppError>(Assert.Single(r.errors!)).Code));
        using var count = new MySqlCommand("SELECT COUNT(*) FROM ra_email_idempotencia WHERE idempotency_key = 'concurrent-key'", connection);
        Assert.Equal(1L, Convert.ToInt64(await count.ExecuteScalarAsync()));
        await VerifyAtomicServiceAsync(connection, config);
        await VerifyAtomicDispatchAsync(connection, config);
        await VerifyCatalogIntegrityAsync(connection);
    }

    private static async Task VerifyAtomicDispatchAsync(MySqlConnection connection, IConfiguration config)
    {
        RepositorioCorreo Repository() => new(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email")), NullLogger<RepositorioCorreo>.Instance);
        async Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<int>> Register(string key, string id)
        {
            return await Repository().RegistrarDespachoAtomicoAsync(
                new() { MessageId = id, CorrelationId = "dispatch", IdempotencyKey = key, CodigoProceso = "TEST",
                    FromEmail = "sender@example.com", ToEmails = "[]", Subject = "Atomic dispatch", TextBody = "Body" },
                new() { MessageId = id, CorrelationId = "dispatch", IdempotencyKey = key, CodigoProceso = "TEST" },
                new() { MessageId = id, CorrelationId = "dispatch", EstadoEnvio = "EN_COLA", CodigoProceso = "TEST" }, "email");
        }
        async Task Execute(string sql) { using var command = new MySqlCommand(sql, connection); await command.ExecuteNonQueryAsync(); }
        async Task<long> Count(string table, string messageId)
        {
            using var command = new MySqlCommand($"SELECT COUNT(*) FROM {table} WHERE message_id = @id", connection);
            command.Parameters.AddWithValue("@id", messageId);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        await Execute("CREATE TRIGGER reject_initial_state BEFORE INSERT ON ra_email_estado FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Test third insert failure'");
        try
        {
            Assert.False((await Register("dispatch-rollback", "dispatch-failed")).success);
            foreach (var table in new[] { "ra_email_outbox", "ra_email_idempotencia", "ra_email_estado" })
                Assert.Equal(0, await Count(table, "dispatch-failed"));
        }
        finally { await Execute("DROP TRIGGER reject_initial_state"); }
        Assert.True((await Register("dispatch-rollback", "dispatch-ok")).success);
        foreach (var table in new[] { "ra_email_outbox", "ra_email_idempotencia", "ra_email_estado" })
            Assert.Equal(1, await Count(table, "dispatch-ok"));
        var attempts = Enumerable.Range(0, 8).Select(n => Register("dispatch-concurrent", "dispatch-concurrent-" + n));
        var results = await Task.WhenAll(attempts);
        Assert.Single(results, r => r.success);
        Assert.All(results.Where(r => !r.success), r => Assert.Equal("EMAIL_IDEMPOTENCY_DUPLICATE", Assert.IsType<AppError>(Assert.Single(r.errors!)).Code));
    }

    private static async Task VerifyCatalogIntegrityAsync(MySqlConnection connection)
    {
        async Task Execute(string sql)
        {
            using var command = new MySqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        await Execute("INSERT INTO ra_email_estado (message_id, correlation_id, estado_envio, proveedor_envio, tipo_envio) VALUES ('fk-test','fk-test','EN_COLA','AZURE_ACS','NORMAL')");
        await Execute("INSERT INTO ra_email_dlq (message_id, correlation_id, payload, proveedor_envio, tipo_envio) VALUES ('fk-test','fk-test','{}','AZURE_ACS','NORMAL')");
        await Execute("INSERT INTO ra_email_webhook_evento (proveedor_envio, event_id) VALUES ('AZURE_ACS','fk-test')");
        var relations = new[]
        {
            ("ra_email_proceso", "proveedor_envio_defecto", "ra_email_proveedor", "AZURE_ACS"),
            ("ra_email_outbox", "proveedor_envio", "ra_email_proveedor", "AZURE_ACS"),
            ("ra_email_estado", "proveedor_envio", "ra_email_proveedor", "AZURE_ACS"),
            ("ra_email_dlq", "proveedor_envio", "ra_email_proveedor", "AZURE_ACS"),
            ("ra_email_webhook_evento", "proveedor_envio", "ra_email_proveedor", "AZURE_ACS"),
            ("ra_email_proceso", "tipo_envio_defecto", "ra_email_tipo_envio", "NORMAL"),
            ("ra_email_outbox", "tipo_envio", "ra_email_tipo_envio", "NORMAL"),
            ("ra_email_estado", "tipo_envio", "ra_email_tipo_envio", "NORMAL"),
            ("ra_email_dlq", "tipo_envio", "ra_email_tipo_envio", "NORMAL")
        };
        // Identifiers below are fixed test constants, never external input.
        foreach (var (table, column, _, _) in relations)
        {
            var error = await Assert.ThrowsAsync<MySqlException>(() => Execute($"UPDATE {table} SET {column} = 'MISSING_CATALOG'"));
            Assert.Equal(1452, error.Number);
        }
        foreach (var (parent, code) in new[] { ("ra_email_proveedor", "AZURE_ACS"), ("ra_email_tipo_envio", "NORMAL") })
        {
            var error = await Assert.ThrowsAsync<MySqlException>(() => Execute($"DELETE FROM {parent} WHERE codigo = '{code}'"));
            Assert.Equal(1451, error.Number);
            await Execute($"UPDATE {parent} SET codigo = '{code}_RENAMED' WHERE codigo = '{code}'");
            foreach (var (table, column, _, _) in relations.Where(r => r.Item3 == parent))
            {
                using var command = new MySqlCommand($"SELECT COUNT(*) FROM {table} WHERE {column} = @code", connection);
                command.Parameters.AddWithValue("@code", code + "_RENAMED");
                Assert.True(Convert.ToInt64(await command.ExecuteScalarAsync()) > 0, $"Cascade missing: {table}.{column}");
            }
            await Execute($"UPDATE {parent} SET codigo = '{code}' WHERE codigo = '{code}_RENAMED'");
        }
    }

    private static async Task VerifyAtomicServiceAsync(MySqlConnection connection, IConfiguration config)
    {
        ServicioCorreo Service() => new(new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email")),
            NullLogger<RepositorioCorreo>.Instance));
        static SolicitudEnvioCorreoDto Request(string key, string correlation = "original-correlation") => new()
        {
            CodigoProceso = "TEST", EntidadNegocio = "usuarios", IdEntidadNegocio = "42",
            CorrelationId = correlation, IdempotencyKey = key, FromEmail = "sender@example.com",
            To = new[] { new CorreoDestinatarioDto { Email = "recipient@example.com" } },
            Subject = "Prueba", TextBody = "Contenido"
        };
        async Task Execute(string sql)
        {
            using var command = new MySqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        async Task<long> Rows(string table, string key)
        {
            using var command = new MySqlCommand($"SELECT COUNT(*) FROM {table} WHERE idempotency_key = @key", connection);
            command.Parameters.AddWithValue("@key", key);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var attempts = Enumerable.Range(0, 8).Select(async i =>
        {
            await gate.Task;
            return await Service().RegistrarEnvioAsync(Request(" atomic-key ", $"correlation-{i}"), "email");
        }).ToArray();
        gate.SetResult();
        var responses = await Task.WhenAll(attempts);
        Assert.All(responses, r => Assert.True(r.success, r.message));
        var winner = Assert.Single(responses, r => !r.data.FueIdempotente).data;
        Assert.True(winner.IdEmailOutbox > 0);
        Assert.Equal("TEST", winner.CodigoProceso);
        Assert.All(responses, r =>
        {
            Assert.Equal(winner.IdEmailOutbox, r.data.IdEmailOutbox);
            Assert.Equal(winner.MessageId, r.data.MessageId);
            Assert.Equal(winner.CorrelationId, r.data.CorrelationId);
        });
        Assert.Equal(1, await Rows("ra_email_outbox", "atomic-key"));
        Assert.Equal(1, await Rows("ra_email_idempotencia", "atomic-key"));
        await Execute("UPDATE ra_email_outbox SET estado = 0, estado_envio = 'ENVIADO' WHERE idempotency_key = 'atomic-key'");
        await Execute("UPDATE ra_email_idempotencia SET estado = 0 WHERE idempotency_key = 'atomic-key'");
        var replay = await Service().RegistrarEnvioAsync(Request("atomic-key"), "email");
        Assert.True(replay.success, replay.message);
        Assert.True(replay.data.FueIdempotente);
        Assert.Equal("ENVIADO", replay.data.EstadoEnvio);
        Assert.Equal(winner.CorrelationId, replay.data.CorrelationId);
        Assert.Equal(1, await Rows("ra_email_outbox", "atomic-key"));

        var orphan = await Service().RegistrarEnvioAsync(Request("inactive-key"), "email");
        Assert.False(orphan.success);
        Assert.Equal("EMAIL_IDEMPOTENCY_ORPHAN", Assert.IsType<AppError>(Assert.Single(orphan.errors!)).Code);
        Assert.Equal(0, await Rows("ra_email_outbox", "inactive-key"));

        await Execute("CREATE TRIGGER reject_idempotency BEFORE INSERT ON ra_email_idempotencia FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Test rollback'");
        var failure = await Service().RegistrarEnvioAsync(Request("rollback-key"), "email");
        Assert.False(failure.success);
        Assert.Equal("EMAIL_TRANSACTION_FAILED", Assert.IsType<AppError>(Assert.Single(failure.errors!)).Code);
        Assert.Equal(0, await Rows("ra_email_outbox", "rollback-key"));
        Assert.Equal(0, await Rows("ra_email_idempotencia", "rollback-key"));
        await Execute("DROP TRIGGER reject_idempotency");
        Assert.True((await Service().RegistrarEnvioAsync(Request("rollback-key"), "email")).success);

        await Execute("CREATE TRIGGER reject_outbox BEFORE INSERT ON ra_email_outbox FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Test first insert failure'");
        Assert.False((await Service().RegistrarEnvioAsync(Request("first-failure"), "email")).success);
        Assert.Equal(0, await Rows("ra_email_outbox", "first-failure"));
        Assert.Equal(0, await Rows("ra_email_idempotencia", "first-failure"));
        await Execute("DROP TRIGGER reject_outbox");

        await Execute("ALTER TABLE ra_email_idempotencia DROP INDEX uq_email_idempotencia_key");
        var invalidSchema = await Service().RegistrarEnvioAsync(Request("missing-index"), "email");
        Assert.False(invalidSchema.success);
        Assert.Equal("EMAIL_SCHEMA_INVALID", Assert.IsType<AppError>(Assert.Single(invalidSchema.errors!)).Code);
        Assert.Equal(0, await Rows("ra_email_outbox", "missing-index"));
        Assert.Equal(0, await Rows("ra_email_idempotencia", "missing-index"));
        await Execute("ALTER TABLE ra_email_idempotencia ADD UNIQUE KEY uq_email_idempotencia_key (idempotency_key)");
    }
}
