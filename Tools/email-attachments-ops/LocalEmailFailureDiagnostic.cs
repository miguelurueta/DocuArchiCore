using System.Net;
using System.Text.Json;
using Azure.Communication.Email;
using Azure.Core;
using Azure.Core.Pipeline;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MySql.Data.MySqlClient;

// Reconstruct the production provider's SDK request with an offline transport.
// The SDK may serialize/sign, but the transport NEVER sends an HTTP request.
internal static class LocalEmailFailureDiagnostic
{
    public static async Task<int> RunAsync(IConfiguration config)
    {
        var report = new Dictionary<string, object?> { ["mode"] = "local_failure_diagnostic_offline_acs",
            ["externalHttpRequests"] = 0, ["emailsSubmitted"] = 0, ["databaseWrites"] = 0,
            ["startedAtUtc"] = DateTime.UtcNow };
        try
        {
            if (!File.Exists("DocuArchiCore.csproj")) throw new ArgumentException();
            var settings = new MySqlConnectionStringBuilder(config.GetConnectionString("MySqlConnection_email_local"));
            if (settings.Database != "email_s246_local" || settings.Port != 33460
                || !(settings.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || IPAddress.TryParse(settings.Server, out var ip) && IPAddress.IsLoopback(ip))) throw new ArgumentException();
            using var original = JsonDocument.Parse(await File.ReadAllTextAsync(".local/email-tests/real-send-result.json"));
            var id = original.RootElement.GetProperty("outboxId").GetInt32();
            var messageId = original.RootElement.GetProperty("messageId").GetString();
            var repository = new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email_local")), NullLogger<RepositorioCorreo>.Instance);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            var row = await repository.ObtenerOutboxPorIdAsync(id, "email_local", timeout.Token);
            if (!row.success || row.data is null || row.data.MessageId != messageId) throw new InvalidOperationException();
            var outbox = row.data;
            report["outboxId"] = id;
            report["outboxState"] = outbox.EstadoEnvio;
            report["providerIsAcs"] = outbox.ProveedorEnvio == "AZURE_ACS";
            report["noAttachments"] = outbox.CantidadAdjuntos == 0 && outbox.HashManifiestoAdjuntos is null;
            report["senderExactCaseMatchesPrivateProfile"] = outbox.FromEmail == config["EmailDispatch:Testing:SenderEmail"];
            report["senderMatchesPrivateProfile"] = string.Equals(outbox.FromEmail,
                config["EmailDispatch:Testing:SenderEmail"]?.Trim(), StringComparison.OrdinalIgnoreCase);
            var recipients = JsonSerializer.Deserialize<List<CorreoDestinatarioDto>>(outbox.ToEmails) ?? [];
            report["exactlyConfiguredRecipient"] = recipients.Count == 1 && recipients[0].Email == config["EmailDispatch:Testing:RecipientEmail"];
            var senders = await repository.ObtenerRemitentesEmpresaAsync(2, outbox.FromEmail, "email_local", timeout.Token);
            report["activeCompanySenderMatches"] = senders.success && senders.data?.Count == 1
                && string.Equals(senders.data[0].FromEmail?.Trim(), outbox.FromEmail, StringComparison.OrdinalIgnoreCase);
            var acs = config.GetSection("EmailDispatch:AzureAcs").Get<EmailAcsOptions>()!;
            var transport = new OfflineTransport();
            var clientOptions = new EmailClientOptions { Transport = transport };
            clientOptions.Retry.MaxRetries = 0;
            var client = new EmailClient(acs.ConnectionString!, clientOptions);
            var provider = new AzureCommunicationServicesEmailProvider(Options.Create(acs), NullLogger<AzureCommunicationServicesEmailProvider>.Instance, client);
            try
            {
                var result = await provider.SendAsync(outbox, timeout.Token);
                report["providerReturnedWithoutTransport"] = true;
                report["localValidationRejected"] = !result.Success;
            }
            catch (Exception error)
            {
                report["offlineSentinelObserved"] = transport.Reached;
                // Do not serialize exception messages/stack/inner data, requests, headers or body.
                report["exceptionType"] = transport.Reached ? "OfflineRequestStopped" : error.GetType().Name;
            }
            report["sdkReachedOfflineTransport"] = transport.Reached;
            report["requestIsPost"] = transport.IsPost;
            report["requestIsEmailSendRoute"] = transport.IsEmailSend;
            report["authorizationHeaderPrepared"] = transport.HasAuthorization;
            report["contentHashHeaderPrepared"] = transport.HasContentHash;
            report["signingDateHeaderPrepared"] = transport.HasDate;
            report["offlinePayloadAndSigningPassed"] = transport.Reached && transport.IsPost && transport.IsEmailSend && transport.HasAuthorization;
            return transport.Reached ? 0 : 1;
        }
        catch (Exception error)
        {
            report["diagnosticUnavailable"] = true;
            report["exceptionType"] = error.GetType().Name;
            return 1;
        }
        finally
        {
            report["finishedAtUtc"] = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(".local/email-tests/local-send-offline-diagnostic.json", json);
            Console.WriteLine(json);
        }
    }

    private sealed class OfflineTransport : HttpPipelineTransport
    {
        public bool Reached, IsPost, IsEmailSend, HasAuthorization, HasContentHash, HasDate;
        public override Request CreateRequest() => HttpClientTransport.Shared.CreateRequest();
        public override void Process(HttpMessage message) => Stop(message);
        public override ValueTask ProcessAsync(HttpMessage message) { Stop(message); return ValueTask.CompletedTask; }
        private void Stop(HttpMessage message)
        {
            Reached = true;
            IsPost = message.Request.Method == RequestMethod.Post;
            IsEmailSend = message.Request.Uri.ToUri().AbsolutePath.EndsWith("/emails:send", StringComparison.Ordinal);
            HasAuthorization = message.Request.Headers.Contains("Authorization");
            HasContentHash = message.Request.Headers.Contains("x-ms-content-sha256");
            HasDate = message.Request.Headers.Contains("x-ms-date");
            throw new OfflineRequestStoppedException();
        }
    }
    private sealed class OfflineRequestStoppedException : Exception { }
}
