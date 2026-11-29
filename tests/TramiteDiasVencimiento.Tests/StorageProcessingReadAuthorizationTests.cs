using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingReadAuthorizationTests
{
    [StorageProcessingMySqlFact]
    public async Task Permiso_usuario_y_existencia_se_revocan_sin_cache_en_lector_nuevo_e_historico()
    {
        await using var db = await PrepararBaseAsync();
        var (current, legacy) = Lectores(db);
        Assert.True(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.True(await legacy.CanReadAsync(42, "G", 1, "da"));
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 999, "da"));
        await db.Execute("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0");
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.False(await legacy.CanReadAsync(42, "G", 1, "da"));
        Assert.Null(await current.ConsultarGabineteVisibleAsync("da", 42, "G"));
    }

    [StorageProcessingMySqlFact]
    public async Task Grupo_tiene_precedencia_y_solo_ausencia_de_fila_permite_fallback_usuario()
    {
        await using var db = await PrepararBaseAsync();
        var (current, legacy) = Lectores(db);
        await db.Execute("INSERT INTO relacion_usu_grup VALUES(42,7)");
        await db.Execute("INSERT INTO permisos_grupos_gabinetes VALUES(7,'G',0)");
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.False(await legacy.CanReadAsync(42, "G", 1, "da"));
        await db.Execute("DELETE FROM permisos_grupos_gabinetes");
        Assert.True(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.True(await legacy.CanReadAsync(42, "G", 1, "da"));
        await db.Execute("INSERT INTO permisos_grupos_gabinetes VALUES(7,'G',1)");
        await db.Execute("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0");
        Assert.True(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.True(await legacy.CanReadAsync(42, "G", 1, "da"));
    }

    [StorageProcessingMySqlFact]
    public async Task Grupos_o_permisos_ambiguos_no_fabrican_concesion()
    {
        await using var db = await PrepararBaseAsync();
        var (current, legacy) = Lectores(db);
        await db.Execute("INSERT INTO relacion_usu_grup VALUES(42,7),(42,8)");
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.False(await legacy.CanReadAsync(42, "G", 1, "da"));
        await db.Execute("DELETE FROM relacion_usu_grup");
        await db.Execute("INSERT INTO permisos_usuarios_gabinetes VALUES(42,'G',1)");
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.False(await legacy.CanReadAsync(42, "G", 1, "da"));
    }

    [StorageProcessingMySqlFact]
    public async Task Mismo_documento_en_dos_bases_no_transfiere_permiso_y_entradas_invalidas_denegan()
    {
        await using var first = await PrepararBaseAsync();
        await using var second = await PrepararBaseAsync();
        await second.Execute("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0");
        var factory = new AgentContext430Fixture.LocalFactory(new() { ["da"] = first.Connection, ["other"] = second.Connection });
        var current = new StorageProcessingReadAuthorizationRepository(new DapperCrudEngine(factory), factory);
        Assert.True(await current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 1, "other"));
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G;DROP", 1, "da"));
        Assert.False(await current.PuedeLeerDocumentoAsync(0, "G", 1, "da"));
        Assert.False(await current.PuedeLeerDocumentoAsync(42, "G", 0, "da"));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => current.PuedeLeerDocumentoAsync(42, "G", 1, "unconfigured"));
    }

    [StorageProcessingMySqlFact]
    public async Task Fallo_de_datos_preserva_causa_y_contrato_historico()
    {
        await using var db = await PrepararBaseAsync();
        var (current, legacy) = Lectores(db);
        await db.Execute("DROP TABLE permisos_usuarios_gabinetes");
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => current.PuedeLeerDocumentoAsync(42, "G", 1, "da"));
        Assert.Equal("STORAGE_PROCESSING_AUTHORIZATION_FAILED", error.Code);
        Assert.NotNull(error.InnerException);
        var previous = await Assert.ThrowsAsync<AgentContextRepositoryFailure>(() => legacy.CanReadAsync(42, "G", 1, "da"));
        Assert.Equal("read-evidence", previous.Operation);
        Assert.NotNull(previous.InnerException);
    }

    [Fact]
    public void Constructor_historico_de_dos_argumentos_sigue_existiendo()
    {
        Assert.NotNull(typeof(AgentContextEvidenceRepository).GetConstructor([typeof(IDapperCrudEngine), typeof(IDbConnectionFactory)]));
        Assert.NotNull(typeof(AgentContextEvidenceRepository).GetConstructor([typeof(IDapperCrudEngine), typeof(IDbConnectionFactory), typeof(IStorageProcessingReadAuthorizationRepository)]));
    }

    private static (StorageProcessingReadAuthorizationRepository Current, AgentContextEvidenceRepository Legacy) Lectores(DispatchDb db)
    {
        var factory = new AgentContext430Fixture.LocalFactory(new() { ["da"] = db.Connection });
        var engine = new DapperCrudEngine(factory);
        return (new(engine, factory), new(engine, factory));
    }

    private static async Task<DispatchDb> PrepararBaseAsync()
    {
        var db = await DispatchDb.Create();
        try
        {
            foreach (var sql in new[]
            {
                "CREATE TABLE system1rut (gabinete VARCHAR(80),tipo_rut INT,est_rut INT) ENGINE=InnoDB",
                "CREATE TABLE relacion_usu_grup (USUARIOS_DA_Clave_Usuario BIGINT,GRUPOS_DA_Clave_Grupo INT) ENGINE=InnoDB",
                "CREATE TABLE permisos_grupos_gabinetes (GRUPOS_DA_Clave_Grupo INT,NOMBRE_GABINETE VARCHAR(80),CONSULTA_IMAGEN INT) ENGINE=InnoDB",
                "CREATE TABLE permisos_usuarios_gabinetes (USUARIOS_DA_Clave_Usuario BIGINT,NOMBRE_GABINETE VARCHAR(80),CONSULTA_IMAGEN INT) ENGINE=InnoDB",
                "CREATE TABLE G (ID BIGINT PRIMARY KEY) ENGINE=InnoDB",
                "INSERT INTO system1rut VALUES('G',1,1)",
                "INSERT INTO permisos_usuarios_gabinetes VALUES(42,'G',1)",
                "INSERT INTO G VALUES(1)"
            }) await db.Execute(sql);
            return db;
        }
        catch { await db.DisposeAsync(); throw; }
    }
}
