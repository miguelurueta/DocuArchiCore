using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Models.Models.Workflow.Flujo;
using MiApp.Models.Models.Workflow.Grupo;
using MiApp.Models.Models.Workflow.Usuario;
using MiApp.Repository.ErrorController;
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

    [Theory]
    [InlineData(2,0,170,1,true)]
    [InlineData(2,1,170,1,true)]
    [InlineData(1,1,170,0,true)]
    [InlineData(2,0,0,1,false)]
    public async Task CrearDesdePendienteDistingueNodoMarcadorRespuestaYRecuperacion(
        int modulo,int respuesta,int nodo,int marcador,bool esperado)
    {
        var users=new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        users.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(141,"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=true,data=new(){Relacion_Workflow=137,
                Nombre_Remitente="Actor de prueba",Cargo_Remite="",Login_Usuario="prueba",Pasw_Usuario="",Correo_Electronico="",Telefono_Usuario="",Firma_Usuario=[],
                Pasw_Encript="",Relacion_Workflow_Login="",Relacion_Da_Login="",Relacion_Login_Radicacion="",Identificacion="",Direccion="",Relacion_Workflow_Login_Extend=""}});
        var cuenta=new Mock<IUsuarioWorkflowR>(MockBehavior.Strict);
        cuenta.Setup(x=>x.SolicitaEstructuraIdUsuarioWorkflowId(137,"WF",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<UsuarioWorkflow>{Success=true,Data=new(){idU_suario=137,Grupos_Workflow_Id_Grupo=44}});
        var grupo=new Mock<IGruposWorkflowR>(MockBehavior.Strict);
        grupo.Setup(x=>x.SolicitaIdActividadRelacionadaGrupo(44,"WF",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponse<GruposWorkflow>{Success=true,Data=new(){id_Actividad=91,Nombre_Grupo="Grupo de prueba"}});
        var inicio=new Mock<ISolicitaDatosActividadInicioFlujoRepository>(MockBehavior.Strict);
        inicio.Setup(x=>x.SolicitaDatosActividadInicioFlujoAsync(22,"WF",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SolicitaDatosActividadInicioFlujo>{success=true,data=new(){IdRegistroActividadFlujoTrabajo=nodo,IdActividadFlujoTrabajo=91,IdUsuarioWorkflowFlujoTrabajo=0}});
        var rutas=new Mock<ISolicitaEstructuraRutaWorkflowService>(MockBehavior.Strict);
        rutas.Setup(x=>x.SolicitaEstructuraRutaWorkflowAsync("WF",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<List<SolicitaEstructuraRutaWorkflowDto>>{success=true,data=[new(){id_Ruta=9,Nombre_Ruta="RUTA"}]});
        var altas=new Mock<IRegistroRadicadoTareaWorkflowRepository>(MockBehavior.Strict);
        altas.Setup(x=>x.RegistrarTareaWorkflowAsync(9,"RUTA",14,null,91,137,22,nodo,0,marcador,respuesta,0,
            It.IsAny<IReadOnlyCollection<MiApp.DTOs.DTOs.Radicacion.Tramite.RelacionCamposRutaWorklflowDto>>(),It.IsAny<DateTime>(),"WF",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RegistroTareaWorkflowResultDto>{success=true,data=new(){idTareaWorkflow=1200}});
        var servicio=new TomarRadicadoPendienteWorkflowProvisioner(users.Object,rutas.Object,inicio.Object,cuenta.Object,grupo.Object,altas.Object);
        var resultado=await servicio.ObtieneOTomaTareaWorkflow(new(){IdFlujoTrabajo=22,IdRutaWorkflow=9,CodigoGabineteWorkflow=14,UtilTipoModuloEnvio=modulo,ActivoModuloRespuesta=respuesta},141,"DA","WF",null,"req-nodo");
        Assert.Equal(esperado,resultado.success);
        if(esperado){Assert.Equal(1200,resultado.data);altas.VerifyAll();}
        else {Assert.Empty(altas.Invocations);Assert.Empty(rutas.Invocations);}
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
