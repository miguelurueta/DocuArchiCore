using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;

// Barrera externa de pruebas: nunca se carga en la API ni modifica su DI.
// Las credenciales se reciben por entorno; los reportes contienen solo contadores.
var directorio = Path.GetFullPath(args[1]);
Directory.CreateDirectory(directorio);
void Guardar(object estado) => File.WriteAllText(Path.Combine(directorio, "estado.json"), JsonSerializer.Serialize(estado));
try
{
    var modo = args[0];
    var cadena = Environment.GetEnvironmentVariable("SCRUM496_BARRIER_CONNECTION") ?? throw new InvalidOperationException();
    var opciones = new MySqlConnectionStringBuilder(cadena);
    if (!new[] { "localhost", "127.0.0.1" }.Contains(opciones.Server.ToLowerInvariant()) ||
        !Regex.IsMatch(opciones.Database, "^scrum496_da_[0-9a-f]{12}$")) throw new InvalidOperationException();
    await using var conexion = new MySqlConnection(cadena);
    await conexion.OpenAsync();
    async Task Ejecutar(string sql, MySqlTransaction? transaccion = null)
    {
        await using var comando = new MySqlCommand(sql, conexion, transaccion) { CommandTimeout = 35 };
        await comando.ExecuteNonQueryAsync();
    }
    if (modo == "update-template")
    {
        Guardar(new { state = "started" });
        await Ejecutar("UPDATE /* scrum496_admin */ system_plantilla_radicado SET Estado_Plantilla=0 WHERE id_Plantilla=9001");
        Guardar(new { state = "committed" });
        return;
    }
    await using var tx = await conexion.BeginTransactionAsync(IsolationLevel.RepeatableRead);
    var sql = modo switch
    {
        "sequence" => "SELECT * FROM system_plantilla_consecutivo_radicado FOR UPDATE",
        "document-gap" => "SELECT id_Radicado FROM scrum496_tramite WHERE id_Radicado>(SELECT limite FROM (SELECT MAX(id_Radicado) AS limite FROM scrum496_tramite) AS propios) FOR UPDATE",
        "template" => "SELECT id_Plantilla FROM system_plantilla_radicado WHERE id_Plantilla=9001 FOR UPDATE",
        _ => throw new InvalidOperationException()
    };
    await Ejecutar(sql, tx);
    await using var observador = new MySqlConnection(cadena);
    await observador.OpenAsync();
    var maximos = new int[4];
    var limite = DateTime.UtcNow.AddSeconds(27);
    Guardar(new { state = "ready", sequenceWaits = 0, documentInsertWaits = 0, templateReadWaits = 0, templateUpdateWaits = 0 });
    while (!File.Exists(Path.Combine(directorio, "release")))
    {
        if (DateTime.UtcNow > limite) throw new TimeoutException();
        await using var comando = new MySqlCommand("SHOW ENGINE INNODB STATUS", observador) { CommandTimeout = 3 };
        await using var lector = await comando.ExecuteReaderAsync();
        if (await lector.ReadAsync())
        {
            // Se analiza en memoria; nunca se escribe el estado global del servidor.
            var texto = lector.GetString(2);
            var actuales = new int[4];
            foreach (var segmento in Regex.Split(texto, "---TRANSACTION").Skip(1))
            {
                if (!segmento.Contains("LOCK WAIT") || !segmento.Contains("`" + opciones.Database + "`")) continue;
                if (segmento.Contains("system_plantilla_consecutivo_radicado")) actuales[0]++;
                if (Regex.IsMatch(segmento, @"INSERT\s+INTO\s+`?scrum496_tramite", RegexOptions.IgnoreCase)) actuales[1]++;
                if (segmento.Contains("system_plantilla_radicado"))
                {
                    if (segmento.Contains("scrum496_admin")) actuales[3]++;
                    else if (Regex.IsMatch(segmento, @"SELECT\s", RegexOptions.IgnoreCase)) actuales[2]++;
                }
            }
            for (var i = 0; i < 4; i++) maximos[i] = Math.Max(maximos[i], actuales[i]);
            Guardar(new { state = "ready", sequenceWaits = maximos[0], documentInsertWaits = maximos[1], templateReadWaits = maximos[2], templateUpdateWaits = maximos[3] });
        }
        await Task.Delay(80);
    }
    await tx.CommitAsync();
    Guardar(new { state = "released", sequenceWaits = maximos[0], documentInsertWaits = maximos[1], templateReadWaits = maximos[2], templateUpdateWaits = maximos[3] });
}
catch (Exception error)
{
    Guardar(new { state = "failed", exceptionType = error.GetType().Name, providerNumber = (error as MySqlException)?.Number });
    Environment.ExitCode = 1;
}
