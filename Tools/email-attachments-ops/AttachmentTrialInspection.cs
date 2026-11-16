using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email.Attachments;
using MySql.Data.MySqlClient;

internal static class AttachmentTrialInspection
{
    public static async Task<int> RunAsync(IConfiguration config, bool largeAttachment = false, bool decreeAttachment = false)
    {
        var report = new Dictionary<string, object?> { ["mode"] = "attachment_post_send_integrity_and_owned_local_backup",
            ["emailsSubmitted"] = 0, ["databaseWrites"] = 0, ["filesDeleted"] = 0,
            ["automaticCleanupEnabled"] = false, ["disasterRecoveryBackupVerified"] = false };
        try
        {
            if (!File.Exists("DocuArchiCore.csproj")) throw new ArgumentException();
            var connection = new MySqlConnectionStringBuilder(config.GetConnectionString("MySqlConnection_email_local"));
            if (connection.Database != "email_s246_local" || connection.Port != 33460
                || !(connection.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || IPAddress.TryParse(connection.Server, out var ip) && IPAddress.IsLoopback(ip))) throw new ArgumentException();
            using var result = JsonDocument.Parse(await File.ReadAllTextAsync(decreeAttachment ? ".local/email-tests/acs-attachment-decreto1080-result.json" : largeAttachment ? ".local/email-tests/acs-attachment-4mib-result.json" : ".local/email-tests/acs-attachment-result.json"));
            var expected = result.RootElement;
            var id = expected.GetProperty("outboxId").GetInt32();
            if (!expected.GetProperty("workerStopped").GetBoolean()) throw new InvalidOperationException();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            var ct = timeout.Token;
            var repository = new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "email_local")), NullLogger<RepositorioCorreo>.Instance);
            var parent = await repository.ObtenerOutboxPorIdAsync(id, "email_local", ct);
            var files = await repository.ObtenerAdjuntosAsync(id, "email_local", ct);
            if (!parent.success || parent.data is null || parent.data.MessageId != expected.GetProperty("messageId").GetString()
                || parent.data.CorrelationId != expected.GetProperty("runId").GetString() || parent.data.EstadoEnvio != "ENVIADO"
                || parent.data.CantidadAdjuntos != 1 || !files.success || files.data?.Count != 1
                || parent.data.HashManifiestoAdjuntos != EmailAttachmentManifest.Hash(files.data)) throw new InvalidOperationException();
            var file = files.data[0];
            if (file.IdEmailOutbox != id || file.ReferenciaArchivo != expected.GetProperty("attachmentReference").GetString()
                || file.HashSha256 != expected.GetProperty("fixturePdfSha256").GetString()) throw new InvalidOperationException();
            var policy = AttachmentTrialSupport.Policy(config);
            var store = new FileEmailAttachmentStore(Options.Create(policy), new DeniedEmailAttachmentSource(), new DeniedEmailAttachmentScanner());
            var actual = await store.ReadVerifiedAsync(file, ct);
            if (!actual.Bytes.AsSpan().SequenceEqual(decreeAttachment ? SelectedPdfTrial.Read() : AttachmentTestFixture.Pdf(largeAttachment ? 4 * 1024 * 1024 : 0))) throw new InvalidOperationException();
            report["outboxId"] = id;
            report["outboxState"] = parent.data.EstadoEnvio;
            report["attachmentRows"] = files.data.Count;
            report["manifestAndFileIntegrityVerified"] = true;
            report["fileReadAfterWorkerProcessExited"] = true;
            report["attachmentSha256"] = file.HashSha256;
            report["attachmentBytes"] = actual.Bytes.Length;
            var historical = new List<object>();
            foreach (var name in decreeAttachment
                ? new[] { "real-send-result.json", "acs-diagnostic-result.json", "acs-corrected-result.json", "acs-attachment-result.json", "acs-attachment-4mib-result.json" }
                : largeAttachment
                ? new[] { "real-send-result.json", "acs-diagnostic-result.json", "acs-corrected-result.json", "acs-attachment-result.json" }
                : new[] { "real-send-result.json", "acs-diagnostic-result.json", "acs-corrected-result.json" })
            {
                using var oldReport = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(".local/email-tests", name), ct));
                var old = oldReport.RootElement;
                var historyId = old.GetProperty("outboxId").GetInt32();
                var previous = await repository.ObtenerOutboxPorIdAsync(historyId, "email_local", ct);
                if (!previous.success || previous.data is null || previous.data.MessageId != old.GetProperty("messageId").GetString()
                    || previous.data.CorrelationId != old.GetProperty("runId").GetString()
                    || previous.data.EstadoEnvio != old.GetProperty("outboxState").GetString()) throw new InvalidOperationException();
                historical.Add(new { outboxId = historyId, state = previous.data.EstadoEnvio, identityAndStateUnchanged = true });
            }
            report["historicalOutboxes"] = historical;
            var backupRoot = Path.GetFullPath(Path.Combine(".local/email-tests/attachments-backup", "outbox-" + id));
            for (DirectoryInfo? dir = new(backupRoot); dir is not null; dir = dir.Parent)
                if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidOperationException();
            Directory.CreateDirectory(backupRoot);
            foreach (var extension in new[] { ".bin", ".json" })
            {
                var source = Path.Combine(policy.StorageRoot, file.ReferenciaArchivo + extension);
                var destination = Path.Combine(backupRoot, file.ReferenciaArchivo + extension);
                if ((File.GetAttributes(source) & FileAttributes.ReparsePoint) != 0) throw new InvalidOperationException();
                if (new FileInfo(source).Length > policy.MaxFileBytes) throw new InvalidOperationException();
                var bytes = await File.ReadAllBytesAsync(source, ct);
                if (File.Exists(destination))
                {
                    if ((File.GetAttributes(destination) & FileAttributes.ReparsePoint) != 0
                        || !(await File.ReadAllBytesAsync(destination, ct)).AsSpan().SequenceEqual(bytes)) throw new InvalidOperationException();
                }
                else
                {
                    await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
                    await output.WriteAsync(bytes, ct); output.Flush(flushToDisk: true);
                }
                if (!SHA256.HashData(await File.ReadAllBytesAsync(destination, ct)).AsSpan().SequenceEqual(SHA256.HashData(bytes)))
                    throw new InvalidOperationException();
            }
            report["ownedLocalBackupVerified"] = true;
            report["backupOnSameDisk"] = string.Equals(Path.GetPathRoot(backupRoot), Path.GetPathRoot(policy.StorageRoot), StringComparison.OrdinalIgnoreCase);
            report["retentionDays"] = config.GetValue<int?>("EmailDispatch:Attachments:RetentionDays");
            return 0;
        }
        catch { report["code"] = "EMAIL_ATTACHMENT_POST_SEND_INSPECTION_NOT_VERIFIED"; return 1; }
        finally
        {
            report["checkedAtUtc"] = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(decreeAttachment ? ".local/email-tests/acs-attachment-decreto1080-inspection.json" : largeAttachment ? ".local/email-tests/acs-attachment-4mib-inspection.json" : ".local/email-tests/acs-attachment-inspection.json", json);
            Console.WriteLine(json);
        }
    }
}
