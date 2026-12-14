using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using MySql.Data.MySqlClient;

// Lector de evidencia sobre datos existentes. El único DDL permitido es la instalación explícita.
// Nunca inserta usuarios, módulos o perfiles; las preferencias solo se escriben mediante HTTP.
internal static class Program
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public static async Task<int> Main(string[] args)
    {
        if (args.Length != 5 || args[0] is not ("inspect" or "snapshot" or "install-authorized")) return 2;
        var runtime = Path.GetFullPath(args[2]);
        AssemblyLoadContext.Default.Resolving += (context, name) =>
        {
            var file = Path.Combine(runtime, name.Name + ".dll");
            return File.Exists(file) ? context.LoadFromAssemblyPath(file) : null;
        };
        try { await EjecutarAsync(args); return 0; }
        catch (Exception error)
        {
            var cadena = new List<Exception>();
            for (Exception? actual = error; actual is not null; actual = actual.InnerException) cadena.Add(actual);
            Console.Error.WriteLine("SCRUM508_EXISTING_DATA_FAILED " + string.Join(',', cadena.Select(e => e.GetType().Name))
                + " MYSQL_" + cadena.OfType<MySqlException>().FirstOrDefault()?.Number);
            return 1;
        }
    }

    private static async Task EjecutarAsync(string[] args)
    {
        using var config = JsonDocument.Parse(await File.ReadAllTextAsync(args[1]));
        var cadena = new MySqlConnectionStringBuilder(config.RootElement.GetProperty("ConnectionStrings").GetProperty("MySqlConnection_DA").GetString());
        if (cadena.Server is not ("localhost" or "127.0.0.1") || cadena.Port != 3306 || cadena.Database != "docuarchi")
            throw new InvalidOperationException("TARGET_NOT_REVIEWED");
        using var db = new MySqlConnection(cadena.ConnectionString);
        await db.OpenAsync();
        var version = await LeerAsync(db, "SELECT VERSION() AS serverVersion, DATABASE() AS databaseName, @@port AS port");
        if (version.Single()["serverVersion"]?.ToString() != "5.1.37-community") throw new InvalidOperationException("SERVER_NOT_REVIEWED");
        var propietarios = await LeerAsync(db, "SELECT id_Remit_Dest_Int,Login_Usuario,Estado_Usuario,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA,Relacion_Workflow,Relacion_Da FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (136,141) ORDER BY id_Remit_Dest_Int");
        if (propietarios.Count != 2 || propietarios.Any(p => Convert.ToInt32(p["Estado_Usuario"]) != 1 || Convert.ToInt32(p["EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA"]) != 2))
            throw new InvalidOperationException("OWNERS_NOT_REVIEWED");
        var modulos = await LeerAsync(db, "SELECT ID_MODULO,TIPO_MODULO,defaultDbAlias,ESTADO_MODULO,RequiereSegundoFactor FROM gestor_modulos WHERE EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA=2 AND ID_MODULO=12");
        if (modulos.Count != 1 || modulos.Single()["TIPO_MODULO"]?.ToString() != "GESTOR DOCUMENTAL" || modulos.Single()["defaultDbAlias"]?.ToString() != "DA")
            throw new InvalidOperationException("MODULE_NOT_REVIEWED");
        var metadata = await LeerAsync(db, "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_usuario_preferencia_sidebar'");
        var existe = metadata.Count == 1;
        var informe = new Dictionary<string, object?>
        {
            ["issueKey"] = "SCRUM-508", ["observedAtUtc"] = DateTime.UtcNow,
            ["source"] = "existing_local_database", ["server"] = version,
            ["existingAccounts"] = propietarios, ["module"] = modulos,
            ["table"] = "docuarchi.ra_usuario_preferencia_sidebar", ["tableExistedAtStart"] = existe,
            ["directDataWrites"] = false, ["databaseDDLExecuted"] = false
        };
        if (args[0] == "install-authorized")
        {
            // Esta acción solo debe invocarse después de la autorización expresa del usuario.
            if (existe) throw new InvalidOperationException("TABLE_ALREADY_EXISTS_REVIEW_REQUIRED");
            var owner = await LeerAsync(db, "SELECT c.COLUMN_TYPE,t.ENGINE FROM information_schema.COLUMNS c INNER JOIN information_schema.TABLES t ON t.TABLE_SCHEMA=c.TABLE_SCHEMA AND t.TABLE_NAME=c.TABLE_NAME WHERE c.TABLE_SCHEMA=DATABASE() AND c.TABLE_NAME='remit_dest_interno' AND c.COLUMN_NAME='id_Remit_Dest_Int'");
            if (owner.Single()["ENGINE"]?.ToString() != "InnoDB" || owner.Single()["COLUMN_TYPE"]?.ToString()?.Contains("unsigned") != true)
                throw new InvalidOperationException("FOREIGN_KEY_NOT_COMPATIBLE");
            // Respaldo de la precondición: la tabla afectada no existe y no contiene filas previas.
            await GuardarAsync(args[4] + ".antes.json", informe);
            var sql = await File.ReadAllTextAsync(args[3]);
            informe["migrationSha256"] = Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(args[3]))).ToLowerInvariant();
            using var comando = new MySqlCommand(sql, db);
            await comando.ExecuteNonQueryAsync();
            informe["databaseDDLExecuted"] = true;
            informe["appliedSql"] = sql;
            existe = true;
        }
        informe["tableExists"] = existe;
        if (existe)
        {
            informe["tableDefinition"] = await LeerAsync(db, "SHOW CREATE TABLE ra_usuario_preferencia_sidebar");
            informe["verificationSql"] = "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id";
            informe["rows"] = await LeerAsync(db, (string)informe["verificationSql"]!);
            informe["totalTableRows"] = (await LeerAsync(db, "SELECT COUNT(*) AS total FROM ra_usuario_preferencia_sidebar")).Single()["total"];
        }
        else informe["rows"] = Array.Empty<object>();
        informe["status"] = "passed";
        await GuardarAsync(args[4], informe);
        Console.WriteLine(JsonSerializer.Serialize(new { status = "passed", action = args[0], tableExists = existe, directDataWrites = false }));
    }

    private static async Task<List<Dictionary<string, object?>>> LeerAsync(MySqlConnection db, string sql)
    {
        if (!sql.StartsWith("SELECT ", StringComparison.Ordinal) && !sql.StartsWith("SHOW CREATE TABLE ", StringComparison.Ordinal))
            throw new InvalidOperationException("READ_ONLY_QUERY_REQUIRED");
        using var comando = new MySqlCommand(sql, db);
        using var filas = await comando.ExecuteReaderAsync();
        var resultado = new List<Dictionary<string, object?>>();
        while (await filas.ReadAsync()) resultado.Add(Enumerable.Range(0, filas.FieldCount)
            .ToDictionary(filas.GetName, i => filas.IsDBNull(i) ? null : filas.GetValue(i)));
        return resultado;
    }

    private static async Task GuardarAsync(string ruta, object informe)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
        await File.WriteAllTextAsync(ruta, JsonSerializer.Serialize(informe, Json) + Environment.NewLine);
    }
}
