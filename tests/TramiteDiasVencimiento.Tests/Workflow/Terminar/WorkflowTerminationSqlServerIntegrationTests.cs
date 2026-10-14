using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Testcontainers.MsSql;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

/// <summary>
/// Disposable SQL Server 2022 evidence for G-01/G-04. It never reads an
/// application connection string or business data.
/// </summary>
public sealed class WorkflowTerminationSqlServerIntegrationTests : IAsyncLifetime
{
    private const int OriginalRadicacionState = 7;
    private const int TargetRadicacionState = 8;
    private MsSqlContainer? _container;
    private string _connectionString = string.Empty;

    public async Task InitializeAsync()
    {
        _container = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();
        await _container.StartAsync();
        _connectionString = _container.GetConnectionString();
        await CreateSchemaAsync();
        await SeedAsync(9001, 9101, 9201);
        await SeedAsync(9002, 9102, 9202);
        await SeedAsync(9003, 9103, 9203);
        await SeedAsync(9004, 9104, 9204);
        await SeedAsync(9005, 9105, 9205);
        await SeedAsync(9006, 9106, 9206);
    }

    public async Task DisposeAsync()
    {
        if (_container is not null) await _container.DisposeAsync();
    }

    [DockerRequiredFact]
    public async Task CommitReplayRollbackAndConcurrency_UseOneAtomicSqlServerTransaction()
    {
        var topology = await ResolveTopologyAsync();
        Assert.True(topology.IsSingleConnectionEligible);

        var committed = await ExecuteAsync(topology, 9001, 9101, 9201, "sqlserver-commit");
        var replay = await ReadReplayAsync(topology, 9001, "sqlserver-commit");
        Assert.Equal(WorkflowIdempotencyResolution.Replay, replay.Resolution);
        Assert.Equal(committed, replay.CanonicalResult);
        await AssertCommittedAsync(9001, 9101, 9201, committed);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ExecuteAsync(topology, 9002, 9102, 9202, "sqlserver-rollback", failAfterRadicacion: true));
        await AssertRolledBackAsync(9002, 9102, 9202);

        var lockAcquired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first = ExecuteAsync(topology, 9003, 9103, 9203, "sqlserver-parallel-1",
            lockAcquired, TimeSpan.FromMilliseconds(250));
        await lockAcquired.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var second = ExecuteAsync(topology, 9003, 9103, 9203, "sqlserver-parallel-2");
        var winner = await first;
        await Assert.ThrowsAsync<InvalidOperationException>(() => second);
        await AssertCommittedAsync(9003, 9103, 9203, winner);
        await using var verification = new SqlConnection(_connectionString);
        await verification.OpenAsync();
        Assert.Equal(1, await verification.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=9003 AND estado='COMPLETED';"));

        var final = await ExecuteAsync(topology, 9004, 9104, 9204, "sqlserver-final-commit",
            operation: WorkflowTransitionOperation.Final);
        Assert.Null(final.SuccessorTaskId);
        Assert.NotNull(final.CreatedStateId);
        Assert.Equal(WorkflowTransitionOperation.Final, final.Operation);
        var finalReplay = await ReadReplayAsync(topology, 9004, "sqlserver-final-commit",
            WorkflowTransitionOperation.Final);
        Assert.Equal(WorkflowIdempotencyResolution.Replay, finalReplay.Resolution);
        Assert.Equal(final, finalReplay.CanonicalResult);
        await AssertCommittedAsync(9004, 9104, 9204, final, finalActivityId: 99);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ExecuteAsync(topology, 9005, 9105, 9205, "sqlserver-final-rollback",
                failAfterRadicacion: true, operation: WorkflowTransitionOperation.Final));
        await AssertRolledBackAsync(9005, 9105, 9205);

        var finalLockAcquired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstFinal = ExecuteAsync(topology, 9006, 9106, 9206, "sqlserver-final-parallel-1",
            finalLockAcquired, TimeSpan.FromMilliseconds(250), operation: WorkflowTransitionOperation.Final);
        await finalLockAcquired.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var secondFinal = ExecuteAsync(topology, 9006, 9106, 9206, "sqlserver-final-parallel-2",
            operation: WorkflowTransitionOperation.Final);
        var finalWinner = await firstFinal;
        await Assert.ThrowsAsync<InvalidOperationException>(() => secondFinal);
        await AssertCommittedAsync(9006, 9106, 9206, finalWinner, finalActivityId: 99);
    }

    private async Task<CompleteWorkflowTaskResult> ExecuteAsync(
        WorkflowAtomicTopology topology,
        long taskId,
        long stateId,
        long radicacionStateId,
        string requestId,
        TaskCompletionSource? lockAcquired = null,
        TimeSpan? delayAfterLock = null,
        bool failAfterRadicacion = false,
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal)
    {
        var dialect = new SqlServerWorkflowDatabaseDialect();
        var crud = new DapperCrudEngine(new DisposableSqlServerConnectionFactory(_connectionString));
        var idempotency = new WorkflowIdempotencyRepository(
            new DapperCrudWorkflowIdempotencyStore(crud, dialect, new SqlServerWorkflowIdempotencyLockReader()));
        var tasks = new WorkflowTaskTransitionRepository(
            new DapperCrudWorkflowTaskTransitionStore(crud, dialect, new SqlServerWorkflowTaskLockReader()));
        var successors = new WorkflowSuccessorTaskRepository(new DapperCrudWorkflowSuccessorTaskStore(crud, dialect));
        var radicacion = new WorkflowRadicacionTransitionRepository(new DapperCrudWorkflowRadicacionTransitionStore(crud, dialect));
        var audit = new WorkflowTerminationAuditRepository(new DapperCrudWorkflowTerminationAuditStore(crud, dialect));
        var key = Key(taskId, requestId, operation);
        var hash = Hash();

        return await UnitOfWork().ExecuteAsync(topology, async (scope, cancellationToken) =>
        {
            var reservation = await idempotency.ReserveAsync(key, hash, scope, cancellationToken);
            if (reservation.Resolution == WorkflowIdempotencyResolution.Replay)
                return reservation.CanonicalResult ?? throw new InvalidOperationException("Replay result required.");
            if (reservation.Resolution != WorkflowIdempotencyResolution.Proceed)
                throw new InvalidOperationException("Idempotency reservation unavailable.");

            var locked = await tasks.LockActiveAsync(taskId, stateId, scope, cancellationToken);
            if (locked.Resolution != WorkflowTaskLockResolution.Acquired || locked.Task is null)
                throw new InvalidOperationException("Active task unavailable.");
            lockAcquired?.TrySetResult();
            if (delayAfterLock.HasValue) await Task.Delay(delayAfterLock.Value, cancellationToken);
            if (await tasks.CloseAsync(locked, scope, cancellationToken) != WorkflowTaskCloseResolution.Closed)
                throw new InvalidOperationException("Task close failed.");

            var createdStateId = operation == WorkflowTransitionOperation.Final
                ? await successors.CreateStateAsync(taskId,
                    new TrustedWorkflowStateInstruction(41, 99, null, 0, 0, 0, 0, 0, 0, 0)
                    {
                        Operation = WorkflowTransitionOperation.Final
                    }, scope, cancellationToken)
                : await successors.CreateAsync(taskId, new TrustedWorkflowSuccessorInstruction(
                    41, 51, 61, 0, 0, 0, 0, 0, 0, checked((int)taskId)), scope, cancellationToken);
            var radicacionResult = await radicacion.UpdateIfRequiredAsync(topology,
                new TrustedRadicacionStateTransition(radicacionStateId, taskId,
                    OriginalRadicacionState, TargetRadicacionState), scope, cancellationToken);
            if (failAfterRadicacion) throw new InvalidOperationException("Induced rollback after Radicacion update.");

            var auditId = await audit.CreateAsync(new TrustedWorkflowTerminationAudit(
                61, taskId, stateId,
                operation == WorkflowTransitionOperation.Normal ? createdStateId : null,
                radicacionResult == WorkflowRadicacionUpdateResolution.Updated,
                CreatedStateId: createdStateId,
                Operation: operation), scope, cancellationToken);
            var result = operation == WorkflowTransitionOperation.Final
                ? CompleteWorkflowTaskResult.Final(taskId, createdStateId, true,
                    WorkflowTransitionConsistencyMode.AtomicRequired, auditId)
                : new CompleteWorkflowTaskResult(taskId, createdStateId, true,
                    WorkflowTransitionConsistencyMode.AtomicRequired, auditId);
            await idempotency.CompleteAsync(reservation, hash, stateId, result, scope, cancellationToken);
            return result;
        }, CancellationToken.None);
    }

    private Task<WorkflowIdempotencyReservation> ReadReplayAsync(
        WorkflowAtomicTopology topology, long taskId, string requestId,
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal)
    {
        var dialect = new SqlServerWorkflowDatabaseDialect();
        var crud = new DapperCrudEngine(new DisposableSqlServerConnectionFactory(_connectionString));
        var repository = new WorkflowIdempotencyRepository(
            new DapperCrudWorkflowIdempotencyStore(crud, dialect, new SqlServerWorkflowIdempotencyLockReader()));
        return UnitOfWork().ExecuteAsync(topology,
            (scope, token) => repository.ReserveAsync(Key(taskId, requestId, operation), Hash(), scope, token),
            CancellationToken.None);
    }

    private async Task<WorkflowAtomicTopology> ResolveTopologyAsync()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DbEngine"] = "sqlserver",
            ["ConnectionStrings:SqlServerConnection_WF"] = _connectionString,
            ["ConnectionStrings:SqlServerConnection_RAD"] = _connectionString
        }).Build();
        var result = await new WorkflowAtomicTopologyGate(configuration,
            new SqlServerWorkflowTopologyMetadataReader(), new SqlServerWorkflowDatabaseDialect())
            .ResolveAsync(new TrustedWorkflowTopologyRequest("WF", "RAD", true), CancellationToken.None);
        return result.Topology ?? throw new InvalidOperationException($"SQL Server topology rejected: {result.Failure}.");
    }

    private IWorkflowTransitionUnitOfWork UnitOfWork() =>
        new SqlServerWorkflowTransitionUnitOfWork(
            new SqlServerWorkflowTransactionSessionFactory(
                new DisposableSqlServerConnectionFactory(_connectionString)));

    private async Task AssertCommittedAsync(
        long taskId,
        long stateId,
        long radicacionStateId,
        CompleteWorkflowTaskResult result,
        int finalActivityId = 0)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.estados_tarea_workflow WHERE id_Estado=@StateId AND FECHA_FIN IS NOT NULL;", new { StateId = stateId }));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>(
            "SELECT ESTADO_ACTIVIDA_MODULO_RAD FROM wf.estados_tarea_workflow WHERE id_Estado=@StateId;", new { StateId = stateId }));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.inicio_tareas_workflow WHERE id_Tarea=@TaskId;", new { TaskId = taskId }));
        Assert.Equal(2, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId;", new { TaskId = taskId }));
        if (finalActivityId > 0)
        {
            Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM wf.estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId AND Id_Actividad=@ActivityId AND Id_Usuario IS NULL;",
                new { TaskId = taskId, ActivityId = finalActivityId }));
        }
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.wf_log_workflow WHERE ID_TAREA_WORKFLOW=@TaskId;", new { TaskId = taskId }));
        Assert.Equal(TargetRadicacionState, await connection.ExecuteScalarAsync<int>(
            "SELECT estado FROM da.ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=@Id;", new { Id = radicacionStateId }));
        Assert.Equal(result.CreatedStateId, await connection.ExecuteScalarAsync<long>(
            "SELECT id_tarea_sucesora FROM wf.workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=@TaskId AND estado='COMPLETED';", new { TaskId = taskId }));
    }

    private async Task AssertRolledBackAsync(long taskId, long stateId, long radicacionStateId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.estados_tarea_workflow WHERE id_Estado=@StateId AND FECHA_FIN IS NOT NULL;", new { StateId = stateId }));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT ESTADO_ACTIVIDA_MODULO_RAD FROM wf.estados_tarea_workflow WHERE id_Estado=@StateId;", new { StateId = stateId }));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.inicio_tareas_workflow WHERE id_Tarea=@TaskId;", new { TaskId = taskId }));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId;", new { TaskId = taskId }));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.wf_log_workflow WHERE ID_TAREA_WORKFLOW=@TaskId;", new { TaskId = taskId }));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf.workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=@TaskId;", new { TaskId = taskId }));
        Assert.Equal(OriginalRadicacionState, await connection.ExecuteScalarAsync<int>(
            "SELECT estado FROM da.ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=@Id;", new { Id = radicacionStateId }));
    }

    private async Task CreateSchemaAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await connection.ExecuteAsync("CREATE SCHEMA wf;");
        await connection.ExecuteAsync("CREATE SCHEMA da;");
        await connection.ExecuteAsync("""
            CREATE TABLE wf.inicio_tareas_workflow(id_Tarea BIGINT IDENTITY PRIMARY KEY,Rutas_Workflow_id_Ruta INT NOT NULL,Fecha_Ini_Workflow DATETIME2 NOT NULL,Flag_sistema TINYINT NOT NULL,id_dat_ext BIGINT NOT NULL);
            CREATE TABLE wf.estados_tarea_workflow(id_Estado BIGINT IDENTITY PRIMARY KEY,Inicio_Tareas_Workflow_id_Tarea BIGINT NOT NULL,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INT NOT NULL,Id_Actividad INT NOT NULL,Id_Usuario INT NULL,ID_FLUJO_TRABAJO INT NOT NULL,ID_ACTIVIDAD_FLUJO_TRABAJO INT NOT NULL,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT NOT NULL,ESTADO_RECUPERACION_FLUJO_TRABAJO INT NOT NULL,ESTADO_ACTIVIDA_MODULO_RAD INT NOT NULL,FECHA_INICIO DATETIME2 NOT NULL,FECHA_SELECCION DATETIME2 NULL,FECHA_FIN DATETIME2 NULL,Duracion_Seleccion_Fin BIGINT NULL,TOTAL_DURACION_ACTIVIDAD BIGINT NULL,ESTADO_PRIORIDAD INT NOT NULL,ESTADO_TAREA INT NOT NULL);
            CREATE TABLE wf.wf_log_workflow(id_log_workflow BIGINT IDENTITY PRIMARY KEY,usuario_workflow_idU_suario BIGINT NOT NULL,fecha_hora DATETIME2 NOT NULL,operacion NVARCHAR(64) NOT NULL,ID_TAREA_WORKFLOW BIGINT NOT NULL,datos_operacion NVARCHAR(MAX) NOT NULL,opcion INT NOT NULL,descripcion_opcion NVARCHAR(128) NOT NULL,ip_transacion NVARCHAR(64) NOT NULL,id_operacion BIGINT NOT NULL);
            CREATE TABLE wf.workflow_terminaciones_idempotencia(id_terminacion_idempotencia BIGINT IDENTITY PRIMARY KEY,inicio_tareas_workflow_id_tarea BIGINT NOT NULL,id_usuario_workflow INT NOT NULL,operacion INT NOT NULL,client_request_id NVARCHAR(128) NOT NULL,payload_hash CHAR(64) NOT NULL,estado NVARCHAR(16) NOT NULL,id_estado_cerrado BIGINT NULL,id_tarea_sucesora BIGINT NULL,id_log_workflow BIGINT NULL,radicacion_actualizada BIT NOT NULL DEFAULT 0,codigo_resultado NVARCHAR(128) NULL,resultado_canonico NVARCHAR(MAX) NULL,fecha_creacion DATETIME2 NOT NULL,fecha_actualizacion DATETIME2 NOT NULL,fecha_expiracion DATETIME2 NOT NULL);
            CREATE UNIQUE INDEX UX_wf_terminacion_idempotencia_intencion ON wf.workflow_terminaciones_idempotencia(inicio_tareas_workflow_id_tarea,id_usuario_workflow,operacion,client_request_id);
            CREATE TABLE da.ra_rad_estados_modulo_radicacion(id_estado_radicado BIGINT PRIMARY KEY,id_tarea_workflow BIGINT NOT NULL,estado INT NOT NULL);
            """);
    }

    private async Task SeedAsync(long taskId, long stateId, long radicacionStateId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await connection.ExecuteAsync("""
            SET IDENTITY_INSERT wf.inicio_tareas_workflow ON;
            INSERT INTO wf.inicio_tareas_workflow(id_Tarea,Rutas_Workflow_id_Ruta,Fecha_Ini_Workflow,Flag_sistema,id_dat_ext) VALUES(@TaskId,41,SYSUTCDATETIME(),1,@TaskId);
            SET IDENTITY_INSERT wf.inicio_tareas_workflow OFF;
            SET IDENTITY_INSERT wf.estados_tarea_workflow ON;
            INSERT INTO wf.estados_tarea_workflow(id_Estado,Inicio_Tareas_Workflow_id_Tarea,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,Id_Actividad,Id_Usuario,ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,ESTADO_RECUPERACION_FLUJO_TRABAJO,ESTADO_ACTIVIDA_MODULO_RAD,FECHA_INICIO,FECHA_SELECCION,FECHA_FIN,ESTADO_PRIORIDAD,ESTADO_TAREA) VALUES(@StateId,@TaskId,41,51,61,0,0,0,0,1,SYSUTCDATETIME(),SYSUTCDATETIME(),NULL,0,0);
            SET IDENTITY_INSERT wf.estados_tarea_workflow OFF;
            INSERT INTO da.ra_rad_estados_modulo_radicacion(id_estado_radicado,id_tarea_workflow,estado) VALUES(@RadicacionStateId,@TaskId,@State);
            """, new { TaskId = taskId, StateId = stateId, RadicacionStateId = radicacionStateId, State = OriginalRadicacionState });
    }

    private static WorkflowIdempotencyKey Key(
        long taskId,
        string requestId,
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal) =>
        new(taskId, 61, operation, requestId);
    private static WorkflowPayloadHash Hash() =>
        new("3C2D1E0F4A5B6C7D8E9F00112233445566778899AABBCCDDEEFF001122334455");

    private sealed class DisposableSqlServerConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        public IDbConnection GetOpenConnection(string? dbAlias = null)
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public async Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null)
        {
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public string ProviderBsd() => "sqlserver";
        public IEnumerable<string> GetAvailableAliases() => ["WF", "RAD"];
    }
}
