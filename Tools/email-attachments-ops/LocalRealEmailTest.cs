using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Security.Cryptography;
using Azure;
using Azure.Communication.Email;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MiApp.Services.Service.Email.Attachments;
using MySql.Data.MySqlClient;

// Explicit, one-shot, real email test. All business components are production implementations.
// A durable exclusive-create journal prevents a second send after an interrupted/uncertain attempt.
internal static class LocalRealEmailTest
{
    public static async Task<int> RunAsync(IConfiguration config, bool send, bool diagnosticRun = false, bool correctedRun = false, bool attachmentRun = false, bool largeAttachmentRun = false, bool decreeAttachmentRun = false, bool httpE2eRun = false)
    {
        var report = new Dictionary<string, object?> { ["startedAtUtc"] = DateTime.UtcNow,
            ["mode"] = send ? "local_real_email_test" : "local_real_email_prepare",
            ["httpApiExercised"] = false, ["attachmentsEnabled"] = attachmentRun,
            ["dispatchAttempted"] = false, ["mailboxReceiptVerified"] = false };
        var root = Path.GetFullPath(".local/email-tests");
        var stem = httpE2eRun ? "http-e2e-attachment" : decreeAttachmentRun ? "acs-attachment-decreto1080" : largeAttachmentRun ? "acs-attachment-4mib" : attachmentRun ? "acs-attachment" : correctedRun ? "acs-corrected" : diagnosticRun ? "acs-diagnostic" : "real-send";
        var targetBytes = largeAttachmentRun ? 4 * 1024 * 1024 : 0;
        var fileName = decreeAttachmentRun ? SelectedPdfTrial.FileName : AttachmentTestFixture.FileName;
        var sourceId = decreeAttachmentRun ? SelectedPdfTrial.SourceId : AttachmentTestFixture.SourceId;
        byte[]? selectedPdf = null;
        report["diagnosticIsNewSyntheticMessage"] = diagnosticRun;
        report["historicalMessageReplayed"] = false;
        var journal = Path.Combine(root, stem + "-journal.json");
        var reportPath = Path.Combine(root, send
            ? File.Exists(journal) ? stem + "-reentry-blocked.json" : stem + "-result.json"
            : stem + "-preparation.json");
        var stage = "configuration";
        try
        {
            if (!File.Exists("DocuArchiCore.csproj") || !Directory.Exists(root)
                || !config.GetValue<bool>("EmailDispatch:Testing:ServiceBusQueueIsolated"))
                throw new InvalidOperationException("EMAIL_TEST_ISOLATION_REQUIRED");
            if (send && File.Exists(journal)) throw new InvalidOperationException("EMAIL_TEST_JOURNAL_EXISTS_NO_RESEND");
            if (decreeAttachmentRun) selectedPdf = SelectedPdfTrial.Read();
            var connection = config.GetConnectionString("MySqlConnection_email_local")!;
            var settings = new MySqlConnectionStringBuilder(connection);
            if (settings.Database != "email_s246_local" || settings.Port != 33460
                || !(settings.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || IPAddress.TryParse(settings.Server, out var ip) && IPAddress.IsLoopback(ip)))
                throw new InvalidOperationException("EMAIL_TEST_DATABASE_NOT_OWNED");
            var sender = config["EmailDispatch:Testing:SenderEmail"] ?? "";
            var recipient = config["EmailDispatch:Testing:RecipientEmail"] ?? "";
            if (!MailAddress.TryCreate(sender, out var from) || from.Address != sender
                || !MailAddress.TryCreate(recipient, out var to) || to.Address != recipient)
                throw new InvalidOperationException("EMAIL_TEST_ADDRESSES_INVALID");
            var queue = config.GetSection("EmailDispatch:Broker").Get<EmailQueueOptions>() ?? new();
            // Activation is process-local only. One provider acquisition after the publication CAS.
            queue.UseAzureServiceBus = true;
            queue.MaxConcurrentCalls = 1; queue.BrokerPrefetchCount = 0;
            queue.MaxProcessingAttempts = 2;
            if (!queue.IsValid()) throw new InvalidOperationException("EMAIL_TEST_QUEUE_OPTIONS_INVALID");
            var acs = config.GetSection("EmailDispatch:AzureAcs").Get<EmailAcsOptions>() ?? new();
            if (!acs.IsValid()) throw new InvalidOperationException("EMAIL_TEST_ACS_CONFIGURATION_MISSING");
            using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(4));
            var ct = deadline.Token;
            stage = "queue_preflight";
            var adminOptions = new ServiceBusAdministrationClientOptions();
            adminOptions.Retry.MaxRetries = 0;
            adminOptions.Retry.NetworkTimeout = TimeSpan.FromSeconds(15);
            var admin = new ServiceBusAdministrationClient(queue.ConnectionString, adminOptions);
            var properties = (await admin.GetQueueAsync(queue.QueueName, ct)).Value;
            var runtime = (await admin.GetQueueRuntimePropertiesAsync(queue.QueueName, ct)).Value;
            using var previous = diagnosticRun ? JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "real-send-result.json"), ct)) : null;
            using var secondPrevious = correctedRun ? JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "acs-diagnostic-result.json"), ct)) : null;
            using var successfulPrevious = attachmentRun ? JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "acs-corrected-result.json"), ct)) : null;
            var previousMessageId = previous?.RootElement.GetProperty("messageId").GetString();
            var previousCorrelation = previous?.RootElement.GetProperty("runId").GetString();
            var protectedCount = diagnosticRun ? correctedRun ? 2 : 1 : 0;
            if (properties.Status != EntityStatus.Active || properties.RequiresSession
                || !string.IsNullOrEmpty(properties.ForwardTo) || !string.IsNullOrEmpty(properties.ForwardDeadLetteredMessagesTo)
                || runtime.ActiveMessageCount != 0 || runtime.DeadLetterMessageCount != protectedCount
                || runtime.ScheduledMessageCount != 0 || runtime.TransferMessageCount != 0)
                throw new InvalidOperationException("EMAIL_TEST_QUEUE_NOT_EMPTY_OR_UNSUPPORTED");
            if (diagnosticRun)
            {
                await using var observer = new ServiceBusClient(queue.ConnectionString);
                await using var dlq = observer.CreateReceiver(queue.QueueName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter, PrefetchCount = 0 });
                var previousMessages = await dlq.PeekMessagesAsync(protectedCount + 1, cancellationToken: ct);
                if (previousMessages.Count != protectedCount || !previousMessages.Any(m => m.MessageId == previousMessageId && m.CorrelationId == previousCorrelation))
                    throw new InvalidOperationException("EMAIL_TEST_HISTORICAL_DLQ_NOT_MATCHED");
                if (correctedRun && !previousMessages.Any(m => m.MessageId == secondPrevious!.RootElement.GetProperty("messageId").GetString()
                    && m.CorrelationId == secondPrevious.RootElement.GetProperty("runId").GetString()))
                    throw new InvalidOperationException("EMAIL_TEST_SECOND_HISTORICAL_DLQ_NOT_MATCHED");
                report["historicalDlqVerifiedWithoutSettlement"] = true;
            }
            report["exclusiveActiveQueueEmptyChecked"] = true;
            stage = "local_sender";
            await using var db = new MySqlConnection(connection);
            await db.OpenAsync(ct);
            if (await Scalar(db, "SELECT COUNT(*) FROM ra_email_outbox", ct) != (httpE2eRun ? 6 : protectedCount + (attachmentRun ? decreeAttachmentRun ? 3 : largeAttachmentRun ? 2 : 1 : 0)))
                throw new InvalidOperationException("EMAIL_TEST_DATABASE_HAS_OUTBOX_NO_NEW_SEND");
            if (diagnosticRun)
            {
                using var originalRow = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE id_email_outbox=@id AND message_id=@message AND correlation_id=@correlation AND estado_envio='ENVIO_INCIERTO'", db);
                originalRow.Parameters.AddWithValue("@id", previous!.RootElement.GetProperty("outboxId").GetInt32());
                originalRow.Parameters.AddWithValue("@message", previousMessageId);
                originalRow.Parameters.AddWithValue("@correlation", previousCorrelation);
                if (Convert.ToInt64(await originalRow.ExecuteScalarAsync(ct)) != 1)
                    throw new InvalidOperationException("EMAIL_TEST_HISTORICAL_OUTBOX_NOT_MATCHED");
                report["historicalOutboxVerifiedUncertain"] = true;
                if (correctedRun)
                {
                    using var secondRow = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE id_email_outbox=@id AND message_id=@message AND correlation_id=@correlation AND estado_envio='ENVIO_INCIERTO'", db);
                    secondRow.Parameters.AddWithValue("@id", secondPrevious!.RootElement.GetProperty("outboxId").GetInt32());
                    secondRow.Parameters.AddWithValue("@message", secondPrevious.RootElement.GetProperty("messageId").GetString());
                    secondRow.Parameters.AddWithValue("@correlation", secondPrevious.RootElement.GetProperty("runId").GetString());
                    if (Convert.ToInt64(await secondRow.ExecuteScalarAsync(ct)) != 1) throw new InvalidOperationException("EMAIL_TEST_SECOND_HISTORICAL_OUTBOX_NOT_MATCHED");
                    report["bothHistoricalOutboxesProtected"] = true;
                }
            }
            if (await Scalar(db, "SELECT COUNT(*) FROM empresa_gestion_documental WHERE ID_EMPRESA=2", ct) != 1)
                throw new InvalidOperationException("EMAIL_TEST_COMPANY_FIXTURE_MISSING");
            if (attachmentRun)
            {
                using var successfulRow = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE id_email_outbox=@id AND message_id=@message AND correlation_id=@correlation AND estado_envio='ENVIADO'", db);
                successfulRow.Parameters.AddWithValue("@id", successfulPrevious!.RootElement.GetProperty("outboxId").GetInt32());
                successfulRow.Parameters.AddWithValue("@message", successfulPrevious.RootElement.GetProperty("messageId").GetString());
                successfulRow.Parameters.AddWithValue("@correlation", successfulPrevious.RootElement.GetProperty("runId").GetString());
                if (Convert.ToInt64(await successfulRow.ExecuteScalarAsync(ct)) != 1) throw new InvalidOperationException("EMAIL_TEST_PREVIOUS_SUCCESS_NOT_MATCHED");
                stage = "attachment_preflight";
                if (largeAttachmentRun || decreeAttachmentRun)
                {
                    using var priorAttachment = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "acs-attachment-result.json"), ct));
                    using var priorRow = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE id_email_outbox=@id AND message_id=@message AND correlation_id=@correlation AND estado_envio='ENVIADO' AND cantidad_adjuntos=1", db);
                    priorRow.Parameters.AddWithValue("@id", priorAttachment.RootElement.GetProperty("outboxId").GetInt32());
                    priorRow.Parameters.AddWithValue("@message", priorAttachment.RootElement.GetProperty("messageId").GetString());
                    priorRow.Parameters.AddWithValue("@correlation", priorAttachment.RootElement.GetProperty("runId").GetString());
                    if (Convert.ToInt64(await priorRow.ExecuteScalarAsync(ct)) != 1) throw new InvalidOperationException("EMAIL_TEST_PRIOR_ATTACHMENT_NOT_PROTECTED");
                    report["previousAttachmentOutboxProtected"] = true;
                }
                if (decreeAttachmentRun)
                {
                    using var priorLarge = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "acs-attachment-4mib-result.json"), ct));
                    using var priorRow = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE id_email_outbox=@id AND message_id=@message AND correlation_id=@correlation AND estado_envio='ENVIADO' AND cantidad_adjuntos=1", db);
                    priorRow.Parameters.AddWithValue("@id", priorLarge.RootElement.GetProperty("outboxId").GetInt32());
                    priorRow.Parameters.AddWithValue("@message", priorLarge.RootElement.GetProperty("messageId").GetString());
                    priorRow.Parameters.AddWithValue("@correlation", priorLarge.RootElement.GetProperty("runId").GetString());
                    if (Convert.ToInt64(await priorRow.ExecuteScalarAsync(ct)) != 1) throw new InvalidOperationException("EMAIL_TEST_PRIOR_LARGE_ATTACHMENT_NOT_PROTECTED");
                    report["previousLargeAttachmentOutboxProtected"] = true;
                }
                await AttachmentTrialSupport.PrepareAsync(config, db, report, ct, targetBytes, selectedPdf, fileName);
                report["previousSuccessfulOutboxProtected"] = true;
            }
            // Modify only the synthetic fixture's known sender; do not replace arbitrary configuration.
            using (var command = new MySqlCommand("UPDATE ra_email_configuracion_empresa SET from_email=@sender WHERE id_empresa=2 AND from_email='sender@example.invalid' AND estado=1", db))
            { command.Parameters.AddWithValue("@sender", sender); await command.ExecuteNonQueryAsync(ct); }
            using (var command = new MySqlCommand("SELECT COUNT(*) FROM ra_email_configuracion_empresa WHERE id_empresa=2 AND from_email=@sender AND estado=1", db))
            {
                command.Parameters.AddWithValue("@sender", sender);
                if (Convert.ToInt64(await command.ExecuteScalarAsync(ct)) != 1)
                    throw new InvalidOperationException("EMAIL_TEST_SENDER_FIXTURE_NOT_MATCHED");
            }
            report["localSenderConfigured"] = true;
            if (!send) { report["prepared"] = true; return 0; }

            var run = (attachmentRun ? "scrum246-attach-" : correctedRun ? "scrum246-acs-fixed-" : diagnosticRun ? "scrum246-acs-diag-" : "scrum246-real-") + Guid.NewGuid().ToString("N");
            report["runId"] = run;
            report["subject"] = decreeAttachmentRun ? "DocuArchi SCRUM-246 - Prueba DECRETO 1080" : largeAttachmentRun ? "DocuArchi SCRUM-246 - Prueba PDF pesado 4 MiB" : attachmentRun ? "DocuArchi SCRUM-246 - Prueba con adjunto PDF" : correctedRun ? "DocuArchi SCRUM-246 - ACS corregido" : diagnosticRun ? "DocuArchi SCRUM-246 - Diagnostico ACS independiente" : "DocuArchi SCRUM-246 - Prueba sin adjuntos";
            if (httpE2eRun) report["subject"] = "DocuArchi SCRUM-246 - Prueba E2E HTTP con adjunto PDF";
            await using (var marker = new FileStream(journal, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await JsonSerializer.SerializeAsync(marker, new { runId = run, createdAtUtc = DateTime.UtcNow,
                    noAutomaticResend = true, subject = report["subject"] }, cancellationToken: ct);
                marker.Flush(flushToDisk: true);
            }
            IRepositorioCorreo Repository() => new RepositorioCorreo(
                new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email_local")), NullLogger<RepositorioCorreo>.Instance);
            var dispatchOptions = Options.Create(new EmailDispatchOptions { DefaultDbAlias = "email_local" });
            var queueOptions = Options.Create(queue);
            EmailAttachmentOptions? attachmentPolicy = null;
            IEmailAttachmentStore? attachmentStore = null;
            IEmailAttachmentContextAccessor? attachmentContext = null;
            var httpAccessor = new Microsoft.AspNetCore.Http.HttpContextAccessor();
            IReadOnlyList<string> attachmentReferences = [];
            if (attachmentRun)
            {
                stage = "attachment_preparation";
                attachmentPolicy = AttachmentTrialSupport.Policy(config);
                var context = new EmailAttachmentContext(2, 9, "email_local", "TEST", "email_local_test", run);
                attachmentContext = httpE2eRun
                    ? new DocuArchi.Api.Infrastructure.DependencyInjection.HttpEmailAttachmentContextAccessor(httpAccessor)
                    : new AttachmentTestFixture.ContextAccessor(context);
                var fixtureBytes = selectedPdf ?? AttachmentTestFixture.Pdf(targetBytes);
                attachmentStore = AttachmentTrialSupport.Store(config, context, attachmentPolicy, fixtureBytes, fileName, sourceId);
                var reference = await attachmentStore.PrepareAsync(new(sourceId, fileName, "application/pdf"), context, ct);
                var prepared = await attachmentStore.DescribeAsync(reference, context, ct);
                if (prepared.Metadata.HashSha256 != (string)report["fixturePdfSha256"]! || prepared.Metadata.TamanoBytes != fixtureBytes.Length)
                    throw new InvalidOperationException("EMAIL_TEST_PREPARED_ATTACHMENT_NOT_MATCHED");
                attachmentReferences = [reference];
                report["attachmentReference"] = reference;
                report["attachmentPreparedWithRealStoreAndScanner"] = true;
            }
            var attachmentSettings = attachmentPolicy is null ? null : Options.Create(attachmentPolicy);
            var services = new ServiceCollection();
            services.AddScoped<IRepositorioCorreo>(_ => Repository());
            services.AddScoped<IEmailProvider>(_ => new AzureCommunicationServicesEmailProvider(Options.Create(acs), NullLogger<AzureCommunicationServicesEmailProvider>.Instance));
            services.AddScoped<IEmailProviderResolver>(p => new EmailProviderResolver(p.GetServices<IEmailProvider>()));
            services.AddScoped<IProcesadorMensajeCorreo>(p => new ProcesadorMensajeCorreo(p.GetRequiredService<IRepositorioCorreo>(), p.GetRequiredService<IEmailProviderResolver>(), queueOptions, attachmentStore, attachmentSettings));
            services.AddScoped<IConsumidorMensajes>(p => new AzureServiceBusEmailConsumer(queueOptions, p.GetRequiredService<IServiceScopeFactory>(), NullLogger<AzureServiceBusEmailConsumer>.Instance, dispatchOptions));
            await using var serviceProvider = services.BuildServiceProvider();
            await using var bus = new AzureServiceBusMessageBus(queueOptions, NullLogger<AzureServiceBusMessageBus>.Instance);
            var repository = Repository();
            var dispatch = new ServicioDespachoCorreo(repository,
                new ServicioColaCorreo(bus, NullLogger<ServicioColaCorreo>.Instance), new IdempotencyKeyFactory(),
                dispatchOptions, NullLogger<ServicioDespachoCorreo>.Instance, null, attachmentStore, attachmentContext, attachmentSettings);
            stage = "dispatch";
            report["dispatchAttempted"] = true;
            var request = new SolicitudEnvioCorreoDto {
                CodigoProceso = "TEST", EntidadNegocio = "email_local_test", IdEntidadNegocio = run,
                CorrelationId = run, IdempotencyKey = run, FromEmail = sender,
                To = [new CorreoDestinatarioDto { Email = recipient }], Subject = (string)report["subject"]!,
                TextBody = decreeAttachmentRun ? "Prueba de DocuArchi SCRUM-246 con el PDF DECRETO 1080 autorizado por el usuario, adjunto sin modificar y analizado con antivirus."
                    : attachmentRun ? "Prueba de DocuArchi SCRUM-246 con el PDF sintetico Prueba-Adjuntos-DocuArchi.pdf adjunto, analizado con antivirus. No contiene documentos de negocio."
                    : diagnosticRun ? "Prueba nueva e independiente para diagnosticar ACS. No corresponde a una repeticion del mensaje anterior. Sin adjuntos."
                    : "Prueba autorizada de DocuArchi SCRUM-246. Correo sin adjuntos enviado desde el entorno local mediante Outbox, Azure Service Bus y Email Worker.",
                ProveedorEnvio = "AZURE_ACS", TipoEnvio = "NORMAL", Adjuntos = attachmentReferences };
            var requested = httpE2eRun
                ? await HttpEmailE2eTransport.SendAsync(dispatch, httpAccessor, request, report, ct)
                : await dispatch.SolicitarEnvioAsync(request, "email_local", 2, ct);
            report["dispatchSucceeded"] = requested.success;
            if (!requested.success || requested.data is null)
            {
                report["dispatchCodes"] = requested.errors?.OfType<AppError>().Select(e => e.Code).Where(SafeCode).ToArray();
                throw new InvalidOperationException("EMAIL_TEST_DISPATCH_NOT_CONFIRMED_NO_RESEND");
            }
            report["outboxId"] = requested.data.IdEmailOutbox;
            report["messageId"] = requested.data.MessageId;
            if (attachmentRun)
            {
                var files = await repository.ObtenerAdjuntosAsync(checked((int)requested.data.IdEmailOutbox), "email_local", ct);
                var parent = await repository.ObtenerOutboxPorIdAsync(checked((int)requested.data.IdEmailOutbox), "email_local", ct);
                if (!files.success || files.data?.Count != 1 || !parent.success || parent.data?.CantidadAdjuntos != 1
                    || parent.data.HashManifiestoAdjuntos != EmailAttachmentManifest.Hash(files.data)
                    || files.data[0].HashSha256 != (string)report["fixturePdfSha256"]!)
                    throw new InvalidOperationException("EMAIL_TEST_PERSISTED_ATTACHMENT_MANIFEST_NOT_MATCHED");
                report["attachmentRowsPersisted"] = files.data.Count;
                report["attachmentManifestVerified"] = true;
            }
            stage = "worker";
            using var worker = new EmailDispatchWorkerHostedService(serviceProvider.GetRequiredService<IServiceScopeFactory>(), NullLogger<EmailDispatchWorkerHostedService>.Instance);
            await worker.StartAsync(ct);
            report["workerStarted"] = true;
            string? operationId = null;
            try
            {
                while (true)
                {
                    ct.ThrowIfCancellationRequested();
                    var row = await repository.ObtenerOutboxPorIdAsync(checked((int)requested.data.IdEmailOutbox), "email_local", ct);
                    if (!row.success || row.data is null) throw new InvalidOperationException("EMAIL_TEST_OUTBOX_READ_FAILED");
                    report["outboxState"] = row.data.EstadoEnvio;
                    if (SafeCode(row.data.ErrorCode)) report["outboxErrorCode"] = row.data.ErrorCode;
                    if (row.data.ErrorMessage?.Contains("Diagnostic=", StringComparison.Ordinal) == true)
                    {
                        var json = row.data.ErrorMessage.Split("Diagnostic=", 2)[1];
                        var diagnostic = JsonSerializer.Deserialize<EmailProviderFailureDiagnostic>(json);
                        report["providerDiagnostic"] = diagnostic;
                    }
                    operationId = row.data.ProviderMessageId;
                    if (row.data.EstadoEnvio is "ENVIADO" or "ENVIO_INCIERTO" or "FALLIDO") break;
                    await Task.Delay(500, ct);
                }
                // Allow the production consumer to settle after its durable state transition.
                var until = DateTime.UtcNow.AddSeconds(15);
                do
                {
                    var counts = (await admin.GetQueueRuntimePropertiesAsync(queue.QueueName, ct)).Value;
                    report["activeMessagesAfter"] = counts.ActiveMessageCount;
                    report["deadLetterMessagesAfter"] = counts.DeadLetterMessageCount;
                    if (counts.ActiveMessageCount == 0) break;
                    await Task.Delay(500, ct);
                } while (DateTime.UtcNow < until);
            }
            finally
            {
                using var shutdown = new CancellationTokenSource(TimeSpan.FromSeconds(35));
                await worker.StopAsync(shutdown.Token);
                report["workerStopped"] = true;
            }
            if (report["outboxState"] is not "ENVIADO" || string.IsNullOrWhiteSpace(operationId))
                throw new InvalidOperationException("EMAIL_TEST_PROVIDER_OUTCOME_UNCONFIRMED_NO_RESEND");
            report["providerAccepted"] = true;
            if (httpE2eRun)
            {
                using var unique = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE correlation_id=@run", db);
                unique.Parameters.AddWithValue("@run", run);
                if (Convert.ToInt64(await unique.ExecuteScalarAsync(ct)) != 1)
                    throw new InvalidOperationException("EMAIL_TEST_HTTP_DUPLICATE_OUTBOX");
                if (report["activeMessagesAfter"] is not long active || active != 0
                    || report["deadLetterMessagesAfter"] is not long dead || dead != protectedCount)
                    throw new InvalidOperationException("EMAIL_TEST_HTTP_QUEUE_SETTLEMENT_NOT_VERIFIED");
                report["singleOutboxVerified"] = true;
                report["historicalDlqCountUnchanged"] = true;
            }
            report["providerOperationId"] = operationId;
            stage = "acs_real_operation_status";
            var clientOptions = new EmailClientOptions(); clientOptions.Retry.MaxRetries = 0;
            clientOptions.Retry.NetworkTimeout = TimeSpan.FromSeconds(20);
            var client = !string.IsNullOrWhiteSpace(acs.ConnectionString) ? new EmailClient(acs.ConnectionString, clientOptions)
                : new EmailClient(new Uri(acs.Endpoint!), new AzureKeyCredential(acs.AccessKey!), clientOptions);
            var operation = new EmailSendOperation(operationId, client);
            do
            {
                await operation.UpdateStatusAsync(ct);
                if (!operation.HasCompleted) await Task.Delay(TimeSpan.FromSeconds(2), ct);
            } while (!operation.HasCompleted);
            report["acsOperationCompleted"] = operation.HasCompleted;
            if (operation.HasValue) report["acsOperationStatus"] = operation.Value.Status.ToString();
            report["testCompleted"] = true;
            return 0;
        }
        catch (Exception error)
        {
            report["stage"] = stage;
            report["exceptionDiagnostic"] = EmailProviderFailureDiagnostic.FromException(error) with { Stage = stage };
            report["code"] = error switch {
                InvalidOperationException invalid when SafeCode(invalid.Message) && invalid.Message.StartsWith("EMAIL_TEST_") => invalid.Message,
                MySqlException sql => "EMAIL_TEST_MYSQL_" + sql.Number,
                RequestFailedException request => "EMAIL_TEST_AZURE_HTTP_" + request.Status,
                ServiceBusException bus => "EMAIL_TEST_BUS_" + bus.Reason,
                OperationCanceledException => "EMAIL_TEST_TIMEOUT_NO_AUTOMATIC_RESEND",
                _ => "EMAIL_TEST_FAILED_NO_AUTOMATIC_RESEND" };
            return 1;
        }
        finally
        {
            report["finishedAtUtc"] = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            if (Directory.Exists(root)) await File.WriteAllTextAsync(reportPath, json);
            Console.WriteLine(json);
        }
    }

    private static bool SafeCode(string? code) => !string.IsNullOrWhiteSpace(code) && code.Length <= 100
        && code.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');
    private static async Task<long> Scalar(MySqlConnection db, string sql, CancellationToken ct)
    { using var query = new MySqlCommand(sql, db); return Convert.ToInt64(await query.ExecuteScalarAsync(ct)); }

    public static async Task<int> InspectAsync(IConfiguration config)
    {
        var report = new Dictionary<string, object?> { ["mode"] = "local_real_email_inspect_read_only",
            ["messagesPublished"] = 0, ["messagesConsumed"] = 0, ["newProviderCalls"] = 0 };
        try
        {
            if (!File.Exists("DocuArchiCore.csproj")) throw new ArgumentException();
            using var journal = JsonDocument.Parse(await File.ReadAllTextAsync(".local/email-tests/real-send-journal.json"));
            var run = journal.RootElement.GetProperty("runId").GetString();
            using var original = JsonDocument.Parse(await File.ReadAllTextAsync(".local/email-tests/real-send-result.json"));
            var id = original.RootElement.GetProperty("outboxId").GetInt32();
            var message = original.RootElement.GetProperty("messageId").GetString();
            var connection = config.GetConnectionString("MySqlConnection_email_local")!;
            var settings = new MySqlConnectionStringBuilder(connection);
            if (settings.Database != "email_s246_local" || settings.Port != 33460
                || !(settings.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || IPAddress.TryParse(settings.Server, out var ip) && IPAddress.IsLoopback(ip))) throw new ArgumentException();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var repository = new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email_local")), NullLogger<RepositorioCorreo>.Instance);
            var row = await repository.ObtenerOutboxPorIdAsync(id, "email_local", timeout.Token);
            if (!row.success || row.data is null || row.data.MessageId != message || row.data.CorrelationId != run)
                throw new InvalidOperationException();
            report["outboxId"] = id;
            report["outboxState"] = row.data.EstadoEnvio;
            report["casVersionIncludingPublication"] = row.data.Intento;
            report["providerIdentifierPresent"] = !string.IsNullOrWhiteSpace(row.data.ProviderMessageId);
            if (SafeCode(row.data.ErrorCode)) report["outboxErrorCode"] = row.data.ErrorCode;
            var options = new ServiceBusClientOptions(); options.RetryOptions.MaxRetries = 0;
            options.RetryOptions.TryTimeout = TimeSpan.FromSeconds(12);
            await using var client = new ServiceBusClient(config["EmailDispatch:Broker:ConnectionString"], options);
            await using var receiver = client.CreateReceiver(config["EmailDispatch:Broker:QueueName"],
                new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter, PrefetchCount = 0 });
            var messages = await receiver.PeekMessagesAsync(100, cancellationToken: timeout.Token);
            var own = messages.SingleOrDefault(m => m.MessageId == message && m.CorrelationId == run);
            report["ownMessagePresentInDlq"] = own is not null;
            if (own is not null && SafeCode(own.DeadLetterReason)) report["deadLetterReason"] = own.DeadLetterReason;
            report["checkedAtUtc"] = DateTime.UtcNow;
            return 0;
        }
        catch (Exception error)
        {
            report["code"] = "EMAIL_TEST_INSPECTION_NOT_VERIFIED";
            report["inspectionExceptionType"] = error.GetType().Name;
            if (error is ServiceBusException bus) report["inspectionBrokerReason"] = bus.Reason.ToString();
            if (error is RequestFailedException request) report["inspectionHttpStatus"] = request.Status;
            var socketCodes = new List<string>();
            for (Exception? current = error; current is not null; current = current.InnerException)
                if (current is System.Net.Sockets.SocketException socket) socketCodes.Add(socket.SocketErrorCode.ToString());
            if (socketCodes.Count > 0) report["inspectionSocketCodes"] = socketCodes;
            return 1;
        }
        finally
        {
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(".local/email-tests/real-send-inspection.json", json);
            Console.WriteLine(json);
        }
    }
}
