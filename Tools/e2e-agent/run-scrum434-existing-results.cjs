'use strict';

// Reutiliza login/cliente/oráculo SQL de 495/509 y el frame productivo de 433.
// Lee resultados existentes. No crea tablas, documentos, extracciones ni permisos.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const net = require('node:net');
const crypto = require('node:crypto');
const { once } = require('node:events');
const { parseJsonc } = require('./src/parseLocalJsonc.cjs');
const { resolveEnvPlaceholders, configForAuthProfile } = require('./src/config');
const { login } = require('./src/auth');
const { createHttpClient } = require('./src/httpClient');
const { leerSql } = require('./run-scrum495-contextos-real.cjs');
const { verificarHttpPreparado } = require('./src/scrum435PreparedHttpChecks.cjs');
const ROOT = path.resolve(__dirname, '../..');
const API = path.resolve(ROOT, '../DocuArchi.Api');
const modo435 = process.argv.includes('--scrum435');
const issue = modo435 ? 'SCRUM-435' : 'SCRUM-434';
const DOCS = path.join(ROOT, 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core', modo435
  ? 'SCRUM-435-api-contexto-documental-preparado' : 'SCRUM-434-adaptador-extraccion-contexto-solicitud');
const fixture = JSON.parse(fs.readFileSync(path.join(__dirname, 'fixtures/scrum-434-resultados-preparados.inputs.json'), 'utf8'));
const emptyFixture = modo435 ? JSON.parse(fs.readFileSync(path.join(__dirname, 'fixtures/scrum-435-contexto-vacio.inputs.json'), 'utf8')) : null;
const sha = b => crypto.createHash('sha256').update(b).digest('hex');
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));
const ensure = (ok, code) => { if (!ok) throw Error(code); };

async function main() {
  const revocar = process.argv.includes('--revocacion-reversible');
  const caseIndex = process.argv.indexOf('--case');
  const cases = caseIndex < 0 ? fixture.cases : fixture.cases.filter(c => c.name === process.argv[caseIndex + 1]);
  ensure(cases.length > 0, 'SCRUM434_CASE_REQUIRED');
  const plan = { issue, publicPreparedHttpChecks: modo435, actorId: fixture.actorId, daUserId: fixture.daUserId,
    cases: cases.map(c => ({ name: c.name, scope: c.scope, documents: c.documents, sourceFixture: c.fixture })),
    existingExtractionReuse: true, newOcr: false, ddl: false, sourceDocumentsChanged: false,
    indexProjectionWrites: 'Solo indexador productivo, revisión CAS y eventos del escenario',
    permissionMutation: revocar ? { table: 'permisos_usuarios_gabinetes', filter: { USUARIOS_DA_Clave_Usuario: 8, NOMBRE_GABINETE: 'CORRESPO' },
      field: 'CONSULTA_IMAGEN', before: 1, temporary: 0, restore: 1, maximumUpdates: 2 } : null };
  if (!process.argv.includes('--live')) { console.log(JSON.stringify({ status: 'dry_run_no_connections_or_writes', plan }, null, 2)); return; }
  ensure(process.argv.includes('--authorized-existing-data'), 'SCRUM434_EXISTING_DATA_AUTHORIZATION_REQUIRED');
  if (revocar) ensure(process.argv.includes('--authorized-reversible-source-changes'), 'SCRUM434_PERMISSION_AUTHORIZATION_REQUIRED');
  const delivery = cp.spawnSync('node', [path.join(ROOT, 'Tools/jira-open/local-delivery.cjs'), 'api-check-project', ROOT,
    path.join(API, 'DocuArchi.Api.csproj'), issue], { cwd: ROOT, encoding: 'utf8', windowsHide: true });
  ensure(delivery.status === 0 && JSON.parse(delivery.stdout).state === 'verified', 'SCRUM434_LOCAL_DELIVERY_REQUIRED');
  const production = parseJsonc(fs.readFileSync(path.join(API, 'appsettings.Production.json'), 'utf8').replace(/^\uFEFF/, ''));
  const connection = production.ConnectionStrings.MySqlConnection_DA;
  ensure(/(?:server|host)\s*=\s*(localhost|127\.0\.0\.1)\s*;/i.test(connection)
    && /(?:database|initial catalog)\s*=\s*docuarchi\s*(;|$)/i.test(connection), 'SCRUM434_LOCAL_DOCUARCHI_REQUIRED');
  const runId = (modo435 ? 'scrum435-http-' : 'scrum434-read-') + crypto.randomUUID().replaceAll('-', '');
  const owned = path.join(ROOT, modo435 ? '.tmp/p435' : '.tmp/p434', runId.slice(-12));
  const out = path.join(DOCS, 'Evidencias/E2E-Resultados-Existentes', runId);
  fs.mkdirSync(owned, { recursive: true }); fs.mkdirSync(out, { recursive: true });
  fs.writeFileSync(path.join(ROOT, modo435 ? '.tmp/scrum435-e2e-current.json' : '.tmp/scrum434-e2e-current.json'), JSON.stringify({ runId, owned, evidence: path.relative(ROOT, out) }, null, 2));
  const secrets = [...Object.values(production.ConnectionStrings), production.Jwt.Key].filter(v => typeof v === 'string' && v.length > 0);
  function sanitize(value, key = '') {
    if (/password|token|authorization|cookie|connectionstring|secret|^user$|^username$|^login$|^email$/i.test(key) && typeof value === 'string') return '[OMITIDO]';
    if (key.toLowerCase() === 'text' && typeof value === 'string') return '[CONTENIDO DOCUMENTAL OMITIDO EN COPIA PUBLICABLE]';
    if (Array.isArray(value)) return value.map(v => sanitize(v));
    if (value && typeof value === 'object') return Object.fromEntries(Object.entries(value).map(([k, v]) => [k, sanitize(v, k)]));
    if (typeof value === 'string') return secrets.reduce((v, secret) => v.replaceAll(secret, '[OMITIDO]'), value)
      .replace(/\beyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\b/g, '[JWT OMITIDO]');
    return value;
  }
  const save = (name, value) => { fs.mkdirSync(path.dirname(path.join(out, name)), { recursive: true }); fs.writeFileSync(path.join(out, name), JSON.stringify(sanitize(value), null, 2) + '\n'); };
  const report = { issue, runId, status: 'running', startedAtUtc: new Date().toISOString(), plan, http: [], cases: [],
    mocks: false, syntheticJwt: false, newOcr: false, ddlExecuted: false, publicPreparedHttpEndpointIntegrated: false,
    rawDocumentOutputs: path.relative(ROOT, owned), publicDocumentContentRedacted: true, cleanup: {} };
  save('commands.json', { executable: process.execPath, arguments: process.argv.slice(1).map(a => path.isAbsolute(a) ? path.relative(ROOT, a) : a), plan });
  const runtime = path.join(API, 'bin/Debug/net10.0');
  const testBin = path.join(ROOT, 'Tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0');
  report.runtimeAssemblies = {};
  for (const name of ['MiApp.Services', 'MiApp.Repository', 'MiApp.Models', 'MiApp.DTOs']) {
    const a = sha(fs.readFileSync(path.join(runtime, name + '.dll'))), b = sha(fs.readFileSync(path.join(testBin, name + '.dll')));
    ensure(a === b, 'SCRUM434_API_TEST_ASSEMBLY_MISMATCH'); report.runtimeAssemblies[name] = a;
  }
  let host; let phase = 'preflight';
  try {
    for (const item of cases) {
      phase = item.name;
      ensure(/^scrum433-e2ed-[a-f0-9]{32}$/.test(item.scope) && item.documents.length <= 2 && item.documents.every(Number.isSafeInteger), 'SCRUM434_BOUNDED_FIXTURE_REQUIRED');
      const selection = JSON.parse(fs.readFileSync(path.join(__dirname, 'fixtures', item.fixture), 'utf8'));
      const request = { ...selection.request, limits: { maxDocuments: 20, maxFragmentsPerDocument: 20, maxCharacters: 100000 } };
      const additional = item.authorizedAdditionalRequest ? { ...item.authorizedAdditionalRequest, limits: request.limits } : null;
      const directory = path.join(owned, item.name); fs.mkdirSync(directory, { recursive: true });
      const ids = item.documents.join(',');
      const queries = [`SELECT ID,ENLASE,DISC,IDEX FROM CORRESPO WHERE ID IN (${ids}) ORDER BY ID`,
        "SELECT CONSULTA_IMAGEN FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO'",
        `SELECT id,document_id,status,content_version,dedupe_key,revision FROM ra_docproc_storage_intent WHERE scope_key='${item.scope}' ORDER BY id`];
      const before = leerSql(connection, queries); ensure(before[0].length === item.documents.length, 'SCRUM434_REAL_DOCUMENTS_REQUIRED');
      save(item.name + '/base-datos-antes.json', { readOnlyOracle: true, queries: queries.map((query, i) => ({ query, rows: before[i] })) });
      const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
      const origin = 'http://127.0.0.1:' + listener.address().port; await new Promise(resolve => listener.close(resolve));
      const env = { ...process.env, DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production', DbEngine: 'mysql',
        EmailDispatch__EnableDispatchService: 'false', EmailDispatch__Broker__UseAzureServiceBus: 'false',
        DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
        DocumentProcessing__StorageIntegration__Enabled: 'false', DocumentProcessing__StorageIntegration__Dispatch__Enabled: 'false',
        DocumentProcessing__StorageIntegration__BaseScopes__DA: item.scope, RuntimePaths__Root: directory,
        DataProtection__KeysPath: path.join(directory, 'keys'), Logging__EventLog__LogLevel__Default: 'None', Logging__LogLevel__Default: 'Warning' };
      for (const [k, v] of Object.entries(production.ConnectionStrings)) env['ConnectionStrings__' + k] = v;
      for (const [k, v] of Object.entries(production.Jwt)) env['Jwt__' + k] = String(v);
      const log = fs.openSync(path.join(directory, 'api.private.log'), 'w');
      host = cp.spawn('dotnet', [path.join(runtime, 'DocuArchi.Api.dll'), '--urls', origin], { cwd: API, env, windowsHide: true, stdio: ['ignore', log, log] });
      fs.closeSync(log);
      let ready = false;
      for (let n = 0; n < 180; n++) { ensure(host.exitCode === null, 'SCRUM434_OWNED_HOST_EXITED'); try { const response = await fetch(origin + '/swagger/v1/swagger.json', { signal: AbortSignal.timeout(1000) }); if (response.ok) { ready = true; break; } } catch {} await delay(250); }
      ensure(ready, 'SCRUM434_OWNED_HOST_NOT_READY');
      const local = parseJsonc(fs.readFileSync(path.join(__dirname, 'config.local.json'), 'utf8'));
      const auth = resolveEnvPlaceholders({ baseUrl: origin, auth: configForAuthProfile(local, 'carolina').auth, probe: { timeoutMs: 45000, disableKeepAlive: true } });
      if (auth.auth.body.Password) secrets.push(auth.auth.body.Password);
      const client = createHttpClient({ probe: { timeoutMs: 45000, disableKeepAlive: true } });
      const captured = { request: async options => { const r = await client.request(options); report.http.push({ case: item.name, label: 'normal_login',
        input: { method: options.method, path: new URL(options.url).pathname, body: sanitize(options.data) }, output: { status: r.statusCode, body: sanitize(r.data) } }); return r; } };
      const session = await login(auth, captured); secrets.push(session.token);
      const claims = JSON.parse(Buffer.from(session.token.split('.')[1], 'base64url').toString('utf8'));
      ensure(claims.usuarioid === '136' && claims.IdUsuarioDa === '8', 'SCRUM434_NORMAL_ACTOR_CHANGED');
      for (const [label, body] of [[modo435 ? 'prepared-before-index' : 'metadata-existing-api', request], ...(additional ? [[modo435 ? 'prepared-shared-before-index' : 'metadata-shared-context', additional]] : [])]) {
        const r = await client.request({ method: 'POST', url: origin + '/api/GestionCorrespondencia/solicitudes/contexto-documental',
          headers: { Authorization: 'Bearer ' + session.token, 'X-Request-Id': 'scrum434-' + item.name + '-' + label }, data: body });
        report.http.push({ case: item.name, label, input: { method: 'POST', path: '/api/GestionCorrespondencia/solicitudes/contexto-documental', body }, output: { status: r.statusCode, body: r.data } });
        ensure(r.statusCode === 200 && r.data?.success === true && r.data.data.sourceCoverage.authorizedDocumentsEvaluated === item.documents.length, 'SCRUM434_CONTEXT_NOT_AUTHORIZED');
      }
      const configPath = path.join(directory, 'configuration.private.json'), tokenPath = path.join(directory, 'login.private.token');
      fs.writeFileSync(configPath, JSON.stringify({ ...production, DbEngine: 'mysql' })); fs.writeFileSync(tokenPath, session.token);
      const eventOrigin = 'scrum433-434-' + runId.slice(-16) + '-' + item.name;
      const frame = { Scope: item.scope, ActorId: fixture.actorId, EventOrigin: eventOrigin, NormalLoginTokenFile: tokenPath,
        PreparationEnabled: false, VerifyPreparedResults: true, VerifyPreparedPermissionRevocation: revocar && item.permissionRevocationCase === true,
        Request: request, AdditionalPreparedRequest: additional, ExpectedDocuments: item.documents.length };
      const framePath = path.join(directory, 'frame.private.json'); fs.writeFileSync(framePath, JSON.stringify(frame));
      const output = path.join(directory, 'driver'); fs.mkdirSync(output, { recursive: true });
      const args = ['test', path.join(ROOT, 'Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'), '--no-build', '--no-restore', '--configuration', 'Debug',
        '--filter', 'FullyQualifiedName~SolicitudIndexacionWorkerE2ETests', '--logger', 'trx;LogFileName=' + item.name + '.trx', '--results-directory', path.join(directory, 'trx')];
      const run = cp.spawnSync('dotnet', args, { cwd: ROOT, windowsHide: true, encoding: 'utf8', timeout: 600000, maxBuffer: 8 * 1024 * 1024,
        env: { ...process.env, SCRUM433_WORKER_E2E: '1', SCRUM433_WORKER_FRAME: framePath, SCRUM433_WORKER_CONFIG: configPath, SCRUM433_WORKER_SALIDA: output,
          ...(revocar ? { SCRUM434_AUTORIZA_REVOCACION_REVERSIBLE: '1' } : {}) } });
      fs.writeFileSync(path.join(directory, 'driver.private.log'), String(run.stdout || '') + String(run.stderr || ''));
      for (const name of fs.readdirSync(output).filter(n => n.endsWith('.json'))) save(item.name + '/' + name, JSON.parse(fs.readFileSync(path.join(output, name), 'utf8')));
      const trx = path.join(directory, 'trx', item.name + '.trx');
      if (fs.existsSync(trx)) {
        if (!modo435 || run.status === 0) fs.copyFileSync(trx, path.join(out, item.name + '.trx'));
        else save(item.name + '/trx-privado.json', { reason: 'Posibles contenidos documentales en aserciones fallidas', path: path.relative(ROOT, trx), sha256: sha(fs.readFileSync(trx)) });
      }
      const resultPath = path.join(output, 'resultado.json'); const result = fs.existsSync(resultPath) ? JSON.parse(fs.readFileSync(resultPath, 'utf8')) : null;
      report.cases.push({ name: item.name, exitCode: run.status, result }); save('progreso.json', report.cases); save('intercambios-http.json', report.http);
      ensure(run.status === 0 && result?.status === 'passed', 'SCRUM434_REAL_FRAME_FAILED');
      if (modo435) {
        const projection = JSON.parse(fs.readFileSync(path.join(output, 'proyeccion-despues.json'), 'utf8'));
        const projectionQueries = projection.map(p => {
          ensure(/^[a-f0-9]{64}$/.test(p.parameters.scope), 'SCRUM435_PROJECTION_SCOPE_INVALID');
          return p.query.replaceAll('@scope', "'" + p.parameters.scope + "'");
        });
        const snapshotQueries = [...queries, ...projectionQueries, ...emptyFixture.queries];
        const publicHttp = await verificarHttpPreparado({ client, origin, token: session.token, request, additional,
          emptyRequest: process.argv.includes('--include-empty') ? emptyFixture.request : null, directory, save, report,
          caseName: item.name, snapshot: () => ({ readOnly: true, queries: snapshotQueries,
            rows: leerSql(connection, snapshotQueries) }) });
        report.cases.at(-1).publicHttp = publicHttp;
        save('progreso.json', report.cases); save('intercambios-http.json', report.http);
      }
      const after = leerSql(connection, queries); save(item.name + '/base-datos-despues.json', { readOnlyOracle: true, queries: queries.map((query, i) => ({ query, rows: after[i] })) });
      ensure(JSON.stringify(before) === JSON.stringify(after), 'SCRUM434_BUSINESS_OR_COMMON_ROWS_CHANGED');
      if (host.exitCode === null) { host.kill(); await Promise.race([once(host, 'exit'), delay(6000)]); }
      ensure(host.exitCode !== null || host.signalCode !== null, 'SCRUM434_HOST_STOP_FAILED'); host = null;
    }
    report.status = 'passed';
    if (modo435) report.publicPreparedHttpEndpointIntegrated = true;
  } catch (error) { report.status = 'failed'; report.failure = { phase, code: /^[A-Z0-9_]+$/.test(error.message) ? error.message : 'SCRUM434_UNEXPECTED_RUNNER_FAILURE' }; process.exitCode = 1; }
  finally {
    if (host?.exitCode === null) { host.kill(); await Promise.race([once(host, 'exit'), delay(6000)]); }
    report.cleanup.ownedHostStopped = !host || host.exitCode !== null || host.signalCode !== null;
    report.finishedAtUtc = new Date().toISOString(); save('resultado.json', report); save('intercambios-http.json', report.http);
    console.log(JSON.stringify({ status: report.status, cases: report.cases.map(c => ({ name: c.name, status: c.result?.status, fragments: c.result?.fragments })),
      cleanup: report.cleanup, failure: report.failure, evidence: path.relative(ROOT, out), privateOutputs: path.relative(ROOT, owned) }));
  }
}

main().catch(() => { console.error('SCRUM434_BOOTSTRAP_FAILED'); process.exitCode = 1; });
