'use strict';
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto'), cp = require('node:child_process'), net = require('node:net');
const root = path.resolve(__dirname, '../..'), apiRoot = path.resolve(root, '../DocuArchi.Api');
const shared = require('./run-scrum485-real.cjs');
const delivery = require('../jira-open/local-delivery.cjs');
const { discoverConsultaPreviaScenario, identifier } = require('./src/consultaPreviaDocumentalScenario.cjs');
const reportDir = path.join(root, '.tmp/scrum492-lecturas-reales', new Date().toISOString().replace(/[:.]/g, '-'));
fs.mkdirSync(reportDir, { recursive: true });
const hash = bytes => crypto.createHash('sha256').update(Buffer.isBuffer(bytes) ? bytes : JSON.stringify(bytes)).digest('hex');
const ensure = (ok, code) => { if (!ok) throw Error(code); };
const ci = (o, name) => o?.[Object.keys(o || {}).find(k => k.toLowerCase() === name.toLowerCase())];
const report = { issueKey: 'SCRUM-492', classification: 'real_backend_http_existing_mysql_not_frontend_e2e', environment: 'Production', startedAtUtc: new Date().toISOString(), phase: 'preflight', cases: [], documentWritesExecuted: 0, frontendExecuted: false };
const save = () => fs.writeFileSync(path.join(reportDir, 'resultado.json'), JSON.stringify(report, null, 2));
let server;
async function main() {
  ensure(process.argv.includes('--live') && process.argv.includes('--current-test-db'), 'REAL_LOCAL_DATABASE_OPT_IN_REQUIRED');
  const parameter = process.argv.indexOf('--plantillas');
  ensure(parameter >= 0 && process.argv[parameter + 1], 'EXPLICIT_TEMPLATE_IDS_REQUIRED');
  const ids = [...new Set(process.argv[parameter + 1].split(',').map(Number))];
  ensure(ids.length > 0 && ids.every(n => Number.isSafeInteger(n) && n > 0 && n <= 2147483647), 'INVALID_TEMPLATE_IDS');
  require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
  ensure(process.env.E2E_USER && process.env.E2E_PASSWORD, 'REAL_LOGIN_CONFIGURATION_REQUIRED');
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
    process.env[prefix + '_USER'] ??= process.env.E2E_USER; process.env[prefix + '_PASSWORD'] ??= process.env.E2E_PASSWORD;
  }
  let index = Number(process.env.GIT_CONFIG_COUNT || 0);
  for (const folder of [root, ...['DocuArchi.Api', 'DocuArchiCore.Abstractions', 'MiApp.DTOs', 'MiApp.Models', 'MiApp.Repository', 'MiApp.Services'].map(n => path.resolve(root, '..', n))]) {
    process.env['GIT_CONFIG_KEY_' + index] = 'safe.directory'; process.env['GIT_CONFIG_VALUE_' + index] = folder.replaceAll('\\', '/'); index++;
  }
  process.env.GIT_CONFIG_COUNT = String(index);
  const dll = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  if (fs.existsSync(dll)) process.env.SCRUM307_MYSQL_DATA_DLL = dll;
  const connections = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const text = fs.readFileSync(path.join(apiRoot, name), 'utf8');
    for (const alias of ['DA', 'WF']) connections[alias] = shared.configString(text, 'MySqlConnection_' + alias) || connections[alias];
    const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = shared.configString(section[1], key) || jwt[key];
  }
  ensure(connections.DA && /(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections.DA), 'LOCAL_DATABASE_REQUIRED');
  const rows = sql => {
    ensure(/^SELECT\s/i.test(sql) && !sql.includes(';'), 'READ_ONLY_SQL_REQUIRED');
    const output = cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'src/mysqlQuery.ps1')], {
      input: sql, encoding: 'utf8', stdio: ['pipe', 'pipe', 'pipe'], windowsHide: true,
      env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connections.DA }
    }).trim();
    return output ? output.split(/\r?\n/).map(line => line.split('\t')) : [];
  };
  const readIntegrityBatch = statements => {
    ensure(statements.every(sql => /^SELECT\s/i.test(sql) && !sql.includes(';')), 'READ_ONLY_SQL_REQUIRED');
    try {
      const output = cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'src/scrum426ReadCatalog.ps1')], {
        input: JSON.stringify(statements), encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'],
        maxBuffer: 32 * 1024 * 1024, timeout: 300000,
        env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connections.DA }
      });
      return JSON.parse(output).map(result => result.rows);
    } catch (error) {
      report.oracleExportFailure = { code: ['ENOBUFS', 'ETIMEDOUT'].includes(error.code) ? error.code : 'EXPORT_FAILED', exitCode: error.status ?? null };
      throw Error('READ_ONLY_ORACLE_EXPORT_FAILED');
    }
  };
  report.phase = 'discover_from_real_configuration'; save();
  const scenarios = ids.map(id => discoverConsultaPreviaScenario(rows, { idPlantilla: id, indexed: true }));
  report.scenarios = scenarios.map(s => ({ idPlantilla: s.idPlantilla, table: s.table, tipo: s.tipo, active: s.active, sqlTotal: s.totalRadicados, indexedDocumentId: s.idRadicado, source: s.source }));
  const statements = ['SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla FROM system_plantilla_radicado ORDER BY id_Plantilla',
    'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado'];
  for (const s of scenarios) {
    statements.push('SELECT * FROM ' + identifier(s.table) + ' WHERE System_Plantilla_Radicado_id_Plantilla = ' + s.idPlantilla + ' ORDER BY id_Radicado');
    statements.push('SELECT * FROM ra_registro_general_radicacion WHERE System_Plantilla_Radicado_id_Plantilla = ' + s.idPlantilla + ' ORDER BY id_Radicado_plantilla');
  }
  const before = readIntegrityBatch(statements);
  report.integrity = { scope: 'All columns/rows of selected templates and their index plus template configuration and sequences, in memory; public evidence contains only hashes.', beforeSha256: hash(before) };
  const receipt = delivery.apiCheck(root, 'SCRUM-492', path.join(apiRoot, 'DocuArchi.Api.csproj'));
  ensure(receipt.state === 'verified', 'VERIFIED_DEVELOPMENT_DELIVERY_REQUIRED');
  report.repositories = receipt.repos.map(r => ({ repo: r.name, sha: r.sha }));
  const extra = { DbEngine: 'mysql', ConnectionStrings__MySqlConnection_DA: connections.DA, ConnectionStrings__MySqlConnection_WF: connections.WF };
  for (const [key, value] of Object.entries(jwt)) extra['Jwt__' + key] = value;
  fs.mkdirSync(shared.owned, { recursive: true }); report.phase = 'start_managed_full_api'; save();
  server = await shared.startApi('scrum492-lecturas-reales', 'Production', extra);
  report.host = { completeApi: true, assemblySha256: hash(fs.readFileSync(path.join(apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll'))) };
  const tests = [
    ['query', 'consultaPreviaRadicadoQuery.live.e2e.test.js', 'RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E'],
    ['detalle', 'consultaPreviaRadicadoDetalle.live.e2e.test.js', 'RUN_CONSULTA_PREVIA_DETALLE_LIVE_E2E'],
    ['autocomplete', 'scrum406AutocompleteConsultaPrevia.live.e2e.test.js', 'RUN_SCRUM406_LIVE_E2E']
  ];
  for (const scenario of scenarios) for (const [operation, filename, optIn] of tests) {
    report.phase = operation + '_' + scenario.idPlantilla; save();
    const log = path.join(reportDir, report.phase + '.log'); const fd = fs.openSync(log, 'w');
    const command = ['--test', '--test-reporter=tap', path.join(__dirname, 'test', filename)];
    const code = await new Promise((resolve, reject) => {
      const child = cp.spawn(process.execPath, command, { cwd: __dirname, windowsHide: true, stdio: ['ignore', fd, fd], env: {
        ...process.env, [optIn]: '1', E2E_BASE_URL: server.baseUrl, CONSULTA_PREVIA_BASE_URL: server.baseUrl,
        CONSULTA_PREVIA_MYSQL_CONNECTION_STRING: connections.DA, SCRUM406_MYSQL_CONNECTION_STRING: connections.DA,
        CONSULTA_PREVIA_ID_PLANTILLA: String(scenario.idPlantilla), CONSULTA_PREVIA_TIPO: scenario.tipo,
        CONSULTA_PREVIA_DETALLE_RADICADO: scenario.radicado, SCRUM406_ID_PLANTILLA: String(scenario.idPlantilla),
        SCRUM406_TIPO: scenario.tipo, SCRUM406_NOMBRE_CANONICO: 'radicado', SCRUM406_TEXTO: scenario.radicado,
        E2E_DEFAULT_ALIAS: 'DA', E2E_ENVIRONMENT: 'local', E2E_TIMEOUT_MS: '60000'
      } });
      child.once('error', reject); child.once('exit', resolve);
    }).finally(() => fs.closeSync(fd));
    const output = fs.readFileSync(log, 'utf8');
    const passed = code === 0 && /# pass 1\b/.test(output) && /# skipped 0\b/.test(output);
    report.cases.push({ operation, idPlantilla: scenario.idPlantilla, table: scenario.table, tipo: scenario.tipo, passed, exitCode: code,
      runner: 'Tools/e2e-agent/test/' + filename, runnerSha256: hash(fs.readFileSync(path.join(__dirname, 'test', filename))),
      command: 'node --test Tools/e2e-agent/test/' + filename, configuredRealContext: true, privateLogSha256: hash(Buffer.from(output)),
      assertionCount: null, assertionCountLimit: 'One Node test aggregates multiple HTTP assertions; do not count it as one HTTP request.' });
    save(); ensure(passed, 'REAL_BACKEND_RUNNER_FAILED_' + operation.toUpperCase() + '_' + scenario.idPlantilla);
  }
  const after = readIntegrityBatch(statements); report.integrity.afterSha256 = hash(after);
  report.integrity.exactScopeUnchanged = hash(before) === hash(after); ensure(report.integrity.exactScopeUnchanged, 'DATA_CHANGED_DURING_READONLY_ACCEPTANCE');
  report.status = 'passed_available_real_backend_scenarios'; report.acceptanceComplete = false;
  report.pendingRealScenarios = ['inactive_template_with_documents', 'table_shared_between_templates', 'copy_detail_from_other_table_readonly'];
  report.phase = 'complete'; report.finishedAtUtc = new Date().toISOString(); save();
}
main().catch(error => { report.status = 'failed'; report.error = /^[A-Z0-9_]+$/.test(error.message) ? error.message : 'REAL_BACKEND_ACCEPTANCE_FAILED'; process.exitCode = 1; save(); }).finally(async () => {
  await shared.detenerApisPropias();
  if (server) report.host.stoppedVerified = await new Promise(resolve => {
    const url = new URL(server.baseUrl), socket = net.createConnection({ host: url.hostname, port: Number(url.port) });
    socket.once('connect', () => { socket.destroy(); resolve(false); }); socket.once('error', () => resolve(true));
    socket.setTimeout(1500, () => { socket.destroy(); resolve(false); });
  });
  if (server && !report.host.stoppedVerified) { report.status = 'failed'; report.error = 'OWN_API_HOST_NOT_STOPPED'; process.exitCode = 1; }
  report.launcherSha256 = hash(fs.readFileSync(__filename)); save();
  const publicPath = path.join(root, 'Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/Evidencias/aceptacion-lecturas-reales.json');
  fs.writeFileSync(publicPath, JSON.stringify(report, null, 2));
  console.log(JSON.stringify({ status: report.status, phase: report.phase, cases: report.cases.length, passed: report.cases.filter(c => c.passed).length, error: report.error, ownHostStopped: report.host?.stoppedVerified, frontendExecuted: false }));
});
