using System.Text.Json;
using Azure;
using Azure.Communication.Email;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Configuration;

// Read-only network checks. Never publish, receive/settle, send email, or print exception text.
internal static class AzureEmailPreflight
{
    public static async Task<int> RunAsync(IConfiguration config)
    {
        var report = new Dictionary<string, object?>
        {
            ["startedAtUtc"] = DateTime.UtcNow,
            ["mode"] = "azure_read_only",
            ["queueIsolationOperatorConfirmed"] = config.GetValue<bool>("EmailDispatch:Testing:ServiceBusQueueIsolated"),
            ["messagesPublished"] = 0, ["messagesConsumed"] = 0, ["emailsSent"] = 0,
            ["senderAuthorizationVerified"] = false,
            ["acsCredentialsVerified"] = false,
            ["readyToActivate"] = false
        };
        var connection = config["EmailDispatch:Broker:ConnectionString"];
        var queue = config["EmailDispatch:Broker:QueueName"];
        if (string.IsNullOrWhiteSpace(connection) || string.IsNullOrWhiteSpace(queue))
        {
            report["configurationCode"] = "EMAIL_AZURE_CONFIGURATION_MISSING";
            return Print(report, 1);
        }
        try
        {
            var options = new ServiceBusAdministrationClientOptions();
            options.Retry.MaxRetries = 0;
            options.Retry.NetworkTimeout = TimeSpan.FromSeconds(12);
            var admin = new ServiceBusAdministrationClient(connection, options);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(25));
            var properties = (await admin.GetQueueAsync(queue, deadline.Token)).Value;
            report["queueMetadataVerified"] = true;
            report["queueActive"] = properties.Status == EntityStatus.Active;
            report["maxDeliveryCount"] = properties.MaxDeliveryCount;
            report["lockDurationSeconds"] = properties.LockDuration.TotalSeconds;
            report["requiresSession"] = properties.RequiresSession;
            report["forwardingConfigured"] = !string.IsNullOrEmpty(properties.ForwardTo)
                || !string.IsNullOrEmpty(properties.ForwardDeadLetteredMessagesTo);
            var runtime = (await admin.GetQueueRuntimePropertiesAsync(queue, deadline.Token)).Value;
            report["activeMessageCount"] = runtime.ActiveMessageCount;
            report["deadLetterMessageCount"] = runtime.DeadLetterMessageCount;
            report["scheduledMessageCount"] = runtime.ScheduledMessageCount;
            report["transferMessageCount"] = runtime.TransferMessageCount;
        }
        catch (Exception error) { report["queueMetadataCode"] = Code(error); }

        try
        {
            var options = new ServiceBusClientOptions();
            options.RetryOptions.MaxRetries = 0;
            options.RetryOptions.TryTimeout = TimeSpan.FromSeconds(12);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            await using var client = new ServiceBusClient(connection, options);
            await using var receiver = client.CreateReceiver(queue, new ServiceBusReceiverOptions { PrefetchCount = 0 });
            // Peek does not acquire locks or remove messages; message contents are never inspected.
            var messages = await receiver.PeekMessagesAsync(1, cancellationToken: deadline.Token);
            report["queueListenPeekVerified"] = true;
            report["queuePeekEmpty"] = messages.Count == 0;
        }
        catch (Exception error) { report["queueListenCode"] = Code(error); }

        try
        {
            var options = new EmailClientOptions();
            options.Retry.MaxRetries = 0;
            options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);
            var acsConnection = config["EmailDispatch:AzureAcs:ConnectionString"];
            var client = !string.IsNullOrWhiteSpace(acsConnection)
                ? new EmailClient(acsConnection, options)
                : new EmailClient(new Uri(config["EmailDispatch:AzureAcs:Endpoint"]!),
                    new AzureKeyCredential(config["EmailDispatch:AzureAcs:AccessKey"]!), options);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(35));
            // Query a random nonexistent operation, without initiating an email.
            // A 404 proves a response only; it does not certify credentials or the sender.
            var operation = new EmailSendOperation(Guid.NewGuid().ToString(), client);
            var response = await operation.UpdateStatusAsync(deadline.Token);
            report["acsReadHttpStatus"] = response.Status;
            report["acsEndpointResponded"] = true;
        }
        catch (RequestFailedException error)
        {
            report["acsReadHttpStatus"] = error.Status;
            report["acsEndpointResponded"] = error.Status > 0;
            report["acsReadCode"] = Code(error);
        }
        catch (Exception error) { report["acsReadCode"] = Code(error); }
        report["finishedAtUtc"] = DateTime.UtcNow;
        var reachable = report.ContainsKey("queueListenPeekVerified")
            && report.TryGetValue("acsEndpointResponded", out var responded) && responded is true;
        report["readOnlyConnectivityChecksPassed"] = reachable;
        return Print(report, reachable ? 0 : 1);
    }

    private static string Code(Exception error) => error switch
    {
        ServiceBusException sb => "EMAIL_AZURE_BUS_" + sb.Reason,
        RequestFailedException request => "EMAIL_AZURE_HTTP_" + request.Status,
        UnauthorizedAccessException => "EMAIL_AZURE_ACCESS_DENIED",
        OperationCanceledException => "EMAIL_AZURE_TIMEOUT",
        ArgumentException or FormatException => "EMAIL_AZURE_CONFIGURATION_INVALID",
        _ => "EMAIL_AZURE_CONNECTION_FAILED"
    };

    private static int Print(Dictionary<string, object?> report, int exitCode)
    {
        Console.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        return exitCode;
    }
}
