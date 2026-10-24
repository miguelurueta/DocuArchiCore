using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Radicacion.Tramite.Errors;
using MiApp.Repository.DataAccess;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class TomarRadicadoPendienteServiceTests
{
    [Theory]
    [InlineData(0)] [InlineData(123)]
    public async Task Module3PreservesTaskAndNeverCallsWorkflow(long persisted)
    {
        var service = BuildService(out _, out _, out var repo, out var workflow, idTareaWorkflow: persisted, module: 3);
        repo.Setup(x => x.TomaPendiente(99,100,55,null,"DA"))
            .ReturnsAsync(new AppResponses<int>{success=true,data=1,errors=[]});
        var response=await service.TomaPendiente(99,10,"DA",null,new(){IdTareaWorkflow=999},"module3");
        Assert.True(response.success);Assert.Null(response.data.IdTareaWorkflow);
        Assert.False(response.data.MetadataOperativa.WorkflowFueCreado);
        workflow.VerifyNoOtherCalls();repo.Verify(x=>x.TomaPendiente(99,100,55,null,"DA"),Times.Once);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(-1)] [InlineData(4)]
    public async Task UnsupportedModuleHasDescriptionAndNoEffects(int module)
    {
        var service=BuildService(out _,out _,out var repo,out var workflow,module:module);
        var response=await service.TomaPendiente(99,10,"DA",null,null,"unsupported");
        Assert.False(response.success);
        var error=Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Equal(TomarRadicadoPendienteErrors.Prefix+"MODULE_TYPE_UNSUPPORTED",error.Code);
        Assert.False(string.IsNullOrWhiteSpace(error.UserMessage));Assert.NotEmpty(response.meta!.Metadata!);
        workflow.VerifyNoOtherCalls();
        repo.Verify(x=>x.TomaPendiente(It.IsAny<long>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<long?>(),It.IsAny<string>()),Times.Never);
    }

    [Fact]
    public async Task PersistedTaskWinsOverHintWithoutWorkflowAlias()
    {
        var service=BuildService(out _,out _,out var repo,out var workflow);
        repo.Setup(x=>x.TomaPendiente(99,100,55,123,"DA")).ReturnsAsync(new AppResponses<int>{success=true,data=1});
        var result=await service.TomaPendiente(99,10,"DA",null,new(){IdTareaWorkflow=999},"hint");
        Assert.True(result.success);Assert.Equal(123,result.data.IdTareaWorkflow);
        Assert.False(result.data.MetadataOperativa.WorkflowFueCreado);workflow.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MoreThanOneUpdatedRowIsIntegrityFailure()
    {
        var service=BuildService(out _,out _,out var repo,out _);
        repo.Setup(x=>x.TomaPendiente(99,100,55,123,"DA")).ReturnsAsync(new AppResponses<int>{success=true,data=2});
        var result=await service.TomaPendiente(99,10,"DA",null,null,"integrity");
        Assert.False(result.success);Assert.Contains("REPOSITORY_ERROR",result.message);
    }
}

public sealed class TomarRadicadoPendienteDiagnosticTests
{
    [Fact]
    public void EveryPublicErrorHasControlledDescriptionAndRejectsDelegatedSecrets()
    {
        const string secret="SELECT password FROM private; Bearer token C:\\private person@example.invalid";
        foreach(var code in TomarRadicadoPendienteErrors.Catalog.Keys)
        {
            var response=TomarRadicadoPendienteErrors.Failure<object>(code,"correlation",delegated:[new AppError{Code=code,Message=secret,UserMessage=secret,Field=secret}]);
            var serialized=System.Text.Json.JsonSerializer.Serialize(response);
            Assert.DoesNotContain("private",serialized);Assert.DoesNotContain("password",serialized);
            var error=Assert.IsType<AppError>(Assert.Single(response.errors!));
            Assert.Equal(code,error.Code);Assert.False(string.IsNullOrWhiteSpace(error.UserMessage));
            Assert.NotEqual(error.Code,error.UserMessage);Assert.Equal("correlation",response.meta!.RequestId);
            Assert.False(string.IsNullOrWhiteSpace(response.meta.Metadata!["TechnicalDetail"]?.ToString()));
        }
    }

    [Fact]
    public void PrimaryAndSecondaryDescriptionsSurviveWithoutLeakingRawCause()
    {
        var context=new DatabaseOperationDiagnostics();var primary=new TimeoutException("private-sentinel");
        context.Capture("register-wf-task:Q03",primary);
        context.CaptureSecondary("rollback-wf-task",new Exception("password-sentinel"));
        context.CaptureSecondary("dispose-wf-connection",new Exception("connection-sentinel"));
        Assert.Same(primary,context.Cause);
        var response=TomarRadicadoPendienteErrors.Failure<object>(TomarRadicadoPendienteErrors.Prefix+"WORKFLOW_ERROR","req",diagnostic:context);
        Assert.EndsWith("DB_TIMEOUT",response.meta!.Metadata!["TechnicalCode"]!.ToString());
        var json=System.Text.Json.JsonSerializer.Serialize(response);
        Assert.Contains("DB_ROLLBACK_FAILED",json);Assert.Contains("DB_CONNECTION_DISPOSE_FAILED",json);
        Assert.DoesNotContain("sentinel",json);
    }

    [Fact]
    public async Task Module3UpdateOmitsTaskFromValuesAndAllRules()
    {
        var engine=new Mock<IDapperCrudEngine>();QueryOptions? captured=null;
        engine.Setup(x=>x.UpdateDynamicWithValidationAsync(It.IsAny<QueryOptions>(),"TomaPendiente"))
            .Callback<QueryOptions,string>((q,_)=>captured=q).ReturnsAsync(new QueryResult<bool>{Success=true,TotalRecords=1});
        var result=await new TomarRadicadoPendienteRepository(engine.Object).TomaPendiente(99,100,55,null,"DA");
        Assert.True(result.success);Assert.NotNull(captured);
        Assert.False(captured.UpdateValues.ContainsKey("id_tarea_workflow"));
        Assert.False(captured.ReglasValidacionCampo.ContainsKey("id_tarea_workflow"));
        Assert.DoesNotContain(captured.CampoParameterRegla,x=>x.Nombre=="id_tarea_workflow");Assert.Equal(4,captured.Filters.Count);
    }

    [Theory] [InlineData(0)] [InlineData(-1)]
    public async Task ExplicitInvalidTaskDoesNotWrite(long task)
    {
        var engine=new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var result=await new TomarRadicadoPendienteRepository(engine.Object).TomaPendiente(99,100,55,task,"DA");
        Assert.False(result.success);engine.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task FailedQueryWithoutThrowRetainsCauseAndDoesNotBecomeNotFound()
    {
        var cause=new TimeoutException("private-query-sentinel");
        var failed=new QueryResult<TomarRadicadoPendienteRegistroRow>{Success=false,Message="raw-provider-sentinel"};
        typeof(QueryResult<TomarRadicadoPendienteRegistroRow>).GetProperty("Cause",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(failed,cause);
        var engine=new Mock<IDapperCrudEngine>();engine.Setup(x=>x.GetAllAsync<TomarRadicadoPendienteRegistroRow>(It.IsAny<QueryOptions>())).ReturnsAsync(failed);
        var ex=await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(()=>new TomarRadicadoPendienteRepository(engine.Object).SolicitaRegistro(99,"DA"));
        Assert.Same(cause,ex.InnerException);Assert.Equal("read-pending-record",ex.Diagnostic.Operation);
    }
}
