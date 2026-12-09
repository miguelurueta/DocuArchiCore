const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { decodeJwtPayload } = require('../src/scenarioRunner');
const { validateScenario } = require('../src/scenarioSchema');
const { renderScenarioHtml } = require('../src/reporter');
const { BASE, CONSULTAR, AUDITAR, validarIdentidadGestionRbac, ejecutarMatrizConsultasRbac,
  planificarMatrizConsultasRbac, crearInformeMatrizConsultasRbac } = require('../src/scrum504RbacE2e');

function configuracionFixture() {
  const config = JSON.parse(fs.readFileSync(path.join(__dirname, '../examples/scrum504-rbac.config.example.json'), 'utf8'));
  for (const [alias, profile] of Object.entries(config.authProfiles)) profile.body = { User: alias, Password: 'fixture-private-password' };
  return config;
}
function jwtFixture(payload) { return `${Buffer.from('{"alg":"test"}').toString('base64url')}.${Buffer.from(JSON.stringify(payload)).toString('base64url')}.fixture`; }
function identidadFixture(config, alias) {
  const id = config.scrum504Rbac.identidad; const user = config.scrum504Rbac.identidadesEsperadas[alias];
  return { uid: String(user.usuarioId), usuarioid: String(user.usuarioId), emp: String(id.empresaId), mod: String(id.moduloId),
    modName: id.moduloNombre, defaulalias: id.alias, perm: user.permisosAdministrativos };
}
function transporteFixture(config, cambiar = () => {}) {
  const requests = [];
  const fixture = config.scrum504Rbac.fixture;
  const perfiles = fixture.perfilesActivosEsperados.map((Codigo, i) => ({ Id: i + 1, Codigo, Nombre: 'Perfil sintético', Activo: true }));
  const permiso = { Id: 1, Codigo: fixture.permisoConOrigenMultiple, Nombre: 'Permiso sintético', Modulo: 'ADMINISTRADOR', Activo: true };
  const respuesta = (status, data, page = 1, size = 1, total = Array.isArray(data) ? data.length : 1) => {
    const codes = { 400: 'RBAC_SOLICITUD_INVALIDA', 401: 'RBAC_NO_AUTENTICADO', 403: 'RBAC_OPERACION_NO_AUTORIZADA', 404: 'RBAC_RECURSO_NO_ENCONTRADO' };
    const codigo = codes[status];
    return { ok: true, statusCode: status, durationMs: 1, headers: {}, data: { success: status === 200, message: status === 200 ? 'OK' : codigo,
      data: status === 200 ? data : null, errors: status === 200 ? null : [{ Code: codigo, Message: codigo, UserMessage: 'Mensaje controlado' }],
      meta: { Status: status === 200 ? 'success' : 'error', RequestId: 'fixture-correlation', Page: page, PageSize: size, Total: total,
        Metadata: { Stage: 'autorizacion', Operation: 'consultar_rbac', TechnicalCode: 'NO_ADDITIONAL_CAUSE', TechnicalDetail: 'Detalle controlado.' } } } };
  };
  return { requests, async request(request) {
    requests.push(request);
    const url = new URL(request.url); let result;
    if (url.pathname === config.auth.loginUrl) {
      result = { ok: true, statusCode: 200, durationMs: 1, data: { data: { token: jwtFixture(identidadFixture(config, request.data.User)) } } };
    } else {
      let payload;
      try { payload = decodeJwtPayload(String(request.headers?.Authorization || '').replace('Bearer ', '')); } catch { payload = null; }
      if (!payload) result = respuesta(401, null);
      else if (url.pathname === '/api/Menu/inicioMenu') {
        const alias = Object.keys(config.scrum504Rbac.identidadesEsperadas).find(a => String(config.scrum504Rbac.identidadesEsperadas[a].usuarioId) === payload.uid);
        result = respuesta(200, [{ ValueNode: config.scrum504Rbac.identidadesEsperadas[alias].menuAdministradorVisible ? 'ADM-PR-00' : 'INICIO', VisibleNode: 1 }]);
      } else {
        const permission = url.pathname.endsWith('/auditoria') ? AUDITAR : CONSULTAR;
        const page = Number(url.searchParams.get('Page') || 1); const size = Number(url.searchParams.get('PageSize') || 25);
        if (!payload.perm.includes(permission)) result = respuesta(403, null);
        else if (page < 1 || size > 100 || page * size > 2147483647 || (url.searchParams.get('Buscar') || '').length > 120
          || (url.searchParams.get('Modulo') || '').length > 80 || url.searchParams.has('Origen')
          || /\/usuarios\/0\//.test(url.pathname) || (url.pathname === `${BASE}/perfiles/${fixture.perfilCodigo}` && url.searchParams.has('Buscar'))) result = respuesta(400, null);
        else if (url.pathname.includes(fixture.perfilInexistente) || url.pathname.includes(String(fixture.usuarioInexistente))) result = respuesta(404, null);
        else {
          let rows;
          if (url.pathname === BASE + '/perfiles') rows = perfiles;
          else if (url.pathname === BASE + '/permisos') rows = [permiso];
          else if (url.pathname === BASE + '/auditoria') rows = [];
          else if (/\/perfiles\/[^/]+\/permisos$/.test(url.pathname)) rows = [{ PerfilCodigo: url.pathname.split('/')[6], PerfilActivo: true, Permiso: permiso, RelacionActiva: true }];
          else if (/\/perfiles\/[^/]+\/usuarios$/.test(url.pathname)) rows = [{ UsuarioId: fixture.usuarioId, Login: 'private-person-login', PerfilCodigo: fixture.perfilCodigo, UsuarioActivo: true, PerfilActivo: true, RelacionActiva: true }];
          else if (/\/usuarios\/\d+\/perfiles$/.test(url.pathname)) rows = perfiles.map(Perfil => ({ UsuarioId: fixture.usuarioId, UsuarioActivo: true, Perfil, RelacionActiva: true }));
          else if (url.pathname.endsWith('/permisos-efectivos')) rows = [{ Codigo: permiso.Codigo, PerfilesOrigen: perfiles.map(p => p.Codigo) }];
          else if (/\/perfiles\/[^/]+$/.test(url.pathname)) {
            result = respuesta(200, perfiles.find(p => p.Codigo === url.pathname.split('/')[6]), page, size, 1);
          }
          if (rows) result = respuesta(200, rows.slice((page - 1) * size, page * size), page, size, rows.length);
          assert.ok(result, 'la prueba no debe inventar rutas adicionales');
        }
      }
    }
    cambiar(request, result, requests);
    return result;
  } };
}

test('los tres escenarios se validan y cada perfil declara las ocho rutas RBAC', () => {
  const plans = planificarMatrizConsultasRbac(); assert.equal(plans.length, 3);
  for (const plan of plans) {
    const source = JSON.parse(fs.readFileSync(path.join(__dirname, '../scenarios', `${plan.scenario}.scenario.json`), 'utf8'));
    validateScenario(source);
    assert.equal(source.steps.slice(0, 8).filter(s => s.path.startsWith(BASE)).length, 8);
    assert.equal(source.steps.filter(s => s.method !== 'GET').length, 1);
    assert.equal(source.steps.find(s => s.method === 'POST').operation.classification, 'read');
  }
  assert.equal(JSON.stringify(plans).includes('Authorization'), false);
});

test('la matriz reutiliza login/perfiles y verifica 401, menú, paginación y unión sin mutaciones de negocio', async () => {
  const config = configuracionFixture(); const client = transporteFixture(config);
  const result = await ejecutarMatrizConsultasRbac(config, { httpClient: client });
  assert.equal(result.outcome, 'passed', JSON.stringify(result.failures));
  assert.equal(result.perfiles.length, 3); assert.equal(result.checks.origenesCompletos, true);
  assert.equal(result.steps.filter(s => s.statusCode === 401).length, 16);
  assert.equal(client.requests.filter(r => r.method === 'POST' && new URL(r.url).pathname === config.auth.loginUrl).length, 3);
  assert.ok(client.requests.every(r => r.method === 'GET' || ['/api/Menu/inicioMenu', config.auth.loginUrl].includes(new URL(r.url).pathname)));
  const report = crearInformeMatrizConsultasRbac(config, result);
  const rendered = JSON.stringify(report) + renderScenarioHtml(report);
  assert.equal(rendered.includes('fixture-private-password'), false);
  assert.equal(rendered.includes('private-person-login'), false);
  assert.equal(rendered.includes('Bearer '), false);
  assert.equal(rendered.includes('eyJ'), false);
});

test('un permiso ADM adicional detiene la prueba después del login y antes del negocio', async () => {
  const config = configuracionFixture();
  const client = transporteFixture(config, (request, response) => {
    if (new URL(request.url).pathname === config.auth.loginUrl) {
      const payload = decodeJwtPayload(response.data.data.token); payload.perm.push('ADM_INESPERADO'); response.data.data.token = jwtFixture(payload);
    }
  });
  const result = await ejecutarMatrizConsultasRbac(config, { httpClient: client });
  assert.equal(result.failures[0].code, 'RBAC_E2E_PERMISOS_ADMINISTRATIVOS_INESPERADOS');
  assert.equal(client.requests.length, 1);
});

for (const [name, modify, code] of [
  ['claims de identidad duplicados', p => { p.uid = [p.uid, p.uid]; }, 'RBAC_E2E_CLAIM_UNICO_REQUERIDO'],
  ['uid contradictorio', p => { p.uid = '999'; }, 'RBAC_E2E_IDENTIDAD_O_AMBITO_INCOHERENTE'],
  ['módulo contradictorio', p => { p.modName = 'Otro'; }, 'RBAC_E2E_IDENTIDAD_O_AMBITO_INCOHERENTE'],
  ['token de recovery', p => { p.pur = 'RECOVERY'; }, 'RBAC_E2E_TOKEN_DE_GESTION_REQUERIDO'],
  ['permiso duplicado', p => { p.perm.push(p.perm[0]); }, 'RBAC_E2E_PERMISOS_DUPLICADOS'],
  ['perm no textual', p => { p.perm = [123]; }, 'RBAC_E2E_CLAIM_PERM_INVALIDO']
]) test(`la identidad rechaza ${name}`, () => {
  const config = configuracionFixture(); const payload = identidadFixture(config, 'rbacAdministrador'); modify(payload);
  assert.throws(() => validarIdentidadGestionRbac(payload, config.scrum504Rbac.identidad, config.scrum504Rbac.identidadesEsperadas.rbacAdministrador), { message: code });
});

test('alias de perfiles con la misma identidad esperada se rechazan antes del login', async () => {
  const config = configuracionFixture(); config.scrum504Rbac.identidadesEsperadas.rbacConsulta.usuarioId = 141;
  const client = transporteFixture(config); const result = await ejecutarMatrizConsultasRbac(config, { httpClient: client });
  assert.equal(result.failures[0].code, 'RBAC_E2E_IDENTIDADES_DEBEN_SER_DISTINTAS'); assert.equal(client.requests.length, 0);
});

test('una configuración pendiente de concesiones se detiene antes de enviar credenciales o negocio', async () => {
  const config = configuracionFixture(); config.scrum504Rbac.preparacionEstado = 'pendiente-provisionamiento';
  const client = transporteFixture(config); const result = await ejecutarMatrizConsultasRbac(config, { httpClient: client });
  assert.equal(result.failures[0].code, 'RBAC_E2E_FIXTURE_PENDIENTE_PROVISIONAMIENTO'); assert.equal(client.requests.length, 0);
});

for (const [name, change, expected] of [
  ['un cuerpo no objeto', (q, r) => { if (q.url.includes(BASE + '/perfiles?')) r.data = 'private server error'; }, 'RBAC_E2E_ENVELOPE_INVALIDO'],
  ['DTO de usuario ajeno', (q, r) => { if (q.url.includes('/144/perfiles') && r.data.data?.length) r.data.data[0].UsuarioId = 999; }, 'RBAC_E2E_PROYECCION_INVALIDA'],
  ['total cambiante entre páginas', (q, r) => { if (q.url.endsWith('/perfiles?Page=2&PageSize=1')) r.data.meta.Total = 3; }, 'RBAC_E2E_PAGINACION_INCONSISTENTE'],
  ['filas repetidas entre páginas', (q, r) => { if (q.url.endsWith('/perfiles?Page=2&PageSize=1')) r.data.data[0].Codigo = 'OPERADOR_E2E'; }, 'RBAC_E2E_DUPLICADOS_ENTRE_PAGINAS'],
  ['un origen efectivo omitido', (q, r) => { if (q.url.includes('/permisos-efectivos') && r.data.data?.length) r.data.data[0].PerfilesOrigen = ['OPERADOR_E2E']; }, 'RBAC_E2E_ORIGENES_EFECTIVOS_INCORRECTOS'],
  ['una clave privada expuesta', (q, r) => { if (q.url.includes(BASE + '/perfiles?')) r.data.data[0].Motivo = 'private reason'; }, 'RBAC_E2E_CAMPO_PRIVADO_EXPUESTO'],
  ['un 403 en lugar de 401', (q, r) => { if (!q.headers?.Authorization && q.method === 'GET') r.statusCode = 403; }, 'RBAC_E2E_ESTADO_HTTP_INESPERADO']
]) test(`la matriz detecta ${name}`, async () => {
  const config = configuracionFixture(); const client = transporteFixture(config, change);
  const result = await ejecutarMatrizConsultasRbac(config, { httpClient: client });
  assert.equal(result.outcome, 'failed'); assert.equal(result.failures[0].code, expected, JSON.stringify(result.failures));
  assert.equal(JSON.stringify(result).includes('private server error'), false);
  assert.equal(JSON.stringify(result).includes('private reason'), false);
});

test('un error crudo de login nunca se copia al reporte', async () => {
  const config = configuracionFixture();
  const result = await ejecutarMatrizConsultasRbac(config, { httpClient: { request() { throw new Error('password=private-secret; Server=private-db'); } } });
  assert.equal(result.failures[0].code, 'RBAC_E2E_FALLO_LOGIN_CONFIG_O_TRANSPORTE');
  assert.equal(JSON.stringify(result).includes('private-secret'), false);
});

test('integración local del runner con el cliente HTTP real y un servidor doble, sin acreditar E2E de backend', async t => {
  const http = require('node:http');
  const config = configuracionFixture(); const fake = transporteFixture(config);
  const server = http.createServer(async (req, res) => {
    try {
      let raw = ''; for await (const chunk of req) raw += chunk;
      const result = await fake.request({ method: req.method, url: config.baseUrl + req.url,
        headers: { Authorization: req.headers.authorization, 'X-Scrum504-Step': req.headers['x-scrum504-step'] },
        data: raw ? JSON.parse(raw) : undefined });
      res.writeHead(result.statusCode, { 'Content-Type': 'application/json' }); res.end(JSON.stringify(result.data));
    } catch { res.writeHead(500); res.end('{}'); }
  });
  await new Promise((resolve, reject) => { server.once('error', reject); server.listen(0, '127.0.0.1', resolve); });
  t.after(() => new Promise(resolve => { server.close(resolve); server.closeAllConnections(); }));
  config.baseUrl = `http://127.0.0.1:${server.address().port}`;
  const result = await ejecutarMatrizConsultasRbac(config);
  assert.equal(result.outcome, 'passed', JSON.stringify(result.failures));
  assert.equal(result.steps.filter(s => s.statusCode === 401).length, 16);
});
