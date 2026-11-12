using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Http;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [BaseLocalRadicacionFact]
    public async Task ExpedienteSqlRealExigePoliticaBackendYConservaPersistenciaCanonica()
    {
        var casos = new[] { ("required", 1, 0, false, "REQUIRED"), ("optional-empty", 0, 0, true, ""),
            ("valid-required", 1, 90, true, ""), ("valid-optional", 0, 90, true, ""),
            ("inactive", 0, 91, false, "NOT_AVAILABLE"), ("missing", 0, 9999, false, "NOT_FOUND"),
            ("invalid", 0, -1, false, "INVALID"), ("query-failed", 1, 90, false, "QUERY_FAILED") };
        foreach (var (caso, obligatorio, id, exito, motivo) in casos)
        {
            await using var sql = await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
            var fx = await PrepararFixtureConSqlExpedienteAsync(sql, obligatorio);
            if (caso == "query-failed") await sql.Db.ExecuteAsync("ALTER TABLE expediente_archivo DROP COLUMN CODIGO_UNICO");
            var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = id, Expediente = id > 0 ? "codigo-cliente-manipulado" : "" };
            var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { TraceIdentifier = "expediente-sql-" + caso } };
            var respuesta = await CrearServicioConContexto(fx, accessor: accessor).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
            Assert.Equal(exito, respuesta.success);
            Assert.Equal(exito ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
            Assert.Equal(exito ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
            Assert.Equal(exito ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_registro_general_radicacion"));
            Assert.Equal(exito ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_respuesta_radicado"));
            if (exito)
            {
                Assert.Equal(id, await sql.Db.ExecuteScalarAsync<int>("SELECT id_Expediente FROM plantilla_prueba"));
                if (id > 0) Assert.Equal("EXP-90", await sql.Db.ExecuteScalarAsync<string>("SELECT Expediente FROM plantilla_prueba"));
                Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT estado FROM ra_rad_estados_modulo_radicacion"));
                Assert.Equal(7, await sql.Db.ExecuteScalarAsync<int>("SELECT Flag_Flow FROM plantilla_prueba"));
            }
            else Assert.Equal("RADICACION_EXPEDIENTE_" + motivo, Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
            if (caso == "query-failed")
            {
                var d = Assert.IsType<DatabaseOperationDiagnostics>(accessor.HttpContext.Items["RadicacionExpedienteDiagnostico"]);
                Assert.Equal(1054, Assert.IsType<MySqlException>(d.Cause).Number);
                Assert.DoesNotContain("CODIGO_UNICO", JsonSerializer.Serialize(respuesta));
            }
        }
    }

    [BaseLocalRadicacionFact]
    public async Task ExpedienteHttpProductionConSqlRealRechazaSinAltaYPersisteSeleccionValida()
    {
        foreach (var id in new[] { 0, 90, 91 })
        {
            await using var sql = await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
            var fx = await PrepararFixtureConSqlExpedienteAsync(sql, 1);
            var (app, cliente, logs) = await IniciarHostPropietario(fx); await using var lifetime = app; using var http = cliente;
            var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = id, Expediente = id > 0 ? "cliente-no-canonico" : "" };
            using var response = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", request);
            var expedienteActivo = id == 90;
            Assert.Equal(expedienteActivo ? HttpStatusCode.OK : HttpStatusCode.BadRequest, response.StatusCode);
            foreach (var tabla in new[] { "plantilla_prueba", "ra_registro_general_radicacion", "ra_rad_estados_modulo_radicacion" })
                Assert.Equal(expedienteActivo ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM {tabla}"));
            Assert.Equal(expedienteActivo ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
            Assert.Equal(expedienteActivo ? 1 : 0, await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_respuesta_radicado"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT ESTADO_EXPEDIENTE FROM expediente_archivo WHERE ID_EXPEDIENTE=91"));
            Assert.Equal("EXP-91", await sql.Db.ExecuteScalarAsync<string>("SELECT CODIGO_UNICO FROM expediente_archivo WHERE ID_EXPEDIENTE=91"));
            if (!expedienteActivo)
            {
                using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var raiz = body.RootElement;
                var codigoEsperado = id == 0 ? "RADICACION_EXPEDIENTE_REQUIRED" : "RADICACION_EXPEDIENTE_NOT_AVAILABLE";
                Assert.False(raiz.GetProperty("success").GetBoolean());
                Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
                Assert.Equal(codigoEsperado, raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
                Assert.Equal(raiz.GetProperty("message").GetString(), raiz.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
                var evento = Assert.Single(logs.Entries);
                Assert.Equal(raiz.GetProperty("meta").GetProperty("RequestId").GetString(), evento.Fields["RequestId"]);
                Assert.Equal(codigoEsperado, evento.Fields["ErrorCode"]);
                Assert.Equal("validation", raiz.GetProperty("meta").GetProperty("Metadata").GetProperty("Stage").GetString());
                Assert.DoesNotContain("cliente-no-canonico", body.RootElement.GetRawText());
            }
            else Assert.Equal("EXP-90", await sql.Db.ExecuteScalarAsync<string>("SELECT Expediente FROM plantilla_prueba"));
        }
    }

    private static async Task<Fixture> PrepararFixtureConSqlExpedienteAsync(AltaRadicacionActivoUnicoMySqlTests.Fixture sql, int obligatorio)
    {
        await sql.Db.ExecuteAsync("ALTER TABLE tipo_doc_entrante ADD COLUMN obliga_exp_radicado INT NOT NULL DEFAULT 0");
        await sql.Db.ExecuteAsync("UPDATE tipo_doc_entrante SET obliga_exp_radicado=@obligatorio", new { obligatorio });
        await sql.Db.ExecuteAsync("CREATE TABLE expediente_archivo(ID_EXPEDIENTE INT PRIMARY KEY,CODIGO_UNICO VARCHAR(100),ESTADO_EXPEDIENTE INT) ENGINE=InnoDB; INSERT INTO expediente_archivo VALUES(90,'EXP-90',1),(91,'EXP-91',0)");
        var fx = PrepararFixtureExpediente(obligatorio, 3); var engine = new DapperCrudEngine(sql.Fabrica);
        var tipos = new TipoDocEntranteR(engine);
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA")).Returns(() => tipos.SolicitaEstructuraTipoDoEntrante(302, "DA"));
        fx.PlantillaRepo.Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado> { success = true, data = new() { id_Plantilla = 100, Nombre_Plantilla_Radicado = "plantilla_prueba", Tipo_Plantilla = "PRUEBA" } });
        fx.RepositorioConDiagnostico = new RegistrarRadicacionEntranteRepository(sql.Fabrica);
        fx.RepositorioExpediente = new ExpedienteRepository(engine);
        return fx;
    }
}
