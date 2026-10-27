const test = require('node:test');
const assert = require('node:assert/strict');
const { createHttpClient } = require('../src/httpClient');

// The owned MySQL/Kestrel fixture supplies signed synthetic JWTs. This tests JWT
// authentication and the real HTTP pipeline; it does not test the login endpoint.
test('SCRUM-430 real historical HTTP consumer', { skip: !process.env.SCRUM430_E2E_URL }, async () => {
  const base = new URL(process.env.SCRUM430_E2E_URL);
  assert.ok(['127.0.0.1', 'localhost'].includes(base.hostname));
  const client = createHttpClient({ probe: { timeoutMs: 15000, disableKeepAlive: true } });
  const send = token => client.request({ method: 'POST', url: new URL('/api/GestionCorrespondencia/respuestas/contexto-historico', base).href,
    headers: token ? { Authorization: `Bearer ${token}`, 'X-Request-Id': 'scrum430-node' } : {},
    data: { idRespuestaRadicado: 101, incluirResumen: true, incluirFragmentos: true } });
  const response = await send(process.env.SCRUM430_E2E_TOKEN);
  assert.equal(response.statusCode, 200); assert.equal(response.data.success, true);
  assert.equal(response.data.message, 'OK');
  assert.ok(Array.isArray(response.data.data.Fuentes)); assert.ok(Array.isArray(response.data.data.DatosFaltantes));
  const common = response.data.data.AgentContext;
  assert.equal(common.schemaVersion, 'agent-context-v1'); assert.equal(common.requestId, 'scrum430-node');
  assert.equal(common.sources.length, 1); assert.equal(common.sources[0].fragmentId, 'synthetic-fragment-1');
  assert.equal(common.sources[0].sourceVersion, 'v1');
  const second = await send(process.env.SCRUM430_E2E_TOKEN);
  assert.notEqual(second.data.data.AgentContext.contextRequestId, common.contextRequestId);
  assert.equal((await send()).statusCode, 401);
  const denied = await send(process.env.SCRUM430_E2E_DENIED_TOKEN);
  assert.equal(denied.statusCode, 400); assert.equal(denied.data.success, false);
  assert.deepEqual(denied.data.data.AgentContext.sources, []);
});
