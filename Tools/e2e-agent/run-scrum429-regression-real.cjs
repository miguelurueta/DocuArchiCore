// Reuses SCRUM-426 isolation/bootstrap for existing SCRUM-427 and SCRUM-394 suites.
// Source business database is read-only. All POST/PUT writes stay in owned Docker.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const net = require('node:net');
const { once } = require('node:events');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const agent = __dirname;
const core = path.resolve(agent, '../..');
const configCore = process.env.SCRUM429_CONFIG_CORE || core;
const apiRoot = path.resolve(configCore, '../DocuArchi.Api');
const binary = path.resolve(core, '../DocuArchi.Api/bin/Debug/net10.0/DocuArchi.Api.dll');
const marker = 'scrum429reg-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex');
const owned = path.join(core, '.tmp', marker);
const container = marker;
const database = 'scrum429reg_diagnostics';
const processes = [];
let containerStarted = false;
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));
function check(ok, label) { if (!ok) throw new Error('SCRUM429REG_' + label); }
function run(file, args, options = {}) {
  try { return cp.execFileSync(file, args, { encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'], timeout: 150000, ...options }).trim(); }
  catch (error) {
    const stderr = String(error.stderr || '');
    const mysqlNumber = stderr.match(/ERROR (\d+)/)?.[1];
    const missingAssembly = stderr.match(/Could not load file or assembly '([A-Za-z0-9._-]+)/)?.[1];
    if (fs.existsSync(owned)) fs.writeFileSync(path.join(owned, 'tool-failure.json'), JSON.stringify({
      program: path.basename(file), helper: args.filter(x => /\.(ps1|dll)$/.test(x)).map(x => path.basename(x)),
      status: error.status, timeout: error.code === 'ETIMEDOUT', mysqlNumber, missingAssembly
      , helperFailure: stderr.match(/SCRUM429REG_READ_ONLY_BATCH_FAILED query=\d+ type=[A-Za-z]+/)?.[0]
    }, null, 2));
    throw new Error('SCRUM429REG_TOOL_FAILED');
  } // Never print command, credentials or provider errors.
}
function query(connection, sql) {
  check(/^\s*(SELECT|SHOW CREATE TABLE)\s/i.test(sql) && !sql.includes(';'), 'READ_ONLY_QUERY_REQUIRED');
  const out = run('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(agent, 'src/mysqlQuery.ps1'), '-OutputFormat', 'JsonHex'],
    { input: sql, env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection } });
  return out ? out.split(/\r?\n/).map(x => JSON.parse(Buffer.from(x, 'hex').toString('utf8'))) : [];
}
function executeIsolated(sql) {
  check(containerStarted && /^scrum429reg-\d+-[a-f0-9]+$/.test(container), 'ISOLATION_REQUIRED');
  return run('docker', ['exec', '-i', '-e', 'MYSQL_PWD', container, 'mysql', '--default-character-set=utf8mb4', '-uroot', database],
    { input: sql, env: { ...process.env, MYSQL_PWD: process.env.SCRUM429REG_CONTAINER_PASSWORD } });
}
function configString(text, key) {
  const match = text.match(new RegExp('"' + key + '"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));
  return match ? JSON.parse(match[1]) : undefined;
}
async function freePort() {
  const server = net.createServer(); server.listen(0, '127.0.0.1'); await once(server, 'listening');
  const port = server.address().port; await new Promise(resolve => server.close(resolve)); return port;
}
async function startApi(name, environment, extra = {}) {
  const port = await freePort(); const baseUrl = 'http://127.0.0.1:' + port;
  const log = path.join(owned, name + '.jsonl'); const fd = fs.openSync(log, 'w');
  const child = cp.spawn('dotnet', [binary, '--urls', baseUrl, '--environment', environment],
    { cwd: apiRoot, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env,
      DOTNET_ENVIRONMENT: environment, ASPNETCORE_ENVIRONMENT: environment,
      Logging__LogLevel__Default: 'Critical', Logging__LogLevel__Microsoft: 'Critical',
      'Logging__LogLevel__MiApp.Services.Service.GestorDocumental.Expedientes.CrearExpedienteUseCase': 'Information',
      Logging__Console__FormatterName: 'json', DocumentProcessing__OcrWorker__Enabled: 'false',
      DocumentProcessing__OfficeWorker__Enabled: 'false', RuntimePaths__Root: path.join(owned, name),
      RuntimePaths__Logs: path.join(owned, name, 'logs'), StoragePaths__Logs: path.join(owned, name, 'logs'), ...extra } });
  fs.closeSync(fd); processes.push(child);
  const client = createHttpClient({ probe: { timeoutMs: 2000 } });
  for (let attempt = 0; attempt < 100; attempt++) {
    check(child.exitCode === null, 'API_EXITED_' + name.toUpperCase());
    // Production need not expose Swagger. A protected route must reach real JWT middleware.
    const response = await client.request({ method: 'POST', url: baseUrl + '/api/gestion-expedientes', data: {} });
    if (response.statusCode === 401) return { baseUrl, log };
    await delay(500);
  }
  throw new Error('SCRUM429REG_API_NOT_READY');
}
const ident = value => { check(/^[a-zA-Z_][a-zA-Z0-9_]*$/.test(value), 'IDENTIFIER_INVALID'); return '`' + value + '`'; };
const literal = value => value == null ? 'NULL' : typeof value === 'number' ? String(value) : "CONVERT(0x" + Buffer.from(String(value), 'utf8').toString('hex') + " USING utf8mb4)";
async function main() {
  check(process.argv.includes('--live'), 'EXPLICIT_LIVE_OPT_IN_REQUIRED');
  require('dotenv').config({ path: path.join(configCore, 'Tools/e2e-agent/.env'), quiet: true });
  check((process.env.E2E_USER || '').toUpperCase() === 'LUZ.AGUILERA', 'AUTHORIZED_ACCOUNT_REQUIRED');
  fs.mkdirSync(owned, { recursive: true });
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
    process.env[prefix + '_USER'] = process.env.E2E_USER;
    process.env[prefix + '_PASSWORD'] = process.env.E2E_PASSWORD;
  }
  console.log('SCRUM429REG: iniciando login real y API completa');
  const source = await startApi('login', 'Development');
  const cfg = configForAuthProfile(loadConfig(path.join(configCore, 'Tools/e2e-agent/config.scrum402.local.json')), 'instrumentosManager');
  cfg.baseUrl = source.baseUrl;
  const auth = await login(cfg, createHttpClient(cfg));
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  const alias = claims.defaulalias; const userId = Number(claims.uid || claims.usuarioid); const companyId = Number(claims.emp);
  check(alias === 'DA' && userId === 141 && companyId === 2, 'AUTHORIZED_CONTEXT_MISMATCH');
  const permissions = Array.isArray(claims.perm) ? claims.perm : [claims.perm];
  check(permissions.includes('gd.exp.registrar') && permissions.includes('gd.manager.gestion'), 'REAL_PERMISSIONS_REQUIRED');
  const configs = ['appsettings.json', 'appsettings.Development.json'].map(name => fs.readFileSync(path.join(apiRoot, name), 'utf8'));
  let sourceConnection; const jwt = {};
  for (const text of configs) {
    sourceConnection = configString(text, 'MySqlConnection_' + alias) || sourceConnection;
    const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  check(sourceConnection && jwt.Key && jwt.Issuer && jwt.Audience, 'PRIVATE_CONFIGURATION_REQUIRED');
  const fixtures = JSON.parse(fs.readFileSync(path.join(configCore, 'Tools/e2e-agent/scrum427-fixtures.local.json'), 'utf8'));
  const { validateFixtures } = require('./src/scrum427ExpedienteLifecycle'); validateFixtures(fixtures);
  const f = fixtures[0];
  process.env.SCRUM429REG_CONTAINER_PASSWORD = crypto.randomBytes(24).toString('hex');
  const dockerEnv = { ...process.env, MYSQL_ROOT_PASSWORD: process.env.SCRUM429REG_CONTAINER_PASSWORD };
  run('docker', ['run', '-d', '--name', container, '--label', 'scrum429reg.owner=' + marker,
    '-e', 'MYSQL_ROOT_PASSWORD', '-e', 'MYSQL_DATABASE=' + database, '-p', '127.0.0.1::3306', 'mysql:5.7'], { env: dockerEnv });
  containerStarted = true;
  const port = JSON.parse(run('docker', ['inspect', container]))[0].NetworkSettings.Ports['3306/tcp'][0].HostPort;
  let ready = false;
  for (let i = 0; i < 100; i++) {
    try { executeIsolated('SELECT 1;'); ready = true; break; } catch { await delay(500); }
  }
  check(ready, 'MYSQL_NOT_READY');
  // Preferred is accepted by both the existing PowerShell MySql.Data helper and
  // the current .NET provider; the removed enum value None breaks the latter.
  const isolatedConnection = `server=127.0.0.1;port=${port};database=${database};uid=root;pwd=${process.env.SCRUM429REG_CONTAINER_PASSWORD};SslMode=Preferred;CharSet=utf8;`;
  console.log('SCRUM429REG: copiando esquemas y filas de catálogo con lecturas del origen; sin credenciales de usuarios');
  const catalog = [
    ['ra_tipo_expediente', 'ID_TIPO_EXPEDIENTE', f.idTipoExpediente, ['ID_TIPO_EXPEDIENTE','ESTADO_TIPO','NOMBRE_TIPO_EXPEDIENTE','REQUIERE_UNIDAD_CONSERVACION']],
    ['tipos_unidad_documental','ID_TIPO_UNIDAD_DOCUMENTAL',f.idTipoUnidadDocumental,['ID_TIPO_UNIDAD_DOCUMENTAL','NOMBRE_TIPO_UNIDAD_DOCUMENTAL']],
    ['ra_registro_instrumento_archivistico','id_instrumento',f.idInstrumento,['id_instrumento','Estado_instrumento','registro_organigrama_ID_ORGANIGRAMA','id_tipo_instrumento']],
    ['ra_de_tipos_ciclos_archivo','Id_tipos_ciclo_archivo',f.idCiclo,['Id_tipos_ciclo_archivo','estado_ciclo_archivo','Nombre_Tipo_ciclo_archivo']],
    ['registro_organigrama','ID_ORGANIGRAMA',f.idOrganigrama,['ID_ORGANIGRAMA','ESTADO_ORGANIGRAMA','NOMBRE_ORGANIGRAMA']],
    ['areas_depart_radicacion','Codigo_Area',f.idArea,['Codigo_Area','Registro_Organigrama_Id_Organigrama','Estado_Area','Estado_Publico_Area','Nombre_Area']],
    ['series_documentales','Id_Series',f.idSerie,['Id_Series','Ra_registro_instrumento_archivistico_id_instrumento','Areas_Depart_Radicacion_Codigo_Area','Estado_Publico_Serie','NOMBRE_SERIE','Tiempo_Ret_Arch_Gestion','Tiempo_Ret_Arch_Central']],
    ['subseries_documentales','Id_SubSeries',f.idSubSerie,['Id_SubSeries','Series_Documentales_Id_Series','Ra_registro_instrumento_archivistico_id_instrumento','Estado_SubSerie','Estado_Publico_Sub_Serie','Nombre_Subserie','TIEMPO_RET_ARCH_GESTION','TIEMPO_RET_ARCH_CENTRAL']],
    ['tipo_unidad_conservacion','ID_TIPO_UNIDAD',f.idUnidadConservacion,['ID_TIPO_UNIDAD','NOMBRE_TIPO_UNIDAD','ACTIVO_PARA_EXPEDIENTE']],
    ['ra_de_fondo_documental','Id_fondo_documental',f.idFondo,['Id_fondo_documental','estado_ciclo_archivo','Nombre_fondo_documental']],
    ['remit_dest_interno','id_Remit_Dest_Int',userId,['id_Remit_Dest_Int','Nombre_Remitente','Cargo_Remite']],
    ['empresa_gestion_documental','ID_EMPRESA',companyId,['ID_EMPRESA','RAZON_SOCIAL_EMPRESA']]
  ];
  const tables = [...catalog.map(x => x[0]), 'ra_ruta_expediente','ra_consecutivo_expediente_archivo','expediente_archivo','ra_log_expediente'];
  const sourceBefore = query(sourceConnection, 'SELECT (SELECT COUNT(*) FROM expediente_archivo) AS expedienteRows,(SELECT COUNT(*) FROM ra_log_expediente) AS auditRows,(SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1) AS sequenceValue')[0];
  const disk = query(sourceConnection, 'SELECT DISCO FROM ra_ruta_expediente LIMIT 1')[0].DISCO;
  const xmlRoot = path.join(require('node:os').tmpdir(), marker, 'xml'); fs.mkdirSync(xmlRoot,{recursive:true});
  let seed = "SET FOREIGN_KEY_CHECKS=0; SET SESSION sql_mode='';\n";
  const sourceQueries = tables.map(table => 'SHOW CREATE TABLE ' + ident(table));
  for (const [table, key, id, columns] of catalog) {
    check(Number.isSafeInteger(id) && id > 0, 'FIXTURE_ID_REQUIRED');
    sourceQueries.push(`SELECT ${columns.map(ident).join(',')} FROM ${ident(table)} WHERE ${ident(key)}=${id}`);
  }
  const exported = JSON.parse(run('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(agent, 'src/scrum426ReadCatalog.ps1')],
    { input: JSON.stringify(sourceQueries), env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: sourceConnection } }));
  for (let index = 0; index < tables.length; index++) {
    const row = exported[index].rows[0];
    const ddl = Object.entries(row).find(([key]) => /^Create Table$/i.test(key))[1];
    seed += ddl + ';\n';
  }
  for (let index = 0; index < catalog.length; index++) {
    const [table] = catalog[index];
    const rows = exported[tables.length + index].rows;
    check(rows.length === 1, 'CATALOG_ROW_REQUIRED');
    const row = rows[0];
    seed += `INSERT INTO ${ident(table)} (${Object.keys(row).map(ident).join(',')}) VALUES (${Object.values(row).map(literal).join(',')});\n`;
  }
  seed += `INSERT INTO ra_ruta_expediente (DISCO,RUTA) VALUES (${Number(disk)},${literal(xmlRoot)});\n`;
  seed += `INSERT INTO ra_consecutivo_expediente_archivo (CONSECUTIVO_EXPEDIENTE) VALUES (${Number(sourceBefore.sequenceValue)});\n`;
  seed += 'SET FOREIGN_KEY_CHECKS=1;'; executeIsolated(seed);
  const overrides = { ConnectionStrings__MySqlConnection_DA: isolatedConnection, DbEngine: 'mysql' };
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  console.log('SCRUM429REG: iniciando API Production completa, sin sustituciones de DI ni autenticación de prueba');
  const target = await startApi('diagnostic', 'Production', overrides);
  const contextFile = path.join(owned, 'context.local.json');
  fs.writeFileSync(contextFile, JSON.stringify({ marker, fixture: f, userId, companyId, alias, xmlRoot, disk,
    container, database, apiBaseUrl: target.baseUrl, logFile: target.log, catalogTables: catalog.map(x => x[0]),
    sourceBefore, sourceDatabase: query(sourceConnection, 'SELECT DATABASE() AS name')[0].name }), { mode: 0o600 });
  let code = 0;
  const scenarios = [
    ['test/scrum427ExpedienteLifecycle.live.e2e.test.js', {SCRUM427_LIVE:'1',
      SCRUM427_AUTHORIZED_BASE_URL:target.baseUrl, SCRUM427_AUTHORIZED_USER_ID:String(userId),
      SCRUM427_AUTHORIZED_ALIAS:alias, SCRUM427_AUTHORIZED_DATABASE:database,
      SCRUM427_FIXTURE_FILE:path.join(configCore,'Tools/e2e-agent/scrum427-fixtures.local.json')}],
    ['test/scrum394ExpedientesSeleccion.live.e2e.test.js', {RUN_SCRUM394_LIVE_E2E:'1',SCRUM394_MYSQL_CONNECTION_STRING:isolatedConnection}]
  ];
  for (const [file,extra] of scenarios) {
    const result = cp.spawn(process.execPath,['--test',path.join(agent,file)],{
      cwd:core,windowsHide:true,stdio:'inherit',env:{...process.env,...extra,
      E2E_CONFIG:path.join(configCore,'Tools/e2e-agent/config.scrum402.local.json'),
      E2E_BASE_URL:target.baseUrl,E2E_BEARER_TOKEN:auth.token,SCRUM307_MYSQL_CONNECTION_STRING:isolatedConnection}});
    const [exit] = await once(result,'exit'); if(exit!==0){code=exit;break;}
  }
  const sourceAfter = query(sourceConnection, 'SELECT (SELECT COUNT(*) FROM expediente_archivo) AS expedienteRows,(SELECT COUNT(*) FROM ra_log_expediente) AS auditRows,(SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1) AS sequenceValue')[0];
  // Read-only counters are observational: concurrent user activity is reported, never deleted/reverted.
  const sourceEvidence = { sourceBefore, sourceAfter, sourceBusinessCommands: 'SELECT / SHOW CREATE TABLE only',
    unchangedDuringRun: JSON.stringify(sourceBefore) === JSON.stringify(sourceAfter),
    schemas: 'DDL copied from source into a disposable Docker MySQL 5.7; only projected catalog fields copied, no user credentials or historical expedientes',
    authentication: 'real login as LUZ.AGUILERA; issued JWT validated by unmodified Production API middleware',
    loginHostEnvironment: 'Development', diagnosticHostEnvironment: 'Production', serviceOverrides: [],
    logCapture: 'existing JSON Console provider captured by the runner; public response does not depend on reading stdout' };
  const report = path.join(agent, 'reports/scrum-429-expediente-regression', marker);
  fs.mkdirSync(report, { recursive: true });
  fs.writeFileSync(path.join(report, 'environment.json'), JSON.stringify(sourceEvidence, null, 2));
  check(code === 0, 'LIVE_TEST_FAILED');
  console.log('SCRUM429REG: E2E diagnóstico passed; informe ' + path.relative(core, report));
}
main().catch(error => {
  console.error(/^SCRUM429REG_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM429REG_RUN_FAILED'); process.exitCode = 1;
}).finally(async () => {
  for (const child of processes.reverse()) {
    if (child.exitCode === null) { child.kill(); await Promise.race([once(child, 'exit'), delay(5000)]); }
  }
  if (containerStarted) {
    const label = run('docker', ['inspect', '--format', '{{index .Config.Labels "scrum429reg.owner"}}', container]);
    check(label === marker, 'CONTAINER_OWNERSHIP_MISMATCH'); run('docker', ['rm', '-f', container]);
  }
  delete process.env.SCRUM429REG_CONTAINER_PASSWORD;
});



