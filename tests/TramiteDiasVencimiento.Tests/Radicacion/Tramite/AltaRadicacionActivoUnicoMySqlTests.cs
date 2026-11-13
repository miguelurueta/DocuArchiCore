using System.Data;
using Dapper;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class BaseLocalRadicacionFactAttribute : FactAttribute
{
    public BaseLocalRadicacionFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM485_LOCAL_MYSQL_CONNECTION_STRING")))
            Skip = "Requiere conexión local privada configurada explícitamente para el fixture aislado SCRUM-485; no utiliza Docker.";
    }
}

public sealed class AltaRadicacionActivoUnicoMySqlTests
{
    [BaseLocalRadicacionFact]
    public async Task AltaDeRespuesta_GuardaResponsableComoPropietarioYAutorEnAuditoria()
    {
        await using var fixture = await Fixture.CrearAsync();
        var resultado = await fixture.RadicarAsync(55, 100, true, 2, 12);

        Assert.True(resultado.success, resultado.message);
        var respuesta = await fixture.Db.QuerySingleAsync<(int Responsable, int Propietario, int Area)>(
            "SELECT ID_REMIT_DEST_INT,id_usuario_gestion_propietario,ID_AREA FROM ra_respuesta_radicado");
        Assert.Equal(33, respuesta.Responsable);
        Assert.Equal(respuesta.Responsable, respuesta.Propietario);
        Assert.Equal(12, respuesta.Area);
        Assert.Equal(10, await fixture.Db.ExecuteScalarAsync<int>("SELECT ID_USER FROM ra_log_respuesta_radicado"));
    }

    [BaseLocalRadicacionFact]
    public async Task DosAltasConcurrentesDelMismoContextoCreanUnSoloActivoYConsecutivo()
    {
        await using var fixture = await Fixture.CrearAsync();
        var resultados = await Task.WhenAll(fixture.RadicarAsync(55, 100), fixture.RadicarAsync(55, 100));
        Assert.Single(resultados.Where(r => r.success));
        var rechazo = Assert.Single(resultados.Where(r => !r.success));
        Assert.Equal("RADICACION_REGISTRO_ACTIVE_EXISTS", rechazo.errors.OfType<AppError>().Single().Code);
        Assert.Equal(1, await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
        Assert.Equal(1, await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
        Assert.Equal(1, await fixture.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
    }

    [BaseLocalRadicacionFact]
    public async Task AltaYTomaConcurrentesNoActivanDosEstadosDelMismoRadicador()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.InsertarPendienteAsync(1,55,100);
        var alta = fixture.RadicarAsync(55,100);
        var toma = fixture.TomarAsync(1,55,100);
        await Task.WhenAll(alta,toma);
        Assert.Equal(1,(alta.Result.success?1:0)+(toma.Result.success&&toma.Result.data==1?1:0));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
    }

    [BaseLocalRadicacionFact]
    public async Task DosTomasConcurrentesConservanUnActivoYElOtroPendiente()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.InsertarPendienteAsync(1,55,100);
        await fixture.InsertarPendienteAsync(2,55,100);
        var resultados=await Task.WhenAll(fixture.TomarAsync(1,55,100),fixture.TomarAsync(2,55,100));
        Assert.Single(resultados.Where(r=>r.success&&r.data==1));
        Assert.Single(resultados.Where(r=>!r.success));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=1"));
    }

    [BaseLocalRadicacionFact]
    public async Task ContextosDistintosNoSeRechazanPorUnActivoAjeno()
    {
        await using var fixture=await Fixture.CrearAsync();
        Assert.True((await fixture.RadicarAsync(55,100)).success);
        Assert.True((await fixture.RadicarAsync(56,100)).success);
        Assert.True((await fixture.RadicarAsync(55,200)).success);
        Assert.Equal(3,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
    }

    [BaseLocalRadicacionFact]
    public async Task AltasConcurrentesEnPlantillasDistintasConservanAmbosContextos()
    {
        for(var intento=0;intento<4;intento++)
        {
            await using var fixture=await Fixture.CrearAsync();
            var resultados=await Task.WhenAll(fixture.RadicarAsync(55,100),fixture.RadicarAsync(55,200));
            Assert.All(resultados,r=>Assert.True(r.success,string.Join(",",r.errors.OfType<AppError>().Select(e=>e.Code))+" "+string.Join(",",fixture.Diagnosticos)));
            Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
        }
    }

    [BaseLocalRadicacionFact]
    public async Task TomasConcurrentesDeContextosDistintosNoSeRechazanEntreSi()
    {
        for(var intento=0;intento<4;intento++)
        {
            await using var fixture=await Fixture.CrearAsync();
            await fixture.InsertarPendienteAsync(1,55,100);await fixture.InsertarPendienteAsync(2,56,200);
            var resultados=await Task.WhenAll(fixture.TomarAsync(1,55,100),fixture.TomarAsync(2,56,200));
            Assert.All(resultados,r=>Assert.True(r.success&&r.data==1));
            Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
        }
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoConfirmadoActualizaMarcadorUnaVezSinTerminarRadicacion()
    {
        await using var fixture=await Fixture.CrearAsync();
        var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);
        Assert.True(alta.success);
        await fixture.PrepararVinculoAsync(alta.data.ConsecutivoRadicado);
        Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        var vinculo=await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999);
        Assert.True(vinculo.success);
        Assert.Equal(7,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(9999,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
        Assert.True((await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999)).success);
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
    }

    [BaseLocalRadicacionFact]
    public async Task MarcadorIncompatibleRevierteVinculosDaYRespuesta()
    {
        await using var fixture=await Fixture.CrearAsync();var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
        await fixture.PrepararVinculoAsync(alta.data.ConsecutivoRadicado);
        await fixture.Db.ExecuteAsync("UPDATE plantilla_prueba SET Flag_Flow=5");
        var vinculo=await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999);
        Assert.False(vinculo.success);
        Assert.Equal(5,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COALESCE(ID_TAREA_WF,0) FROM ra_respuesta_radicado"));
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoSinRespuestaOpcionalConfirmaEstadoYPlantillaYAdmiteReintento()
    {
        await using var fixture=await Fixture.CrearAsync();
        var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
        await fixture.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2,requiere_respuesta=0");
        var estado=alta.data.ReturnRegistraRadicacion.IdEstadoRadicado;
        for(var intento=0;intento<2;intento++)
            Assert.True((await fixture.VincularAsync(estado,alta.data.ConsecutivoRadicado,9999)).success);
        Assert.Equal(9999,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(7,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_respuesta_radicado"));
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoSinRespuestaRechazaObligatoriaNulaYValoresDesconocidos()
    {
        foreach(int? requiere in new int?[]{1,null,-1,2})
        {
            await using var fixture=await Fixture.CrearAsync();
            var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
            await fixture.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2,requiere_respuesta=@requiere",new{requiere});
            Assert.False((await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999)).success);
            Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        }
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoSinRespuestaRechazaConfiguracionAusenteODeOtraPlantilla()
    {
        foreach(var operacion in new[]{"DELETE FROM tipo_doc_entrante","UPDATE tipo_doc_entrante SET system_plantilla_radicado_id_plantilla=200"})
        {
            await using var fixture=await Fixture.CrearAsync();
            var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
            await fixture.Db.ExecuteAsync(operacion);
            Assert.False((await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999)).success);
            Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        }
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoOpcionalConRespuestaExistenteConservaValidacionesDeDuplicidadYCruce()
    {
        foreach(var caso in new[]{"duplicada","otra-tarea","otra-ruta"})
        {
            await using var fixture=await Fixture.CrearAsync();
            var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
            await fixture.PrepararVinculoAsync(alta.data.ConsecutivoRadicado);
            if(caso=="duplicada")await fixture.Db.ExecuteAsync("INSERT INTO ra_respuesta_radicado(RADICADO) VALUES(@radicado)",new{radicado=alta.data.ConsecutivoRadicado});
            else await fixture.Db.ExecuteAsync(caso=="otra-tarea"?"UPDATE ra_respuesta_radicado SET ID_TAREA_WF=8888":"UPDATE ra_respuesta_radicado SET ID_RUTA_WF=8");
            Assert.False((await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999)).success);
            Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        }
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoConRespuestaValidaNoConsultaObligatoriedadAdicional()
    {
        await using var fixture=await Fixture.CrearAsync();
        var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
        await fixture.PrepararVinculoAsync(alta.data.ConsecutivoRadicado);
        await fixture.Db.ExecuteAsync("ALTER TABLE tipo_doc_entrante DROP COLUMN requiere_respuesta");
        Assert.True((await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999)).success);
        Assert.Equal(9999,await fixture.Db.ExecuteScalarAsync<int>("SELECT ID_TAREA_WF FROM ra_respuesta_radicado"));
    }

    [BaseLocalRadicacionFact]
    public async Task VinculoSinRespuestaRevierteCuandoElMarcadorDePlantillaEsIncompatible()
    {
        await using var fixture=await Fixture.CrearAsync();
        var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
        await fixture.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2; UPDATE plantilla_prueba SET Flag_Flow=5");
        Assert.False((await fixture.VincularAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999)).success);
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(5,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
    }

    [BaseLocalRadicacionFact]
    public async Task FalloConsultaObligatoriedadConservaCausaYRevierteVinculoSinRespuesta()
    {
        await using var fixture=await Fixture.CrearAsync();
        var alta=await fixture.RadicarAsync(55,100,moduloEnvio:2);Assert.True(alta.success);
        await fixture.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2; ALTER TABLE tipo_doc_entrante DROP COLUMN requiere_respuesta");
        var diagnostico=new DatabaseOperationDiagnostics();
        var respuesta=await fixture.VincularConDiagnosticoAsync(alta.data.ReturnRegistraRadicacion.IdEstadoRadicado,alta.data.ConsecutivoRadicado,9999,diagnostico);
        Assert.False(respuesta.success);
        Assert.True(diagnostico.Failed);
        Assert.IsType<MySqlException>(diagnostico.Cause);
        Assert.DoesNotContain("requiere_respuesta",System.Text.Json.JsonSerializer.Serialize(respuesta));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion"));
        Assert.Equal(2,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
    }

    [BaseLocalRadicacionFact]
    public async Task AuditoriaCompletaPersisteDestinatarioExternoIndicadorYDescripcion()
    {
        await using var fixture=await Fixture.CrearAsync();var alta=await fixture.RadicarAsync(55,100,true,moduloEnvio:2);Assert.True(alta.success);
        Assert.Equal("PRUEBA",await fixture.Db.ExecuteScalarAsync<string>("SELECT DESTINATARIO FROM ra_respuesta_radicado"));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT TIPO_RESPUESTA_ELAB_USUARIO FROM ra_respuesta_radicado"));
        Assert.Equal("RADICA SOLICITUD DE RESPUESTA",await fixture.Db.ExecuteScalarAsync<string>("SELECT desc_op FROM ra_log_respuesta_radicado"));
        var campos=await fixture.Db.ExecuteScalarAsync<string>("SELECT CAMPOS FROM ra_log_respuesta_radicado");Assert.Contains(alta.data.ConsecutivoRadicado,campos);
    }

    [BaseLocalRadicacionFact]
    public async Task AuditoriaNoDisponibleRevierteTodasLasEscriturasDa()
    {
        await using var fixture=await Fixture.CrearAsync();await fixture.Db.ExecuteAsync("DROP TABLE ra_log_respuesta_radicado");
        var alta=await fixture.RadicarAsync(55,100,true,moduloEnvio:2);Assert.False(alta.success);
        Assert.Equal("RAD_TXN_Q07",alta.errors.OfType<AppError>().Single().Code);
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        foreach(var tabla in new[]{"plantilla_prueba","ra_registro_general_radicacion","ra_respuesta_radicado","ra_rad_estados_modulo_radicacion"})
            Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM `{tabla}`"));
    }

    [BaseLocalRadicacionFact]
    public async Task FalloQ03RevierteConsecutivoYLiberaLaExclusion()
    {
        await using var fixture=await Fixture.CrearAsync();
        await fixture.Db.ExecuteAsync("ALTER TABLE plantilla_prueba RENAME TO plantilla_retenida");
        var resultado=await fixture.RadicarAsync(55,100);
        Assert.False(resultado.success);
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
        await fixture.Db.ExecuteAsync("ALTER TABLE plantilla_retenida RENAME TO plantilla_prueba");
        Assert.True((await fixture.RadicarAsync(55,100)).success);
    }

    [BaseLocalRadicacionFact]
    public async Task PoliticaRealConservaModalidadesYFallbackYPreparaSoporteSinRespuesta()
    {
        foreach(var caso in new[]{(Modulo:1,Requiere:true,Respuestas:1,Estados:0,Marcador:4),(1,false,0,0,4),(2,true,1,1,2),(2,false,0,1,2),(3,true,0,1,7),(3,false,0,1,7),(0,true,1,1,2)})
        {
            await using var fixture=await Fixture.CrearAsync();
            await fixture.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=@modulo,requiere_respuesta=@requiere",new{modulo=caso.Item1,requiere=caso.Item2?1:0});
            var alta=await fixture.RadicarAsync(55,100,caso.Item2,caso.Item1);Assert.True(alta.success);
            Assert.Equal(caso.Item3,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
            Assert.Equal(caso.Item3,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_respuesta_radicado"));
            Assert.Equal(caso.Item4,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(caso.Item5,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
            Assert.Equal(caso.Item4>0,alta.data.ReturnRegistraRadicacion.IdEstadoRadicado>0);
            Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        }
    }

    [BaseLocalRadicacionFact]
    public async Task SoporteNoConsultaTablasDeSolicitudNiAuditoriaAunqueRequieraRespuesta()
    {
        await using var fixture=await Fixture.CrearAsync();
        await fixture.Db.ExecuteAsync("DROP TABLE ra_respuesta_radicado; DROP TABLE ra_log_respuesta_radicado");
        var alta=await fixture.RadicarAsync(55,100,true);Assert.True(alta.success);
        Assert.Equal(7,await fixture.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
    }

    [BaseLocalRadicacionFact]
    public async Task FalloQ08DeSoporteRevierteMarcadorConsecutivoYPreparacionCompleta()
    {
        await using var fixture=await Fixture.CrearAsync();
        await fixture.Db.ExecuteAsync("INSERT INTO ra_rad_estados_modulo_radicacion(id_estado_radicado,system_plantilla_radicado_id_Plantilla,id_usuario_radicado,estado,id_tarea_workflow) VALUES(900,100,55,1,0); ALTER TABLE ra_rad_estados_modulo_radicacion ADD UNIQUE KEY fixture_actor(id_usuario_radicado)");
        var alta=await fixture.RadicarAsync(55,100,true);Assert.False(alta.success);
        Assert.Equal("RAD_TXN_Q08",alta.errors.OfType<AppError>().Single().Code);
        foreach(var tabla in new[]{"plantilla_prueba","ra_registro_general_radicacion","ra_respuesta_radicado","ra_log_respuesta_radicado"})
            Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM "+tabla));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
    }

    [BaseLocalRadicacionFact]
    public async Task SoportesConcurrentesSinRespuestaConservanExclusionDeActivo()
    {
        await using var fixture=await Fixture.CrearAsync();
        var resultados=await Task.WhenAll(fixture.RadicarAsync(55,100,true),fixture.RadicarAsync(55,100,true));
        Assert.Single(resultados.Where(r=>r.success));
        Assert.Equal("RADICACION_REGISTRO_ACTIVE_EXISTS",resultados.Single(r=>!r.success).errors.OfType<AppError>().Single().Code);
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
        Assert.Equal(1,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE estado=0"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
        Assert.Equal(0,await fixture.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_respuesta_radicado"));
    }

    internal sealed class Fixture : IAsyncDisposable
    {
        private readonly string nombre;
        private readonly string administracion;
        private readonly FabricaLocal factory;
        internal readonly System.Collections.Concurrent.ConcurrentQueue<string> Diagnosticos=new();
        internal IDbConnectionFactory Fabrica => factory;
        internal MySqlConnection Db {get;}
        private Fixture(string nombre,string administracion,FabricaLocal factory,MySqlConnection db)
        {this.nombre=nombre;this.administracion=administracion;this.factory=factory;Db=db;}

        internal static async Task<Fixture> CrearAsync(bool habilitarSelectorEntrante = false)
        {
            var original=Environment.GetEnvironmentVariable("SCRUM485_LOCAL_MYSQL_CONNECTION_STRING")
                ??throw new InvalidOperationException("Conexión privada no configurada para esta prueba local.");
            var nombre="scrum485_activos_"+Guid.NewGuid().ToString("N");
            var admin=new MySqlConnectionStringBuilder(original){Pooling=false,Database=""}.ConnectionString;
            await using(var conexion=new MySqlConnection(admin))
            {await conexion.OpenAsync();await conexion.ExecuteAsync($"CREATE DATABASE `{nombre}` CHARACTER SET latin1");}
            var datos=new MySqlConnectionStringBuilder(original){Pooling=false,Database=nombre}.ConnectionString;
            var db=new MySqlConnection(datos);await db.OpenAsync();
            var fixture=new Fixture(nombre,admin,new FabricaLocal(datos),db);
            try
            {
                await db.ExecuteAsync("""
                    CREATE TABLE system_plantilla_radicado(id_Plantilla INT PRIMARY KEY,Consecutivo_Rad INT DEFAULT 0,Consecutivo_CodBarra INT DEFAULT 0,Nombre_Plantilla_Radicado VARCHAR(100)) ENGINE=InnoDB;
                    INSERT INTO system_plantilla_radicado(id_Plantilla,Nombre_Plantilla_Radicado) VALUES(100,'plantilla_prueba'),(200,'plantilla_prueba');
                    CREATE TABLE tipo_doc_entrante(id_Tipo_Doc_Entrante INT PRIMARY KEY,system_plantilla_radicado_id_plantilla INT,util_tipo_modulo_envio INT,requiere_respuesta INT NULL) ENGINE=InnoDB;
                    INSERT INTO tipo_doc_entrante VALUES(302,100,3,0);
                    CREATE TABLE system_plantilla_consecutivo_radicado(Consecutivo_Rad INT,Consecutivo_CodBarra INT) ENGINE=InnoDB;
                    INSERT INTO system_plantilla_consecutivo_radicado VALUES(0,0);
                    """);
                if (habilitarSelectorEntrante)
                    await db.ExecuteAsync("""
                        ALTER TABLE system_plantilla_radicado
                          ADD COLUMN Tipo_Plantilla VARCHAR(60) NOT NULL DEFAULT 'RADICACION ENTRANTE',
                          ADD COLUMN Estado_Plantilla INT NOT NULL DEFAULT 0,
                          ADD COLUMN util_default_radicado INT NOT NULL DEFAULT 0;
                        UPDATE system_plantilla_radicado SET Estado_Plantilla=1,util_default_radicado=1 WHERE id_Plantilla=100;
                        """);
                var parametros=Parametros();var solicitud=Solicitud(100);
                var plantilla=new RegistroPlantillaBuilder().ConstruirRegistroPlantilla(solicitud,[],parametros,55,"RAD-1","COD-1");
                await CrearTablaAsync(db,"plantilla_prueba","id_Radicado",plantilla.Columns.Select(c=>(c,plantilla.Parameters.Get<object>(c))));
                await CrearTablaAsync(db,"ra_registro_general_radicacion","fixture_id",new RegistroGeneralBuilder().ConstruirRegistroGeneral(100,1,"plantilla_prueba","RAD-1","COD-1").Campos.Select(c=>(c.Candidatos[0],c.Valor)));
                await CrearTablaAsync(db,"ra_respuesta_radicado","ID_RESPUESTA_RADICADO",new RegistroSolicitudRespuestaBuilder().ConstruirSolicitudRespuesta(solicitud,parametros,55,10,1,"RAD-1").Campos.Select(c=>(c.Candidatos[0],c.Valor)).Concat(new[]{("ID_TAREA_WF",(object?)0),("ID_RUTA_WF",(object?)0)}));
                await CrearTablaAsync(db,"ra_log_respuesta_radicado","fixture_id",new RegistroLogRespuestalBuilder().ConstruirAuditoriaInicialRespuesta(1,55,10,"127.0.0.1","RADICACION","prueba").Campos.Select(c=>(c.Candidatos[0],c.Valor)));
                await CrearTablaAsync(db,"ra_rad_estados_modulo_radicacion","id_estado_radicado",new RegistroEstadoIniciallBuilder().ConstruirEstadoInicialRadicacion(solicitud,parametros,new(){Nombre_Plantilla_Radicado="plantilla_prueba",Tipo_Plantilla="PRUEBA"},55,1,1,"RAD-1").Campos.Select(c=>(c.Candidatos[0],c.Valor)));
                return fixture;
            }
            catch {await fixture.DisposeAsync();throw;}
        }

        internal async Task<AppResponses<RegistrarRadicacionEntranteResponseDto>> RadicarAsync(int radicador,int plantilla,bool requiereRespuesta=false,int moduloEnvio=3,int? areaResponsable=null)
        {
            var diagnostico=new DatabaseOperationDiagnostics();
            var solicitud=Solicitud(plantilla);
            if(areaResponsable is > 0) solicitud.Campos.Add(new(){NombreCampo="ID_AREA",Valor=areaResponsable.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)});
            var resultado=await new RegistrarRadicacionEntranteRepository(factory).RegistrarRadicacionEntranteConDiagnosticoAsync(solicitud,radicador,10,"DA","127.0.0.1",3,"RADICACION",
                new SystemPlantillaRadicado{id_Plantilla=plantilla,Nombre_Plantilla_Radicado="plantilla_prueba",Tipo_Plantilla="PRUEBA"},[],Parametros(),
                new TipoDocEntrante{id_Tipo_Doc_Entrante=302,Descripcion_Doc="PRUEBA",system_plantilla_radicado_id_plantilla=plantilla,util_tipo_modulo_envio=moduloEnvio,requiere_respuesta=requiereRespuesta?1:0,flow_tipo=0},diagnostico);
            for(var causa=diagnostico.Cause;causa!=null;causa=causa.InnerException)
                if(causa is MySqlException mysql)
                {
                    Diagnosticos.Enqueue(diagnostico.Operation+":"+mysql.Number);
                    if(mysql.Number==1213)
                    {
                        try
                        {
                            var informacion=(IDictionary<string,object>)await Db.QuerySingleAsync("SHOW ENGINE INNODB STATUS");
                            var texto=(string)informacion["Status"];
                            var seccion=System.Text.RegularExpressions.Regex.Match(texto,"LATEST DETECTED DEADLOCK([\\s\\S]*?)TRANSACTIONS").Value;
                            if(seccion.Contains(nombre,StringComparison.Ordinal))
                            {
                                var recursos=System.Text.RegularExpressions.Regex.Matches(seccion,@"index `([^`]+)` of table `[^`]+`\.`([^`]+)`[^\r\n]*lock_mode ([^\r\n]+)")
                                    .Select(m=>m.Groups[2].Value+":"+m.Groups[1].Value+":"+m.Groups[3].Value);
                                Diagnosticos.Enqueue("recursos="+string.Join("/",recursos));
                                var consultas=seccion.Split('\n').Where(l=>l.TrimStart().StartsWith("SELECT",StringComparison.Ordinal)||l.TrimStart().StartsWith("UPDATE",StringComparison.Ordinal)||l.TrimStart().StartsWith("INSERT",StringComparison.Ordinal))
                                    .Select(l=>System.Text.RegularExpressions.Regex.Replace(l,"'[^']*'","?"));
                                Diagnosticos.Enqueue("operaciones="+string.Join("/",consultas));
                            }
                        }
                        catch {Diagnosticos.Enqueue("reporte-de-bloqueo-no-disponible");}
                    }
                }
            return resultado;
        }
        internal Task PrepararVinculoAsync(string radicado)=>Db.ExecuteAsync("UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=2; INSERT INTO ra_respuesta_radicado(RADICADO) VALUES(@radicado)",new{radicado});
        internal Task<AppResponses<bool>> VincularAsync(long estado,string radicado,long tarea)=>new RaRadEstadosModuloRadicacionR(Mock.Of<MiApp.Repository.DataAccess.IDapperCrudEngine>(),factory).ActualizaVinculosWorkflowRadicacion("DA",estado,radicado,0,9,tarea);
        internal Task<AppResponses<bool>> VincularConDiagnosticoAsync(long estado,string radicado,long tarea,DatabaseOperationDiagnostics diagnostico)=>new RaRadEstadosModuloRadicacionR(Mock.Of<MiApp.Repository.DataAccess.IDapperCrudEngine>(),factory).ConfirmarVinculoWorkflowRadicacionAsync("DA",estado,radicado,0,9,tarea,diagnostico);
        internal Task<AppResponses<int>> TomarAsync(long estado,int radicador,int plantilla)
            =>new TomarRadicadoPendienteRepository(Mock.Of<MiApp.Repository.DataAccess.IDapperCrudEngine>(),factory).TomaPendiente(estado,plantilla,radicador,null,"DA");
        internal Task InsertarPendienteAsync(long estado,int radicador,int plantilla)=>Db.ExecuteAsync("""
            INSERT INTO ra_rad_estados_modulo_radicacion(id_estado_radicado,system_plantilla_radicado_id_Plantilla,id_usuario_radicado,estado,id_tarea_workflow)
            VALUES(@estado,@plantilla,@radicador,1,777)
            """,new{estado,plantilla,radicador});

        private static RegistrarRadicacionEntranteRequestDto Solicitud(int plantilla)=>new()
        {IdPlantilla=plantilla,TipoRadicado=new(){IdTipoRadicado=1,TipoRadicacion="EXTERNA"},TipoPlantillaRadicado=new(){IdTipoPlantillaRdicado=1},Tipo_tramite=new(){tipo_doc_entrante=302},Remitente=new(){Nombre="PRUEBA"},Destinatario=new(){id_Remit_Dest_Int=33}};
        private static ParametrosRadicadosDto Parametros()=>new(){TipoDocEntrante=new(){IdTipoDocEntrante=302,RequiereRespuesta=0,FlowTipo=0},RemitDestInterno=new(){Login_Usuario="prueba"}};
        private static async Task CrearTablaAsync(MySqlConnection db,string tabla,string identidad,IEnumerable<(string Campo,object? Valor)> campos)
        {
            var columnas=campos.GroupBy(c=>c.Campo,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).Where(c=>!string.Equals(c.Campo,identidad,StringComparison.OrdinalIgnoreCase));
            var definiciones=columnas.Select(c=>$"`{c.Campo}` "+(c.Valor is DateTime?"DATETIME NULL":c.Valor is int or long or uint?"BIGINT NULL":"TEXT NULL"));
            await db.ExecuteAsync($"CREATE TABLE `{tabla}` (`{identidad}` BIGINT PRIMARY KEY AUTO_INCREMENT,"+string.Join(",",definiciones)+") ENGINE=InnoDB");
        }
        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync();
            if(!System.Text.RegularExpressions.Regex.IsMatch(nombre,"^scrum485_activos_[a-f0-9]{32}$"))throw new InvalidOperationException("Limpieza fuera del fixture propio rechazada.");
            await using var conexion=new MySqlConnection(administracion);await conexion.OpenAsync();await conexion.ExecuteAsync($"DROP DATABASE `{nombre}`");
        }
    }

    private sealed class FabricaLocal(string conexion) : IDbConnectionFactory
    {
        public IDbConnection GetOpenConnection(string? alias=null){var db=new MySqlConnection(conexion);db.Open();return db;}
        public async Task<IDbConnection> GetOpenConnectionAsync(string? alias=null){var db=new MySqlConnection(conexion);await db.OpenAsync();return db;}
        public string ProviderBsd()=>"MySQL";
        public IEnumerable<string> GetAvailableAliases()=>["DA"];
    }
}

