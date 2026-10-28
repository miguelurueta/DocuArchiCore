using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Services.Service.Email.Queue;

internal static class BrokerLifecycleProbe
{
    public static async Task<int> RunAsync()
    {
        var reportPath = Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM245_AZURE_REPORT")
            ?? "scrum245-azure-lifecycle.json");
        var started = DateTime.UtcNow;
        var run = $"scrum245-lifecycle-{Guid.NewGuid():N}";
        var checks = new List<string>();
        var publishedIds = new List<string>();
        var removedIds = new List<string>();
        var stage = "configuration";
        string? errorCode = null;
        string? reason = null;
        try
        {
            var connection = Environment.GetEnvironmentVariable("SCRUM245_AZURE_CONNECTION");
            var queue = Environment.GetEnvironmentVariable("SCRUM245_AZURE_QUEUE");
            if (string.IsNullOrWhiteSpace(connection) || string.IsNullOrWhiteSpace(queue)
                || Environment.GetEnvironmentVariable("SCRUM245_AZURE_ISOLATED") != "1")
                throw new ArgumentException();
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(120));
            var ct = deadline.Token;
            await using var client = new ServiceBusClient(connection);
            await using var receiver = client.CreateReceiver(queue, new ServiceBusReceiverOptions { PrefetchCount = 0 });
            await using var dlq = client.CreateReceiver(queue, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter, PrefetchCount = 0 });

            // Only the exact previous smoke probe is eligible for cleanup.
            string? previousId = null;
            var previousReport = Path.Combine(Path.GetDirectoryName(reportPath)!, "scrum245-azure-probe-latest.json");
            if (File.Exists(previousReport))
            {
                using var doc = JsonDocument.Parse(await File.ReadAllTextAsync(previousReport, ct));
                if (doc.RootElement.GetProperty("success").GetBoolean())
                    previousId = doc.RootElement.GetProperty("messageId").GetString();
            }
            stage = "preflight";
            var existing = await receiver.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct);
            if (existing.Any(x => x.MessageId != previousId || !IsSynthetic(x))
                || existing.Count > 1 || (await dlq.PeekMessagesAsync(1, fromSequenceNumber: 0, cancellationToken: ct)).Count != 0)
                throw new ProbeFailure("QUEUE_NOT_ISOLATED_OR_DLQ_NOT_EMPTY");
            if (existing.Count == 1)
            {
                var old = await ReceiveExpected(receiver, previousId!, ct);
                if (!IsSynthetic(old)) throw new ProbeFailure("PREVIOUS_PROBE_CONTENT_MISMATCH");
                await receiver.CompleteMessageAsync(old, ct);
                removedIds.Add(old.MessageId);
                checks.Add("previous_synthetic_probe_removed");
            }
            checks.Add("isolated_queue_preflight");

            var options = new EmailQueueOptions { UseAzureServiceBus = true, ConnectionString = connection,
                QueueName = queue, MaxRetries = 2, RetryDelaySeconds = 0 };
            await using var bus = new AzureServiceBusMessageBus(Options.Create(options), NullLogger<AzureServiceBusMessageBus>.Instance);
            async Task Publish(string id)
            {
                // Track before attempting send: a timeout can have an ambiguous outcome.
                publishedIds.Add(id);
                await bus.PublishAsync(new EmailQueueMessageV1 { IdEmailOutbox = 0, MessageId = id,
                    CorrelationId = run, CodigoProceso = "SCRUM245_TRANSPORT_PROBE", EntidadNegocio = "TEST_ONLY",
                    IdEntidadNegocio = run, ProveedorEnvio = "TEST_ONLY", TipoEnvio = "TEST_ONLY" }, ct);
            }
            async Task AssertGone(ServiceBusReceiver source, string id)
            {
                if ((await source.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct)).Any(x => x.MessageId == id))
                    throw new ProbeFailure("SETTLED_MESSAGE_STILL_VISIBLE");
            }

            stage = "ack";
            var ackId = run + "-ack";
            await Publish(ackId);
            var ack = await ReceiveExpected(receiver, ackId, ct);
            if (ack.CorrelationId != run) throw new ProbeFailure("CORRELATION_MISMATCH");
            await receiver.CompleteMessageAsync(ack, ct);
            removedIds.Add(ackId);
            await AssertGone(receiver, ackId);
            checks.Add("receive_and_complete_ack");

            stage = "retry";
            var retryId = run + "-retry";
            await Publish(retryId);
            var first = await ReceiveExpected(receiver, retryId, ct);
            var deliveryCount = first.DeliveryCount;
            await receiver.AbandonMessageAsync(first, cancellationToken: ct);
            var retry = await ReceiveExpected(receiver, retryId, ct);
            if (retry.DeliveryCount <= deliveryCount || retry.CorrelationId != run)
                throw new ProbeFailure("REDELIVERY_NOT_VERIFIED");
            await receiver.CompleteMessageAsync(retry, ct);
            removedIds.Add(retryId);
            await AssertGone(receiver, retryId);
            checks.Add("abandon_and_redelivery_with_incremented_count");

            stage = "dlq";
            var deadId = run + "-dlq";
            await Publish(deadId);
            var poison = await ReceiveExpected(receiver, deadId, ct);
            await receiver.DeadLetterMessageAsync(poison, "SCRUM245_TEST_POISON", "Synthetic transport probe only.", ct);
            var dead = await ReceiveExpected(dlq, deadId, ct);
            if (dead.DeadLetterReason != "SCRUM245_TEST_POISON" || dead.CorrelationId != run)
                throw new ProbeFailure("DEAD_LETTER_NOT_VERIFIED");
            await dlq.CompleteMessageAsync(dead, ct);
            removedIds.Add(deadId);
            await AssertGone(dlq, deadId);
            checks.Add("explicit_dead_letter_observed_and_removed");
            stage = "completed";
        }
        catch (ProbeFailure ex) { errorCode = ex.Code; }
        catch (ServiceBusException ex) { errorCode = "AZURE_SERVICE_BUS_ERROR"; reason = ex.Reason.ToString(); }
        catch (UnauthorizedAccessException) { errorCode = "AZURE_ACCESS_DENIED"; }
        catch (OperationCanceledException) { errorCode = "AZURE_LIFECYCLE_TIMEOUT"; }
        catch (ArgumentException) { errorCode = "AZURE_PROBE_CONFIGURATION_INVALID"; }
        catch (Exception) { errorCode = "AZURE_LIFECYCLE_FAILED"; }
        finally
        {
            var report = new { issue = "SCRUM-245", test = "broker_lifecycle_only", startedAt = started,
                finishedAt = DateTime.UtcNow, runId = run, success = errorCode is null, stage, checks, errorCode, failureReason = reason,
                attemptedMessageIds = publishedIds, removedMessageIds = removedIds,
                potentialResidualIds = publishedIds.Except(removedIds).ToArray(),
                workerStarted = false, databaseUsed = false, emailSentByProbe = false,
                limitation = "Tests SDK settlement and broker redelivery; not the production consumer, configured retry exhaustion, automatic DLQ, Outbox recovery, HTTP authentication or provider delivery." };
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
            await File.WriteAllTextAsync(reportPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
            foreach (var check in checks) Console.WriteLine($"PASS: {check}");
            Console.WriteLine($"Etapa: {stage}; codigo: {errorCode ?? "OK"}.");
            Console.WriteLine("Solo se retiran mensajes sinteticos identificados. Revisar residuos en el reporte si falla.");
        }
        return errorCode is null ? 0 : 1;
    }

    private static bool IsSynthetic(ServiceBusReceivedMessage message)
    {
        try
        {
            var value = JsonSerializer.Deserialize<EmailQueueMessageV1>(message.Body.ToString());
            return value is { IdEmailOutbox: 0, CodigoProceso: "SCRUM245_TRANSPORT_PROBE", ProveedorEnvio: "TEST_ONLY" }
                && value.MessageId == message.MessageId && message.MessageId.StartsWith("scrum245-probe-", StringComparison.Ordinal);
        }
        catch (JsonException) { return false; }
    }

    private static async Task<ServiceBusReceivedMessage> ReceiveExpected(ServiceBusReceiver receiver, string id, CancellationToken ct)
    {
        var message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(15), ct);
        if (message is null) throw new ProbeFailure("EXPECTED_MESSAGE_NOT_RECEIVED");
        if (message.MessageId == id) return message;
        // A queue cannot filter receive by MessageId. Never settle an unrelated message.
        await receiver.AbandonMessageAsync(message, cancellationToken: ct);
        throw new ProbeFailure("UNEXPECTED_MESSAGE_RECEIVED_AND_RELEASED");
    }

    private sealed class ProbeFailure(string code) : Exception
    {
        public string Code { get; } = code;
    }
}
