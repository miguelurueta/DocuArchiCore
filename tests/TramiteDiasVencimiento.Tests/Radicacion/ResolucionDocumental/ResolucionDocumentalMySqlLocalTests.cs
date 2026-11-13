using System.Data;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ResolucionDocumental;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;
using Xunit.Abstractions;

namespace TramiteDiasVencimiento.Tests.Radicacion.ResolucionDocumental;

public sealed class Scrum491MySqlLocalFactAttribute : FactAttribute
{
    public Scrum491MySqlLocalFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM491_LOCAL_MYSQL") != "1")
            Skip = "Requiere SCRUM491_LOCAL_MYSQL=1 y SCRUM491_LOCAL_API_ROOT; crea únicamente esquemas propios en MySQL local.";
    }
}

public sealed class ResolucionDocumentalMySqlLocalTests(ITestOutputHelper salida)
{
    [Scrum491MySqlLocalFact]
    public async Task TablasDistintasCompartidasHistoricoYAliasConDatosPersistidos()
    {
        await using var entorno = await EntornoResolucionMySql.CrearAsync();
        salida.WriteLine(entorno.DescripcionSegura);
        var repo = entorno.Repositorio;
        var diagnostico = new DatabaseOperationDiagnostics();
        var tabla = await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", diagnostico);
        var otraTabla = await repo.ConsultarTablaPlantillaRadicacionAsync(22, "DA", diagnostico);
        var compartida = await repo.ConsultarTablaPlantillaRadicacionAsync(55, "DA", diagnostico);
        Assert.True(tabla.EsCorrecto);
        Assert.Equal("rad_uno", tabla.Valor!.Tabla);
        Assert.Equal("rad_dos", otraTabla.Valor!.Tabla);
        Assert.Equal("rad_uno", compartida.Valor!.Tabla);
        Assert.False(compartida.Valor.Activa);
        var entrante = await repo.ConsultarIdentidadDocumentoRadicacionAsync("E-1", "DA", diagnostico, 11, 101);
        var historico = await repo.ConsultarIdentidadDocumentoRadicacionAsync("H-1", "DA", diagnostico, 55, 102);
        var otroAlias = await repo.ConsultarIdentidadDocumentoRadicacionAsync("E-1", "OTRA", diagnostico, 11, 101);
        Assert.True(entrante.EsCorrecto);
        Assert.True(historico.EsCorrecto);
        Assert.Equal(55, historico.Valor!.IdPlantilla);
        Assert.Equal("rad_uno", historico.Valor.Tabla);
        Assert.Equal("rad_otra", otroAlias.Valor!.Tabla);
        Assert.Equal(3, await entorno.ContarReferenciasAsync("DA"));
        using var conexionAjena = await entorno.Fabrica.GetOpenConnectionAsync("OTRA");
        var cruzada = await repo.ConsultarIdentidadDocumentoRadicacionAsync("E-1", "DA", new(), conexion: conexionAjena);
        Assert.Equal(MotivoResolucionDocumental.ContextoInvalido, cruzada.Motivo);
        Assert.Equal(ConnectionState.Open, conexionAjena.State);
        Assert.False(diagnostico.Failed);
        salida.WriteLine("Tablas distintas/compartida e histórico contrastados; alias DA/OTRA aislados; referencias conservadas=3.");
    }

    [Scrum491MySqlLocalFact]
    public async Task AusenciaAmbiguedadHuerfanaDiscrepanciaYIdsCruzadosSonDiferentes()
    {
        await using var entorno = await EntornoResolucionMySql.CrearAsync();
        var repo = entorno.Repositorio;
        async Task<MotivoResolucionDocumental> Consultar(string consecutivo, int? plantilla = null, long? documento = null)
            => (await repo.ConsultarIdentidadDocumentoRadicacionAsync(consecutivo, "DA", new(), plantilla, documento)).Motivo;
        Assert.Equal(MotivoResolucionDocumental.ReferenciaNoEncontrada, await Consultar("NO-EXISTE"));
        Assert.Equal(MotivoResolucionDocumental.IdentidadInconsistente, await Consultar("E-1", 22, 101));
        Assert.Equal(MotivoResolucionDocumental.IdentidadInconsistente, await Consultar("E-1", 11, 999));
        await entorno.EjecutarAsync("DA", "INSERT INTO ra_registro_general_radicacion VALUES(11,101,'rad_uno','E-1')");
        Assert.Equal(MotivoResolucionDocumental.ReferenciaAmbigua, await Consultar("E-1"));
        await entorno.EjecutarAsync("DA", "DELETE FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='E-1'; INSERT INTO ra_registro_general_radicacion VALUES(11,101,'rad_uno','E-1')");
        await entorno.EjecutarAsync("DA", "UPDATE ra_registro_general_radicacion SET Nombre_plantilla_radicado='rad_dos' WHERE Consecutivo_Rad='E-1'");
        Assert.Equal(MotivoResolucionDocumental.IdentidadInconsistente, await Consultar("E-1"));
        await entorno.EjecutarAsync("DA", "UPDATE ra_registro_general_radicacion SET Nombre_plantilla_radicado='rad_uno', id_Radicado_plantilla=999 WHERE Consecutivo_Rad='E-1'");
        Assert.Equal(MotivoResolucionDocumental.ReferenciaHuerfana, await Consultar("E-1"));
        await entorno.EjecutarAsync("DA", "UPDATE ra_registro_general_radicacion SET System_Plantilla_Radicado_id_Plantilla=999 WHERE Consecutivo_Rad='E-1'");
        Assert.Equal(MotivoResolucionDocumental.ReferenciaHuerfana, await Consultar("E-1"));
        salida.WriteLine("Ausencia, ambigüedad, huérfana, discrepancia e IDs cruzados verificados en esquemas propios.");
    }

    [Scrum491MySqlLocalFact]
    public async Task ConfiguracionInseguraYEsquemaIncompatibleNoTienenFallback()
    {
        await using var entorno = await EntornoResolucionMySql.CrearAsync();
        var repo = entorno.Repositorio;
        Assert.Equal(MotivoResolucionDocumental.PlantillaNoEncontrada,
            (await repo.ConsultarTablaPlantillaRadicacionAsync(999, "DA", new())).Motivo);
        await entorno.EjecutarAsync("DA", "UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='tabla;invalid' WHERE id_Plantilla=11");
        Assert.Equal(MotivoResolucionDocumental.TablaNoPermitida,
            (await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", new())).Motivo);
        await entorno.EjecutarAsync("DA", "UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='tabla_ausente' WHERE id_Plantilla=11");
        Assert.Equal(MotivoResolucionDocumental.EsquemaIncompatible,
            (await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", new())).Motivo);
        await entorno.EjecutarAsync("DA", "CREATE TABLE tabla_incompatible(id_Radicado INT); UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='tabla_incompatible' WHERE id_Plantilla=11");
        Assert.Equal(MotivoResolucionDocumental.EsquemaIncompatible,
            (await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", new())).Motivo);
        Assert.Equal(MotivoResolucionDocumental.ContextoInvalido,
            (await repo.ConsultarTablaPlantillaRadicacionAsync(11, "ALIAS_NO_CONFIGURADO", new())).Motivo);
    }

    [Scrum491MySqlLocalFact]
    public async Task TransaccionDelLlamadorNoSeConfirmaNiSeCierra()
    {
        await using var entorno = await EntornoResolucionMySql.CrearAsync();
        using var conexion = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        using var transaccion = conexion.BeginTransaction(IsolationLevel.RepeatableRead);
        var identidad = await entorno.Repositorio.ConsultarIdentidadDocumentoRadicacionAsync("E-1", "DA", new(),
            11, 101, conexion, transaccion, true);
        Assert.True(identidad.EsCorrecto);
        Assert.Equal(ConnectionState.Open, conexion.State);
        Assert.Same(conexion, transaccion.Connection);
        using var competidora = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        using var observadora = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        var idCompetidora = await competidora.ExecuteScalarAsync<long>("SELECT CONNECTION_ID()");
        var escrituraCompetidora = competidora.ExecuteAsync(
            "UPDATE rad_uno SET Consecutivo_Rad='E-1' WHERE id_Radicado=101", commandTimeout: 20);
        var bloqueoObservado = false;
        var filasCompetidora = 0;
        try
        {
            var limite = Stopwatch.StartNew();
            while (!escrituraCompetidora.IsCompleted && limite.Elapsed < TimeSpan.FromSeconds(10))
            {
                // El monitor puede contener SQL ajeno: se inspecciona en memoria y nunca se imprime.
                var monitor = await observadora.QuerySingleAsync("SHOW ENGINE INNODB STATUS");
                var estado = (string)monitor.Status;
                bloqueoObservado = estado.Split("---TRANSACTION").Any(segmento =>
                    segmento.Contains("LOCK WAIT", StringComparison.Ordinal) &&
                    Regex.IsMatch(segmento, @"MySQL thread id " + idCompetidora + @"\b"));
                if (bloqueoObservado) break;
                await Task.Delay(50);
            }
            await conexion.ExecuteAsync("UPDATE rad_uno SET Consecutivo_Rad='E-EDITADO' WHERE id_Radicado=101", transaction: transaccion);
        }
        finally
        {
            transaccion.Rollback();
            filasCompetidora = await escrituraCompetidora;
        }
        Assert.True(bloqueoObservado, "LOCK WAIT del thread competidor debe observarse antes del rollback del llamador.");
        Assert.Equal(1, filasCompetidora);
        Assert.Equal("E-1", await conexion.ExecuteScalarAsync<string>("SELECT Consecutivo_Rad FROM rad_uno WHERE id_Radicado=101"));
        Assert.Equal(3, await entorno.ContarReferenciasAsync("DA"));
        salida.WriteLine("Revalidación bloqueante real y rollback posterior del llamador preservados.");
    }

    [Scrum491MySqlLocalFact]
    public async Task MotorFallidoSinExcepcionConservaCausaNoDisponibleYRecursos()
    {
        await using var entorno = await EntornoResolucionMySql.CrearAsync();
        using var conexion = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        using var transaccion = conexion.BeginTransaction();
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(m => m.GetAllBeginTransAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>(), conexion, transaccion, false))
            .ReturnsAsync(new QueryResult<SystemPlantillaRadicado> { Success = false, ErrorCode = 500 });
        var repo = new ResolucionDocumentoRadicacionRepository(entorno.Fabrica, motor.Object, entorno.Configuracion);
        var captura = new DatabaseOperationDiagnostics();
        var resultado = await repo.ConsultarTablaPlantillaRadicacionAsync(11, "DA", captura, conexion, transaccion);
        Assert.Equal(MotivoResolucionDocumental.FalloConsulta, resultado.Motivo);
        Assert.True(captura.Failed);
        Assert.Null(captura.Cause);
        Assert.Equal(ConnectionState.Open, conexion.State);
        Assert.Same(conexion, transaccion.Connection);
        transaccion.Rollback();
    }

    [Scrum491MySqlLocalFact]
    public async Task SelectorRealPorDireccionReutilizadoSinEscriturasDocumentales()
    {
        await using var entorno = await EntornoResolucionMySql.CrearAsync();
        var servicio = new ResolucionDocumentoRadicacionService(entorno.Repositorio, entorno.Selector,
            NullLogger<ResolucionDocumentoRadicacionService>.Instance);
        var entrante = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Entrante, 27, "entrante");
        var saliente = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Saliente, 27, "saliente");
        Assert.Equal(11, entrante.data!.id_Plantilla);
        Assert.Equal(22, saliente.data!.id_Plantilla);
        using (var conexion = await entorno.Fabrica.GetOpenConnectionAsync("DA"))
        using (var transaccion = conexion.BeginTransaction())
        {
            var revalidada = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Entrante, 27,
                "revalidar", 11, conexion, transaccion);
            Assert.True(revalidada.success);
            Assert.Same(conexion, transaccion.Connection);
            transaccion.Rollback();
        }
        using (var conexion = await entorno.Fabrica.GetOpenConnectionAsync("OTRA"))
        using (var transaccion = conexion.BeginTransaction())
        {
            var cruzada = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Entrante, 27,
                "alias-ajeno", 11, conexion, transaccion);
            Assert.False(cruzada.success);
            Assert.Equal("DOCUMENTAL_CONTEXTO_INVALIDO", Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(cruzada.errors!)).Code);
            Assert.Same(conexion, transaccion.Connection);
            transaccion.Rollback();
        }
        await entorno.EjecutarAsync("DA", "INSERT INTO system_plantilla_radicado VALUES(12,'rad_uno','RADICACION ENTRANTE',1,0)");
        var invalida = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Entrante, 27, "duplicada");
        Assert.False(invalida.success);
        Assert.Equal("PLANTILLA_ACTIVAS_MULTIPLES", invalida.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("PLANTILLA_RADICACION_DEFAULT_NOT_FOUND", Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(invalida.errors!)).Code);
        Assert.Equal(3, await entorno.ContarReferenciasAsync("DA"));
        var casos = new (string Filas, string Codigo)[]
        {
            ("", "PLANTILLA_SIN_ACTIVA"),
            ("(11,'rad_uno','RADICACION ENTRANTE',0,1)", "PLANTILLA_SIN_ACTIVA"),
            ("(11,'rad_uno','RADICACION ENTRANTE',1,0)", "PLANTILLA_MARCA_INCOHERENTE"),
            ("(11,'rad_uno','RADICACION ENTRANTE',1,1),(12,'rad_dos','RADICACION ENTRANTE',1,1)", "PLANTILLA_ACTIVAS_MULTIPLES"),
            ("(11,'rad_uno','RADICACION ENTRANTE',1,0),(12,'rad_dos','RADICACION ENTRANTE',1,0)", "PLANTILLA_ACTIVAS_MULTIPLES")
        };
        foreach (var caso in casos)
        {
            await entorno.EjecutarAsync("DA", "DELETE FROM system_plantilla_radicado WHERE Tipo_Plantilla='RADICACION ENTRANTE'");
            if (caso.Filas.Length > 0) await entorno.EjecutarAsync("DA", "INSERT INTO system_plantilla_radicado VALUES" + caso.Filas);
            var rechazo = await servicio.ResolverPlantillaOperativaRadicacionAsync("DA", DireccionPlantillaRadicacion.Entrante, 27, "matriz-selector");
            Assert.False(rechazo.success);
            Assert.Equal(caso.Codigo, rechazo.meta!.Metadata!["TechnicalCode"]);
        }
        salida.WriteLine("Selector real: Entrante/Saliente y rechazo de duplicidad; la prueba Saliente es interna, no flujo productivo.");
    }
}

internal sealed class EntornoResolucionMySql : IAsyncDisposable
{
    private readonly string _administrativa;
    private readonly string _identificador = Guid.NewGuid().ToString("N")[..12];
    private readonly Dictionary<string, string> _esquemas = new();
    private readonly List<string> _creados = [];
    public IDbConnectionFactory Fabrica { get; private set; } = null!;
    public ISystemPlantillaRadicadoR Selector { get; private set; } = null!;
    public IResolucionDocumentoRadicacionRepository Repositorio { get; private set; } = null!;
    public string DescripcionSegura { get; private set; } = "";
    public IConfiguration Configuracion { get; private set; } = null!;

    private EntornoResolucionMySql(string conexion)
    {
        var opciones = new MySqlConnectionStringBuilder(conexion);
        if (!new[] { "localhost", "127.0.0.1", "::1", Environment.MachineName }.Contains(opciones.Server, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("SCRUM491_MYSQL_LOCAL_REQUIRED");
        opciones.Database = "";
        opciones.Pooling = false;
        opciones.ConnectionTimeout = 5;
        _administrativa = opciones.ConnectionString;
    }

    public static string LeerConexionLocal()
    {
        var raiz = Environment.GetEnvironmentVariable("SCRUM491_LOCAL_API_ROOT");
        if (string.IsNullOrWhiteSpace(raiz)) throw new InvalidOperationException("SCRUM491_LOCAL_API_ROOT_REQUIRED");
        string? conexion = null;
        foreach (var nombre in new[] { "appsettings.json", "appsettings.Development.json" })
        {
            var archivo = Path.Combine(raiz, nombre);
            if (!File.Exists(archivo)) continue;
            using var json = JsonDocument.Parse(File.ReadAllText(archivo), new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            if (json.RootElement.TryGetProperty("ConnectionStrings", out var conexiones))
                foreach (var item in conexiones.EnumerateObject())
                    if (item.Name.Equals("MySqlConnection_DA", StringComparison.OrdinalIgnoreCase)) conexion = item.Value.GetString();
        }
        return conexion ?? throw new InvalidOperationException("SCRUM491_LOCAL_CONNECTION_REQUIRED");
    }

    public static async Task<EntornoResolucionMySql> CrearAsync()
    {
        var entorno = new EntornoResolucionMySql(LeerConexionLocal());
        try { await entorno.InicializarAsync(); return entorno; }
        catch (Exception causa)
        {
            await entorno.DisposeAsync();
            throw new InvalidOperationException("SCRUM491_FIXTURE_PREPARE_FAILED_" + (causa is MySqlException mysql ? mysql.Number : 0));
        }
    }

    private async Task InicializarAsync()
    {
        using var administrativa = new MySqlConnection(_administrativa);
        await administrativa.OpenAsync();
        var version = await administrativa.ExecuteScalarAsync<string>("SELECT VERSION()");
        var configuracion = new Dictionary<string, string?> { ["DbEngine"] = "mysql" };
        foreach (var alias in new[] { "DA", "OTRA" })
        {
            var esquema = "scrum491_" + alias.ToLowerInvariant() + "_" + _identificador;
            _esquemas[alias] = esquema;
            await administrativa.ExecuteAsync("CREATE DATABASE `" + esquema + "` CHARACTER SET utf8 COLLATE utf8_bin");
            _creados.Add(esquema);
            configuracion["ConnectionStrings:MySqlConnection_" + alias] = new MySqlConnectionStringBuilder(_administrativa) { Database = esquema }.ConnectionString;
        }
        Configuracion = new ConfigurationBuilder().AddInMemoryCollection(configuracion).Build();
        Fabrica = new DbConnectionFactoryImpl(Configuracion);
        var motor = new DapperCrudEngine(Fabrica);
        Selector = new SystemPlantillaRadicadoR(motor);
        Repositorio = new ResolucionDocumentoRadicacionRepository(Fabrica, motor, Configuracion);
        foreach (var alias in _esquemas.Keys)
        {
            await EjecutarAsync(alias, """
                CREATE TABLE system_plantilla_radicado(id_Plantilla INT NOT NULL PRIMARY KEY,
                  Nombre_Plantilla_Radicado VARCHAR(100) NOT NULL, Tipo_Plantilla VARCHAR(100) NOT NULL,
                  Estado_Plantilla INT NOT NULL, util_default_radicado INT NOT NULL) ENGINE=InnoDB;
                CREATE TABLE ra_registro_general_radicacion(System_Plantilla_Radicado_id_Plantilla INT NOT NULL,
                  id_Radicado_plantilla BIGINT NOT NULL, Nombre_plantilla_radicado VARCHAR(100) NOT NULL, Consecutivo_Rad VARCHAR(120) NOT NULL) ENGINE=InnoDB;
                CREATE TABLE rad_uno(id_Radicado BIGINT NOT NULL, System_Plantilla_Radicado_id_Plantilla INT NOT NULL,
                  Consecutivo_Rad VARCHAR(120) NOT NULL, PRIMARY KEY(id_Radicado)) ENGINE=InnoDB;
                CREATE TABLE rad_dos LIKE rad_uno;
                CREATE TABLE rad_otra LIKE rad_uno;
                """);
        }
        await EjecutarAsync("DA", """
            INSERT INTO system_plantilla_radicado VALUES(11,'rad_uno','RADICACION ENTRANTE',1,1),(22,'rad_dos','RADICACION SALIENTE',1,1),(55,'rad_uno','RADICACION ENTRANTE',0,0);
            INSERT INTO rad_uno VALUES(101,11,'E-1'),(102,55,'H-1');
            INSERT INTO rad_dos VALUES(201,22,'S-1');
            INSERT INTO ra_registro_general_radicacion VALUES(11,101,'rad_uno','E-1'),(55,102,'rad_uno','H-1'),(22,201,'rad_dos','S-1');
            """);
        await EjecutarAsync("OTRA", """
            INSERT INTO system_plantilla_radicado VALUES(11,'rad_otra','RADICACION ENTRANTE',1,1);
            INSERT INTO rad_otra VALUES(101,11,'E-1');
            INSERT INTO ra_registro_general_radicacion VALUES(11,101,'rad_otra','E-1');
            """);
        DescripcionSegura = "MySQL " + version + "; esquemas propios scrum491_*; InnoDB y utf8_bin; tablas compartidas permitidas por configuración; sin datos reales copiados.";
    }

    public async Task EjecutarAsync(string alias, string sql)
    {
        using var conexion = await Fabrica.GetOpenConnectionAsync(alias);
        await conexion.ExecuteAsync(sql);
    }

    public async Task<int> ContarReferenciasAsync(string alias)
    {
        using var conexion = await Fabrica.GetOpenConnectionAsync(alias);
        return await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_registro_general_radicacion");
    }

    public async ValueTask DisposeAsync()
    {
        if (_creados.Count == 0) return;
        using var conexion = new MySqlConnection(_administrativa);
        await conexion.OpenAsync();
        foreach (var esquema in _creados.ToArray())
        {
            if (!_esquemas.Values.Contains(esquema) || !esquema.StartsWith("scrum491_", StringComparison.Ordinal) || !esquema.EndsWith("_" + _identificador, StringComparison.Ordinal))
                throw new InvalidOperationException("SCRUM491_CLEANUP_NOT_OWNED");
            await conexion.ExecuteAsync("DROP DATABASE `" + esquema + "`");
            _creados.Remove(esquema);
        }
    }
}
