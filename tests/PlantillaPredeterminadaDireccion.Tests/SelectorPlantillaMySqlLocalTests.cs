using System.Data;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using Microsoft.Extensions.Configuration;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MySql.Data.MySqlClient;
using Xunit;
using Xunit.Abstractions;

namespace PlantillaPredeterminadaDireccion.Tests;

public sealed class MySqlLocalFactAttribute : FactAttribute
{
    public MySqlLocalFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM496_LOCAL_MYSQL") != "1")
            Skip = "Requiere SCRUM496_LOCAL_MYSQL=1 y SCRUM496_LOCAL_API_ROOT; usa esquemas propios en MySQL local.";
    }
}

public sealed class SelectorPlantillaMySqlLocalTests(ITestOutputHelper salida)
{
    [MySqlLocalFact]
    public async Task DireccionesAliasesNormalizacionEHistoricoConMotorReal()
    {
        await using var entorno = await EntornoMySqlLocal.CrearAsync();
        salida.WriteLine(entorno.DescripcionSegura);
        await entorno.EjecutarAsync("DA", """
            INSERT INTO system_plantilla_radicado VALUES
            (11,'rad_entrante','  radicacion entrante  ',1,1),
            (999,'rad_saliente','RADICACION SALIENTE',1,1),
            (55,'rad_historica','RADICACION ENTRANTE',0,1),
            (1001,'rad_otra','TIPO DESCONOCIDO',1,1)
            """);
        await entorno.EjecutarAsync("OTRA", "INSERT INTO system_plantilla_radicado VALUES (22,'rad_otra_empresa','RADICACION ENTRANTE',1,1)");
        var repositorio = entorno.Selector;
        var entrante = await repositorio.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        var saliente = await repositorio.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Saliente);
        var otraEmpresa = await repositorio.ConsultarPlantillaPredeterminadaPorDireccionAsync("OTRA", DireccionPlantillaRadicacion.Entrante);
        Assert.True(entrante.success);
        Assert.Equal(11, entrante.data.id_Plantilla);
        Assert.Equal("rad_entrante", entrante.data.Nombre_Plantilla_Radicado);
        Assert.True(saliente.success);
        Assert.Equal(999, saliente.data.id_Plantilla);
        Assert.True(otraEmpresa.success);
        Assert.Equal(22, otraEmpresa.data.id_Plantilla);
        var historica = await repositorio.SolicitaEstructuraPlantillaRadicacion(55, "DA");
        Assert.True(historica.Success);
        Assert.Equal(55, historica.Data!.id_Plantilla);
        Assert.Equal(0, historica.Data.Estado_Plantilla);
        Assert.Equal(4, await entorno.ContarPlantillasAsync("DA"));
    }

    [MySqlLocalFact]
    public async Task ConfiguracionesInvalidasSeRechazanSinFallbackNiEscrituras()
    {
        await using var entorno = await EntornoMySqlLocal.CrearAsync();
        salida.WriteLine(entorno.DescripcionSegura);
        var casos = new (string Nombre, string Filas, string Codigo)[]
        {
            ("sin_entrante", "(999,'rad_saliente','RADICACION SALIENTE',1,1)", "PLANTILLA_SIN_ACTIVA"),
            ("marca_inactiva", "(11,'rad_inactiva','RADICACION ENTRANTE',0,1)", "PLANTILLA_SIN_ACTIVA"),
            ("sin_marca", "(11,'rad_entrante','RADICACION ENTRANTE',1,0)", "PLANTILLA_MARCA_INCOHERENTE"),
            ("dos_una_marcada", "(11,'rad_uno','RADICACION ENTRANTE',1,1),(12,'rad_dos','RADICACION ENTRANTE',1,0)", "PLANTILLA_ACTIVAS_MULTIPLES"),
            ("dos_marcadas", "(11,'rad_uno','RADICACION ENTRANTE',1,1),(12,'rad_dos','RADICACION ENTRANTE',1,1)", "PLANTILLA_ACTIVAS_MULTIPLES"),
            ("dos_sin_marca", "(11,'rad_uno','RADICACION ENTRANTE',1,0),(12,'rad_dos','RADICACION ENTRANTE',1,0)", "PLANTILLA_ACTIVAS_MULTIPLES"),
            ("tabla_invalida", "(11,'tabla; sentencia','RADICACION ENTRANTE',1,1)", "PLANTILLA_METADATA_INVALIDA"),
            ("identidad_invalida", "(0,'rad_cero','RADICACION ENTRANTE',1,1)", "PLANTILLA_METADATA_INVALIDA")
        };
        foreach (var caso in casos)
        {
            await entorno.EjecutarAsync("DA", "DELETE FROM system_plantilla_radicado");
            await entorno.EjecutarAsync("DA", "INSERT INTO system_plantilla_radicado VALUES " + caso.Filas);
            var antes = await entorno.ContarPlantillasAsync("DA");
            var resultado = await entorno.Selector.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
            Assert.False(resultado.success);
            Assert.Null(resultado.data);
            Assert.Equal(caso.Codigo, resultado.meta!.Metadata!["TechnicalCode"]);
            Assert.Equal(antes, await entorno.ContarPlantillasAsync("DA"));
            salida.WriteLine(caso.Nombre + ": " + caso.Codigo);
        }
    }

    [MySqlLocalFact]
    public async Task ErrorRealDeProveedorConservaCausaYSoloPublicaCodigoSeguro()
    {
        await using var entorno = await EntornoMySqlLocal.CrearAsync();
        await entorno.EjecutarAsync("DA", "DROP TABLE system_plantilla_radicado");
        var diagnostico = new DatabaseOperationDiagnostics();
        var resultado = await entorno.Selector.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, diagnostico);
        Assert.False(resultado.success);
        Assert.True(diagnostico.Failed);
        var causa = Assert.IsType<MySqlException>(diagnostico.Cause);
        Assert.Equal(1146, causa.Number);
        Assert.Equal("MYSQL_1146", resultado.meta!.Metadata!["TechnicalCode"]);
        var json = JsonSerializer.Serialize(resultado);
        Assert.DoesNotContain(entorno.NombreEsquema("DA"), json);
        Assert.DoesNotContain("SELECT", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        salida.WriteLine("MYSQL_1146: causa real conservada; sin SQL, conexión ni esquema en respuesta.");
    }

    [MySqlLocalFact]
    public async Task ConsultaDeDiasDistingueCeroLegitimoDeTramiteAjeno()
    {
        await using var entorno = await EntornoMySqlLocal.CrearAsync();
        await entorno.EjecutarAsync("DA", "CREATE TABLE tipo_doc_entrante (id_Tipo_Doc_Entrante INT PRIMARY KEY, system_plantilla_radicado_id_plantilla INT, numero_dias_vence INT NULL) ENGINE=InnoDB");
        await entorno.EjecutarAsync("DA", "INSERT INTO tipo_doc_entrante VALUES (302,100,0),(303,999,4),(304,100,4)");
        var repositorio = new TotalDiasVencimientoTramiteRepository(new DapperCrudEngine(entorno.Fabrica));
        var cero = await repositorio.ConsultarDiasVencimientoConDiagnosticoAsync(100, 302, "DA", new DatabaseOperationDiagnostics());
        var ajeno = await repositorio.ConsultarDiasVencimientoConDiagnosticoAsync(100, 303, "DA", new DatabaseOperationDiagnostics());
        var cuatro = await repositorio.ConsultarDiasVencimientoConDiagnosticoAsync(100, 304, "DA", new DatabaseOperationDiagnostics());
        Assert.True(cero.success);
        Assert.Equal(0, cero.data);
        Assert.Equal(true, cero.meta!.Metadata!["TramitePertenecePlantilla"]);
        Assert.True(ajeno.success);
        Assert.Equal(0, ajeno.data);
        Assert.Equal(false, ajeno.meta!.Metadata!["TramitePertenecePlantilla"]);
        Assert.True(cuatro.success);
        Assert.Equal(4, cuatro.data);
        Assert.Equal(true, cuatro.meta!.Metadata!["TramitePertenecePlantilla"]);
        salida.WriteLine("Días reales: cero válido y ausencia de pertenencia tienen datos 0 pero metadata interna distinta; valor 4 preservado.");
    }

    [MySqlLocalFact]
    public async Task CambioEntrePrevalidacionYTransaccionNoSustituyeLaIdentidad()
    {
        await using var entorno = await EntornoMySqlLocal.CrearAsync();
        await entorno.EjecutarAsync("DA", "INSERT INTO system_plantilla_radicado VALUES (11,'rad_uno','RADICACION ENTRANTE',1,1),(12,'rad_dos','RADICACION ENTRANTE',0,1)");
        var antes = await entorno.Selector.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        Assert.True(antes.success);
        await entorno.EjecutarAsync("DA", "UPDATE system_plantilla_radicado SET Estado_Plantilla=CASE WHEN id_Plantilla=12 THEN 1 ELSE 0 END");
        using var conexion = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        using var transaccion = conexion.BeginTransaction(IsolationLevel.RepeatableRead);
        var despues = await entorno.Selector.RevalidarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante,
            antes.data.id_Plantilla, conexion, transaccion);
        Assert.False(despues.success);
        Assert.Equal("PLANTILLA_SELECCION_CAMBIO", despues.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("revalidate-da-template", despues.meta.Metadata["Operation"]);
        Assert.Equal(ConnectionState.Open, conexion.State);
        transaccion.Rollback();
    }

    [MySqlLocalFact]
    public async Task LecturaBloqueanteImpideActivacionConcurrenteHastaFinalizarTransaccion()
    {
        await using var entorno = await EntornoMySqlLocal.CrearAsync();
        salida.WriteLine(entorno.DescripcionSegura);
        await entorno.EjecutarAsync("DA", "INSERT INTO system_plantilla_radicado VALUES (11,'rad_uno','RADICACION ENTRANTE',1,1),(12,'rad_dos','RADICACION ENTRANTE',0,1)");
        using var conexion = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        using var competidora = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        using var observadora = await entorno.Fabrica.GetOpenConnectionAsync("DA");
        var idCompetidora = await competidora.ExecuteScalarAsync<long>("SELECT CONNECTION_ID()");
        using var transaccion = conexion.BeginTransaction(IsolationLevel.RepeatableRead);
        var vigente = await entorno.Selector.RevalidarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante,
            11, conexion, transaccion);
        Assert.True(vigente.success);
        var activacion = competidora.ExecuteAsync("UPDATE system_plantilla_radicado SET Estado_Plantilla=1 WHERE id_Plantilla=12", commandTimeout: 20);
        var bloqueoObservado = false;
        try
        {
            var limite = Stopwatch.StartNew();
            while (!activacion.IsCompleted && limite.Elapsed < TimeSpan.FromSeconds(10))
            {
                // El monitor se inspecciona en memoria y nunca se registra: puede contener consultas ajenas.
                var monitor = await observadora.QuerySingleAsync("SHOW ENGINE INNODB STATUS");
                var estado = (string)monitor.Status;
                bloqueoObservado = estado.Split("---TRANSACTION").Any(segmento => segmento.Contains("LOCK WAIT", StringComparison.Ordinal)
                    && Regex.IsMatch(segmento, @"MySQL thread id " + idCompetidora + @"\b"));
                if (bloqueoObservado) break;
                await Task.Delay(50); // Sondeo de una condición observable, no sincronización por tiempo supuesto.
            }
        }
        finally { transaccion.Commit(); }
        Assert.Equal(1, await activacion);
        Assert.True(bloqueoObservado, "Se exige LOCK WAIT del thread competidor mientras la selección está protegida.");
        var duplicada = await entorno.Selector.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante);
        Assert.False(duplicada.success);
        Assert.Equal("PLANTILLA_ACTIVAS_MULTIPLES", duplicada.meta!.Metadata!["TechnicalCode"]);
        salida.WriteLine("Barrera real: LOCK WAIT InnoDB del competidor observado en memoria; activación permitida tras commit y duplicidad rechazada.");
    }
}

internal sealed class EntornoMySqlLocal : IAsyncDisposable
{
    private readonly string _conexionAdministrativa;
    private readonly string _identificador = Guid.NewGuid().ToString("N");
    private readonly Dictionary<string, string> _esquemas = new();
    private readonly List<string> _creados = [];
    public DbConnectionFactoryImpl Fabrica { get; private set; } = null!;
    public SystemPlantillaRadicadoR Selector => new(new DapperCrudEngine(Fabrica));
    public string DescripcionSegura { get; private set; } = "";

    private EntornoMySqlLocal(string conexion)
    {
        var configuracion = new MySqlConnectionStringBuilder(conexion);
        if (!new[] { "localhost", "127.0.0.1", "::1", Environment.MachineName }.Contains(configuracion.Server, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("SCRUM496_LOCAL_SERVER_REQUIRED");
        configuracion.Database = "";
        configuracion.Pooling = false;
        configuracion.ConnectionTimeout = 5;
        _conexionAdministrativa = configuracion.ConnectionString;
    }

    public static async Task<EntornoMySqlLocal> CrearAsync()
    {
        var raiz = Environment.GetEnvironmentVariable("SCRUM496_LOCAL_API_ROOT");
        if (string.IsNullOrWhiteSpace(raiz)) throw new InvalidOperationException("SCRUM496_LOCAL_API_ROOT_REQUIRED");
        string? conexion = null;
        foreach (var nombre in new[] { "appsettings.json", "appsettings.Development.json" })
        {
            var archivo = Path.Combine(raiz, nombre);
            if (!File.Exists(archivo)) continue;
            using var json = JsonDocument.Parse(await File.ReadAllTextAsync(archivo),
                new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            if (json.RootElement.TryGetProperty("ConnectionStrings", out var conexiones))
                foreach (var valor in conexiones.EnumerateObject())
                    if (valor.Name.Equals("MySqlConnection_DA", StringComparison.OrdinalIgnoreCase)) conexion = valor.Value.GetString();
        }
        if (string.IsNullOrWhiteSpace(conexion)) throw new InvalidOperationException("SCRUM496_LOCAL_CONNECTION_REQUIRED");
        var entorno = new EntornoMySqlLocal(conexion);
        try
        {
            await entorno.InicializarAsync();
            return entorno;
        }
        catch (Exception causa)
        {
            await entorno.DisposeAsync();
            throw new InvalidOperationException("SCRUM496_LOCAL_PREPARE_FAILED_" + (causa is MySqlException mysql ? mysql.Number : 0));
        }
    }

    private async Task InicializarAsync()
    {
        using var conexion = new MySqlConnection(_conexionAdministrativa);
        await conexion.OpenAsync();
        var version = await conexion.ExecuteScalarAsync<string>("SELECT VERSION()");
        var aislamiento = await conexion.ExecuteScalarAsync<string>("SELECT @@tx_isolation");
        var opciones = new Dictionary<string, string?> { ["DbEngine"] = "mysql" };
        foreach (var alias in new[] { "DA", "OTRA" })
        {
            var esquema = "scrum496_" + alias.ToLowerInvariant() + "_" + _identificador;
            _esquemas.Add(alias, esquema);
            await conexion.ExecuteAsync("CREATE DATABASE `" + esquema + "` CHARACTER SET utf8 COLLATE utf8_bin");
            _creados.Add(esquema);
            var configuracion = new MySqlConnectionStringBuilder(_conexionAdministrativa) { Database = esquema };
            opciones["ConnectionStrings:MySqlConnection_" + alias] = configuracion.ConnectionString;
            await conexion.ExecuteAsync("CREATE TABLE `" + esquema + "`.system_plantilla_radicado ("
                + "id_Plantilla INT NOT NULL PRIMARY KEY, Nombre_Plantilla_Radicado VARCHAR(128) NOT NULL UNIQUE, "
                + "Tipo_Plantilla VARCHAR(128) NOT NULL, Estado_Plantilla INT NOT NULL, util_default_radicado INT NOT NULL) ENGINE=InnoDB");
        }
        Fabrica = new DbConnectionFactoryImpl(new ConfigurationBuilder().AddInMemoryCollection(opciones).Build());
        DescripcionSegura = "Proveedor MySQL " + version + "; aislamiento servidor=" + aislamiento
            + "; fixture InnoDB/utf8_bin; índices PRIMARY(id_Plantilla) y UNIQUE(Nombre_Plantilla_Radicado); sin datos fuente.";
    }

    public string NombreEsquema(string alias) => _esquemas[alias];

    public async Task EjecutarAsync(string alias, string sql)
    {
        using var conexion = await Fabrica.GetOpenConnectionAsync(alias);
        await conexion.ExecuteAsync(sql);
    }

    public async Task<int> ContarPlantillasAsync(string alias)
    {
        using var conexion = await Fabrica.GetOpenConnectionAsync(alias);
        return await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM system_plantilla_radicado");
    }

    public async ValueTask DisposeAsync()
    {
        if (_creados.Count == 0) return;
        using var conexion = new MySqlConnection(_conexionAdministrativa);
        await conexion.OpenAsync();
        foreach (var esquema in _creados.ToArray())
        {
            if (!_esquemas.Values.Contains(esquema) || !esquema.EndsWith("_" + _identificador, StringComparison.Ordinal)
                || !esquema.StartsWith("scrum496_", StringComparison.Ordinal))
                throw new InvalidOperationException("SCRUM496_CLEANUP_NOT_OWNED");
            await conexion.ExecuteAsync("DROP DATABASE `" + esquema + "`");
            _creados.Remove(esquema);
        }
    }
}
