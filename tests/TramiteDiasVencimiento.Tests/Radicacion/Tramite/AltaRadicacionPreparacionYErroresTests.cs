using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Services.Service.DateHelper;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [Theory]
    [InlineData(false,false)]
    [InlineData(false,true)]
    [InlineData(true,false)]
    [InlineData(true,true)]
    public async Task AltaHttpProductionConservaCausaWorkflowYVinculoSinExponerProveedor(bool vinculo,bool conCausa)
    {
        var fx=PrepararFixtureWorkflow();
        if(vinculo)
        {
            var repo=new Mock<IRaRadEstadosModuloRadicacionR>();var capacidad=repo.As<IConfirmacionVinculoRadicacionConDiagnostico>();
            capacidad.Setup(r=>r.ConfirmarVinculoWorkflowRadicacionAsync("DA",444,"RAD-TEST-1",0,1,It.IsAny<long>(),It.IsAny<DatabaseOperationDiagnostics>()))
                .Callback(new InvocationAction(i=>((DatabaseOperationDiagnostics)i.Arguments[6]).Capture("bind-radicacion-workflow",conCausa?new TimeoutException("wf-private-sentinel"):null)))
                .ReturnsAsync(new AppResponses<bool>{success=false,message="wf-private-sentinel"});
            fx.ConfirmacionVinculoConDiagnostico=repo.Object;
        }
        else
        {
            fx.RegistroTareaWorkflowRepository.Setup(r=>r.RegistrarTareaWorkflowAsync(It.IsAny<int>(),It.IsAny<string>(),It.IsAny<int>(),It.IsAny<int?>(),It.IsAny<int>(),It.IsAny<int>(),
                It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<IReadOnlyCollection<RelacionCamposRutaWorklflowDto>>(),It.IsAny<DateTime>(),It.IsAny<string>(),It.IsAny<DatabaseOperationDiagnostics>()))
                .Callback(new InvocationAction(i=>{if(conCausa)((DatabaseOperationDiagnostics)i.Arguments[15]).Capture("register-wf-task:Q03",new TimeoutException("wf-private-sentinel"));}))
                .ReturnsAsync(new AppResponses<RegistroTareaWorkflowResultDto>{success=false,message="wf-private-sentinel"});
        }
        var (app,client,logs)=await IniciarHostPropietario(fx);await using var lifetime=app;using var http=client;
        var respuesta=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",BuildRequest());
        Assert.Equal(HttpStatusCode.BadRequest,respuesta.StatusCode);
        var json=await respuesta.Content.ReadAsStringAsync();using var documento=JsonDocument.Parse(json);var raiz=documento.RootElement;
        Assert.Equal(vinculo?"RADICACION_VINCULO_WORKFLOW_FALLIDO":"RADICACION_REGISTRO_WORKFLOW_FALLIDO",raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        var metadata=raiz.GetProperty("meta").GetProperty("Metadata");Assert.True(metadata.GetProperty("AltaRadicacionConfirmada").GetBoolean());
        Assert.Equal(vinculo?"confirmar-vinculo-radicacion":"registrar-tarea-workflow",metadata.GetProperty("Operation").GetString());
        Assert.Equal(raiz.GetProperty("meta").GetProperty("RequestId").GetString(),Assert.Single(logs.Entries).Fields["RequestId"]);
        Assert.DoesNotContain("private-sentinel",json);
    }

    [Fact]
    public async Task AltaHttpProductionRechazaActivoSinCrearTareaYConservaCorrelacion()
    {
        var fx=PrepararFixtureWorkflow();
        fx.RegistrarRepo.Setup(r=>r.RegistrarRadicacionEntranteAsync(It.IsAny<RegistrarRadicacionEntranteRequestDto>(),55,10,"DA",It.IsAny<string>(),1,"RADICACION",
            It.IsAny<SystemPlantillaRadicado>(),It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>(),It.IsAny<ParametrosRadicadosDto>(),It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<RegistrarRadicacionEntranteResponseDto>{success=false,message="Existe un radicado activo.",
                errors=[new AppError{Code="RADICACION_REGISTRO_ACTIVE_EXISTS",UserMessage="Existe un radicado activo.",Message="Existe un radicado activo."}],
                meta=new AppMeta{Status="ERROR",Metadata=new(){["Stage"]="validation",["Operation"]="validar-activo-radicacion",["TechnicalCode"]="RADICACION_ACTIVO_EXISTENTE",["TechnicalDetail"]="Existe un activo del mismo contexto."}}});
        var (app,client,logs)=await IniciarHostPropietario(fx);await using var lifetime=app;using var http=client;
        var respuesta=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",BuildRequest());
        Assert.Equal(HttpStatusCode.BadRequest,respuesta.StatusCode);
        var json=await respuesta.Content.ReadAsStringAsync();using var documento=JsonDocument.Parse(json);var raiz=documento.RootElement;
        Assert.Equal("RADICACION_REGISTRO_ACTIVE_EXISTS",raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(raiz.GetProperty("meta").GetProperty("RequestId").GetString(),Assert.Single(logs.Entries).Fields["RequestId"]);
        Assert.Empty(fx.RegistroTareaWorkflowRepository.Invocations);
    }

    [Fact]
    public async Task DatosGeneradosDeWorkflowUsanConsecutivoBackendYUnInstanteOperativo()
    {
        var fx=PrepararFixtureWorkflow();
        var fecha=new DateTime(2026,11,1,23,59,59,DateTimeKind.Local);
        var reloj=new Mock<IDateHelper>();
        reloj.Setup(r=>r.FormateaFechaAsync()).ReturnsAsync(new FechaResultado{Estado="YES",FechaDateTIME=fecha});
        fx.RelojOperativo=reloj.Object;
        fx.ValidaPreRegistroWorkflowService.Setup(r=>r.ValidaPreRegistroWorkflowAsync(It.IsAny<RegistrarRadicacionEntranteRequestDto>(),"DA",It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<ValidaPreRegistroWorkflowResultDto>{success=true,data=new(){NombreRuta="RUTA-1",RutaWorkflow=BuildRutaWorkflow(),Relaciones=
            [new(){NombreCampoPlantilla="Consecutivo_Rad",NombreCampoRuta="RADICADO",DatoCampoPlantilla="HINT NO AUTORITATIVO"},
             new(){NombreCampoPlantilla="Fecha_Radicado",NombreCampoRuta="FECHARADICADO",DatoCampoPlantilla="1999-01-01"}]}});
        var servicio=CrearServicioConContexto(fx);
        var respuesta=await servicio.RegistrarRadicacionEntranteAsync(BuildRequest(),10,"DA","127.0.0.1",1);
        Assert.True(respuesta.success);
        var tarea=Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations);
        var relaciones=Assert.IsAssignableFrom<IReadOnlyCollection<RelacionCamposRutaWorklflowDto>>(tarea.Arguments[12]);
        Assert.Equal("RAD-TEST-1",relaciones.Single(r=>r.NombreCampoRuta=="RADICADO").DatoCampoPlantilla);
        Assert.Equal("2026-11-01 23:59:59",relaciones.Single(r=>r.NombreCampoRuta=="FECHARADICADO").DatoCampoPlantilla);
        Assert.Equal(fecha,tarea.Arguments[13]);
        var parametros=Assert.IsType<ParametrosRadicadosDto>(Assert.Single(fx.RegistrarRepo.Invocations).Arguments[9]);
        Assert.Equal(fecha,parametros.TipoDocEntrante.ExtraParametros["FechaOperativaRadicacion"]);
        reloj.Verify(r=>r.FormateaFechaAsync(),Times.Once);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("desconocida")]
    [InlineData("resultado-fallido")]
    [InlineData("rollback")]
    [InlineData("commit-indeterminado")]
    public async Task AltaHttpProductionConservaDiagnosticoDePersistenciaYSanitiza(string caso)
    {
        var fx=PrepararFixtureWorkflow();
        var repo=new Mock<IRegistrarRadicacionEntranteConDiagnostico>(MockBehavior.Strict);
        repo.Setup(r=>r.RegistrarRadicacionEntranteConDiagnosticoAsync(It.IsAny<RegistrarRadicacionEntranteRequestDto>(),55,10,"DA",It.IsAny<string>(),1,"RADICACION",
            It.IsAny<SystemPlantillaRadicado>(),It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>(),It.IsAny<ParametrosRadicadosDto>(),It.IsAny<TipoDocEntrante>(),It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback(new InvocationAction(i=>
            {
                var d=(DatabaseOperationDiagnostics)i.Arguments[11];
                Exception? causa=caso=="resultado-fallido"?null:caso=="desconocida"?new InvalidOperationException("raw-provider-private-sentinel"):new TimeoutException("SQL password=private-sentinel token=private-sentinel");
                d.Capture("Q04",causa);
                if(caso=="rollback")d.CaptureSecondary("rollback-radicacion",new InvalidOperationException("secondary-private-sentinel"));
                if(caso=="commit-indeterminado")d.AttemptCommit();
            })).ReturnsAsync(new AppResponses<RegistrarRadicacionEntranteResponseDto>{success=false,message="raw-result-private-sentinel"});
        fx.RepositorioConDiagnostico=repo.Object;
        var (app,client,logs)=await IniciarHostPropietario(fx);
        await using var lifetime=app;using var http=client;
        var respuesta=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",BuildRequest());
        Assert.Equal(HttpStatusCode.BadRequest,respuesta.StatusCode);
        var json=await respuesta.Content.ReadAsStringAsync();using var documento=JsonDocument.Parse(json);var raiz=documento.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean());
        Assert.Equal("RAD_TXN_Q04",raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(raiz.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        var meta=raiz.GetProperty("meta");var metadata=meta.GetProperty("Metadata");
        Assert.Equal("transaction",metadata.GetProperty("Stage").GetString());
        Assert.Equal("registrar-radicacion-Q04",metadata.GetProperty("Operation").GetString());
        var evento=Assert.Single(logs.Entries);
        Assert.Equal(meta.GetProperty("RequestId").GetString(),evento.Fields["RequestId"]);
        Assert.Null(evento.Exception);
        Assert.DoesNotContain("private-sentinel",json);Assert.DoesNotContain("private-sentinel",evento.Message);
        Assert.DoesNotContain("password=",json);Assert.DoesNotContain("SQL ",json);
        if(caso=="rollback")Assert.Equal(1,metadata.GetProperty("SecondaryErrors").GetArrayLength());
        if(caso=="commit-indeterminado")Assert.Equal("RADICACION_COMMIT_OUTCOME_UNKNOWN",metadata.GetProperty("TechnicalCode").GetString());
        if(caso is "desconocida" or "resultado-fallido")Assert.Contains("causa",metadata.GetProperty("TechnicalDetail").GetString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AltaHttpProductionRechazaFechaNoDisponibleAntesDeEscribir(bool lanza)
    {
        var fx=PrepararFixtureWorkflow();var reloj=new Mock<IDateHelper>();
        if(lanza)reloj.Setup(r=>r.FormateaFechaAsync()).ThrowsAsync(new TimeoutException("clock-private-sentinel"));
        else reloj.Setup(r=>r.FormateaFechaAsync()).ReturnsAsync(new FechaResultado{Estado="raw-clock-private-sentinel"});
        fx.RelojOperativo=reloj.Object;
        var (app,client,logs)=await IniciarHostPropietario(fx);await using var lifetime=app;using var http=client;
        var respuesta=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",BuildRequest());
        Assert.Equal(HttpStatusCode.BadRequest,respuesta.StatusCode);
        var json=await respuesta.Content.ReadAsStringAsync();using var documento=JsonDocument.Parse(json);var raiz=documento.RootElement;
        Assert.Equal("RADICACION_FECHA_OPERATIVA_NO_DISPONIBLE",raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal("obtener-fecha-operativa-radicacion",raiz.GetProperty("meta").GetProperty("Metadata").GetProperty("Operation").GetString());
        Assert.Equal(raiz.GetProperty("meta").GetProperty("RequestId").GetString(),Assert.Single(logs.Entries).Fields["RequestId"]);
        Assert.DoesNotContain("private-sentinel",json);
        ComprobarSinEscrituras(fx);
    }
}
