using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MySql.Data.MySqlClient;

// Real isolated broker, production consumer/processor and real owned local MySQL. Provider ONLY is simulated.
internal static class Scrum246WorkerBrokerChecks
{
    internal static bool OwnsQueue(string queue, string expected, string metadata, string run)
        => Guid.TryParseExact(run, "N", out _) && queue == expected && queue == "scrum246-worker-" + run && metadata == "SCRUM246/" + run;
    internal static bool OwnsMessage(string id, string correlation, string run, IReadOnlySet<string> attempted)
        => correlation == run && id.StartsWith(run + "-", StringComparison.Ordinal) && attempted.Contains(id);

    public static async Task<int> RunAsync(IConfiguration config, bool execute)
    {
        var run = Guid.NewGuid().ToString("N");
        var queueName = "scrum246-worker-" + run;
        var metadata = "SCRUM246/" + run;
        var checks = new List<object>();
        var attempted = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<(int Id, string Message)>();
        var report = new Dictionary<string, object?> { ["mode"] = execute ? "isolated_worker_broker_checks" : "isolated_worker_broker_plan",
            ["runId"] = run, ["temporaryQueue"] = queueName, ["realBroker"] = true, ["realMySql"] = true,
            ["productionConsumerAndProcessor"] = true, ["providerSimulated"] = true, ["emailsSent"] = 0,
            ["originalQueueMutated"] = false, ["checks"] = checks, ["startedAtUtc"] = DateTime.UtcNow };
        var privateRoot = Path.GetFullPath(".local/email-tests/worker-broker");
        Directory.CreateDirectory(privateRoot);
        var path = Path.Combine(privateRoot, run + ".json");
        var stage = "configuration";
        var creationAttempted = false;
        ServiceBusAdministrationClient? admin = null;
        string? connection = null;
        long mainActiveBefore = -1, mainDlqBefore = -1;
        string? originalFingerprint = null;
        bool success = false;
        void Pass(string name, object? evidence = null)
        {
            checks.Add(new { name, passed = true, evidence });
            Console.WriteLine(JsonSerializer.Serialize(new { check = name, passed = true }));
        }
        static void Require(bool condition, string code) { if (!condition) throw new ProbeFailure(code); }
        try
        {
            Require(File.Exists("DocuArchiCore.csproj") && config.GetValue<bool>("EmailDispatch:Testing:ServiceBusQueueIsolated"), "ISOLATED_ENVIRONMENT_REQUIRED");
            connection = config.GetConnectionString("MySqlConnection_email_local");
            var sql = new MySqlConnectionStringBuilder(connection);
            Require(sql.Database == "email_s246_local" && sql.Port == 33460 && sql.Server == "127.0.0.1", "OWNED_MYSQL_REQUIRED");
            var broker = config["EmailDispatch:Broker:ConnectionString"]!;
            Require(string.IsNullOrWhiteSpace(ServiceBusConnectionStringProperties.Parse(broker).EntityPath), "NAMESPACE_CREDENTIAL_REQUIRED");
            var adminOptions = new ServiceBusAdministrationClientOptions(); adminOptions.Retry.MaxRetries = 0;
            adminOptions.Retry.NetworkTimeout = TimeSpan.FromSeconds(15);
            admin = new ServiceBusAdministrationClient(broker, adminOptions);
            using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            var ct = deadline.Token;
            var main = (await admin.GetQueueRuntimePropertiesAsync(config["EmailDispatch:Broker:QueueName"], ct)).Value;
            mainActiveBefore = main.ActiveMessageCount; mainDlqBefore = main.DeadLetterMessageCount;
            report["originalQueueCountsBefore"] = new { active = mainActiveBefore, dlq = mainDlqBefore };
            originalFingerprint = await Fingerprint(connection!, run, ct);
            report["originalOutboxFingerprintBefore"] = originalFingerprint;
            if (!execute) { report["planReady"] = true; return 0; }
            await File.WriteAllTextAsync(Path.Combine(privateRoot, run + "-ownership.json"), JsonSerializer.Serialize(new { queueName, metadata, run, createdByThisProbe = true }), ct);
            stage = "create_temporary_queue";
            creationAttempted = true;
            await admin.CreateQueueAsync(new CreateQueueOptions(queueName) { UserMetadata = metadata,
                LockDuration = TimeSpan.FromSeconds(10), MaxDeliveryCount = 3, RequiresDuplicateDetection = false,
                DefaultMessageTimeToLive = TimeSpan.FromMinutes(20) }, ct);
            var queue = (await admin.GetQueueAsync(queueName, ct)).Value;
            Require(OwnsQueue(queue.Name, queueName, queue.UserMetadata, run) && queue.MaxDeliveryCount == 3
                && queue.LockDuration == TimeSpan.FromSeconds(10) && !queue.RequiresDuplicateDetection, "REMOTE_QUEUE_OPTIONS_NOT_VERIFIED");
            report["remoteMaxDeliveryCount"] = queue.MaxDeliveryCount;
            report["remoteLockDurationSeconds"] = queue.LockDuration.TotalSeconds;
            Pass("temporary_queue_ownership_limits_and_duplicate_detection_verified");
            var options = Options.Create(new EmailQueueOptions { UseAzureServiceBus = true, ConnectionString = broker, QueueName = queueName,
                MaxRetries = 2, MaxProcessingAttempts = 2, RetryDelaySeconds = 0, PrefetchCount = 1, MaxConcurrentCalls = 1,
                BrokerPrefetchCount = 0, HandlerTimeoutSeconds = 40, MaxAutoLockRenewalSeconds = 50, ShutdownTimeoutSeconds = 15 });
            var dispatch = Options.Create(new EmailDispatchOptions { DefaultDbAlias = "email_local" });
            IRepositorioCorreo Repository() => new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email_local")), NullLogger<RepositorioCorreo>.Instance);
            var provider = new SimulatedProvider();
            var outcomes = new ConcurrentBag<(string Message, int Delivery, string Code)>();
            await using var client = new ServiceBusClient(broker);
            await using var observer = client.CreateReceiver(queueName, new ServiceBusReceiverOptions { PrefetchCount = 0 });
            await using var dlq = client.CreateReceiver(queueName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter, PrefetchCount = 0 });
            await using var publisher = new AzureServiceBusMessageBus(options, NullLogger<AzureServiceBusMessageBus>.Instance);
            async Task Wait(Func<Task<bool>> ready)
            { while (!await ready()) { ct.ThrowIfCancellationRequested(); await Task.Delay(150, ct); } }
            async Task<RaEmailOutbox> Row(int id)
            { var read = await Repository().ObtenerOutboxPorIdAsync(id, "email_local", ct); Require(read.success && read.data is not null, "OUTBOX_READ_FAILED"); return read.data!; }
            async Task<(int Id, string Message)> Register(string suffix)
            {
                var message = run + "-" + suffix;
                var row = new RaEmailOutbox { MessageId = message, CorrelationId = run, CodigoProceso = "TEST", EntidadNegocio = "synthetic_broker_probe",
                    IdEntidadNegocio = message, IdempotencyKey = message, ProveedorEnvio = "AZURE_ACS", TipoEnvio = "NORMAL", EstadoEnvio = "EN_COLA",
                    Estado = 1, FromEmail = "sender@example.invalid", ToEmails = "[]", Subject = "Synthetic broker test - simulated provider only", TextBody = "No real recipient.", CreatedAt = DateTime.UtcNow };
                var saved = await Repository().RegistrarDespachoAtomicoAsync(row,
                    new RaEmailIdempotencia { MessageId = message, CorrelationId = run, IdempotencyKey = message, CodigoProceso = "TEST", EntidadNegocio = "synthetic_broker_probe", IdEntidadNegocio = message, Estado = 1, CreatedAt = DateTime.UtcNow },
                    new RaEmailEstado { MessageId = message, CorrelationId = run, CodigoProceso = "TEST", EntidadNegocio = "synthetic_broker_probe", IdEntidadNegocio = message,
                        ProveedorEnvio = "AZURE_ACS", TipoEnvio = "NORMAL", EstadoEnvio = "EN_COLA", Estado = 1, CreatedAt = DateTime.UtcNow }, "email_local", ct);
                Require(saved.success && saved.data > 0, "OUTBOX_REGISTRATION_FAILED");
                rows.Add((saved.data, message));
                return (saved.data, message);
            }
            async Task Publish((int Id, string Message) item)
            {
                attempted.Add(item.Message);
                await publisher.PublishAsync(new EmailQueueMessageV1 { IdEmailOutbox = item.Id, MessageId = item.Message, CorrelationId = run,
                    CodigoProceso = "TEST", EntidadNegocio = "synthetic_broker_probe", IdEntidadNegocio = item.Message,
                    ProveedorEnvio = "AZURE_ACS", TipoEnvio = "NORMAL", CreatedAtUtc = DateTime.UtcNow }, ct);
            }
            async Task VerifyComplete((int Id, string Message) item, int calls)
            {
                await Wait(async () => (await Row(item.Id)).EstadoEnvio == "ENVIADO");
                await Wait(async () => !(await observer.PeekMessagesAsync(50, cancellationToken: ct)).Any(m => m.MessageId == item.Message));
                Require(provider.Calls.GetValueOrDefault(item.Message) == calls, "PROVIDER_CALL_COUNT_MISMATCH");
                Require(!string.IsNullOrWhiteSpace((await Row(item.Id)).ProviderMessageId), "PROVIDER_ID_NOT_DURABLE");
            }
            async Task<ServiceBusReceivedMessage> ReceiveOwned(ServiceBusReceiver receiver, string expected)
            {
                var received = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(45), ct);
                Require(received is not null, "EXPECTED_MESSAGE_NOT_RECEIVED");
                if (received!.MessageId != expected || !OwnsMessage(received.MessageId, received.CorrelationId, run, attempted))
                { await receiver.AbandonMessageAsync(received, cancellationToken: ct); throw new ProbeFailure("FOREIGN_MESSAGE_NOT_SETTLED"); }
                return received;
            }
            async Task WithConsumer(Func<Task> body, bool disableRenewal = false)
            {
                await using var services = new ServiceCollection().AddScoped<IRepositorioCorreo>(_ => Repository())
                    .AddScoped<IProcesadorMensajeCorreo>(p => new ObservedProcessor(new ProcesadorMensajeCorreo(p.GetRequiredService<IRepositorioCorreo>(), provider, options), outcomes))
                    .BuildServiceProvider();
                var status = new EmailWorkerStatus();
                var logger = new SafeConsumerLogger();
                var overrideClient = disableRenewal ? new NoRenewalClient(broker) : null;
                await using var consumer = new AzureServiceBusEmailConsumer(options, services.GetRequiredService<IServiceScopeFactory>(), logger, dispatch, overrideClient, status);
                using var stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
                var consuming = consumer.ConsumirAsync(stop.Token);
                await Wait(() => Task.FromResult(status.IsRunning));
                try { await body(); }
                finally
                {
                    var timer = Stopwatch.StartNew(); stop.Cancel();
                    await consuming.WaitAsync(TimeSpan.FromSeconds(20));
                    Require(!status.IsRunning, "WORKER_HEALTH_NOT_STOPPED");
                    Pass(disableRenewal ? "forced_lock_loss_consumer_stopped_within_bound" : "production_consumer_stopped_within_bound", new { elapsedMs = timer.ElapsedMilliseconds });
                }
                if (disableRenewal) Require(overrideClient!.RenewalDisabled && logger.BrokerWarnings > 0, "EXPIRED_LOCK_ERROR_NOT_OBSERVED");
                Require(!logger.RawExceptionObserved, "RAW_EXCEPTION_LOGGED");
            }
            stage = "production_consumer_cases";
            await WithConsumer(async () =>
            {
                var good = await Register("success"); await Publish(good); await VerifyComplete(good, 1);
                Pass("success_persisted_in_real_mysql_before_ack");
                await Publish(good);
                await Wait(() => Task.FromResult(outcomes.Any(o => o.Message == good.Message && o.Code == "already_sent")));
                await VerifyComplete(good, 1); Pass("sent_replay_does_not_call_provider_again");
                var retry = await Register("retry"); await Publish(retry); await VerifyComplete(retry, 2);
                Require((await Row(retry.Id)).Intento == 2, "RETRY_BUDGET_NOT_PERSISTED"); Pass("confirmed_transient_retry_then_success");
                var exhausted = await Register("exhaust"); await Publish(exhausted);
                var failed = await ReceiveOwned(dlq, exhausted.Message);
                Require(failed.DeadLetterReason == "provider_rejected" && failed.DeliveryCount >= 2
                    && (await Row(exhausted.Id)).EstadoEnvio == "FALLIDO" && provider.Calls.GetValueOrDefault(exhausted.Message) == 2, "EXHAUSTION_NOT_DURABLE");
                await dlq.CompleteMessageAsync(failed, ct); Pass("processing_budget_exhaustion_persists_failed_before_dlq");
                await Publish(exhausted); var exhaustedReplay = await ReceiveOwned(dlq, exhausted.Message);
                Require(exhaustedReplay.DeadLetterReason == "manual_review_required" && provider.Calls.GetValueOrDefault(exhausted.Message) == 2, "EXHAUSTED_REPLAY_RESET_BUDGET");
                await dlq.CompleteMessageAsync(exhaustedReplay, ct); Pass("broker_republication_does_not_reset_processing_budget");
                var uncertain = await Register("uncertain"); await Publish(uncertain);
                var unknown = await ReceiveOwned(dlq, uncertain.Message);
                Require(unknown.DeadLetterReason == "provider_outcome_unknown" && (await Row(uncertain.Id)).EstadoEnvio == "ENVIO_INCIERTO", "UNCERTAIN_STATE_NOT_DURABLE");
                await dlq.CompleteMessageAsync(unknown, ct);
                await Publish(uncertain); var uncertainReplay = await ReceiveOwned(dlq, uncertain.Message);
                Require(uncertainReplay.DeadLetterReason == "manual_review_required" && provider.Calls.GetValueOrDefault(uncertain.Message) == 1, "UNCERTAIN_EMAIL_RESENT");
                await dlq.CompleteMessageAsync(uncertainReplay, ct); Pass("uncertain_replay_quarantined_without_second_provider_call");
                var renewal = await Register("renew"); await Publish(renewal); await VerifyComplete(renewal, 1);
                Require(provider.Elapsed.GetValueOrDefault(renewal.Message) >= 20_000, "RENEWAL_DELAY_NOT_EXERCISED");
                Pass("automatic_lock_renewal_keeps_ack_valid_beyond_two_lock_windows", new { providerElapsedMs = provider.Elapsed[renewal.Message], lockSeconds = 10 });
            });
            stage = "forced_real_lock_loss";
            await WithConsumer(async () =>
            {
                var lost = await Register("lockloss"); await Publish(lost);
                var redelivery = await ReceiveOwned(dlq, lost.Message);
                Require(redelivery.DeliveryCount >= 2 && redelivery.DeadLetterReason == "manual_review_required"
                    && provider.Calls.GetValueOrDefault(lost.Message) == 1 && (await Row(lost.Id)).EstadoEnvio == "ENVIO_INCIERTO",
                    "EXPIRED_LOCK_CAUSED_RESEND_OR_LOST_QUARANTINE");
                await dlq.CompleteMessageAsync(redelivery, ct);
                Pass("real_lock_expiry_and_redelivery_do_not_resend_uncertain_email", new { deliveryCount = redelivery.DeliveryCount });
            }, disableRenewal: true);
            stage = "native_broker_expiry_and_delivery_limit";
            await using var sender = client.CreateSender(queueName);
            async Task PublishNative(string suffix)
            {
                var id = run + "-" + suffix; attempted.Add(id);
                await sender.SendMessageAsync(new ServiceBusMessage("Synthetic transport-only probe") { MessageId = id, CorrelationId = run }, ct);
            }
            await PublishNative("native-expiry");
            var expired = await ReceiveOwned(observer, run + "-native-expiry");
            var waitForExpiry = expired.LockedUntil.UtcDateTime - DateTime.UtcNow + TimeSpan.FromSeconds(2);
            Require(waitForExpiry > TimeSpan.Zero && waitForExpiry < TimeSpan.FromSeconds(20), "LOCK_EXPIRY_WINDOW_INVALID");
            await Task.Delay(waitForExpiry, ct);
            var lockLost = false;
            try { await observer.CompleteMessageAsync(expired, ct); }
            catch (ServiceBusException error) when (error.Reason == ServiceBusFailureReason.MessageLockLost) { lockLost = true; }
            Require(lockLost, "REAL_MESSAGE_LOCK_LOST_NOT_RETURNED");
            var expiredReplay = await ReceiveOwned(observer, expired.MessageId);
            Require(expiredReplay.DeliveryCount >= 2, "EXPIRED_MESSAGE_NOT_REDELIVERED");
            await observer.CompleteMessageAsync(expiredReplay, ct); Pass("azure_returns_message_lock_lost_and_redelivers_after_expiry");
            await PublishNative("native-limit");
            var counts = new List<int>();
            for (var i = 1; i <= 3; i++)
            {
                var delivery = await ReceiveOwned(observer, run + "-native-limit"); counts.Add(delivery.DeliveryCount);
                await observer.AbandonMessageAsync(delivery, cancellationToken: ct);
            }
            var limit = await ReceiveOwned(dlq, run + "-native-limit");
            Require(counts.SequenceEqual(new[] { 1, 2, 3 }) && limit.DeadLetterReason == "MaxDeliveryCountExceeded", "NATIVE_MAX_DELIVERY_LIMIT_NOT_VERIFIED");
            await dlq.CompleteMessageAsync(limit, ct); Pass("native_max_delivery_count_verified_by_real_delivery_and_dlq", counts);
            var end = (await admin.GetQueueRuntimePropertiesAsync(queueName, ct)).Value;
            Require(end.ActiveMessageCount == 0 && end.DeadLetterMessageCount == 0, "OWNED_QUEUE_NOT_DRAINED");
            Pass("all_probe_messages_settled_and_temporary_queue_drained");
            success = true;
        }
        catch (Exception error)
        {
            report["stage"] = stage;
            report["code"] = error is ProbeFailure controlled ? controlled.Code : "SCRUM246_BROKER_CHECK_FAILED";
            report["diagnostic"] = EmailProviderFailureDiagnostic.FromException(error) with { Stage = stage };
        }
        finally
        {
            if (execute)
            {
                try
                {
                    if (connection is not null && rows.Count > 0) await RemoveOwnedRows(connection, rows, run);
                    report["probeRowsRemoved"] = rows.Count;
                    if (connection is not null && originalFingerprint is not null)
                    {
                        var after = await Fingerprint(connection, run, CancellationToken.None);
                        report["originalOutboxFingerprintAfter"] = after;
                        if (after != originalFingerprint) { success = false; report["originalOutboxesUnchanged"] = false; }
                        else report["originalOutboxesUnchanged"] = true;
                    }
                    if (creationAttempted && admin is not null && (await admin.QueueExistsAsync(queueName)).Value)
                    {
                        var owned = (await admin.GetQueueAsync(queueName)).Value;
                        if (!OwnsQueue(owned.Name, queueName, owned.UserMetadata, run)) throw new ProbeFailure("QUEUE_CLEANUP_OWNERSHIP_MISMATCH");
                        await using var checkClient = new ServiceBusClient(config["EmailDispatch:Broker:ConnectionString"]);
                        await using var active = checkClient.CreateReceiver(queueName);
                        await using var dead = checkClient.CreateReceiver(queueName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter });
                        var activeMessages = await active.PeekMessagesAsync(100);
                        var deadMessages = await dead.PeekMessagesAsync(100);
                        var remaining = (await admin.GetQueueRuntimePropertiesAsync(queueName)).Value;
                        if (remaining.ActiveMessageCount != activeMessages.Count || remaining.DeadLetterMessageCount != deadMessages.Count
                            || remaining.ScheduledMessageCount != 0 || remaining.TransferMessageCount != 0
                            || activeMessages.Concat(deadMessages).Any(m => !OwnsMessage(m.MessageId, m.CorrelationId, run, attempted)))
                            throw new ProbeFailure("FOREIGN_OR_UNVERIFIED_MESSAGES_BLOCK_QUEUE_DELETE");
                        await admin.DeleteQueueAsync(queueName);
                        var deleted = !(await admin.QueueExistsAsync(queueName)).Value;
                        report["ownedTemporaryQueueDeleted"] = deleted;
                        if (!deleted) throw new ProbeFailure("TEMPORARY_QUEUE_DELETE_NOT_VERIFIED");
                    }
                    if (admin is not null && mainActiveBefore >= 0)
                    {
                        var main = (await admin.GetQueueRuntimePropertiesAsync(config["EmailDispatch:Broker:QueueName"])).Value;
                        var unchanged = main.ActiveMessageCount == mainActiveBefore && main.DeadLetterMessageCount == mainDlqBefore;
                        report["originalQueueCountsUnchanged"] = unchanged;
                        if (!unchanged) success = false;
                    }
                }
                catch (Exception cleanup)
                { success = false; report["cleanupCode"] = cleanup is ProbeFailure controlled ? controlled.Code : "OWNED_PROBE_CLEANUP_NOT_VERIFIED"; }
                report["success"] = success;
            }
            report["finishedAtUtc"] = DateTime.UtcNow;
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
        return success ? 0 : 1;
    }

    private static async Task<string> Fingerprint(string connection, string run, CancellationToken ct)
    {
        await using var db = new MySqlConnection(connection); await db.OpenAsync(ct);
        using var query = new MySqlCommand("SELECT id_email_outbox,message_id,estado_envio,intento,COALESCE(provider_message_id,''),cantidad_adjuntos,COALESCE(hash_manifiesto_adjuntos,'') FROM ra_email_outbox WHERE correlation_id<>@run ORDER BY id_email_outbox", db);
        query.Parameters.AddWithValue("@run", run);
        var text = new System.Text.StringBuilder();
        await using var reader = await query.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) for (var i = 0; i < reader.FieldCount; i++) text.Append(reader.GetValue(i)).Append('|');
        return Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text.ToString())));
    }

    private static async Task RemoveOwnedRows(string connection, List<(int Id, string Message)> rows, string run)
    {
        await using var db = new MySqlConnection(connection); await db.OpenAsync(); using var transaction = db.BeginTransaction();
        foreach (var item in rows)
        {
            if (!item.Message.StartsWith(run + "-", StringComparison.Ordinal)) throw new ProbeFailure("ROW_CLEANUP_OWNERSHIP_MISMATCH");
            using var attached = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox_adjunto WHERE id_email_outbox=@id", db, transaction);
            attached.Parameters.AddWithValue("@id", item.Id);
            if (Convert.ToInt64(await attached.ExecuteScalarAsync()) != 0) throw new ProbeFailure("ATTACHMENTS_BLOCK_PROBE_ROW_CLEANUP");
            foreach (var table in new[] { "ra_email_estado", "ra_email_idempotencia", "ra_email_outbox" })
            {
                using var delete = new MySqlCommand("DELETE FROM " + table + " WHERE message_id=@message AND correlation_id=@run", db, transaction);
                delete.Parameters.AddWithValue("@message", item.Message); delete.Parameters.AddWithValue("@run", run);
                await delete.ExecuteNonQueryAsync();
            }
        }
        transaction.Commit();
    }
    private sealed class ProbeFailure : Exception
    {
        public string Code { get; }
        public ProbeFailure(string code) : base(code) { Code = code; }
    }
    private sealed class ObservedProcessor(IProcesadorMensajeCorreo inner, ConcurrentBag<(string Message, int Delivery, string Code)> results) : IProcesadorMensajeCorreo
    {
        public async Task<ResultadoMensajeCorreo> ProcesarAsync(EmailQueueMessageV1 message, int delivery, string alias, CancellationToken ct)
        { var result = await inner.ProcesarAsync(message, delivery, alias, ct); results.Add((message.MessageId, delivery, result.Codigo)); return result; }
    }
    private sealed class SimulatedProvider : IEmailProvider, IEmailProviderResolver
    {
        public string ProviderCode => "AZURE_ACS";
        public readonly ConcurrentDictionary<string, int> Calls = new();
        public readonly ConcurrentDictionary<string, long> Elapsed = new();
        public IEmailProvider Resolve(string code) => code == ProviderCode ? this : throw new ProbeFailure("UNEXPECTED_PROVIDER_CODE");
        public async Task<EmailProviderResult> SendAsync(RaEmailOutbox row, CancellationToken ct)
        {
            var count = Calls.AddOrUpdate(row.MessageId, 1, (_, old) => old + 1);
            var timer = Stopwatch.StartNew();
            if (row.MessageId.EndsWith("-renew", StringComparison.Ordinal)) await Task.Delay(TimeSpan.FromSeconds(22), ct);
            if (row.MessageId.EndsWith("-lockloss", StringComparison.Ordinal)) await Task.Delay(TimeSpan.FromSeconds(15), ct);
            Elapsed[row.MessageId] = timer.ElapsedMilliseconds;
            if (row.MessageId.EndsWith("-uncertain", StringComparison.Ordinal) || row.MessageId.EndsWith("-lockloss", StringComparison.Ordinal)) throw new TimeoutException("Controlled simulated provider uncertainty.");
            var fail = row.MessageId.EndsWith("-exhaust", StringComparison.Ordinal) || row.MessageId.EndsWith("-retry", StringComparison.Ordinal) && count == 1;
            return new(!fail, fail ? null : "simulated-" + row.MessageId);
        }
    }
    private sealed class NoRenewalClient(string connection) : ServiceBusClient(connection)
    {
        public bool RenewalDisabled;
        public override ServiceBusProcessor CreateProcessor(string queueName, ServiceBusProcessorOptions options)
        { options.MaxAutoLockRenewalDuration = TimeSpan.Zero; RenewalDisabled = true; return base.CreateProcessor(queueName, options); }
    }
    private sealed class SafeConsumerLogger : ILogger<AzureServiceBusEmailConsumer>
    {
        public int BrokerWarnings; public bool RawExceptionObserved;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> format)
        { if (exception is not null) RawExceptionObserved = true; if (format(state, exception).Contains("EMAIL_BROKER_PROCESSING_FAILED", StringComparison.Ordinal)) Interlocked.Increment(ref BrokerWarnings); }
    }
}
