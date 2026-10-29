using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Services.Service.Email.Queue;

if (args.Contains("--lifecycle")) return await BrokerLifecycleProbe.RunAsync();
if (args.Contains("--consumer")) return await ProductionConsumerProbe.RunAsync();
if (args.Contains("--recovery")) return await MySqlAzureRecoveryProbe.RunAsync();
if (args.Contains("--recovery-local")) return await MySqlAzureRecoveryProbe.RunAsync(localOnly: true);
if (args.Contains("--auth-audit")) return await AuthenticationAudit.RunAsync();

// Transport smoke test: no API, DB, Worker, provider or real delivery content.
var reportPath = Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM245_AZURE_REPORT")
    ?? "scrum245-azure-probe.json");
var messageId = $"scrum245-probe-{Guid.NewGuid():N}";
var startedAt = DateTime.UtcNow;
var published = false;
var observed = false;
var stage = "configuration";
string? errorCode = null;
string? failureReason = null;
var peek = Environment.GetEnvironmentVariable("SCRUM245_AZURE_PEEK") == "1";
try
{
    var connection = Environment.GetEnvironmentVariable("SCRUM245_AZURE_CONNECTION");
    var queue = Environment.GetEnvironmentVariable("SCRUM245_AZURE_QUEUE");
    if (string.IsNullOrWhiteSpace(connection) || string.IsNullOrWhiteSpace(queue)
        || Environment.GetEnvironmentVariable("SCRUM245_AZURE_ISOLATED") != "1")
        throw new ArgumentException("Missing isolated test queue configuration.");
    var options = new EmailQueueOptions
    {
        UseAzureServiceBus = true, ConnectionString = connection, QueueName = queue,
        MaxRetries = 1, RetryDelaySeconds = 0
    };
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(60));
    stage = "publish";
    await using (var bus = new AzureServiceBusMessageBus(Options.Create(options), NullLogger<AzureServiceBusMessageBus>.Instance))
    {
        await bus.PublishAsync(new EmailQueueMessageV1
        {
            // Deliberately invalid business reference; never point at a real outbox.
            // This tests the transport adapter, not ServicioColaCorreo validation.
            IdEmailOutbox = 0, MessageId = messageId, CorrelationId = messageId,
            CodigoProceso = "SCRUM245_TRANSPORT_PROBE", EntidadNegocio = "TEST_ONLY",
            IdEntidadNegocio = messageId, ReferenciaFuncional = "NON_DELIVERABLE_TRANSPORT_TEST",
            ProveedorEnvio = "TEST_ONLY", TipoEnvio = "TEST_ONLY", CreatedAtUtc = startedAt
        }, deadline.Token);
        published = true;
    }
    if (peek)
    {
        stage = "peek";
        await using var client = new ServiceBusClient(connection);
        await using var receiver = client.CreateReceiver(queue);
        var messages = await receiver.PeekMessagesAsync(100, fromSequenceNumber: 0, cancellationToken: deadline.Token);
        var found = messages.SingleOrDefault(x => x.MessageId == messageId);
        if (found is null) throw new InvalidOperationException("Probe not observed in first 100 messages.");
        var payload = JsonSerializer.Deserialize<EmailQueueMessageV1>(found.Body.ToString());
        if (found.CorrelationId != messageId || payload?.MessageId != messageId || payload.IdEmailOutbox != 0)
            throw new InvalidOperationException("Probe envelope does not match.");
        observed = true;
    }
    stage = "completed";
}
catch (ServiceBusException ex)
{
    errorCode = "AZURE_SERVICE_BUS_ERROR";
    failureReason = ex.Reason.ToString();
}
catch (UnauthorizedAccessException) { errorCode = "AZURE_ACCESS_DENIED"; }
catch (OperationCanceledException) { errorCode = "AZURE_PROBE_TIMEOUT"; }
catch (ArgumentException) { errorCode = "AZURE_PROBE_CONFIGURATION_INVALID"; }
catch (InvalidOperationException) { errorCode = "AZURE_PROBE_NOT_VERIFIED"; }
catch (Exception) { errorCode = "AZURE_PROBE_FAILED"; }
finally
{
    var report = new
    {
        issue = "SCRUM-245", startedAt, finishedAt = DateTime.UtcNow,
        test = "transport_smoke_only", messageId, correlationId = messageId,
        published, peekRequested = peek, observed, stage, errorCode, failureReason,
        success = published && (!peek || observed) && errorCode is null,
        workerStarted = false, databaseUsed = false, emailSentByProbe = false,
        messageRemoved = false, residualMessageMayExist = published || stage == "publish",
        limitation = "Does not validate authenticated HTTP, valid persisted outbox, ACK/NACK, retries, recovery or provider delivery. Peek inspects at most 100 messages; use an isolated queue with consumers stopped."
    };
    Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
    await File.WriteAllTextAsync(reportPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"Publicacion: {published}; observado: {observed}; etapa: {stage}; codigo: {errorCode ?? "OK"}.");
    Console.WriteLine($"MessageId: {messageId}");
    Console.WriteLine("El mensaje de prueba no se elimina. No se muestran secretos ni excepciones.");
}
return errorCode is null ? 0 : 1;
