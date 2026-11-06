// Real login + complete Production API against the existing, user-authorized local test DA/WF databases.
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
const apiRoot = path.resolve(core, '../DocuArchi.Api');
const marker = 'scrum485-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex');
const owned = path.join(core, '.tmp', marker);
const processes = [];
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));
function check(ok, label) { if (!ok) throw new Error('SCRUM485_' + label); }
function run(file, args, options = {}) {
  try { return cp.execFileSync(file, args, { encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'], timeout: 150000, ...options }).trim(); }
  catch (error) {
    const stderr = String(error.stderr || '');
    const mysqlNumber = stderr.match(/ERROR (\d+)/)?.[1];
    const missingAssembly = stderr.match(/Could not load file or assembly '([A-Za-z0-9._-]+)/)?.[1];
    if (fs.existsSync(owned)) fs.writeFileSync(path.join(owned, 'tool-failure.json'), JSON.stringify({
      program: path.basename(file), helper: args.filter(x => /\.(ps1|dll)$/.test(x)).map(x => path.basename(x)),
      status: error.status, timeout: error.code === 'ETIMEDOUT', mysqlNumber, missingAssembly,
      unknownColumn: stderr.match(/Unknown column '([A-Za-z_][A-Za-z0-9_.]{0,100})'/)?.[1],
      sqlLine: stderr.match(/at line (\d+)/)?.[1]
      , helperFailure: stderr.match(/SCRUM426_READ_ONLY_BATCH_FAILED query=\d+ type=[A-Za-z]+(?: phase=[A-Za-z]+)?/)?.[0]
    }, null, 2));
    throw new Error('SCRUM485_TOOL_FAILED');
  } // Never print command, credentials or provider errors.
}
function query(connection, sql) {
  check(/^\s*(SELECT|SHOW CREATE TABLE)\s/i.test(sql) && !sql.includes(';'), 'READ_ONLY_QUERY_REQUIRED');
  const out = run('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(agent, 'src/mysqlQuery.ps1'), '-OutputFormat', 'JsonHex'],
    { input: sql, env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection } });
  return out ? out.split(/\r?\n/).map(x => JSON.parse(Buffer.from(x, 'hex').toString('utf8'))) : [];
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
  const child = cp.spawn('dotnet', [path.join(apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll'), '--urls', baseUrl, '--environment', environment],
    { cwd: apiRoot, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env,
      DOTNET_ENVIRONMENT: environment, ASPNETCORE_ENVIRONMENT: environment,
      Logging__LogLevel__Default: 'Critical', Logging__LogLevel__Microsoft: 'Critical',
      'Logging__LogLevel__MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService': 'Information',
      Logging__Console__FormatterName: 'json', DocumentProcessing__OcrWorker__Enabled: 'false',
      DocumentProcessing__OfficeWorker__Enabled: 'false', Radicacion__E2ERequestDump__Enabled: 'false', RuntimePaths__Root: path.join(owned, name),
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
  throw new Error('SCRUM485_API_NOT_READY');
}
const ident = value => { check(/^[a-zA-Z_][a-zA-Z0-9_]*$/.test(value), 'IDENTIFIER_INVALID'); return '`' + value + '`'; };
const literal = value => value == null ? 'NULL' : typeof value === 'number' ? String(value) : "CONVERT(0x" + Buffer.from(String(value), 'utf8').toString('hex') + " USING utf8mb4)";

// Batch the existing read-only exporter; source SQL never includes mutations.
function readBatch(connection, statements) {
  check(statements.every(sql => /^(SELECT|SHOW CREATE TABLE)\s/i.test(sql) && !sql.includes(';')), 'READ_ONLY_QUERY_REQUIRED');
  return JSON.parse(run('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(agent, 'src/scrum426ReadCatalog.ps1')], {
    input: JSON.stringify(statements), env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection }
  })).map(result => result.rows);
}
const hash = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const ci = (object, name) => object?.[Object.keys(object ?? {}).find(key => key.toLowerCase() === name.toLowerCase())];
const integer = value => { const n = Number(value); check(Number.isSafeInteger(n) && n > 0, 'POSITIVE_FIXTURE_ID_REQUIRED'); return n; };

async function main() {
  check(process.argv.includes('--live') && process.argv.includes('--current-test-db'), 'EXPLICIT_CURRENT_TEST_DB_OPT_IN_REQUIRED');
  require('dotenv').config({ path: path.join(agent, '.env'), quiet: true });
  const compatibleClient = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  if (!process.env.SCRUM307_MYSQL_DATA_DLL && fs.existsSync(compatibleClient)) process.env.SCRUM307_MYSQL_DATA_DLL = compatibleClient;
  check(process.env.E2E_USER && process.env.E2E_PASSWORD, 'REAL_LOGIN_CONFIGURATION_REQUIRED');
  fs.mkdirSync(owned, { recursive: true });
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
    process.env[prefix + '_USER'] = process.env.E2E_USER;
    process.env[prefix + '_PASSWORD'] = process.env.E2E_PASSWORD;
  }
  const privateConfig = ['appsettings.json', 'appsettings.Development.json'].map(name => fs.readFileSync(path.join(apiRoot, name), 'utf8'));
  const sourceConnections = {}, jwt = {};
  for (const text of privateConfig) {
    for (const alias of ['DA', 'WF']) sourceConnections[alias] = configString(text, 'MySqlConnection_' + alias) || sourceConnections[alias];
    const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  check(sourceConnections.DA && sourceConnections.WF && jwt.Key && jwt.Issuer && jwt.Audience, 'PRIVATE_CONFIGURATION_REQUIRED');
  const provenance = {};
  for (const repo of ['MiApp.Services', 'MiApp.Repository']) {
    const repoRoot = path.resolve(core, '..', repo);
    const assembly = path.join(apiRoot, 'bin/Debug/net10.0', repo + '.dll');
    const built = path.join(repoRoot, 'bin/Debug/net10.0', repo + '.dll');
    check(hash(assembly) === hash(built), 'RUNTIME_ASSEMBLY_MISMATCH');
    check(run('git', ['-C', repoRoot, 'status', '--porcelain']) === '', 'IMPLEMENTATION_WORKTREE_DIRTY');
    provenance[repo] = { commit: run('git', ['-C', repoRoot, 'rev-parse', 'HEAD']), assemblySha256: hash(assembly) };
  }
  provenance.api = { commit: run('git', ['-C', apiRoot, 'rev-parse', 'HEAD']), assemblySha256: hash(path.join(apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll')),
    preexistingLocalChanges: run('git', ['-C', apiRoot, 'diff', '--name-only']).split(/\r?\n/).filter(Boolean) };
  provenance.harness = { launcherSha256: hash(__filename), testSha256: hash(path.join(agent, 'test/scrum485PropietarioInicialRadicacion.live.e2e.test.js')) };
  const overrides = { ConnectionStrings__MySqlConnection_DA: sourceConnections.DA, ConnectionStrings__MySqlConnection_WF: sourceConnections.WF, DbEngine: 'mysql' };
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  console.log('SCRUM485: API completa Production con las bases de prueba actuales DA/WF y login real.');
  const source = await startApi('target', 'Production', overrides);
  const configPath = process.env.SCRUM485_SOURCE_CONFIG || path.join(agent, 'config.scrum402.local.json');
  const cfg = configForAuthProfile(loadConfig(configPath), 'instrumentosManager');
  cfg.baseUrl = source.baseUrl;
  let auth;
  try { auth = await login(cfg, createHttpClient(cfg)); } catch { throw Error('SCRUM485_REAL_LOGIN_FAILED'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  const actor = integer(claims.usuarioid);
  check(claims.defaulalias === 'DA' && claims.defaulaliaswf === 'WF', 'REAL_ALIAS_CONTEXT_REQUIRED');
  const dumpPath = process.env.SCRUM485_REQUEST_DUMP || path.resolve(core, '../e2e-dumps/radicacion-entrante-e2e-20260711-070737-908.json');
  const dump = JSON.parse(fs.readFileSync(dumpPath, 'utf8'));
  // The recipient is a fixture input, never an ownership rule in production.
  const destination = integer(process.env.SCRUM485_DESTINATION_ID || ci(ci(dump.request, 'Destinatario'), 'id_Remit_Dest_Int'));
  check(actor !== destination, 'DIFFERENTIAL_FIXTURE_REQUIRED');
  const [actors, templates, types] = readBatch(sourceConnections.DA, [
    `SELECT id_Remit_Dest_Int,Relacion_Workflow,Relacion_Id_Usuario_Radicacion,Areas_Dep_Radicacion_id_Areas_Dep FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (${actor},${destination})`,
    'SELECT * FROM system_plantilla_radicado WHERE util_default_radicado=1 ORDER BY id_Plantilla DESC LIMIT 1',
    `SELECT * FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=${integer(ci(ci(dump.request, 'Tipo_tramite'), 'tipo_doc_entrante'))}`
  ]);
  check(actors.length === 2 && templates.length === 1 && types.length === 1, 'SOURCE_FIXTURE_REQUIRED');
  const actorRow = actors.find(row => Number(row.id_Remit_Dest_Int) === actor);
  const template = templates[0], type = types[0];
  check(Number(ci(type, 'util_tipo_modulo_envio')) === 2 && Number(ci(type, 'requiere_respuesta')) === 1, 'WORKFLOW_RESPONSE_FIXTURE_REQUIRED');
  const templateId = integer(template.id_Plantilla), templateTable = template.Nombre_Plantilla_Radicado;
  ident(templateTable);
  const [identities, routes] = readBatch(sourceConnections.WF, [
    `SELECT u.idU_suario,u.Relacion_Gestion,u.Grupos_Workflow_Id_Grupo,u.Grupos_Workflow_Rutas_Workflow_id_Ruta,g.id_Actividad FROM usuario_workflow u INNER JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo WHERE u.Relacion_Gestion IN (${actor},${destination})`,
    'SELECT * FROM rutas_workflow WHERE Estado_Ruta=1'
  ]);
  check(identities.length === 2 && routes.length === 1, 'UNIQUE_WORKFLOW_CONTEXT_REQUIRED');
  const identity = identities.find(row => Number(row.Relacion_Gestion) === actor);
  const destinationIdentity = identities.find(row => Number(row.Relacion_Gestion) === destination);
  check(identity && destinationIdentity && Number(identity.idU_suario) === Number(actorRow.Relacion_Workflow), 'ACTOR_IDENTITY_MISMATCH');
  check(identity.id_Actividad !== destinationIdentity.id_Actividad && identity.Grupos_Workflow_Id_Grupo !== destinationIdentity.Grupos_Workflow_Id_Grupo, 'DIFFERENTIAL_GROUP_ACTIVITY_REQUIRED');
  const route = routes[0], routeId = integer(route.id_Ruta), routeTable = 'dat_adic_tar' + route.Nombre_Ruta;
  ident(routeTable); check(Number(identity.Grupos_Workflow_Rutas_Workflow_id_Ruta) === routeId, 'CANONICAL_ROUTE_MISMATCH');
  const target = source;
  const rawConfig = JSON.parse(fs.readFileSync(configPath, 'utf8'));
  rawConfig.baseUrl = target.baseUrl;
  // SQL verification can leave the login connection idle for over a minute.
  rawConfig.probe = { ...rawConfig.probe, disableKeepAlive: true, timeoutMs: 120000 };
  const targetConfigPath = path.join(owned, 'config.local.json');
  fs.writeFileSync(targetConfigPath, JSON.stringify(rawConfig), { mode: 0o600 });
  const request = structuredClone(dump.request);
  for (const name of ['ASUNTO', 'Remitente', 'Destinatario', 'Tipo_tramite', 'RE_flujo_trabajo', 'TipoRadicado', 'TipoPlantillaRadicado', 'Campos']) {
    const value = ci(request, name); for (const key of Object.keys(request)) if (key.toLowerCase() === name.toLowerCase()) delete request[key]; request[name] = value;
  }
  request.IdPlantilla = templateId;
  request.Destinatario.id_Remit_Dest_Int = destination;
  request.RE_flujo_trabajo = { NombreFlujo: '', id_tipo_flujo_workflow: 0 };
  request.radicadoRelacionados = []; request.expedienteRelacionado = { idExpediente: 0, Expediente: '' };
  request.FECHALIMITERESPUESTA = new Date(Date.now() + 7 * 86400000).toISOString().slice(0, 10);
  request.Campos = (request.Campos ?? []).map(field => ({ NombreCampo: ci(field, 'NombreCampo'), Valor: ci(field, 'Valor'), IdDetallePlantillaRadicado: ci(field, 'IdDetallePlantillaRadicado') ?? 0 }));
  const inputsPath = path.join(owned, 'inputs.local.json');
  fs.writeFileSync(inputsPath, JSON.stringify({ testApiOrigin: target.baseUrl, environment: 'current-local-test-db', keepCreated: !process.argv.includes('--cleanup-created'),
    servicesCommit: provenance['MiApp.Services'].commit, repositoryCommit: provenance['MiApp.Repository'].commit,
    requestDumpDisabled: true, templateTable, workflowRouteTable: routeTable, request }), { mode: 0o600 });
  console.log('SCRUM485: ejecutando HTTP real y comprobación de propietario, actividad y responsable persistidos.');
  const child = cp.spawn(process.execPath, ['--test', path.join(agent, 'test/scrum485PropietarioInicialRadicacion.live.e2e.test.js')], {
    cwd: core, windowsHide: true, stdio: 'inherit', env: { ...process.env,
      RUN_SCRUM485_LIVE_E2E: '1', SCRUM485_CURRENT_TEST_DB: '1', SCRUM485_CONFIG_PATH: targetConfigPath, SCRUM485_REPORT_DIRECTORY: path.join(agent, 'reports/scrum-485-owner-live', marker),
      SCRUM485_INPUTS_PATH: inputsPath, SCRUM485_MYSQL_DA_CONNECTION_STRING: sourceConnections.DA, SCRUM485_MYSQL_WF_CONNECTION_STRING: sourceConnections.WF }
  });
  const [exitCode] = await once(child, 'exit');
  const environment = { marker, status: exitCode === 0 ? 'passed' : 'failed', provenance,
    authentication: 'Real login; JWT validated by the complete Production API, no DI replacements',
    actorGestion: actor, actorWorkflow: Number(identity.idU_suario), actorGroup: Number(identity.Grupos_Workflow_Id_Grupo), actorActivity: Number(identity.id_Actividad),
    destinationGestion: destination, destinationWorkflow: Number(destinationIdentity.idU_suario), destinationActivity: Number(destinationIdentity.id_Actividad),
    databaseMode: 'existing-local-test-da-wf', allowedDatabaseMutations: 'real login and one new registration through the existing API; no catalog or historical task updates',
    keepCreated: !process.argv.includes('--cleanup-created'), requestDumpDisabled: true,
    historicalTasksCopied: false, runtimeEnvironment: 'Production', command: 'npm.cmd --prefix Tools/e2e-agent run e2e:scrum485 -- --live --current-test-db' };
  const report = path.join(agent, 'reports/scrum-485-owner-live', marker); fs.mkdirSync(report, { recursive: true });
  fs.writeFileSync(path.join(report, 'environment.json'), JSON.stringify(environment, null, 2));
  check(exitCode === 0, 'LIVE_TEST_FAILED');
  console.log('SCRUM485: E2E real aprobado.');
}
async function detenerApisPropias() {
  for (const child of processes.reverse()) {
    if (child.exitCode === null) { child.kill(); await Promise.race([once(child, 'exit'), delay(5000)]); }
  }
}
module.exports = { readBatch, configString, startApi, detenerApisPropias, owned };
if (require.main === module) {
  main().catch(error => {
    console.error(/^SCRUM485_[A-Za-z_]+$/.test(error.message) ? error.message : 'SCRUM485_RUN_FAILED'); process.exitCode = 1;
  }).finally(detenerApisPropias);
}
