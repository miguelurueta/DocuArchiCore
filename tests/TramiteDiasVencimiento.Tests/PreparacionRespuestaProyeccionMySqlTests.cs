using Dapper;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class PreparacionRespuestaProyeccionMySqlTests
{
    [BaseLocalRadicacionFact]
    public async Task Contexto_ProyectaResponsableComoPropietarioSinEscribirLaColumnaOriginal()
    {
        await using var fixture = await AltaRadicacionActivoUnicoMySqlTests.Fixture.CrearAsync();
        await fixture.Db.ExecuteAsync("""
            ALTER TABLE ra_respuesta_radicado ADD ID_IMAGEN_RESPUESTA BIGINT NULL, ADD UPDATED_AT DATETIME NULL;
            INSERT INTO ra_respuesta_radicado
                (ID_RESPUESTA_RADICADO,ID_REMIT_DEST_INT,id_usuario_gestion_propietario,ID_AREA,
                 ID_TAREA_WF,ID_RUTA_WF,system_plantilla_radicado_id_plantilla,RADICADO,FECHA_VENCE)
            VALUES (1,33,10,12,7,9,100,'SCRUM499-PROYECCION','2099-01-01 00:00:00');
            """);
        var repository = new PreparacionRespuestaRepository(new DapperCrudEngine(fixture.Fabrica));

        foreach (var original in new int?[] { null, 0, 10, 33 })
        {
            await fixture.Db.ExecuteAsync("UPDATE ra_respuesta_radicado SET id_usuario_gestion_propietario=@original WHERE ID_RESPUESTA_RADICADO=1", new { original });
            var contexto = await repository.Contexto(1, "DA", default);

            Assert.NotNull(contexto);
            Assert.Equal(33, contexto.IdResponsable);
            Assert.Equal(33, contexto.IdPropietario);
            Assert.Equal(12, contexto.IdArea);
            Assert.Equal(7, contexto.IdTarea);
            Assert.Equal(9, contexto.IdRuta);
            Assert.Equal("SCRUM499-PROYECCION", contexto.Radicado);
            Assert.Equal(original, await fixture.Db.ExecuteScalarAsync<int?>(
                "SELECT id_usuario_gestion_propietario FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=1"));
        }
    }
}
