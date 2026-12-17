'use strict';
// Cadena real en una misma fuente: API RBAC -> login normal -> StorageProcessing.
// Unicamente el perfil, membresia y override de politica propios autorizados en el plan.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const net = require('node:net');
const crypto = require('node:crypto');
const assert = require('node:assert/strict');
const { once } = require('node:events');
const { parseJsonc } = require('./src/parseLocalJsonc.cjs');
const { resolveEnvPlaceholders, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const { decodeJwtPayload, extractPermissions } = require('./src/scenarioRunner');
const { prepararCambioConImpactoRbac } = require('./src/scrum505RbacHttpHelpers.cjs');

const ROOT = path.resolve(__dirname, '../..');
const DOCS = path.join(ROOT, 'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac');
const RBAC = '/api/administracion/seguridad/rbac';
const STORAGE = '/api/document-processing/storage';
const CAPS = ['CONSULTAR', 'CONFIGURAR', 'OPERAR'].map(name => 'ADM_PROCESAMIENTO_ALMACENAMIENTO_' + name);
const hash = bytes => crypto.createHash('sha256').update(bytes).digest('hex');
const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));
function exigir(value, code) { if (!value) throw Error(code); }
function literal(value) { exigir(/^[A-Za-z0-9_-]+$/.test(value), 'SQL_LITERAL_REJECTED'); return "'" + value + "'"; }

async function main() {
  const suffix = crypto.randomUUID().replaceAll('-', '').slice(0, 16);
  const runId = 'scrum509-e2ea-' + suffix;
  const profile = 'E2E509_STORAGE_' + suffix.toUpperCase();
  const scope = 'scrum509-rbac-' + suffix;
  const plan = { issue: 'SCRUM-509', runId, database: 'docuarchi', port: 3306, actor: 141, recipient: 136,
    profile, scope, cabinet: 'CORRESPO', methods: ['API RBAC create/activate/membership/grant/revoke', 'normal login', 'GET policy/intents', 'PUT policy/pause'],
    excludes: ['DDL', 'document reads/writes', 'retry/backfill/resume', 'reserved profiles', 'permanent ADMINISTRADOR grants'],
    cleanup: 'API revocation and profile deactivation; override inherit/unpaused using expected revision; retain rows and audit',
    approval: 'User: autorizado, following the concrete Plan-RBAC-Login.md and the scoped E2E-A question' };
  if (!process.argv.includes('--live')) { console.log(JSON.stringify({ status: 'dry_run_no_connections_or_writes', plan }, null, 2)); return; }
  exigir(process.argv.includes('--authorized-shared-test'), 'EXPLICIT_AUTHORIZED_SHARED_TEST_REQUIRED');
  const out = path.join(DOCS, 'Evidencias/E2E/A', runId), privateDir = path.join(ROOT, '.tmp/scrum509-e2ea', runId);
  fs.mkdirSync(out, { recursive: true }); fs.mkdirSync(privateDir, { recursive: true });
  const report = { ...plan, status: 'running', startedAtUtc: new Date().toISOString(), normalLogin: true,
    clonedDatabase: false, syntheticJwt: false, mocks: false, http: [], sessions: [], sql: [], cases: [], cleanup: {}, sources: [], runtimeAssemblies: {} };
  const production = parseJsonc(fs.readFileSync(path.resolve(ROOT, '../DocuArchi.Api/appsettings.Production.json'), 'utf8').replace(/^\uFEFF/, ''));
  const connection = production.ConnectionStrings?.MySqlConnection_DA;
  exigir(typeof connection === 'string' && /(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*;/i.test(connection)
    && /(?:database|initial catalog)\s*=\s*docuarchi\s*(?:;|$)/i.test(connection), 'LOCAL_DOCUARCHI_REQUIRED');
  // Reutiliza el ambito de servidor previamente verificado, no lo inventa desde el body del login.
  const scopeConfigPath = process.env.SCRUM509_RBAC_SCOPE_CONFIG || path.join(ROOT, '.tmp/scrum504-host.local.json');
  exigir(fs.existsSync(scopeConfigPath), 'RBAC_VERIFIED_SCOPE_CONFIG_REQUIRED');
  const scopeConfig = parseJsonc(fs.readFileSync(scopeConfigPath, 'utf8').replace(/^\uFEFF/, ''));
  const verifiedScopes = scopeConfig.Administracion?.Rbac?.Ambitos;
  exigir(Array.isArray(verifiedScopes) && verifiedScopes.length === 1
    && scopeConfig.ConnectionStrings?.MySqlConnection_DA === connection, 'RBAC_APPROVED_SCOPE_SOURCE_MISMATCH');
  const verifiedScope = verifiedScopes[0];
  exigir(verifiedScope.EmpresaId === 2 && verifiedScope.ModuloId === 12 && verifiedScope.ModuloNombre === 'GESTOR'
    && verifiedScope.Alias === 'DA' && verifiedScope.AislamientoVerificado === true, 'RBAC_VERIFIED_SCOPE_MISMATCH');
  report.ownedHostRbacContext = { ...verifiedScope, provenance: 'Previously verified SCRUM-504 host scope; same DA connection; actual JWT context checked for both accounts', configurationOnlyOnOwnedHost: true };
  const runtime = path.resolve(ROOT, '../DocuArchi.Api/bin/Debug/net10.0');
  const secrets = Object.values(production.ConnectionStrings || {}).filter(v => typeof v === 'string' && v.length > 3);
  if (production.Jwt?.Key) secrets.push(production.Jwt.Key);
  const sanitize = (value, key = '') => {
    if (/password|pasw|token|jwt|authorization|cookie|connectionstring|secret|email|^user$/i.test(key) && typeof value !== 'boolean') return '[OMITIDO]';
    if (Array.isArray(value)) return value.map(item => sanitize(item));
    if (value && typeof value === 'object') return Object.fromEntries(Object.entries(value).map(([k, v]) => [k, sanitize(v, k)]));
    return typeof value === 'string' ? secrets.reduce((text, secret) => text.replaceAll(secret, '[OMITIDO]'), value) : value;
  };
  const save = (name, value) => fs.writeFileSync(path.join(out, name), JSON.stringify(sanitize(value), null, 2) + '\n');
  for (const source of ['Tools/e2e-agent/run-scrum509-rbac-login.cjs', 'Tools/e2e-agent/src/scrum509MysqlReadOnly.ps1', 'Tools/e2e-agent/src/scrum505RbacHttpHelpers.cjs', 'Tools/e2e-agent/src/auth.js', 'Tools/e2e-agent/src/config.js', 'Tools/e2e-agent/src/httpClient.js', 'Tools/e2e-agent/src/scenarioRunner.js']) {
    const bytes = fs.readFileSync(path.join(ROOT, source)), relative = 'Fuentes/' + path.basename(source);
    fs.mkdirSync(path.dirname(path.join(out, relative)), { recursive: true }); fs.writeFileSync(path.join(out, relative), bytes);
    report.sources.push({ source, artifact: relative, sha256: hash(bytes) });
  }
  for (const name of ['DocuArchi.Api', 'DocuArchiCore.Abstractions', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models', 'MiApp.DTOs']) report.runtimeAssemblies[name] = hash(fs.readFileSync(path.join(runtime, name + '.dll')));
  save('commands.json', { actual: 'node Tools/e2e-agent/run-scrum509-rbac-login.cjs --live --authorized-shared-test', plan, authorizationPlanSha256: hash(fs.readFileSync(path.join(DOCS, 'Pruebas/Plan-RBAC-Login.md'))) });
  function query(statements) {
    let result;
    try { result = JSON.parse(cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'src/scrum509MysqlReadOnly.ps1')], {
      input: JSON.stringify({ statements }), encoding: 'utf8', windowsHide: true, timeout: 90000, stdio: ['pipe', 'pipe', 'pipe'],
      env: { ...process.env, SCRUM509_MYSQL_ADMIN_CONNECTION: connection }
    })); } catch { throw Error('E2EA_READ_ONLY_SQL_FAILED'); }
    report.sql.push(...result); return result;
  }
  const coreTables = { adm_permiso: 'id_permiso', adm_perfil: 'id_perfil', adm_perfil_permiso: 'id_perfil,id_permiso', adm_usuario_perfil: 'id_Remit_Dest_Int,id_perfil', adm_menu_permiso: 'id_menu_principal,id_permiso', ra_docproc_storage_policy: 'id' };
  let globalFingerprintQueries = [];
  function snapshotGlobal() {
    const names = Object.keys(coreTables), statements = names.map(table => 'SELECT * FROM ' + table + ' ORDER BY ' + coreTables[table]).concat(globalFingerprintQueries);
    return query(statements).map((r, i) => ({ table: names[i] || /FROM `([^`]+)`/.exec(statements[i])[1], ...r }));
  }
  function snapshotOwned(label) {
    const p = literal(profile), s = literal(scope);
    const snapshot = query([
      `SELECT p.* FROM adm_perfil p WHERE p.codigo=${p}`,
      `SELECT pp.* FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil WHERE p.codigo=${p} ORDER BY pp.id_permiso`,
      `SELECT up.* FROM adm_usuario_perfil up JOIN adm_perfil p ON p.id_perfil=up.id_perfil WHERE p.codigo=${p} ORDER BY up.id_Remit_Dest_Int`,
      `SELECT * FROM ra_docproc_storage_policy WHERE scope_key=${s} ORDER BY id`,
      `SELECT id_evento,clave_idempotencia,perfil_codigo,permiso_codigo,id_actor,operacion,estado_anterior,estado_actual,cambio_aplicado,request_id,fecha_utc FROM adm_rbac_evento WHERE perfil_codigo=${p} ORDER BY id_evento`,
      `SELECT id_evento,clave_idempotencia,familia,operacion,perfil_codigo,id_destinatario,id_actor,estado_anterior,estado_actual,cambio_aplicado,request_id,fecha_utc,estado_http FROM adm_rbac_gestion_evento WHERE perfil_codigo=${p} ORDER BY id_evento`,
      `SELECT a.id,a.policy_id,a.revision,a.actor_id,a.request_id,a.created_at,MD5(a.snapshot) AS snapshot_hash FROM ra_docproc_storage_policy_audit a JOIN ra_docproc_storage_policy p ON p.id=a.policy_id WHERE p.scope_key=${s} ORDER BY a.id`
    ]);
    save('tablas-' + label + '.json', snapshot); return snapshot;
  }
  let api, origin, client, admin, before, lastRevision = 0, currentStep = 'preflight';
  const keys = new Set(), policyRequestIds = new Set();
  let successfulSetup = false;
  async function request(label, method, route, expected, body, session = admin, key) {
    currentStep = label; if (key) keys.add(key);
    const correlation = runId + '-' + report.http.length;
    const response = await client.request({ method, url: origin + route, headers: {
      'Content-Type': 'application/json', 'X-Correlation-ID': correlation,
      ...(session ? { Authorization: 'Bearer ' + session.value } : {}), ...(key ? { 'Idempotency-Key': key } : {})
    }, data: body });
    const exchange = { label, input: { method, path: route, actorId: session?.actor ?? null, sessionReference: session?.label ?? null,
      body: body ?? null, headers: { 'X-Correlation-ID': correlation, ...(key ? { 'Idempotency-Key': key } : {}) } },
      output: { status: response.statusCode, durationMs: response.durationMs, body: response.data, headers: { 'Content-Type': response.headers?.['content-type'], 'X-Correlation-ID': response.headers?.['x-correlation-id'] } } };
    report.http.push(sanitize(exchange));
    exigir(response.ok && response.statusCode === expected, 'HTTP_' + label.replace(/[^A-Za-z0-9]/g, '_') + '_EXPECTED_' + expected + '_GOT_' + response.statusCode);
    if (expected >= 200 && expected < 300) exigir(response.data?.success === true, 'SUCCESS_ENVELOPE_REQUIRED');
    if (route.startsWith(STORAGE) && expected === 403) exigir(response.data?.errors?.[0]?.Code === 'STORAGE_PROCESSING_ADMIN_REQUIRED', 'STORAGE_403_CONTRACT_REQUIRED');
    if (method === 'PUT' && route.startsWith(STORAGE) && expected === 200) {
      exigir(Number.isSafeInteger(response.data.data.revision) && response.data.data.revision > lastRevision, 'REVISION_MUST_ADVANCE');
      lastRevision = response.data.data.revision; policyRequestIds.add(response.data.meta.RequestId);
    }
    return response.data;
  }
  async function authenticate(actor, label, expectedCapabilities) {
    const stored = JSON.parse(fs.readFileSync(path.join(__dirname, 'config.local.json'), 'utf8'));
    const selected = actor === 136 ? configForAuthProfile(stored, 'carolina') : stored;
    const config = resolveEnvPlaceholders({ baseUrl: origin, auth: selected.auth, probe: { timeoutMs: 45000, disableKeepAlive: true } });
    exigir(config.auth.body.User === (actor === 141 ? 'LUZ.AGUILERA' : 'carolina.cruz'), 'ACCOUNT_MISMATCH');
    if (config.auth.body.Password) secrets.push(config.auth.body.Password);
    const result = await login(config, { request: async options => {
      const response = await client.request(options);
      report.http.push(sanitize({ label, input: { method: options.method, path: new URL(options.url).pathname, body: options.data, actorId: actor }, output: { status: response.statusCode, durationMs: response.durationMs, body: response.data } }));
      return response;
    } });
    secrets.push(result.token);
    const payload = decodeJwtPayload(result.token), permissions = extractPermissions(payload);
    exigir(payload.uid === String(actor) && payload.defaulalias === 'DA', 'LOGIN_CONTEXT_MISMATCH');
    exigir(payload.emp === String(verifiedScope.EmpresaId) && payload.mod === String(verifiedScope.ModuloId) && payload.modName === verifiedScope.ModuloNombre, 'LOGIN_VERIFIED_SCOPE_MISMATCH');
    assert.deepEqual(permissions.filter(p => CAPS.includes(p)).sort(), [...expectedCapabilities].sort());
    report.sessions.push({ label, actor, uid: payload.uid, IdUsuarioDa: payload.IdUsuarioDa, alias: payload.defaulalias, empresa: payload.emp, modulo: payload.mod, moduloNombre: payload.modName, permissions: permissions.filter(p => p.startsWith('ADM_')), expiresAt: payload.exp });
    return { value: result.token, actor, label, exp: payload.exp };
  }
  const policyBody = mode => ({ gabinete: 'CORRESPO', mode, expectedRevision: lastRevision });
  const pauseBody = paused => ({ gabinete: 'CORRESPO', paused, expectedRevision: lastRevision });
  const policyRoute = STORAGE + '/policy?gabinete=CORRESPO';
  async function impact(operation, user) {
    return prepararCambioConImpactoRbac(route => request('impact-' + operation, 'GET', RBAC + route, 200), profile, operation, user, runId);
  }
  async function grant(permission, operation, expectedState, label) {
    const result = await request(label, 'POST', RBAC + '/perfiles/' + profile + '/permisos/' + permission + '/' + operation, 200,
      { Motivo: runId, EstadoEsperado: expectedState }, admin, crypto.randomUUID());
    exigir(result.data.EstadoActual === (operation === 'asignar' ? 'activo' : 'inactivo') && result.data.CambioAplicado === true, 'GRANT_TRANSITION_REQUIRED');
    return result;
  }
  async function verifyDenials(session, allowedIndex = -1) {
    const commands = [
      ['GET', '/policy?gabinete=CORRESPO', undefined, 0], ['PUT', '/policy', policyBody('disabled'), 1], ['PUT', '/pause', pauseBody(true), 2],
      ['GET', '/intents?gabinete=CORRESPO', undefined, 0], ['GET', '/intents/1', undefined, 0],
      ['POST', '/intents/1/retry', { expectedRevision: 1, idempotencyKey: crypto.randomUUID() }, 2],
      ['POST', '/backfills', { gabinete: 'CORRESPO', batchSize: 1, idempotencyKey: crypto.randomUUID() }, 2],
      ['GET', '/operations/ffffffffffffffffffffffffffffffff', undefined, 0],
      ['POST', '/operations/ffffffffffffffffffffffffffffffff/resume', { expectedRevision: 1, idempotencyKey: crypto.randomUUID() }, 2]
    ];
    for (const [method, route, body, required] of commands) if (required !== allowedIndex) await request(session.label + '-denied-' + method + '-' + route.split('?')[0], method, STORAGE + route, 403, body, session);
  }
  async function exercise(index, session, label) {
    exigir(session.exp * 1000 > Date.now() + 1000, 'OLD_JWT_EXPIRED_NOT_A_REVOCATION_TEST');
    if (index === 0) return request(label, 'GET', policyRoute, 200, undefined, session);
    if (index === 1) return request(label, 'PUT', STORAGE + '/policy', 200, policyBody('disabled'), session);
    return request(label, 'PUT', STORAGE + '/pause', 200, pauseBody(true), session);
  }
  async function cleanupOwned() {
    if (!admin || !before || !api || api.exitCode !== null || api.signalCode !== null) return;
    const state = snapshotOwned('antes-restauracion'), ownProfile = state[0].rows[0];
    if (!ownProfile) { exigir(!successfulSetup, 'CLEANUP_PROFILE_DISAPPEARED'); report.cleanup.noProfileCreated = true; return; }
    exigir(ownProfile.creado_por === 141 && ownProfile.nombre === runId, 'CLEANUP_PROFILE_OWNERSHIP_CONFLICT');
    const foreignMembership = state[2].rows.some(row => row.id_Remit_Dest_Int !== 136);
    const ownPermissionIds = before.find(t => t.table === 'adm_permiso').rows.filter(p => CAPS.includes(p.codigo)).map(p => p.id_permiso);
    exigir(!foreignMembership && state[1].rows.every(row => ownPermissionIds.includes(row.id_permiso)), 'CLEANUP_FOREIGN_REFERENCES');
    exigir([...state[4].rows, ...state[5].rows].every(row => keys.has(row.clave_idempotencia) && row.id_actor === 141), 'CLEANUP_FOREIGN_AUDIT_CONFLICT');
    for (const row of state[1].rows.filter(row => row.activo)) {
      const permission = before.find(t => t.table === 'adm_permiso').rows.find(p => p.id_permiso === row.id_permiso).codigo;
      await grant(permission, 'revocar', 'activo', 'cleanup-revoke-' + permission);
    }
    if (state[2].rows.some(row => row.id_Remit_Dest_Int === 136 && row.activo)) await request('cleanup-membership', 'POST', RBAC + '/usuarios/136/perfiles/' + profile + '/revocar', 200, await impact('revocar', 136), admin, crypto.randomUUID());
    if (ownProfile.activo) await request('cleanup-profile', 'POST', RBAC + '/perfiles/' + profile + '/desactivar', 200, await impact('desactivar'), admin, crypto.randomUUID());
    const policy = state[3].rows.find(row => row.cabinet === 'CORRESPO');
    if (policy) {
      exigir(policy.revision === lastRevision && policyRequestIds.has(policy.request_id), 'CLEANUP_POLICY_CONCURRENT_CHANGE');
      await request('cleanup-policy-inherit', 'PUT', STORAGE + '/policy', 200, policyBody('inherit'));
      await request('cleanup-unpause', 'PUT', STORAGE + '/pause', 200, pauseBody(false));
    }
    const final = snapshotOwned('restauracion');
    exigir(final[0].rows[0].activo === false && final[1].rows.every(row => !row.activo) && final[2].rows.every(row => !row.activo), 'CLEANUP_ACTIVE_RBAC_REMAINS');
    if (policy) exigir(final[3].rows.length === 1 && final[3].rows[0].mode === 'inherit' && !final[3].rows[0].paused, 'CLEANUP_OVERRIDE_NOT_RESTORED');
    const mutations = report.http.filter(x => x.input.method === 'POST' && x.input.path.startsWith(RBAC) && [200, 201].includes(x.output.status));
    const audit = [...final[4].rows, ...final[5].rows];
    for (const exchange of mutations) exigir(audit.filter(row => row.clave_idempotencia === exchange.input.headers['Idempotency-Key'] && row.request_id === exchange.output.body.meta.RequestId && row.id_actor === 141).length === 1, 'RBAC_AUDIT_CHAIN_INCOMPLETE');
    const policyChanges = report.http.filter(x => x.input.method === 'PUT' && x.input.path.startsWith(STORAGE) && x.output.status === 200);
    for (const exchange of policyChanges) exigir(final[6].rows.filter(row => row.request_id === exchange.output.body.meta.RequestId && row.actor_id === exchange.input.actorId && row.revision === exchange.output.body.data.revision).length === 1, 'POLICY_AUDIT_CHAIN_INCOMPLETE');
    exigir(audit.length === mutations.length && final[6].rows.length === policyChanges.length, 'UNEXPECTED_OWN_AUDIT_COUNT');
    report.cleanup.ownProfileAndMembershipInactive = true; report.cleanup.ownGrantsInactive = true; report.cleanup.overrideInheritUnpaused = true; report.cleanup.auditRetained = true;
    report.cleanup.rbacAuditEvents = audit.length; report.cleanup.policyAuditEvents = final[6].rows.length;
    report.cases.push({ id: 'audit-chain-and-conditional-cleanup', rbacAuditEvents: audit.length, policyAuditEvents: final[6].rows.length, status: 'passed' });
  }
  try {
    const schema = query(['SELECT DATABASE() AS database_name,@@port AS port', "SELECT TABLE_NAME,COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (TABLE_NAME IN ('adm_rbac_evento','adm_rbac_gestion_evento','ra_docproc_storage_policy_audit','CORRESPO') OR TABLE_NAME LIKE 'ra_docproc_storage_%') ORDER BY TABLE_NAME,ORDINAL_POSITION"]);
    exigir(schema[0].rows[0].database_name === 'docuarchi' && schema[0].rows[0].port === 3306, 'SERVER_IDENTITY_MISMATCH');
    for (const table of [...new Set(schema[1].rows.map(r => r.TABLE_NAME))].filter(t => !Object.hasOwn(coreTables, t))) {
      exigir(/^[A-Za-z0-9_]+$/.test(table), 'TABLE_IDENTIFIER_REJECTED');
      const columns = schema[1].rows.filter(r => r.TABLE_NAME === table).map(r => r.COLUMN_NAME);
      exigir(columns.every(c => /^[A-Za-z0-9_]+$/.test(c)), 'COLUMN_IDENTIFIER_REJECTED');
      const key = columns.includes('id_evento') ? 'id_evento' : columns.includes('id') ? 'id' : 'ID';
      const parts = columns.map(c => `IFNULL(CONCAT(LENGTH(CAST(\`${c}\` AS BINARY)),':',CAST(\`${c}\` AS BINARY)),'<NULL>')`);
      globalFingerprintQueries.push(`SELECT \`${key}\` AS row_id,MD5(CONCAT_WS(CHAR(31),${parts.join(',')})) AS row_hash FROM \`${table}\` ORDER BY \`${key}\``);
    }
    before = snapshotGlobal(); save('tablas-antes.json', before);
    exigir(!before.find(t => t.table === 'adm_perfil').rows.some(p => p.codigo === profile), 'OWN_PROFILE_ALREADY_EXISTS');
    exigir(!before.find(t => t.table === 'ra_docproc_storage_policy').rows.some(p => p.scope_key === scope), 'OWN_SCOPE_ALREADY_EXISTS');
    snapshotOwned('preflight');
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    origin = 'http://127.0.0.1:' + listener.address().port; await new Promise(resolve => listener.close(resolve)); report.origin = origin;
    const env = { ...process.env, DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production', DbEngine: 'mysql',
      DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
      DocumentProcessing__StorageIntegration__Dispatch__Enabled: 'false', DocumentProcessing__StorageIntegration__BaseScopes__DA: scope,
      EmailDispatch__EnableDispatchService: 'false', EmailDispatch__Broker__UseAzureServiceBus: 'false',
      Radicacion__E2ERequestDump__Enabled: 'false', RuntimePaths__Root: privateDir, DataProtection__KeysPath: path.join(privateDir, 'keys'), Logging__LogLevel__Default: 'Warning' };
    for (const key of Object.keys(env)) if (/^ConnectionStrings__/i.test(key)) delete env[key];
    for (const [key, value] of Object.entries(production.ConnectionStrings)) env['ConnectionStrings__' + key] = value;
    for (const [key, value] of Object.entries(verifiedScope)) env['Administracion__Rbac__Ambitos__0__' + key] = String(value);
    for (const name of ['Temp', 'Uploads', 'Avatars', 'Exports', 'Logs']) { const dir = path.join(privateDir, name); fs.mkdirSync(dir, { recursive: true }); env['StoragePaths__' + name] = dir; }
    const fd = fs.openSync(path.join(privateDir, 'host.private.log'), 'w');
    api = cp.spawn('dotnet', [path.join(runtime, 'DocuArchi.Api.dll'), '--urls', origin], { cwd: path.resolve(ROOT, '../DocuArchi.Api'), env, windowsHide: true, stdio: ['ignore', fd, fd] }); fs.closeSync(fd);
    client = createHttpClient({ probe: { timeoutMs: 45000, disableKeepAlive: true } });
    let ready = false;
    const readinessClient = createHttpClient({ probe: { timeoutMs: 1000, disableKeepAlive: true } });
    for (let i = 0; i < 180; i++) { exigir(api.exitCode === null && api.signalCode === null, 'OWN_HOST_EXITED'); const response = await readinessClient.request({ method: 'GET', url: origin + '/swagger/v1/swagger.json' }); if (response.statusCode === 200) { ready = true; break; } await sleep(250); }
    exigir(ready, 'OWN_HOST_NOT_READY');
    admin = await authenticate(141, 'admin-initial', CAPS);
    const initial = await authenticate(136, 'recipient-baseline', []); await verifyDenials(initial);
    await request('create-profile', 'POST', RBAC + '/perfiles', 201, { Codigo: profile, Nombre: runId, Descripcion: 'SCRUM-509 perfil propio de prueba autorizado', Motivo: runId, EstadoEsperado: 'ausente' }, admin, crypto.randomUUID());
    await request('activate-profile', 'POST', RBAC + '/perfiles/' + profile + '/activar', 200, await impact('activar'), admin, crypto.randomUUID());
    await request('assign-membership', 'POST', RBAC + '/usuarios/136/perfiles/' + profile + '/asignar', 200, await impact('asignar', 136), admin, crypto.randomUUID());
    successfulSetup = true;
    for (let index = 0; index < CAPS.length; index++) {
      const cap = CAPS[index]; await grant(cap, 'asignar', 'ausente', 'assign-' + index);
      const session = await authenticate(136, 'recipient-single-' + index, [cap]);
      await verifyDenials(session, index); await exercise(index, session, 'consume-single-' + index);
      snapshotOwned('capacidad-' + index);
      await grant(cap, 'revocar', 'activo', 'revoke-' + index);
      const fresh = await authenticate(136, 'recipient-revoked-' + index, []); await verifyDenials(fresh);
      await exercise(index, session, 'old-token-still-valid-' + index);
      report.cases.push({ id: 'capability-' + index, capability: cap, apiAssigned: true, normalLogin: true, consumerSucceeded: true, newLoginDeniedAfterRevocation: true, originalJwtStillValid: true, status: 'passed' });
    }
    for (const cap of CAPS) await grant(cap, 'asignar', 'inactivo', 'assign-combined-' + cap);
    const combined = await authenticate(136, 'recipient-combined', CAPS);
    for (let i = 0; i < 3; i++) await exercise(i, combined, 'consume-combined-' + i);
    snapshotOwned('combinadas');
    report.cases.push({ id: 'combined-capabilities', status: 'passed' });
    await grant(CAPS[0], 'revocar', 'activo', 'concurrent-own-revoke');
    const conflictBefore = snapshotOwned('antes-conflicto');
    const conflict = await request('stale-reversal-rejected', 'POST', RBAC + '/perfiles/' + profile + '/permisos/' + CAPS[0] + '/revocar', 409, { Motivo: runId, EstadoEsperado: 'activo' }, admin, crypto.randomUUID());
    exigir(conflict.errors?.[0]?.Code === 'RBAC_ESTADO_EN_CONFLICTO', 'EXPECTED_CONCURRENCY_CONFLICT');
    assert.deepEqual(snapshotOwned('despues-conflicto'), conflictBefore);
    report.cases.push({ id: 'concurrent-reversal-no-overwrite-no-audit-loss', status: 'passed' });
    report.status = 'passed';
  } catch (error) {
    report.status = 'failed'; report.failure = { step: currentStep, code: /^[A-Za-z0-9_]+$/.test(error.message) ? error.message : 'VERIFICATION_' + error.name };
    fs.writeFileSync(path.join(privateDir, 'failure.private.json'), JSON.stringify(sanitize({ name: error.name, message: error.message, stack: error.stack }), null, 2));
  } finally {
    try { await cleanupOwned(); } catch (error) { report.status = 'failed'; report.cleanup.failure = /^[A-Za-z0-9_]+$/.test(error.message) ? error.message : 'CLEANUP_VERIFICATION_FAILED'; }
    try {
      if (before) {
        const after = snapshotGlobal(); save('tablas-despues.json', after);
        for (const table of before) {
          const actual = after.find(t => t.table === table.table).rows;
          const keysFor = Object.hasOwn(coreTables, table.table) ? coreTables[table.table].split(',') : ['row_id'];
          for (const row of table.rows) assert.deepEqual(actual.find(candidate => keysFor.every(k => candidate[k] === row[k])), row, table.table + ': preexisting row changed');
          if (!['adm_perfil', 'adm_perfil_permiso', 'adm_usuario_perfil', 'ra_docproc_storage_policy', 'adm_rbac_evento', 'adm_rbac_gestion_evento', 'ra_docproc_storage_policy_audit'].includes(table.table)) assert.deepEqual(actual, table.rows);
        }
        report.cleanup.preexistingRowsUnchanged = true;
      }
      if (successfulSetup && report.cleanup.ownProfileAndMembershipInactive) {
        const finalSession = await authenticate(136, 'recipient-after-cleanup', []);
        await request('cleanup-login-denied', 'GET', policyRoute, 403, undefined, finalSession);
      }
    } catch { report.status = 'failed'; report.cleanup.finalVerificationFailed = true; }
    if (api?.exitCode === null && api.signalCode === null) { api.kill(); for (let i = 0; i < 100 && api.exitCode === null && api.signalCode === null; i++) await sleep(100); }
    report.cleanup.hostStopped = !api || api.exitCode !== null || api.signalCode !== null;
    if (!report.cleanup.hostStopped) report.status = 'failed';
    report.finishedAtUtc = new Date().toISOString();
    save('resultado.json', report); save('entradas-http.json', report.http.map(x => ({ label: x.label, ...x.input })));
    save('salidas-http.json', report.http.map(x => ({ label: x.label, ...x.output })));
    console.log(JSON.stringify({ status: report.status, cases: report.cases.length, http: report.http.length, failure: report.failure ?? null, cleanup: report.cleanup, evidence: path.relative(ROOT, out) }));
  }
  if (report.status !== 'passed') process.exitCode = 1;
}
if (require.main === module) main().catch(error => {
  fs.writeFileSync(path.join(ROOT, '.tmp/scrum509-e2ea-startup.private.json'), JSON.stringify({ name: error.name, code: error.code ?? null, message: error.message, stack: error.stack }, null, 2));
  console.error('SCRUM509_E2EA_CONFIG_OR_STARTUP_FAILED_SEE_LOCAL_CONFIGURATION'); process.exitCode = 1;
});
