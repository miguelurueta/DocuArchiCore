// E2E con cuentas y bases existentes. No crea schemas, usuarios, perfiles ni JWT.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const net = require('node:net');
const assert = require('node:assert/strict');
const { spawn, spawnSync } = require('node:child_process');
require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });

const root = path.resolve(__dirname, '../..');
const docs = 'Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar';
const endpoint = '/api/account/me/preferencias/sidebar';
const option = name => { const i = process.argv.indexOf(name); return i < 0 ? null : process.argv[i + 1]; };
const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));
const sha = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const secretsToRedact = [];
function sanitize(value, key = '') {
  if (/password|pasw|token|authorization|cookie|connectionstring|secret/i.test(key)) return '[OCULTO]';
  if (Array.isArray(value)) return value.map(item => sanitize(item));
  if (value && typeof value === 'object') return Object.fromEntries(Object.entries(value).map(([field, item]) => [field, sanitize(item, field)]));
  if (typeof value === 'string') return secretsToRedact.reduce((text, secret) => text.replaceAll(secret, '[OCULTO]'), value);
  return value;
}
function resolve(value) {
  if (typeof value !== 'string') return value;
  return value.replace(/\$\{([A-Z0-9_]+)\}/gi, (_, key) => { if (!process.env[key]) throw Error('LOCAL_CREDENTIAL_NOT_AVAILABLE'); return process.env[key]; });
}

async function main() {
  if (!process.argv.includes('--live') || !process.argv.includes('--existing-data-authorized'))
    throw Error('EXPLICIT_EXISTING_DATA_AUTHORIZATION_REQUIRED');
  const users = (option('--users') || 'LUZ.AGUILERA,carolina.cruz').split(',');
  assert.ok(users.length > 0 && users.length <= 2 && users[0] === 'LUZ.AGUILERA' && users.every(u => ['LUZ.AGUILERA', 'carolina.cruz'].includes(u)));
  const sourceConfig = path.resolve(root, '../DocuArchi.Api/appsettings.Production.json');
  const runtime = path.resolve(root, '../DocuArchi.Api/bin/Debug/net10.0');
  const migration = path.join(root, docs, 'Sql/001-crear-preferencia-sidebar.sql');
  const helper = path.join(root, 'Tools/e2e-agent/helpers/Scrum508ExistingData/bin/Debug/net10.0/Scrum508ExistingData.dll');
  const run = new Date().toISOString().replaceAll(':', '-');
  const output = path.join(root, docs, 'Evidencias/E2E-Datos-Existentes/Ejecuciones', run);
  const privateDir = path.join(root, '.tmp/scrum508-existing-data', run);
  fs.mkdirSync(output, { recursive: true }); fs.mkdirSync(privateDir, { recursive: true });
  const config = JSON.parse(fs.readFileSync(path.join(__dirname, 'config.local.json')));
  const accounts = users.map(user => {
    const source = user === 'LUZ.AGUILERA' ? config.auth.body : { ...config.auth.body, ...config.authProfiles.carolina.body };
    const body = Object.fromEntries(Object.entries(source).map(([key, value]) => [key, resolve(value)]));
    assert.equal(body.User, user); assert.equal(body.IdEmpresa, 2); assert.equal(body.IdModulo, 12);
    if (typeof body.Password === 'string' && body.Password.length > 3) secretsToRedact.push(body.Password);
    return { user, id: user === 'LUZ.AGUILERA' ? 141 : 136, credentials: body };
  });
  const report = { issueKey: 'SCRUM-508', kind: 'existing_data_backend_e2e', status: 'running', startedAtUtc: new Date().toISOString(),
    database: 'docuarchi', tableModified: 'docuarchi.ra_usuario_preferencia_sidebar', syntheticAccounts: false,
    clonedDatabase: false, mocks: false, hostingEnvironment: 'Production', users: accounts.map(({ user, id }) => ({ user, id })),
    artifacts: {}, steps: [], httpExchanges: [], sourceHashes: { runner: sha(__filename), migration: sha(migration),
      sqlHelper: sha(path.join(__dirname, 'helpers/Scrum508ExistingData/Program.cs')), sqlHelperBinary: sha(helper) }, runtimeHashes: {} };
  for (const file of ['DocuArchi.Api.dll', 'MiApp.Services.dll', 'MiApp.Repository.dll', 'MiApp.Models.dll', 'MiApp.DTOs.dll', 'MySql.Data.dll']) report.runtimeHashes[file] = sha(path.join(runtime, file));
  let api, origin, snapshotCount = 0;
  const baseline = new Map(), current = new Map(), tokens = new Map(), changed = new Set();
  const sql = (action, filename) => {
    const file = path.join(output, filename);
    const result = spawnSync('dotnet', [helper, action, sourceConfig, runtime, migration, file], { cwd: root, windowsHide: true, encoding: 'utf8', timeout: 60000 });
    if (result.status !== 0) throw Error(`DATABASE_${action.toUpperCase()}_FAILED`);
    return JSON.parse(fs.readFileSync(file));
  };
  const snapshot = label => {
    const filename = `${String(++snapshotCount).padStart(2, '0')}-${label}.sql.json`;
    const data = sql('snapshot', filename); report.artifacts[label] = filename; return data;
  };
  const request = async (method, route, account, body) => {
    const headers = { 'Content-Type': 'application/json', ...(account ? { Authorization: `Bearer ${tokens.get(account.id)}` } : {}) };
    const entry = { id: report.httpExchanges.length + 1, startedAtUtc: new Date().toISOString(), userId: account?.id ?? null,
      request: { method, path: route, headers: sanitize(headers), body: sanitize(body ?? null) } };
    report.httpExchanges.push(entry);
    const start = Date.now();
    try {
      const response = await fetch(origin + route, { method, headers, body: body === undefined ? undefined : JSON.stringify(body), signal: AbortSignal.timeout(20000) });
      const raw = await response.text();
      entry.response = { status: response.status, headers: Object.fromEntries(['content-type', 'cache-control', 'x-request-id', 'location'].map(k => [k, response.headers.get(k)])), body: null };
      const data = raw ? JSON.parse(raw) : null;
      entry.response = { status: response.status, headers: Object.fromEntries(['content-type', 'cache-control', 'x-request-id'].map(k => [k, response.headers.get(k)])), body: sanitize(data) };
      if (route === endpoint) { assert.equal(response.headers.get('cache-control'), 'no-store'); assert.equal(data.meta.RequestId, response.headers.get('x-request-id')); }
      return { status: response.status, body: data };
    } catch (error) {
      entry.failure = { type: error.name, code: error.cause?.code, message: sanitize(error.message) };
      throw error;
    } finally { entry.durationMs = Date.now() - start; }
  };
  const step = async (name, action) => {
    const start = Date.now();
    try { const details = await action(); report.steps.push({ name, status: 'passed', durationMs: Date.now() - start, ...details }); }
    catch (error) { report.steps.push({ name, status: 'failed', durationMs: Date.now() - start }); throw Error('FAILED_STEP: ' + name, { cause: error }); }
  };
  const login = async account => {
    const response = await request('POST', '/api/accout/ValidaUserAplicacion', null, account.credentials);
    assert.equal(response.status, 200); assert.equal(response.body.message, 'AUTH_SUCCESS');
    const token = response.body.data.token; const claims = JSON.parse(Buffer.from(token.split('.')[1], 'base64url'));
    secretsToRedact.push(token);
    assert.equal(claims.uid, String(account.id)); assert.equal(claims.emp, '2'); assert.equal(claims.mod, '12'); tokens.set(account.id, token);
  };
  const get = async account => { const r = await request('GET', endpoint, account); assert.equal(r.status, 200); return r.body.data; };
  const put = async (account, color, pattern, expectedRevision) => {
    const r = await request('PUT', endpoint, account, { sidebarColor: color, sidebarPattern: pattern, expectedRevision });
    if (r.status === 200) { current.set(account.id, r.body.data); changed.add(account.id); }
    return r;
  };
  const verifyRow = (data, account, expected) => {
    const row = data.rows.find(r => Number(r.usuario_gestion_id) === account.id); assert.ok(row);
    assert.equal(row.sidebar_color, expected.sidebarColor); assert.equal(row.sidebar_pattern, expected.sidebarPattern); assert.equal(Number(row.revision), expected.revision);
  };
  const stop = async () => {
    if (!api || api.exitCode !== null || api.signalCode !== null) return;
    api.kill(); const deadline = Date.now() + 10000;
    while (api.exitCode === null && api.signalCode === null && Date.now() < deadline) await sleep(100);
    if (api.exitCode === null && api.signalCode === null) throw Error('OWNED_API_NOT_STOPPED');
  };
  const start = async () => {
    const port = await new Promise(resolve => { const listener = net.createServer(); listener.listen(0, '127.0.0.1', () => { const port = listener.address().port; listener.close(() => resolve(port)); }); });
    origin = `http://127.0.0.1:${port}`;
    const env = { ...process.env, DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production', DbEngine: 'mysql',
      EmailDispatch__Broker__UseAzureServiceBus: 'false', DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false', RuntimePaths__Root: privateDir,
      DataProtection__KeysPath: path.join(privateDir, 'keys') };
    // Las conexiones son las existentes del archivo privado; no se remapean a fixtures.
    const production = JSON.parse(fs.readFileSync(sourceConfig));
    secretsToRedact.push(...Object.values(production.ConnectionStrings).filter(v => typeof v === 'string' && v.length > 3));
    if (production.Jwt?.Key) secretsToRedact.push(production.Jwt.Key);
    for (const key of Object.keys(env)) if (/^ConnectionStrings__/i.test(key)) delete env[key];
    for (const [key, value] of Object.entries(production.ConnectionStrings)) env[`ConnectionStrings__${key}`] = value;
    for (const name of ['Temp', 'Uploads', 'Avatars', 'Exports', 'Logs']) { const dir = path.join(privateDir, name); fs.mkdirSync(dir, { recursive: true }); env[`StoragePaths__${name}`] = dir; }
    const log = fs.openSync(path.join(privateDir, `api-${Date.now()}.private.log`), 'w');
    try { api = spawn('dotnet', [path.join(runtime, 'DocuArchi.Api.dll'), '--urls', origin], { cwd: path.resolve(runtime, '../../..'), env, windowsHide: true, stdio: ['ignore', log, log] }); }
    finally { fs.closeSync(log); }
    api.on('error', () => {});
    const deadline = Date.now() + 90000;
    while (Date.now() < deadline) {
      if (api.exitCode !== null || api.signalCode !== null) throw Error('REAL_API_NOT_AVAILABLE');
      try { const r = await fetch(origin + '/swagger/v1/swagger.json', { signal: AbortSignal.timeout(1500) }); if (r.ok && (await r.json()).paths[endpoint]) return; } catch { }
      await sleep(250);
    }
    throw Error('REAL_API_NOT_READY');
  };
  try {
    await step('Lectura de cuentas, módulo y estado previo de la tabla existente', async () => {
      const before = sql('inspect', '00-antes.sql.json'); assert.equal(before.module[0].RequiereSegundoFactor, 0); report.artifacts.before = '00-antes.sql.json';
      for (const account of accounts) baseline.set(account.id, before.rows.find(r => Number(r.usuario_gestion_id) === account.id) ?? null);
      if (!before.tableExists) {
        if (!process.argv.includes('--install-missing-table')) throw Error('TABLE_INSTALLATION_AUTHORIZATION_REQUIRED');
        sql('install-authorized', '01-instalacion.sql.json'); report.artifacts.installation = '01-instalacion.sql.json';
      }
    });
    await step('Program.cs Production y login de las cuentas existentes', async () => { await start(); for (const account of accounts) await login(account); return { processId: api.pid }; });
    await step('GET coincide con las filas previas o ausencia real', async () => {
      for (const account of accounts) { const actual = await get(account), previous = baseline.get(account.id);
        assert.equal(actual.revision, previous ? Number(previous.revision) : 0); assert.equal(actual.sidebarColor, previous?.sidebar_color ?? 'blue'); assert.equal(actual.sidebarPattern, previous?.sidebar_pattern ?? 'none'); current.set(account.id, actual); }
    });
    const accountA = accounts[0];
    await step('PUT sobre el usuario real y verificación SQL del commit', async () => {
      const before = current.get(accountA.id); const r = await put(accountA, 'violet', 'school', before.revision); assert.equal(r.status, 200);
      assert.equal(r.body.data.revision, before.revision + 1); assert.equal(r.body.data.sidebarColor, 'violet'); assert.equal(r.body.data.sidebarPattern, 'school');
      verifyRow(snapshot('despues-primer-put'), accountA, r.body.data); assert.deepEqual(await get(accountA), r.body.data);
    });
    await step('Solicitud inválida conserva exactamente la fila del usuario real', async () => {
      const before = current.get(accountA.id); const r = await request('PUT', endpoint, accountA, { sidebarColor: 'gray', sidebarPattern: 'none', expectedRevision: before.revision, usuarioId: 136 });
      assert.equal(r.status, 400); assert.equal(r.body.message, 'SIDEBAR_PREFERENCE_INVALID'); verifyRow(snapshot('despues-rechazo-400'), accountA, before);
    });
    await step('Actualización real y rechazo de revisión obsoleta', async () => {
      const before = current.get(accountA.id); const r = await put(accountA, 'lightBlue', 'geometry', before.revision); assert.equal(r.status, 200);
      verifyRow(snapshot('despues-actualizacion'), accountA, r.body.data);
      const conflict = await put(accountA, 'white', 'nature', before.revision); assert.equal(conflict.status, 409); assert.equal(conflict.body.message, 'SIDEBAR_PREFERENCE_CONFLICT');
      verifyRow(snapshot('despues-conflicto-409'), accountA, current.get(accountA.id));
    });
    await step('Concurrencia real sobre la misma fila: 200 y 409', async () => {
      const revision = current.get(accountA.id).revision;
      const responses = await Promise.all([put(accountA, 'sky', 'documents', revision), put(accountA, 'gray', 'technology', revision)]);
      assert.deepEqual(responses.map(r => r.status).sort(), [200, 409]); assert.equal(current.get(accountA.id).revision, revision + 1);
      verifyRow(snapshot('despues-concurrencia'), accountA, current.get(accountA.id)); return { statuses: responses.map(r => r.status) };
    });
    if (accounts.length === 2) await step('Aislamiento entre dos usuarios existentes', async () => {
      const accountB = accounts[1], before = current.get(accountB.id); assert.deepEqual(await get(accountB), before);
      const r = await put(accountB, 'white', 'nature', before.revision); assert.equal(r.status, 200);
      const db = snapshot('despues-put-segundo-usuario'); verifyRow(db, accountB, r.body.data); verifyRow(db, accountA, current.get(accountA.id));
    });
    await step('Reinicio de proceso, nuevo login y persistencia de las filas reales', async () => {
      const oldPid = api.pid; await stop(); await start(); assert.notEqual(api.pid, oldPid);
      for (const account of accounts) { await login(account); assert.deepEqual(await get(account), current.get(account.id)); }
      snapshot('despues-reinicio'); return { oldPid, newPid: api.pid };
    });
    report.status = 'passed';
  } catch (error) { report.status = 'failed'; report.failure = error.message.startsWith('FAILED_STEP:') ? error.message : 'EXISTING_DATA_E2E_FAILED'; }
  finally {
    report.restoration = [];
    for (const account of accounts.filter(a => changed.has(a.id))) {
      try {
        const observed = await get(account); assert.deepEqual(observed, current.get(account.id));
        const previous = baseline.get(account.id); const restored = await put(account, previous?.sidebar_color ?? 'blue', previous?.sidebar_pattern ?? 'none', observed.revision);
        assert.equal(restored.status, 200); verifyRow(snapshot('restauracion-' + account.id), account, restored.body.data);
        report.restoration.push({ userId: account.id, status: 'passed', data: restored.body.data, originalRowExisted: previous !== null });
      } catch { report.status = 'failed'; report.restoration.push({ userId: account.id, status: 'requires_review' }); }
    }
    try { snapshot('estado-final'); } catch { report.finalSqlSnapshot = 'failed'; report.status = 'failed'; }
    try { await stop(); report.ownedProcessStopped = true; } catch { report.status = 'failed'; report.ownedProcessStopped = false; }
    report.completedAtUtc = new Date().toISOString();
    fs.writeFileSync(path.join(output, 'resultado.json'), JSON.stringify(report, null, 2) + '\n');
    const lines = ['# SCRUM-508 — HTTP y filas sobre datos existentes', '', `Resultado: ${report.status}. Tabla: ${report.tableModified}.`, '',
      'Credenciales y tokens ocultos. Las identidades y filas corresponden a las bases existentes, sin clonación ni datos sintéticos.', ''];
    for (const entry of report.httpExchanges) lines.push(`## HTTP ${entry.id}: ${entry.request.method} ${entry.request.path}`, '', '```json', JSON.stringify(entry, null, 2), '```', '');
    for (const [label, file] of Object.entries(report.artifacts)) lines.push(`## SQL: ${label}`, '', '```json', fs.readFileSync(path.join(output, file), 'utf8'), '```', '');
    fs.writeFileSync(path.join(output, 'entradas-salidas-y-tablas.md'), lines.join('\n'));
    console.log(JSON.stringify({ status: report.status, passedSteps: report.steps.filter(s => s.status === 'passed').length, httpExchanges: report.httpExchanges.length, report: path.relative(root, path.join(output, 'entradas-salidas-y-tablas.md')) }, null, 2));
    process.exitCode = report.status === 'passed' ? 0 : 1;
  }
}

if (require.main === module) main().catch(() => { console.error('SCRUM508_EXISTING_DATA_PREPARATION_FAILED'); process.exitCode = 2; });
