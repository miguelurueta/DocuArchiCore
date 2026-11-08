using System.Net.Http.Json;
using System.Text.Json;
using AutoMapper;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Models.Models.Workflow.RutaTrabajo;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.Workflow.Flujo;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Usuario;
using MiApp.Services.Service.Workflow.RutaTrabajo;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Real HTTP -> Service -> Repository -> Dapper -> disposable MySQL.
// Authentication/claims are explicit test doubles; this does not claim a live login E2E.
public sealed class TomarRadicadoPendienteMySqlTests
{
    [DockerRequiredFact]
    public async Task RealMysqlPolicyPersistenceRecoveryAndFailuresThroughProductionHttp()
    {
        await using var container=new MySqlBuilder().WithImage("mysql:5.7").WithDatabase("scrum416_owned")
            .WithUsername("root").WithPassword("isolated-test-only").WithLabel("scrum","416").Build();
        await container.StartAsync();
        await using var db=new MySqlConnection(container.GetConnectionString());await db.OpenAsync();
        await db.ExecuteAsync(Schema);
        var factory=new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(container.GetConnectionString());
        var engine=new DapperCrudEngine(factory);
        var users=new RemitDestInternoR(Mock.Of<IEntidadBuilder>(),engine);
        var mapper=new MapperConfiguration(cfg=>cfg.CreateMap<RutasWorkflow,SolicitaEstructuraRutaWorkflowDto>(),NullLoggerFactory.Instance).CreateMapper();
        var provisioner=new TomarRadicadoPendienteWorkflowProvisioner(users,
            new SolicitaEstructuraRutaWorkflowService(new SolicitaEstructuraRutaWorkflowRepository(engine),mapper),
            new SolicitaDatosActividadInicioFlujoRepository(engine),new UsuarioWorkflowR(engine),new GruposWorkflowR(engine),
            new RegistroRadicadoTareaWorkflowRepository(factory));
        var capture=new CloseRadicationHttpTests.CaptureProvider("TomarRadicadoPendienteService");
        using var loggerFactory=LoggerFactory.Create(b=>b.ClearProviders().AddProvider(capture));
        var service=new TomarRadicadoPendienteService(users,new SystemPlantillaRadicadoR(engine),new TomarRadicadoPendienteRepository(engine,factory),provisioner,
            loggerFactory.CreateLogger<TomarRadicadoPendienteService>());
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(service,capture);
        await using var lifetime=app;using var http=client;
        var captures=new List<object>();
        async Task<JsonDocument> Send(string scenario,int expectedStatus)
        {
            using var response=await client.PostAsJsonAsync("/api/radicacion/pendientes/99/tomar",new{IdTareaWorkflow=999});
            var json=await response.Content.ReadAsStringAsync();Assert.Equal(expectedStatus,(int)response.StatusCode);
            var doc=JsonDocument.Parse(json);var requestId=doc.RootElement.GetProperty("meta").GetProperty("RequestId").GetString();
            Assert.Contains(capture.Entries,x=>Equals(x.Fields.GetValueOrDefault("RequestId"),requestId));
            Assert.DoesNotContain("isolated-test-only",json);Assert.DoesNotContain("SELECT ",json,StringComparison.OrdinalIgnoreCase);
            captures.Add(new{scenario,status=(int)response.StatusCode,response=doc.RootElement.Clone(),
                state=await db.QuerySingleAsync<(int State,long? Task)>("SELECT estado,id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=99"),
                workflowRows=await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW")});
            return doc;
        }
        async Task Reset(int module,long? task)
        {
            await db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=@module; UPDATE ra_rad_estados_modulo_radicacion SET estado=1,id_tarea_workflow=@task",new{module,task});
        }
        foreach(var task in new long?[]{null,0,123})
        {
            await Reset(3,task);using var response=await Send("module3-task-"+task,200);
            Assert.Equal(JsonValueKind.Null,response.RootElement.GetProperty("data").GetProperty("IdTareaWorkflow").ValueKind);
            Assert.Equal(task,await db.ExecuteScalarAsync<long?>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(0,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW"));
        }
        await Reset(2,123);using(var reused=await Send("module2-reuse",200))
            Assert.Equal(123,reused.RootElement.GetProperty("data").GetProperty("IdTareaWorkflow").GetInt64());
        Assert.Equal(0,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW"));
        await Reset(2,null);using(var recovery=await Send("module2-recovery",200))
        {
            var task=recovery.RootElement.GetProperty("data").GetProperty("IdTareaWorkflow").GetInt64();Assert.True(task>0);Assert.NotEqual(999,task);
            Assert.Equal(task,await db.ExecuteScalarAsync<long>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
        }
        Assert.Equal(1,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW"));
        Assert.Equal(1,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM DAT_ADIC_TARTEST"));
        Assert.Equal(1,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM ESTADOS_TAREA_WORKFLOW"));
        await Reset(0,null);using(var invalid=await Send("unsupported",400))
            Assert.Contains("MODULE_TYPE_UNSUPPORTED",invalid.RootElement.GetProperty("message").GetString());
        Assert.Equal(1,await db.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));

        await Reset(2,null);await db.ExecuteAsync("RENAME TABLE ESTADOS_TAREA_WORKFLOW TO fixture_hidden_states");
        using(var failed=await Send("workflow-write-failure-rollback",400))
        {
            var metadata=failed.RootElement.GetProperty("meta").GetProperty("Metadata");
            Assert.EndsWith("DB_SCHEMA_MISMATCH",metadata.GetProperty("TechnicalCode").GetString());
            Assert.Equal("register-wf-task:Q04",metadata.GetProperty("Operation").GetString());
        }
        Assert.Equal(1,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW"));
        Assert.Equal(1,await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM DAT_ADIC_TARTEST"));
        Assert.Equal(1,await db.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
        await db.ExecuteAsync("RENAME TABLE fixture_hidden_states TO ESTADOS_TAREA_WORKFLOW");
        await db.ExecuteAsync("ALTER TABLE tipo_doc_entrante CHANGE util_tipo_modulo_envio fixture_hidden_module INT");
        using(var failedRead=await Send("real-query-failure",400))
        {
            Assert.DoesNotContain("NOT_FOUND",failedRead.RootElement.GetProperty("message").GetString());
            Assert.EndsWith("DB_SCHEMA_MISMATCH",failedRead.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        }
        Assert.Equal(1,await db.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
        var evidence=Environment.GetEnvironmentVariable("SCRUM416_EVIDENCE_DIR");
        if(!string.IsNullOrWhiteSpace(evidence))
        {
            Directory.CreateDirectory(evidence);
            await File.WriteAllTextAsync(Path.Combine(evidence,"mysql-http-results.json"),JsonSerializer.Serialize(captures,new JsonSerializerOptions{WriteIndented=true,IncludeFields=true}));
        }
        await app.StopAsync();
    }

    internal const string Schema="""
    CREATE TABLE remit_dest_interno(id_Remit_Dest_Int INT PRIMARY KEY,Relacion_Id_Usuario_Radicacion INT,Relacion_Workflow INT);
    INSERT INTO remit_dest_interno VALUES(10,55,20);
    CREATE TABLE system_plantilla_radicado(id_Plantilla INT PRIMARY KEY,util_default_radicado INT,util_estado_pendiente_rad INT);
    INSERT INTO system_plantilla_radicado VALUES(100,1,1);
    CREATE TABLE tipo_doc_entrante(id_Tipo_Doc_Entrante INT PRIMARY KEY,Descripcion_Doc VARCHAR(50),id_gabinete INT,
      nombre_gabinete_workflow VARCHAR(50),tipo_tramite INT,nombre_tramite VARCHAR(50),ID_WF_FLUJOS_TRABAJO INT,
      id_ruta INT,ID_RA_WF_GRUPOS_WORKFLOW_TRAMITE INT,codigo_gabinete_workflow INT,activo_modulo_respuesta INT,util_tipo_modulo_envio INT);
    INSERT INTO tipo_doc_entrante VALUES(7,'fixture',1,'fixture',1,'fixture',30,9,1,1,0,3);
    CREATE TABLE ra_rad_estados_modulo_radicacion(id_estado_radicado BIGINT PRIMARY KEY,id_radicado BIGINT,consecutivo_radicado VARCHAR(40),
      id_tarea_workflow BIGINT NULL,estado INT,id_usuario_radicado INT,system_plantilla_radicado_id_Plantilla INT,
      tipo_doc_entrante_id_Tipo_Doc_Entrante INT,remitente VARCHAR(50),tipo_plantilla_radicado INT);
    INSERT INTO ra_rad_estados_modulo_radicacion VALUES(99,77,'fixture-416',NULL,1,55,100,7,'fixture',1);
    CREATE TABLE usuario_workflow(idU_suario INT PRIMARY KEY,Grupos_Workflow_Id_Grupo INT);
    INSERT INTO usuario_workflow VALUES(20,1);
    CREATE TABLE grupos_workflow(Id_Grupo INT PRIMARY KEY,id_Actividad INT);
    INSERT INTO grupos_workflow VALUES(1,15);
    CREATE TABLE wf_registro_actividaes_flujos_trabajo(ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO INT,listado_actividades_workflow_Id_Actividad INT,
      ID_USUARIO_WORKFLOW INT,wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO INT,ACTIVIDAD_INICIO INT);
    INSERT INTO wf_registro_actividaes_flujos_trabajo VALUES(1,40,50,30,1);
    CREATE TABLE rutas_workflow(id_Ruta INT PRIMARY KEY,Nombre_Ruta VARCHAR(60),Estado_Ruta INT);
    INSERT INTO rutas_workflow VALUES(9,'TEST',1);
    CREATE TABLE INICIO_TAREAS_WORKFLOW(id_Tarea BIGINT AUTO_INCREMENT PRIMARY KEY,Rutas_Workflow_id_Ruta INT,Fecha_Ini_Workflow DATETIME,Flag_sistema INT,id_dat_ext INT) ENGINE=InnoDB;
    CREATE TABLE DAT_ADIC_TARTEST(INICIO_TAREAS_WORKFLOW_ID_TAREA BIGINT,ID_GABINETE INT,ID_IMAGEN INT NULL,FLUJO_TRABAJO_WF INT,estado_modulo_radicado INT) ENGINE=InnoDB;
    CREATE TABLE ESTADOS_TAREA_WORKFLOW(Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INT,Inicio_Tareas_Workflow_id_Tarea BIGINT,Id_Actividad INT,
      FECHA_INICIO DATETIME,FECHA_SELECCION DATETIME,Duracion_Inicio_Seleccion INT,ESTADO_PRIORIDAD INT,ESTADO_TAREA INT,Id_Usuario INT,
      ID_FLUJO_TRABAJO INT,ID_ACTIVIDAD_FLUJO_TRABAJO INT,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT,ESTADO_RECUPERACION_FLUJO_TRABAJO INT,ESTADO_ACTIVIDA_MODULO_RAD INT) ENGINE=InnoDB;
    """;
}
