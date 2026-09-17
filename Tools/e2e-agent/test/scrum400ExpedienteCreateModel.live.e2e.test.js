const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');
const repoRoot = path.resolve(__dirname, '..', '..', '..');

const required = (name, value) => { assert.ok(value, `Precondición E2E faltante: ${name}`); return value; };
const first = (value, names) => {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
};
const dataOf = (payload) => first(payload, ['data']);
const requestIdOf = (payload) => first(first(payload, ['meta']), ['requestId']);
function decodeClaims(token) { return JSON.parse(Buffer.from(String(token).split('.')[1].replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8')); }
function connectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}
function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
    input: sql, encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) }, stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}
const bool = (value) => Number(value) === 1;

function config(profile) {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return configForAuthProfile(cfg, profile);
}

async function get(client, cfg, token, route) {
  return client.request({ method: 'GET', url: joinUrl(cfg.baseUrl, route), headers: token
    ? { Accept: 'application/json', Authorization: `Bearer ${token}` } : { Accept: 'application/json' } });
}

function addScenario(evidence, name, response) {
  const data = dataOf(response.data);
  const contract = response.statusCode !== 200
    ? { message: first(response.data, ['message']) }
    : Array.isArray(data)
      ? { itemCount: data.length, itemKeys: data[0] ? Object.keys(data[0]).sort() : [] }
      : {
          keys: data && typeof data === 'object' ? Object.keys(data).sort() : [],
          collectionCounts: data && typeof data === 'object'
            ? Object.fromEntries(Object.entries(data).filter(([, value]) => Array.isArray(value)).map(([key, value]) => [key, value.length]))
            : {}
        };
  evidence.scenarios.push({ name, httpStatus: response.statusCode, durationMs: response.durationMs,
    requestId: requestIdOf(response.data), success: first(response.data, ['success']),
    contract });
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-400-expediente-create-model-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
  const rows = evidence.scenarios.map((x) => `<tr><td>${x.name}</td><td>${x.httpStatus}</td><td>${x.success ?? ''}</td><td>${x.durationMs ?? ''}</td></tr>`).join('');
  fs.writeFileSync(path.join(dir, 'report.html'), `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-400 E2E</title></head><body><h1>SCRUM-400: ${evidence.status}</h1><table><tr><th>Escenario</th><th>HTTP</th><th>Success</th><th>ms</th></tr>${rows}</table></body></html>`);
}

test('SCRUM-400 E2E real arma formulario y catálogos con seguridad y alcance', async () => {
  required('E2E_INSTRUMENTOS_MANAGER_USER', process.env.E2E_INSTRUMENTOS_MANAGER_USER);
  required('E2E_INSTRUMENTOS_MANAGER_PASSWORD', process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD);
  required('E2E_INSTRUMENTOS_ORGANIGRAMA_USER', process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER);
  required('E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD', process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD);
  const cfg = config('instrumentosManager');
  const client = createHttpClient(cfg);
  const evidence = { schemaVersion: 1, issueKey: 'SCRUM-400', executedAtUtc: new Date().toISOString(), status: 'failed', scenarios: [] };
  try {
    const auth = await login(cfg, client);
    required('JWT real', auth.token);
    const restrictedCfg = config('instrumentosOrganigrama');
    const restrictedClient = createHttpClient(restrictedCfg);
    const restrictedAuth = await login(restrictedCfg, restrictedClient);
    required('JWT real de usuario restringido', restrictedAuth.token);
    const alias = required('claim defaulalias', first(decodeClaims(auth.token), ['defaulalias']));
    const db = connectionString(alias);

    const routes = [
      ['/api/gestion-expedientes/create-model', 'create-model'],
      ['/api/gestion-expedientes/tipos-expediente', 'tipos-expediente'],
      ['/api/archivo/fondos', 'fondos'], ['/api/archivo/ciclos', 'ciclos'],
      ['/api/archivo/unidades-conservacion', 'unidades-conservacion'],
      ['/api/archivo/tipos-unidad-documental', 'tipos-unidad-documental'],
      ['/api/estructura-organica/organigramas', 'organigramas']
    ];
    const responses = {};
    for (const [route, name] of routes) {
      const response = await get(client, cfg, auth.token, route);
      assert.equal(response.statusCode, 200, `${name}: ${JSON.stringify(response.data)}`);
      assert.equal(first(response.data, ['success']), true, name);
      required(`${name}.meta.requestId`, requestIdOf(response.data));
      responses[name] = response;
      addScenario(evidence, name, response);
    }

    const model = dataOf(responses['create-model'].data);
    for (const property of ['capabilities', 'tiposExpediente', 'tiposUnidadDocumental', 'unidadesConservacion', 'fondos', 'ciclos', 'organigramas', 'areasIniciales', 'instrumentosIniciales', 'defaults'])
      assert.notEqual(first(model, [property]), undefined, `create-model.${property} requerido`);
    assert.equal(first(model, ['responsables']), undefined, 'create-model no precarga responsables');
    assert.equal(first(model, ['series']), undefined, 'create-model no precarga series');
    assert.equal(first(model, ['subseries']), undefined, 'create-model no precarga subseries');
    assert.equal(typeof first(first(model, ['capabilities']), ['puedeCrear']), 'boolean');
    assert.deepEqual(dataOf(responses['tipos-expediente'].data), queryRows(db,
      'SELECT ID_TIPO_EXPEDIENTE,NOMBRE_TIPO_EXPEDIENTE,REQUIERE_UNIDAD_CONSERVACION,ESTADO_TIPO FROM ra_tipo_expediente WHERE ESTADO_TIPO=1 ORDER BY NOMBRE_TIPO_EXPEDIENTE').map(([id, nombre, requiere, activo]) =>
      ({ idTipoExpediente: Number(id), nombre, requiereUnidadConservacion: bool(requiere), activo: bool(activo) })));
    assert.deepEqual(dataOf(responses['tipos-unidad-documental'].data), queryRows(db,
      'SELECT ID_TIPO_UNIDAD_DOCUMENTAL,NOMBRE_TIPO_UNIDAD_DOCUMENTAL FROM tipos_unidad_documental ORDER BY NOMBRE_TIPO_UNIDAD_DOCUMENTAL').map(([id, nombre]) =>
      ({ idTipoUnidadDocumental: Number(id), nombre })));
    assert.deepEqual(dataOf(responses['unidades-conservacion'].data), queryRows(db,
      'SELECT ID_TIPO_UNIDAD,NOMBRE_TIPO_UNIDAD,COALESCE(DESCRIPCION_UNIDAD,\'\'),ACTIVO_PARA_EXPEDIENTE FROM tipo_unidad_conservacion WHERE ACTIVO_PARA_EXPEDIENTE=1 ORDER BY NOMBRE_TIPO_UNIDAD').map(([id, nombre, descripcion, activo]) =>
      ({ idTipoUnidadConservacion: Number(id), nombre, descripcion: descripcion || null, activoParaExpediente: bool(activo) })));
    assert.deepEqual(dataOf(responses.fondos.data), queryRows(db,
      'SELECT Id_fondo_documental,Nombre_fondo_documental,estado_ciclo_archivo FROM ra_de_fondo_documental WHERE estado_ciclo_archivo=1 ORDER BY Nombre_fondo_documental').map(([id, nombre, activo]) =>
      ({ idFondo: Number(id), nombre, activo: bool(activo) })));
    assert.deepEqual(dataOf(responses.ciclos.data), queryRows(db,
      'SELECT Id_tipos_ciclo_archivo,Nombre_Tipo_ciclo_archivo FROM ra_de_tipos_ciclos_archivo WHERE estado_ciclo_archivo=1 ORDER BY Nombre_Tipo_ciclo_archivo').map(([id, nombre]) =>
      ({ idCiclo: Number(id), nombreCiclo: nombre, idInstrumento: 0, idTipoInstrumento: 0, tipoInstrumento: '' })));
    assert.deepEqual(dataOf(responses.organigramas.data), queryRows(db,
      'SELECT ID_ORGANIGRAMA,NOMBRE_ORGANIGRAMA,ESTADO_ORGANIGRAMA FROM registro_organigrama WHERE ESTADO_ORGANIGRAMA=1 ORDER BY ID_ORGANIGRAMA').map(([id, nombre, activo]) =>
      ({ idOrganigrama: Number(id), nombre, activo: bool(activo) })));
    assert.deepEqual(first(model, ['instrumentosIniciales']), queryRows(db,
      'SELECT id_instrumento,nombre_instrumento,id_tipo_instrumento,registro_organigrama_ID_ORGANIGRAMA,Estado_instrumento FROM ra_registro_instrumento_archivistico WHERE Estado_instrumento=1 ORDER BY id_tipo_instrumento,id_instrumento').map(([id, nombre, tipoId, orgId, activo]) =>
      ({ idInstrumento: Number(id), nombreInstrumento: nombre, idTipoInstrumento: Number(tipoId), tipoInstrumento: Number(tipoId) === 1 ? 'TRD' : Number(tipoId) === 2 ? 'TVD' : 'DESCONOCIDO', idOrganigrama: Number(orgId), activo: bool(activo), scopeEfectivo: 'GLOBAL' })));

    const orgs = dataOf(responses.organigramas.data);
    if (Array.isArray(orgs) && orgs.length > 0) {
      const id = Number(first(orgs[0], ['idOrganigrama']));
      const areas = await get(client, cfg, auth.token, `/api/estructura-organica/areas?organigramaId=${id}`);
      assert.equal(areas.statusCode, 200, JSON.stringify(areas.data));
      assert.ok(Array.isArray(dataOf(areas.data)));
      assert.ok(dataOf(areas.data).every((x) => Number(first(x, ['idOrganigrama'])) === id));
      assert.deepEqual(dataOf(areas.data), queryRows(db,
        `SELECT Codigo_Area,Registro_Organigrama_Id_Organigrama,Codigo_Arbitrario,Nombre_Area,Estado_Area FROM areas_depart_radicacion WHERE Registro_Organigrama_Id_Organigrama=${id} AND Estado_Area=1 AND Estado_Publico_Area=1 ORDER BY Nombre_Area`).map(([areaId, orgId, codigo, nombre, activo]) =>
        ({ idArea: Number(areaId), idOrganigrama: Number(orgId), codigo: codigo || null, nombre, activo: bool(activo) })));
      addScenario(evidence, 'areas-alcance', areas);
    }

    const invalidArea = await get(client, cfg, auth.token, '/api/estructura-organica/areas?organigramaId=0');
    assert.equal(invalidArea.statusCode, 400, JSON.stringify(invalidArea.data));
    addScenario(evidence, 'areas-id-invalido', invalidArea);
    const shortSearch = await get(client, cfg, auth.token, '/api/usuarios/responsables/search?texto=ab&limit=999');
    assert.equal(shortSearch.statusCode, 400, JSON.stringify(shortSearch.data));
    addScenario(evidence, 'responsables-texto-minimo', shortSearch);
    const search = await get(client, cfg, auth.token, '/api/usuarios/responsables/search?texto=mar&limit=999');
    assert.equal(search.statusCode, 200, JSON.stringify(search.data));
    assert.ok(dataOf(search.data).length <= 20, 'límite servidor máximo 20');
    assert.deepEqual(dataOf(search.data), queryRows(db,
      `SELECT r.id_Remit_Dest_Int,r.Nombre_Remitente,COALESCE(r.IDENTIFICACION,''),COALESCE(r.Cargo_Remite,''),COALESCE(a.Nombre_Area,'') FROM remit_dest_interno r LEFT JOIN areas_depart_radicacion a ON a.Codigo_Area=r.Areas_Dep_Radicacion_id_Areas_Dep WHERE r.Estado_Usuario=1 AND (r.Nombre_Remitente LIKE '%mar%' OR r.IDENTIFICACION LIKE '%mar%' OR r.Login_Usuario LIKE '%mar%') ORDER BY r.Nombre_Remitente LIMIT 20`).map(([id, nombre, identificacion, cargo, area]) =>
      ({ idResponsable: Number(id), nombreCompleto: nombre, identificacion: identificacion || null, cargo: cargo || null, area: area || null })));
    addScenario(evidence, 'responsables-limite', search);
    const unauthenticated = await get(client, cfg, null, '/api/gestion-expedientes/create-model');
    assert.ok([401, 403].includes(unauthenticated.statusCode), `sin JWT obtuvo ${unauthenticated.statusCode}`);
    addScenario(evidence, 'sin-autenticacion', unauthenticated);
    const forbidden = await get(restrictedClient, restrictedCfg, restrictedAuth.token, '/api/gestion-expedientes/create-model');
    assert.equal(forbidden.statusCode, 403, `usuario sin gd.exp.registrar: ${JSON.stringify(forbidden.data)}`);
    assert.equal(first(forbidden.data, ['message']), 'EXPEDIENTE_CREATE_FORBIDDEN');
    addScenario(evidence, 'sin-permiso-crear', forbidden);

    evidence.status = 'passed';
    writeEvidence(evidence);
  } catch (error) {
    evidence.error = { name: error?.name, message: error?.message };
    writeEvidence(evidence);
    throw error;
  }
});
