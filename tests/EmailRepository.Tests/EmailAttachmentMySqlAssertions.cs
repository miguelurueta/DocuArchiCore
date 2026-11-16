using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email.Attachments;
using MySql.Data.MySqlClient;
using Xunit;
using Microsoft.Extensions.Options;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MiApp.DTOs.DTOs.Email.Queue;
using Moq;

internal static class EmailAttachmentMySqlAssertions
{
    // Invoked inside the existing disposable MySQL fixture, never the business database.
    public static async Task VerifyAsync(MySqlConnection connection, IRepositorioCorreo repository)
    {
        async Task Execute(string sql) { using var cmd = new MySqlCommand(sql, connection); await cmd.ExecuteNonQueryAsync(); }
        await Execute(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "001-adjuntos-correo.sql")));
        var metadata = new RaEmailOutboxAdjunto { ReferenciaArchivo = new string('a', 32), NombreArchivo = "Respuesta.pdf",
            TipoContenido = "application/pdf", TamanoBytes = 3, HashSha256 = new string('b', 64), Orden = 1,
            RolAdjunto = "PRINCIPAL", CreatedBy = "9" };
        async Task<int> Register(string message)
        {
            var result = await repository.RegistrarDespachoConAdjuntosAtomicoAsync(
                new() { MessageId = message, CorrelationId = "attachment-test", IdempotencyKey = message, CodigoProceso = "TEST",
                    FromEmail = "sender@example.com", ToEmails = "[]", Subject = "Attachments", EstadoEnvio = "EN_COLA",
                    CantidadAdjuntos = 1, HashManifiestoAdjuntos = EmailAttachmentManifest.Hash([metadata]) },
                new() { MessageId = message, CorrelationId = "attachment-test", IdempotencyKey = message, CodigoProceso = "TEST" },
                new() { MessageId = message, CorrelationId = "attachment-test", EstadoEnvio = "EN_COLA", CodigoProceso = "TEST" },
                [metadata], "email");
            return result.success ? result.data : 0;
        }
        await Execute("CREATE TRIGGER reject_attachment BEFORE INSERT ON ra_email_outbox_adjunto FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Synthetic attachment insert failure'");
        try
        {
            Assert.Equal(0, await Register("attachment-rollback"));
            foreach (var table in new[] { "ra_email_outbox", "ra_email_idempotencia", "ra_email_estado" })
            {
                using var count = new MySqlCommand($"SELECT COUNT(*) FROM {table} WHERE message_id = 'attachment-rollback'", connection);
                Assert.Equal(0L, Convert.ToInt64(await count.ExecuteScalarAsync()));
            }
            using var attachmentCount = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox_adjunto", connection);
            Assert.Equal(0L, Convert.ToInt64(await attachmentCount.ExecuteScalarAsync()));
        }
        finally { await Execute("DROP TRIGGER reject_attachment"); }
        var id = await Register("attachment-ok"); Assert.True(id > 0);
        var saved = await repository.ObtenerAdjuntosAsync(id, "email");
        Assert.True(saved.success);
        Assert.Equal(metadata.HashSha256, Assert.Single(saved.data).HashSha256);
        var outbox = await repository.ObtenerOutboxPorIdAsync(id, "email");
        Assert.Equal(1, outbox.data!.CantidadAdjuntos);
        Assert.Equal(EmailAttachmentManifest.Hash(saved.data), outbox.data.HashManifiestoAdjuntos);
        using var delete = new MySqlCommand("DELETE FROM ra_email_outbox WHERE id_email_outbox = @id", connection);
        delete.Parameters.AddWithValue("@id", id);
        Assert.Equal(1451, (await Assert.ThrowsAsync<MySqlException>(() => delete.ExecuteNonQueryAsync())).Number);
        using var duplicate = new MySqlCommand("INSERT INTO ra_email_outbox_adjunto (id_email_outbox,referencia_archivo,nombre_archivo,tipo_contenido,tamano_bytes,hash_sha256,orden,rol_adjunto,created_by) SELECT id_email_outbox,referencia_archivo,nombre_archivo,tipo_contenido,tamano_bytes,hash_sha256,orden,rol_adjunto,created_by FROM ra_email_outbox_adjunto WHERE id_email_outbox = @id", connection);
        duplicate.Parameters.AddWithValue("@id", id);
        Assert.Equal(1062, (await Assert.ThrowsAsync<MySqlException>(() => duplicate.ExecuteNonQueryAsync())).Number);
        await VerifySnapshotRetryAsync(repository);
    }

    private static async Task VerifySnapshotRetryAsync(IRepositorioCorreo repository)
    {
        var root = Path.Combine(Path.GetTempPath(), "email-attachment-mysql", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var originalBytes = new byte[] { 1, 2, 3 };
            var source = new Mock<IEmailAttachmentSource>();
            source.Setup(s => s.OpenAuthorizedAsync(It.IsAny<EmailAttachmentSourceRequest>(), It.IsAny<EmailAttachmentContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => new MemoryStream(originalBytes));
            var scanner = new Mock<IEmailAttachmentScanner>();
            scanner.Setup(s => s.IsSafeAsync(It.IsAny<Stream>(), "application/pdf", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var policy = Options.Create(new EmailAttachmentOptions { Enabled = true, StorageRoot = root });
            var store = new FileEmailAttachmentStore(policy, source.Object, scanner.Object);
            var context = new EmailAttachmentContext(2, 9, "email", "TEST", "document", "123");
            var reference = await store.PrepareAsync(new("source-123", "Respuesta.pdf", "application/pdf"), context, default);
            var prepared = await store.DescribeAsync(reference, context, default);
            var outbox = new RaEmailOutbox { MessageId = "attachment-retry", CorrelationId = "attachment-retry", CodigoProceso = "TEST",
                IdempotencyKey = "attachment-retry", FromEmail = "sender@example.com", ToEmails = "[]", Subject = "Snapshot retry",
                EstadoEnvio = "EN_COLA", CantidadAdjuntos = 1, HashManifiestoAdjuntos = EmailAttachmentManifest.Hash([prepared.Metadata]) };
            var inserted = await repository.RegistrarDespachoConAdjuntosAtomicoAsync(outbox,
                new() { MessageId = outbox.MessageId, CorrelationId = outbox.CorrelationId, CodigoProceso = "TEST", IdempotencyKey = outbox.IdempotencyKey },
                new() { MessageId = outbox.MessageId, CorrelationId = outbox.CorrelationId, CodigoProceso = "TEST", EstadoEnvio = "EN_COLA" },
                [prepared.Metadata], "email");
            Assert.True(inserted.success);
            var provider = new Mock<IEmailProvider>(MockBehavior.Strict);
            var withAttachments = provider.As<IEmailAttachmentProvider>();
            var observed = new List<byte[]>();
            withAttachments.Setup(p => p.SendWithAttachmentsAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<IReadOnlyList<EmailAttachmentContent>>(), It.IsAny<CancellationToken>()))
                .Callback<RaEmailOutbox, IReadOnlyList<EmailAttachmentContent>, CancellationToken>((_, files, _) => observed.Add(Assert.Single(files).Bytes.ToArray()))
                .ReturnsAsync(() => observed.Count == 1 ? new EmailProviderResult(false) : new EmailProviderResult(true, "provider-accepted"));
            var resolver = new Mock<IEmailProviderResolver>(); resolver.Setup(r => r.Resolve("AZURE_ACS")).Returns(provider.Object);
            var worker = new ProcesadorMensajeCorreo(repository, resolver.Object, Options.Create(new EmailQueueOptions { MaxRetries = 3 }), store, policy);
            var message = new EmailQueueMessageV1 { IdEmailOutbox = inserted.data, MessageId = outbox.MessageId,
                CorrelationId = outbox.CorrelationId, ProveedorEnvio = "AZURE_ACS" };
            Assert.False((await worker.ProcesarAsync(message, 1, "email", default)).Confirmar);
            Assert.Equal("REINTENTO", (await repository.ObtenerOutboxPorIdAsync(inserted.data, "email")).data!.EstadoEnvio);
            Array.Fill(originalBytes, (byte)9);
            source.Reset(); // Retrying must not depend on a source which may no longer exist.
            Assert.True((await worker.ProcesarAsync(message, 2, "email", default)).Confirmar);
            Assert.Equal("ENVIADO", (await repository.ObtenerOutboxPorIdAsync(inserted.data, "email")).data!.EstadoEnvio);
            Assert.Equal(2, observed.Count);
            Assert.All(observed, bytes => Assert.Equal(new byte[] { 1, 2, 3 }, bytes));
            source.VerifyNoOtherCalls();
        }
        finally { Directory.Delete(root, recursive: true); }
    }
}
