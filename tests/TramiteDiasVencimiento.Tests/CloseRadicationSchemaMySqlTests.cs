using Dapper;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

/// <summary>Validates the approved DDL on a disposable database, not the close API.</summary>
public sealed class CloseRadicationSchemaMySqlTests
{
    [DockerRequiredFact]
    public async Task ApprovedDdl_CanRunTwice_EnforcesIntentAndAuditUniqueness_AndRollsBack()
    {
        await using var container = new MySqlBuilder().WithImage("mysql:5.7")
            .WithDatabase("scrum422_schema").WithUsername("root")
            .WithPassword("isolated-test-only").Build();
        await container.StartAsync();
        await using var connection = new MySqlConnection(container.GetConnectionString());
        await connection.OpenAsync();
        var ddl = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,
            "Database", "CloseRadication", "schema.sql"));
        await connection.ExecuteAsync(ddl);
        await connection.ExecuteAsync(ddl);

        var engines = (await connection.QueryAsync<string>("""
            SELECT ENGINE FROM information_schema.TABLES
            WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN
                ('ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')
            """)).ToArray();
        Assert.Equal(2, engines.Length);
        Assert.All(engines, engine => Assert.Equal("InnoDB", engine));
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("""
            SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE
            WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_cierre_radicacion_auditoria'
              AND COLUMN_NAME='id_cierre_idempotencia'
              AND REFERENCED_TABLE_NAME='ra_cierre_radicacion_idempotencia'
              AND REFERENCED_COLUMN_NAME='id_cierre_idempotencia'
            """));

        const string reserve = """
            INSERT INTO ra_cierre_radicacion_idempotencia
                (id_estado_radicado,id_usuario_gestion,operacion,client_request_id,payload_hash,
                 estado,fecha_creacion,fecha_actualizacion)
            VALUES (1,1,'CLOSE_RADICATION',@Key,@Hash,'RESERVED',UTC_TIMESTAMP(),UTC_TIMESTAMP())
            """;
        const string audit = """
            INSERT INTO ra_cierre_radicacion_auditoria
                (id_cierre_idempotencia,id_estado_radicado,estado_anterior,estado_nuevo,
                 id_usuario_gestion,id_usuario_radicacion,operacion,policy_version,request_id,
                 client_request_id,payload_hash,codigo_resultado,ip_transaccion,fecha_evento_utc)
            VALUES (@Id,1,0,2,1,1,'CLOSE_RADICATION','1.0','isolated-request',
                    @Key,@Hash,'OK','127.0.0.1',UTC_TIMESTAMP())
            """;
        var parameters = new { Key = "isolated-schema-intent", Hash = new string('a', 64) };
        await using (var transaction = await connection.BeginTransactionAsync())
        {
            await connection.ExecuteAsync(reserve, parameters, transaction);
            var id = await connection.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()", transaction: transaction);
            var duplicateIntent = await Assert.ThrowsAsync<MySqlException>(() =>
                connection.ExecuteAsync(reserve, parameters, transaction));
            Assert.Equal(1062, duplicateIntent.Number);

            var auditParameters = new { Id = id, parameters.Key, parameters.Hash };
            await connection.ExecuteAsync(audit, auditParameters, transaction);
            var duplicateAudit = await Assert.ThrowsAsync<MySqlException>(() =>
                connection.ExecuteAsync(audit, auditParameters, transaction));
            Assert.Equal(1062, duplicateAudit.Number);
            await transaction.RollbackAsync();
        }

        Assert.Equal(0, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM ra_cierre_radicacion_idempotencia"));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM ra_cierre_radicacion_auditoria"));
        var orphan = await Assert.ThrowsAsync<MySqlException>(() => connection.ExecuteAsync(audit,
            new { Id = 999L, parameters.Key, parameters.Hash }));
        Assert.Equal(1452, orphan.Number);

        // Reproduce the three differences actually observed in the configured
        // database. Exercise the proposed DDL only in this disposable container.
        await connection.ExecuteAsync("""
            ALTER TABLE ra_cierre_radicacion_idempotencia
              ADD COLUMN fecha_expiracion DATETIME NOT NULL,
              ADD INDEX IX_ra_cierre_idem_expiracion (estado,fecha_expiracion);
            ALTER TABLE ra_cierre_radicacion_auditoria ADD COLUMN detalle LONGTEXT NULL;
            """);
        await connection.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(
            AppContext.BaseDirectory, "Database", "CloseRadication", "align-schema.sql")));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>("""
            SELECT COUNT(*) FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA=DATABASE()
              AND TABLE_NAME IN ('ra_cierre_radicacion_idempotencia','ra_cierre_radicacion_auditoria')
              AND COLUMN_NAME IN ('fecha_expiracion','detalle')
            """));
        // A canonical reservation now works without an expiration value.
        await connection.ExecuteAsync(reserve, parameters);
        var alignedId = await connection.ExecuteScalarAsync<long>("SELECT LAST_INSERT_ID()");
        await connection.ExecuteAsync(audit, new { Id = alignedId, parameters.Key, parameters.Hash });
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM ra_cierre_radicacion_auditoria"));
        var alignedDuplicate = await Assert.ThrowsAsync<MySqlException>(() =>
            connection.ExecuteAsync(reserve, parameters));
        Assert.Equal(1062, alignedDuplicate.Number);
    }
}
