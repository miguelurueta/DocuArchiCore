using Dapper;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RegistroRadicadoTareaWorkflowRepositoryIntegrationTests
{
    [DockerRequiredFact]
    public async Task RealMysqlCommitsAllThreeTablesAndRollsBackPartialRegistration()
    {
        await using var container=new MySqlBuilder().WithImage("mysql:5.7").WithDatabase("scrum416_registration")
            .WithUsername("root").WithPassword("isolated-test-only").WithLabel("scrum","416").Build();
        await container.StartAsync();
        await using var db=new MySqlConnection(container.GetConnectionString());await db.OpenAsync();
        await db.ExecuteAsync(TomarRadicadoPendienteMySqlTests.Schema);
        var factory=new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(container.GetConnectionString());
        var repository=new RegistroRadicadoTareaWorkflowRepository(factory);
        var successful=new DatabaseOperationDiagnostics();
        var created=await repository.RegistrarTareaWorkflowAsync(9,"TEST",1,null,15,20,30,40,50,0,0,0,[],DateTime.UtcNow,"WF",successful);
        Assert.True(created.success);Assert.False(successful.Failed);Assert.True(successful.CommitConfirmed);
        Assert.True(created.data.idTareaWorkflow>0);
        foreach(var table in new[]{"INICIO_TAREAS_WORKFLOW","DAT_ADIC_TARTEST","ESTADOS_TAREA_WORKFLOW"})
            Assert.Equal(1,await db.ExecuteScalarAsync<long>($"SELECT COUNT(*) FROM {table}"));
        await db.ExecuteAsync("ALTER TABLE ESTADOS_TAREA_WORKFLOW CHANGE Id_Actividad fixture_hidden_activity INT");
        var failed=new DatabaseOperationDiagnostics();
        var rejected=await repository.RegistrarTareaWorkflowAsync(9,"TEST",1,null,15,20,30,40,50,0,0,0,[],DateTime.UtcNow,"WF",failed);
        Assert.False(rejected.success);Assert.True(failed.Failed);Assert.False(failed.CommitConfirmed);
        Assert.Equal("register-wf-task:Q04",failed.Operation);Assert.IsType<MySqlException>(failed.Cause);
        Assert.Empty(failed.Secondary);
        foreach(var table in new[]{"INICIO_TAREAS_WORKFLOW","DAT_ADIC_TARTEST","ESTADOS_TAREA_WORKFLOW"})
            Assert.Equal(1,await db.ExecuteScalarAsync<long>($"SELECT COUNT(*) FROM {table}"));
    }
}
