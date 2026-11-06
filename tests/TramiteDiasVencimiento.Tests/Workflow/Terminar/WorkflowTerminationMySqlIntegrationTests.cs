using System.Data;
using System.Diagnostics;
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
    private static readonly Lazy<bool> DockerAvailable = new(IsDockerDesktopLinuxDaemonAvailable);

    public DockerRequiredFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM379_MYSQL_ADMIN_CONNECTION_STRING"))
            && !DockerAvailable.Value)
        {
            Skip = "Requiere Testcontainers/Docker: el daemon dockerDesktopLinuxEngine no está disponible o no responde saludablemente.";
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
            if (!pipe.IsConnected)
            {
                return false;
            }

            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "version --format {{.Server.Version}}",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
            if (process is null || !process.WaitForExit(3000))
            {
                try { process?.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
                return false;
            }

            return process.ExitCode == 0 && !string.IsNullOrWhiteSpace(process.StandardOutput.ReadToEnd());
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException
            or System.Security.SecurityException
            or System.ComponentModel.Win32Exception)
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
/// Testcontainers instance or explicitly supplied admin connection, always with
/// disposable WF and DA schemas. It never writes a business database.
/// </summary>
public sealed partial class WorkflowTerminationMySqlIntegrationTests : IAsyncLifetime
{
    private const long OriginalTaskId = 9001;
    private const long OriginalStateId = 9101;
    private const long RadicacionStateId = 9201;
    private const int OriginalRadicacionState = 7;
    private const int TargetRadicacionState = 8;

    private MySqlContainer? _container;
    private readonly string _workflowSchema = $"scrum379_wf_{Guid.NewGuid():N}";
    private readonly string _radicacionSchema = $"scrum379_da_{Guid.NewGuid():N}";
    private string? _adminConnectionString;
    private string _workflowConnectionString = string.Empty;
    private string _radicacionConnectionString = string.Empty;

    public async Task InitializeAsync()
    {
        var suppliedAdmin = Environment.GetEnvironmentVariable("SCRUM379_MYSQL_ADMIN_CONNECTION_STRING");
        MySqlConnectionStringBuilder bootstrap;
        if (string.IsNullOrWhiteSpace(suppliedAdmin))
        {
            _container = new MySqlBuilder()
                .WithImage("mysql:8.0")
                .WithDatabase("scrum379_bootstrap")
                .WithUsername("root")
                .WithPassword("root")
                .Build();
            await _container.StartAsync();
            bootstrap = new MySqlConnectionStringBuilder(_container.GetConnectionString());
        }
        else
        {
            bootstrap = new MySqlConnectionStringBuilder(suppliedAdmin) { Database = string.Empty };
            _adminConnectionString = bootstrap.ConnectionString;
        }

        await using (var connection = new MySqlConnection(bootstrap.ConnectionString))
        {
            await connection.OpenAsync();
            await connection.ExecuteAsync($"CREATE DATABASE `{_workflowSchema}`;");
            await connection.ExecuteAsync($"CREATE DATABASE `{_radicacionSchema}`;");
        }

        // Ambos aliases deben representar el mismo servidor/sesión física para
        // que el gate habilite la transacción atómica de una sola conexión;
        // las tablas siguen aisladas por los nombres de esquema cualificados.
        _workflowConnectionString = WithDatabase(bootstrap, _workflowSchema);
        _radicacionConnectionString = WithDatabase(bootstrap, _radicacionSchema);

        await CreateWorkflowSchemaAsync();
        await CreateRadicacionSchemaAsync();
        await SeedAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
            return;
        }

        if (!string.IsNullOrWhiteSpace(_adminConnectionString))
        {
            await using var connection = new MySqlConnection(_adminConnectionString);
            await connection.OpenAsync();
            await connection.ExecuteAsync($"DROP DATABASE IF EXISTS `{_workflowSchema}`;");
            await connection.ExecuteAsync($"DROP DATABASE IF EXISTS `{_radicacionSchema}`;");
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
    public async Task ExecuteAsync_CommitAndReplay_PersistsOneFinalStateOnTheSameTask()
    {
        var result = await ExecuteFinalTransitionAsync("final-commit-replay-key");

        Assert.Equal(OriginalTaskId, result.ClosedTaskId);
        Assert.Equal(WorkflowTransitionOperation.Final, result.Operation);
        Assert.Null(result.SuccessorTaskId);
        Assert.NotNull(result.CreatedStateId);

        var replay = await ReadReplayAsync(
            "final-commit-replay-key", WorkflowTransitionOperation.Final);

        Assert.Equal(WorkflowIdempotencyResolution.Replay, replay.Resolution);
        Assert.Equal(result, replay.CanonicalResult);
        await AssertCommittedTransitionAsync(result, finalActivityId: 99);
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
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT ESTADO_ACTIVIDA_MODULO_RAD FROM estados_tarea_workflow WHERE id_Estado = @StateId;",
            new { StateId = OriginalStateId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea = @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea = @TaskId;",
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
    public async Task ExecuteAsync_FinalFailureAfterRadicacionUpdate_RollsBackStateAndKeepsTheSameTask()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ExecuteFinalTransitionAsync("final-rollback-key", failAfterRadicacionUpdate: true));

        await using var workflowConnection = new MySqlConnection(_workflowConnectionString);
        await workflowConnection.OpenAsync();
        await using var radicacionConnection = new MySqlConnection(_radicacionConnectionString);
        await radicacionConnection.OpenAsync();

        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado=@StateId AND FECHA_FIN IS NOT NULL;",
            new { StateId = OriginalStateId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT ESTADO_ACTIVIDA_MODULO_RAD FROM estados_tarea_workflow WHERE id_Estado=@StateId;",
            new { StateId = OriginalStateId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=@TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId AND Id_Actividad=99;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf_log_workflow;"));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM workflow_terminaciones_idempotencia;"));
        Assert.Equal(OriginalRadicacionState, await radicacionConnection.ExecuteScalarAsync<int>(
            "SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=@StateId;",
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
        await Assert.ThrowsAsync<WorkflowTransitionConcurrencyException>(() => second);

        await using var workflowConnection = new MySqlConnection(_workflowConnectionString);
        await workflowConnection.OpenAsync();

        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea = @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(2, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea = @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
        Assert.Equal(firstResult.SuccessorTaskId, await workflowConnection.ExecuteScalarAsync<long>(
            "SELECT id_tarea_sucesora FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
    }

    [DockerRequiredFact]
    public async Task ExecuteAsync_ParallelFinalDistinctKeys_LeavesOneFinalState()
    {
        var firstLockAcquired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first = ExecuteFinalTransitionAsync(
            "final-parallel-first", firstLockAcquired, TimeSpan.FromMilliseconds(250));

        await firstLockAcquired.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var second = ExecuteFinalTransitionAsync("final-parallel-second");

        var winner = await first;
        await Assert.ThrowsAsync<WorkflowTransitionConcurrencyException>(() => second);

        await using var connection = new MySqlConnection(_workflowConnectionString);
        await connection.OpenAsync();
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=@TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId AND Id_Actividad=99;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(winner.CreatedStateId, await connection.ExecuteScalarAsync<long>(
            "SELECT id_tarea_sucesora FROM workflow_terminaciones_idempotencia WHERE estado='COMPLETED';"));
    }

    private Task<CompleteWorkflowTaskResult> ExecuteFinalTransitionAsync(
        string clientRequestId,
        TaskCompletionSource? firstLockAcquired = null,
        TimeSpan? delayAfterLock = null,
        bool failAfterRadicacionUpdate = false) =>
        ExecuteNormalTransitionAsync(
            clientRequestId,
            firstLockAcquired,
            delayAfterLock,
            failAfterRadicacionUpdate,
            WorkflowTransitionOperation.Final);

    private async Task<CompleteWorkflowTaskResult> ExecuteNormalTransitionAsync(
        string clientRequestId,
        TaskCompletionSource? firstLockAcquired = null,
        TimeSpan? delayAfterLock = null,
        bool failAfterRadicacionUpdate = false,
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal,
        ContextoConfiableEnvioInicialRadicacion? contextoManual = null,
        bool flujoManual = false,
        Func<WorkflowTransitionScope, CancellationToken, Task>? despuesDeValidarContexto = null)
    {
        var topology = await ResolveTopologyAsync(contextoManual is not null);
        var dialect = new MySqlWorkflowDatabaseDialect();
        var crud = new DapperCrudEngine(new DisposableMySqlConnectionFactory(_workflowConnectionString));
        var idempotency = new WorkflowIdempotencyRepository(
            new DapperCrudWorkflowIdempotencyStore(crud, dialect, new MySqlWorkflowIdempotencyLockReader()));
        var tasks = new WorkflowTaskTransitionRepository(
            new DapperCrudWorkflowTaskTransitionStore(crud, dialect, new MySqlWorkflowTaskLockReader()));
        var successors = new WorkflowSuccessorTaskRepository(new DapperCrudWorkflowSuccessorTaskStore(crud, dialect));
        var contextRepository = contextoManual is null ? null : CrearRepositorioContextoManual();
        var radicacion = new WorkflowRadicacionTransitionRepository(new DapperCrudWorkflowRadicacionTransitionStore(crud, dialect, contextRepository));
        var audit = new WorkflowTerminationAuditRepository(new DapperCrudWorkflowTerminationAuditStore(crud, dialect));
        var key = CreateIdempotencyKey(clientRequestId, operation);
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
                    // Match the production service: losing the active-state lock is concurrency,
                    // including the case where the winner already committed its close.
                    throw new WorkflowTransitionConcurrencyException(
                        new InvalidOperationException("The active task was not available for this transaction."));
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

                var createdStateId = operation == WorkflowTransitionOperation.Final
                    ? await successors.CreateStateAsync(
                        OriginalTaskId,
                        new TrustedWorkflowStateInstruction(41, 99, null, 0, 0, 0, 0, 0, 0, 0)
                        {
                            Operation = WorkflowTransitionOperation.Final
                        },
                        scope,
                        cancellationToken)
                    : await successors.CreateAsync(
                        OriginalTaskId,
                        new TrustedWorkflowSuccessorInstruction(
                            41, 51, 61, flujoManual ? 39 : 0, flujoManual ? 178 : 0, flujoManual ? 61 : 0, 0, 0, 0, 0),
                        scope,
                        cancellationToken);

                var radicacionResolution = await radicacion.UpdateIfRequiredAsync(
                    topology,
                    new TrustedRadicacionStateTransition(
                        RadicacionStateId,
                        OriginalTaskId,
                        contextoManual is null ? OriginalRadicacionState : 0,
                        contextoManual is null ? TargetRadicacionState : 2)
                    { ContextoInicialManual = contextoManual },
                    scope,
                    cancellationToken);

                if (failAfterRadicacionUpdate)
                {
                    throw new InvalidOperationException(
                        "Induced failure after the conditional Radicacion update.");
                }

                if (despuesDeValidarContexto is not null)
                    await despuesDeValidarContexto(scope, cancellationToken);

                var auditLogId = await audit.CreateAsync(
                    new TrustedWorkflowTerminationAudit(
                        WorkflowUserId: 61,
                        WorkflowTaskId: OriginalTaskId,
                        ClosedStateId: lockedTask.Task.StateId,
                        SuccessorTaskId: operation == WorkflowTransitionOperation.Normal ? createdStateId : null,
                        RadicacionUpdated: radicacionResolution == WorkflowRadicacionUpdateResolution.Updated,
                        CreatedStateId: createdStateId,
                        Operation: operation),
                    scope,
                    cancellationToken);

                var result = operation == WorkflowTransitionOperation.Final
                    ? CompleteWorkflowTaskResult.Final(
                        OriginalTaskId, createdStateId,
                        radicacionResolution == WorkflowRadicacionUpdateResolution.Updated,
                        WorkflowTransitionConsistencyMode.AtomicRequired, auditLogId)
                    : new CompleteWorkflowTaskResult(
                        OriginalTaskId, createdStateId,
                        radicacionResolution == WorkflowRadicacionUpdateResolution.Updated,
                        WorkflowTransitionConsistencyMode.AtomicRequired, auditLogId);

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

    private async Task<WorkflowIdempotencyReservation> ReadReplayAsync(
        string clientRequestId,
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal)
    {
        var topology = await ResolveTopologyAsync();
        var dialect = new MySqlWorkflowDatabaseDialect();
        var crud = new DapperCrudEngine(new DisposableMySqlConnectionFactory(_workflowConnectionString));
        var repository = new WorkflowIdempotencyRepository(
            new DapperCrudWorkflowIdempotencyStore(crud, dialect, new MySqlWorkflowIdempotencyLockReader()));

        return await CreateUnitOfWork().ExecuteAsync(
            topology,
            (scope, cancellationToken) => repository.ReserveAsync(
                CreateIdempotencyKey(clientRequestId, operation),
                CreatePayloadHash(),
                scope,
                cancellationToken),
            CancellationToken.None);
    }

    private async Task<WorkflowAtomicTopology> ResolveTopologyAsync(bool contextoManual = false)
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
            new TrustedWorkflowTopologyRequest("WF", "DA", RequiresRadicacionUpdate: true)
            { RequiresManualRadicacionContext = contextoManual },
            CancellationToken.None);

        return result.IsEligible ? result.Topology!
            : throw new InvalidOperationException($"The disposable MySQL topology was rejected: {result.Failure}.");
    }

    private IWorkflowTransitionUnitOfWork CreateUnitOfWork() =>
        new MySqlWorkflowTransitionUnitOfWork(
            new MySqlWorkflowTransactionSessionFactory(
                new DisposableMySqlConnectionFactory(_workflowConnectionString)));

    private async Task AssertCommittedTransitionAsync(
        CompleteWorkflowTaskResult result,
        int finalActivityId = 0)
    {
        await using var workflowConnection = new MySqlConnection(_workflowConnectionString);
        await workflowConnection.OpenAsync();
        await using var radicacionConnection = new MySqlConnection(_radicacionConnectionString);
        await radicacionConnection.OpenAsync();

        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado = @StateId AND FECHA_FIN IS NOT NULL;",
            new { StateId = OriginalStateId }));
        Assert.Equal(0, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT ESTADO_ACTIVIDA_MODULO_RAD FROM estados_tarea_workflow WHERE id_Estado = @StateId;",
            new { StateId = OriginalStateId }));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea = @TaskId;",
            new { TaskId = OriginalTaskId }));
        Assert.Equal(2, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea = @TaskId;",
            new { TaskId = OriginalTaskId }));
        if (finalActivityId > 0)
        {
            Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId AND Id_Actividad=@ActivityId AND Id_Usuario IS NULL;",
                new { TaskId = OriginalTaskId, ActivityId = finalActivityId }));
        }
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM wf_log_workflow;"));
        Assert.Equal(1, await workflowConnection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM workflow_terminaciones_idempotencia WHERE estado = 'COMPLETED';"));
        Assert.Equal(TargetRadicacionState, await radicacionConnection.ExecuteScalarAsync<int>(
            "SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado = @StateId;",
            new { StateId = RadicacionStateId }));
        Assert.Equal(result.CreatedStateId, await workflowConnection.ExecuteScalarAsync<long>(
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
                Id_Usuario INT NULL,
                ID_FLUJO_TRABAJO INT NOT NULL,
                ID_ACTIVIDAD_FLUJO_TRABAJO INT NOT NULL,
                ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT NOT NULL,
                ESTADO_RECUPERACION_FLUJO_TRABAJO INT NOT NULL,
                ESTADO_ACTIVIDA_MODULO_RAD INT NOT NULL,
                FECHA_INICIO DATETIME NOT NULL,
                FECHA_SELECCION DATETIME NULL,
                FECHA_FIN DATETIME NULL,
                Duracion_Seleccion_Fin BIGINT NULL,
                TOTAL_DURACION_ACTIVIDAD BIGINT NULL,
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
                resultado_canonico LONGTEXT NULL,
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
                    (@StateId, @TaskId, 41, 51, 61, 0, 0, 0, 0, 1, UTC_TIMESTAMP(), UTC_TIMESTAMP(), NULL, 0, 0);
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

    private static WorkflowIdempotencyKey CreateIdempotencyKey(
        string clientRequestId,
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal) =>
        new(OriginalTaskId, 61, operation, clientRequestId);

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
