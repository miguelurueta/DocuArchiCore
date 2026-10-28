using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email.Queue;
using MySql.Data.MySqlClient;

internal static class MySqlAzureRecoveryProbe
{
    public static async Task<int> RunAsync(bool localOnly = false)
    {
        var startedAt = DateTime.UtcNow;
        var run = "scrum245-recovery-" + Guid.NewGuid().ToString("N");
        var reportPath = Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM245_AZURE_REPORT") ?? "scrum245-recovery.json");
        var checks = new List<string>();
        var stage = "configuration";
        string? errorCode = null;
        string? reason = null;
        var attemptedPublication = false;
        var removed = false;
        var outboxId = 0;
        string? previousResidualRemoved = null;
        var inspectionCounts = new List<int>();
        try
        {
            var connection = Environment.GetEnvironmentVariable("SCRUM245_AZURE_CONNECTION");
            var queueName = Environment.GetEnvironmentVariable("SCRUM245_AZURE_QUEUE");
            var mysql = Environment.GetEnvironmentVariable("EMAIL_TEST_MYSQL_CONNECTION");
            if (Environment.GetEnvironmentVariable("SCRUM245_MYSQL_ISOLATED") != "1" || string.IsNullOrWhiteSpace(mysql)
                || (!localOnly && (string.IsNullOrWhiteSpace(connection) || string.IsNullOrWhiteSpace(queueName)
                    || Environment.GetEnvironmentVariable("SCRUM245_AZURE_ISOLATED") != "1")))
                throw new ArgumentException();
            var settings = new MySqlConnectionStringBuilder(mysql);
            if (settings.Server != "127.0.0.1" || settings.Port == 3306 || settings.Database != "email_idempotency_test")
                throw new CheckFailure("MYSQL_NOT_DISPOSABLE_LOCAL_INSTANCE");
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(120));
            var ct = deadline.Token;
            await using var client = localOnly ? null : new ServiceBusClient(connection);
            await using var receiver = client?.CreateReceiver(queueName);
            await using var dlq = client?.CreateReceiver(queueName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter });
            stage = "preflight";
            if (!localOnly)
            {
                var existing = await receiver!.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct);
                if ((await dlq!.PeekMessagesAsync(1, fromSequenceNumber: 0, cancellationToken: ct)).Count != 0)
                    throw new CheckFailure("DLQ_NOT_EMPTY");
                if (existing.Count != 0)
                {
                    stage = "cleanup_previous_owned_residual";
                    if (existing.Count != 1 || !File.Exists(reportPath)) throw new CheckFailure("QUEUE_HAS_UNRELATED_MESSAGES");
                    using var previous = JsonDocument.Parse(await File.ReadAllTextAsync(reportPath, ct));
                    var prior = previous.RootElement;
                    var priorId = prior.GetProperty("messageId").GetString();
                    var priorOutbox = prior.GetProperty("outboxId").GetInt32();
                    var payload = JsonSerializer.Deserialize<EmailQueueMessageV1>(existing[0].Body.ToString());
                    if (prior.GetProperty("test").GetString() != "real_mysql_to_azure_outbox_recovery"
                        || !prior.GetProperty("potentialResidualIds").EnumerateArray().Any(x => x.GetString() == priorId)
                        || string.IsNullOrWhiteSpace(priorId) || !priorId.StartsWith("scrum245-recovery-", StringComparison.Ordinal)
                        || priorOutbox <= 0 || existing[0].MessageId != priorId || existing[0].CorrelationId != priorId
                        || payload is null || payload.MessageId != priorId || payload.CorrelationId != priorId
                        || payload.IdEmailOutbox != priorOutbox || payload.ProveedorEnvio != "TEST_ONLY")
                        throw new CheckFailure("PREVIOUS_RESIDUAL_NOT_VERIFIED");
                    var owned = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(15), ct);
                    if (owned is null) throw new CheckFailure("PREVIOUS_RESIDUAL_NOT_RECEIVED");
                    if (owned.MessageId != priorId || owned.CorrelationId != priorId || !string.Equals(owned.Body.ToString(), existing[0].Body.ToString(), StringComparison.Ordinal))
                    {
                        await receiver.AbandonMessageAsync(owned, cancellationToken: ct);
                        throw new CheckFailure("UNRELATED_MESSAGE_RELEASED");
                    }
                    await receiver.CompleteMessageAsync(owned, ct);
                    if ((await receiver.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct)).Count != 0)
                        throw new CheckFailure("QUEUE_NOT_EMPTY_AFTER_OWNED_CLEANUP");
                    previousResidualRemoved = priorId;
                    checks.Add("previous_owned_recovery_residual_verified_and_removed");
                }
                checks.Add("empty_isolated_azure_queue_and_dlq");
            }

            await using var db = new MySqlConnection(mysql);
            await db.OpenAsync(ct);
            if (await db.ExecuteScalarAsync<long>(new CommandDefinition(
                "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE()", cancellationToken: ct)) != 0)
                throw new CheckFailure("DISPOSABLE_DATABASE_NOT_EMPTY");
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root is not null && !File.Exists(Path.Combine(root.FullName, "DocuArchiCore.csproj"))) root = root.Parent;
            if (root is null) throw new CheckFailure("FIXTURE_ROOT_NOT_FOUND");
            stage = "database_fixture";
            foreach (var file in new[] { "empresa-fixture.sql", "schema.sql", "seed.sql" })
            {
                await using var command = new MySqlCommand(await File.ReadAllTextAsync(
                    Path.Combine(root.FullName, "tests/EmailRepository.Tests/Database", file), ct), db);
                await command.ExecuteNonQueryAsync(ct);
            }
            await db.ExecuteAsync(new CommandDefinition(
                "INSERT INTO ra_email_proveedor (codigo, descripcion_proveedor) VALUES ('TEST_ONLY', 'Synthetic recovery probe; no delivery')", cancellationToken: ct));
            checks.Add("real_disposable_mysql_fixture");
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
                ["DbEngine"] = "mysql", ["ConnectionStrings:mysqlconnection_email"] = mysql }).Build();
            RepositorioCorreo Repository() => new(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email")),
                NullLogger<RepositorioCorreo>.Instance);
            stage = "atomic_commit_before_publication";
            var key = "email:empresa:2:" + Guid.NewGuid().ToString("N");
            var saved = await Repository().RegistrarDespachoAtomicoAsync(
                new RaEmailOutbox { MessageId = run, CorrelationId = run, IdempotencyKey = key, CodigoProceso = "TEST",
                    FromEmail = "sender@example.invalid", ToEmails = "[]", Subject = "Synthetic recovery only", TextBody = "No delivery",
                    ProveedorEnvio = "TEST_ONLY", TipoEnvio = "NORMAL", EstadoEnvio = "EN_COLA", Estado = 1 },
                new RaEmailIdempotencia { MessageId = run, CorrelationId = run, IdempotencyKey = key, CodigoProceso = "TEST", Estado = 1 },
                new RaEmailEstado { MessageId = run, CorrelationId = run, CodigoProceso = "TEST", EstadoEnvio = "EN_COLA",
                    ProveedorEnvio = "TEST_ONLY", TipoEnvio = "NORMAL", Estado = 1 }, "email", ct);
            if (!saved.success || saved.data <= 0) throw new CheckFailure("ATOMIC_COMMIT_NOT_CONFIRMED");
            outboxId = saved.data;
            foreach (var table in new[] { "ra_email_outbox", "ra_email_idempotencia", "ra_email_estado" })
            {
                var count = await db.ExecuteScalarAsync<long>(new CommandDefinition(
                    $"SELECT COUNT(*) FROM {table} WHERE message_id = @message", new { message = run }, cancellationToken: ct));
                if (count != 1) throw new CheckFailure("ATOMIC_ENTITY_COUNT_MISMATCH");
            }
            checks.Add("three_entities_committed_without_initial_publication");
            var options = Options.Create(new EmailQueueOptions { UseAzureServiceBus = !localOnly, ConnectionString = connection,
                QueueName = queueName ?? "", MaxRetries = 2, RetryDelaySeconds = 0, RecoveryStaleAfterSeconds = 900 });
            var memory = new RecordingBus();
            await using var azureBus = localOnly ? null : new AzureServiceBusMessageBus(options, NullLogger<AzureServiceBusMessageBus>.Instance);
            IMessageBus bus = azureBus is null ? memory : azureBus;
            var publisher = new ServicioColaCorreo(bus, NullLogger<ServicioColaCorreo>.Instance);
            EmailOutboxRecoveryService Recovery() => new(Repository(), publisher, options, NullLogger<EmailOutboxRecoveryService>.Instance, Options.Create(new MiApp.Services.Service.Email.EmailDispatchOptions { DefaultDbAlias = "email" }));
            stage = "fresh_outbox_not_recovered";
            if (await Recovery().RecuperarAsync("email", ct) != 0) throw new CheckFailure("FRESH_OUTBOX_WAS_RECOVERED");
            checks.Add("fresh_committed_outbox_waits_for_expiry");
            // Deterministically simulate elapsed lease time only in this disposable fixture.
            await db.ExecuteAsync(new CommandDefinition(
                "UPDATE ra_email_outbox SET created_at = UTC_TIMESTAMP() - INTERVAL 1 HOUR, last_attempt_at = UTC_TIMESTAMP() - INTERVAL 1 HOUR WHERE id_email_outbox = @id AND message_id = @message",
                new { id = outboxId, message = run }, cancellationToken: ct));
            stage = "recover_committed_outbox";
            attemptedPublication = true;
            if (await Recovery().RecuperarAsync("email", ct) != 1) throw new CheckFailure("RECOVERY_NOT_CONFIRMED");
            var stored = await Repository().ObtenerOutboxPorIdAsync(outboxId, "email", ct);
            if (!stored.success || stored.data?.EstadoEnvio != "PUBLICADO" || stored.data.Intento != 1)
                throw new CheckFailure("PUBLISHED_STATE_NOT_CONFIRMED");
            checks.Add("real_recovery_reserves_publishes_and_persists_published");
            async Task VerifySingleMessage()
            {
                var payloads = localOnly ? memory.Messages.ToArray()
                    : (await receiver!.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct)).Select(m => {
                        if (m.MessageId != run || m.CorrelationId != run) throw new CheckFailure("UNEXPECTED_AZURE_ENVELOPE");
                        return JsonSerializer.Deserialize<EmailQueueMessageV1>(m.Body.ToString())!;
                    }).ToArray();
                inspectionCounts.Add(payloads.Length);
                if (payloads.Length != 1 || payloads[0].MessageId != run || payloads[0].CorrelationId != run
                    || payloads[0].IdEmailOutbox != outboxId) throw new CheckFailure("RECOVERED_ENVELOPE_NOT_VERIFIED");
            }
            await VerifySingleMessage();
            checks.Add(localOnly ? "local_envelope_matches_persisted_identifiers" : "azure_envelope_matches_real_mysql_outbox");
            stage = "second_recovery_does_not_duplicate";
            if (await Recovery().RecuperarAsync("email", ct) != 0) throw new CheckFailure("SECOND_RECOVERY_REPUBLISHED");
            await VerifySingleMessage();
            checks.Add("second_recovery_does_not_republish");
            if (!localOnly)
            {
                stage = "cleanup_owned_message";
                var received = await receiver!.ReceiveMessageAsync(TimeSpan.FromSeconds(15), ct);
                if (received is null) throw new CheckFailure("OWNED_MESSAGE_NOT_RECEIVED");
                if (received.MessageId != run)
                {
                    await receiver.AbandonMessageAsync(received, cancellationToken: ct);
                    throw new CheckFailure("UNRELATED_MESSAGE_RELEASED");
                }
                await receiver.CompleteMessageAsync(received, ct);
                if ((await receiver.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct)).Any(m => m.MessageId == run))
                    throw new CheckFailure("CLEANUP_NOT_VERIFIED");
                removed = true;
                checks.Add("owned_azure_message_removed");
            }
            stage = "completed";
        }
        catch (CheckFailure ex) { errorCode = ex.Code; }
        catch (ServiceBusException ex) { errorCode = "AZURE_SERVICE_BUS_ERROR"; reason = ex.Reason.ToString(); }
        catch (MySqlException ex) { errorCode = "MYSQL_PROBE_ERROR"; reason = ex.Number.ToString(); }
        catch (OperationCanceledException) { errorCode = "RECOVERY_PROBE_TIMEOUT"; }
        catch (ArgumentException) { errorCode = "RECOVERY_PROBE_CONFIGURATION_INVALID"; }
        catch (Exception) { errorCode = "RECOVERY_PROBE_FAILED"; }
        finally
        {
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
            await File.WriteAllTextAsync(reportPath, JsonSerializer.Serialize(new {
                issue = "SCRUM-245", test = localOnly ? "real_mysql_recovery_local_bus" : "real_mysql_to_azure_outbox_recovery",
                startedAt, finishedAt = DateTime.UtcNow, stage, success = errorCode is null, errorCode, failureReason = reason,
                messageId = run, correlationId = run, outboxId, checks, realMySql = true, realRepository = true,
                realRecoveryService = true, realBroker = !localOnly, fixtureAgeAdjusted = true, workerStarted = false,
                emailSentByProbe = false, messageRemoved = removed, previousResidualRemoved, peekFromSequenceNumber = 0, inspectionCounts,
                potentialResidualIds = !localOnly && attemptedPublication && !removed ? new[] { run } : Array.Empty<string>(),
                limitation = "Simulates a commit-to-publication interruption and elapsed time in a disposable fixture; does not kill a live process, authenticate HTTP, invoke a provider or verify provider idempotency/heartbeat."
            }, new JsonSerializerOptions { WriteIndented = true }));
            foreach (var check in checks) Console.WriteLine("PASS: " + check);
            Console.WriteLine($"Etapa: {stage}; codigo: {errorCode ?? "OK"}.");
        }
        return errorCode is null ? 0 : 1;
    }

    private sealed class CheckFailure(string code) : Exception { public string Code { get; } = code; }
    private sealed class RecordingBus : IMessageBus
    {
        internal List<EmailQueueMessageV1> Messages { get; } = [];
        public Task PublishAsync<T>(T message, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); Messages.Add((EmailQueueMessageV1)(object)message!); return Task.CompletedTask; }
        public Task AckAsync(string messageId, CancellationToken ct) => throw new NotSupportedException();
        public Task NackAsync(string messageId, CancellationToken ct) => throw new NotSupportedException();
    }
}
