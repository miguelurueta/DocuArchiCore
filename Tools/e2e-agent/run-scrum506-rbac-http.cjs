// Recorrido TCP real: login existente, API Production sin sustituciones DI y MySQL aislado.
// Se invoca desde run-scrum506-rbac-mysql.ps1; nunca acepta una base de aplicación.
const fs = require('node:fs');
const path = require('node:path');
const net = require('node:net');
const { randomUUID } = require('node:crypto');
const { spawn, spawnSync } = require('node:child_process');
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
  exigir(['localhost', '127.0.0.1'].includes(url.hostname) && !url.username && !url.password, 'SCRUM506_HTTP_HOST_NO_LOCAL');
  return url.origin;
}

function validarErrorComandoRbac(response, expected) {
  const allowed = {
    400: ['RBAC_SOLICITUD_INVALIDA'], 401: ['RBAC_NO_AUTENTICADO'],
    403: ['RBAC_OPERACION_NO_AUTORIZADA', 'RBAC_DELEGACION_NO_PERMITIDA'],
    404: ['RBAC_RECURSO_NO_ENCONTRADO'], 409: ['RBAC_ESTADO_EN_CONFLICTO'],
    500: ['RBAC_OPERACION_FALLIDA'], 503: ['RBAC_DEPENDENCIA_NO_DISPONIBLE', 'RBAC_RESULTADO_INCIERTO']
  };
  const value = response.data;
  exigir(value?.success === false && value.data === null && value.meta?.Status === 'error'
    && allowed[expected]?.includes(value.message), 'SCRUM506_HTTP_ERROR_CONTRATO_INVALIDO');
  exigir(typeof value.meta.RequestId === 'string' && /^[A-Za-z0-9_:.\-]{1,64}$/.test(value.meta.RequestId),
    'SCRUM506_HTTP_CORRELACION_INVALIDA');
  exigir(Array.isArray(value.errors) && value.errors.length > 0 && value.errors.every(e =>
    e.Code === value.message && typeof e.UserMessage === 'string' && e.UserMessage.length > 0),
    'SCRUM506_HTTP_ERROR_CODIGO_INVALIDO');
  const diagnostic = value.meta.Metadata;
  exigir(diagnostic && ['Stage', 'Operation', 'TechnicalCode', 'TechnicalDetail'].every(k =>
    typeof diagnostic[k] === 'string' && diagnostic[k].length > 0), 'SCRUM506_HTTP_DIAGNOSTICO_INVALIDO');
  return value;
}

async function ejecutarRecorridoHttpRbac(fixturePath, authConfigPath, privateHostPath) {
  const fixture = JSON.parse(fs.readFileSync(fixturePath, 'utf8').replace(/^\uFEFF/, ''));
  exigir(/^scrum504_fixture_[a-f0-9]{12}$/.test(fixture.database) && /^[a-f0-9]{32}$/.test(fixture.owner), 'SCRUM506_HTTP_FIXTURE_INVALIDO');
  exigir(typeof fixture.connection === 'string' && new RegExp('(?:^|;)\\s*database\\s*=\\s*' + fixture.database + '\\s*(?:;|$)', 'i').test(fixture.connection), 'SCRUM506_HTTP_BASE_INVALIDA');
  exigir(/(?:^|;)\s*port\s*=\s*14351\s*(?:;|$)/i.test(fixture.connection), 'SCRUM506_HTTP_PUERTO_INVALIDO');
  exigir(/(?:^|;)\s*(?:server|host)\s*=\s*(?:127\.0\.0\.1|localhost)\s*(?:;|$)/i.test(fixture.connection), 'SCRUM506_HTTP_SERVIDOR_NO_LOCAL');
  exigir(/^[A-Z][A-Z0-9_]{0,79}$/.test(fixture.profileCode) && /^ADM_[A-Z0-9_]{1,116}$/.test(fixture.permissionCode)
    && /^[A-Z][A-Z0-9_]{0,79}$/.test(fixture.absentProfileCode), 'SCRUM506_HTTP_CODIGOS_INVALIDOS');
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
  const dll = path.join(ROOT, '.tmp/scrum506-build/DocuArchi.Api.dll');
  exigir(fs.existsSync(dll), 'SCRUM506_HTTP_COMPILACION_REQUERIDA');
  const fd = fs.openSync(path.join(runtime, 'http-host-private.log'), 'w');
  const processHost = spawn('dotnet', [dll, '--urls', baseUrl, '--environment', 'Production'], {
    cwd: path.resolve(ROOT, '../DocuArchi.Api'), env, windowsHide: true, stdio: ['ignore', fd, fd]
  });
  fs.closeSync(fd);
  const report = { issueKey: 'SCRUM-506', recordedAtUtc: new Date().toISOString(), outcome: 'failed',
    environment: 'Production', transport: 'HTTP TCP', authentication: 'JWT obtenido mediante login real, sin fabricar tokens',
    mocks: false, fixtureDatabase: fixture.database, apis: [], steps: [], durableExpectations: [],
    realDatabaseRbacWrites: 0, limits: ['Login contra el host configurado y ejecución RBAC contra fixture independiente; no ejecuta React ni acredita despliegue productivo.'] };
  let currentStep = 'iniciar-host';
  async function request(id, api, method, route, expected, body, key, token = tokens.rbacAdministrador) {
    currentStep = id;
    const response = await client.request({ method, url: baseUrl + BASE + route,
      headers: { ...(token ? { Authorization: 'Bearer ' + token } : {}), ...(key ? { 'Idempotency-Key': key } : {}) }, data: body });
    exigir(response.ok, 'SCRUM506_HTTP_TRANSPORTE_FALLIDO');
    if (response.statusCode !== expected) {
      const code = response.data?.errors?.[0]?.Code;
      const stage = response.data?.meta?.Metadata?.Stage;
      const technical = response.data?.meta?.Metadata?.TechnicalCode;
      report.unexpected = {
        expected, actual: response.statusCode,
        code: /^RBAC_[A-Z_]+$/.test(code || '') ? code : undefined,
        stage: /^[a-z_]+$/.test(stage || '') ? stage : undefined,
        technical: /^[A-Z_0-9]+$/.test(technical || '') ? technical : undefined
      };
      throw new Error('SCRUM506_HTTP_ESTADO_INESPERADO');
    }
    let data;
    if (expected === 200 || expected === 201) {
      data = response.data;
      exigir(data?.success === true && typeof data.meta?.RequestId === 'string' && data.meta.RequestId.length > 0, 'SCRUM506_HTTP_ENVELOPE_INVALIDO');
      if (method === 'GET') data = validarEnvelopeRbac(response, expected);
    } else data = validarErrorComandoRbac(response, expected);
    report.steps.push({ id, api, method, statusCode: response.statusCode, expected, passed: true, requestId: data.meta.RequestId });
    return data;
  }

  const codigo = fixture.profileCode;
  const permiso = fixture.permissionCode;
  const ruta = '/perfiles/' + codigo + '/permisos/' + permiso + '/';
  const mysql = 'C:/Program Files (x86)/MySQL/MySQL Server 5.1/bin/mysql.exe';
  function sqlFixture(sql) {
    exigir(/^scrum504_fixture_[a-f0-9]{12}$/.test(fixture.database), 'SCRUM506_HTTP_FIXTURE_INVALIDO');
    const result = spawnSync(mysql, ['--no-defaults', '--host=127.0.0.1', '--port=14351', '--user=root',
      '--database=' + fixture.database, '--batch', '--skip-column-names', '--execute=' + sql],
      { encoding: 'utf8', windowsHide: true, shell: false });
    exigir(result.status === 0, 'SCRUM506_HTTP_SQL_FIXTURE_FALLIDO');
    return result.stdout.trim();
  }
  async function comprobar(api, operation, before, after) {
    const key = randomUUID();
    const body = { motivo: 'Prueba HTTP real aislada SCRUM506', estadoEsperado: before };
    const first = await request(api + '-cambio', api, 'POST', ruta + operation, 200, body, key);
    const fields = ['PerfilCodigo', 'PermisoCodigo', 'EstadoAnterior', 'EstadoActual', 'CambioAplicado',
      'UsuariosAfectados', 'RequiereNuevoLogin'].sort();
    exigir(JSON.stringify(Object.keys(first.data).sort()) === JSON.stringify(fields), 'SCRUM506_HTTP_CONTRATO_INCORRECTO');
    exigir(first.data.PerfilCodigo === codigo && first.data.PermisoCodigo === permiso &&
      first.data.EstadoAnterior === before && first.data.EstadoActual === after &&
      first.data.CambioAplicado === true && first.data.UsuariosAfectados === 1 &&
      first.data.RequiereNuevoLogin === true, 'SCRUM506_HTTP_TRANSICION_INCORRECTA');
    const replay = await request(api + '-replay', api, 'POST', ruta + operation, 200, body, key);
    exigir(JSON.stringify(first.data) === JSON.stringify(replay.data) &&
      first.meta.RequestId !== replay.meta.RequestId, 'SCRUM506_HTTP_REPLAY_INCORRECTO');
    await request(api + '-sin-capacidad', api, 'POST', ruta + operation, 403, body, randomUUID(), tokens.rbacSinCapacidades);
    await request(api + '-sin-token', api, 'POST', ruta + operation, 401, body, randomUUID(), null);
    report.durableExpectations.push({ api, key, operation, before, after, httpStatus: 200 });
    report.apis.push({ api, method: 'POST', route: '/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/' + operation,
      outcome: 'passed', transitionVerified: true, replayVerified: true, denialVerified: true });
    return { key, body };
  }
  let autoridadAlterada = false;
  try {
    exigir(sqlFixture("SELECT COUNT(*) FROM scrum504_fixture_owner WHERE owner_key='" + fixture.owner + "'") === '1',
      'SCRUM506_HTTP_PROPIETARIO_INVALIDO');
    let ready = false;
    for (let i = 0; i < 100 && processHost.exitCode === null; i++) {
      const r = await client.request({ method: 'GET', url: baseUrl + BASE + '/perfiles' });
      if (r.statusCode === 401) { ready = true; break; }
      await sleep(300);
    }
    exigir(ready, 'SCRUM506_HTTP_HOST_NO_DISPONIBLE');
    const asignacion = await comprobar('R10', 'asignar', 'ausente', 'activo');
    exigir(sqlFixture("SELECT COUNT(*) FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE p.codigo='" + codigo + "' AND pe.codigo='" + permiso + "' AND pp.activo=1 AND pp.asignado_por=141") === '1', 'SCRUM506_HTTP_DML_NO_PERSISTIDO');
    const autoria = sqlFixture("SELECT CONCAT(pp.asignado_por,':',pp.asignado_en) FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil WHERE p.codigo='" + codigo + "'");
    const noopAsignar = await request('R10-noop', 'R10', 'POST', ruta + 'asignar', 200,
      { motivo: 'No-op real', estadoEsperado: 'activo' }, randomUUID());
    exigir(noopAsignar.data.CambioAplicado === false && noopAsignar.data.RequiereNuevoLogin === false, 'SCRUM506_HTTP_NOOP_INCORRECTO');
    await request('R10-expectativa-divergente', 'R10', 'POST', ruta + 'asignar', 409, asignacion.body, randomUUID());
    await request('R10-key-divergente', 'R10', 'POST', ruta + 'asignar', 409,
      { ...asignacion.body, motivo: 'Otra intencion' }, asignacion.key);
    const revocacion = await comprobar('R11', 'revocar', 'activo', 'inactivo');
    exigir(sqlFixture("SELECT CONCAT(pp.asignado_por,':',pp.asignado_en) FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil WHERE p.codigo='" + codigo + "'") === autoria,
      'SCRUM506_HTTP_AUTORIA_ALTERADA');
    const noopRevocar = await request('R11-noop', 'R11', 'POST', ruta + 'revocar', 200,
      { motivo: 'No-op revocar', estadoEsperado: 'inactivo' }, randomUUID());
    exigir(noopRevocar.data.CambioAplicado === false, 'SCRUM506_HTTP_NOOP_INCORRECTO');
    const reactivar = await request('R10-reactivar', 'R10', 'POST', ruta + 'asignar', 200,
      { motivo: 'Reactivar', estadoEsperado: 'inactivo' }, randomUUID());
    exigir(reactivar.data.CambioAplicado === true && reactivar.data.EstadoActual === 'activo', 'SCRUM506_HTTP_REACTIVACION_INCORRECTA');
    await request('R11-revocar-reactivado', 'R11', 'POST', ruta + 'revocar', 200,
      { motivo: 'Revocar reactivado', estadoEsperado: 'activo' }, randomUUID());
    const ausente = await request('R11-ausente', 'R11', 'POST',
      '/perfiles/' + fixture.absentProfileCode + '/permisos/' + permiso + '/revocar', 200,
      { motivo: 'No crear ausencia', estadoEsperado: 'ausente' }, randomUUID());
    exigir(ausente.data.CambioAplicado === false && ausente.data.EstadoActual === 'ausente', 'SCRUM506_HTTP_AUSENCIA_INCORRECTA');
    exigir(sqlFixture("SELECT COUNT(*) FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil WHERE p.codigo='" + fixture.absentProfileCode + "'") === '0', 'SCRUM506_HTTP_AUSENCIA_CREADA');
    await request('R10-body-actor', 'R10', 'POST', ruta + 'asignar', 400,
      { motivo: 'Inyeccion', estadoEsperado: 'inactivo', actorId: 142 }, randomUUID());
    await request('R10-query-alias', 'R10', 'POST', ruta + 'asignar?alias=otra', 400,
      { motivo: 'Inyeccion', estadoEsperado: 'inactivo' }, randomUUID());
    await request('R10-key-invalida', 'R10', 'POST', ruta + 'asignar', 400,
      { motivo: 'Clave invalida', estadoEsperado: 'inactivo' }, 'no-uuid');
    await request('R10-permiso-reservado', 'R10', 'POST', '/perfiles/' + codigo + '/permisos/ADM_RBAC_ASIGNAR/asignar', 403,
      { motivo: 'No delegar', estadoEsperado: 'ausente' }, randomUUID());
    const auditoria = await request('R16-eventos', 'R16', 'GET', '/auditoria?PerfilCodigo=' + codigo, 200);
    exigir(auditoria.meta.Total === 6 && auditoria.data.every(e => e.Origen === 'gestion' && e.Familia === 'perfil_permiso'),
      'SCRUM506_HTTP_AUDITORIA_INCORRECTA');
    exigir(sqlFixture("SELECT COUNT(*) FROM adm_rbac_gestion_evento WHERE perfil_codigo='" + codigo + "'") === '6', 'SCRUM506_HTTP_EVENTOS_DUPLICADOS');
    sqlFixture("UPDATE adm_perfil_permiso SET activo=0 WHERE id_perfil=1 AND id_permiso IN(8,9)");
    autoridadAlterada = true;
    await request('R10-jwt-anterior-replay', 'R10', 'POST', ruta + 'asignar', 403, asignacion.body, asignacion.key);
    await request('R11-jwt-anterior-replay', 'R11', 'POST', ruta + 'revocar', 403, revocacion.body, revocacion.key);
    exigir(sqlFixture("SELECT COUNT(*) FROM adm_rbac_gestion_evento WHERE perfil_codigo='" + codigo + "'") === '6', 'SCRUM506_HTTP_AUTORIDAD_REVOCADA_ESCRIBIO');
    exigir(report.apis.length === 2, 'SCRUM506_HTTP_COBERTURA_INCOMPLETA');
    report.outcome = 'passed';
  } catch (error) {
    report.failure = { step: currentStep, code: /^SCRUM506_HTTP_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM506_HTTP_VERIFICACION_FALLIDA' };
  } finally {
    if (autoridadAlterada) {
      try { sqlFixture("UPDATE adm_perfil_permiso SET activo=1 WHERE id_perfil=1 AND id_permiso IN(8,9)"); }
      catch { report.outcome = 'failed'; report.failure = { step: 'restaurar-fixture', code: 'SCRUM506_HTTP_RESTAURACION_FALLIDA' }; }
    }
    processHost.kill();
    await Promise.race([once(processHost, 'exit'), sleep(8000)]);
    report.hostStopped = processHost.exitCode !== null || processHost.signalCode !== null;
    if (!report.hostStopped) { processHost.kill('SIGKILL'); report.outcome = 'failed'; }
    report.profileCode = codigo;
    fs.writeFileSync(path.join(runtime, 'http-result-private.json'), JSON.stringify(report, null, 2));
    fs.rmSync(hostFile, { force: true });
  }
  console.log(JSON.stringify({ outcome: report.outcome, apis: report.apis.length, requests: report.steps.length, failure: report.failure, unexpected: report.unexpected, hostStopped: report.hostStopped }));
  return report;
}

if (require.main === module) {
  ejecutarRecorridoHttpRbac(...process.argv.slice(2)).then(report => { process.exitCode = report.outcome === 'passed' ? 0 : 1; })
    .catch(error => {
      console.error(JSON.stringify({
        code: /^SCRUM506_HTTP_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM506_HTTP_CONFIGURACION_LOGIN_O_EJECUCION_FALLIDA',
        type: error.name,
        networkCode: /^[A-Z_0-9]{1,40}$/.test(error.code || '') ? error.code : undefined,
        status: Number.isInteger(error.statusCode) ? error.statusCode : error.details?.response?.statusCode
      }));
      process.exitCode = 2;
    });
}
module.exports = { ejecutarRecorridoHttpRbac };
