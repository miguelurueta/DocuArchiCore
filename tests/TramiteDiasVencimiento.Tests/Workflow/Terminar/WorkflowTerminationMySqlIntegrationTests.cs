using System.Data;
using System.IO.Pipes;
using Dapper;
using Microsoft.Extensions.Configuration;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

/// <summary>
/// Marks a Testcontainers test as skipped at discovery time when the local
/// Docker Desktop Linux daemon is not running. A persistence or DDL error after
/// discovery is deliberately not skipped and will fail the test.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class DockerRequiredFactAttribute : FactAttribute
{
    public DockerRequiredFactAttribute()
    {
        if (!IsDockerDesktopLinuxDaemonAvailable())
        {
            Skip = "Requiere MySQL Testcontainers/Docker: el daemon dockerDesktopLinuxEngine no está disponible en esta estación.";
        }
    }

    private static bool IsDockerDesktopLinuxDaemonAvailable()
    {
        try
        {
            using var pipe = new NamedPipeClientStream(
                ".",
                "dockerDesktopLinuxEngine",
                PipeDirection.InOut,
                PipeOptions.Asynchronous);
            pipe.Connect(100);
            return pipe.IsConnected;
        }
        catch (IOException)
        {
            return false;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
}

/// <summary>
/// Physical MySQL evidence for the transition stores. Every test gets an isolated
/// Testcontainers instance with separate WF and DA schemas. This fixture never
/// reads a configured application alias or a business database.
/// </summary>
public sealed class WorkflowTerminationMySqlIntegrationTests : IAsyncLifetime
{
    private const string WorkflowSchema = "scrum377_wf";
    private const string RadicacionSchema = "scrum377_da";
    private const long OriginalTaskId = 9001;
    private const long OriginalStateId = 9101;
    private const long RadicacionStateId = 9201;
    private const int OriginalRadicacionState = 7;
    private const int TargetRadicacionState = 8;

    private MySqlContainer? _container;
    private string _workflowConnectionString = string.Empty;
    private string _radicacionConnectionString = string.Empty;

    public async Task InitializeAsync()
    {
        _container = new MySqlBuilder()
            .WithImage("mysql:8.0")
            .WithDatabase("scrum377_bootstrap")
            .WithUsername("root")
            .WithPassword("root")
            .Build();

        await _container.StartAsync();

        var bootstrap = new MySqlConnectionStringBuilder(_container.GetConnectionString());
        await using (var connection = new MySqlConnection(bootstrap.ConnectionString))
        {
            await connection.OpenAsync();
            await connection.ExecuteAsync($"CREATE DATABASE `{WorkflowSchema}`;");
            await connection.ExecuteAsync($"CREATE DATABASE `{RadicacionSchema}`;");
        }

        // Ambos aliases deben representar el mismo servidor/sesión física para
        // que el gate habilite la transacción atómica de una sola conexión;
        // las tablas siguen aisladas por los nombres de esquema cualificados.
        _workflowConnectionString = WithDatabase(bootstrap, WorkflowSchema);
        _radicacionConnectionString = WithDatabase(bootstrap, RadicacionSchema);

        await CreateWorkflowSchemaAsync();
        await CreateRadicacionSchemaAsync();
        await SeedAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    [DockerRequiredFact]
    public async Task ExecuteAsync_CommitAndReplay_PersistsOneAtomicNormalTransition()
    {
        var topology = await ResolveTopologyAsync();
        Assert.True(topology.IsSingleConnectionEligible);

        var result = await ExecuteNormalTransitionAsync("commit-replay-key");

        Assert.Equal(OriginalTaskId, result.ClosedTaskId);
        Assert.NotNull(result.SuccessorTaskId);
        Assert.True(result.RadicacionUpdated);
        Assert.NotNull(result.AuditLogId);

        var replay = await ReadReplayAsync("commit-replay-key");

        Assert.Equal(WorkflowIdempotencyResolution.Replay, replay.Resolution);
        Assert.Equal(result, replay.CanonicalResult);
        await AssertCommittedTransitionAsync(result);
    }

    [DockerRequiredFact]
    public async Task ExecuteAsync_FailureAfterRadicacionUpdate_RollsBackWorkflowRadicacionAuditAndIdempotency()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ExecuteNormalTransitionAsync("rollback-key", failAfterRadicacionUpdate: true));

        await using var workflowConnection = new MySqlConnection(_workflowConnectionString);
        await workflowConnection.OpenAsync();
        await using var radicacionConnection = new MySqlConnection(_radicacionConnectionString);
        await radicacionConnection.OpenAsync();

        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado = @StateId AND FECHA_FIN IS NOT NULL;",
            new { StateId = OriginalStateId }));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea <> @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf_log_workflow;"));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM workflow_terminaciones_idempotencia;"));
        Assert.Equal(OriginalRadicacionState, await radicacionConnection.ExecuteScalarAsync<int>(
            "SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado = @StateId;",
            new { StateId = RadicacionStateId }));
    }

    [DockerRequiredFact]
    public async Task ExecuteAsync_ParallelDistinctKeys_LeavesOneCommittedTransition()
    {
        var firstLockAcquired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first = ExecuteNormalTransitionAsync(
            "parallel-first-key",
            firstLockAcquired: firstLockAcquired,
            delayAfterLock: TimeSpan.FromMilliseconds(250));

        await firstLockAcquired.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var second = ExecuteNormalTransitionAsync("parallel-second-key");

        var firstResult = await first;
        await Assert.ThrowsAsync<InvalidOperationException>(() => second);

        await using var workflowConnection = new MySqlConnection(_workflowConnectionString);
        await workflowConnection.OpenAsync();

        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea <> @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
        Assert.Equal(firstResult.SuccessorTaskId, await workflowConnection.ExecuteScalarAsync<long>(
            "SELECT id_tarea_sucesora FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
    }

    private async Task<CompleteWorkflowTaskResult> ExecuteNormalTransitionAsync(
        string clientRequestId,
        TaskCompletionSource? firstLockAcquired = null,
        TimeSpan? delayAfterLock = null,
        bool failAfterRadicacionUpdate = false)
    {
        var topology = await ResolveTopologyAsync();
        var dialect = new MySqlWorkflowDatabaseDialect();
        var crud = new DapperCrudEngine(new DisposableMySqlConnectionFactory(_workflowConnectionString));
        var idempotency = new WorkflowIdempotencyRepository(
            new DapperCrudWorkflowIdempotencyStore(crud, dialect, new MySqlWorkflowIdempotencyLockReader()));
        var tasks = new WorkflowTaskTransitionRepository(
            new DapperCrudWorkflowTaskTransitionStore(crud, dialect, new MySqlWorkflowTaskLockReader()));
        var successors = new WorkflowSuccessorTaskRepository(new DapperCrudWorkflowSuccessorTaskStore(crud, dialect));
        var radicacion = new WorkflowRadicacionTransitionRepository(new DapperCrudWorkflowRadicacionTransitionStore(crud, dialect));
        var audit = new WorkflowTerminationAuditRepository(new DapperCrudWorkflowTerminationAuditStore(crud, dialect));
        var key = CreateIdempotencyKey(clientRequestId);
        var payloadHash = CreatePayloadHash();

        return await CreateUnitOfWork().ExecuteAsync(
            topology,
            async (scope, cancellationToken) =>
            {
                var reservation = await idempotency.ReserveAsync(key, payloadHash, scope, cancellationToken);
                if (reservation.Resolution == WorkflowIdempotencyResolution.Replay)
                {
                    return reservation.CanonicalResult
                        ?? throw new InvalidOperationException("The replay result is required.");
                }

                if (reservation.Resolution == WorkflowIdempotencyResolution.Conflict)
                {
                    throw new InvalidOperationException("The integration request reused an incompatible idempotency key.");
                }

                var lockedTask = await tasks.LockActiveAsync(OriginalTaskId, OriginalStateId, scope, cancellationToken);
                if (lockedTask.Resolution != WorkflowTaskLockResolution.Acquired || lockedTask.Task is null)
                {
                    throw new InvalidOperationException("The active task was not available for this transaction.");
                }

                firstLockAcquired?.TrySetResult();
                if (delayAfterLock.HasValue)
                {
                    await Task.Delay(delayAfterLock.Value, cancellationToken);
                }

                if (await tasks.CloseAsync(lockedTask, scope, cancellationToken) != WorkflowTaskCloseResolution.Closed)
                {
                    throw new InvalidOperationException("The active task did not close exactly once.");
                }

                var successorTaskId = await successors.CreateAsync(
                    OriginalTaskId,
                    new TrustedWorkflowSuccessorInstruction(
                        RouteId: 41,
                        ActivityId: 51,
                        WorkflowUserId: 61,
                        FlowId: 0,
                        FlowActivityId: 0,
                        FlowWorkflowUserId: 0,
                        RecoveryState: 0,
                        RadicacionActivityState: 0,
                        StatePriority: 0,
                        DataExtensionId: 0),
                    scope,
                    cancellationToken);

                var radicacionResolution = await radicacion.UpdateIfRequiredAsync(
                    topology,
                    new TrustedRadicacionStateTransition(
                        RadicacionStateId,
                        OriginalTaskId,
                        OriginalRadicacionState,
                        TargetRadicacionState),
                    scope,
                    cancellationToken);

                if (failAfterRadicacionUpdate)
                {
                    throw new InvalidOperationException(
                        "Induced failure after the conditional Radicacion update.");
                }

                var auditLogId = await audit.CreateAsync(
                    new TrustedWorkflowTerminationAudit(
                        WorkflowUserId: 61,
                        WorkflowTaskId: OriginalTaskId,
                        ClosedStateId: lockedTask.Task.StateId,
                        SuccessorTaskId: successorTaskId,
                        RadicacionUpdated: radicacionResolution == WorkflowRadicacionUpdateResolution.Updated),
                    scope,
                    cancellationToken);

                var result = new CompleteWorkflowTaskResult(
                    OriginalTaskId,
                    successorTaskId,
                    RadicacionUpdated: radicacionResolution == WorkflowRadicacionUpdateResolution.Updated,
                    WorkflowTransitionConsistencyMode.AtomicRequired,
                    auditLogId);

                await idempotency.CompleteAsync(
                    reservation,
                    payloadHash,
                    lockedTask.Task.StateId,
                    result,
                    scope,
                    cancellationToken);

                return result;
            },
            CancellationToken.None);
    }

    private async Task<WorkflowIdempotencyReservation> ReadReplayAsync(string clientRequestId)
    {
        var topology = await ResolveTopologyAsync();
        var dialect = new MySqlWorkflowDatabaseDialect();
        var crud = new DapperCrudEngine(new DisposableMySqlConnectionFactory(_workflowConnectionString));
        var repository = new WorkflowIdempotencyRepository(
            new DapperCrudWorkflowIdempotencyStore(crud, dialect, new MySqlWorkflowIdempotencyLockReader()));

        return await CreateUnitOfWork().ExecuteAsync(
            topology,
            (scope, cancellationToken) => repository.ReserveAsync(
                CreateIdempotencyKey(clientRequestId),
                CreatePayloadHash(),
                scope,
                cancellationToken),
            CancellationToken.None);
    }

    private async Task<WorkflowAtomicTopology> ResolveTopologyAsync()
    {
        var settings = new Dictionary<string, string?>
        {
            ["DbEngine"] = "mysql",
            ["ConnectionStrings:MySqlConnection_WF"] = _workflowConnectionString,
            ["ConnectionStrings:MySqlConnection_DA"] = _radicacionConnectionString
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
        var gate = new WorkflowAtomicTopologyGate(
            configuration,
            new MySqlWorkflowTopologyMetadataReader(),
            new MySqlWorkflowDatabaseDialect());

        var result = await gate.ResolveAsync(
            new TrustedWorkflowTopologyRequest("WF", "DA", RequiresRadicacionUpdate: true),
            CancellationToken.None);

        return result.Topology
            ?? throw new InvalidOperationException($"The disposable MySQL topology was rejected: {result.Failure}.");
    }

    private IWorkflowTransitionUnitOfWork CreateUnitOfWork() =>
        new MySqlWorkflowTransitionUnitOfWork(
            new MySqlWorkflowTransactionSessionFactory(
                new DisposableMySqlConnectionFactory(_workflowConnectionString)));

    private async Task AssertCommittedTransitionAsync(CompleteWorkflowTaskResult result)
    {
        await using var workflowConnection = new MySqlConnection(_workflowConnectionString);
        await workflowConnection.OpenAsync();
        await using var radicacionConnection = new MySqlConnection(_radicacionConnectionString);
        await radicacionConnection.OpenAsync();

        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado = @StateId AND FECHA_FIN IS NOT NULL;",
            new { StateId = OriginalStateId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea <> @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf_log_workflow;"));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
        Assert.Equal(TargetRadicacionState, await radicacionConnection.ExecuteScalarAsync<int>(
            "SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado = @StateId;",
            new { StateId = RadicacionStateId }));
        Assert.Equal(result.SuccessorTaskId, await workflowConnection.ExecuteScalarAsync<long>(
            "SELECT id_tarea_sucesora FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
    }

    private async Task CreateWorkflowSchemaAsync()
    {
        await ExecuteBatchesAsync(_workflowConnectionString, """
            CREATE TABLE inicio_tareas_workflow
            (
                id_Tarea BIGINT NOT NULL AUTO_INCREMENT,
                Rutas_Workflow_id_Ruta INT NOT NULL,
                Fecha_Ini_Workflow DATETIME NOT NULL,
                Flag_sistema TINYINT NOT NULL,
                id_dat_ext INT NOT NULL,
                PRIMARY KEY (id_Tarea)
            ) ENGINE=InnoDB;

            CREATE TABLE estados_tarea_workflow
            (
                id_Estado BIGINT NOT NULL AUTO_INCREMENT,
                Inicio_Tareas_Workflow_id_Tarea BIGINT NOT NULL,
                Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INT NOT NULL,
                Id_Actividad INT NOT NULL,
                Id_Usuario INT NOT NULL,
                ID_FLUJO_TRABAJO INT NOT NULL,
                ID_ACTIVIDAD_FLUJO_TRABAJO INT NOT NULL,
                ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT NOT NULL,
                ESTADO_RECUPERACION_FLUJO_TRABAJO INT NOT NULL,
                ESTADO_ACTIVIDA_MODULO_RAD INT NOT NULL,
                FECHA_INICIO DATETIME NOT NULL,
                FECHA_SELECCION DATETIME NULL,
                FECHA_FIN DATETIME NULL,
                ESTADO_PRIORIDAD INT NOT NULL,
                ESTADO_TAREA INT NOT NULL,
                PRIMARY KEY (id_Estado),
                KEY IX_estados_tarea_workflow_lock (Inicio_Tareas_Workflow_id_Tarea, FECHA_SELECCION, FECHA_FIN, ESTADO_TAREA)
            ) ENGINE=InnoDB;

            CREATE TABLE wf_log_workflow
            (
                id_log_workflow BIGINT NOT NULL AUTO_INCREMENT,
                usuario_workflow_idU_suario BIGINT NOT NULL,
                fecha_hora DATETIME NOT NULL,
                operacion VARCHAR(64) NOT NULL,
                ID_TAREA_WORKFLOW BIGINT NOT NULL,
                datos_operacion TEXT NOT NULL,
                opcion INT NOT NULL,
                descripcion_opcion VARCHAR(128) NOT NULL,
                ip_transacion VARCHAR(64) NOT NULL,
                id_operacion BIGINT NOT NULL,
                PRIMARY KEY (id_log_workflow)
            ) ENGINE=InnoDB;

            CREATE TABLE workflow_terminaciones_idempotencia
            (
                id_terminacion_idempotencia BIGINT NOT NULL AUTO_INCREMENT,
                inicio_tareas_workflow_id_tarea BIGINT NOT NULL,
                id_usuario_workflow INT NOT NULL,
                operacion INT NOT NULL,
                client_request_id VARCHAR(128) NOT NULL,
                payload_hash CHAR(64) NOT NULL,
                estado VARCHAR(16) NOT NULL,
                id_estado_cerrado BIGINT NULL,
                id_tarea_sucesora BIGINT NULL,
                id_log_workflow BIGINT NULL,
                radicacion_actualizada TINYINT NULL,
                codigo_resultado VARCHAR(128) NULL,
                resultado_canonico JSON NULL,
                fecha_creacion DATETIME NOT NULL,
                fecha_actualizacion DATETIME NOT NULL,
                fecha_expiracion DATETIME NOT NULL,
                PRIMARY KEY (id_terminacion_idempotencia),
                UNIQUE KEY UX_wf_terminacion_idempotencia_intencion
                    (inicio_tareas_workflow_id_tarea, id_usuario_workflow, operacion, client_request_id)
            ) ENGINE=InnoDB;
            """);
    }

    private async Task CreateRadicacionSchemaAsync()
    {
        await ExecuteBatchesAsync(_radicacionConnectionString, """
            CREATE TABLE ra_rad_estados_modulo_radicacion
            (
                id_estado_radicado BIGINT NOT NULL,
                id_tarea_workflow BIGINT NOT NULL,
                estado INT NOT NULL,
                PRIMARY KEY (id_estado_radicado)
            ) ENGINE=InnoDB;
            """);
    }

    private async Task SeedAsync()
    {
        await using (var workflowConnection = new MySqlConnection(_workflowConnectionString))
        {
            await workflowConnection.OpenAsync();
            await workflowConnection.ExecuteAsync("""
                INSERT INTO inicio_tareas_workflow
                    (id_Tarea, Rutas_Workflow_id_Ruta, Fecha_Ini_Workflow, Flag_sistema, id_dat_ext)
                VALUES
                    (@TaskId, 41, UTC_TIMESTAMP(), 1, 0);

                INSERT INTO estados_tarea_workflow
                    (id_Estado, Inicio_Tareas_Workflow_id_Tarea, Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,
                     Id_Actividad, Id_Usuario, ID_FLUJO_TRABAJO, ID_ACTIVIDAD_FLUJO_TRABAJO,
                     ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, ESTADO_RECUPERACION_FLUJO_TRABAJO,
                     ESTADO_ACTIVIDA_MODULO_RAD, FECHA_INICIO, FECHA_SELECCION, FECHA_FIN,
                     ESTADO_PRIORIDAD, ESTADO_TAREA)
                VALUES
                    (@StateId, @TaskId, 41, 51, 61, 0, 0, 0, 0, 0, UTC_TIMESTAMP(), UTC_TIMESTAMP(), NULL, 0, 0);
                """,
                new { TaskId = OriginalTaskId, StateId = OriginalStateId });
        }

        await using var radicacionConnection = new MySqlConnection(_radicacionConnectionString);
        await radicacionConnection.OpenAsync();
        await radicacionConnection.ExecuteAsync(
            "INSERT INTO ra_rad_estados_modulo_radicacion (id_estado_radicado, id_tarea_workflow, estado) VALUES (@StateId, @TaskId, @State);",
            new { StateId = RadicacionStateId, TaskId = OriginalTaskId, State = OriginalRadicacionState });
    }

    private static async Task ExecuteBatchesAsync(string connectionString, string script)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        foreach (var batch in script.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            await connection.ExecuteAsync(batch);
        }
    }

    private static string WithDatabase(MySqlConnectionStringBuilder source, string database)
    {
        var builder = new MySqlConnectionStringBuilder(source.ConnectionString)
        {
            Database = database
        };
        return builder.ConnectionString;
    }

    private static WorkflowIdempotencyKey CreateIdempotencyKey(string clientRequestId) =>
        new(OriginalTaskId, 61, WorkflowTransitionOperation.Normal, clientRequestId);

    private static WorkflowPayloadHash CreatePayloadHash() =>
        new("3C2D1E0F4A5B6C7D8E9F00112233445566778899AABBCCDDEEFF001122334455");

    private sealed class DisposableMySqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public DisposableMySqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection GetOpenConnection(string? dbAlias = null)
        {
            var connection = new MySqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        public async Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null)
        {
            var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public string ProviderBsd() => "mysql";

        public IEnumerable<string> GetAvailableAliases() => ["WF", "DA"];
    }
}
