using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Text;

if (args.Length < 4) { Console.Error.WriteLine("Uso: <mysql-connection> <sqlserver-connection> <database> <schema> [--apply]"); return 2; }
var source = args[0].Contains("AllowZeroDateTime", StringComparison.OrdinalIgnoreCase) ? args[0] : args[0] + ";AllowZeroDateTime=True;ConvertZeroDateTime=True"; var target = args[1]; var database = args[2]; var targetSchema = args[3];
var tableCount = 0; var unsupportedCount = 0; var foreignKeyCount = 0;
var ddl = new StringBuilder("-- DDL generada desde MySQL 5.1; revisar antes de ejecutar\n");
var fkDdl = new StringBuilder();
string DefaultSql(string? value) => string.IsNullOrWhiteSpace(value) ? "" : (value.Equals("CURRENT_TIMESTAMP", StringComparison.OrdinalIgnoreCase) ? "DEFAULT SYSUTCDATETIME()" : $"DEFAULT N'{value.Replace("'", "''")}'");
var apply = args.Skip(3).Any(a => string.Equals(a, "--apply", StringComparison.OrdinalIgnoreCase));
var confirmed = args.Skip(3).Any(a => string.Equals(a, "--confirm-full-migration", StringComparison.OrdinalIgnoreCase));
var allowExisting = args.Skip(3).Any(a => string.Equals(a, "--allow-existing", StringComparison.OrdinalIgnoreCase));
var tableFilter = args.Skip(3).FirstOrDefault(a => a.StartsWith("--table=", StringComparison.OrdinalIgnoreCase))?.Split('=', 2)[1];
if (apply && !confirmed) { Console.Error.WriteLine("Para escribir se requieren --apply --confirm-full-migration."); return 2; }
if (database.Any(c => !(char.IsLetterOrDigit(c) || c == '_'))) { Console.Error.WriteLine("Base destino inválida."); return 2; }
if (targetSchema.Any(c => !(char.IsLetterOrDigit(c) || c == '_'))) { Console.Error.WriteLine("Esquema destino inválido."); return 2; }
await using var mysql = new MySqlConnection(source); await mysql.OpenAsync();
await using var sql = new SqlConnection(target); await sql.OpenAsync();
var tables = await mysql.QueryAsync<string>("SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE';");
foreach (var table in tables)
{
    if (!string.IsNullOrWhiteSpace(tableFilter) && !string.Equals(table, tableFilter, StringComparison.OrdinalIgnoreCase)) continue;
    if (table.Equals("rupccv", StringComparison.OrdinalIgnoreCase) || table.Equals("ruts", StringComparison.OrdinalIgnoreCase) || table.Equals("sentencias", StringComparison.OrdinalIgnoreCase) || table.Equals("sii_migra_registro", StringComparison.OrdinalIgnoreCase) || table.Equals("sii_migra_registro_imagen", StringComparison.OrdinalIgnoreCase) || table.Equals("sistemas", StringComparison.OrdinalIgnoreCase) || table.Equals("system_plantilla_consecutivo_radicado", StringComparison.OrdinalIgnoreCase)) { Console.Error.WriteLine($"Omitida {targetSchema}.{table}: exclusión autorizada por el usuario."); continue; }
    var tableWatch = System.Diagnostics.Stopwatch.StartNew();
    tableCount++;
    if (table.Contains(']')) { Console.Error.WriteLine($"Tabla omitida por identificador inválido: {table}"); continue; }
    var columns = await mysql.QueryAsync<Column>("SELECT COLUMN_NAME,DATA_TYPE,IS_NULLABLE,CHARACTER_MAXIMUM_LENGTH,NUMERIC_PRECISION,COLUMN_KEY,EXTRA,COLUMN_DEFAULT FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@table ORDER BY ORDINAL_POSITION", new { table });
    var unsupported = columns.Where(c => !Supported(c.DATA_TYPE)).Select(c => c.DATA_TYPE).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    if (unsupported.Length > 0) { unsupportedCount++; Console.Error.WriteLine($"Tabla {table}: tipos no soportados: {string.Join(",", unsupported)}"); if (apply) return 3; }
    var foreignKeys = await mysql.QueryAsync<ForeignKeyRow>("SELECT CONSTRAINT_NAME,REFERENCED_TABLE_NAME,COLUMN_NAME,REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@table AND REFERENCED_TABLE_NAME IS NOT NULL", new { table });
    var sourceRowCount = await mysql.ExecuteScalarAsync<long>($"SELECT COUNT(*) FROM `{table}`;");
    Console.WriteLine($"Iniciando: {targetSchema}.{table}; filas_origen={sourceRowCount}");
    if (apply && allowExisting)
    {
        await using var existingProbe = new SqlCommand("SELECT CASE WHEN OBJECT_ID(@name,N'U') IS NULL THEN 0 ELSE 1 END", sql);
        existingProbe.Parameters.AddWithValue("@name", $"{targetSchema}.{table}");
        if (Convert.ToInt32(await existingProbe.ExecuteScalarAsync()) == 1)
        {
            await using var countProbe = new SqlCommand($"SELECT COUNT_BIG(*) FROM [{targetSchema}].[{table}]", sql);
            if (Convert.ToInt64(await countProbe.ExecuteScalarAsync()) == sourceRowCount)
            {
                Console.WriteLine($"Omitida {targetSchema}.{table}: conteo ya coincide ({sourceRowCount}).");
                continue;
            }
        }
    }
    var defs = string.Join(",", columns.Select(c => $"[{c.COLUMN_NAME.Replace("]", "")}] {Map(c)} {(c.EXTRA.Contains("auto_increment", StringComparison.OrdinalIgnoreCase) ? "IDENTITY(1,1)" : "")} {(c.IS_NULLABLE == "YES" ? "NULL" : "NOT NULL")} {DefaultSql(c.COLUMN_DEFAULT)}"));
    var pk = columns.Where(c => c.COLUMN_KEY.Equals("PRI", StringComparison.OrdinalIgnoreCase)).Select(c => $"[{c.COLUMN_NAME.Replace("]", "")}] ").ToArray();
    if (pk.Length > 0) defs += $", CONSTRAINT [PK_{table.Replace("]", "")}] PRIMARY KEY ({string.Join(",", pk)})";
    if (apply && allowExisting && pk.Length == 0)
    {
        await using var existsProbe = new SqlCommand("SELECT CASE WHEN OBJECT_ID(@name,N'U') IS NULL THEN 0 ELSE 1 END", sql);
        existsProbe.Parameters.AddWithValue("@name", $"{targetSchema}.{table}");
        var exists = Convert.ToInt32(await existsProbe.ExecuteScalarAsync()) == 1;
        await using var noPkProbe = exists ? new SqlCommand($"SELECT COUNT_BIG(*) FROM [{targetSchema}].[{table}]", sql) : null;
        if (exists && Convert.ToInt64(await noPkProbe!.ExecuteScalarAsync()) > 0)
        {
            Console.Error.WriteLine($"Omitida {targetSchema}.{table}: tabla sin PK y ya contiene datos; requiere carga sobre destino limpio.");
            continue;
        }
    }
    ddl.AppendLine($"IF SCHEMA_ID(N'{targetSchema}') IS NULL EXEC('CREATE SCHEMA [{targetSchema}]'); IF OBJECT_ID(N'{targetSchema}.{table.Replace("'", "''")}',N'U') IS NULL CREATE TABLE [{targetSchema}].[{table.Replace("]", "")}] ({defs});");
    Console.WriteLine($"Plan: {targetSchema}.{table} ({columns.Count()} columnas)");
    foreach (var fk in foreignKeys) Console.WriteLine($"  FK: {fk.COLUMN_NAME} -> {fk.REFERENCED_TABLE_NAME}.{fk.REFERENCED_COLUMN_NAME}");
    foreignKeyCount += foreignKeys.Count();
    foreach (var fk in foreignKeys)
        fkDdl.AppendLine($"IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'{fk.CONSTRAINT_NAME.Replace("'", "''")}') ALTER TABLE [{targetSchema}].[{table.Replace("]", "")}] ADD CONSTRAINT [{fk.CONSTRAINT_NAME.Replace("]", "")}] FOREIGN KEY ([{fk.COLUMN_NAME.Replace("]", "")}]) REFERENCES [{targetSchema}].[{fk.REFERENCED_TABLE_NAME.Replace("]", "")}] ([{fk.REFERENCED_COLUMN_NAME.Replace("]", "")}]);");
    if (!apply) continue;
    await using (var probe = new SqlCommand("SELECT CASE WHEN OBJECT_ID(@name,N'U') IS NULL THEN 0 ELSE 1 END", sql)) { probe.Parameters.AddWithValue("@name", $"{targetSchema}.{table}"); if (Convert.ToInt32(await probe.ExecuteScalarAsync()) == 1 && !allowExisting) { Console.Error.WriteLine($"Destino ya contiene {targetSchema}.{table}; se aborta para evitar duplicados."); return 4; } }
    await using var tableTx = (SqlTransaction)await sql.BeginTransactionAsync();
    try
    {
      await new SqlCommand($"IF SCHEMA_ID(N'{targetSchema}') IS NULL EXEC('CREATE SCHEMA [{targetSchema}]'); IF OBJECT_ID(N'{targetSchema}.{table}',N'U') IS NULL CREATE TABLE [{targetSchema}].[{table}] ({defs});", sql, tableTx).ExecuteNonQueryAsync();
      await using (var createdProbe = new SqlCommand("SELECT CASE WHEN OBJECT_ID(@name,N'U') IS NULL THEN 0 ELSE 1 END", sql, tableTx))
      {
          createdProbe.Parameters.AddWithValue("@name", $"{targetSchema}.{table}");
          if (Convert.ToInt32(await createdProbe.ExecuteScalarAsync()) != 1)
              throw new InvalidOperationException($"SQL Server no creó la tabla [{targetSchema}].[{table}] después de ejecutar DDL.");
      }
      var skipAllIndexes = table.Equals("ra_log_sotorage_compensacion", StringComparison.OrdinalIgnoreCase);
      if (sourceRowCount == 0)
      {
          await tableTx.CommitAsync();
          tableWatch.Stop();
          Console.WriteLine($"{table}: creada sin índices incompatibles; filas_origen=0; ms={tableWatch.ElapsedMilliseconds}");
          continue;
      }
      var hasIdentity = columns.Any(c => c.EXTRA.Contains("auto_increment", StringComparison.OrdinalIgnoreCase));
      if (hasIdentity) await new SqlCommand($"SET IDENTITY_INSERT [{targetSchema}].[{table}] ON;", sql, tableTx).ExecuteNonQueryAsync();
      // SQL Server no permite indexar columnas convertidas a NVARCHAR(MAX).
      // Esta tabla contiene idx_resultado sobre una columna TEXT de MySQL.
      var indexes = await mysql.QueryAsync<IndexRow>("SELECT INDEX_NAME,NON_UNIQUE,COLUMN_NAME,SEQ_IN_INDEX FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@table AND INDEX_NAME<> 'PRIMARY' ORDER BY INDEX_NAME,SEQ_IN_INDEX", new { table });
      foreach (var group in indexes.GroupBy(i => i.INDEX_NAME)) { var cols = string.Join(",", group.OrderBy(i=>i.SEQ_IN_INDEX).Select(i=>$"[{i.COLUMN_NAME.Replace("]","")}]")); var unique = group.First().NON_UNIQUE == 0 ? "UNIQUE " : ""; var filter = group.First().NON_UNIQUE == 0 ? $" WHERE {string.Join(" AND ", group.Select(i=>$"[{i.COLUMN_NAME.Replace("]","")}] IS NOT NULL"))}" : ""; try { await new SqlCommand($"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'{group.Key.Replace("'", "''")}' AND object_id=OBJECT_ID(N'{targetSchema}.{table.Replace("'", "''")}')) CREATE {unique}INDEX [{group.Key.Replace("]", "")}] ON [{targetSchema}].[{table.Replace("]", "")}] ({cols}){filter};", sql, tableTx).ExecuteNonQueryAsync(); } catch (SqlException ex) when (ex.Number is 1919 or 1911 or 1912) { Console.Error.WriteLine($"Índice omitido en {targetSchema}.{table}.{group.Key} (SQL {ex.Number}): columna no indexable en SQL Server"); } }
    await using var read = new MySqlCommand($"SELECT * FROM `{table}`", mysql); await using var r = await read.ExecuteReaderAsync();
    var names = Enumerable.Range(0, r.FieldCount).Select(r.GetName).ToArray();
    long insertedRows = 0;
    while (await r.ReadAsync()) { var cols = string.Join(",", names.Select(n => $"[{n.Replace("]", "")}]")); var vals = string.Join(",", names.Select((_,i)=>$"@p{i}")); var pkNames = columns.Where(c=>c.COLUMN_KEY.Equals("PRI",StringComparison.OrdinalIgnoreCase)).Select(c=>c.COLUMN_NAME).ToArray(); var guard = pkNames.Length==0 ? "" : $"IF NOT EXISTS (SELECT 1 FROM [{targetSchema}].[{table}] WHERE {string.Join(" AND ",pkNames.Select(n=>$"[{n}] = @pk_{n}"))}) "; await using var cmd = new SqlCommand($"{guard}INSERT INTO [{targetSchema}].[{table.Replace("]", "")}] ({cols}) VALUES ({vals})", sql, tableTx); for(int i=0;i<names.Length;i++){ object value = r.IsDBNull(i)?DBNull.Value:r.GetValue(i); var isBinary = Map(columns.ElementAt(i)).StartsWith("VARBINARY", StringComparison.OrdinalIgnoreCase); if(value is uint u) value=(long)u; else if(value is ulong ul) value=(decimal)ul; else if(value is ushort us) value=(int)us; else if(value is sbyte sb) value=(short)sb; if(isBinary && value is not DBNull && value is not byte[]) value=Encoding.UTF8.GetBytes(Convert.ToString(value) ?? string.Empty); if(value is DateTime dt && dt.Year == 1) value=DBNull.Value; if(value is string s2 && s2.StartsWith("0000-00-00", StringComparison.Ordinal)) value=DBNull.Value; var parameter=cmd.Parameters.AddWithValue($"@p{i}", value); if(isBinary) parameter.SqlDbType=System.Data.SqlDbType.VarBinary; if(value is DateTime) parameter.SqlDbType=System.Data.SqlDbType.DateTime2; if(pkNames.Contains(names[i],StringComparer.OrdinalIgnoreCase)) { var p=cmd.Parameters.AddWithValue($"@pk_{names[i]}", value); if(value is DateTime) p.SqlDbType=System.Data.SqlDbType.DateTime2; } } var affected=await cmd.ExecuteNonQueryAsync(); if(affected>0) insertedRows += affected; }
    var destinationRowCount = await new SqlCommand($"SELECT COUNT_BIG(*) FROM [{targetSchema}].[{table}]", sql, tableTx).ExecuteScalarAsync();
    if (Convert.ToInt64(destinationRowCount) != sourceRowCount) throw new InvalidOperationException($"Reconciliación fallida para {table}: origen={sourceRowCount}, destino={destinationRowCount}.");
      if (hasIdentity) await new SqlCommand($"SET IDENTITY_INSERT [{targetSchema}].[{table}] OFF;", sql, tableTx).ExecuteNonQueryAsync();
      await tableTx.CommitAsync();
    }
    catch (Exception ex) { await tableTx.RollbackAsync(); Console.Error.WriteLine($"Error procesando {targetSchema}.{table}: {ex.Message}"); throw; }
    tableWatch.Stop(); Console.WriteLine($"{table}: migrada; filas_origen={sourceRowCount}; ms={tableWatch.ElapsedMilliseconds}");
}
if (apply && fkDdl.Length > 0)
{
    foreach (var statement in fkDdl.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries))
    {
        try { await new SqlCommand(statement, sql).ExecuteNonQueryAsync(); }
        catch (SqlException ex) { Console.Error.WriteLine($"FK no creada (SQL {ex.Number}): {statement}"); }
    }
}
Console.WriteLine($"Inventario completado: tablas={tableCount}; tipos_no_soportados={unsupportedCount}; claves_foraneas={foreignKeyCount}; modo={(apply ? "APPLY" : "PLAN")}");
if (!apply) { var path = Path.GetFullPath($"migration-{database}-{targetSchema}-schema.sql"); await File.WriteAllTextAsync(path, ddl.ToString()); Console.WriteLine($"DDL generada: {path}"); }
return 0;
static string Map(Column c) => c.DATA_TYPE.ToLowerInvariant() switch { "int" or "integer" or "mediumint" => "INT", "bigint" => "BIGINT", "tinyint" => "TINYINT", "smallint" => "SMALLINT", "bit" => "BIT", "year" => "SMALLINT", "float" => "REAL", "double" => "FLOAT", "decimal" or "numeric" => "DECIMAL(38,10)", "datetime" or "timestamp" => "DATETIME2", "date" => "DATE", "json" or "text" or "mediumtext" or "longtext" or "enum" or "set" => "NVARCHAR(MAX)", "blob" or "tinyblob" or "mediumblob" or "longblob" or "binary" or "varbinary" => "VARBINARY(MAX)", "varchar" or "char" => c.CHARACTER_MAXIMUM_LENGTH is > 0 and <= 4000 ? $"NVARCHAR({c.CHARACTER_MAXIMUM_LENGTH})" : "NVARCHAR(MAX)", _ => "NVARCHAR(MAX)" };
static bool Supported(string type) => new[]{"int","integer","mediumint","bigint","tinyint","smallint","bit","year","float","double","decimal","numeric","datetime","timestamp","date","json","text","mediumtext","longtext","enum","set","blob","tinyblob","mediumblob","longblob","binary","varbinary","varchar","char"}.Contains(type, StringComparer.OrdinalIgnoreCase);
record Column(string COLUMN_NAME,string DATA_TYPE,string IS_NULLABLE,ulong? CHARACTER_MAXIMUM_LENGTH,ulong? NUMERIC_PRECISION,string COLUMN_KEY,string EXTRA,string? COLUMN_DEFAULT);
record IndexRow(string INDEX_NAME,long NON_UNIQUE,string COLUMN_NAME,long SEQ_IN_INDEX);
record ForeignKeyRow(string CONSTRAINT_NAME,string REFERENCED_TABLE_NAME,string COLUMN_NAME,string REFERENCED_COLUMN_NAME);
