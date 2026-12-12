const fs = require('node:fs'), path = require('node:path'), cp = require('node:child_process'), net = require('node:net');
const { once } = require('node:events');
const { randomUUID, createHash } = require('node:crypto');
const { loadConfig, configForAuthProfile } = require('../Tools/e2e-agent/src/config');
const { createHttpClient } = require('../Tools/e2e-agent/src/httpClient');
const { login } = require('../Tools/e2e-agent/src/auth');
const ROOT = process.cwd(), PROFILE = 'E2E_RBAC_CONSULTA_A', PERMISSION = 'ADM_MENU_VER';
const API = path.resolve(ROOT, '../DocuArchi.Api'), BASE = '/api/administracion/seguridad/rbac';
const resume = process.argv[3] === '--resume';
const directory = resume ? fs.readFileSync('.tmp/scrum506-real-ultimo.txt','utf8').trim() : path.resolve(ROOT, '.tmp/scrum506-real', new Date().toISOString().replace(/[:.]/g, '-') + '-' + randomUUID().slice(0, 8));
let report = { issue: 'SCRUM-506', recordedAtUtc: new Date().toISOString(), outcome: 'in_progress', database: 'docuarchi', mysqlPort: 3306,
  profileId: 6, profileCode: PROFILE, permissionId: 1, permissionCode: PERMISSION, actorId: 141,
  authorization: 'Usuario autorizó revocar/repetir/reactivar/repetir este vínculo existente, tras revisar el plan concreto.',
  dataScope: 'Base local real y registros E2E preexistentes; no son perfiles de negocio.',
  environment: 'Production', transport: 'HTTP TCP', authentication: 'Login real existente; JWT solo en memoria', mocks: false,
  steps: [], assertions: [], snapshots: [], intents: [], hostStopped: false,
  limits: ['No ejecuta navegador ni certifica React o despliegue remoto.', 'La reactivación renueva la autoría/fecha de asignación y conserva auditoría real.',
    'El login conserva sus efectos normales; la verificación de ausencia de otros cambios se limita a las tablas RBAC indicadas.'] };
let host, token, client, baseUrl, before;
const pause = ms => new Promise(resolve => setTimeout(resolve, ms));
function ensure(value, code) { if (!value) throw Error(code); }
function same(a, b) { return JSON.stringify(a) === JSON.stringify(b); }
function save() { fs.writeFileSync(path.join(directory, 'resultado.json'), JSON.stringify(report, null, 2) + '\n'); }
function check(value, id) { report.assertions.push({ id, passed: !!value }); save(); ensure(value, 'REAL506_ASSERTION_' + id); }
function snapshot(step) {
  const r = cp.spawnSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', '.tmp/scrum506-real-snapshot.ps1',
    '-RunDirectory', directory, '-Step', step], { cwd: ROOT, encoding: 'utf8', windowsHide: true, timeout: 90000 });
  ensure(r.status === 0, 'REAL506_SQL_READ_FAILED');
  const result = JSON.parse(fs.readFileSync(path.join(directory, step + '-sql.json'), 'utf8').replace(/^\uFEFF/, ''));
  for (const event of result.observed.eventos) if (Array.isArray(event.huella_clave)) event.huella_clave=Buffer.from(event.huella_clave).toString('ascii');
  report.snapshots.push(result); save(); return result;
}
function scope(s, expectedActive) {
  const o = s.observed;
  ensure(s.identity.base === 'docuarchi' && Number(s.identity.puerto) === 3306, 'REAL506_DATABASE_CHANGED');
  ensure(o.perfil.length === 1 && Number(o.perfil[0].id_perfil) === 6 && o.perfil[0].codigo === PROFILE && Number(o.perfil[0].activo) === 1, 'REAL506_PROFILE_CHANGED');
  ensure(o.permiso.length === 1 && Number(o.permiso[0].id_permiso) === 1 && o.permiso[0].codigo === PERMISSION && Number(o.permiso[0].activo) === 1, 'REAL506_PERMISSION_CHANGED');
  ensure(o.relacion.length === 1 && Number(o.relacion[0].activo) === expectedActive && Number(o.impacto[0].miembros_activos) === 1 && Number(o.impacto[0].pertenece_actor) === 0, 'REAL506_SCOPE_CHANGED');
  ensure(['ADM_RBAC_ASIGNAR','ADM_RBAC_REVOCAR','ADM_RBAC_CONSULTAR'].every(code => o.autoridad.some(a => a.codigo === code && Number(a.vias_activas) > 0)), 'REAL506_AUTHORITY_CHANGED');
}
async function startHost() {
  const gate = cp.spawnSync(process.execPath, ['Tools/jira-open/local-delivery.cjs', 'api-check-project', ROOT,
    path.join(API, 'DocuArchi.Api.csproj'), 'SCRUM-506'], { cwd: ROOT, windowsHide: true, encoding: 'utf8' });
  ensure(gate.status === 0, 'REAL506_LOCAL_DELIVERY_REQUIRED');
  const hostConfig = JSON.parse(fs.readFileSync('.tmp/scrum504-host.local.json', 'utf8').replace(/^\uFEFF/, ''));
  const sqlConfig = JSON.parse(fs.readFileSync('.tmp/scrum495-host-bases.local.json', 'utf8').replace(/^\uFEFF/, ''));
  hostConfig.ConnectionStrings.MySqlConnection_DA = sqlConfig.ConnectionStrings.MySqlConnection_DA;
  const privateHost = path.join(directory, 'host-private-'+randomUUID()+'.local.json');
  fs.writeFileSync(privateHost, JSON.stringify(hostConfig), { mode: 0o600, flag: 'wx' });
  const server = net.createServer(); server.listen(0, '127.0.0.1'); await once(server, 'listening');
  const port = server.address().port; await new Promise(resolve => server.close(resolve)); baseUrl = 'http://127.0.0.1:' + port;
  const fd = fs.openSync(path.join(directory, 'host-private-'+randomUUID()+'.log'), 'wx');
  host = cp.spawn('dotnet', [path.join(API, 'bin/Debug/net10.0/DocuArchi.Api.dll'), '--urls', baseUrl, '--environment', 'Production'], {
    cwd: API, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env, DOCUARCHI_EMAIL_CONFIG_FILE: privateHost,
      DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production', Logging__LogLevel__Default: 'Warning',
      Logging__LogLevel__Microsoft: 'Warning', Logging__Console__FormatterName: 'json',
      DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
      EmailDispatch__Broker__UseAzureServiceBus: 'false', Radicacion__E2ERequestDump__Enabled: 'false',
      RuntimePaths__Root: directory, RuntimePaths__Logs: path.join(directory, 'logs'), StoragePaths__Logs: path.join(directory, 'logs'),
      StoragePaths__TemporaryUploads: path.join(directory, 'uploads') } });
  fs.closeSync(fd); host.on('error', () => {});
  report.host = { baseUrl, pid: host.pid, startedAtUtc: new Date().toISOString(), localDeliveryVerified: true }; save();
  for (let i = 0; i < 100 && host.exitCode === null; i++) {
    try { if ((await fetch(baseUrl + BASE + '/perfiles', { signal: AbortSignal.timeout(1500) })).status === 401) return; } catch {}
    await pause(250);
  }
  throw Error('REAL506_HOST_NOT_READY');
}
async function request(id, method, route, body, key) {
  const r = await client.request({ method, url: baseUrl + BASE + route, headers: { Authorization: 'Bearer ' + token,
    ...(key ? { 'Idempotency-Key': key } : {}) }, ...(body ? { data: body } : {}) });
  const step = { id, recordedAtUtc: new Date().toISOString(), request: { method, route: BASE + route, body: body || null,
    idempotency: key ? 'Clave durable privada; se reutiliza sin cambiar cuerpo.' : null }, statusCode: r.statusCode, durationMs: r.durationMs,
    transportOk: r.ok, response: r.data };
  report.steps.push(step); save();
  console.log(JSON.stringify({ step: id, http: r.statusCode, success: r.data?.success === true }));
  return r;
}
function accepted(response) { return response.ok && response.statusCode === 200 && response.data?.success === true; }
async function sendIntent(intent, id) {
  let r = await request(id, 'POST', intent.route, intent.body, intent.key);
  if (!r.ok || r.statusCode === 503) {
    const reconciliation = snapshot(id + '-incierto');
    report.reconciliation = { step: id, observedActive: Number(reconciliation.observed.relacion[0]?.activo), action: 'Reintento de la misma key/cuerpo; ninguna intención nueva.' }; save();
    r = await request(id + '-misma-key-conciliacion', 'POST', intent.route, intent.body, intent.key);
  }
  return r;
}
async function verifyRead(id, active) {
  const r = await request(id, 'GET', '/perfiles/' + PROFILE + '/permisos?Page=1&PageSize=100');
  const rows = r.data?.data;
  check(accepted(r) && Array.isArray(rows) && rows.filter(x => x.Permiso?.Codigo === PERMISSION).length === 1 &&
    rows.find(x => x.Permiso?.Codigo === PERMISSION).RelacionActiva === active, id);
}
function assertTransition(response, initial, final, id) {
  const d = response.data?.data;
  check(accepted(response), id + '_HTTP200');
  check(d?.PerfilCodigo === PROFILE && d?.PermisoCodigo === PERMISSION && d.EstadoAnterior === initial && d.EstadoActual === final &&
    d.CambioAplicado === true && d.UsuariosAfectados === 1 && d.RequiereNuevoLogin === true, id + '_CONTRATO');
  check(same(Object.keys(d).sort(), ['PerfilCodigo','PermisoCodigo','EstadoAnterior','EstadoActual','CambioAplicado','UsuariosAfectados','RequiereNuevoLogin'].sort()), id + '_SIETE_CAMPOS');
}
async function main() {
  ensure(process.argv[2] === 'SCRUM-506:perfil-6:permiso-1:autorizado', 'REAL506_AUTHORIZED_SCOPE_REQUIRED');
  ensure(path.dirname(directory)===path.resolve(ROOT,'.tmp/scrum506-real'),'REAL506_RESUME_DIRECTORY_REJECTED');
  if(resume){
    report=JSON.parse(fs.readFileSync(path.join(directory,'resultado.json'),'utf8'));
    ensure(report.outcome==='failed' && report.failureCode==='REAL506_REVOCATION_NOT_ATTRIBUTED' && report.steps.length===2,'REAL506_RESUME_STATE_REJECTED');
    report.recovery={reason:'El proveedor retornó SHA1 como byte[]; se normaliza a ASCII sin cambiar las intenciones.',resumedAtUtc:new Date().toISOString(),originalHostStopped:report.hostStopped};
    report.outcome='in_progress';delete report.failureCode;report.hostStopped=false;
    for(const s of report.snapshots)for(const e of s.observed.eventos)if(Array.isArray(e.huella_clave))e.huella_clave=Buffer.from(e.huella_clave).toString('ascii');
    before=report.snapshots.find(s=>s.step==='antes');
  }
  fs.mkdirSync(directory, { recursive: true }); save(); fs.writeFileSync('.tmp/scrum506-real-ultimo.txt', directory);
  if(!resume){before = snapshot('antes'); scope(before, 1);}
  report.sources = ['DocuArchiCore','DocuArchi.Api','MiApp.DTOs','MiApp.Models','MiApp.Repository','MiApp.Services'].map(repo => {
    const repoRoot = repo === 'DocuArchiCore' ? ROOT : path.resolve(ROOT, '..', repo);
    const sha = cp.spawnSync('git', ['-C', repoRoot, 'rev-parse', 'HEAD'], {encoding:'utf8',windowsHide:true});
    ensure(sha.status === 0 && /^[a-f0-9]{40}$/.test(sha.stdout.trim()), 'REAL506_SOURCE_COMMIT_UNKNOWN');
    return { repo, sha: sha.stdout.trim() };
  });
  report.before = { relation: before.observed.relacion[0], auditEvents: before.observed.eventos.length, activeMembers: 1 }; save();
  await startHost();
  const config = loadConfig('.tmp/scrum506-e2e.local.json'); config.baseUrl = baseUrl;
  config.probe = { ...config.probe, disableKeepAlive: true, timeoutMs: 30000 }; client = createHttpClient(config);
  const auth = await login(configForAuthProfile(config, 'rbacAdministrador'), client); token = auth.token;
  const jwt = JSON.parse(Buffer.from(token.split('.')[1], 'base64url').toString());
  const ids = [jwt.sub, jwt.nameid, jwt['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'], jwt.id, jwt.userId, jwt.UsuarioId];
  check(ids.some(id => String(id) === '141'), 'LOGIN_ACTOR_141');
  const claims = [jwt.perm].flat(); check(['ADM_RBAC_CONSULTAR','ADM_RBAC_ASIGNAR','ADM_RBAC_REVOCAR'].every(c => claims.includes(c)), 'LOGIN_CAPACIDADES');
  if(!resume)await verifyRead('GET-antes', true);
  const intents = resume ? JSON.parse(fs.readFileSync(path.join(directory,'intenciones-private.json'),'utf8')) : ['revocar','asignar'].map(operation => ({ operation, key: randomUUID(), route: '/perfiles/' + PROFILE + '/permisos/' + PERMISSION + '/' + operation,
    body: { motivo: 'SCRUM-506: recorrido real autorizado; ' + (operation === 'revocar' ? 'revocar temporalmente ADM_MENU_VER' : 'reactivar ADM_MENU_VER y recuperar el acceso') + ' en E2E_RBAC_CONSULTA_A.', estadoEsperado: operation === 'revocar' ? 'activo' : 'inactivo' } }));
  if(!resume)fs.writeFileSync(path.join(directory, 'intenciones-private.json'), JSON.stringify(intents, null, 2), { mode: 0o600, flag: 'wx' });
  report.intents = intents.map(({ key, ...intent }) => intent); save();
  const current = resume ? report.snapshots.find(s=>s.step==='precomando') : snapshot('precomando');
  if(!resume){scope(current, 1);check(same(current.observed.relacion, before.observed.relacion) && same(current.protected, before.protected) && same(current.observed.eventos, before.observed.eventos), 'SIN_CAMBIOS_CONCURRENTES_ANTES');}
  const revoke = resume ? {ok:report.steps[1].transportOk,statusCode:report.steps[1].statusCode,data:report.steps[1].response} : await sendIntent(intents[0], 'R11-revocar');
  const revoked = snapshot(resume?'revocado-reanudacion':'revocado');scope(revoked,0);
  ensure(same(revoked.protected,before.protected),'REAL506_RESUME_CONCURRENT_CHANGES');
  // Reactivar después de acreditar que ESTA intención causó la revocación; nunca tocar una transición ajena.
  const delta = revoked.observed.eventos.filter(e => !before.observed.eventos.some(old => old.id_evento === e.id_evento));
  const ownsRevocation = Number(revoked.observed.relacion[0]?.activo) === 0 && delta.length === 1 && delta[0].operacion === 'revocar' &&
    Number(delta[0].id_actor) === 141 && delta[0].huella_clave === createHash('sha1').update(intents[0].key).digest('hex');
  ensure(ownsRevocation, 'REAL506_REVOCATION_NOT_ATTRIBUTED');
  let replayRevoke, assign, replayAssign;
  try {
    replayRevoke = await sendIntent(intents[0], 'R11-replay');
  } finally {
    // La recuperación autorizada se intenta aun si falla la prueba del replay.
    assign = await sendIntent(intents[1], 'R10-reactivar');
  }
  const assigned = snapshot('reactivado'); scope(assigned, 1);
  replayAssign = await sendIntent(intents[1], 'R10-replay');
  const final = snapshot('cierre'); scope(final, 1);
  assertTransition(revoke, 'activo', 'inactivo', 'R11'); assertTransition(assign, 'inactivo', 'activo', 'R10');
  for (const [id, first, replay] of [['R11',revoke,replayRevoke],['R10',assign,replayAssign]]) {
    check(accepted(replay) && same(first.data.data, replay.data.data), id + '_REPLAY_RESULTADO_ORIGINAL');
    check(typeof first.data.meta?.RequestId === 'string' && typeof replay.data.meta?.RequestId === 'string' &&
      first.data.meta.RequestId !== replay.data.meta.RequestId, id + '_REPLAY_CORRELACION_ACTUAL');
  }
  check(revoked.observed.relacion[0].asignado_en === before.observed.relacion[0].asignado_en &&
    revoked.observed.relacion[0].asignado_por === before.observed.relacion[0].asignado_por, 'R11_CONSERVA_AUTORIA');
  check(Number(final.observed.relacion[0].asignado_por) === 141 && final.observed.relacion[0].asignado_en !== before.observed.relacion[0].asignado_en, 'R10_RENUEVA_AUTORIA');
  check(same(assigned.observed.relacion, final.observed.relacion) && same(assigned.observed.eventos, final.observed.eventos), 'R10_REPLAY_SIN_DML_EVENTO');
  check([current,revoked,assigned,final].every(s => same(before.protected, s.protected)), 'OTRAS_TABLAS_RBAC_SIN_CAMBIOS');
  const newEvents = final.observed.eventos.filter(e => !before.observed.eventos.some(old => old.id_evento === e.id_evento));
  check(newEvents.length === 2 && final.observed.eventos.length === before.observed.eventos.length + 2, 'DOS_EVENTOS_SIN_DUPLICADOS');
  check(newEvents.every((e,i) => e.familia === 'perfil_permiso' && e.operacion === (i === 0 ? 'revocar' : 'asignar') &&
    Number(e.id_actor) === 141 && Number(e.cambio_aplicado) === 1 && Number(e.estado_http) === 200 &&
    e.request_id === (i === 0 ? revoke : assign).data.meta.RequestId), 'EVENTOS_ACTOR_OPERACION_CORRELACION');
  await verifyRead('GET-cierre', true);
  const audit = await request('GET-auditoria', 'GET', '/auditoria?PerfilCodigo=' + PROFILE + '&Page=1&PageSize=100');
  check(accepted(audit) && newEvents.every(e => audit.data.data.some(a => a.CorrelacionEvento === e.request_id && a.PermisoCodigo === PERMISSION)), 'AUDITORIA_HTTP_CONTRASTA_SQL');
  report.after = { relation: final.observed.relacion[0], auditEvents: final.observed.eventos.length, newEvents,
    activeMembers: 1, otherRbacRowsUnchanged: true };
  report.outcome = 'passed'; report.completedAtUtc = new Date().toISOString(); save();
}
main().catch(error => {
  report.outcome = 'failed'; report.failureCode = /^REAL506_[A-Z0-9_]+$/.test(error.message) ? error.message : 'REAL506_PRIVATE_DETAILS_OMITTED';
  try { if (before) { const final = snapshot('cierre-ante-fallo'); report.finalObservedActive = Number(final.observed.relacion[0]?.activo); } } catch {}
  if (fs.existsSync(directory)) save(); process.exitCode = 1;
}).finally(async () => {
  if (host) {
    if (host.exitCode === null) { const exited = once(host, 'exit'); host.kill(); await Promise.race([exited, pause(6000)]); }
    report.hostStopped = host.exitCode !== null || host.signalCode !== null;
  }
  token = undefined;
  if (fs.existsSync(directory)) save();
  console.log(JSON.stringify({ outcome: report.outcome, requests: report.steps.length, assertions: report.assertions.length,
    passed: report.assertions.filter(a => a.passed).length, finalActive: report.after?.relation?.activo ?? report.finalObservedActive,
    hostStopped: report.hostStopped, failureCode: report.failureCode, report: path.join(directory, 'resultado.json') }));
});
