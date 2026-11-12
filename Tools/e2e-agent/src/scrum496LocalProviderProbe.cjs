'use strict';
const fs = require('node:fs');
const path = require('node:path');
const { configString, readBatch } = require('../run-scrum485-real.cjs');
const root = path.resolve(__dirname, '../../..');

// Solo metadata del servidor local. No abre Docker ni lee filas documentales.
function inspeccionarProveedorLocal() {
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  let connection;
  for (const file of ['appsettings.json', 'appsettings.Development.json']) {
    const source = fs.readFileSync(path.resolve(root, '../DocuArchi.Api', file), 'utf8');
    connection = configString(source, 'MySqlConnection_DA') || connection;
  }
  if (!connection || !/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection))
    throw Error('SCRUM496_LOCAL_CONNECTION_REQUIRED');
  const [provider, tables, indexes, remaining] = readBatch(connection, [
    'SELECT VERSION() AS Version, @@tx_isolation AS IsolationLevel, @@lower_case_table_names AS IdentifierCasing',
    "SELECT TABLE_NAME,ENGINE,TABLE_COLLATION FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('system_plantilla_radicado','system_plantilla_consecutivo_radicado','ra_rad_estados_modulo_radicacion')",
    "SELECT TABLE_NAME,INDEX_NAME,COLUMN_NAME,NON_UNIQUE,SEQ_IN_INDEX FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='system_plantilla_radicado' ORDER BY INDEX_NAME,SEQ_IN_INDEX",
    "SELECT COUNT(*) AS Total FROM information_schema.SCHEMATA WHERE SCHEMA_NAME REGEXP '^scrum496_(da|otra)_[0-9a-f]{32}$'"
  ]);
  const report = { issueKey: 'SCRUM-496', operation: 'read_only_local_provider_probe', recordedAtUtc: new Date().toISOString(),
    command: 'node Tools/e2e-agent/src/scrum496LocalProviderProbe.cjs', provider, tables, indexes, sourceRowsRead: 0,
    remainingSelectorFixtureSchemas: Number(remaining[0].Total) };
  const destination = path.join(root, 'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/proveedor-local.json');
  fs.mkdirSync(path.dirname(destination), { recursive: true });
  fs.writeFileSync(destination, JSON.stringify(report, null, 2) + '\n');
  return report;
}

if (require.main === module) {
  try { console.log(JSON.stringify(inspeccionarProveedorLocal())); }
  catch { console.error('SCRUM496_LOCAL_PROBE_FAILED'); process.exitCode = 1; }
}
module.exports = { inspeccionarProveedorLocal };
