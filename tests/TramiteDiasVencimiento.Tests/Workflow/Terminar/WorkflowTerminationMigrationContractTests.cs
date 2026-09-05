using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationMigrationContractTests
{
    private static readonly string[] RequiredColumns =
    [
        "id_terminacion_idempotencia", "inicio_tareas_workflow_id_tarea",
        "id_usuario_workflow", "operacion", "client_request_id", "payload_hash",
        "estado", "id_estado_cerrado", "id_tarea_sucesora", "id_log_workflow",
        "radicacion_actualizada", "codigo_resultado", "resultado_canonico",
        "fecha_creacion", "fecha_actualizacion", "fecha_expiracion"
    ];

    [Fact]
    public void MySqlMigrationIsRepeatableTransactionalAndContainsD05Contract()
    {
        var sql = ReadMigration("mysql-5.1-workflow-termination.sql");

        Assert.Contains("CREATE TABLE IF NOT EXISTS workflow_terminaciones_idempotencia", sql);
        Assert.Contains("ENGINE=InnoDB", sql);
        Assert.Contains("UNIQUE KEY UX_wf_terminacion_idempotencia_intencion", sql);
        AssertRequiredColumns(sql);
    }

    [Fact]
    public void SqlServerMigrationIsRepeatableAndContainsD05ContractInWorkflowSchema()
    {
        var sql = ReadMigration("sqlserver-2022-workflow-termination.sql");

        Assert.Contains("OBJECT_ID(N'wf.workflow_terminaciones_idempotencia'", sql);
        Assert.Contains("[wf].[workflow_terminaciones_idempotencia]", sql);
        Assert.Contains("IF NOT EXISTS", sql);
        Assert.Contains("CREATE UNIQUE INDEX UX_wf_terminacion_idempotencia_intencion", sql);
        Assert.DoesNotContain("CREATE SCHEMA [da]", sql, StringComparison.OrdinalIgnoreCase);
        AssertRequiredColumns(sql);
    }

    private static void AssertRequiredColumns(string sql)
    {
        foreach (var column in RequiredColumns) Assert.Contains(column, sql);
        Assert.Contains(
            "inicio_tareas_workflow_id_tarea, id_usuario_workflow, operacion, client_request_id",
            sql);
    }

    private static string ReadMigration(string name)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "openspec")))
            directory = directory.Parent;
        Assert.NotNull(directory);
        return File.ReadAllText(Path.Combine(directory!.FullName, "Docs", "Workflow", "Terminar", "Core",
            "SCRUM-377-motor-transaccion-atomica-terminar-tarea", "Database", name));
    }
}
