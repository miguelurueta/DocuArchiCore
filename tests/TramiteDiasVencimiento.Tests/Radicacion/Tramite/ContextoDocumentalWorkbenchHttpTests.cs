using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using MiApp.Services.Service.SessionHelper;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Repository.DataAccess;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RadicacionPendienteEstadoActivoServiceTests
{
    [Theory]
    [InlineData("known")]
    [InlineData("unknown")]
    [InlineData("failed-result")]
    public async Task ContextoWorkbench_ActivoHttpProductionPropagaCausaDesdeMotorPorRepositorioReal(string caso)
    {
        using var capture=new CloseRadicationHttpTests.CaptureProvider(nameof(RadicacionPendienteEstadoActivoService));
        using var factory=LoggerFactory.Create(b=>b.ClearProviders().AddProvider(capture));
        BuildService(out var usuarios,out var plantilla,out _,out var rutas);
        var motor=new Mock<IDapperCrudEngine>();
        var marcador=new string('x',900)+" password=private-sentinel SELECT patient@example.invalid C:\\privado";
        if(caso=="known")motor.Setup(x=>x.GetAllAsync<RadicacionPendienteEstadoActivoRow>(It.IsAny<QueryOptions>())).ThrowsAsync(new TimeoutException(marcador));
        else if(caso=="unknown")motor.Setup(x=>x.GetAllAsync<RadicacionPendienteEstadoActivoRow>(It.IsAny<QueryOptions>())).ThrowsAsync(new InvalidOperationException(marcador));
        else motor.Setup(x=>x.GetAllAsync<RadicacionPendienteEstadoActivoRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RadicacionPendienteEstadoActivoRow>{Success=false,Message=marcador});
        var service=new RadicacionPendienteEstadoActivoService(usuarios.Object,plantilla.Object,
            new RadicacionPendienteEstadoActivoRepository(motor.Object),rutas.Object,factory.CreateLogger<RadicacionPendienteEstadoActivoService>());
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(Mock.Of<ITomarRadicadoPendienteService>(),capture,activoService:service);
        await using var host=app;using var http=client;
        using var response=await http.GetAsync("/api/radicacion/pendientes/estado-activo");
        Assert.Equal(400,(int)response.StatusCode);
        var text=await response.Content.ReadAsStringAsync();using var json=JsonDocument.Parse(text);
        Assert.DoesNotContain("private-sentinel",text);Assert.DoesNotContain("patient@",text);Assert.DoesNotContain("SELECT",text);
        var metadata=json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("RADICACION_ACTIVO_REPOSITORY_ERROR",json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        if(caso=="known")Assert.Contains("TIMEOUT",metadata.GetProperty("TechnicalCode").GetString());
        if(caso=="failed-result")Assert.Equal("RADICACION_ACTIVO_CAUSE_UNAVAILABLE",metadata.GetProperty("TechnicalCode").GetString());
        var requestId=json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString();
        Assert.Contains(capture.Entries,e=>Equals(e.Fields.GetValueOrDefault("RequestId"),requestId));
        Assert.Contains(capture.Entries,e=>Equals(e.Fields.GetValueOrDefault("Stage"),"lookup")
            && Equals(e.Fields.GetValueOrDefault("Operation"),"consultar-estado-activo")
            && e.Fields.ContainsKey("DurationMs") && e.Fields.ContainsKey("UsuarioId"));
    }

    [Theory]
    [InlineData(37, 1, "RADICACION ENTRANTE")]
    [InlineData(38, 1, "RADICACION ENTRANTE")]
    [InlineData(37, 2, "RADICACION SALIENTE")]
    [InlineData(37, 99, null)]
    [InlineData(37, null, null)]
    public async Task ContextoWorkbench_ActivoHttpProductionConservaClaveConcretaYDireccion(int id, int? direccion, string? esperada)
    {
        var service=BuildService(out _,out _,out var repo,out _);
        repo.Setup(r=>r.SolicitaEstadoActivo(100,55,"DA")).ReturnsAsync(new AppResponses<List<RadicacionPendienteEstadoActivoRow>>
        {
            success=true, data=[new(){id_estado_radicado=99,id_radicado=77,estado=0,system_plantilla_radicado_id_Plantilla=100,
                tipo_doc_entrante_id_Tipo_Doc_Entrante=id,id_tipo_tramite=id,tipo_plantilla_radicado=direccion,nombre_tramite="Trámite propio",total_activos=1}]
        });
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(Mock.Of<ITomarRadicadoPendienteService>(),activoService:service);
        await using var host=app;using var http=client;
        using var response=await http.GetAsync("/api/radicacion/pendientes/estado-activo");
        Assert.Equal(200,(int)response.StatusCode);
        using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data=json.RootElement.GetProperty("data");var contexto=data.GetProperty("ContextoDocumental");
        if(id==37 && direccion==1) ContextoWorkbenchCapturas.Guardar("activo",json.RootElement);
        Assert.Equal(id,contexto.GetProperty("IdTipoTramite").GetInt64());
        Assert.Equal(esperada,contexto.GetProperty("TipoPlantillaTramite").GetString());
        Assert.Equal(100,data.GetProperty("PlantillaId").GetInt32());
        Assert.Equal("OK",json.RootElement.GetProperty("message").GetString());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString()));
    }

    [Theory]
    [InlineData("known")]
    [InlineData("unknown")]
    [InlineData("failed-result")]
    public async Task ContextoWorkbench_ActivoHttpProductionConservaCausaSeguraYCorrelacion(string caso)
    {
        using var capture=new CloseRadicationHttpTests.CaptureProvider(nameof(RadicacionPendienteEstadoActivoService));
        using var factory=LoggerFactory.Create(b=>b.ClearProviders().AddProvider(capture));
        var service=BuildService(out _,out _,out var repo,out _,logger:factory.CreateLogger<RadicacionPendienteEstadoActivoService>());
        var sensible=new string('x',900)+" password=private-sentinel SELECT patient@example.invalid C:\\privado";
        if(caso=="known")
        {
            var diagnostico=new DatabaseOperationDiagnostics();diagnostico.Capture("read-active-state",new TimeoutException(sensible));
            repo.Setup(r=>r.SolicitaEstadoActivo(100,55,"DA")).ThrowsAsync(new DatabaseOperationDiagnosticException(diagnostico));
        }
        else if(caso=="unknown") repo.Setup(r=>r.SolicitaEstadoActivo(100,55,"DA")).ThrowsAsync(new InvalidOperationException(sensible));
        else repo.Setup(r=>r.SolicitaEstadoActivo(100,55,"DA")).ReturnsAsync(new AppResponses<List<RadicacionPendienteEstadoActivoRow>>
        {success=false,message=sensible,errors=[new AppError{Message=sensible,UserMessage=sensible,Field=sensible,Code=sensible}]});
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(Mock.Of<ITomarRadicadoPendienteService>(),capture,activoService:service);
        await using var host=app;using var http=client;
        using var response=await http.GetAsync("/api/radicacion/pendientes/estado-activo");
        Assert.Equal(400,(int)response.StatusCode);
        var text=await response.Content.ReadAsStringAsync();using var json=JsonDocument.Parse(text);
        foreach(var marcador in new[]{"private-sentinel","patient@","password=","SELECT","privado"})
        {Assert.DoesNotContain(marcador,text);Assert.DoesNotContain(marcador,string.Join("\n",capture.Messages));}
        var root=json.RootElement;var meta=root.GetProperty("meta");var id=meta.GetProperty("RequestId").GetString();
        var detalle=meta.GetProperty("Metadata");
        Assert.Equal("lookup",detalle.GetProperty("Stage").GetString());
        Assert.Equal("consultar-estado-activo",detalle.GetProperty("Operation").GetString());
        Assert.False(string.IsNullOrWhiteSpace(detalle.GetProperty("TechnicalDetail").GetString()));
        Assert.Equal(caso=="unknown" ? "RADICACION_ACTIVO_UNEXPECTED" : "RADICACION_ACTIVO_REPOSITORY_ERROR",
            root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Contains(capture.Entries,e=>Equals(e.Fields.GetValueOrDefault("RequestId"),id));
        if(caso=="known")Assert.Contains("TIMEOUT",detalle.GetProperty("TechnicalCode").GetString());
        if(caso=="failed-result")Assert.Equal("RADICACION_ACTIVO_CAUSE_UNAVAILABLE",detalle.GetProperty("TechnicalCode").GetString());
    }
}

public sealed partial class TomarRadicadoPendienteServiceTests
{
    [Theory]
    [InlineData(37,1,"RADICACION ENTRANTE")]
    [InlineData(38,1,"RADICACION ENTRANTE")]
    [InlineData(37,2,"RADICACION SALIENTE")]
    [InlineData(37,99,null)]
    [InlineData(37,null,null)]
    public async Task ContextoWorkbench_TomaHttpProductionUsaClaveConcretaSeparadaDeClasificacion(int id,int? direccion,string? esperada)
    {
        var service=BuildService(out _,out _,out var repo,out _,module:3);
        repo.Setup(r=>r.SolicitaRegistro(99,"DA")).ReturnsAsync(new AppResponses<TomarRadicadoPendienteRegistroRow>
        {success=true,data=new(){IdEstadoRadicado=99,IdRadicado=77,ConsecutivoRadicado="PRUEBA",Estado=1,IdUsuarioRadicador=55,
            IdPlantilla=100,IdTipoDocEntrante=id,IdTipoTramite=1,TipoPlantillaRadicado=direccion,UtilTipoModuloEnvio=3,NombreTramite="Trámite propio"}});
        repo.Setup(r=>r.TomaPendiente(99,100,55,(long?)null,"DA")).ReturnsAsync(new AppResponses<int>{success=true,data=1});
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(service,workflowAlias:false);
        await using var host=app;using var http=client;
        using var response=await http.PostAsJsonAsync("/api/radicacion/pendientes/99/tomar",new{IdTareaWorkflow=999});
        Assert.Equal(200,(int)response.StatusCode);
        using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data=json.RootElement.GetProperty("data");var contexto=data.GetProperty("ContextoDocumental");
        if(id==37 && direccion==1) ContextoWorkbenchCapturas.Guardar("toma",json.RootElement);
        Assert.Equal(id,contexto.GetProperty("IdTipoTramite").GetInt64());
        Assert.Equal(esperada,contexto.GetProperty("TipoPlantillaTramite").GetString());
        Assert.Equal(JsonValueKind.Null,data.GetProperty("IdTareaWorkflow").ValueKind);
        Assert.Equal(0,data.GetProperty("EstadoActual").GetInt32());
        Assert.Equal(1,data.GetProperty("EstadoAnterior").GetInt32());
    }
}

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [Fact]
    public async Task ContextoWorkbench_FlujoSinInicioHttpProductionConservaMensajeYPublicaCodigoCorrelacionado()
    {
        var fx=BuildFixture(RespuestaAltaPrueba());
        fx.TipoDocEntranteRepo.Setup(x=>x.SolicitaEstructuraTipoDoEntrante(302,"DA"))
            .ReturnsAsync(new AppResponses<MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante>
            {success=true,data=BuildTipoDocEntrante(utilTipoModuloEnvio:2)});
        fx.SolicitaDatosActividadInicioFlujoRepository.Setup(x=>x.SolicitaDatosActividadInicioFlujoAsync(999,"WF"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo>
            {success=true,data=new(),errors=[]});
        var(app,client,logs)=await IniciarHostPropietario(fx);
        await using var host=app;using var http=client;
        var payload=BuildRequest();payload.RE_flujo_trabajo=new(){id_tipo_flujo_workflow=999};
        using var response=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",payload);
        Assert.Equal(400,(int)response.StatusCode);
        using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var body=json.RootElement;var meta=body.GetProperty("meta");var error=body.GetProperty("errors")[0];
        Assert.Equal("No existe actividad inicial configurada para el flujo workflow 999",body.GetProperty("message").GetString());
        Assert.Equal("RADICACION_REGISTRO_FLUJO_SIN_INICIO",error.GetProperty("Code").GetString());
        Assert.Equal(body.GetProperty("message").GetString(),error.GetProperty("UserMessage").GetString());
        Assert.Equal(JsonValueKind.Null,body.GetProperty("data").ValueKind);
        Assert.Equal("validation",meta.GetProperty("Metadata").GetProperty("Stage").GetString());
        Assert.Equal("WORKFLOW_INITIAL_ACTIVITY_NOT_CONFIGURED",meta.GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        var id=meta.GetProperty("RequestId").GetString();
        Assert.Contains(logs.Entries,e=>Equals(e.Fields.GetValueOrDefault("RequestId"),id)
            && Equals(e.Fields.GetValueOrDefault("Operation"),"validar-actividad-inicial-workflow")
            && e.Fields.ContainsKey("DurationMs") && e.Fields.ContainsKey("UsuarioId"));
        Assert.Empty(fx.RegistrarRepo.Invocations);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ContextoWorkbench_AltaHttpProductionSanitizaFalloInesperadoDeServicioOFrontera(bool frontera)
    {
        var fx=BuildFixture(RespuestaAltaPrueba());
        var sensible=new string('x',900)+" password=private-sentinel SELECT patient@example.invalid C:\\privado";
        var(app,client,logs)=await IniciarHostPropietario(fx,filtroLogs:"Radicacion");
        await using var host=app;using var http=client;
        if(frontera) Mock.Get(app.Services.GetRequiredService<IIpHelper>()).Setup(x=>x.ObtenerDireccionIP(It.IsAny<HttpContext>()))
            .Throws(new InvalidOperationException(sensible));
        else fx.ConfiguracionPlantillaService.Setup(x=>x.SolicitaConfiguracionPlantillaAsync(100,1,"DA"))
            .ThrowsAsync(new InvalidOperationException(sensible));
        using var response=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",BuildRequest());
        Assert.Equal(frontera?500:400,(int)response.StatusCode);
        var text=await response.Content.ReadAsStringAsync();using var json=JsonDocument.Parse(text);
        foreach(var marcador in new[]{"private-sentinel","patient@","password=","SELECT","privado"})
        {Assert.DoesNotContain(marcador,text);Assert.DoesNotContain(marcador,string.Join("\n",logs.Messages));}
        var body=json.RootElement;var meta=body.GetProperty("meta");var requestId=meta.GetProperty("RequestId").GetString();
        Assert.Equal(frontera?"Error inesperado al registrar radicacion entrante":"Error al registrar radicacion entrante",body.GetProperty("message").GetString());
        Assert.Equal("RADICACION_REGISTRO_UNEXPECTED",body.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(meta.GetProperty("Metadata").GetProperty("TechnicalDetail").GetString()));
        Assert.Contains(logs.Entries,e=>Equals(e.Fields.GetValueOrDefault("RequestId"),requestId));
    }

    [Theory]
    [InlineData(1,"RADICACION ENTRANTE")]
    [InlineData(2,"RADICACION SALIENTE")]
    [InlineData(99,null)]
    [InlineData(null,null)]
    public async Task ContextoWorkbench_AltaHttpProductionConservaIdentidadPersistidaSinFabricarWorkflow(int? direccion,string? esperada)
    {
        var alta=RespuestaAltaPrueba();alta.PlantillaId=100;alta.TipoPlantillaId=direccion;alta.EstadoActual=0;
        alta.ContextoDocumental=new(){IdTipoTramite=302,NombreTramite="Trámite propio",IdGabinete=7,IdRutaWorkflowConfigurada=9};
        var fx=BuildFixture(alta);
        var(app,client,_)=await IniciarHostPropietario(fx);
        await using var host=app;using var http=client;
        using var response=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",BuildRequest());
        Assert.Equal(200,(int)response.StatusCode);
        using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data=json.RootElement.GetProperty("data");var contexto=data.GetProperty("ContextoDocumental");
        if(direccion==1) ContextoWorkbenchCapturas.Guardar("alta",json.RootElement);
        Assert.Equal(302,contexto.GetProperty("IdTipoTramite").GetInt64());
        Assert.Equal(esperada,contexto.GetProperty("TipoPlantillaTramite").GetString());
        Assert.Equal("Registrado",data.GetProperty("EstadoAsignacion").GetString());
        Assert.Equal(77,data.GetProperty("ReturnRegistraRadicacion").GetProperty("IdRadicado").GetInt32());
        Assert.Equal(444,data.GetProperty("ReturnRegistraRadicacion").GetProperty("IdEstadoRadicado").GetInt32());
        Assert.Equal(JsonValueKind.Null,data.GetProperty("IdTareaWorkflow").ValueKind);
        Assert.Equal(JsonValueKind.Null,data.GetProperty("IdRutaWorkflow").ValueKind);
        Assert.Equal(9,contexto.GetProperty("IdRutaWorkflowConfigurada").GetInt32());
        Assert.True(data.GetProperty("RequiereGestionDocumental").GetBoolean());
        Assert.True(data.GetProperty("TieneTramiteDocumentalActivoEstado0").GetBoolean());
        Assert.Equal("documentos",data.GetProperty("DestinoPostRegistro").GetString());
        Assert.Equal(JsonValueKind.Array,data.GetProperty("Alertas").ValueKind);
        Assert.Equal(JsonValueKind.Object,data.GetProperty("MetadataOperativa").ValueKind);
    }
}

internal static class ContextoWorkbenchCapturas
{
    internal static void Guardar(string operacion,JsonElement body)
    {
        var root=new DirectoryInfo(AppContext.BaseDirectory);
        while(root!=null && !File.Exists(Path.Combine(root.FullName,"DocuArchiCore.csproj")))root=root.Parent;
        if(root==null)throw new InvalidOperationException("No se encontró el coordinador de las capturas sintéticas.");
        var carpeta=Path.Combine(root.FullName,".tmp","scrum490-resultados");Directory.CreateDirectory(carpeta);
        File.WriteAllText(Path.Combine(carpeta,"http-"+operacion+"-fixture-sintetico.json"),
            JsonSerializer.Serialize(new{environment="Production",dependencies="simulated",response=body},new JsonSerializerOptions{WriteIndented=true}));
    }
}
