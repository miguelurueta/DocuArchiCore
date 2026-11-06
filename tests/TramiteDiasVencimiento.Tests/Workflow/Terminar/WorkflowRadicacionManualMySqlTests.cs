using System.Data;
using Dapper;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

/// <summary>Solo usa MySQL explícitamente configurado; no inicia Docker ni escribe bases de negocio.</summary>
public sealed class MySqlLocalConfiguradoTheoryAttribute : TheoryAttribute
{
    public MySqlLocalConfiguradoTheoryAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM379_MYSQL_ADMIN_CONNECTION_STRING")))
            Skip = "Requiere MySQL local configurado explícitamente; no se inicia Docker para SCRUM-487.";
    }
}

public sealed partial class WorkflowTerminationMySqlIntegrationTests
{
    [MySqlLocalConfiguradoTheory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Scrum487_MySqlConsultaContextoExcluyeRadicadosDeOtrasTareas(int cantidadVinculosPropios)
    {
        await PrepararTablasContextoManualAsync();
        await using var connection = new MySqlConnection(_radicacionConnectionString);
        await connection.OpenAsync();
        await connection.ExecuteAsync("""
            INSERT INTO ra_rad_estados_modulo_radicacion (id_estado_radicado,id_tarea_workflow,estado)
            VALUES (@EstadoAjenoA,@TareaAjenaA,1),(@EstadoAjenoB,@TareaAjenaB,2)
            """, new { EstadoAjenoA = RadicacionStateId + 100, EstadoAjenoB = RadicacionStateId + 101,
                TareaAjenaA = OriginalTaskId + 100, TareaAjenaB = OriginalTaskId + 101 });
        if (cantidadVinculosPropios == 0)
            await connection.ExecuteAsync("DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_tarea_workflow=@Id",
                new { Id = OriginalTaskId });
        if (cantidadVinculosPropios == 2)
            await connection.ExecuteAsync("INSERT INTO ra_rad_estados_modulo_radicacion (id_estado_radicado,id_tarea_workflow,estado) VALUES (@Estado,@Tarea,0)",
                new { Estado = RadicacionStateId + 1, Tarea = OriginalTaskId });

        var vinculos = await CrearRepositorioContextoManual().ConsultarVinculosRadicacionAsync(
            OriginalTaskId, 61, "DA", CancellationToken.None);

        Assert.Equal(cantidadVinculosPropios, vinculos.Count);
        Assert.All(vinculos, vinculo => Assert.Equal(OriginalTaskId, vinculo.IdTareaWorkflow));
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scrum487_MySqlDosIntencionesManualesConfirmanUnSoloEnvio(bool final)
    {
        await PrepararTablasContextoManualAsync();
        var contexto = await ConsultarContextoManualAsync();
        var acquired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var operation = final ? WorkflowTransitionOperation.Final : WorkflowTransitionOperation.Normal;
        var first = ExecuteNormalTransitionAsync("scrum487-manual-race-first", firstLockAcquired: acquired,
            delayAfterLock: TimeSpan.FromMilliseconds(250), operation: operation, contextoManual: contexto);
        await acquired.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var second = ExecuteNormalTransitionAsync("scrum487-manual-race-second", operation: operation, contextoManual: contexto);
        Assert.True((await first).RadicacionUpdated);
        await Assert.ThrowsAsync<WorkflowTransitionConcurrencyException>(() => second);
        await using var connection = new MySqlConnection(_workflowConnectionString);
        await connection.OpenAsync();
        Assert.Equal(2, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow"));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM wf_log_workflow"));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM workflow_terminaciones_idempotencia WHERE estado='COMPLETED'"));
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData(100)]
    public async Task Scrum487_MySqlDeadlockDeContextoConservaConcurrenciaYCausaDA(int filasCompetidor)
    {
        await PrepararTablasContextoManualAsync();
        var contexto = await ConsultarContextoManualAsync();
        await using var competitor = new MySqlConnection(_radicacionConnectionString);
        await competitor.OpenAsync();
        await using var transaction = await competitor.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        // El competidor mantiene más cambios propios para que InnoDB elija como víctima
        // la terminación, y bloquea el tipo que su revalidación necesitará.
        var values = string.Join(',', Enumerable.Range(100, filasCompetidor).Select(id => $"({id},5,2,0,1,1,41)"));
        await competitor.ExecuteAsync("INSERT INTO tipo_doc_entrante VALUES " + values, transaction: transaction);
        await competitor.QueryAsync<int>("SELECT id_Tipo_Doc_Entrante FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=6 FOR UPDATE", transaction: transaction);
        var locked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var transition = ExecuteNormalTransitionAsync("scrum487-deadlock", firstLockAcquired: locked, contextoManual: contexto);
        await locked.Task.WaitAsync(TimeSpan.FromSeconds(5));
        // La terminación retiene origen Workflow y espera tipo; el competidor invierte el orden.
        await competitor.QueryAsync<long>(new CommandDefinition(
            $"SELECT id_Estado FROM `{_workflowSchema}`.estados_tarea_workflow WHERE id_Estado=@Id FOR UPDATE",
            new { Id = OriginalStateId }, transaction, commandTimeout: 10));
        await transaction.RollbackAsync();
        var exception = await Assert.ThrowsAsync<WorkflowTransitionConcurrencyException>(() => transition);
        var failure = Assert.IsType<WorkflowPersistenceFailureException>(exception.InnerException);
        Assert.Equal(WorkflowFailureCause.Concurrency, failure.FailureCause);
        Assert.Equal(WorkflowFailureOperation.UpdateRadicacion, failure.Operation);
        await using var wf = new MySqlConnection(_workflowConnectionString);
        await wf.OpenAsync();
        Assert.Equal(1, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow"));
        Assert.Equal(0, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow WHERE FECHA_FIN IS NOT NULL"));
        Assert.Equal(0, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM workflow_terminaciones_idempotencia"));
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scrum487_MySqlLecturaMinimaNoExigeTablasDeConfiguracion(bool sinVinculo)
    {
        // La fixture base solo contiene la tabla de estados DA y sus tres columnas.
        var repository = CrearRepositorioContextoManual();
        var rows = await repository.ConsultarVinculosBasicosRadicacionAsync(
            sinVinculo ? OriginalTaskId + 1 : OriginalTaskId, "DA", CancellationToken.None);
        if (sinVinculo) Assert.Empty(rows);
        else
        {
            var row = Assert.Single(rows);
            Assert.Equal(RadicacionStateId, row.IdEstadoRadicado);
            Assert.Equal(OriginalRadicacionState, row.Estado);
            Assert.Equal(0, row.IdPlantillaDelTipo);
        }
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scrum487_MySqlBloqueaVinculoFantasmaHastaCommitORollback(bool rollback)
    {
        await PrepararTablasContextoManualAsync();
        var contexto = await ConsultarContextoManualAsync();
        await using var otro = new MySqlConnection(_radicacionConnectionString);
        await otro.OpenAsync();
        var otraConexionId = await otro.ExecuteScalarAsync<int>("SELECT CONNECTION_ID()");
        Task<int>? escrituraConcurrente = null;
        async Task ComprobarRangoBloqueado(WorkflowTransitionScope scope, CancellationToken token)
        {
            Assert.Equal(IsolationLevel.Serializable, scope.Transaction.IsolationLevel);
            // La conexión competidora se dispone después de liberar la transacción.
            // No se cancela/dispone un comando bloqueado mientras el mismo callback retiene sus locks.
            escrituraConcurrente = otro.ExecuteAsync(new CommandDefinition(
                "INSERT INTO ra_rad_estados_modulo_radicacion (id_estado_radicado,id_tarea_workflow,estado) VALUES (@Id,@Tarea,0)",
                new { Id = RadicacionStateId + 1, Tarea = OriginalTaskId }, commandTimeout: 10));
            await Task.Delay(200, token);
            Assert.False(escrituraConcurrente.IsCompleted);
            Assert.Equal("Query", await scope.Connection.ExecuteScalarAsync<string>(new CommandDefinition(
                "SELECT COMMAND FROM information_schema.PROCESSLIST WHERE ID=@Id", new { Id = otraConexionId }, scope.Transaction)));
            if (rollback) throw new InvalidOperationException("scrum487-owned-rollback");
        }
        var operation = ExecuteNormalTransitionAsync("scrum487-phantom", contextoManual: contexto,
            despuesDeValidarContexto: ComprobarRangoBloqueado);
        if (rollback) await Assert.ThrowsAsync<InvalidOperationException>(() => operation);
        else Assert.True((await operation).RadicacionUpdated);
        Assert.NotNull(escrituraConcurrente);
        Assert.Equal(1, await escrituraConcurrente.WaitAsync(TimeSpan.FromSeconds(5)));
        await using var da = new MySqlConnection(_radicacionConnectionString);
        await da.OpenAsync();
        Assert.Equal(2, await da.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(rollback ? 0 : 2, await da.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=@Id", new { Id = RadicacionStateId }));
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData("tipo_doc_entrante")]
    [InlineData("permisos_plantilla")]
    public async Task Scrum487_MySqlGateExigeContextoTransaccionalSoloParaEnvioInicial(string tabla)
    {
        await PrepararTablasContextoManualAsync();
        Assert.True((await ResolveTopologyAsync(true)).RequiresManualRadicacionContext);
        await using var da = new MySqlConnection(_radicacionConnectionString);
        await da.OpenAsync();
        // tabla proviene exclusivamente de las dos constantes de InlineData.
        await da.ExecuteAsync($"ALTER TABLE `{tabla}` ENGINE=MyISAM");
        await Assert.ThrowsAsync<InvalidOperationException>(() => ResolveTopologyAsync(true));
        Assert.True((await ResolveTopologyAsync(false)).IsSingleConnectionEligible);
        Assert.Equal(0, await da.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData(false, false, 0)]
    [InlineData(false, false, 1)]
    [InlineData(false, true, 0)]
    [InlineData(false, true, 1)]
    [InlineData(true, false, 0)]
    [InlineData(true, false, 1)]
    [InlineData(true, true, 0)]
    [InlineData(true, true, 1)]
    public async Task Scrum487_MySqlInicialConfirmaYRepiteSinEfectosDuplicados(bool flujo, bool final, int marcador)
    {
        await PrepararTablasContextoManualAsync();
        await using (var wf = new MySqlConnection(_workflowConnectionString))
        {
            await wf.OpenAsync();
            await wf.ExecuteAsync("UPDATE estados_tarea_workflow SET ESTADO_ACTIVIDA_MODULO_RAD=@Marcador, ID_FLUJO_TRABAJO=@Flujo, ID_ACTIVIDAD_FLUJO_TRABAJO=@Nodo WHERE id_Estado=@Id",
                new { Marcador = marcador, Flujo = flujo ? 39 : 0, Nodo = flujo ? 177 : 0, Id = OriginalStateId });
        }
        var contexto = await ConsultarContextoManualAsync();
        var operation = final ? WorkflowTransitionOperation.Final : WorkflowTransitionOperation.Normal;
        var result = await ExecuteNormalTransitionAsync("scrum487-manual", operation: operation,
            contextoManual: contexto, flujoManual: flujo);
        Assert.True(result.RadicacionUpdated);
        Assert.Equal(operation, result.Operation);
        Assert.Equal(OriginalTaskId, result.ClosedTaskId);
        var replay = await ExecuteNormalTransitionAsync("scrum487-manual", operation: operation,
            contextoManual: contexto, flujoManual: flujo);
        Assert.Equal(result, replay);
        await using var da = new MySqlConnection(_radicacionConnectionString);
        await da.OpenAsync();
        Assert.Equal(2, await da.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
        await using var workflow = new MySqlConnection(_workflowConnectionString);
        await workflow.OpenAsync();
        Assert.Equal(2, await workflow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow"));
        Assert.Equal(1, await workflow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM wf_log_workflow"));
        Assert.Equal(1, await workflow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM workflow_terminaciones_idempotencia WHERE estado='COMPLETED'"));
        Assert.Equal(0, await workflow.ExecuteScalarAsync<int>("SELECT SUM(ESTADO_ACTIVIDA_MODULO_RAD) FROM estados_tarea_workflow"));
        Assert.Equal(1, await workflow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow WHERE FECHA_FIN IS NOT NULL"));
        Assert.Equal(1, await workflow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado<>@Origen AND FECHA_SELECCION IS NULL", new { Origen = OriginalStateId }));
        Assert.Equal(final ? 0 : flujo ? 39 : 0, await workflow.ExecuteScalarAsync<int>("SELECT ID_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE id_Estado<>@Origen", new { Origen = OriginalStateId }));
        if (final) Assert.Equal(1, await workflow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow WHERE Id_Actividad=99 AND Id_Usuario IS NULL"));
    }

    [MySqlLocalConfiguradoTheory]
    [InlineData("propietario")]
    [InlineData("permiso")]
    [InlineData("modalidad")]
    [InlineData("pendiente")]
    [InlineData("duplicado")]
    public async Task Scrum487_MySqlCambioDeContextoRevierteOrigenSucesorEIdempotencia(string cambio)
    {
        await PrepararTablasContextoManualAsync();
        var contexto = await ConsultarContextoManualAsync();
        await using (var da = new MySqlConnection(_radicacionConnectionString))
        {
            await da.OpenAsync();
            var sql = cambio switch
            {
                "propietario" => "UPDATE ra_rad_estados_modulo_radicacion SET id_usuario_radicado=28",
                "permiso" => "UPDATE permisos_plantilla SET Permiso_Radicado=0",
                "modalidad" => "UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=3",
                "pendiente" => "UPDATE ra_rad_estados_modulo_radicacion SET estado=1",
                _ => "INSERT INTO ra_rad_estados_modulo_radicacion (id_estado_radicado,id_tarea_workflow,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla,tipo_doc_entrante_id_Tipo_Doc_Entrante) SELECT id_estado_radicado+1,id_tarea_workflow,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion"
            };
            await da.ExecuteAsync(sql);
        }
        var exception = await Assert.ThrowsAsync<WorkflowTransitionConcurrencyException>(() =>
            ExecuteNormalTransitionAsync("scrum487-context-change", contextoManual: contexto));
        var failure = Assert.IsType<WorkflowPersistenceFailureException>(exception.InnerException);
        Assert.Equal(WorkflowFailureCause.RadicacionContextChanged, failure.FailureCause);
        await using var wf = new MySqlConnection(_workflowConnectionString);
        await wf.OpenAsync();
        Assert.Equal(1, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow"));
        Assert.Equal(0, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM estados_tarea_workflow WHERE FECHA_FIN IS NOT NULL"));
        Assert.Equal(0, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM wf_log_workflow"));
        Assert.Equal(0, await wf.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM workflow_terminaciones_idempotencia"));
        Assert.Equal(1, await wf.ExecuteScalarAsync<int>("SELECT ESTADO_ACTIVIDA_MODULO_RAD FROM estados_tarea_workflow"));
    }

    private WorkflowRadicacionManualContextRepository CrearRepositorioContextoManual() =>
        new(new DapperCrudEngine(new ConexionDualContextoManual(_workflowConnectionString, _radicacionConnectionString)),
            new MySqlWorkflowDatabaseDialect());

    private async Task<ContextoConfiableEnvioInicialRadicacion> ConsultarContextoManualAsync()
    {
        var repo = CrearRepositorioContextoManual();
        var vinculo = Assert.Single(await repo.ConsultarVinculosRadicacionAsync(OriginalTaskId, 61, "DA", CancellationToken.None));
        Assert.Equal(27, vinculo.IdRadicadorDelActor);
        Assert.Equal(61, vinculo.IdGestionDelRadicador);
        Assert.Equal(1, vinculo.PermisoRadicar);
        Assert.Equal(new[] { OriginalStateId }, await repo.ConsultarPrimerosEstadosWorkflowAsync(OriginalTaskId, "WF", CancellationToken.None));
        return new() { Vinculo = vinculo, IdEstadoWorkflowInicial = OriginalStateId, IdUsuarioGestion = 61 };
    }

    private Task PrepararTablasContextoManualAsync() => ExecuteBatchesAsync(_radicacionConnectionString, """
        ALTER TABLE ra_rad_estados_modulo_radicacion
          ADD id_usuario_radicado INT NOT NULL DEFAULT 27,
          ADD system_plantilla_radicado_id_Plantilla INT NOT NULL DEFAULT 5,
          ADD tipo_doc_entrante_id_Tipo_Doc_Entrante INT NOT NULL DEFAULT 6;
        UPDATE ra_rad_estados_modulo_radicacion SET estado=0;
        CREATE TABLE tipo_doc_entrante (id_Tipo_Doc_Entrante INT PRIMARY KEY,system_plantilla_radicado_id_plantilla INT,util_tipo_modulo_envio INT,requiere_respuesta INT,estado_tipo_documento INT,tipo_tramite INT,id_ruta INT) ENGINE=InnoDB;
        INSERT INTO tipo_doc_entrante VALUES (6,5,2,0,1,1,41);
        CREATE TABLE system_plantilla_radicado (id_plantilla INT PRIMARY KEY) ENGINE=InnoDB;
        INSERT INTO system_plantilla_radicado VALUES (5);
        CREATE TABLE remit_dest_interno (id_Remit_Dest_Int INT PRIMARY KEY,Relacion_Id_Usuario_Radicacion INT) ENGINE=InnoDB;
        INSERT INTO remit_dest_interno VALUES (61,27);
        CREATE TABLE usuario_radicador (id_usuario INT PRIMARY KEY,Relacion_Gestion INT) ENGINE=InnoDB;
        INSERT INTO usuario_radicador VALUES (27,61);
        CREATE TABLE permisos_plantilla (Usuario_Radicador_id_usuario INT,System_Plantilla_Radicado_id_Plantilla INT,Permiso_Radicado INT,PRIMARY KEY(Usuario_Radicador_id_usuario,System_Plantilla_Radicado_id_Plantilla)) ENGINE=InnoDB;
        INSERT INTO permisos_plantilla VALUES (27,5,1);
        """);

    private sealed class ConexionDualContextoManual(string workflow, string radicacion) : IDbConnectionFactory
    {
        public IDbConnection GetOpenConnection(string? dbAlias = null)
        { var connection = new MySqlConnection(dbAlias == "DA" ? radicacion : workflow); connection.Open(); return connection; }
        public async Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null)
        { var connection = new MySqlConnection(dbAlias == "DA" ? radicacion : workflow); await connection.OpenAsync(); return connection; }
        public string ProviderBsd() => "mysql";
        public IEnumerable<string> GetAvailableAliases() => ["WF", "DA"];
    }
}
