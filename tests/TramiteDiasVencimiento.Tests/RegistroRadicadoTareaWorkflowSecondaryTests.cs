using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Services.Service.Radicacion.Tramite.Errors;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistroRadicadoTareaWorkflowRepositoryTests
{
    [Fact]
    public async Task DiagnosticModePreservesPrimaryAndAttemptsRollbackAndBothCloses()
    {
        var factory=new FakeDbConnectionFactory{FailOnStep="Q03",FailRollback=true,FailTransactionDispose=true,FailConnectionDispose=true};
        var context=new DatabaseOperationDiagnostics();
        var result=await new RegistroRadicadoTareaWorkflowRepository(factory).RegistrarTareaWorkflowAsync(
            9,"RUTA_TEST",101,null,15,20,30,40,50,1,2,3,BuildRelaciones(),DateTime.UtcNow,"DA",context);
        Assert.False(result.success);Assert.Equal("register-wf-task:Q03",context.Operation);
        Assert.NotNull(context.Cause);Assert.Equal(3,context.Secondary.Count);
        Assert.True(factory.LastConnection!.DisposeAttempted);
        Assert.True(factory.LastConnection.LastTransaction!.DisposeAttempted);
        Assert.True(factory.LastConnection.LastTransaction.RolledBack);
        var json=System.Text.Json.JsonSerializer.Serialize(TomarRadicadoPendienteErrors.Failure<object>(
            TomarRadicadoPendienteErrors.Prefix+"WORKFLOW_ERROR","correlation",diagnostic:context));
        Assert.Contains("DB_ROLLBACK_FAILED",json);Assert.Contains("DB_TRANSACTION_DISPOSE_FAILED",json);
        Assert.Contains("DB_CONNECTION_DISPOSE_FAILED",json);Assert.DoesNotContain("private-",json);
    }

    [Fact]
    public async Task CleanupFailureAfterCommitPreservesConfirmedPersistence()
    {
        var factory=new FakeDbConnectionFactory{FailTransactionDispose=true,FailConnectionDispose=true};
        var context=new DatabaseOperationDiagnostics();
        var result=await new RegistroRadicadoTareaWorkflowRepository(factory).RegistrarTareaWorkflowAsync(
            9,"RUTA_TEST",101,null,15,20,30,40,50,1,2,3,BuildRelaciones(),DateTime.UtcNow,"DA",context);
        Assert.True(result.success);Assert.True(context.Failed);Assert.True(context.CommitConfirmed);
        Assert.True(factory.LastConnection!.LastTransaction!.Committed);Assert.False(factory.LastConnection.LastTransaction.RolledBack);
        Assert.True(factory.LastConnection.DisposeAttempted);Assert.Single(context.Secondary);
        Assert.Throws<DatabaseOperationDiagnosticException>(context.ThrowIfFailed);
        var response=TomarRadicadoPendienteErrors.Failure<object>(TomarRadicadoPendienteErrors.Prefix+"WORKFLOW_ERROR","req",diagnostic:context);
        Assert.Equal(true,response.meta!.Metadata!["CommitConfirmed"]);
        Assert.EndsWith("DB_TRANSACTION_DISPOSE_FAILED",response.meta.Metadata["TechnicalCode"]!.ToString());
    }
}
