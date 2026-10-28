using System.Data;
using System.Text;
using Dapper;
using MySql.Data.MySqlClient;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;
using Microsoft.Extensions.Configuration;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingMySqlFactAttribute : FactAttribute
{
    public StorageProcessingMySqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM450_TEST_ADMIN_CONNECTION")))
            Skip = "Requires explicitly supplied local MySQL test admin connection; Docker is not required.";
    }
}

public sealed class StorageProcessingMySqlFixture : IAsyncLifetime
{
    private readonly HashSet<string> ownedDatabases = [];
    private string? admin;
    public string ConnectionString { get; private set; } = "";
    public string Version { get; private set; } = "";
    public async Task InitializeAsync()
    {
        admin = Environment.GetEnvironmentVariable("SCRUM450_TEST_ADMIN_CONNECTION");
        if (string.IsNullOrWhiteSpace(admin)) return;
        var compatible = System.Text.RegularExpressions.Regex.Replace(admin, "(?i)sslmode\\s*=\\s*none", "sslmode=Disabled");
        var builder = new MySqlConnectionStringBuilder(compatible);
        if (builder.Server is not ("localhost" or "127.0.0.1" or "::1" or "."))
            throw new InvalidOperationException("SCRUM450 tests require a local isolated server.");
        builder.Database = ""; builder.ConnectionTimeout = 5; builder.SslMode = MySqlSslMode.Disabled;
        builder.AllowUserVariables = true;
        admin = builder.ConnectionString;
        using var connection = new MySqlConnection(admin);
        try { await connection.OpenAsync(); Version = await connection.ExecuteScalarAsync<string>("SELECT VERSION()") ?? ""; }
        catch (MySqlException error) { throw new InvalidOperationException("LOCAL_MYSQL_CONNECTION_FAILED_" + error.Number); }
        ConnectionString = await CreateDatabaseAsync();
    }
    public async Task<string> CreateDatabaseAsync()
    {
        if (admin is null) throw new InvalidOperationException("LOCAL_MYSQL_NOT_CONFIGURED");
        var name = "scrum450_test_" + Guid.NewGuid().ToString("N");
        using var connection = new MySqlConnection(admin);
        await connection.OpenAsync();
        await connection.ExecuteAsync("CREATE DATABASE `" + name + "` CHARACTER SET utf8 COLLATE utf8_bin");
        ownedDatabases.Add(name);
        var builder = new MySqlConnectionStringBuilder(admin) { Database = name, Pooling = false };
        var result = builder.ConnectionString;
        using var schema = new MySqlConnection(result);
        await schema.OpenAsync();
        // Minimal preexisting module contract; the migration does not own these two tables.
        await schema.ExecuteAsync("""
            CREATE TABLE ra_docproc_job (
              id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
              stored_alias VARCHAR(40) NULL, stored_gabinete VARCHAR(80) NULL, stored_id_documento BIGINT NULL
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8
            """);
        // MySQL 5.1 InnoDB parses foreign keys incorrectly when multiple CREATE statements share a command.
        await schema.ExecuteAsync("""
            CREATE TABLE ra_docproc_artifact (
              id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
              docproc_job_id BIGINT UNSIGNED NOT NULL,
              FOREIGN KEY(docproc_job_id) REFERENCES ra_docproc_job(id) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8;
            """);
        await RunMigration(schema, "01-up-mysql51.sql");
        return result;
    }
    public static async Task RunMigration(MySqlConnection connection, string file, bool stopOnBlocked = true)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Docs", "DocumentProcessing", "IntegracionAlmacenamientoContextoSolicitud", "Core", "SCRUM-450-politica-identidad-persistencia", "Sql", file);
        var sql = new StringBuilder();
        foreach (var line in await File.ReadAllLinesAsync(path))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("--", StringComparison.Ordinal) || trimmed.Length == 0) continue;
            sql.AppendLine(line);
            if (!trimmed.EndsWith(';')) continue;
            var statement = sql.ToString().TrimEnd();
            var result = await connection.ExecuteScalarAsync<object>(statement[..^1]);
            if (stopOnBlocked && result is string message && message.StartsWith("SCRUM450_", StringComparison.Ordinal))
                throw new InvalidOperationException(message);
            sql.Clear();
        }
        if (sql.ToString().Trim().Length > 0) throw new InvalidOperationException("Incomplete migration statement.");
    }
    public async Task DisposeAsync()
    {
        if (admin is null) return;
        using var connection = new MySqlConnection(admin);
        await connection.OpenAsync();
        foreach (var database in ownedDatabases)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(database, "\\Ascrum450_test_[a-f0-9]{32}\\z"))
                throw new InvalidOperationException("Refusing cleanup outside owned test databases.");
            await connection.ExecuteAsync("DROP DATABASE `" + database + "`");
        }
    }
    public static StorageProcessingStore Store(string connection) {
        var factory = new Factory(connection);
        return new(factory, new DapperCrudEngine(factory));
    }
    private sealed class Factory(string connection) : IDbConnectionFactory
    {
        public string ProviderBsd() => "mysql";
        public IEnumerable<string> GetAvailableAliases() => ["da"];
        public IDbConnection GetOpenConnection(string? alias = null) { var c = new MySqlConnection(connection); c.Open(); return c; }
        public async Task<IDbConnection> GetOpenConnectionAsync(string? alias = null) { var c = new MySqlConnection(connection); await c.OpenAsync(); return c; }
    }
}

[Collection("StorageProcessingMySqlSerial")]
public sealed class StorageProcessingMySqlTests(StorageProcessingMySqlFixture fixture) : IClassFixture<StorageProcessingMySqlFixture>
{
    private const string HashA = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private static long NextId() => Random.Shared.NextInt64(1, 1_000_000_000);
    private static StorageProcessingIdentity Identity(long id, string scope = "A", string cabinet = "G") => new(new("da", scope), cabinet, id);
    private static StorageProcessingEffectivePolicy Policy => new(true, false, "p", HashA, null, null, 1, 0);
    private static StorageProcessingManifestDescriptor Files => StorageProcessingManifestVersion.Compute([new(0, "original", HashA, 100)]);
    private static Task<StorageProcessingIntent> Register(StorageProcessingIntentRepository repo, StorageProcessingIdentity id, string operation) =>
        repo.RegisterAsync(id, operation, "extract", "p", HashA, "extractor-v1", "{\"version\":1}", "request-" + operation);

    [StorageProcessingMySqlFact]
    public async Task ConcurrentAdmission_IsUniqueAndScopeQueriesDoNotCrossBasesOrCabinets()
    {
        var repo = new StorageProcessingIntentRepository(StorageProcessingMySqlFixture.Store(fixture.ConnectionString));
        var id = Identity(NextId());
        var operations = await Task.WhenAll(Enumerable.Range(0,12).Select(_ => Register(repo, id, "same-operation")));
        Assert.Single(operations.Select(x => x.Id).Distinct());
        var otherBase = Identity(id.DocumentId, "B");
        var otherCabinet = Identity(id.DocumentId, cabinet: "H");
        var b = await Register(repo, otherBase, "same-operation");
        var c = await Register(repo, otherCabinet, "same-operation");
        Assert.NotEqual(operations[0].Id, b.Id); Assert.NotEqual(b.Id, c.Id);
        Assert.Null(await repo.GetAsync(otherBase, operations[0].Id));
        Assert.Single(await repo.ListAsync(id));
    }

    [StorageProcessingMySqlFact]
    public async Task Materialization_DeduplicatesCompleteContentAndPreservesAdmissionEvidence()
    {
        var store = StorageProcessingMySqlFixture.Store(fixture.ConnectionString);
        var repo = new StorageProcessingIntentRepository(store);
        var manifests = new StorageProcessingManifestRepository(store);
        var id = Identity(NextId());
        var manifest = await manifests.RegisterAsync(id, Files, "confirmed-set-v1");
        var first = await Register(repo, id, "store-1");
        var second = await Register(repo, id, "store-2");
        var ready = await repo.MaterializeAsync(id, first.Id, 1, manifest.Id, Policy);
        var equivalent = await repo.MaterializeAsync(id, second.Id, 1, manifest.Id, Policy);
        Assert.Equal(ready.Id, equivalent.Id);
        var duplicate = await repo.GetAsync(id, second.Id);
        Assert.Equal("obsolete", duplicate!.Status); Assert.Equal(ready.Id, duplicate.DuplicateOfId);
        Assert.Equal("ready", ready.Status);
        Assert.False(await repo.TransitionAsync(id, ready.Id, 1, "ready", "paused", new(true,true,false)));
        var competing = await Task.WhenAll(Enumerable.Range(0,2).Select(_ =>
            repo.TransitionAsync(id, ready.Id, ready.Revision, "ready", "paused", new(true,true,false))));
        Assert.Single(competing, success => success);
        await Assert.ThrowsAsync<StorageProcessingException>(() => repo.TransitionAsync(id, ready.Id, ready.Revision, "completed", "ready", new(true,true,true)));
    }

    [StorageProcessingMySqlFact]
    public async Task ManifestVersions_AndPolicyAuditRemainDurable()
    {
        var store = StorageProcessingMySqlFixture.Store(fixture.ConnectionString);
        var id = Identity(NextId());
        var manifests = new StorageProcessingManifestRepository(store);
        var first = await manifests.RegisterAsync(id, Files, "set-1");
        var repeated = await manifests.RegisterAsync(id, Files, "set-1");
        Assert.Equal(first.Id, repeated.Id);
        var changed = await manifests.RegisterAsync(id, StorageProcessingManifestVersion.Compute([new(0, "original", new string('b',64), 101)]), "set-2");
        Assert.NotEqual(first.Id, changed.Id);
        var policy = new StorageProcessingPolicyRepository(store);
        var scope = new StorageProcessingScope("da", "policy-" + NextId());
        var saved = await policy.SaveAsync(scope, new() { ScopeKey = scope.ScopeKey, Cabinet = "", Mode = "disabled" }, 0, 1, "r1");
        Assert.Equal(1, saved.Revision);
        var current = await policy.SaveAsync(scope, new() { ScopeKey = scope.ScopeKey, Cabinet = "", Mode = "enabled", ProfileKey = "p" }, 1, 2, "r2");
        await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => policy.SaveAsync(scope, new() { ScopeKey = scope.ScopeKey, Cabinet = "", Mode = "disabled" }, 1, 2, "stale"));
        Assert.Equal(2, (await new StorageProcessingPolicyRepository(StorageProcessingMySqlFixture.Store(fixture.ConnectionString)).GetAsync(scope, ""))!.Revision);
        using var connection = new MySqlConnection(fixture.ConnectionString);
        Assert.Equal(2, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_policy_audit WHERE policy_id=@Id", new { Id = current.Id }));
    }

    [StorageProcessingMySqlFact]
    public async Task RetainedLinks_ProtectExistingJobsAndArtifactsFromCascadeDeletion()
    {
        var store = StorageProcessingMySqlFixture.Store(fixture.ConnectionString);
        var id = Identity(NextId());
        var manifest = await new StorageProcessingManifestRepository(store).RegisterAsync(id, Files, "confirmed");
        var repo = new StorageProcessingIntentRepository(store);
        var pending = await Register(repo, id, "retain");
        var ready = await repo.MaterializeAsync(id, pending.Id, 1, manifest.Id, Policy);
        using var connection = new MySqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();
        var fileId = await connection.ExecuteScalarAsync<long>("SELECT id FROM ra_docproc_storage_manifest_file WHERE manifest_id=@Id", new { Id = manifest.Id });
        var jobId = await connection.ExecuteScalarAsync<long>("INSERT INTO ra_docproc_job(stored_alias,stored_gabinete,stored_id_documento) VALUES('legacy-alias',@Cabinet,@DocumentId); SELECT LAST_INSERT_ID();", new { id.Cabinet, id.DocumentId });
        var artifactId = await connection.ExecuteScalarAsync<long>("INSERT INTO ra_docproc_artifact(docproc_job_id) VALUES(@jobId); SELECT LAST_INSERT_ID();", new { jobId });
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
            ["DocumentProcessing:StorageIntegration:BaseScopes:da"] = "A", ["DocumentProcessing:StorageIntegration:BaseScopes:legacy-alias"] = "A"
        }).Build();
        var links = new StorageProcessingExtractionLinkRepository(store, configuration);
        var link = await links.LinkAsync(id, ready.Id, fileId, jobId, artifactId);
        var reference = await links.RetainAsync(id, link.Id, "context", "reference-1");
        Assert.Equal(reference.Id, (await links.RetainAsync(id, link.Id, "context", "reference-1")).Id);
        var jobError = await Assert.ThrowsAsync<MySqlException>(() => connection.ExecuteAsync("DELETE FROM ra_docproc_job WHERE id=@jobId", new { jobId }));
        Assert.Equal(1451, jobError.Number);
        var artifactError = await Assert.ThrowsAsync<MySqlException>(() => connection.ExecuteAsync("DELETE FROM ra_docproc_artifact WHERE id=@artifactId", new { artifactId }));
        Assert.Equal(1451, artifactError.Number);
        Assert.True(await links.ReleaseAsync(id, reference.Id, 1, "release"));
        Assert.False(await links.ReleaseAsync(id, reference.Id, 1, "repeat-release"));
    }

    [StorageProcessingMySqlFact]
    public async Task GuardedRollback_PreservesUnrelatedDataAndRefusesPopulatedIntegration()
    {
        var isolated = await fixture.CreateDatabaseAsync();
        using var connection = new MySqlConnection(isolated);
        await connection.OpenAsync();
        await connection.ExecuteAsync("CREATE TABLE unrelated_sentinel(id INT PRIMARY KEY); INSERT INTO unrelated_sentinel VALUES(17);");
        await StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql");
        Assert.Equal(17, await connection.ExecuteScalarAsync<int>("SELECT id FROM unrelated_sentinel"));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME LIKE 'ra_docproc_storage_%'"));
        await StorageProcessingMySqlFixture.RunMigration(connection, "01-up-mysql51.sql");
        var store = StorageProcessingMySqlFixture.Store(isolated);
        await Register(new StorageProcessingIntentRepository(store), Identity(NextId()), "rollback-guard");
        var refusal = await Assert.ThrowsAsync<InvalidOperationException>(() => StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql"));
        Assert.Contains("SCRUM450_DOWN_BLOCKED", refusal.Message);
        // A GUI that continues after the status result must still execute no DROP.
        await StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql", stopOnBlocked: false);
        Assert.Equal(7, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME LIKE 'ra_docproc_storage_%'"));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_intent"));
        Assert.Equal(17, await connection.ExecuteScalarAsync<int>("SELECT id FROM unrelated_sentinel"));
    }

    [StorageProcessingMySqlFact]
    public async Task Migration_RequiresCompatiblePredecessorsAndRollbackRefusesExternalReferences()
    {
        var isolated = await fixture.CreateDatabaseAsync();
        using var connection = new MySqlConnection(isolated);
        await connection.OpenAsync();
        await connection.ExecuteAsync("CREATE TABLE unrelated_reference(id BIGINT UNSIGNED, FOREIGN KEY(id) REFERENCES ra_docproc_storage_policy(id)) ENGINE=InnoDB");
        await StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql", stopOnBlocked: false);
        Assert.Equal(7, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME LIKE 'ra_docproc_storage_%'"));
        await connection.ExecuteAsync("DROP TABLE unrelated_reference");
        await StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql");
        await connection.ExecuteAsync("DROP TABLE ra_docproc_artifact");
        await connection.ExecuteAsync("CREATE TABLE ra_docproc_artifact(id BIGINT NOT NULL PRIMARY KEY) ENGINE=InnoDB");
        var incompatible = await Assert.ThrowsAsync<MySqlException>(() => StorageProcessingMySqlFixture.RunMigration(connection, "01-up-mysql51.sql"));
        Assert.Contains(incompatible.Number, new[] { 1005, 1215 });
        // Plain DDL commits preceding CREATEs; preserve that partial schema for inspection.
        Assert.Equal(5, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME LIKE 'ra_docproc_storage_%'"));
    }

    [StorageProcessingMySqlFact]
    public async Task Migration_RefusesExistingNamesAndIncompleteRollbackWithoutCreatingRoutines()
    {
        var isolated = await fixture.CreateDatabaseAsync();
        using var connection = new MySqlConnection(isolated);
        await connection.OpenAsync();
        var refusal = await Assert.ThrowsAsync<MySqlException>(() => StorageProcessingMySqlFixture.RunMigration(connection, "01-up-mysql51.sql"));
        Assert.Equal(1050, refusal.Number);
        Assert.Equal(7, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME LIKE 'ra_docproc_storage_%'"));
        await StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql");
        await connection.ExecuteAsync("CREATE TABLE ra_docproc_storage_policy(id INT PRIMARY KEY) ENGINE=InnoDB");
        await connection.ExecuteAsync("INSERT INTO ra_docproc_storage_policy VALUES(17)");
        var collision = await Assert.ThrowsAsync<MySqlException>(() => StorageProcessingMySqlFixture.RunMigration(connection, "01-up-mysql51.sql"));
        Assert.Equal(1050, collision.Number);
        await StorageProcessingMySqlFixture.RunMigration(connection, "02-down-empty-mysql51.sql", stopOnBlocked: false);
        Assert.Equal(17, await connection.ExecuteScalarAsync<int>("SELECT id FROM ra_docproc_storage_policy"));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME LIKE 'ra_docproc_storage_%'"));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.ROUTINES WHERE ROUTINE_SCHEMA=DATABASE()"));
    }
}
