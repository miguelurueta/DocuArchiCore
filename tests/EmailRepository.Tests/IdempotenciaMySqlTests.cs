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
        if (Environment.GetEnvironmentVariable("EMAIL_TEST_DISABLE_DOCKER") == "1")
        {
            Skip = "MySQL/Docker deshabilitado explicitamente para validar la copia limpia sin acceso a bases.";
            return;
        }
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
        foreach (var file in new[] { "empresa-fixture.sql", "schema.sql", "seed.sql" })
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
        await EmailAttachmentMySqlAssertions.VerifyAsync(connection, Repository());
        await Scrum246MySqlAssertions.VerifyAsync(Repository);
        var inactive = await Repository().ExisteIdempotenciaAsync(" inactive-key ", "email");
        Assert.True(inactive.success);
        Assert.True(inactive.data);
        var duplicate = await Repository().RegistrarIdempotenciaAsync(new()
        {
            IdempotencyKey = "inactive-key", MessageId = "another", CorrelationId = "test"
        }, "email");
        Assert.False(duplicate.success);
        Assert.Equal("EMAIL_IDEMPOTENCY_DUPLICATE", Assert.IsAssignableFrom<AppError>(Assert.Single(duplicate.errors!)).Code);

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
            Assert.Equal("EMAIL_IDEMPOTENCY_DUPLICATE", Assert.IsAssignableFrom<AppError>(Assert.Single(r.errors!)).Code));
        using var count = new MySqlCommand("SELECT COUNT(*) FROM ra_email_idempotencia WHERE idempotency_key = 'concurrent-key'", connection);
        Assert.Equal(1L, Convert.ToInt64(await count.ExecuteScalarAsync()));
        await VerifyAtomicServiceAsync(connection, config);
        await VerifyAtomicDispatchAsync(connection, config);
        await VerifyCatalogIntegrityAsync(connection);
        await VerifyCompanySendersAsync(connection, Repository());
        await VerifyRecoveryClaimConcurrencyAsync(connection, config);
        await VerifyExpiredSendingQuarantineAsync(connection, config);
    }

    private static async Task VerifyCompanySendersAsync(MySqlConnection connection, RepositorioCorreo repository)
    {
        async Task Execute(string sql) { using var cmd = new MySqlCommand(sql, connection); await cmd.ExecuteNonQueryAsync(); }
        var configured = await repository.ObtenerRemitentesEmpresaAsync(2, null, "email");
        Assert.True(configured.success);
        var sender = Assert.Single(configured.data);
        Assert.Equal("notificaciones@empresa.com", sender.FromEmail);
        Assert.Equal("Notificaciones de la empresa", sender.NombreRemitente);
        Assert.Equal(2, sender.IdEmpresa);
        Assert.Equal("admin", sender.CreadoPor);
        Assert.True(sender.FechaCreacion > DateTime.MinValue);
        Assert.Null(sender.FechaActualizacion);
        Assert.Empty((await repository.ObtenerRemitentesEmpresaAsync(3, sender.FromEmail, "email")).data);
        // Controller -> service -> real repository/MySQL -> publisher, without external delivery.
        var bus = new MiApp.Services.Service.Email.Queue.MessageBus();
        var queue = new MiApp.Services.Service.Email.Queue.ServicioColaCorreo(bus,
            NullLogger<MiApp.Services.Service.Email.Queue.ServicioColaCorreo>.Instance);
        var dispatch = new ServicioDespachoCorreo(repository, queue, new IdempotencyKeyFactory(),
            Microsoft.Extensions.Options.Options.Create(new EmailDispatchOptions { DefaultDbAlias = "email" }), NullLogger<ServicioDespachoCorreo>.Instance);
        var claims = new Moq.Mock<MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias")).Returns(new MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ClaimValidationResult<string> { Success = true, ClaimValue = "email" });
        claims.Setup(c => c.ValidateClaim<string>("emp")).Returns(new MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ClaimValidationResult<string> { Success = true, ClaimValue = "2" });
        var controller = new DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo(dispatch, claims.Object,
            NullLogger<DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo>.Instance) {
            ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext() } };
        var request = new SolicitudEnvioCorreoDto { CodigoProceso = "TEST", EntidadNegocio = "test", IdEntidadNegocio = "sender-flow",
            CorrelationId = "sender-flow", IdempotencyKey = "sender-flow", To = [new() { Email = "recipient@example.com" }],
            Subject = "Sender integration", TextBody = "Test", FromName = "Ignored client name" };
        var http = await controller.EnviarAsync(request, default);
        var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(http.Result);
        var response = Assert.IsType<MiApp.DTOs.DTOs.Utilidades.AppResponses<RespuestaEnvioCorreoDto>>(ok.Value);
        var outbox = await repository.ObtenerOutboxPorMessageIdAsync(response.data.MessageId, "email");
        Assert.True(outbox.success);
        Assert.Equal(sender.FromEmail, outbox.data!.FromEmail);
        Assert.Equal(sender.NombreRemitente, outbox.data.FromName);
        var replay = await controller.EnviarAsync(request, default);
        var repeated = Assert.IsType<MiApp.DTOs.DTOs.Utilidades.AppResponses<RespuestaEnvioCorreoDto>>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(replay.Result).Value);
        Assert.True(repeated.data.FueIdempotente);
        Assert.Equal(response.data.MessageId, repeated.data.MessageId);

        await Execute("INSERT INTO ra_email_configuracion_empresa (id_empresa, from_email, estado) VALUES (2, 'inactive@example.com', 0), (2, 'second@example.com', 1)");
        Assert.Empty((await repository.ObtenerRemitentesEmpresaAsync(2, "inactive@example.com", "email")).data);
        Assert.Equal(2, (await repository.ObtenerRemitentesEmpresaAsync(2, null, "email")).data.Count);
        Assert.Single((await repository.ObtenerRemitentesEmpresaAsync(2, "second@example.com", "email")).data);
        await Assert.ThrowsAsync<MySqlException>(() => Execute("INSERT INTO ra_email_configuracion_empresa (id_empresa, from_email) VALUES (999, 'missing@example.com')"));
        await Assert.ThrowsAsync<MySqlException>(() => Execute("INSERT INTO ra_email_configuracion_empresa (id_empresa, from_email) VALUES (2, 'notificaciones@empresa.com')"));
        await Assert.ThrowsAsync<MySqlException>(() => Execute("DELETE FROM empresa_gestion_documental WHERE ID_EMPRESA = 2"));
        await Execute("UPDATE empresa_gestion_documental SET ID_EMPRESA = 4 WHERE ID_EMPRESA = 2");
        Assert.Equal(2, (await repository.ObtenerRemitentesEmpresaAsync(4, null, "email")).data.Count);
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
        Assert.All(results.Where(r => !r.success), r => Assert.Equal("EMAIL_IDEMPOTENCY_DUPLICATE", Assert.IsAssignableFrom<AppError>(Assert.Single(r.errors!)).Code));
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
        Assert.Equal("EMAIL_IDEMPOTENCY_ORPHAN", Assert.IsAssignableFrom<AppError>(Assert.Single(orphan.errors!)).Code);
        Assert.Equal(0, await Rows("ra_email_outbox", "inactive-key"));

        await Execute("CREATE TRIGGER reject_idempotency BEFORE INSERT ON ra_email_idempotencia FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Test rollback'");
        var failure = await Service().RegistrarEnvioAsync(Request("rollback-key"), "email");
        Assert.False(failure.success);
        Assert.Equal("EMAIL_TRANSACTION_FAILED", Assert.IsAssignableFrom<AppError>(Assert.Single(failure.errors!)).Code);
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
        Assert.Equal("EMAIL_SCHEMA_INVALID", Assert.IsAssignableFrom<AppError>(Assert.Single(invalidSchema.errors!)).Code);
        Assert.Equal(0, await Rows("ra_email_outbox", "missing-index"));
        Assert.Equal(0, await Rows("ra_email_idempotencia", "missing-index"));
        await Execute("ALTER TABLE ra_email_idempotencia ADD UNIQUE KEY uq_email_idempotencia_key (idempotency_key)");
    }
    private static async Task VerifyRecoveryClaimConcurrencyAsync(MySqlConnection connection, IConfiguration config)
    {
        const string message = "recovery-atomic-claim";
        using (var insert = new MySqlCommand("INSERT INTO ra_email_outbox (message_id, correlation_id, from_email, to_emails, subject, created_at) VALUES ('recovery-atomic-claim','recovery-atomic-claim','test@example.invalid','[]','recovery',UTC_TIMESTAMP() - INTERVAL 1 HOUR)", connection))
            await insert.ExecuteNonQueryAsync();
        int id;
        using (var select = new MySqlCommand("SELECT id_email_outbox FROM ra_email_outbox WHERE message_id = 'recovery-atomic-claim'", connection))
            id = Convert.ToInt32(await select.ExecuteScalarAsync());
        RepositorioCorreo Repository() => new(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email")), NullLogger<RepositorioCorreo>.Instance);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var contenders = Enumerable.Range(0, 8).Select(async _ => {
            await gate.Task;
            return await Repository().ActualizarEstadoOutboxCondicionalAsync(new MiApp.Models.Models.Email.RaEmailOutbox {
                IdEmailOutbox = id, MessageId = message, CorrelationId = message, EstadoEnvio = "PUBLICANDO", Intento = 1,
                LastAttemptAt = DateTime.UtcNow }, "EN_COLA", 0, "email");
        }).ToArray();
        gate.SetResult();
        var claims = await Task.WhenAll(contenders);
        Assert.All(claims, result => Assert.True(result.success));
        Assert.Single(claims, result => result.data);
        var sent = await Repository().ActualizarEstadoOutboxCondicionalAsync(new MiApp.Models.Models.Email.RaEmailOutbox {
            IdEmailOutbox = id, EstadoEnvio = "ENVIADO", Intento = 2, LastAttemptAt = DateTime.UtcNow }, "PUBLICANDO", 1, "email");
        Assert.True(sent.success && sent.data);
        var stalePublisher = await Repository().ActualizarEstadoOutboxCondicionalAsync(new MiApp.Models.Models.Email.RaEmailOutbox {
            IdEmailOutbox = id, EstadoEnvio = "PUBLICADO", Intento = 1 }, "PUBLICANDO", 1, "email");
        Assert.True(stalePublisher.success); Assert.False(stalePublisher.data);
        var final = await Repository().ObtenerOutboxPorIdAsync(id, "email");
        Assert.Equal("ENVIADO", final.data!.EstadoEnvio);
    }

    private static async Task VerifyExpiredSendingQuarantineAsync(MySqlConnection connection, IConfiguration config)
    {
        using (var insert = new MySqlCommand("INSERT INTO ra_email_outbox (message_id, correlation_id, from_email, to_emails, subject, estado_envio, intento, last_attempt_at, created_at) VALUES ('uncertain-recovery-mysql','uncertain-recovery-mysql','test@example.invalid','[]','uncertain outcome','ENVIANDO',1,UTC_TIMESTAMP() - INTERVAL 1 HOUR,UTC_TIMESTAMP() - INTERVAL 1 HOUR)", connection))
            await insert.ExecuteNonQueryAsync();
        int id;
        using (var query = new MySqlCommand("SELECT id_email_outbox FROM ra_email_outbox WHERE message_id = 'uncertain-recovery-mysql'", connection))
            id = Convert.ToInt32(await query.ExecuteScalarAsync());
        var repository = new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email")), NullLogger<RepositorioCorreo>.Instance);
        var queue = new Moq.Mock<MiApp.Services.Service.Email.Queue.IServicioColaCorreo>(Moq.MockBehavior.Strict);
        queue.Setup(q => q.PublicarAsync(Moq.It.IsAny<MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1>(), Moq.It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var recovery = new MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService(repository, queue.Object,
            Microsoft.Extensions.Options.Options.Create(new MiApp.Services.Service.Email.Queue.EmailQueueOptions()),
            NullLogger<MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService>.Instance, Microsoft.Extensions.Options.Options.Create(new EmailDispatchOptions { DefaultDbAlias = "email" }));
        // This fixture contains other pending rows from earlier integration scenarios.
        // Only the expired in-flight record must be quarantined without publication.
        await recovery.RecuperarAsync("email", default);
        queue.Verify(q => q.PublicarAsync(Moq.It.Is<MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1>(m => m.MessageId == "uncertain-recovery-mysql"), Moq.It.IsAny<CancellationToken>()), Moq.Times.Never);
        var quarantined = await repository.ObtenerOutboxPorIdAsync(id, "email");
        Assert.Equal("ENVIO_INCIERTO", quarantined.data!.EstadoEnvio);
        Assert.Equal(2, quarantined.data.Intento);
        Assert.Equal("EMAIL_RECOVERY_INFLIGHT_UNCERTAIN", quarantined.data.ErrorCode);
        var lateProvider = await repository.ActualizarEstadoOutboxCondicionalAsync(new MiApp.Models.Models.Email.RaEmailOutbox {
            IdEmailOutbox = id, EstadoEnvio = "ENVIADO", Intento = 1, ProviderMessageId = "late-result" }, "ENVIANDO", 1, "email");
        Assert.True(lateProvider.success); Assert.False(lateProvider.data);
        Assert.Equal("ENVIO_INCIERTO", (await repository.ObtenerOutboxPorIdAsync(id, "email")).data!.EstadoEnvio);
    }

}
