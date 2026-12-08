// Aserciones del contrato SCRUM-504; reutiliza el agente existente y no provisiona datos.
const { login } = require('./auth');
const { configForAuthProfile } = require('./config');
const { createHttpClient } = require('./httpClient');
const { loadScenario } = require('./scenarioSchema');
const { runScenarioWithToken, decodeJwtPayload, extractPermissions, buildScenarioDryRun } = require('./scenarioRunner');
const { buildScenarioReport } = require('./reporter');
const { joinUrl } = require('./utils');

const BASE = '/api/administracion/seguridad/rbac';
const CONSULTAR = 'ADM_RBAC_CONSULTAR';
const AUDITAR = 'ADM_RBAC_AUDITORIA_CONSULTAR';
const ESCENARIOS = ['scrum-504-rbac-administrador', 'scrum-504-rbac-consulta', 'scrum-504-rbac-sin-capacidades'];
const CODIGO = /^[A-Z][A-Z0-9_]{0,79}$/;
const ERRORES = { 400: 'RBAC_SOLICITUD_INVALIDA', 401: 'RBAC_NO_AUTENTICADO',
  403: 'RBAC_OPERACION_NO_AUTORIZADA', 404: 'RBAC_RECURSO_NO_ENCONTRADO' };

class FalloVerificacionRbac extends Error {
  constructor(codigo) { super(codigo); this.name = 'FalloVerificacionRbac'; this.codigo = codigo; }
}
function exigirRbac(condicion, codigo) { if (!condicion) throw new FalloVerificacionRbac(codigo); }
function esObjetoRbac(valor) { return valor !== null && typeof valor === 'object' && !Array.isArray(valor); }
function esIdRbac(valor) { return Number.isSafeInteger(valor) && valor > 0 && valor <= 4294967295; }
function conjuntosIgualesRbac(a, b) {
  const izquierda = [...a].sort(); const derecha = [...b].sort();
  return izquierda.length === derecha.length && izquierda.every((v, i) => v === derecha[i]);
}

function validarConfiguracionFixtureRbac(config, escenarios) {
  const ajuste = config.scrum504Rbac;
  exigirRbac(esObjetoRbac(ajuste) && esObjetoRbac(ajuste.identidad) && esObjetoRbac(ajuste.fixture), 'RBAC_E2E_CONFIGURACION_REQUERIDA');
  exigirRbac(ajuste.preparacionEstado == null || ajuste.preparacionEstado === 'lista', 'RBAC_E2E_FIXTURE_PENDIENTE_PROVISIONAMIENTO');
  const url = new URL(config.baseUrl);
  exigirRbac(['http:', 'https:'].includes(url.protocol) && !url.username && !url.password && !url.search && !url.hash, 'RBAC_E2E_URL_INVALIDA');
  const identidad = ajuste.identidad;
  exigirRbac(esIdRbac(identidad.empresaId) && esIdRbac(identidad.moduloId)
    && typeof identidad.moduloNombre === 'string' && identidad.moduloNombre.trim()
    && typeof identidad.alias === 'string' && identidad.alias.trim(), 'RBAC_E2E_CONTEXTO_REQUERIDO');
  const fixture = ajuste.fixture;
  exigirRbac(CODIGO.test(fixture.perfilCodigo) && CODIGO.test(fixture.perfilInexistente)
    && fixture.perfilCodigo !== fixture.perfilInexistente && esIdRbac(fixture.usuarioId) && esIdRbac(fixture.usuarioInexistente)
    && fixture.usuarioId !== fixture.usuarioInexistente, 'RBAC_E2E_RECURSOS_FIXTURE_INVALIDOS');
  exigirRbac(Array.isArray(fixture.perfilesActivosEsperados) && fixture.perfilesActivosEsperados.length >= 2
    && fixture.perfilesActivosEsperados.every(c => typeof c === 'string' && CODIGO.test(c))
    && new Set(fixture.perfilesActivosEsperados).size === fixture.perfilesActivosEsperados.length
    && /^ADM_[A-Z0-9_]+$/.test(fixture.permisoConOrigenMultiple), 'RBAC_E2E_FIXTURE_MULTIPERFIL_REQUERIDO');
  exigirRbac(ajuste.maxPaginas == null || (Number.isInteger(ajuste.maxPaginas) && ajuste.maxPaginas >= 2 && ajuste.maxPaginas <= 100), 'RBAC_E2E_LIMITE_PAGINAS_INVALIDO');
  const usuarios = [];
  for (const { scenario } of escenarios) {
    configForAuthProfile(config, scenario.authProfile);
    const esperado = ajuste.identidadesEsperadas?.[scenario.authProfile];
    exigirRbac(esObjetoRbac(esperado) && esIdRbac(esperado.usuarioId)
      && typeof esperado.menuAdministradorVisible === 'boolean' && Array.isArray(esperado.permisosAdministrativos)
      && esperado.permisosAdministrativos.every(p => typeof p === 'string' && /^ADM_[A-Z0-9_]+$/.test(p))
      && new Set(esperado.permisosAdministrativos).size === esperado.permisosAdministrativos.length, 'RBAC_E2E_IDENTIDAD_ESPERADA_REQUERIDA');
    const requeridos = scenario.claims.required.filter(p => p.startsWith('ADM_'));
    exigirRbac(requeridos.every(p => esperado.permisosAdministrativos.includes(p))
      && scenario.claims.forbidden.every(p => !esperado.permisosAdministrativos.includes(p)), 'RBAC_E2E_PERFIL_CONFIGURADO_INCOMPATIBLE');
    usuarios.push(esperado.usuarioId);
  }
  exigirRbac(new Set(usuarios).size === usuarios.length, 'RBAC_E2E_IDENTIDADES_DEBEN_SER_DISTINTAS');
}

function validarIdentidadGestionRbac(payload, contexto, esperado) {
  exigirRbac(esObjetoRbac(payload) && !Object.hasOwn(payload, 'pur'), 'RBAC_E2E_TOKEN_DE_GESTION_REQUERIDO');
  for (const claim of ['uid', 'usuarioid', 'emp', 'mod', 'modName', 'defaulalias'])
    exigirRbac(typeof payload[claim] === 'string' && payload[claim].length > 0, 'RBAC_E2E_CLAIM_UNICO_REQUERIDO');
  exigirRbac(payload.uid === String(esperado.usuarioId) && payload.usuarioid === payload.uid
    && payload.emp === String(contexto.empresaId) && payload.mod === String(contexto.moduloId)
    && payload.modName === contexto.moduloNombre && payload.defaulalias.toLowerCase() === contexto.alias.toLowerCase(), 'RBAC_E2E_IDENTIDAD_O_AMBITO_INCOHERENTE');
  exigirRbac(payload.perm == null || typeof payload.perm === 'string'
    || (Array.isArray(payload.perm) && payload.perm.every(p => typeof p === 'string')), 'RBAC_E2E_CLAIM_PERM_INVALIDO');
  const permisos = extractPermissions(payload);
  exigirRbac(permisos.every(p => typeof p === 'string') && new Set(permisos).size === permisos.length, 'RBAC_E2E_PERMISOS_DUPLICADOS');
  const administrativos = permisos.filter(p => p.startsWith('ADM_'));
  exigirRbac(conjuntosIgualesRbac(administrativos, esperado.permisosAdministrativos), 'RBAC_E2E_PERMISOS_ADMINISTRATIVOS_INESPERADOS');
  return { identidadCoincide: true, contextoCoincide: true, permisosAdministrativosExactos: true, permisosSinDuplicados: true };
}

function exigirSinCamposPrivadosRbac(valor) {
  if (!valor || typeof valor !== 'object') return;
  for (const [key, child] of Object.entries(valor)) {
    exigirRbac(!/^(motivo|clave_?idempotencia|huella(_?solicitud)?|resultado_?json|password|token|jwt|connectionstrings?)$/i.test(key), 'RBAC_E2E_CAMPO_PRIVADO_EXPUESTO');
    exigirSinCamposPrivadosRbac(child);
  }
}

function validarEnvelopeRbac(response, estadoEsperado) {
  exigirRbac(response.ok === true && response.statusCode === estadoEsperado, 'RBAC_E2E_ESTADO_HTTP_INESPERADO');
  const body = response.data;
  exigirRbac(esObjetoRbac(body) && typeof body.success === 'boolean' && typeof body.message === 'string'
    && Object.hasOwn(body, 'data') && esObjetoRbac(body.meta), 'RBAC_E2E_ENVELOPE_INVALIDO');
  exigirRbac(typeof body.meta.RequestId === 'string' && /^[A-Za-z0-9_:.\-]{1,64}$/.test(body.meta.RequestId), 'RBAC_E2E_CORRELACION_REQUERIDA');
  exigirSinCamposPrivadosRbac(body);
  if (estadoEsperado === 200) {
    exigirRbac(body.success === true && body.message === 'OK' && body.meta.Status === 'success'
      && Number.isSafeInteger(body.meta.Total) && body.meta.Total >= 0
      && Number.isInteger(body.meta.Page) && body.meta.Page >= 1
      && Number.isInteger(body.meta.PageSize) && body.meta.PageSize >= 1 && body.meta.PageSize <= 100
      && (body.errors == null || (Array.isArray(body.errors) && body.errors.length === 0)), 'RBAC_E2E_EXITO_INVALIDO');
  } else {
    exigirRbac(body.success === false && body.data === null && body.meta.Status === 'error'
      && body.message === ERRORES[estadoEsperado] && Array.isArray(body.errors) && body.errors.length > 0, 'RBAC_E2E_ERROR_INVALIDO');
    exigirRbac(body.errors.every(e => esObjetoRbac(e) && e.Code === ERRORES[estadoEsperado]
      && typeof e.UserMessage === 'string' && e.UserMessage.length > 0), 'RBAC_E2E_CODIGO_ERROR_INVALIDO');
    const meta = body.meta.Metadata;
    exigirRbac(esObjetoRbac(meta) && ['Stage', 'Operation', 'TechnicalCode'].every(k => typeof meta[k] === 'string'
      && /^[A-Za-z0-9_\-]{1,80}$/.test(meta[k])) && typeof meta.TechnicalDetail === 'string' && meta.TechnicalDetail.length > 0, 'RBAC_E2E_DIAGNOSTICO_CONTROLADO_REQUERIDO');
  }
  return body;
}

function tipoRutaConsultaRbac(pathname) {
  const ruta = pathname.slice(BASE.length);
  if (ruta === '/perfiles') return 'perfiles';
  if (ruta === '/permisos') return 'permisos';
  if (ruta === '/auditoria') return 'auditoria';
  if (/^\/perfiles\/[^/]+\/permisos$/.test(ruta)) return 'perfilPermisos';
  if (/^\/perfiles\/[^/]+\/usuarios$/.test(ruta)) return 'perfilUsuarios';
  if (/^\/usuarios\/\d+\/perfiles$/.test(ruta)) return 'usuarioPerfiles';
  if (/^\/usuarios\/\d+\/permisos-efectivos$/.test(ruta)) return 'efectivos';
  if (/^\/perfiles\/[^/]+$/.test(ruta)) return 'perfil';
  throw new FalloVerificacionRbac('RBAC_E2E_RUTA_NO_PREVISTA');
}

function validarProyeccionConsultaRbac(tipo, body, pathname) {
  const perfilValido = p => esObjetoRbac(p) && esIdRbac(p.Id) && typeof p.Codigo === 'string' && CODIGO.test(p.Codigo)
    && typeof p.Nombre === 'string' && typeof p.Activo === 'boolean';
  const permisoValido = p => esObjetoRbac(p) && esIdRbac(p.Id) && typeof p.Codigo === 'string'
    && typeof p.Nombre === 'string' && typeof p.Modulo === 'string' && typeof p.Activo === 'boolean';
  const tipoValido = fila => {
    if (tipo === 'perfiles' || tipo === 'perfil') return perfilValido(fila);
    if (tipo === 'permisos') return permisoValido(fila);
    if (!esObjetoRbac(fila)) return false;
    if (tipo === 'perfilPermisos') return permisoValido(fila.Permiso) && typeof fila.RelacionActiva === 'boolean'
      && typeof fila.PerfilActivo === 'boolean' && fila.PerfilCodigo === decodeURIComponent(pathname.split('/')[6]);
    if (tipo === 'perfilUsuarios') return esIdRbac(fila.UsuarioId) && typeof fila.Login === 'string'
      && typeof fila.UsuarioActivo === 'boolean' && typeof fila.PerfilActivo === 'boolean' && typeof fila.RelacionActiva === 'boolean'
      && fila.PerfilCodigo === decodeURIComponent(pathname.split('/')[6]);
    if (tipo === 'usuarioPerfiles') return perfilValido(fila.Perfil) && fila.UsuarioId === Number(pathname.split('/')[6])
      && typeof fila.UsuarioActivo === 'boolean' && typeof fila.RelacionActiva === 'boolean';
    if (tipo === 'efectivos') return typeof fila.Codigo === 'string' && /^ADM_[A-Z0-9_]+$/.test(fila.Codigo)
      && Array.isArray(fila.PerfilesOrigen) && fila.PerfilesOrigen.length > 0
      && fila.PerfilesOrigen.every(p => typeof p === 'string' && CODIGO.test(p))
      && new Set(fila.PerfilesOrigen).size === fila.PerfilesOrigen.length;
    if (tipo === 'auditoria') return ['gestion', 'historico'].includes(fila.Origen) && Number.isSafeInteger(fila.Id) && fila.Id > 0
      && ['perfil', 'usuario_perfil', 'perfil_permiso'].includes(fila.Familia) && esIdRbac(fila.ActorId)
      && typeof fila.CambioAplicado === 'boolean' && typeof fila.FechaUtc === 'string';
    return false;
  };
  if (tipo === 'perfil') {
    exigirRbac(tipoValido(body.data) && body.data.Codigo === decodeURIComponent(pathname.split('/')[6]) && body.meta.Total === 1, 'RBAC_E2E_DETALLE_PERFIL_INVALIDO');
  } else {
    exigirRbac(Array.isArray(body.data) && body.data.length <= body.meta.PageSize && body.data.length <= body.meta.Total
      && body.data.every(tipoValido), 'RBAC_E2E_PROYECCION_INVALIDA');
  }
}

function cargarEscenariosConsultasRbac() { return ESCENARIOS.map(id => loadScenario(id)); }
function planificarMatrizConsultasRbac() { return cargarEscenariosConsultasRbac().map(({ scenario }) => buildScenarioDryRun(scenario)); }

async function consultarPaginasFixtureRbac(client, config, token, ruta, tipo, evidence) {
  const filas = []; let total;
  for (let page = 1; page <= (config.scrum504Rbac.maxPaginas || 30); page++) {
    evidence.currentStep = `fixture-${tipo}-pagina-${page}`;
    const response = await client.request({ method: 'GET', url: joinUrl(config.baseUrl, `${ruta}?Page=${page}&PageSize=1`), headers: { Authorization: `Bearer ${token}` } });
    evidence.lastHttp = { actual: response.statusCode, expected: 200 };
    const body = validarEnvelopeRbac(response, 200);
    validarProyeccionConsultaRbac(tipo, body, ruta);
    exigirRbac(body.meta.Page === page && body.meta.PageSize === 1 && (total == null || total === body.meta.Total), 'RBAC_E2E_PAGINACION_INCONSISTENTE');
    total = body.meta.Total;
    filas.push(...body.data);
    evidence.steps.push({ id: `fixture-${tipo}-pagina-${page}`, method: 'GET', path: `${BASE}/[fixture]/${tipo}`, statusCode: 200,
      durationMs: response.durationMs, passed: true, responseContract: { requestId: body.meta.RequestId }, total, filasRecibidas: body.data.length });
    if (filas.length === total) {
      const claves = filas.map(f => tipo === 'usuarioPerfiles' ? f.Perfil.Codigo : tipo === 'perfilPermisos' ? f.Permiso.Codigo : f.Codigo);
      exigirRbac(new Set(claves).size === claves.length, 'RBAC_E2E_DUPLICADOS_ENTRE_PAGINAS');
      const paginaVacia = Math.max(2, total + 1);
      evidence.currentStep = `fixture-${tipo}-pagina-vacia`;
      const siguiente = await client.request({ method: 'GET', url: joinUrl(config.baseUrl, `${ruta}?Page=${paginaVacia}&PageSize=1`), headers: { Authorization: `Bearer ${token}` } });
      evidence.lastHttp = { actual: siguiente.statusCode, expected: 200 };
      const vacio = validarEnvelopeRbac(siguiente, 200);
      validarProyeccionConsultaRbac(tipo, vacio, ruta);
      exigirRbac(vacio.meta.Total === total && vacio.meta.Page === paginaVacia && vacio.meta.PageSize === 1 && vacio.data.length === 0, 'RBAC_E2E_PAGINA_VACIA_O_TOTAL_INVALIDOS');
      evidence.steps.push({ id: `fixture-${tipo}-pagina-vacia`, method: 'GET', path: `${BASE}/[fixture]/${tipo}`, statusCode: 200,
        durationMs: siguiente.durationMs, passed: true, total, filasRecibidas: 0, responseContract: { requestId: vacio.meta.RequestId } });
      return filas;
    }
    exigirRbac(body.data.length > 0 && filas.length < total, 'RBAC_E2E_TOTAL_NO_CORRESPONDE_A_FILAS');
  }
  throw new FalloVerificacionRbac('RBAC_E2E_FIXTURE_SUPERA_LIMITE_PAGINAS');
}

async function verificarUnionPermisosFixtureRbac(client, config, token, evidence) {
  const fixture = config.scrum504Rbac.fixture;
  const catalogo = await consultarPaginasFixtureRbac(client, config, token, `${BASE}/perfiles`, 'perfiles', evidence);
  exigirRbac(catalogo.length >= 2, 'RBAC_E2E_FIXTURE_NO_PRUEBA_SEGUNDA_PAGINA');
  const relaciones = await consultarPaginasFixtureRbac(client, config, token, `${BASE}/usuarios/${fixture.usuarioId}/perfiles`, 'usuarioPerfiles', evidence);
  const activos = relaciones.filter(f => f.UsuarioActivo && f.Perfil.Activo && f.RelacionActiva).map(f => f.Perfil.Codigo);
  exigirRbac(conjuntosIgualesRbac(activos, fixture.perfilesActivosEsperados), 'RBAC_E2E_PERFILES_FIXTURE_INESPERADOS');
  const union = new Map();
  for (const perfil of activos) {
    const permisos = await consultarPaginasFixtureRbac(client, config, token, `${BASE}/perfiles/${perfil}/permisos`, 'perfilPermisos', evidence);
    for (const fila of permisos.filter(f => f.PerfilActivo && f.RelacionActiva && f.Permiso.Activo && f.Permiso.Codigo.startsWith('ADM_'))) {
      if (!union.has(fila.Permiso.Codigo)) union.set(fila.Permiso.Codigo, new Set());
      union.get(fila.Permiso.Codigo).add(perfil);
    }
  }
  const efectivos = await consultarPaginasFixtureRbac(client, config, token, `${BASE}/usuarios/${fixture.usuarioId}/permisos-efectivos`, 'efectivos', evidence);
  exigirRbac(conjuntosIgualesRbac([...union.keys()], efectivos.map(f => f.Codigo)), 'RBAC_E2E_UNION_EFECTIVA_INCORRECTA');
  for (const efectivo of efectivos)
    exigirRbac(conjuntosIgualesRbac([...union.get(efectivo.Codigo)], efectivo.PerfilesOrigen), 'RBAC_E2E_ORIGENES_EFECTIVOS_INCORRECTOS');
  exigirRbac((union.get(fixture.permisoConOrigenMultiple)?.size || 0) >= 2, 'RBAC_E2E_FIXTURE_SIN_PERMISO_DE_ORIGEN_MULTIPLE');
  evidence.checks = { segundaPaginaVerificada: true, perfilesActivosVerificados: activos.length,
    permisosEfectivosVerificados: efectivos.length, unionExacta: true, origenesCompletos: true };
}

function rutasOchoConsultasRbac(fixture) {
  return ['/perfiles', `/perfiles/${fixture.perfilCodigo}`, '/permisos', `/perfiles/${fixture.perfilCodigo}/permisos`,
    `/perfiles/${fixture.perfilCodigo}/usuarios`, `/usuarios/${fixture.usuarioId}/perfiles`,
    `/usuarios/${fixture.usuarioId}/permisos-efectivos`, '/auditoria'].map(r => BASE + r);
}

async function verificarAutenticacionHttpRbac(client, config, evidence) {
  for (const modo of ['sin-token', 'token-invalido']) {
    for (const ruta of rutasOchoConsultasRbac(config.scrum504Rbac.fixture)) {
      evidence.currentStep = `${modo}-${tipoRutaConsultaRbac(ruta)}`;
      const response = await client.request({ method: 'GET', url: joinUrl(config.baseUrl, ruta),
        headers: modo === 'sin-token' ? {} : { Authorization: 'Bearer scrum504-token-invalido' } });
      evidence.lastHttp = { actual: response.statusCode, expected: 401 };
      const body = validarEnvelopeRbac(response, 401);
      evidence.steps.push({ id: `${modo}-${tipoRutaConsultaRbac(ruta)}`, method: 'GET', path: `${BASE}/[autenticacion]`,
        statusCode: 401, durationMs: response.durationMs, passed: true, responseContract: { requestId: body.meta.RequestId } });
    }
  }
}

async function ejecutarMatrizConsultasRbac(config, opciones = {}) {
  const escenarios = cargarEscenariosConsultasRbac();
  const evidence = { issueKey: 'SCRUM-504', outcome: 'failed', mode: 'live_login_http', claims: {}, steps: [], failures: [], perfiles: [],
    pending: ['Revocación con JWT previo mediante fixture de transición controlado; no se mutan asignaciones desde este runner.'] };
  const client = opciones.httpClient || createHttpClient(config);
  try {
    validarConfiguracionFixtureRbac(config, escenarios);
    const ajuste = config.scrum504Rbac;
    const context = { perfilCodigo: ajuste.fixture.perfilCodigo, usuarioId: ajuste.fixture.usuarioId,
      perfilInexistente: ajuste.fixture.perfilInexistente, usuarioInexistente: ajuste.fixture.usuarioInexistente };
    for (const [index, { scenario }] of escenarios.entries()) {
      evidence.currentStep = `login-${scenario.authProfile}`;
      delete evidence.lastHttp;
      const profileConfig = configForAuthProfile(config, scenario.authProfile);
      const resultadoLogin = await login(profileConfig, client);
      const esperado = ajuste.identidadesEsperadas[scenario.authProfile];
      const checks = validarIdentidadGestionRbac(decodeJwtPayload(resultadoLogin.token), ajuste.identidad, esperado);
      evidence.perfiles.push({ perfil: scenario.authProfile, loginStatus: resultadoLogin.statusCode, checks });
      evidence.claims[scenario.authProfile] = checks;
      const captura = { async request(request) {
        const step = scenario.steps.find(s => s.id === request.headers['X-Scrum504-Step']);
        exigirRbac(step, 'RBAC_E2E_PASO_NO_IDENTIFICADO');
        evidence.currentStep = `${scenario.authProfile}-${step.id}`;
        const response = await client.request(request);
        evidence.lastHttp = { actual: response.statusCode, expected: step.expect.statuses[0] };
        const url = new URL(request.url);
        if (url.pathname === '/api/Menu/inicioMenu') {
          exigirRbac(response.ok && response.statusCode === 200 && response.data?.success === true, 'RBAC_E2E_MENU_NO_DISPONIBLE');
          exigirRbac(Array.isArray(response.data.data), 'RBAC_E2E_MENU_NO_ES_LISTA');
          const visible = response.data.data.some(n => esObjetoRbac(n) && n.ValueNode === 'ADM-PR-00' && n.VisibleNode === 1);
          exigirRbac(visible === esperado.menuAdministradorVisible, 'RBAC_E2E_VISIBILIDAD_MENU_INESPERADA');
        } else {
          const body = validarEnvelopeRbac(response, step.expect.statuses[0]);
          if (response.statusCode === 200) validarProyeccionConsultaRbac(tipoRutaConsultaRbac(url.pathname), body, url.pathname);
        }
        return response;
      } };
      const resultado = await runScenarioWithToken({ scenario, config: { ...profileConfig, defaults: { ...profileConfig.defaults, ...context },
        contractValidation: { enabled: true, appResponseShape: true, requireMeta: true, requireErrors: true } }, httpClient: captura,
        token: resultadoLogin.token, loginResult: resultadoLogin, options: {} });
      // Conservar solo verificaciones, códigos y correlaciones; nunca muestras de fichas/menús ni IDs resueltos.
      for (const step of resultado.steps) { delete step.responseDataSample; delete step.resolvedPath; step.id = `${scenario.authProfile}-${step.id}`; }
      evidence.steps.push(...resultado.steps);
      exigirRbac(resultado.outcome === 'passed', 'RBAC_E2E_ESCENARIO_NO_COMPLETADO');
      if (index === 0) {
        await verificarUnionPermisosFixtureRbac(client, config, resultadoLogin.token, evidence);
        evidence.claims.fixture = evidence.checks;
      }
    }
    await verificarAutenticacionHttpRbac(client, config, evidence);
    evidence.outcome = 'passed';
    delete evidence.currentStep;
    delete evidence.lastHttp;
  } catch (error) {
    const estadoLogin = error?.details?.response?.statusCode;
    if (Number.isInteger(estadoLogin)) evidence.lastHttp = { actual: estadoLogin, expected: 200 };
    evidence.failures.push({ code: error instanceof FalloVerificacionRbac ? error.codigo : 'RBAC_E2E_FALLO_LOGIN_CONFIG_O_TRANSPORTE',
      step: evidence.currentStep || 'precondicion-o-fixture', ...(evidence.lastHttp ? { http: evidence.lastHttp } : {}) });
  }
  return evidence;
}

function crearInformeMatrizConsultasRbac(config, evidence) {
  return buildScenarioReport({ config: { environment: config.environment, baseUrl: new URL(config.baseUrl).origin },
    scenario: { id: 'scrum-504-rbac-matriz', ticket: 'SCRUM-504', tags: ['rbac', 'consultas', 'login-real'] }, evidence,
    scenarioPath: 'Tools/e2e-agent/test/scrum504RbacConsultas.live.e2e.test.js' });
}

module.exports = { BASE, CONSULTAR, AUDITAR, FalloVerificacionRbac, validarIdentidadGestionRbac, validarEnvelopeRbac,
  validarProyeccionConsultaRbac, validarConfiguracionFixtureRbac, planificarMatrizConsultasRbac, ejecutarMatrizConsultasRbac, crearInformeMatrizConsultasRbac };
