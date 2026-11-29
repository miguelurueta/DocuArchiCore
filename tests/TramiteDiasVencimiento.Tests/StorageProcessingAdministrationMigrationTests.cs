using Dapper;
using MySql.Data.MySqlClient;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrationMigrationTests
{
    [StorageProcessingMySqlFact]
    public async Task Migracion_aditiva_coincide_con_modelo_en_mysql51_sin_cambiar_politicas()
    {
        await using var db = await DispatchDb.Create();
        using var connection = new MySqlConnection(db.Connection);
        await connection.OpenAsync();
        Assert.StartsWith("5.1.", await connection.ExecuteScalarAsync<string>("SELECT VERSION()"));
        var policyBefore = await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_policy");
        await AplicarMigracion(db);
        var columns = (await connection.QueryAsync<string>("""
            SELECT COLUMN_NAME FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation'
            """)).OrderBy(x => x).ToArray();
        var expected = typeof(StorageProcessingAdministrativeOperation).GetProperties()
            .Select(p => StorageProcessingStore.Column(p.Name)).OrderBy(x => x).ToArray();
        Assert.Equal(expected, columns);
        Assert.Equal(policyBefore, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_policy"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
        Assert.Equal("InnoDB", await connection.ExecuteScalarAsync<string>("""
            SELECT ENGINE FROM information_schema.TABLES
            WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation'
            """));
        Assert.Equal("SCRUM-453:v1:admin_operation", await connection.ExecuteScalarAsync<string>("""
            SELECT TABLE_COMMENT FROM information_schema.TABLES
            WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation'
            """));
    }

    [StorageProcessingMySqlFact]
    public async Task Indices_impiden_doble_identidad_y_la_migracion_no_oculta_colision()
    {
        await using var db = await DispatchDb.Create();
        await AplicarMigracion(db);
        await InsertarOperacion(db, new string('a', 32), new string('b', 64));
        var sameKey = await Assert.ThrowsAsync<MySqlException>(() => InsertarOperacion(db, new string('c', 32), new string('b', 64)));
        var sameId = await Assert.ThrowsAsync<MySqlException>(() => InsertarOperacion(db, new string('a', 32), new string('d', 64)));
        Assert.Equal(1062, sameKey.Number);
        Assert.Equal(1062, sameId.Number);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
        var collision = await Assert.ThrowsAsync<MySqlException>(() => AplicarMigracion(db));
        Assert.Equal(1050, collision.Number);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Referencia_backfill_no_permite_huerfanos_ni_borrar_ejecucion_referenciada()
    {
        await using var db = await DispatchDb.Create();
        await AplicarMigracion(db);
        var admitted = await db.Admit(1);
        Assert.Equal("G", admitted.Identity.Cabinet);
        await db.Execute("CREATE TABLE G (ID BIGINT UNSIGNED NOT NULL PRIMARY KEY) ENGINE=InnoDB");
        await db.Execute("INSERT INTO G(ID) VALUES(1)");
        var backfills = new StorageProcessingBackfillRepository(db.Store, db.Intents);
        var backfill = await backfills.StartAsync(admitted.Identity, "migration-backfill", 25, 1, "migration-backfill");
        var orphan = await Assert.ThrowsAsync<MySqlException>(() => InsertarOperacion(db, new string('a', 32), new string('b', 64), backfill.Id + 999));
        Assert.Equal(1452, orphan.Number);
        await InsertarOperacion(db, new string('a', 32), new string('b', 64), backfill.Id);
        var deletion = await Assert.ThrowsAsync<MySqlException>(() => db.Execute("DELETE FROM ra_docproc_storage_backfill WHERE id=@id", new { id = backfill.Id }));
        Assert.Equal(1451, deletion.Number);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    private static async Task AplicarMigracion(DispatchDb db)
    {
        var script = Path.Combine(AppContext.BaseDirectory,
            "Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql");
        var sql = string.Join("\n", (await File.ReadAllLinesAsync(script)).Where(line => !line.TrimStart().StartsWith("--")));
        foreach (var statement in sql.Split(';').Where(s => !string.IsNullOrWhiteSpace(s))) await db.Execute(statement);
    }

    private static Task InsertarOperacion(DispatchDb db, string operationId, string key, long? backfillId = null) =>
        db.Execute("""
            INSERT INTO ra_docproc_storage_admin_operation
            (operation_id,operation_key,canonical_request,scope_key,cabinet,kind,
             backfill_id,expected_revision,status,actor_id,request_id,created_at)
            VALUES (@operationId,@key,'canonical-test','dispatch-test','GAB_TEST','backfill',
                    @backfillId,1,'accepted',1,'migration-test',UTC_TIMESTAMP())
            """, new { operationId, key, backfillId });
}
