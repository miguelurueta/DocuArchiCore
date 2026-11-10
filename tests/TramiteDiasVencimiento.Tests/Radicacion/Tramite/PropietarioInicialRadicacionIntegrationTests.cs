using System.Data;
using Dapper;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.TipoTramite;
using Moq;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Services.Service.Radicacion.Tramite;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [DockerRequiredFact]
    public async Task PropietarioIntegracion_MysqlRealConservaActorRespuestaYRechazoSinFilas()
    {
        await using var container = new MySqlBuilder().WithImage("mysql:5.7").WithDatabase("scrum485_owner")
            .WithUsername("root").WithPassword("isolated-test-only").WithLabel("scrum", "485").Build();
        await container.StartAsync();
        await using var db = new MySqlConnection(container.GetConnectionString());
        await db.OpenAsync();
        var factory = new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(container.GetConnectionString());
        var engine = new DapperCrudEngine(factory);
        await db.ExecuteAsync(EsquemaIdentidadYTarea485);
        var request = BuildRequest();
        var parametros = BuildParametros();
        var plantilla = BuildPlantilla();
        var columnasPlantilla = new RegistroPlantillaBuilder().Build(request, [], parametros, 55, "1", "1");
        await CrearTablaFixture485(db, plantilla.Nombre_Plantilla_Radicado, "id_radicado",
            columnasPlantilla.Columns.Select(c => (c, columnasPlantilla.Parameters.Get<object>(c))));
        await CrearTablaFixture485(db, "ra_registro_general_radicacion", "fixture_id",
            new RegistroGeneralBuilder().Build(100, 1, plantilla.Nombre_Plantilla_Radicado, "1", "1").Campos.Select(c => (c.Candidatos[0], c.Valor)));
        await CrearTablaFixture485(db, "ra_respuesta_radicado", "ID_RESPUESTA_RADICADO",
            new RegistroSolicitudRespuestaBuilder().Build(request, parametros, 55, 10, 1, "1").Campos.Select(c => (c.Candidatos[0], c.Valor))
                .Concat(new[] { ("ID_TAREA_WF", (object?)0), ("ID_RUTA_WF", (object?)0) }));
        await CrearTablaFixture485(db, "ra_log_respuesta_radicado", "fixture_id",
            new RegistroLogRespuestalBuilder().Build(1, 55, 10, "127.0.0.1", "RADICACION", "fixture").Campos.Select(c => (c.Candidatos[0], c.Valor)));
        await CrearTablaFixture485(db, "ra_rad_estados_modulo_radicacion", "id_estado_radicado",
            new RegistroEstadoIniciallBuilder().Build(request, parametros, plantilla, 55, 1, 1, "1").Campos.Select(c => (c.Candidatos[0], c.Valor)));
        await db.ExecuteAsync("CREATE TABLE system_plantilla_consecutivo_radicado(Consecutivo_Rad INT,Consecutivo_CodBarra INT); INSERT INTO system_plantilla_consecutivo_radicado VALUES(0,0);");

        var fx = PrepararFixtureWorkflow();
        var rutaFixture = BuildRutaWorkflow();
        rutaFixture.Nombre_Ruta = "TEST";
        fx.ValidaPreRegistroWorkflowService.Setup(r => r.ValidaPreRegistroWorkflowAsync(It.IsAny<RegistrarRadicacionEntranteRequestDto>(), "DA", It.IsAny<TipoDocEntrante>()))
            .ReturnsAsync(new AppResponses<ValidaPreRegistroWorkflowResultDto>
            { success = true, data = new() { NombreRuta = "TEST", RutaWorkflow = rutaFixture, Relaciones = [] }, errors = [] });
        // Configuración/plantillas/campos permanecen dobles explícitos; identidad,
        // cuenta, grupo y TODAS las escrituras DA/Workflow usan repositorios reales.
        var service = new RegistrarRadicacionEntranteService(fx.DetalleRepo.Object, fx.RemitRepo.Object,
            fx.PlantillaRepo.Object, new RegistrarRadicacionEntranteRepository(factory), fx.ConfiguracionPlantillaService.Object,
            fx.ParametrosService.Object, fx.TipoDocEntranteRepo.Object, fx.ValidaCamposRadicacionService.Object,
            fx.ValidaPreRegistroWorkflowService.Object, fx.SolicitaDatosActividadInicioFlujoRepository.Object,
            new RaRadEstadosModuloRadicacionR(engine, factory), fx.CurrentUserService.Object,
            fx.SolicitaEstructuraRutaWorkflowService.Object, fx.SolicitaExistenciaRadicadoRutaWorkflowService.Object,
            new RegistroRadicadoTareaWorkflowRepository(factory), new UsuarioWorkflowR(engine), new GruposWorkflowR(engine),
            identidadWorkflowRepository: new WorkflowPreviewIdentityRepository(engine, new MySqlWorkflowDatabaseDialect()));

        var grupoRepo = new GruposWorkflowR(engine);
        var diagnostico = new DatabaseOperationDiagnostics();
        var grupo = await grupoRepo.ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", diagnostico);
        Assert.True(grupo.Success);
        Assert.False(diagnostico.Failed);
        Assert.Equal(18, grupo.Data!.id_Actividad);
        foreach (var alteracion in new[] { "UPDATE grupos_workflow SET Estado_Grupo=0", "UPDATE rutas_workflow SET Estado_Ruta=0", "UPDATE listado_actividades_workflow SET Rutas_Workflow_id_Ruta=2" })
        {
            await db.ExecuteAsync(alteracion);
            var ausente = await grupoRepo.ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", new());
            Assert.True(ausente.Success);
            Assert.Null(ausente.Data);
            await db.ExecuteAsync("UPDATE grupos_workflow SET Estado_Grupo=1; UPDATE rutas_workflow SET Estado_Ruta=1; UPDATE listado_actividades_workflow SET Rutas_Workflow_id_Ruta=1;");
        }

        var resultado = await service.RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.True(resultado.success, resultado.message);
        var tarea = await db.QuerySingleAsync<(int Usuario, int Actividad, int Ruta, int Flujo, int UsuarioFlujo, DateTime? Seleccion, int Marcador)>(
            "SELECT Id_Usuario,Id_Actividad,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,ID_FLUJO_TRABAJO,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,FECHA_SELECCION,ESTADO_ACTIVIDA_MODULO_RAD FROM ESTADOS_TAREA_WORKFLOW");
        Assert.Equal(901, tarea.Usuario);
        Assert.Equal(18, tarea.Actividad);
        Assert.Equal(1, tarea.Ruta);
        Assert.Equal(0, tarea.Flujo);
        Assert.Equal(0, tarea.UsuarioFlujo);
        Assert.NotNull(tarea.Seleccion);
        Assert.Equal(0, tarea.Marcador);
        var respuesta = await db.QuerySingleAsync<(int Destinatario, int PropietarioRespuesta, int Radicador, long Tarea, int Ruta)>(
            "SELECT ID_REMIT_DEST_INT,id_usuario_gestion_propietario,id_usuario_responsable,ID_TAREA_WF,ID_RUTA_WF FROM ra_respuesta_radicado");
        Assert.Equal(33, respuesta.Destinatario);
        Assert.Equal(33, respuesta.PropietarioRespuesta);
        Assert.Equal(10, await db.ExecuteScalarAsync<int>("SELECT ID_USER FROM ra_log_respuesta_radicado"));
        Assert.Equal(55, respuesta.Radicador);
        Assert.True(respuesta.Tarea > 0);
        Assert.Equal(1, respuesta.Ruta);
        var estado = await db.QuerySingleAsync<(long Tarea, int Estado, int Radicador)>(
            "SELECT id_tarea_workflow,estado,id_usuario_radicado FROM ra_rad_estados_modulo_radicacion");
        Assert.Equal(respuesta.Tarea, estado.Tarea);
        Assert.Equal(0, estado.Estado);
        Assert.Equal(55, estado.Radicador);

        await db.ExecuteAsync("INSERT INTO usuario_workflow(idU_suario,Grupos_Workflow_Id_Grupo,Grupos_Workflow_Rutas_Workflow_id_Ruta,Relacion_Gestion,ESTADO_USUARIO) VALUES(905,7,1,10,1)");
        var ambiguo = await service.RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.False(ambiguo.success);
        Assert.EndsWith("IDENTIDAD_AMBIGUA", Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(ambiguo.errors!)).Code);
        await db.ExecuteAsync("DELETE FROM usuario_workflow WHERE idU_suario=905; UPDATE grupos_workflow SET Estado_Grupo=0");
        Assert.False((await service.RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1)).success);
        foreach (var tabla in new[] { "ra_plantilla_100", "ra_respuesta_radicado", "ra_rad_estados_modulo_radicacion", "INICIO_TAREAS_WORKFLOW", "ESTADOS_TAREA_WORKFLOW" })
            Assert.Equal(1, await db.ExecuteScalarAsync<long>($"SELECT COUNT(*) FROM {tabla}"));
        Assert.Equal(1, await db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));

        await db.ExecuteAsync("RENAME TABLE grupos_workflow TO fixture_hidden_group");
        var fallo = new DatabaseOperationDiagnostics();
        var lecturaFallida = await grupoRepo.ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", fallo);
        Assert.False(lecturaFallida.Success);
        Assert.True(fallo.Failed);
        Assert.IsType<MySqlException>(fallo.Cause);
    }

    // El esquema DA mínimo lo generan los builders reales con sus tipos de valores;
    // no se presenta como copia del esquema productivo ni como validación de sus DDL.
    private static async Task CrearTablaFixture485(IDbConnection db, string tabla, string identity,
        IEnumerable<(string Nombre, object? Valor)> campos)
    {
        var columnas = campos.GroupBy(x => x.Nombre, StringComparer.OrdinalIgnoreCase).Select(g => g.First())
            .Where(x => !x.Nombre.Equals(identity, StringComparison.OrdinalIgnoreCase))
            .Select(x => $"`{x.Nombre}` {x.Valor switch { DateTime => "DATETIME", byte[] => "BLOB", int or long or short or bool => "BIGINT", _ => "TEXT" }} NULL");
        await db.ExecuteAsync($"CREATE TABLE `{tabla}` (`{identity}` BIGINT AUTO_INCREMENT PRIMARY KEY,{string.Join(",", columnas)}) ENGINE=InnoDB");
    }

    private const string EsquemaIdentidadYTarea485 = """
        CREATE TABLE rutas_workflow(id_Ruta INT PRIMARY KEY, Nombre_Ruta VARCHAR(60), Estado_Ruta INT);
        INSERT INTO rutas_workflow VALUES(1,'TEST',1);
        CREATE TABLE listado_actividades_workflow(Id_Actividad INT PRIMARY KEY,Rutas_Workflow_id_Ruta INT);
        INSERT INTO listado_actividades_workflow VALUES(18,1);
        CREATE TABLE grupos_workflow(Id_Grupo INT PRIMARY KEY,Rutas_Workflow_id_Ruta INT,Nombre_Grupo VARCHAR(60),Fecha_Creacion DATETIME,Estado_Grupo INT,id_Actividad INT);
        INSERT INTO grupos_workflow VALUES(7,1,'actor',NOW(),1,18);
        CREATE TABLE usuario_workflow(idU_suario INT PRIMARY KEY,Grupos_Workflow_Id_Grupo INT,Grupos_Workflow_Rutas_Workflow_id_Ruta INT,Relacion_Gestion INT,ESTADO_USUARIO INT,fecha_limite_acceso DATETIME NULL);
        INSERT INTO usuario_workflow VALUES(901,7,1,10,1,NULL);
        CREATE TABLE INICIO_TAREAS_WORKFLOW(id_Tarea BIGINT AUTO_INCREMENT PRIMARY KEY,Rutas_Workflow_id_Ruta INT,Fecha_Ini_Workflow DATETIME,Flag_sistema INT,id_dat_ext INT) ENGINE=InnoDB;
        CREATE TABLE DAT_ADIC_TARTEST(INICIO_TAREAS_WORKFLOW_ID_TAREA BIGINT,ID_GABINETE INT,ID_IMAGEN INT NULL,FLUJO_TRABAJO_WF INT,estado_modulo_radicado INT) ENGINE=InnoDB;
        CREATE TABLE ESTADOS_TAREA_WORKFLOW(Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INT,Inicio_Tareas_Workflow_id_Tarea BIGINT,Id_Actividad INT,
          FECHA_INICIO DATETIME,FECHA_SELECCION DATETIME,Duracion_Inicio_Seleccion INT,ESTADO_PRIORIDAD INT,ESTADO_TAREA INT,Id_Usuario INT,
          ID_FLUJO_TRABAJO INT,ID_ACTIVIDAD_FLUJO_TRABAJO INT,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT,ESTADO_RECUPERACION_FLUJO_TRABAJO INT,ESTADO_ACTIVIDA_MODULO_RAD INT) ENGINE=InnoDB;
        """;
}
