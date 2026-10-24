using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.Workflow.Flujo;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Usuario;
using MiApp.Services.Service.Workflow.RutaTrabajo;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TomarRadicadoPendienteWorkflowProvisionerTests
{
    private static TomarRadicadoPendienteWorkflowProvisioner Create(Mock<IRemitDestInternoR> users) => new(users.Object,
        new Mock<ISolicitaEstructuraRutaWorkflowService>(MockBehavior.Strict).Object,
        new Mock<ISolicitaDatosActividadInicioFlujoRepository>(MockBehavior.Strict).Object,
        new Mock<IUsuarioWorkflowR>(MockBehavior.Strict).Object,
        new Mock<IGruposWorkflowR>(MockBehavior.Strict).Object,
        new Mock<IRegistroRadicadoTareaWorkflowRepository>(MockBehavior.Strict).Object);

    [Fact]
    public async Task PersistedTaskWinsOverClientHintAndNeedsNoWorkflowAlias()
    {
        var users=new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        var result=await Create(users).ObtieneOTomaTareaWorkflow(new(){IdTareaWorkflow=123},10,"DA",null,new(){IdTareaWorkflow=999},"req");
        Assert.True(result.success);Assert.Equal(123,result.data);users.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task HintCannotAvoidRequiredWorkflowConfiguration()
    {
        var users=new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        var result=await Create(users).ObtieneOTomaTareaWorkflow(new(){IdTareaWorkflow=0},10,"DA",null,new(){IdTareaWorkflow=999},"req");
        Assert.False(result.success);Assert.Contains("WORKFLOW_ALIAS_REQUIRED",result.message);users.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task HintCannotSkipServerUserResolutionOrExposeDelegatedDescription()
    {
        var users=new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        users.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(10,"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=false,message="private-user-sentinel"});
        var result=await Create(users).ObtieneOTomaTareaWorkflow(new(),10,"DA","WF",new(){IdTareaWorkflow=999},"req");
        Assert.False(result.success);Assert.Contains("WORKFLOW_USER",result.message);
        Assert.DoesNotContain("private-user-sentinel",System.Text.Json.JsonSerializer.Serialize(result));
        users.Verify(x=>x.SolicitaEstructuraIdUsuarioGestion(10,"DA",It.IsAny<DatabaseOperationDiagnostics>()),Times.Once);
    }

    [Fact]
    public async Task AvailableProviderCauseSurvivesFailedResponseWithoutThrow()
    {
        var cause=new TimeoutException("password=private-sentinel");
        var users=new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        users.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(10,"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<int,string,DatabaseOperationDiagnostics>((_,_,d)=>d.Capture("read-da-user",cause))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=false,message="private-sentinel"});
        var result=await Create(users).ObtieneOTomaTareaWorkflow(new(),10,"DA","WF",null,"req");
        Assert.False(result.success);Assert.Equal("req",result.meta!.RequestId);
        Assert.EndsWith("DB_TIMEOUT",result.meta.Metadata!["TechnicalCode"]!.ToString());
        Assert.Equal("read-da-user",result.meta.Metadata["Operation"]);
        Assert.DoesNotContain("private-sentinel",System.Text.Json.JsonSerializer.Serialize(result));
    }
}
