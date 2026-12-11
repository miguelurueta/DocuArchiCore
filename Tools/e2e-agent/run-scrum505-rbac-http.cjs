// Recorrido TCP real: login existente, API Production sin sustituciones DI y MySQL aislado.
// Se invoca desde run-scrum505-rbac-mysql.ps1; nunca acepta una base de aplicación.
const fs = require('node:fs');
const path = require('node:path');
const net = require('node:net');
const { randomUUID } = require('node:crypto');
const { spawn } = require('node:child_process');
const { once } = require('node:events');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const { validarEnvelopeRbac } = require('./src/scrum504RbacE2e');

const ROOT = path.resolve(__dirname, '../..');
const BASE = '/api/administracion/seguridad/rbac';
const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));
function exigir(condition, code) { if (!condition) throw new Error(code); }
function rutaLocal(value) {
  const url = new URL(value);
  exigir(['localhost', '127.0.0.1'].includes(url.hostname) && !url.username && !url.password, 'SCRUM505_HTTP_HOST_NO_LOCAL');
  return url.origin;
}

async function ejecutarRecorridoHttpRbac(fixturePath, authConfigPath, privateHostPath) {
  const fixture = JSON.parse(fs.readFileSync(fixturePath, 'utf8').replace(/^\uFEFF/, ''));
  exigir(/^scrum504_fixture_[a-f0-9]{12}$/.test(fixture.database) && /^[a-f0-9]{32}$/.test(fixture.owner), 'SCRUM505_HTTP_FIXTURE_INVALIDO');
  exigir(typeof fixture.connection === 'string' && new RegExp('(?:^|;)\\s*database\\s*=\\s*' + fixture.database + '\\s*(?:;|$)', 'i').test(fixture.connection), 'SCRUM505_HTTP_BASE_INVALIDA');
  const authConfig = loadConfig(authConfigPath);
  rutaLocal(authConfig.baseUrl);
  const client = createHttpClient(authConfig);
  const tokens = {};
  for (const profile of ['rbacAdministrador', 'rbacSinCapacidades']) {
    const result = await login(configForAuthProfile(authConfig, profile), client);
    tokens[profile] = result.token; // Solo memoria; no incluir JWT en archivos, errores o informes.
  }
  const runtime = path.dirname(fixturePath);
  const hostConfig = JSON.parse(fs.readFileSync(privateHostPath, 'utf8').replace(/^\uFEFF/, ''));
  for (const key of Object.keys(hostConfig.ConnectionStrings || {})) hostConfig.ConnectionStrings[key] = fixture.connection;
  hostConfig.DbEngine = 'mysql';
  const hostFile = path.join(runtime, 'http-host-private.json');
  fs.writeFileSync(hostFile, JSON.stringify(hostConfig));
  const listener = net.createServer();
  listener.listen(0, '127.0.0.1');
  await once(listener, 'listening');
  const baseUrl = 'http://127.0.0.1:' + listener.address().port;
  await new Promise(resolve => listener.close(resolve));
  const env = { ...process.env, DOCUARCHI_EMAIL_CONFIG_FILE: hostFile, DbEngine: 'mysql',
    DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production',
    DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
    EmailDispatch__Broker__UseAzureServiceBus: 'false', Radicacion__E2ERequestDump__Enabled: 'false',
    Logging__LogLevel__Default: 'Warning', Logging__LogLevel__Microsoft: 'Warning',
    RuntimePaths__Root: path.join(runtime, 'runtime'), RuntimePaths__Logs: path.join(runtime, 'logs'),
    StoragePaths__Logs: path.join(runtime, 'logs'), StoragePaths__TemporaryUploads: path.join(runtime, 'uploads') };
  for (const key of Object.keys(env)) if (/^ConnectionStrings__/i.test(key)) env[key] = fixture.connection;
  for (const key of Object.keys(hostConfig.ConnectionStrings)) env['ConnectionStrings__' + key] = fixture.connection;
  const dll = path.join(ROOT, '.tmp/scrum505-build/DocuArchi.Api.dll');
  exigir(fs.existsSync(dll), 'SCRUM505_HTTP_COMPILACION_REQUERIDA');
  const fd = fs.openSync(path.join(runtime, 'http-host-private.log'), 'w');
  const processHost = spawn('dotnet', [dll, '--urls', baseUrl, '--environment', 'Production'], {
    cwd: path.resolve(ROOT, '../DocuArchi.Api'), env, windowsHide: true, stdio: ['ignore', fd, fd]
  });
  fs.closeSync(fd);
  const report = { issueKey: 'SCRUM-505', recordedAtUtc: new Date().toISOString(), outcome: 'failed',
    environment: 'Production', transport: 'HTTP TCP', authentication: 'JWT obtenido mediante login real, sin fabricar tokens',
    mocks: false, fixtureDatabase: fixture.database, apis: [], steps: [], durableExpectations: [],
    realDatabaseRbacWrites: 0, limits: ['Login contra el host configurado y ejecución RBAC contra fixture independiente; no ejecuta React ni acredita despliegue productivo.'] };
  let currentStep = 'iniciar-host';
  async function request(id, api, method, route, expected, body, key, token = tokens.rbacAdministrador) {
    currentStep = id;
    const response = await client.request({ method, url: baseUrl + BASE + route,
      headers: { ...(token ? { Authorization: 'Bearer ' + token } : {}), ...(key ? { 'Idempotency-Key': key } : {}) }, data: body });
    exigir(response.ok, 'SCRUM505_HTTP_TRANSPORTE_FALLIDO');
    exigir(response.statusCode === expected, 'SCRUM505_HTTP_ESTADO_INESPERADO');
    let data;
    if (expected === 200 || expected === 201) {
      data = response.data;
      exigir(data?.success === true && typeof data.meta?.RequestId === 'string' && data.meta.RequestId.length > 0, 'SCRUM505_HTTP_ENVELOPE_INVALIDO');
    } else data = validarEnvelopeRbac(response, expected);
    report.steps.push({ id, api, method, statusCode: response.statusCode, expected, passed: true, requestId: data.meta.RequestId });
    return data;
  }
  async function comprobarComando(api, operation, method, route, body, before, after) {
    const key = randomUUID();
    const first = await request(api + '-cambio', api, method, route, operation === 'crear' ? 201 : 200, body, key);
    const fields = ['CambioAplicado', 'EstadoAnterior', 'EstadoActual', 'Reproducido', 'UsuariosAfectados', 'RequiereNuevoLogin'].sort();
    exigir(JSON.stringify(Object.keys(first.data).sort()) === JSON.stringify(fields), 'SCRUM505_HTTP_RESULTADO_NO_CERRADO');
    exigir(first.data.CambioAplicado === true && first.data.Reproducido === false && first.data.EstadoAnterior === before && first.data.EstadoActual === after,
      'SCRUM505_HTTP_TRANSICION_INVALIDA');
    const replay = await request(api + '-replay', api, method, route, operation === 'crear' ? 201 : 200, body, key);
    exigir(replay.data.Reproducido === true && replay.meta.RequestId !== first.meta.RequestId &&
      JSON.stringify({ ...replay.data, Reproducido: false }) === JSON.stringify(first.data), 'SCRUM505_HTTP_REPLAY_INVALIDO');
    await request(api + '-sin-capacidad', api, method, route, 403, body, randomUUID(), tokens.rbacSinCapacidades);
    await request(api + '-sin-token', api, method, route, 401, body, randomUUID(), null);
    report.durableExpectations.push({ api, key, operation, before, after, httpStatus: operation === 'crear' ? 201 : 200 });
    report.apis.push({ api, method, route: route.replace(codigo, '{perfilCodigo}'), outcome: 'passed', transitionVerified: true, replayVerified: true, denialVerified: true });
  }
  async function revision(operation, user) {
    const value = await request('revision-' + operation, 'R02', 'GET', '/perfiles/' + codigo + '?OperacionImpacto=' + operation + (user ? '&UsuarioImpactoId=' + user : ''), 200);
    const impact = value.meta?.Metadata?.Impacto;
    exigir(impact && /^[a-f0-9]{64}$/.test(impact.HuellaImpacto), 'SCRUM505_HTTP_REVISION_INVALIDA');
    return { Motivo: 'Prueba HTTP TCP aislada SCRUM505', EstadoEsperado: impact.EstadoAnterior, HuellaImpactoEsperada: impact.HuellaImpacto };
  }
  const codigo = 'E2E505_' + randomUUID().replaceAll('-', '').slice(0, 12).toUpperCase();
  try {
    let ready = false;
    for (let i = 0; i < 100 && processHost.exitCode === null; i++) {
      const r = await client.request({ method: 'GET', url: baseUrl + BASE + '/perfiles' });
      if (r.statusCode === 401) { ready = true; break; }
      await sleep(300);
    }
    exigir(ready, 'SCRUM505_HTTP_HOST_NO_DISPONIBLE');
    const crear = { Codigo: codigo, Nombre: 'Perfil E2E real', Descripcion: null, Motivo: 'Prueba HTTP TCP aislada SCRUM505', EstadoEsperado: 'ausente' };
    await comprobarComando('R12', 'crear', 'POST', '/perfiles', crear, 'ausente', 'inactivo');
    const creado = await request('R12-lectura-persistida', 'R02', 'GET', '/perfiles/' + codigo, 200);
    exigir(creado.data.Codigo === codigo && creado.data.Activo === false && creado.data.PermisosVinculados === 0 && creado.data.UsuariosVinculados === 0, 'SCRUM505_HTTP_CREACION_NO_PERSISTIDA');
    const editar = { Nombre: 'Perfil E2E editado', Descripcion: 'Actualizacion verificada', NombreEsperado: 'Perfil E2E real', DescripcionEsperada: null, Motivo: crear.Motivo, EstadoEsperado: 'inactivo' };
    await comprobarComando('R13', 'editar', 'PATCH', '/perfiles/' + codigo, editar, 'inactivo', 'inactivo');
    const editado = await request('R13-lectura-persistida', 'R02', 'GET', '/perfiles/' + codigo, 200);
    exigir(editado.data.Nombre === editar.Nombre && editado.data.Descripcion === editar.Descripcion, 'SCRUM505_HTTP_EDICION_NO_PERSISTIDA');
    await comprobarComando('R14', 'activar', 'POST', '/perfiles/' + codigo + '/activar', await revision('activar'), 'inactivo', 'activo');
    exigir((await request('R14-lectura-persistida', 'R02', 'GET', '/perfiles/' + codigo, 200)).data.Activo === true, 'SCRUM505_HTTP_ACTIVACION_NO_PERSISTIDA');
    await comprobarComando('R08', 'asignar', 'POST', '/usuarios/142/perfiles/' + codigo + '/asignar', await revision('asignar', 142), 'ausente', 'activo');
    const asignado = await request('R08-lectura-persistida', 'R06', 'GET', '/usuarios/142/perfiles?PerfilCodigo=' + codigo, 200);
    exigir(asignado.meta.Total === 1 && asignado.data[0].RelacionActiva === true, 'SCRUM505_HTTP_ASIGNACION_NO_PERSISTIDA');
    await comprobarComando('R09', 'revocar', 'POST', '/usuarios/142/perfiles/' + codigo + '/revocar', await revision('revocar', 142), 'activo', 'inactivo');
    const revocado = await request('R09-lectura-persistida', 'R06', 'GET', '/usuarios/142/perfiles?PerfilCodigo=' + codigo, 200);
    exigir(revocado.meta.Total === 1 && revocado.data[0].RelacionActiva === false, 'SCRUM505_HTTP_REVOCACION_NO_PERSISTIDA');
    await comprobarComando('R15', 'desactivar', 'POST', '/perfiles/' + codigo + '/desactivar', await revision('desactivar'), 'activo', 'inactivo');
    exigir((await request('R15-lectura-persistida', 'R02', 'GET', '/perfiles/' + codigo, 200)).data.Activo === false, 'SCRUM505_HTTP_DESACTIVACION_NO_PERSISTIDA');
    const queries = [ ['R01', '/perfiles'], ['R02', '/perfiles/' + codigo], ['R03', '/permisos'],
      ['R04', '/perfiles/' + codigo + '/permisos'], ['R05', '/perfiles/' + codigo + '/usuarios'],
      ['R06', '/usuarios/142/perfiles?PerfilCodigo=' + codigo], ['R07', '/usuarios/142/permisos-efectivos'],
      ['R16', '/auditoria?PerfilCodigo=' + codigo], ['R17', '/perfiles/' + codigo + '/catalogo-permisos'], ['R18', '/usuarios'] ];
    for (const [api, route] of queries) {
      const value = await request(api + '-consulta', api, 'GET', route, 200);
      exigir(api === 'R02' ? value.data.Codigo === codigo : Array.isArray(value.data) && Number.isInteger(value.meta.Total), 'SCRUM505_HTTP_CONSULTA_INVALIDA');
      if (api === 'R16') exigir(value.meta.Total === 6, 'SCRUM505_HTTP_AUDITORIA_INCORRECTA');
      await request(api + '-sin-capacidad', api, 'GET', route, 403, undefined, undefined, tokens.rbacSinCapacidades);
      await request(api + '-sin-token', api, 'GET', route, 401, undefined, undefined, null);
      report.apis.push({ api, method: 'GET', route: route.replace(codigo, '{perfilCodigo}'), outcome: 'passed', denialVerified: true });
    }
    exigir(report.apis.length === 16 && new Set(report.apis.map(x => x.api)).size === 16, 'SCRUM505_HTTP_COBERTURA_INCOMPLETA');
    report.outcome = 'passed';
  } catch (error) {
    report.failure = { step: currentStep, code: /^SCRUM505_HTTP_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM505_HTTP_VERIFICACION_FALLIDA' };
  } finally {
    processHost.kill();
    await Promise.race([once(processHost, 'exit'), sleep(8000)]);
    report.hostStopped = processHost.exitCode !== null || processHost.signalCode !== null;
    if (!report.hostStopped) { processHost.kill('SIGKILL'); report.outcome = 'failed'; }
    report.profileCode = codigo;
    fs.writeFileSync(path.join(runtime, 'http-result-private.json'), JSON.stringify(report, null, 2));
    fs.rmSync(hostFile, { force: true });
  }
  console.log(JSON.stringify({ outcome: report.outcome, apis: report.apis.length, requests: report.steps.length, failure: report.failure, hostStopped: report.hostStopped }));
  return report;
}

if (require.main === module) {
  ejecutarRecorridoHttpRbac(...process.argv.slice(2)).then(report => { process.exitCode = report.outcome === 'passed' ? 0 : 1; })
    .catch(() => { console.error('SCRUM505_HTTP_CONFIGURACION_LOGIN_O_EJECUCION_FALLIDA'); process.exitCode = 2; });
}
module.exports = { ejecutarRecorridoHttpRbac };
