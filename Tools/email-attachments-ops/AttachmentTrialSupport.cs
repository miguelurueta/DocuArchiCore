using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MiApp.Services.Service.Email.Attachments;
using MySql.Data.MySqlClient;

internal static class AttachmentTrialSupport
{
    internal static EmailAttachmentOptions Policy(IConfiguration config)
    {
        var policy = config.GetSection("EmailDispatch:Attachments").Get<EmailAttachmentOptions>() ?? new();
        policy.Enabled = true; // Explicit test process only. Never modifies the API/profile flag.
        var ownedRoot = Path.GetFullPath(".local/email-tests/attachments");
        if (!policy.IsValid() || !string.Equals(Path.GetFullPath(policy.StorageRoot), ownedRoot, StringComparison.OrdinalIgnoreCase)
            || !Directory.Exists(ownedRoot)) throw new InvalidOperationException("EMAIL_TEST_ATTACHMENT_STORAGE_NOT_OWNED");
        for (DirectoryInfo? dir = new(ownedRoot); dir is not null; dir = dir.Parent)
            if ((dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidOperationException("EMAIL_TEST_ATTACHMENT_STORAGE_REPARSE_POINT");
        return policy;
    }

    internal static FileEmailAttachmentStore Store(IConfiguration config, EmailAttachmentContext context, EmailAttachmentOptions policy)
    {
        var scanner = config.GetSection("EmailDispatch:Attachments:Scanner").Get<EmailAttachmentScannerOptions>() ?? new();
        if (scanner.Provider != "ClamD" || !scanner.IsValid()) throw new InvalidOperationException("EMAIL_TEST_ATTACHMENT_SCANNER_INVALID");
        return new(Options.Create(policy), new AttachmentTestFixture.Source(context),
            new ClamAvEmailAttachmentScanner(Options.Create(scanner), Options.Create(policy)));
    }

    internal static async Task PrepareAsync(IConfiguration config, MySqlConnection db, Dictionary<string, object?> report, CancellationToken ct)
    {
        var policy = Policy(config);
        var required = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "ra_email_outbox.cantidad_adjuntos", "ra_email_outbox.hash_manifiesto_adjuntos",
            "ra_email_outbox_adjunto.id_email_outbox_adjunto", "ra_email_outbox_adjunto.id_email_outbox",
            "ra_email_outbox_adjunto.referencia_archivo", "ra_email_outbox_adjunto.nombre_archivo",
            "ra_email_outbox_adjunto.tipo_contenido", "ra_email_outbox_adjunto.tamano_bytes", "ra_email_outbox_adjunto.hash_sha256",
            "ra_email_outbox_adjunto.orden", "ra_email_outbox_adjunto.rol_adjunto", "ra_email_outbox_adjunto.nombre_gabinete_origen",
            "ra_email_outbox_adjunto.id_documento_origen", "ra_email_outbox_adjunto.version_origen",
            "ra_email_outbox_adjunto.created_at", "ra_email_outbox_adjunto.created_by" };
        using (var command = new MySqlCommand("SELECT TABLE_NAME,COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_email_outbox','ra_email_outbox_adjunto')", db))
        {
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct)) required.Remove(reader.GetString(0) + "." + reader.GetString(1));
        }
        if (required.Count > 0) throw new InvalidOperationException("EMAIL_TEST_ATTACHMENT_SCHEMA_MISSING");
        report["attachmentSchemaVerified"] = true;
        var bytes = AttachmentTestFixture.Pdf();
        var scannerOptions = config.GetSection("EmailDispatch:Attachments:Scanner").Get<EmailAttachmentScannerOptions>() ?? new();
        var scanner = new ClamAvEmailAttachmentScanner(Options.Create(scannerOptions), Options.Create(policy));
        using var input = new MemoryStream(bytes, writable: false);
        if (!await scanner.IsSafeAsync(input, "application/pdf", ct)) throw new InvalidOperationException("EMAIL_TEST_PDF_SCANNER_REJECTED");
        if (!await LocalEmailScannerChecks.CheckDetectionAsync(scannerOptions)) throw new InvalidOperationException("EMAIL_TEST_SCANNER_DETECTION_NOT_VERIFIED");
        report["realPdfScanPassed"] = true;
        report["realMalwareDetectionControlPassed"] = true;
        report["fixturePdfSha256"] = Convert.ToHexStringLower(SHA256.HashData(bytes));
        report["fixturePdfByteCount"] = bytes.Length;
        report["fixturePdfFileName"] = AttachmentTestFixture.FileName;
        report["sourceIsSyntheticFixtureOnly"] = true;
        report["businessDocumentAuthorizerChanged"] = false;
        report["persistentAttachmentFlag"] = config.GetValue<bool>("EmailDispatch:Attachments:Enabled");
        report["retentionDays"] = config.GetValue<int?>("EmailDispatch:Attachments:RetentionDays");
        report["automaticDeletionPerformed"] = false;
        var artifactRoot = Path.GetFullPath(".local/email-tests/attachment-fixture");
        Directory.CreateDirectory(artifactRoot);
        var artifact = Path.Combine(artifactRoot, AttachmentTestFixture.FileName);
        if (File.Exists(artifact) && !(await File.ReadAllBytesAsync(artifact, ct)).AsSpan().SequenceEqual(bytes))
            throw new InvalidOperationException("EMAIL_TEST_PDF_FIXTURE_FILE_CONFLICT");
        await File.WriteAllBytesAsync(artifact, bytes, ct);
        // A unique owned file tests durable storage without deleting any prepared/committed attachment.
        var probe = Path.Combine(policy.StorageRoot, "probe-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            await using (var output = new FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            { await output.WriteAsync(bytes, ct); output.Flush(flushToDisk: true); }
            if (!(await File.ReadAllBytesAsync(probe, ct)).AsSpan().SequenceEqual(bytes)) throw new InvalidOperationException("EMAIL_TEST_STORAGE_PROBE_FAILED");
            report["storageDurableWriteReadPassed"] = true;
        }
        finally { if (File.Exists(probe)) File.Delete(probe); }
    }
}
