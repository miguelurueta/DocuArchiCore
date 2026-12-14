// E2E local: Program.cs real + login real + MySQL. No TestServer, mocks ni JWT fabricados.
const fs = require('node:fs');
const path = require('node:path');
const net = require('node:net');
const crypto = require('node:crypto');
const assert = require('node:assert/strict');
const { spawn, spawnSync } = require('node:child_process');

const ROOT = path.resolve(__dirname, '../..');
const DOCS = 'Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar';
const ROUTE = '/api/account/me/preferencias/sidebar';
const LOGIN = '/api/accout/ValidaUserAplicacion';
const option = name => { const i = process.argv.indexOf(name); return i < 0 ? null : process.argv[i + 1]; };
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));

async function ejecutar() {
  if (!process.argv.includes('--live')) throw new Error('REQUIERE_LIVE_Y_AUTORIZACION_PREVIA_DE_FIXTURE_MYSQL_LOCAL');
  const config = path.resolve(ROOT, option('--config') || '../DocuArchi.Api/appsettings.Production.json');
  const runtime = path.resolve(ROOT, option('--runtime') || '../DocuArchi.Api/bin/Debug/net10.0');
  const helper = path.resolve(ROOT, option('--helper') || 'Tools/e2e-agent/helpers/Scrum508Fixture/bin/Debug/net10.0/Scrum508Fixture.dll');
  const migration = path.resolve(ROOT, `${DOCS}/Sql/001-crear-preferencia-sidebar.sql`);
  const output = path.resolve(ROOT, option('--output') || `${DOCS}/Evidencias/E2E`);
  const privateDir = path.join(ROOT, '.tmp/scrum508-e2e', crypto.randomUUID());
  fs.mkdirSync(privateDir, { recursive: true });
  fs.mkdirSync(output, { recursive: true });
  const privateFile = path.join(privateDir, 'fixture-private.json');
  const report = { issueKey: 'SCRUM-508', kind: 'live_backend_e2e', status: 'running', startedAtUtc: new Date().toISOString(),
    hostingEnvironment: 'Production', apiEntryPoint: 'DocuArchi.Api.dll (Program.cs)',
    authentication: 'POST real de credenciales; token emitido por TokenService de producción',
    persistence: 'MySQL 5.1.37-community; tabla creada con DDL productivo exacto',
    mocks: false, syntheticAccounts: true, operationalDatabaseWrites: false, steps: [], runtimeAssemblies: {}, sourceHeads: {}, runnerSources: {} };
  for (const file of ['DocuArchi.Api.dll', 'MiApp.Services.dll', 'MiApp.Repository.dll', 'MiApp.DTOs.dll', 'MiApp.Models.dll', 'DocuArchiCore.Abstractions.dll', 'MySql.Data.dll'])
    report.runtimeAssemblies[file] = crypto.createHash('sha256').update(fs.readFileSync(path.join(runtime, file))).digest('hex');
  for (const repo of ['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.DTOs', 'MiApp.Models', 'DocuArchiCore.Abstractions']) {
    const result = spawnSync('git', ['-C', path.resolve(ROOT, '..', repo), 'rev-parse', 'HEAD'], { encoding: 'utf8', windowsHide: true });
    if (result.status !== 0 || !/^[a-f0-9]{40}$/.test(result.stdout.trim())) throw new Error('SOURCE_PROVENANCE_FAILED');
    report.sourceHeads[repo] = result.stdout.trim();
  }
  for (const file of ['Tools/e2e-agent/run-scrum508-sidebar.cjs', 'Tools/e2e-agent/helpers/Scrum508Fixture/Program.cs',
    'Tools/e2e-agent/helpers/Scrum508Fixture/Scrum508Fixture.csproj', `${DOCS}/Sql/001-crear-preferencia-sidebar.sql`])
    report.runnerSources[file] = crypto.createHash('sha256').update(fs.readFileSync(path.join(ROOT, file))).digest('hex');
  let api;
  let baseUrl;
  let count = 0;
  let env;
  const fixture = (action, file) => {
    const result = spawnSync('dotnet', [helper, action, config, runtime, migration, privateFile, path.join(output, file)],
      { cwd: ROOT, encoding: 'utf8', windowsHide: true, timeout: 60000 });
    if (result.status !== 0) throw new Error(`FIXTURE_${action.toUpperCase()}_FAILED_${result.status}`);
  };
  const step = async (name, action) => {
    const start = Date.now();
    try { const details = await action(); report.steps.push({ name, status: 'passed', durationMs: Date.now() - start, ...details }); }
    catch (error) { report.steps.push({ name, status: 'failed', durationMs: Date.now() - start }); throw new Error(`E2E_STEP_FAILED: ${name}`, { cause: error }); }
  };
  const request = async (method, route, token, body) => {
    const res = await fetch(baseUrl + route, { method, headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) },
      body: body === undefined ? undefined : JSON.stringify(body), signal: AbortSignal.timeout(15000) });
    const data = await res.json();
    if (route === ROUTE) {
      assert.equal(res.headers.get('cache-control'), 'no-store');
      assert.ok(res.headers.get('x-request-id'));
      assert.equal(data.meta.RequestId, res.headers.get('x-request-id'));
    }
    return { status: res.status, body: data };
  };
  const login = async (user, password) => {
    const response = await request('POST', LOGIN, null, { IdEmpresa: 1, IdModulo: 1, User: user, Password: password });
    assert.equal(response.status, 200); assert.equal(response.body.message, 'AUTH_SUCCESS');
    assert.equal(response.body.success, true); assert.equal(typeof response.body.data.token, 'string');
    const payload = JSON.parse(Buffer.from(response.body.data.token.split('.')[1], 'base64url'));
    assert.equal(payload.emp, '1'); assert.equal(payload.mod, '1');
    assert.equal(payload.uid, user.endsWith('_a') ? '1' : '2');
    return response.body.data.token;
  };
  const stop = async () => {
    if (!api || api.exitCode !== null || api.signalCode !== null) return;
    const own = api;
    own.kill();
    const deadline = Date.now() + 10000;
    while (own.exitCode === null && own.signalCode === null && Date.now() < deadline) await delay(100);
    if (own.exitCode === null && own.signalCode === null) {
      spawnSync('taskkill.exe', ['/PID', String(own.pid), '/T', '/F'], { windowsHide: true, stdio: 'ignore' });
      await delay(250);
    }
    if (own.exitCode === null && own.signalCode === null) throw new Error('OWNED_API_STOP_FAILED');
  };
  const start = async () => {
    const port = await new Promise(resolve => { const server = net.createServer(); server.listen(0, '127.0.0.1', () => { const port = server.address().port; server.close(() => resolve(port)); }); });
    baseUrl = `http://127.0.0.1:${port}`;
    const log = fs.openSync(path.join(privateDir, `api-${++count}.private.log`), 'w');
    try { api = spawn('dotnet', [path.join(runtime, 'DocuArchi.Api.dll'), '--urls', baseUrl],
      { cwd: path.resolve(runtime, '../../..'), env, windowsHide: true, stdio: ['ignore', log, log] }); }
    finally { fs.closeSync(log); }
    api.on('error', () => {});
    const deadline = Date.now() + 90000;
    while (Date.now() < deadline) {
      if (api.exitCode !== null) throw new Error('REAL_API_EXITED_BEFORE_READY');
      try { const res = await fetch(baseUrl + '/swagger/v1/swagger.json', { signal: AbortSignal.timeout(2000) });
        if (res.ok) { const swagger = await res.json(); assert.ok(swagger.paths[ROUTE].put); return; } }
      catch { /* La disponibilidad se espera; las mutaciones nunca se reintentan. */ }
      await delay(250);
    }
    throw new Error('REAL_API_START_TIMEOUT');
  };
  try {
    await step('Preparación exclusiva de esquema y dos cuentas sintéticas', async () => { fixture('prepare', 'fixture.json'); });
    const secrets = JSON.parse(fs.readFileSync(privateFile, 'utf8'));
    env = { ...process.env, DbEngine: 'mysql', ASPNETCORE_ENVIRONMENT: 'Production', DOTNET_ENVIRONMENT: 'Production',
      Jwt__Key: crypto.randomBytes(48).toString('hex'), Jwt__Issuer: 'DocuArchiCore', Jwt__Audience: 'DocuArchiCore.Client', Jwt__Minutes: '20',
      EmailDispatch__Broker__UseAzureServiceBus: 'false', DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
      RuntimePaths__Root: privateDir, DataProtection__KeysPath: path.join(privateDir, 'keys') };
    const apiRoot = path.resolve(runtime, '../../..');
    for (const file of ['appsettings.json', 'appsettings.Development.json', 'appsettings.Production.json']) {
      const text = fs.readFileSync(path.join(apiRoot, file), 'utf8');
      for (const match of text.matchAll(/"(MySqlConnection_[^"]+)"\s*:/g)) env[`ConnectionStrings__${match[1]}`] = secrets.connectionString;
    }
    for (const name of ['Temp', 'Uploads', 'Avatars', 'Exports', 'Logs']) {
      const dir = path.join(privateDir, name); fs.mkdirSync(dir, { recursive: true }); env[`StoragePaths__${name}`] = dir;
    }
    // Elimina aliases heredados que podrían apuntar a una base operativa.
    for (const key of Object.keys(env)) if (/^ConnectionStrings__/i.test(key)) env[key] = secrets.connectionString;
    await step('Arranque del Program.cs real en Production', async () => { await start(); return { processId: api.pid }; });
    await step('GET anónimo devuelve 401 correlacionado y no-store', async () => {
      const r = await request('GET', ROUTE); assert.equal(r.status, 401); assert.equal(r.body.message, 'SIDEBAR_PREFERENCE_UNAUTHORIZED'); return { httpStatus: r.status }; });
    await step('Contraseña incorrecta rechazada por login real', async () => {
      const r = await request('POST', LOGIN, null, { IdEmpresa: 1, IdModulo: 1, User: secrets.users[0], Password: 'clave-incorrecta' });
      assert.equal(r.status, 400); assert.equal(r.body.success, false); assert.equal(r.body.data, null); return { httpStatus: r.status }; });
    let tokenA, tokenB;
    await step('Login real de A y B emite identidades diferentes', async () => { tokenA = await login(secrets.users[0], secrets.password); tokenB = await login(secrets.users[1], secrets.password); return { httpStatuses: [200, 200], userIds: [1, 2] }; });
    await step('GET inicial devuelve defaults sin persistir fila', async () => {
      const r = await request('GET', ROUTE, tokenA); assert.equal(r.status, 200); assert.equal(r.body.data.sidebarColor, 'blue'); assert.equal(r.body.data.sidebarPattern, 'none'); assert.equal(r.body.data.revision, 0);
      fixture('verify', 'db-inicial.json'); assert.equal(JSON.parse(fs.readFileSync(path.join(output, 'db-inicial.json'))).rows.length, 0); return { httpStatus: 200, revision: 0, persistedRows: 0 }; });
    let first;
    await step('PUT crea preferencia y GET confirma el commit', async () => {
      const r = await request('PUT', ROUTE, tokenA, { sidebarColor: 'violet', sidebarPattern: 'school', expectedRevision: 0 }); assert.equal(r.status, 200); assert.equal(r.body.data.revision, 1); first = r.body.data;
      const get = await request('GET', ROUTE, tokenA); assert.equal(get.status, 200); assert.deepEqual(get.body.data, first); return { httpStatuses: [200, 200], revision: 1 }; });
    await step('Usuario B conserva defaults y no observa la fila de A', async () => {
      const r = await request('GET', ROUTE, tokenB); assert.equal(r.status, 200); assert.equal(r.body.data.revision, 0); assert.equal(r.body.data.sidebarColor, 'blue'); return { httpStatus: 200, revision: 0 }; });
    await step('PUT rechaza selector de propietario y catálogo inválido sin alterar estado', async () => {
      for (const body of [{ sidebarColor: 'gray', sidebarPattern: 'none', expectedRevision: 1, usuarioId: 2 }, { sidebarColor: 'INVALID', sidebarPattern: 'none', expectedRevision: 1 }]) {
        const r = await request('PUT', ROUTE, tokenA, body); assert.equal(r.status, 400); assert.equal(r.body.message, 'SIDEBAR_PREFERENCE_INVALID');
      }
      assert.deepEqual((await request('GET', ROUTE, tokenA)).body.data, first); return { httpStatuses: [400, 400], revisionUnchanged: 1 }; });
    await step('PUT actualiza el par completo a revisión 2', async () => {
      const r = await request('PUT', ROUTE, tokenA, { sidebarColor: 'lightBlue', sidebarPattern: 'geometry', expectedRevision: 1 }); assert.equal(r.status, 200); assert.equal(r.body.data.revision, 2); return { httpStatus: 200, revision: 2 }; });
    await step('Revisión obsoleta devuelve 409 y conserva el estado', async () => {
      const r = await request('PUT', ROUTE, tokenA, { sidebarColor: 'white', sidebarPattern: 'nature', expectedRevision: 1 }); assert.equal(r.status, 409); assert.equal(r.body.message, 'SIDEBAR_PREFERENCE_CONFLICT');
      assert.equal((await request('GET', ROUTE, tokenA)).body.data.revision, 2); return { httpStatus: 409, revisionUnchanged: 2 }; });
    let winner;
    await step('Dos escrituras concurrentes: una confirma y otra recibe 409', async () => {
      const responses = await Promise.all([
        request('PUT', ROUTE, tokenA, { sidebarColor: 'sky', sidebarPattern: 'documents', expectedRevision: 2 }),
        request('PUT', ROUTE, tokenA, { sidebarColor: 'gray', sidebarPattern: 'technology', expectedRevision: 2 })]);
      assert.deepEqual(responses.map(r => r.status).sort(), [200, 409]); winner = responses.find(r => r.status === 200).body.data; assert.equal(winner.revision, 3);
      assert.deepEqual((await request('GET', ROUTE, tokenA)).body.data, winner); return { httpStatuses: responses.map(r => r.status), revision: 3 }; });
    let ownB;
    await step('B guarda su propio par sin modificar A', async () => {
      const r = await request('PUT', ROUTE, tokenB, { sidebarColor: 'white', sidebarPattern: 'nature', expectedRevision: 0 }); assert.equal(r.status, 200); ownB = r.body.data; assert.equal(ownB.revision, 1);
      assert.deepEqual((await request('GET', ROUTE, tokenA)).body.data, winner); return { httpStatus: 200, revisions: { A: 3, B: 1 } }; });
    await step('Reinicio real y nuevo login conservan ambas preferencias', async () => {
      const previous = api.pid; await stop(); await start(); assert.notEqual(api.pid, previous);
      tokenA = await login(secrets.users[0], secrets.password); tokenB = await login(secrets.users[1], secrets.password);
      assert.deepEqual((await request('GET', ROUTE, tokenA)).body.data, winner); assert.deepEqual((await request('GET', ROUTE, tokenB)).body.data, ownB);
      return { stoppedProcessId: previous, newProcessId: api.pid, realLoginsAfterRestart: 2, persistedRevisions: { A: 3, B: 1 } }; });
    await step('Observación SQL independiente acredita exactamente dos filas confirmadas', async () => {
      fixture('verify', 'db-final.json'); const rows = JSON.parse(fs.readFileSync(path.join(output, 'db-final.json'))).rows;
      assert.equal(rows.length, 2); for (const [i, expected] of [winner, ownB].entries()) {
        assert.equal(rows[i].owner, i + 1); for (const field of ['sidebarColor', 'sidebarPattern', 'revision']) assert.equal(rows[i][field], expected[field]); }
      return { persistedRows: 2, revisions: rows.map(row => row.revision) }; });
    const log = fs.readFileSync(path.join(privateDir, 'api-1.private.log'), 'utf8');
    assert.match(log, /Hosting environment:\s*Production/);
    report.status = 'passed';
  } catch (error) { report.status = 'failed'; report.failure = error.message.startsWith('E2E_STEP_FAILED:') || /^[A-Z0-9_]+$/.test(error.message) ? error.message : 'E2E_EXECUTION_FAILED'; }
  finally {
    try { await stop(); } catch { report.status = 'failed'; report.processCleanup = 'failed'; }
    if (fs.existsSync(privateFile)) {
      try { fixture('cleanup', 'cleanup.json'); report.fixtureCleanup = 'passed'; fs.unlinkSync(privateFile); }
      catch { report.status = 'failed'; report.fixtureCleanup = 'failed'; }
    }
    report.completedAtUtc = new Date().toISOString();
    fs.writeFileSync(path.join(output, 'resultado.json'), JSON.stringify(report, null, 2) + '\n');
    const escape = text => String(text).replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('>', '&gt;');
    fs.writeFileSync(path.join(output, 'resultado.html'), `<!doctype html><html lang="es"><meta charset="utf-8"><title>SCRUM-508 E2E</title><body><h1>SCRUM-508 E2E: ${report.status}</h1><p>API Production · login real · MySQL 5.1.37 · dos cuentas sintéticas</p><table><tr><th>Paso</th><th>Estado</th><th>ms</th></tr>${report.steps.map(s => `<tr><td>${escape(s.name)}</td><td>${s.status}</td><td>${s.durationMs}</td></tr>`).join('')}</table><p>Limpieza: ${escape(report.fixtureCleanup)}</p></body></html>`);
  }
  console.log(JSON.stringify({ status: report.status, verifiedSteps: report.steps.filter(s => s.status === 'passed').length, failure: report.failure,
    fixtureCleanup: report.fixtureCleanup, report: path.relative(ROOT, path.join(output, 'resultado.json')) }, null, 2));
  process.exitCode = report.status === 'passed' ? 0 : 1;
}

if (require.main === module) ejecutar().catch(() => { console.error('SCRUM508_E2E_PREPARATION_FAILED'); process.exitCode = 2; });
module.exports = { ejecutar };
