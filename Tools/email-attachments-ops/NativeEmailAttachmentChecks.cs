using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Attachments;
using MiApp.Services.Service.Email.Queue;
using MySql.Data.MySqlClient;

internal static class NativeEmailAttachmentChecks
{
    private static readonly string[] Tables = ["ra_email_proveedor", "ra_email_tipo_envio", "ra_email_estado_catalogo",
        "ra_email_proceso", "ra_email_outbox", "ra_email_idempotencia", "ra_email_estado", "ra_email_outbox_adjunto",
        "ra_email_configuracion_empresa"];
    internal sealed record Check(string Name, string Status, string? Code = null);

    public static async Task<int> RunAsync(IConfiguration configuration, string alias)
    {
        var checks = new List<Check>();
        var run = Guid.NewGuid().ToString("N");
        var testDatabase = "email_s246_test_" + run[..16];
        var sourceString = configuration.GetConnectionString("mysqlconnection_" + alias);
        if (string.IsNullOrWhiteSpace(sourceString)) throw new ArgumentException();
        var sourceSettings = new MySqlConnectionStringBuilder(sourceString);
        if (!(sourceSettings.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || (IPAddress.TryParse(sourceSettings.Server, out var server) && IPAddress.IsLoopback(server))))
            throw new ArgumentException();
        var root = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "DocuArchiCore.csproj"))) root = root.Parent;
        if (root is null) throw new ArgumentException();
        var files = Path.Combine(root.FullName, ".tmp", "native-da", run, "snapshots");
        var evidence = Path.Combine(root.FullName, "Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Evidencias/native-da-latest.json");
        var report = new Dictionary<string, object?> { ["startedAtUtc"] = DateTime.UtcNow, ["sourceAlias"] = alias,
            ["sameServerAsSourceAlias"] = true, ["sourceDmlIssued"] = false, ["sourceSchemaModified"] = false,
            ["cabinetTouched"] = false, ["providerSimulated"] = true, ["scannerSimulated"] = true,
            ["emailSent"] = false, ["temporaryDatabase"] = testDatabase, ["checks"] = checks };
        var created = false;
        await using var source = new MySqlConnection(sourceString);
        await source.OpenAsync();
        var sourceDatabase = source.Database;
        var baseline = await FingerprintAsync(source);
        report["sourceSchemaFingerprintBefore"] = baseline;
        try
        {
            report["serverVersion"] = source.ServerVersion;
            report["sourceDatabase"] = sourceDatabase;
            checks.Add(new("native_connection", "passed"));
            var sourceColumns = await ColumnsAsync(source, "ra_email_outbox");
            var missing = new[] { "cantidad_adjuntos", "hash_manifiesto_adjuntos" }.Where(c => !sourceColumns.Contains(c)).ToArray();
            report["missingSourceOutboxColumns"] = missing;
            checks.Add(new("source_attachment_schema_ready", missing.Length == 0 ? "passed" : "blocked", missing.Length == 0 ? null : "EMAIL_MANIFEST_COLUMNS_MISSING"));
            await CheckApiAsync(checks);
            await ExecuteAsync(source, "CREATE DATABASE " + Identifier(testDatabase) + " CHARACTER SET utf8");
            created = true;
            var testSettings = new MySqlConnectionStringBuilder(sourceString) { Database = testDatabase };
            await using var db = new MySqlConnection(testSettings.ConnectionString);
            await db.OpenAsync();
            await ExecuteAsync(db, "CREATE TABLE empresa_gestion_documental (ID_EMPRESA INT UNSIGNED NOT NULL PRIMARY KEY) ENGINE=InnoDB");
            await ExecuteAsync(db, "SET FOREIGN_KEY_CHECKS=0");
            foreach (var table in Tables)
            {
                using var show = new MySqlCommand("SHOW CREATE TABLE " + Identifier(table), source) { CommandTimeout = 15 };
                await using var reader = await show.ExecuteReaderAsync();
                Require(await reader.ReadAsync(), "EMAIL_SOURCE_TABLE_MISSING");
                var ddl = reader.GetString(1);
                Require(ddl.Contains("ENGINE=InnoDB", StringComparison.OrdinalIgnoreCase), "EMAIL_TABLE_NOT_TRANSACTIONAL");
                ddl = ddl.Replace(Identifier(sourceDatabase) + ".", Identifier(testDatabase) + ".", StringComparison.Ordinal);
                await ExecuteAsync(db, ddl);
            }
            await ExecuteAsync(db, "SET FOREIGN_KEY_CHECKS=1");
            checks.Add(new("clone_native_email_schema_only", "passed"));
            await SeedAsync(db);
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
                ["DbEngine"] = "mysql", ["ConnectionStrings:mysqlconnection_native"] = testSettings.ConnectionString }).Build();
            var engine = new DapperCrudEngine(new DbConnectionFactoryImpl(config, "native"));
            var repository = new RepositorioCorreo(engine, NullLogger<RepositorioCorreo>.Instance);
            var context = new EmailAttachmentContext(2, 9, "native", "TEST", "document", "123");
            var policy = Options.Create(new EmailAttachmentOptions { Enabled = true, StorageRoot = files });
            Directory.CreateDirectory(files);
            var origin = new SyntheticSource();
            var store = new FileEmailAttachmentStore(policy, origin, new SyntheticScanner());
            var preparedRef = await store.PrepareAsync(new("synthetic-original", "Respuesta.pdf", "application/pdf", "PRINCIPAL"), context, default);
            var prepared = await store.DescribeAsync(preparedRef, context, default);
            if (missing.Length > 0)
            {
                var attempt = await RegisterAsync(repository, prepared.Metadata, "missing-columns");
                Require(!attempt.success, "EXPECTED_MISSING_COLUMN_REJECTION");
                Require(await CountMessageAsync(db, "missing-columns") == 0, "PARTIAL_OUTBOX_REMAINED");
                checks.Add(new("unmodified_schema_blocks_attachments_atomically", "passed"));
            }
            foreach (var column in missing)
                await ExecuteAsync(db, column == "cantidad_adjuntos"
                    ? "ALTER TABLE ra_email_outbox ADD COLUMN cantidad_adjuntos INT UNSIGNED NOT NULL DEFAULT 0"
                    : "ALTER TABLE ra_email_outbox ADD COLUMN hash_manifiesto_adjuntos CHAR(64) CHARACTER SET ascii COLLATE ascii_bin DEFAULT NULL");
            report["testSchemaOnlyManifestColumnsAdded"] = missing;
            await CaseAsync(checks, "fourth_insert_failure_rolls_back_every_table", async () =>
            {
                // Duplicate order fails in MySQL itself, after the parent/reservation/state and first attachment.
                var a = new Dictionary<string, object> { ["referencia_archivo"] = prepared.Metadata.ReferenciaArchivo,
                    ["nombre_archivo"] = "Respuesta.pdf", ["tipo_contenido"] = "application/pdf", ["tamano_bytes"] = 1,
                    ["hash_sha256"] = new string('a', 64), ["orden"] = 1, ["rol_adjunto"] = "ANEXO", ["created_by"] = "9" };
                QueryOptions Q(string table, Dictionary<string, object> values) => new() { TableName = table, DefaultAlias = "native", ReglasValidacionCampo = values };
                var failed = await engine.InsertDispatchWithAttachmentsAtomicAsync(
                    Q("ra_email_outbox", new() { ["message_id"] = "rollback-native", ["correlation_id"] = "rollback-native",
                        ["from_email"] = "sender@example.invalid", ["to_emails"] = "[]", ["subject"] = "Synthetic", ["estado_envio"] = "EN_COLA" }),
                    Q("ra_email_idempotencia", new() { ["message_id"] = "rollback-native", ["correlation_id"] = "rollback-native", ["idempotency_key"] = "rollback-native" }),
                    Q("ra_email_estado", new() { ["message_id"] = "rollback-native", ["correlation_id"] = "rollback-native", ["estado_envio"] = "EN_COLA" }),
                    [Q("ra_email_outbox_adjunto", a), Q("ra_email_outbox_adjunto", a)]);
                Require(!failed.Success, "DUPLICATE_ORDER_NOT_REJECTED");
                // Test-only inspection of the server-only cause; never serialize it or broaden the public contract.
                var cause = failed.GetType().GetProperty("Cause", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(failed);
                Require(cause is DatabaseOperationDiagnosticException diagnostic
                    && diagnostic.Diagnostic.Operation == "insert-attachment"
                    && diagnostic.Diagnostic.Cause is MySqlException { Number: 1062 }, "FAILURE_WAS_NOT_ATTACHMENT_UNIQUE_CONSTRAINT");
                foreach (var table in new[] { "ra_email_outbox", "ra_email_idempotencia", "ra_email_estado" })
                    Require(await ScalarAsync(db, "SELECT COUNT(*) FROM " + Identifier(table) + " WHERE message_id='rollback-native'") == 0, "PARTIAL_TRANSACTION_REMAINED");
                Require(await ScalarAsync(db, "SELECT COUNT(*) FROM ra_email_outbox_adjunto") == 0, "ATTACHMENT_NOT_ROLLED_BACK");
            });
            var provider = new SyntheticProvider();
            var queue = new SyntheticQueue();
            var service = new ServicioDespachoCorreo(repository, queue, new IdempotencyKeyFactory(),
                Options.Create(new EmailDispatchOptions { DefaultDbAlias = "native" }), NullLogger<ServicioDespachoCorreo>.Instance,
                null, store, new SyntheticContext(context), policy);
            var worker = new ProcesadorMensajeCorreo(repository, new SyntheticResolver(provider),
                Options.Create(new EmailQueueOptions { MaxRetries = 3 }), store, policy);
            async Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<RespuestaEnvioCorreoDto>> Dispatch(string key, params string[] references)
                => await service.SolicitarEnvioAsync(new SolicitudEnvioCorreoDto { CodigoProceso = "TEST", EntidadNegocio = "document",
                    IdEntidadNegocio = "123", CorrelationId = "native-" + key, IdempotencyKey = key, Subject = "Synthetic native test",
                    TextBody = "No external delivery", To = [new() { Email = "recipient@example.invalid" }], Adjuntos = references }, "native", 2, CancellationToken.None);
            await CaseAsync(checks, "dispatch_and_worker_without_attachments", async () =>
            {
                var dispatched = await Dispatch("empty"); Require(dispatched.success, "EMPTY_DISPATCH_FAILED");
                var handled = await worker.ProcesarAsync(queue.Last!, 1, "native", default);
                Require(handled.Confirmar && provider.LastAttachments.Count == 0, "EMPTY_MESSAGE_NOT_SENT");
            });
            await CaseAsync(checks, "dispatch_manifest_and_attachment_rows_are_atomic", async () =>
            {
                var dispatched = await Dispatch("attached", preparedRef); Require(dispatched.success, "ATTACHED_DISPATCH_FAILED");
                var filesResult = await repository.ObtenerAdjuntosAsync(checked((int)dispatched.data.IdEmailOutbox), "native");
                var outbox = await repository.ObtenerOutboxPorIdAsync(checked((int)dispatched.data.IdEmailOutbox), "native");
                Require(filesResult.success && filesResult.data.Count == 1 && outbox.data!.CantidadAdjuntos == 1
                    && outbox.data.HashManifiestoAdjuntos == EmailAttachmentManifest.Hash(filesResult.data), "MANIFEST_NOT_PERSISTED");
                var handled = await worker.ProcesarAsync(queue.Last!, 1, "native", default);
                Require(handled.Confirmar && provider.LastAttachments.Count == 1, "ATTACHMENT_NOT_PASSED_TO_PROVIDER");
            });
            await CaseAsync(checks, "same_key_replays_without_second_publication", async () =>
            {
                var before = queue.Publications;
                var replay = await Dispatch("attached", preparedRef);
                Require(replay.success && replay.data.FueIdempotente && queue.Publications == before, "REPLAY_CREATED_ANOTHER_OPERATION");
            });
            await CaseAsync(checks, "attachment_foreign_key_restricts_parent_deletion", async () =>
            {
                var existing = await Dispatch("attached", preparedRef);
                Require(existing.success, "FOREIGN_KEY_FIXTURE_NOT_FOUND");
                using var delete = new MySqlCommand("DELETE FROM ra_email_outbox WHERE id_email_outbox=@id", db);
                delete.Parameters.AddWithValue("@id", existing.data.IdEmailOutbox);
                try { await delete.ExecuteNonQueryAsync(); throw new InvalidOperationException("PARENT_WITH_ATTACHMENT_WAS_DELETED"); }
                catch (MySqlException error) { Require(error.Number == 1451, "EXPECTED_FOREIGN_KEY_RESTRICTION"); }
            });
            await CaseAsync(checks, "size_limit_rejects_before_persistence_or_publication", async () =>
            {
                var before = queue.Publications;
                var limit = policy.Value.MaxFileBytes;
                try
                {
                    policy.Value.MaxFileBytes = 1;
                    var rejected = await Dispatch("too-large", preparedRef);
                    Require(!rejected.success && queue.Publications == before, "OVERSIZED_ATTACHMENT_WAS_QUEUED");
                }
                finally { policy.Value.MaxFileBytes = limit; }
            });
            await CaseAsync(checks, "same_key_different_attachment_conflicts", async () =>
            {
                origin.Content = Encoding.ASCII.GetBytes("%PDF-different-version");
                var different = await store.PrepareAsync(new("synthetic-original", "Respuesta.pdf", "application/pdf", "PRINCIPAL"), context, default);
                var conflict = await Dispatch("attached", different);
                Require(!conflict.success && conflict.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>().Any(e => e.Code == "EMAIL_IDEMPOTENCY_CONFLICT"), "CHANGED_ATTACHMENT_NOT_CONFLICTED");
            });
            await CaseAsync(checks, "retry_keeps_original_snapshot_after_source_change", async () =>
            {
                var dispatched = await Dispatch("retry", preparedRef); Require(dispatched.success, "RETRY_DISPATCH_FAILED");
                var message = queue.Last!;
                provider.RejectNext = true;
                Require(!(await worker.ProcesarAsync(message, 1, "native", default)).Confirmar, "RETRY_WAS_ACKED_EARLY");
                var first = provider.LastAttachments[0].Bytes.ToArray();
                origin.Deny = true;
                Require((await worker.ProcesarAsync(message, 2, "native", default)).Confirmar, "RETRY_NOT_CONFIRMED");
                Require(first.SequenceEqual(provider.LastAttachments[0].Bytes), "RETRY_CHANGED_BYTES");
                origin.Deny = false;
            });
            await CaseAsync(checks, "wrong_user_cannot_use_prepared_reference", async () =>
            {
                try { await store.DescribeAsync(preparedRef, context with { UserId = 10 }, default); throw new InvalidOperationException("ACCESS_WAS_GRANTED"); }
                catch (EmailAttachmentException e) { Require(e.Code == "EMAIL_ATTACHMENT_ACCESS_DENIED", "WRONG_ACCESS_ERROR"); }
            });
            foreach (var defect in new[] { "missing", "modified" })
                await CaseAsync(checks, defect + "_snapshot_blocks_entire_message", async () =>
                {
                    var reference = await store.PrepareAsync(new("synthetic-original", "Anexo.pdf", "application/pdf"), context, default);
                    var dispatched = await Dispatch(defect, reference); Require(dispatched.success, "DEFECT_FIXTURE_DISPATCH_FAILED");
                    var path = Path.Combine(files, reference + ".bin");
                    if (defect == "missing") File.Delete(path); else await File.WriteAllBytesAsync(path, [1, 2, 3]);
                    var before = provider.Calls;
                    var handled = await worker.ProcesarAsync(queue.Last!, 1, "native", default);
                    var state = await repository.ObtenerOutboxPorIdAsync(checked((int)dispatched.data.IdEmailOutbox), "native");
                    Require(!handled.Confirmar && handled.EnviarDlq && provider.Calls == before && state.data!.EstadoEnvio == "FALLIDO", "INCOMPLETE_MESSAGE_WAS_SENT");
                });
            await CaseAsync(checks, "isolated_api_http_to_native_database_and_worker", async () =>
                await NativeEmailApiChecks.RunAsync(root.FullName, testSettings.ConnectionString, files, preparedRef,
                    configuration, repository, worker, checks, report,
                    () => store.PrepareAsync(new("synthetic-original", "Different.pdf", "application/pdf"), context, default),
                    () => store.PrepareAsync(new("synthetic-original", "Workflow.pdf", "application/pdf"), context with { DatabaseAlias = "WF" }, default)));
        }
        catch (Exception e) { checks.Add(new("native_fixture_execution", "failed", SafeCode(e))); }
        finally
        {
            if (created)
            {
                try
                {
                    Require(testDatabase != sourceDatabase && Regex.IsMatch(testDatabase, "^email_s246_test_[0-9a-f]{16}$"), "UNSAFE_CLEANUP_TARGET");
                    await ExecuteAsync(source, "DROP DATABASE " + Identifier(testDatabase));
                    report["temporaryDatabaseRemoved"] = true;
                }
                catch (Exception e) { report["temporaryDatabaseRemoved"] = false; checks.Add(new("isolated_database_cleanup", "failed", SafeCode(e))); }
            }
            var after = await FingerprintAsync(source);
            report["sourceSchemaFingerprintAfter"] = after;
            checks.Add(new("source_email_schema_unchanged", baseline == after ? "passed" : "failed"));
            report["finishedAtUtc"] = DateTime.UtcNow;
            report["passed"] = checks.Count(c => c.Status == "passed");
            report["failed"] = checks.Count(c => c.Status == "failed");
            report["blocked"] = checks.Count(c => c.Status == "blocked");
            report["deploymentReady"] = false;
            Directory.CreateDirectory(Path.GetDirectoryName(evidence)!);
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(evidence, json);
            Console.WriteLine(json);
        }
        return checks.Any(c => c.Status == "failed") ? 1 : 0;
    }

    private static async Task CaseAsync(List<Check> checks, string name, Func<Task> test)
    { try { await test(); checks.Add(new(name, "passed")); } catch (Exception e) { checks.Add(new(name, "failed", SafeCode(e))); } }
    private static void Require(bool condition, string code) { if (!condition) throw new InvalidOperationException(code); }
    private static string SafeCode(Exception error) => error switch
    {
        MySqlException sql => "MYSQL_" + sql.Number,
        InvalidOperationException { Message: "API_START_NOT_CONFIRMED" } => "API_START_NOT_CONFIRMED",
        InvalidOperationException { Message: "API_BUILD_REQUIRED" } => "API_BUILD_REQUIRED",
        InvalidOperationException { Message: "FAILURE_WAS_NOT_ATTACHMENT_UNIQUE_CONSTRAINT" } => "FAILURE_WAS_NOT_ATTACHMENT_UNIQUE_CONSTRAINT",
        _ => "NATIVE_ASSERTION_OR_DEPENDENCY_FAILED"
    };
    private static string Identifier(string value) => Regex.IsMatch(value, "^[A-Za-z0-9_]+$") ? "`" + value + "`" : throw new ArgumentException();
    private static async Task ExecuteAsync(MySqlConnection db, string sql)
    { using var cmd = new MySqlCommand(sql, db) { CommandTimeout = 15 }; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<long> ScalarAsync(MySqlConnection db, string sql)
    { using var cmd = new MySqlCommand(sql, db) { CommandTimeout = 15 }; return Convert.ToInt64(await cmd.ExecuteScalarAsync()); }
    private static async Task<HashSet<string>> ColumnsAsync(MySqlConnection db, string table)
    {
        using var cmd = new MySqlCommand("SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@table", db);
        cmd.Parameters.AddWithValue("@table", table);
        await using var reader = await cmd.ExecuteReaderAsync(); var columns = new HashSet<string>();
        while (await reader.ReadAsync()) columns.Add(reader.GetString(0));
        return columns;
    }
    private static async Task<string> FingerprintAsync(MySqlConnection db)
    {
        var text = new StringBuilder();
        foreach (var table in Tables)
        {
            using var cmd = new MySqlCommand("SHOW CREATE TABLE " + Identifier(table), db);
            await using var reader = await cmd.ExecuteReaderAsync();
            Require(await reader.ReadAsync(), "EMAIL_TABLE_MISSING");
            text.Append(Regex.Replace(reader.GetString(1), "AUTO_INCREMENT=[0-9]+", "AUTO_INCREMENT=IGNORED"));
        }
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }
    private static async Task<long> CountMessageAsync(MySqlConnection db, string message)
    {
        using var cmd = new MySqlCommand("SELECT COUNT(*) FROM ra_email_outbox WHERE message_id=@message", db);
        cmd.Parameters.AddWithValue("@message", message); return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }
    private static async Task SeedAsync(MySqlConnection db)
    {
        await ExecuteAsync(db, "INSERT INTO empresa_gestion_documental (ID_EMPRESA) VALUES (2)");
        await ExecuteAsync(db, "INSERT INTO ra_email_proveedor (codigo,descripcion_proveedor) VALUES ('AZURE_ACS','Synthetic test')");
        await ExecuteAsync(db, "INSERT INTO ra_email_tipo_envio (codigo,descripcion_tipo_envio) VALUES ('NORMAL','Synthetic test')");
        foreach (var state in new[] { "EN_COLA", "PUBLICADO", "PUBLICANDO", "ENVIANDO", "ENVIADO", "REINTENTO", "FALLIDO", "ENVIO_INCIERTO" })
        { using var cmd = new MySqlCommand("INSERT INTO ra_email_estado_catalogo (codigo,descripcion_estado) VALUES (@code,@code)", db); cmd.Parameters.AddWithValue("@code", state); await cmd.ExecuteNonQueryAsync(); }
        await ExecuteAsync(db, "INSERT INTO ra_email_proceso (codigo,descripcion_proceso) VALUES ('TEST','Synthetic test')");
        await ExecuteAsync(db, "INSERT INTO ra_email_configuracion_empresa (id_empresa,from_email,nombre_remitente,estado) VALUES (2,'sender@example.invalid','Synthetic',1)");
    }
    private static Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<int>> RegisterAsync(IRepositorioCorreo repo, RaEmailOutboxAdjunto metadata, string key)
        => repo.RegistrarDespachoConAdjuntosAtomicoAsync(new() { MessageId = key, CorrelationId = key, IdempotencyKey = key,
                FromEmail = "sender@example.invalid", ToEmails = "[]", Subject = "Synthetic", CantidadAdjuntos = 1,
                HashManifiestoAdjuntos = EmailAttachmentManifest.Hash([metadata]) },
            new() { MessageId = key, CorrelationId = key, IdempotencyKey = key },
            new() { MessageId = key, CorrelationId = key, EstadoEnvio = "EN_COLA" }, [metadata], "native");
    private static async Task CheckApiAsync(List<Check> checks)
    {
        try
        {
            using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5022"), Timeout = TimeSpan.FromSeconds(5) };
            using var response = await client.PostAsJsonAsync("/api/correo/enviar", new { CodigoProceso = "LOGIN_OTP", EntidadNegocio = "usuarios", IdEntidadNegocio = "synthetic",
                CorrelationId = Guid.NewGuid().ToString("N"), IdempotencyKey = Guid.NewGuid().ToString("N"), Subject = "Synthetic unauthorized test", TextBody = "No delivery", To = new[] { new { Email = "recipient@example.invalid" } } });
            checks.Add(new("localhost_5022_unauthenticated_request_rejected", response.StatusCode == HttpStatusCode.Unauthorized ? "passed" : "failed", "HTTP_" + (int)response.StatusCode));
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException)
        { checks.Add(new("localhost_5022_initial_state", "observed", "LOCAL_API_INITIALLY_NOT_RUNNING")); }
        checks.Add(new("existing_account_interactive_login", "not_exercised", "ISOLATED_AUTHENTICATION_FIXTURE_USED"));
    }
    private sealed class SyntheticSource : IEmailAttachmentSource
    {
        public byte[] Content { get; set; } = Encoding.ASCII.GetBytes("%PDF-synthetic-approved-snapshot");
        public bool Deny { get; set; }
        public Task<Stream> OpenAuthorizedAsync(EmailAttachmentSourceRequest request, EmailAttachmentContext context, CancellationToken ct)
            => Deny ? throw new EmailAttachmentException("EMAIL_ATTACHMENT_ACCESS_DENIED", true) : Task.FromResult<Stream>(new MemoryStream(Content, writable: false));
    }
    private sealed class SyntheticScanner : IEmailAttachmentScanner
    { public Task<bool> IsSafeAsync(Stream content, string contentType, CancellationToken ct) => Task.FromResult(true); }
    private sealed class SyntheticContext(EmailAttachmentContext context) : IEmailAttachmentContextAccessor
    { public EmailAttachmentContext Get(SolicitudEnvioCorreoDto request, string alias, int companyId) => context; }
    private sealed class SyntheticQueue : IServicioColaCorreo
    {
        public EmailQueueMessageV1? Last { get; private set; }
        public int Publications { get; private set; }
        public Task PublicarAsync(EmailQueueMessageV1 mensaje, CancellationToken ct) { Last = mensaje; Publications++; return Task.CompletedTask; }
    }
    private sealed class SyntheticProvider : IEmailProvider, IEmailAttachmentProvider
    {
        public string ProviderCode => "AZURE_ACS";
        public bool RejectNext { get; set; }
        public int Calls { get; private set; }
        public IReadOnlyList<EmailAttachmentContent> LastAttachments { get; private set; } = [];
        public Task<EmailProviderResult> SendAsync(RaEmailOutbox outbox, CancellationToken ct) => SendWithAttachmentsAsync(outbox, [], ct);
        public Task<EmailProviderResult> SendWithAttachmentsAsync(RaEmailOutbox outbox, IReadOnlyList<EmailAttachmentContent> attachments, CancellationToken ct)
        { Calls++; LastAttachments = attachments; var reject = RejectNext; RejectNext = false; return Task.FromResult(new EmailProviderResult(!reject, reject ? null : "synthetic-accepted")); }
    }
    private sealed class SyntheticResolver(IEmailProvider provider) : IEmailProviderResolver
    { public IEmailProvider Resolve(string providerCode) => provider; }
}
