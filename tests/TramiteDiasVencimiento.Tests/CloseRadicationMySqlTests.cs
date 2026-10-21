using System.Data;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class CloseRadicationMySqlTests
{
    [RealCloseTopologyFact]
    public async Task ConfiguredDatabase_ReadOnlyTopologyGate_ValidatesRealSchemaAndPrivileges()
    {
        var root = Environment.GetEnvironmentVariable("SCRUM422_API_ROOT")
            ?? throw new InvalidOperationException("SCRUM422_API_ROOT is required");
        var config = new ConfigurationBuilder().SetBasePath(root).AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json").Build();
        var factory = new DbConnectionFactoryImpl(config);
        using var connection = await factory.GetOpenConnectionAsync("DA");
        using var transaction = connection.BeginTransaction();
        await new CloseRadicationTopologyGate().VerifyAsync(connection, transaction, CancellationToken.None);
        transaction.Rollback();
    }
    [DockerRequiredFact]
    public async Task RealMysql_CommitReplayAuthorizationConcurrencyRollbackAndNonTransactionalGate()
    {
        await using var container = new MySqlBuilder().WithImage("mysql:5.7")
            .WithDatabase("scrum422_command").WithUsername("root").WithPassword("isolated-test-only").Build();
        await container.StartAsync();
        await using var db = new MySqlConnection(container.GetConnectionString());
        await db.OpenAsync();
        await db.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "CloseRadication", "schema.sql")));
        await db.ExecuteAsync("""
            CREATE TABLE remit_dest_interno (id_Remit_Dest_Int INT UNSIGNED PRIMARY KEY,
                RELACION_ID_USUARIO_RADICACION INT NOT NULL) ENGINE=InnoDB;
            CREATE TABLE tipo_doc_entrante (id_Tipo_Doc_Entrante INT UNSIGNED PRIMARY KEY,
                system_plantilla_radicado_id_plantilla INT NOT NULL,util_tipo_modulo_envio INT NOT NULL,
                requiere_respuesta INT NOT NULL) ENGINE=InnoDB;
            CREATE TABLE ra_rad_estados_modulo_radicacion (id_estado_radicado BIGINT UNSIGNED PRIMARY KEY,
                id_usuario_radicado INT NOT NULL,system_plantilla_radicado_id_Plantilla INT UNSIGNED NOT NULL,
                tipo_doc_entrante_id_Tipo_Doc_Entrante INT UNSIGNED NULL,estado INT NOT NULL,
                id_tarea_workflow BIGINT NULL) ENGINE=InnoDB;
            INSERT INTO remit_dest_interno VALUES (1,10),(2,20);
            INSERT INTO tipo_doc_entrante VALUES (1,1,3,0);
            INSERT INTO ra_rad_estados_modulo_radicacion VALUES
                (1,10,1,1,0,NULL),(2,10,1,1,0,0),(3,10,1,1,0,99999),(4,10,1,1,0,NULL),(5,10,1,1,0,NULL),(6,10,1,1,0,NULL),(7,10,1,1,0,NULL);
            """);
        var factory = new Factory(container.GetConnectionString());
        var engine = new DapperCrudEngine(factory);
        var repo = new CloseRadicationRepository(factory, engine, new CloseRadicationTopologyGate());
        static bool Eligible(RadicationCompletionPolicyRecord row) =>
            RadicationCompletionPolicyRules.Evaluate(row).Mode == RadicationCompletionMode.CloseRadication;
        static CloseRadicationCommand Command(long id, string key = "intent") => new(id, 1, "da", key,
            new string('A', 64), "1.0", "request:422", "127.0.0.1");
        async Task<int> Count(string table) => await db.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM {table}");
        async Task<int> State(long id) => await db.ExecuteScalarAsync<int>(
            "SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=@id", new { id });

        var closed = await repo.CloseAsync(Command(1), Eligible, default);
        Assert.False(closed.Replayed); Assert.Equal(2, await State(1)); Assert.True(closed.AuditId > 0);
        var audit = await db.QuerySingleAsync("SELECT * FROM ra_cierre_radicacion_auditoria");
        Assert.Equal(0, (int)audit.estado_anterior); Assert.Equal(2, (int)audit.estado_nuevo);
        Assert.Equal(1, (int)audit.id_usuario_gestion); Assert.Equal(10, (int)audit.id_usuario_radicacion);
        Assert.Equal("request:422", (string)audit.request_id);
        Assert.Equal("COMPLETED", await db.ExecuteScalarAsync<string>("SELECT estado FROM ra_cierre_radicacion_idempotencia"));
        var replay = await repo.CloseAsync(Command(1), Eligible, default);
        Assert.Equal(closed with { Replayed = true }, replay);
        Assert.Equal(1, await Count("ra_cierre_radicacion_auditoria"));
        var mismatch = await Assert.ThrowsAsync<CloseRadicationException>(() => repo.CloseAsync(
            Command(1) with { PayloadHash = new string('B', 64) }, Eligible, default));
        Assert.Equal(CloseRadicationFailureKind.IdempotencyConflict, mismatch.Kind);
        var unauthorized = await Assert.ThrowsAsync<CloseRadicationException>(() => repo.CloseAsync(
            Command(1) with { IdUsuarioGestion = 2 }, Eligible, default));
        Assert.Equal(CloseRadicationFailureKind.AccessDenied, unauthorized.Kind);
        var noReplay = await Assert.ThrowsAsync<CloseRadicationException>(() => repo.CloseAsync(Command(1, "other"), Eligible, default));
        Assert.Equal(CloseRadicationFailureKind.ConcurrencyConflict, noReplay.Kind);

        // Failed result (not a thrown exception) after the real state UPDATE must roll back.
        var failAudit = new Mock<IDapperCrudTransactionalEngine>();
        failAudit.Setup(x => x.InsertLongBeginTransV2Async(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<CancellationToken>()))
            .Returns((QueryOptions q, IDbConnection c, IDbTransaction t, CancellationToken ct) =>
                q.TableName == "ra_cierre_radicacion_auditoria"
                    ? Task.FromResult(new QueryResult<long> { Success = false, ErrorMessage = "sensitive-provider-detail" })
                    : engine.InsertLongBeginTransV2Async(q, c, t, ct));
        failAudit.Setup(x => x.UpdateExactBeginTransV2Async(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<CancellationToken>()))
            .Returns((QueryOptions q, IDbConnection c, IDbTransaction t, CancellationToken ct) => engine.UpdateExactBeginTransV2Async(q,c,t,ct));
        var failingRepo = new CloseRadicationRepository(factory, failAudit.Object, new CloseRadicationTopologyGate());
        var failed = await Assert.ThrowsAsync<CloseRadicationException>(() => failingRepo.CloseAsync(Command(2), Eligible, default));
        Assert.Equal("audit", failed.Stage); Assert.Equal("sensitive-provider-detail", failed.InnerException!.Message);
        Assert.Equal(0, await State(2)); Assert.Equal(1, await Count("ra_cierre_radicacion_idempotencia"));
        Assert.Equal(1, await Count("ra_cierre_radicacion_auditoria"));
        // Force a real provider rollback failure after a real UPDATE by closing
        // its connection at audit. The primary result must survive to HTTP/logs.
        failAudit.Setup(x => x.InsertLongBeginTransV2Async(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<CancellationToken>()))
            .Returns((QueryOptions q, IDbConnection c, IDbTransaction t, CancellationToken ct) =>
            {
                if(q.TableName!="ra_cierre_radicacion_auditoria")return engine.InsertLongBeginTransV2Async(q,c,t,ct);
                c.Close();
                return Task.FromResult(new QueryResult<long>{Success=false,ErrorMessage="password=must-not-leak"});
            });
        var (host,http,logs)=await CloseRadicationHttpTests.StartHostAsync(failingRepo);
        await using(var hostLifetime=host)
        using(var httpLifetime=http)
        {
            http.DefaultRequestHeaders.Add("Authorization","ContractTest");
            http.DefaultRequestHeaders.Add("Idempotency-Key","rollback-private-key");
            var response=await http.PostAsJsonAsync("/api/radicacion/estados/7/cierre",new{policyVersion="1.0",confirmed=true});
            Assert.Equal(System.Net.HttpStatusCode.InternalServerError,response.StatusCode);
            var text=await response.Content.ReadAsStringAsync(); Assert.DoesNotContain("must-not-leak",text);
            using var json=JsonDocument.Parse(text);
            var meta=json.RootElement.GetProperty("meta"); var details=meta.GetProperty("Metadata");
            Assert.Equal("audit",details.GetProperty("Stage").GetString());
            Assert.True(details.GetProperty("RollbackFailed").GetBoolean());
            Assert.Equal("DATABASE_OPERATION_FAILED",details.GetProperty("TechnicalCode").GetString());
            var requestId=meta.GetProperty("RequestId").GetString()!;
            Assert.Contains(logs.Messages,log=>log.Contains(requestId)&&log.Contains("rollbackFailed=True"));
            Assert.DoesNotContain(logs.Messages,log=>log.Contains("must-not-leak")||log.Contains("rollback-private-key"));
            await host.StopAsync();
        }
        Assert.Equal(0,await State(7));
        Assert.Equal(1,await Count("ra_cierre_radicacion_idempotencia"));
        Assert.Equal(1,await Count("ra_cierre_radicacion_auditoria"));
        Assert.Equal(2, (await repo.CloseAsync(Command(2), Eligible, default)).CurrentState);
        Assert.Equal(2, (await repo.CloseAsync(Command(3), Eligible, default)).CurrentState);

        async Task<bool> Attempt(string key)
        {
            try { await repo.CloseAsync(Command(4, key), Eligible, default); return true; }
            catch (CloseRadicationException ex) { Assert.Equal(CloseRadicationFailureKind.ConcurrencyConflict, ex.Kind); return false; }
        }
        var attempts = await Task.WhenAll(Attempt("race-a"), Attempt("race-b"));
        Assert.Single(attempts, x => x); Assert.Equal(4, await Count("ra_cierre_radicacion_auditoria"));
        // While eligibility is evaluated the configuration row must be protected
        // against a real concurrent writer, not just read from a stale snapshot.
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var release = new ManualResetEventSlim();
        var closing = repo.CloseAsync(Command(6), row =>
        { entered.TrySetResult(); if(!release.Wait(TimeSpan.FromSeconds(20))) throw new TimeoutException(); return Eligible(row); }, default);
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
            await using var contender = new MySqlConnection(container.GetConnectionString());
            await contender.OpenAsync();
            await contender.ExecuteAsync("SET SESSION innodb_lock_wait_timeout=1");
            var locked = await Assert.ThrowsAsync<MySqlException>(()=>contender.ExecuteAsync(
                "UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2 WHERE id_Tipo_Doc_Entrante=1"));
            Assert.Equal(1205,locked.Number);
        }
        finally { release.Set(); }
        await closing;
        await db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2 WHERE id_Tipo_Doc_Entrante=1");
        var wrongPolicy = await Assert.ThrowsAsync<CloseRadicationException>(()=>repo.CloseAsync(Command(5),Eligible,default));
        Assert.Equal(CloseRadicationFailureKind.PolicyMismatch,wrongPolicy.Kind);
        Assert.Equal(0,await State(5)); Assert.Equal(5,await Count("ra_cierre_radicacion_idempotencia"));
        Assert.True((await repo.CloseAsync(Command(1),Eligible,default)).Replayed);
        await db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=3 WHERE id_Tipo_Doc_Entrante=1");
        await db.ExecuteAsync("CREATE USER 'close_read_only'@'%' IDENTIFIED BY 'isolated-only'; GRANT SELECT ON scrum422_command.* TO 'close_read_only'@'%'");
        var limitedConnection = new MySqlConnectionStringBuilder(container.GetConnectionString())
        { UserID="close_read_only",Password="isolated-only" }.ConnectionString;
        var limitedFactory = new Factory(limitedConnection);
        var limitedRepo = new CloseRadicationRepository(limitedFactory,new DapperCrudEngine(limitedFactory),new CloseRadicationTopologyGate());
        var denied = await Assert.ThrowsAsync<CloseRadicationException>(()=>limitedRepo.CloseAsync(Command(5),Eligible,default));
        Assert.Equal(CloseRadicationFailureKind.AtomicityUnavailable,denied.Kind);
        Assert.Equal("EFFECTIVE_PRIVILEGES_UNAVAILABLE",denied.TechnicalCode);
        Assert.Equal(0,await State(5)); Assert.Equal(5,await Count("ra_cierre_radicacion_idempotencia"));
        await db.ExecuteAsync("ALTER TABLE ra_rad_estados_modulo_radicacion ENGINE=MyISAM");
        var unavailable = await Assert.ThrowsAsync<CloseRadicationException>(() => repo.CloseAsync(Command(5), Eligible, default));
        Assert.Equal(CloseRadicationFailureKind.AtomicityUnavailable, unavailable.Kind);
        Assert.Equal(0, await State(5)); Assert.Equal(5, await Count("ra_cierre_radicacion_idempotencia"));
    }

    private sealed class Factory(string connectionString) : IDbConnectionFactory
    {
        public string ProviderBsd() => "mysql";
        public IEnumerable<string> GetAvailableAliases() => ["da"];
        public IDbConnection GetOpenConnection(string? alias = null) { var c = new MySqlConnection(connectionString); c.Open(); return c; }
        public async Task<IDbConnection> GetOpenConnectionAsync(string? alias = null) { var c = new MySqlConnection(connectionString); await c.OpenAsync(); return c; }
    }
}

public sealed class RealCloseTopologyFactAttribute : FactAttribute
{
    public RealCloseTopologyFactAttribute()
    {
        if(Environment.GetEnvironmentVariable("SCRUM422_REAL_TOPOLOGY")!="1")
            Skip="Requires explicit read-only real topology execution";
    }
}
