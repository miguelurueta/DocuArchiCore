using Dapper;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [BaseLocalRadicacionFact]
    public async Task ModalidadCombinadaSql_ConservaExpedienteYReferenciasYRevierteFalloQ04()
    {
        foreach (var provocarFallo in new[] { false, true })
        {
            await using var sql = await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
            var primero = await sql.RadicarAsync(99, 100);
            var segundo = await sql.RadicarAsync(98, 100);
            Assert.True(primero.success); Assert.True(segundo.success);
            var fx = await PrepararServicioRelacionadoSqlAsync(sql);
            if (provocarFallo)
                await sql.Db.ExecuteAsync("ALTER TABLE ra_entr_relacion_radicados ADD UNIQUE KEY solo_un_hijo(ID_RADICADO_PLANTILLA_PADRE)");
            var request = BuildRequest();
            request.expedienteRelacionado = new() { idExpediente = 90 };
            request.radicadoRelacionados = [new() { consecutivoRelacionadohijo = primero.data.ConsecutivoRadicado },
                new() { consecutivoRelacionadohijo = segundo.data.ConsecutivoRadicado },
                new() { consecutivoRelacionadohijo = primero.data.ConsecutivoRadicado }];

            var resultado = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);

            Assert.Equal(!provocarFallo, resultado.success);
            var cantidadEsperada = provocarFallo ? 2 : 3;
            Assert.Equal(cantidadEsperada, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba"));
            Assert.Equal(cantidadEsperada, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_registro_general_radicacion"));
            Assert.Equal(cantidadEsperada, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion"));
            Assert.Equal(cantidadEsperada, await sql.Db.ExecuteScalarAsync<int>("SELECT Consecutivo_Rad FROM system_plantilla_consecutivo_radicado"));
            Assert.Equal(provocarFallo ? 0 : 2, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_entr_relacion_radicados"));
            Assert.Equal(provocarFallo ? 0 : 1, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM plantilla_prueba WHERE id_Expediente=90 AND Expediente='EXP-90' AND Tipo_radicado_plantilla=3"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_respuesta_radicado"));
            Assert.Equal(0, await sql.Db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_respuesta_radicado"));
        }
    }
}
