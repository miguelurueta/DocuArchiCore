const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');

// Opt-in is captured before loading .env. Records remain closed for manual review.
test('SCRUM-422 cierre de radicado real por HTTP, persistencia y replay', {
  skip: process.env.RUN_SCRUM422_LIVE_E2E !== '1' ? 'PENDIENTE: requiere radicado y ambiente autorizados' : false,
  timeout: 300000
}, async () => {
  const { loadConfig, configForAuthProfile } = require('../src/config');
  const { login } = require('../src/auth');
  const { createHttpClient } = require('../src/httpClient');
  const { joinUrl } = require('../src/utils');
  const { connectionString, queryRows, decodeClaims, first } = require('../src/workflowLiveFixtures');
  const required = name => { assert.ok(process.env[name], `Falta ${name}`); return process.env[name]; };
  const id = Number(required('SCRUM422_STATE_ID'));
  const userId = Number(required('SCRUM422_AUTHORIZED_USER_ID'));
  assert.ok(Number.isSafeInteger(id) && id > 0 && Number.isSafeInteger(userId) && userId > 0);
  const cfg = configForAuthProfile(loadConfig(required('E2E_CONFIG')), process.env.E2E_AUTH_PROFILE || 'instrumentosManager');
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  assert.equal(new URL(cfg.baseUrl).href, new URL(required('SCRUM422_AUTHORIZED_BASE_URL')).href);
  assert.equal(new URL(cfg.baseUrl).username, ''); assert.equal(new URL(cfg.baseUrl).password, '');
  cfg.probe = { ...cfg.probe, timeoutMs: 60000, disableKeepAlive: true };
  const client = createHttpClient(cfg);
  const auth = await login(cfg, client);
  const claims = decodeClaims(auth.token);
  assert.equal(Number(first(claims, ['usuarioid'])), userId, 'cuenta autorizada');
  const alias = first(claims, ['defaulalias']);
  assert.equal(alias, required('SCRUM422_AUTHORIZED_ALIAS'));
  const connection = connectionString(alias, 'radicacion');
  const query = sql => {
    assert.match(sql, /^SELECT\s/i); assert.ok(!sql.includes(';'));
    try { return queryRows(connection, sql); } catch { throw new Error('SCRUM422_SQL_VERIFICATION_FAILED'); }
  };
  const databaseHex = query('SELECT HEX(DATABASE())')[0][0];
  assert.equal(Buffer.from(databaseHex, 'hex').toString('utf8'), required('SCRUM422_AUTHORIZED_DATABASE'));
  const owner = query(`SELECT RELACION_ID_USUARIO_RADICACION FROM remit_dest_interno WHERE id_Remit_Dest_Int=${userId}`);
  assert.equal(owner.length, 1); const radicationUserId = Number(owner[0][0]);
  assert.ok(Number.isSafeInteger(radicationUserId) && radicationUserId > 0);
  const columns = query("SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_rad_estados_modulo_radicacion' ORDER BY ORDINAL_POSITION")
    .map(row => row[0]).filter(name => name.toLowerCase() !== 'estado');
  assert.ok(columns.length > 0); columns.forEach(name => assert.match(name, /^[A-Za-z0-9_]+$/));
  const fingerprint = () => query(`SELECT SHA1(CONCAT_WS('|',${columns.map(c => `IFNULL(CONCAT('V',HEX(\`${c}\`)),'N')`).join(',')})) FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${id}`)[0]?.[0];
  const counts = () => query(`SELECT (SELECT COUNT(*) FROM ra_cierre_radicacion_idempotencia WHERE id_estado_radicado=${id}),(SELECT COUNT(*) FROM ra_cierre_radicacion_auditoria WHERE id_estado_radicado=${id})`)[0].map(Number);
  const state = () => Number(query(`SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${id} AND id_usuario_radicado=${radicationUserId}`)[0]?.[0]);
  assert.equal(state(), 0); assert.deepEqual(counts(), [0,0]);
  const before = fingerprint(); assert.ok(before);
  const key = crypto.randomUUID(); // Intentionally never included in evidence/logs.
  const report = { issueKey: 'SCRUM-422', status: 'running', transport: 'real-http-and-mysql', idEstadoRadicado: id,
    startedAtUtc: new Date().toISOString(), requests: [], before: { state: 0, counts: [0,0], fingerprint: before } };
  const output = path.resolve(__dirname, '../reports/scrum-422-close-radication', `state-${id}-${Date.now()}.json`);
  const save = () => { fs.mkdirSync(path.dirname(output), { recursive: true }); fs.writeFileSync(output, JSON.stringify(report,null,2)); };
  const route = `/api/radicacion/estados/${id}`;
  const http = async (method, url, body, expected, idempotencyKey = key, authenticated = true) => {
    const response = await client.request({ method, url: joinUrl(cfg.baseUrl, url),
      headers: { ...(authenticated ? { Authorization: `Bearer ${auth.token}` } : {}),
        ...(method === 'POST' ? { 'Content-Type':'application/json', 'Idempotency-Key':idempotencyKey } : {}) },
      ...(body ? { data:body } : {}) });
    const requestId = first(response.data?.meta, ['RequestId']);
    report.requests.push({ method, route:url, status:response.statusCode, expected,
      requestId: typeof requestId === 'string' && /^[\w:.-]{1,128}$/.test(requestId) ? requestId : null }); save();
    assert.equal(response.statusCode,expected, `${method} HTTP esperado`);
    return response.data;
  };
  try {
    save();
    await http('POST',`${route}/cierre`,{policyVersion:'1.0',confirmed:true},401,key,false);
    const policy = await http('GET',`${route}/politica-terminacion`,null,200);
    assert.equal(first(policy.data,['Mode']),'CloseRadication');
    assert.equal(first(first(policy.data,['NextAction']),['CommandUri']),`${route}/cierre`);
    const closed = await http('POST',`${route}/cierre`,{policyVersion:'1.0',confirmed:true},200);
    assert.equal(closed.success,true); assert.equal(first(closed.data,['Replayed']),false);
    assert.equal(first(closed.data,['PreviousState']),0); assert.equal(first(closed.data,['CurrentState']),2);
    assert.equal(Number(first(closed.data,['IdEstadoRadicado'])),id);
    const auditId = Number(first(closed.data,['AuditId'])); assert.ok(Number.isSafeInteger(auditId) && auditId>0);
    assert.equal(state(),2); assert.deepEqual(counts(),[1,1]); assert.equal(fingerprint(),before);
    const persisted = query(`SELECT i.estado,i.id_cierre_auditoria,a.estado_anterior,a.estado_nuevo,a.id_usuario_gestion,a.id_usuario_radicacion,a.request_id FROM ra_cierre_radicacion_idempotencia i JOIN ra_cierre_radicacion_auditoria a ON a.id_cierre_idempotencia=i.id_cierre_idempotencia WHERE i.id_estado_radicado=${id}`);
    assert.equal(persisted.length,1); assert.equal(persisted[0][0],'COMPLETED');
    assert.equal(Number(persisted[0][1]),auditId); assert.deepEqual(persisted[0].slice(2,6).map(Number),[0,2,userId,radicationUserId]);
    assert.equal(persisted[0][6],first(closed.meta,['RequestId']));
    const replay = await http('POST',`${route}/cierre`,{policyVersion:'1.0',confirmed:true},200);
    assert.equal(first(replay.data,['Replayed']),true);
    for(const field of ['IdEstadoRadicado','PreviousState','CurrentState','ClosedAtUtc','AuditId'])
      assert.equal(first(replay.data,[field]),first(closed.data,[field]));
    const conflict = await http('POST',`${route}/cierre`,{policyVersion:'1.0',confirmed:true},409,crypto.randomUUID());
    assert.equal(first(conflict.errors[0],['Code']),'RADICATION_CLOSE_CONCURRENCY_CONFLICT');
    assert.deepEqual(counts(),[1,1]); assert.equal(state(),2); assert.equal(fingerprint(),before);
    report.after={state:2,counts:[1,1],fingerprint:before,auditId}; report.status='passed';
  } catch { report.status='failed'; throw new Error('SCRUM422_LIVE_ASSERTION_FAILED_REVIEW_SANITIZED_REPORT'); }
  finally { report.completedAtUtc=new Date().toISOString(); report.recordsRetained=true; save(); }
});
