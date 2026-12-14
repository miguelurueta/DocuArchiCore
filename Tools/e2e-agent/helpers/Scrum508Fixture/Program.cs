using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;

// Herramienta de fixture, nunca se incorpora al proceso ni a la DI de la API.
internal static class Program
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public static async Task<int> Main(string[] args)
    {
        if (args.Length != 6) return 2;
        var runtime = Path.GetFullPath(args[2]);
        AssemblyLoadContext.Default.Resolving += (context, name) =>
        {
            var path = Path.Combine(runtime, name.Name + ".dll");
            return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
        };
        try
        {
            await EjecutarAsync(args);
            Console.WriteLine("SCRUM508_FIXTURE_" + args[0].ToUpperInvariant() + "_PASSED");
            return 0;
        }
        catch (Exception ex)
        {
            // Los errores del proveedor pueden contener consultas o credenciales.
            var cadena = new List<Exception>();
            for (Exception? actual = ex; actual is not null; actual = actual.InnerException) cadena.Add(actual);
            Console.Error.WriteLine("SCRUM508_FIXTURE_FAILED " + string.Join(",", cadena.Select(e => e.GetType().Name))
                + " MYSQL_" + cadena.OfType<MySqlException>().FirstOrDefault()?.Number);
            return 1;
        }
    }

    private static async Task EjecutarAsync(string[] args)
    {
        var accion = args[0];
        if (accion is not ("prepare" or "verify" or "cleanup")) throw new InvalidOperationException();
        using var config = JsonDocument.Parse(await File.ReadAllTextAsync(args[1]));
        var opciones = new MySqlConnectionStringBuilder(config.RootElement.GetProperty("ConnectionStrings")
            .GetProperty("MySqlConnection_DA").GetString());
        if (opciones.Server is not ("localhost" or "127.0.0.1") || opciones.Port != 3306 || opciones.Database != "docuarchi")
            throw new InvalidOperationException();
        opciones.Database = "";
        opciones.Pooling = false;
        using var admin = new MySqlConnection(opciones.ConnectionString);
        await admin.OpenAsync();
        using (var version = new MySqlCommand("SELECT VERSION()", admin))
            if ((string?)await version.ExecuteScalarAsync() != "5.1.37-community") throw new InvalidOperationException();

        var privado = Path.GetFullPath(args[4]);
        var raizPrivada = Path.GetFullPath(".tmp/scrum508-e2e") + Path.DirectorySeparatorChar;
        if (!privado.StartsWith(raizPrivada, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
        string schema;
        if (accion == "prepare")
        {
            // Registro de propiedad antes de cualquier DDL: cleanup funciona incluso si falla la preparación.
            if (File.Exists(privado)) throw new InvalidOperationException("FIXTURE_ALREADY_REGISTERED");
            schema = "scrum508_fixture_" + Guid.NewGuid().ToString("N");
            opciones.Database = schema;
            var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
            Directory.CreateDirectory(Path.GetDirectoryName(privado)!);
            await File.WriteAllTextAsync(privado, JsonSerializer.Serialize(new
            {
                schema, connectionString = opciones.ConnectionString, password,
                users = new[] { "scrum508_e2e_a", "scrum508_e2e_b" }
            }, Json));
            await EjecutarSqlAsync(admin, $"CREATE DATABASE `{schema}` CHARACTER SET utf8");
            using var conexion = new MySqlConnection(opciones.ConnectionString);
            await conexion.OpenAsync();
            await PrepararTablasAsync(conexion, args[2], args[3], password);
            await GuardarInformeAsync(args[5], new { status = "passed", fixtureSchema = schema,
                operationalDatabaseWrites = false, serverVersion = "5.1.37-community", syntheticUsers = 2,
                tokenProvisioning = "none; login HTTP de producción emite los tokens", createdAtUtc = DateTime.UtcNow });
            return;
        }
        using var registro = JsonDocument.Parse(await File.ReadAllTextAsync(privado));
        schema = registro.RootElement.GetProperty("schema").GetString()!;
        if (!Regex.IsMatch(schema, "\\Ascrum508_fixture_[a-f0-9]{32}\\z")) throw new InvalidOperationException();
        if (accion == "cleanup")
        {
            await EjecutarSqlAsync(admin, $"DROP DATABASE IF EXISTS `{schema}`");
            using var restante = new MySqlCommand("SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME=@schema", admin);
            restante.Parameters.AddWithValue("@schema", schema);
            var quedan = Convert.ToInt32(await restante.ExecuteScalarAsync());
            await GuardarInformeAsync(args[5], new { status = quedan == 0 ? "passed" : "failed", fixtureSchema = schema,
                ownedSchemaRemaining = quedan, operationalDatabaseWrites = false, completedAtUtc = DateTime.UtcNow });
            if (quedan != 0) throw new InvalidOperationException();
            return;
        }
        opciones.Database = schema;
        using var db = new MySqlConnection(opciones.ConnectionString);
        await db.OpenAsync();
        using var lectura = new MySqlCommand("SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar ORDER BY usuario_gestion_id", db);
        using var filas = await lectura.ExecuteReaderAsync();
        var valores = new List<object>();
        while (await filas.ReadAsync()) valores.Add(new { owner = filas.GetInt32(0), sidebarColor = filas.GetString(1),
            sidebarPattern = filas.GetString(2), revision = filas.GetInt32(3), createdAt = filas.GetDateTime(4), updatedAt = filas.GetDateTime(5) });
        await GuardarInformeAsync(args[5], new { status = "passed", fixtureSchema = schema, rows = valores, observedAtUtc = DateTime.UtcNow });
    }

    private static async Task PrepararTablasAsync(MySqlConnection db, string runtime, string migration, string password)
    {
        var models = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(Path.Combine(runtime, "MiApp.Models.dll")));
        var tablas = new Dictionary<string, string>
        {
            ["GestorModulo"] = "gestor_modulos", ["RemitDestInterno"] = "remit_dest_interno",
            ["RemitDestInternoPerfilProduccion"] = "remit_dest_interno_perfil_produccion",
            ["PermisosUsuarioWorkflow"] = "permisos_usuario_workflow", ["WfPerfilDiagramador"] = "wf_perfil_diagramador",
            ["PerfilarUsuarioRadicador"] = "perfilar_usuario_radicador", ["UsuariosDA"] = "usuarios_da"
        };
        foreach (var (nombre, tabla) in tablas)
        {
            var tipo = models.GetTypes().Single(t => t.Name == nombre);
            var columnas = tipo.GetProperties().Select(p =>
            {
                var sub = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                var sql = sub == typeof(string) ? "TEXT NULL" : sub == typeof(byte[]) ? "BLOB NULL"
                    : sub == typeof(DateTime) ? "DATETIME NULL" : sub == typeof(decimal) || sub == typeof(double) ? "DECIMAL(18,4) DEFAULT 0"
                    : "INT DEFAULT 0";
                if (tabla == "remit_dest_interno" && p.Name == "Id_Remit_Dest_Int") sql = "INT UNSIGNED NOT NULL PRIMARY KEY";
                return $"`{p.Name}` {sql}";
            });
            await EjecutarSqlAsync(db, $"CREATE TABLE `{tabla}` ({string.Join(',', columnas)}) ENGINE=InnoDB");
        }
        await EjecutarSqlAsync(db, "CREATE TABLE empresa_gestion_documental (ID_EMPRESA INT PRIMARY KEY, ESTADO_EMPRESA INT) ENGINE=InnoDB");
        await EjecutarSqlAsync(db, "INSERT INTO empresa_gestion_documental VALUES (1,1)");
        await EjecutarSqlAsync(db, "INSERT INTO gestor_modulos (ID_MODULO,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA,NOMBRE_MODULO,TIPO_MODULO,defaultDbAlias,ESTADO_MODULO,WF_DEFAULT_GESTOR,RequiereSegundoFactor) VALUES (1,1,'E2E Gestion','GESTOR DOCUMENTAL','DA',1,0,0),(2,1,'E2E Workflow','WORKFLOW DOCUMENTAL','DA',1,1,0)");
        var services = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(Path.Combine(runtime, "MiApp.Services.dll")));
        var crypto = services.GetType("MiApp.Services.Service.Crypto.CryptoHelper", true)!;
        var task = (Task)crypto.GetMethod("EncryptNewAsync")!.Invoke(Activator.CreateInstance(crypto), [password, "1234567890!"])!;
        await task;
        var resultado = task.GetType().GetProperty("Result")!.GetValue(task)!;
        if (!(bool)resultado.GetType().GetProperty("Success")!.GetValue(resultado)!) throw new InvalidOperationException();
        var cifrado = (string)resultado.GetType().GetProperty("Value")!.GetValue(resultado)!;
        for (var id = 1; id <= 2; id++)
        {
            using var user = new MySqlCommand("INSERT INTO remit_dest_interno (Id_Remit_Dest_Int,Nombre_Remitente,Login_Usuario,Pasw_Encript,Estado_Usuario,Empresa_Gestion_Documental_Id_Empresa,Relacion_Workflow,Relacion_Da,Relacion_Id_Usuario_Radicacion) VALUES (@id,@name,@login,@password,1,1,@id,@id,@id)", db);
            user.Parameters.AddWithValue("@id", id); user.Parameters.AddWithValue("@name", "E2E " + id);
            user.Parameters.AddWithValue("@login", id == 1 ? "scrum508_e2e_a" : "scrum508_e2e_b");
            user.Parameters.AddWithValue("@password", cifrado);
            await user.ExecuteNonQueryAsync();
            await EjecutarSqlAsync(db, $"INSERT INTO remit_dest_interno_perfil_produccion (id_perfil_produccion,remit_dest_interno_idremit_dest_interno) VALUES ({id},{id})");
            await EjecutarSqlAsync(db, $"INSERT INTO permisos_usuario_workflow (Usuario_Workflow_idU_suario) VALUES ({id})");
            await EjecutarSqlAsync(db, $"INSERT INTO wf_perfil_diagramador (usuario_workflow_idu_suario) VALUES ({id})");
            await EjecutarSqlAsync(db, $"INSERT INTO perfilar_usuario_radicador (Usuario_Radicador_id_usuario) VALUES ({id})");
            await EjecutarSqlAsync(db, $"INSERT INTO usuarios_da (Clave_Usuario) VALUES ({id})");
        }
        // Se ejecuta el DDL productivo exacto; no se reimplementa la tabla bajo prueba.
        foreach (var sentencia in (await File.ReadAllTextAsync(migration)).Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            await EjecutarSqlAsync(db, sentencia);
    }

    private static async Task EjecutarSqlAsync(MySqlConnection db, string sql)
    {
        using var command = new MySqlCommand(sql, db);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task GuardarInformeAsync(string path, object informe)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(informe, Json) + Environment.NewLine);
    }
}
