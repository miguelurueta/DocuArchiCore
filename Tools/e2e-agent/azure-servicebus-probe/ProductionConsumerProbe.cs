using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;

internal static class ProductionConsumerProbe
{
    public static async Task<int> RunAsync()
    {
        var run = "scrum245-consumer-" + Guid.NewGuid().ToString("N");
        var reportPath = Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM245_AZURE_REPORT") ?? "scrum245-consumer.json");
        var checks = new List<string>();
        var ids = new List<string>();
        var removed = new List<string>();
        var stage = "configuration";
        string? errorCode = null;
        string? reason = null;
        var startedAt = DateTime.UtcNow;
        try
        {
            var connection = Environment.GetEnvironmentVariable("SCRUM245_AZURE_CONNECTION");
            var queue = Environment.GetEnvironmentVariable("SCRUM245_AZURE_QUEUE");
            if (string.IsNullOrWhiteSpace(connection) || string.IsNullOrWhiteSpace(queue)
                || Environment.GetEnvironmentVariable("SCRUM245_AZURE_ISOLATED") != "1") throw new ArgumentException();
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(120));
            var ct = deadline.Token;
            await using var client = new ServiceBusClient(connection);
            await using var observer = client.CreateReceiver(queue);
            await using var dlq = client.CreateReceiver(queue, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter });
            stage = "preflight";
            if ((await observer.PeekMessagesAsync(1, fromSequenceNumber: 0, cancellationToken: ct)).Count != 0
                || (await dlq.PeekMessagesAsync(1, fromSequenceNumber: 0, cancellationToken: ct)).Count != 0)
                throw new InvalidOperationException("QUEUE_NOT_EMPTY");
            checks.Add("empty_isolated_queue_and_dlq");

            var repository = DispatchProxy.Create<IRepositorioCorreo, ProbeOutboxRepository>();
            var state = (ProbeOutboxRepository)repository;
            var provider = new ProbeEmailProvider();
            var options = Options.Create(new EmailQueueOptions { UseAzureServiceBus = true, ConnectionString = connection,
                QueueName = queue, MaxRetries = 2, RetryDelaySeconds = 0, PrefetchCount = 1 });
            await using var scopedHandlers = new ServiceCollection()
                .AddScoped<IProcesadorMensajeCorreo>(_ => new ProcesadorMensajeCorreo(repository, provider, options))
                .BuildServiceProvider();
            await using var consumer = new AzureServiceBusEmailConsumer(options, scopedHandlers.GetRequiredService<IServiceScopeFactory>(),
                NullLogger<AzureServiceBusEmailConsumer>.Instance, Options.Create(new EmailDispatchOptions { DefaultDbAlias = "DA" }));
            await using var publisher = new AzureServiceBusMessageBus(options, NullLogger<AzureServiceBusMessageBus>.Instance);
            using var consumerCancellation = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var consuming = consumer.ConsumirAsync(consumerCancellation.Token);
            try
            {
                async Task Send(int id, string suffix)
                {
                    var message = run + suffix;
                    state.Rows[id] = new RaEmailOutbox { IdEmailOutbox = id, MessageId = message, CorrelationId = run,
                        ProveedorEnvio = "TEST_ONLY", TipoEnvio = "TEST_ONLY", EstadoEnvio = "PUBLICADO", Estado = 1 };
                    ids.Add(message);
                    await publisher.PublishAsync(new EmailQueueMessageV1 { IdEmailOutbox = id, MessageId = message,
                        CorrelationId = run, ProveedorEnvio = "TEST_ONLY", TipoEnvio = "TEST_ONLY" }, ct);
                }
                async Task WaitUntil(Func<bool> ready)
                {
                    while (!ready()) { ct.ThrowIfCancellationRequested(); if (consuming.IsFaulted) await consuming; await Task.Delay(100, ct); }
                }
                async Task VerifyAck(int id, int expectedCalls)
                {
                    await WaitUntil(() => state.Status(id) == "ENVIADO");
                    var messageId = state.MessageId(id);
                    while ((await observer.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: ct)).Any(m => m.MessageId == messageId))
                        await Task.Delay(100, ct);
                    if (provider.Calls.GetValueOrDefault(messageId) != expectedCalls) throw new InvalidOperationException("PROVIDER_CALL_COUNT");
                    removed.Add(messageId);
                }
                stage = "consumer_success_ack";
                await Send(1, "-success"); await VerifyAck(1, 1);
                checks.Add("production_consumer_persists_sent_before_ack");
                stage = "consumer_retry";
                await Send(2, "-retry"); await VerifyAck(2, 2);
                checks.Add("production_consumer_retries_then_succeeds");
                stage = "consumer_retry_exhaustion";
                await Send(3, "-exhaust");
                await WaitUntil(() => state.Status(3) == "FALLIDO");
                var dead = await dlq.ReceiveMessageAsync(TimeSpan.FromSeconds(20), ct);
                if (dead is null || dead.MessageId != state.MessageId(3))
                {
                    if (dead is not null) await dlq.AbandonMessageAsync(dead, cancellationToken: ct);
                    throw new InvalidOperationException("EXPECTED_DLQ_MESSAGE_NOT_RECEIVED");
                }
                if (dead.DeadLetterReason != "provider_rejected" || dead.DeliveryCount < 2
                    || provider.Calls.GetValueOrDefault(dead.MessageId) != 2)
                {
                    await dlq.AbandonMessageAsync(dead, cancellationToken: ct);
                    throw new InvalidOperationException("DLQ_RETRY_POLICY_NOT_VERIFIED");
                }
                await dlq.CompleteMessageAsync(dead, ct); removed.Add(dead.MessageId);
                checks.Add("production_consumer_exhausts_two_attempts_and_deadletters");
                stage = "completed";
            }
            finally
            {
                consumerCancellation.Cancel();
                await consuming;
            }
        }
        catch (ServiceBusException ex) { errorCode = "AZURE_SERVICE_BUS_ERROR"; reason = ex.Reason.ToString(); }
        catch (UnauthorizedAccessException) { errorCode = "AZURE_ACCESS_DENIED"; }
        catch (ArgumentException) { errorCode = "AZURE_PROBE_CONFIGURATION_INVALID"; }
        catch (OperationCanceledException) { errorCode = "AZURE_CONSUMER_PROBE_TIMEOUT"; }
        catch (InvalidOperationException) { errorCode = "AZURE_CONSUMER_CHECK_FAILED"; }
        catch (Exception) { errorCode = "AZURE_CONSUMER_PROBE_FAILED"; }
        finally
        {
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
            await File.WriteAllTextAsync(reportPath, JsonSerializer.Serialize(new {
                issue = "SCRUM-245", test = "production_consumer_with_simulated_repository_and_provider", runId = run,
                startedAt, finishedAt = DateTime.UtcNow, stage, success = errorCode is null, errorCode, failureReason = reason,
                checks, attemptedMessageIds = ids, removedMessageIds = removed, potentialResidualIds = ids.Except(removed).ToArray(),
                realBroker = true, productionConsumer = true, repositorySimulated = true, providerSimulated = true,
                databaseUsed = false, emailSentByProbe = false,
                limitation = "No authenticated HTTP, real MySQL-to-Azure recovery, provider delivery or provider idempotency under uncertain persistence outcomes."
            }, new JsonSerializerOptions { WriteIndented = true }));
            foreach (var check in checks) Console.WriteLine("PASS: " + check);
            Console.WriteLine($"Etapa: {stage}; codigo: {errorCode ?? "OK"}.");
        }
        return errorCode is null ? 0 : 1;
    }
}

// Local test doubles: production components are not changed to run this probe.
public class ProbeOutboxRepository : DispatchProxy
{
    internal ConcurrentDictionary<int, RaEmailOutbox> Rows { get; } = new();
    private readonly object gate = new();
    internal string Status(int id) { lock (gate) return Rows[id].EstadoEnvio; }
    internal string MessageId(int id) { lock (gate) return Rows[id].MessageId; }
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        lock (gate)
        {
            if (targetMethod?.Name == nameof(IRepositorioCorreo.ObtenerOutboxPorIdAsync))
            {
                Rows.TryGetValue((int)args![0]!, out var row);
                var copy = row is null ? null : JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(row));
                return Task.FromResult(new AppResponses<RaEmailOutbox?> { success = true, data = copy });
            }
            if (targetMethod?.Name == nameof(IRepositorioCorreo.ActualizarEstadoOutboxCondicionalAsync))
            {
                var update = (RaEmailOutbox)args![0]!;
                var won = Rows.TryGetValue(update.IdEmailOutbox, out var row)
                    && row.EstadoEnvio == (string)args[1]! && row.Intento == (int)args[2]!;
                if (won) Rows[update.IdEmailOutbox] = JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(update))!;
                return Task.FromResult(new AppResponses<bool> { success = true, data = won });
            }
            throw new NotSupportedException("Probe repository operation not supported.");
        }
    }
}

internal sealed class ProbeEmailProvider : IEmailProvider, IEmailProviderResolver
{
    public string ProviderCode => "TEST_ONLY";
    internal ConcurrentDictionary<string, int> Calls { get; } = new();
    public IEmailProvider Resolve(string code) => code == ProviderCode ? this : throw new InvalidOperationException();
    public Task<EmailProviderResult> SendAsync(RaEmailOutbox row, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var attempt = Calls.AddOrUpdate(row.MessageId, 1, (_, current) => current + 1);
        var fail = row.MessageId.EndsWith("-exhaust", StringComparison.Ordinal)
            || (row.MessageId.EndsWith("-retry", StringComparison.Ordinal) && attempt == 1);
        return Task.FromResult(new EmailProviderResult(!fail, fail ? null : "synthetic-provider-id"));
    }
}
