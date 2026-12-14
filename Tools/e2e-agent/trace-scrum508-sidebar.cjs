// Captura las entradas/salidas del mismo runner real sin modificar sus aserciones.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const { ejecutar } = require('./run-scrum508-sidebar.cjs');

const root = path.resolve(__dirname, '../..');
const index = process.argv.indexOf('--output');
const output = path.resolve(root, index < 0
  ? 'Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/Evidencias/E2E-Entradas-Salidas'
  : process.argv[index + 1]);
if (index < 0) process.argv.push('--output', output);
const originalFetch = global.fetch;
const exchanges = [];
let nextId = 0;

function sanitizar(value, field = '') {
  if (/password|pasw|token|secret|connectionstring|authorization|cookie/i.test(field)) return '[OCULTO]';
  if (Array.isArray(value)) return value.map(item => sanitizar(item));
  if (value && typeof value === 'object') return Object.fromEntries(Object.entries(value).map(([key, item]) => [key, sanitizar(item, key)]));
  if (typeof value === 'string' && /\beyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\b/.test(value)) return '[JWT OCULTO]';
  return value;
}

global.fetch = async (url, options = {}) => {
  const route = new URL(url).pathname;
  if (!['/api/account/me/preferencias/sidebar', '/api/accout/ValidaUserAplicacion'].includes(route))
    return originalFetch(url, options);
  const entry = { id: ++nextId, startedAtUtc: new Date().toISOString(),
    request: { method: options.method || 'GET', path: route,
      headers: sanitizar(options.headers || {}), body: options.body ? sanitizar(JSON.parse(options.body)) : null } };
  exchanges.push(entry);
  const started = Date.now();
  try {
    const response = await originalFetch(url, options);
    const body = await response.clone().json();
    entry.response = { status: response.status, headers: Object.fromEntries(
      ['content-type', 'cache-control', 'x-request-id'].map(key => [key, response.headers.get(key)])), body: sanitizar(body) };
    return response;
  } catch (error) { entry.transportFailure = error.name; throw error; }
  finally { entry.durationMs = Date.now() - started; entry.completedAtUtc = new Date().toISOString(); }
};

(async () => {
  try { await ejecutar(); }
  catch { process.exitCode = 2; console.error('SCRUM508_HTTP_TRACE_FAILED'); }
  finally {
    global.fetch = originalFetch;
    fs.mkdirSync(output, { recursive: true });
    const sorted = exchanges.sort((left, right) => left.id - right.id);
    const trace = { issueKey: 'SCRUM-508', kind: 'real_http_request_response_trace',
      sanitization: 'Se ocultan credenciales, JWT, cookies y cadenas de conexión; el resto procede de HTTP real.',
      wrapperSha256: crypto.createHash('sha256').update(fs.readFileSync(__filename)).digest('hex'),
      command: 'node Tools/e2e-agent/trace-scrum508-sidebar.cjs --live',
      requestCount: sorted.length, exchanges: sorted };
    fs.writeFileSync(path.join(output, 'intercambios-http.json'), JSON.stringify(trace, null, 2) + '\n');
    const lines = ['# SCRUM-508 — Entradas y salidas HTTP reales', '',
      'Solicitudes y respuestas de una nueva ejecución del E2E backend. Contraseñas, tokens y cookies ocultos.', '',
      `Intercambios HTTP registrados: ${sorted.length}. Resultado completo en resultado.json.`, ''];
    for (const entry of sorted) lines.push(`## ${entry.id}. ${entry.request.method} ${entry.request.path}`, '',
      `Inicio UTC: ${entry.startedAtUtc}. Duración: ${entry.durationMs} ms.`, '', '**Entrada**', '',
      '```json', JSON.stringify(entry.request, null, 2), '```', '', '**Salida observada**', '',
      '```json', JSON.stringify(entry.response || { transportFailure: entry.transportFailure }, null, 2), '```', '');
    fs.writeFileSync(path.join(output, 'entradas-salidas.md'), lines.join('\n'));
    console.log(JSON.stringify({ httpExchanges: sorted.length, trace: path.relative(root, path.join(output, 'entradas-salidas.md')) }));
  }
})();
