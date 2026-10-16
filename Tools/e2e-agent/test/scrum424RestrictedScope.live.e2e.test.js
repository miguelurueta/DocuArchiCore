const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const coreRoot = path.resolve(__dirname, '..', '..', '..');
const required = (name, value) => { assert.ok(value, `Precondición faltante: ${name}`); return value; };
const first = (value, names) => {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
};
const dataOf = (payload) => first(payload, ['data']);
const requestIdOf = (payload) => first(first(payload, ['meta']), ['requestId']);

function decodeClaims(token) {
  return JSON.parse(Buffer.from(String(token).split('.')[1].replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  const apiRoot = required('SCRUM424_API_ROOT', process.env.SCRUM424_API_ROOT);
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(coreRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).replace(/\r?\n$/, '');
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function execute(connection, sql) {
  return execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(coreRoot, 'Tools/e2e-agent/src/mysqlExecute.ps1')], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  });
}

const keysOf = (value) => value && typeof value === 'object' && !Array.isArray(value) ? Object.keys(value).sort() : [];

function config(profile) {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(coreRoot, 'Tools/e2e-agent/config.local.json'));
  cfg.baseUrl = required('E2E_BASE_URL', process.env.E2E_BASE_URL);
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 120000) };
  return configForAuthProfile(cfg, profile);
}

async function request(client, cfg, token, method, route, body) {
  return client.request({
    method,
    url: joinUrl(cfg.baseUrl, route),
    headers: { Accept: 'application/json', ...(body ? { 'Content-Type': 'application/json' } : {}), Authorization: `Bearer ${token}` },
    data: body
  });
}

function assertEnvelope(response, status, name) {
  assert.equal(response.statusCode, status, `${name}: HTTP ${response.statusCode} ${JSON.stringify(response.data)}`);
  required(`${name}.meta.requestId`, requestIdOf(response.data));
}

function writeEvidence(evidence) {
  const dir = path.resolve(coreRoot, 'Tools/e2e-agent/reports/scrum-424-restricted-scope-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
}

test('SCRUM-424 E2E real valida áreas restringidas y 403 sin persistencia', async () => {
  required('E2E_INSTRUMENTOS_MANAGER_USER', process.env.E2E_INSTRUMENTOS_MANAGER_USER);
  required('E2E_INSTRUMENTOS_MANAGER_PASSWORD', process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD);
  required('E2E_INSTRUMENTOS_ORGANIGRAMA_USER', process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER);
  required('E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD', process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD);

  const managerCfg = config('instrumentosManager');
  const restrictedCfg = config('instrumentosOrganigrama');
  const managerClient = createHttpClient(managerCfg);
  const restrictedClient = createHttpClient(restrictedCfg);
  const evidence = { schemaVersion: 1, issueKey: 'SCRUM-424', executedAtUtc: new Date().toISOString(), status: 'failed', scenarios: [], cleanup: false };
  const createdArtifacts = [];
  let db = '';

  try {
    const managerAuth = await login(managerCfg, managerClient);
    const restrictedAuth = await login(restrictedCfg, restrictedClient);
    const managerClaims = decodeClaims(required('JWT manager', managerAuth.token));
    const restrictedClaims = decodeClaims(required('JWT restringido', restrictedAuth.token));
    const managerId = Number(required('usuarioid manager', first(managerClaims, ['usuarioid', 'uid', 'nameid', 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'])));
    const restrictedId = Number(required('usuarioid restringido', first(restrictedClaims, ['usuarioid', 'uid', 'nameid', 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'])));
    assert.notEqual(restrictedId, managerId, 'el perfil restringido no puede reutilizar la identidad manager');
    const alias = required('defaulalias restringido', first(restrictedClaims, ['defaulalias']));
    assert.equal(alias, required('defaulalias manager', first(managerClaims, ['defaulalias'])), 'ambos perfiles deben consultar la misma empresa real');
    db = connectionString(alias);

    const primary = required('área principal activa/pública del usuario restringido', queryRows(db, `
SELECT a.Codigo_Area,a.Registro_Organigrama_Id_Organigrama
FROM remit_dest_interno r
JOIN areas_depart_radicacion a ON a.Codigo_Area=r.Areas_Dep_Radicacion_id_Areas_Dep
WHERE r.id_Remit_Dest_Int=${restrictedId} AND a.Estado_Area=1 AND a.Estado_Publico_Area=1
LIMIT 1`)[0]);
    const primaryAreaId = Number(primary[0]);
    const organizationId = Number(primary[1]);
    const expectedRestrictedIds = queryRows(db, `
SELECT DISTINCT alcance.IdArea
FROM (
  SELECT Areas_Dep_Radicacion_id_Areas_Dep AS IdArea FROM remit_dest_interno WHERE id_Remit_Dest_Int=${restrictedId}
  UNION
  SELECT AREA_ARCHIVO_ID_AREA AS IdArea FROM ra_area_departamento_permitida_usuario_gestion
  WHERE remit_dest_interno_id_Remit_Dest_Int=${restrictedId}
) alcance
JOIN areas_depart_radicacion a ON a.Codigo_Area=alcance.IdArea
WHERE a.Registro_Organigrama_Id_Organigrama=${organizationId} AND a.Estado_Area=1 AND a.Estado_Publico_Area=1
ORDER BY alcance.IdArea`).map((row) => Number(row[0]));
    assert.ok(expectedRestrictedIds.includes(primaryAreaId), 'el alcance calculado debe conservar el área principal');

    const restrictedAreasResponse = await request(restrictedClient, restrictedCfg, restrictedAuth.token, 'GET', `/api/estructura-organica/areas?organigramaId=${organizationId}`);
    assertEnvelope(restrictedAreasResponse, 200, 'áreas restringidas');
    const actualRestrictedIds = required('data áreas restringidas', dataOf(restrictedAreasResponse.data)).map((item) => Number(first(item, ['idArea']))).sort((a, b) => a - b);
    assert.deepEqual(actualRestrictedIds, expectedRestrictedIds, 'API = (principal + permitidas) ∩ activas/públicas del organigrama');
    evidence.scenarios.push({ name: 'areas-restringidas-exactas', httpStatus: 200, requestId: requestIdOf(restrictedAreasResponse.data), expectedCount: expectedRestrictedIds.length, actualCount: actualRestrictedIds.length, primaryIncluded: true });

    const managerAreasResponse = await request(managerClient, managerCfg, managerAuth.token, 'GET', `/api/estructura-organica/areas?organigramaId=${organizationId}`);
    assertEnvelope(managerAreasResponse, 200, 'áreas manager');
    const expectedGlobalCount = Number(queryRows(db, `SELECT COUNT(*) FROM areas_depart_radicacion WHERE Registro_Organigrama_Id_Organigrama=${organizationId} AND Estado_Area=1 AND Estado_Publico_Area=1`)[0][0]);
    assert.equal(dataOf(managerAreasResponse.data).length, expectedGlobalCount, 'manager ve todas las áreas activas/públicas');
    evidence.scenarios.push({ name: 'areas-globales-exactas', httpStatus: 200, requestId: requestIdOf(managerAreasResponse.data), expectedCount: expectedGlobalCount, actualCount: dataOf(managerAreasResponse.data).length });

    const foreignOrganizationId = Number(queryRows(db, `SELECT ID_ORGANIGRAMA FROM registro_organigrama WHERE ESTADO_ORGANIGRAMA=1 AND ID_ORGANIGRAMA<>${organizationId} ORDER BY ID_ORGANIGRAMA LIMIT 1`)[0]?.[0] || 2147483647);
    const forbiddenAreas = await request(restrictedClient, restrictedCfg, restrictedAuth.token, 'GET', `/api/estructura-organica/areas?organigramaId=${foreignOrganizationId}`);
    assertEnvelope(forbiddenAreas, 403, 'organigrama fuera de alcance');
    evidence.scenarios.push({ name: 'organigrama-fuera-alcance', httpStatus: 403, requestId: requestIdOf(forbiddenAreas.data), usedRealForeignOrganization: foreignOrganizationId !== 2147483647 });

    const createModel = await request(restrictedClient, restrictedCfg, restrictedAuth.token, 'GET', '/api/gestion-expedientes/create-model');
    assertEnvelope(createModel, 200, 'create-model restringido');
    const model = required('create-model.data', dataOf(createModel.data));
    const capabilities = required('create-model.capabilities', first(model, ['capabilities']));
    assert.equal(first(capabilities, ['puedeCrear']), true);
    assert.equal(first(capabilities, ['puedeVerInstrumentosGlobales']), false);
    assert.equal(first(capabilities, ['scopeInstrumentos']), 'AREAS_AUTORIZADAS');
    assert.equal(Number(first(first(model, ['defaults']), ['idOrganigrama'])), organizationId);
    assert.equal(Number(first(first(model, ['defaults']), ['idArea'])), primaryAreaId);
    assert.deepEqual(first(model, ['areasIniciales']).map((item) => Number(first(item, ['idArea']))).sort((a, b) => a - b), expectedRestrictedIds);
    evidence.scenarios.push({
      name: 'create-model-alcance-restringido', httpStatus: 200, requestId: requestIdOf(createModel.data),
      contract: { envelopeFields: keysOf(createModel.data), dataFields: keysOf(model), defaultFields: keysOf(first(model, ['defaults'])), scopeInstrumentos: 'AREAS_AUTORIZADAS', areaCount: first(model, ['areasIniciales']).length, instrumentCount: first(model, ['instrumentosIniciales']).length }
    });

    const autocomplete = await request(restrictedClient, restrictedCfg, restrictedAuth.token, 'POST', '/api/gestion-expedientes/campos/autocomplete', { campo: 'nombreExpediente', texto: 'ab', limite: 10 });
    assertEnvelope(autocomplete, 200, 'autocomplete restringido');
    const autocompleteData = required('autocomplete.data', dataOf(autocomplete.data));
    assert.deepEqual(keysOf(autocompleteData), ['campo', 'hasMore', 'items']);
    evidence.scenarios.push({ name: 'autocomplete-alcance-restringido', httpStatus: 200, requestId: requestIdOf(autocomplete.data), contract: { envelopeFields: keysOf(autocomplete.data), dataFields: keysOf(autocompleteData), itemFields: first(autocompleteData, ['items'])[0] ? keysOf(first(autocompleteData, ['items'])[0]) : [], itemCount: first(autocompleteData, ['items']).length } });

    const authorizedSql = expectedRestrictedIds.join(',');
    const seed = required('clasificación real autorizada', queryRows(db, `
SELECT te.ID_TIPO_EXPEDIENTE,te.REQUIERE_UNIDAD_CONSERVACION,tud.ID_TIPO_UNIDAD_DOCUMENTAL,
       i.id_instrumento,s.Areas_Depart_Radicacion_Codigo_Area,s.Id_Series,
       c.Id_tipos_ciclo_archivo,COALESCE(uc.ID_TIPO_UNIDAD,0)
FROM ra_tipo_expediente te
CROSS JOIN tipos_unidad_documental tud
JOIN ra_registro_instrumento_archivistico i ON i.Estado_instrumento=1 AND i.id_tipo_instrumento IN (1,2)
JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento
 AND s.Estado_Publico_Serie=1 AND s.Areas_Depart_Radicacion_Codigo_Area IN (${authorizedSql})
JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area
 AND a.Registro_Organigrama_Id_Organigrama=i.registro_organigrama_ID_ORGANIGRAMA
JOIN ra_de_tipos_ciclos_archivo c ON c.estado_ciclo_archivo=i.id_tipo_instrumento
LEFT JOIN tipo_unidad_conservacion uc ON uc.ACTIVO_PARA_EXPEDIENTE=1
WHERE te.ESTADO_TIPO=1 AND i.registro_organigrama_ID_ORGANIGRAMA=${organizationId}
 AND a.Estado_Area=1 AND a.Estado_Publico_Area=1
 AND ((i.id_tipo_instrumento=1 AND s.Tiempo_Ret_Arch_Gestion>0) OR (i.id_tipo_instrumento=2 AND s.Tiempo_Ret_Arch_Central>0))
 AND (te.REQUIERE_UNIDAD_CONSERVACION=0 OR uc.ID_TIPO_UNIDAD IS NOT NULL)
ORDER BY i.id_instrumento,s.Id_Series LIMIT 1`)[0]);
    const [typeId, requiresUnit, documentTypeId, instrumentId, authorizedAreaId, seriesId, cycleId, unitId] = seed.map(Number);
    const marker = `SCRUM424-RESTRICTED-${Date.now()}`;
    const validPayload = {
      nombreExpediente: marker, aliasExpediente: marker, idTipoExpediente: typeId,
      idTipoUnidadDocumental: documentTypeId, idInstrumento: instrumentId, idCiclo: cycleId,
      idFondo: null, idOrganigrama: organizationId, idArea: authorizedAreaId, idSerie: seriesId,
      idSubSerie: null, fechaExtremaInicial: new Date().toISOString().slice(0, 10), fechaExtremaFinal: null,
      numeroFolios: 1, idUnidadConservacion: requiresUnit === 1 ? unitId : null
    };
    const allowedCreate = await request(restrictedClient, restrictedCfg, restrictedAuth.token, 'POST', '/api/gestion-expedientes', validPayload);
    assertEnvelope(allowedCreate, 201, 'POST dentro del alcance');
    const allowedCreateData = required('POST permitido.data', dataOf(allowedCreate.data));
    const createdId = Number(required('POST permitido.idExpediente', first(allowedCreateData, ['idExpediente'])));
    const createdArtifact = { id: createdId, xmlPath: '' };
    createdArtifacts.push(createdArtifact);
    const persisted = required('expediente restringido persistido', queryRows(db, `SELECT e.ID_DISCO,r.RUTA FROM expediente_archivo e JOIN ra_ruta_expediente r ON r.DISCO=e.ID_DISCO WHERE e.ID_EXPEDIENTE=${createdId} LIMIT 1`)[0]);
    const xmlPath = path.join(String(persisted[1]).replace(/[\\/]+/g, path.sep), String(persisted[0]).padStart(9, '0'), String(createdId).padStart(9, '0') + '.xml');
    createdArtifact.xmlPath = xmlPath;
    assert.ok(fs.existsSync(xmlPath), 'POST permitido crea XML');
    evidence.scenarios.push({ name: 'post-dentro-alcance', httpStatus: 201, requestId: requestIdOf(allowedCreate.data), contract: { envelopeFields: keysOf(allowedCreate.data), dataFields: keysOf(allowedCreateData), persisted: true, xmlCreated: true } });

    const unauthorized = required('área real fuera del alcance', queryRows(db, `
SELECT Codigo_Area,Registro_Organigrama_Id_Organigrama FROM areas_depart_radicacion
WHERE Estado_Area=1 AND Estado_Publico_Area=1 AND Codigo_Area NOT IN (${authorizedSql})
ORDER BY CASE WHEN Registro_Organigrama_Id_Organigrama=${organizationId} THEN 0 ELSE 1 END,Codigo_Area LIMIT 1`)[0]);
    const forbiddenAreaId = Number(unauthorized[0]);
    const forbiddenOrganizationId = Number(unauthorized[1]);
    const forbiddenMarker = `SCRUM424-FORBIDDEN-${Date.now()}`;
    const before = Number(queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE TEMA_EXPEDIENTE='${forbiddenMarker}'`)[0][0]);
    const forbiddenCreate = await request(restrictedClient, restrictedCfg, restrictedAuth.token, 'POST', '/api/gestion-expedientes', {
      ...validPayload, nombreExpediente: forbiddenMarker, aliasExpediente: forbiddenMarker,
      idOrganigrama: forbiddenOrganizationId, idArea: forbiddenAreaId
    });
    assertEnvelope(forbiddenCreate, 403, 'POST fuera del alcance');
    assert.equal(first(forbiddenCreate.data, ['message']), 'EXPEDIENTE_SCOPE_FORBIDDEN');
    const after = Number(queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE TEMA_EXPEDIENTE='${forbiddenMarker}'`)[0][0]);
    assert.equal(before, 0); assert.equal(after, 0, 'POST 403 por alcance no persiste expediente');
    evidence.scenarios.push({ name: 'post-fuera-alcance-sin-persistencia', httpStatus: 403, requestId: requestIdOf(forbiddenCreate.data), code: first(forbiddenCreate.data, ['message']), contract: { envelopeFields: keysOf(forbiddenCreate.data), persistedRows: after } });

    evidence.status = 'passed';
  } catch (error) {
    evidence.error = { name: error?.name, message: error?.message };
    throw error;
  } finally {
    if (db && createdArtifacts.length > 0) {
      for (const artifact of [...createdArtifacts].reverse()) {
        execute(db, `DELETE FROM ra_log_expediente WHERE ID_UNIDAD=${artifact.id}`);
        execute(db, `DELETE FROM expediente_archivo WHERE ID_EXPEDIENTE=${artifact.id}`);
        if (artifact.xmlPath && fs.existsSync(artifact.xmlPath)) fs.unlinkSync(artifact.xmlPath);
      }
      evidence.cleanup = createdArtifacts.every((artifact) =>
        queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE ID_EXPEDIENTE=${artifact.id}`)[0]?.[0] === '0'
        && (!artifact.xmlPath || !fs.existsSync(artifact.xmlPath)));
    }
    writeEvidence(evidence);
    if (createdArtifacts.length > 0) assert.equal(evidence.cleanup, true, 'limpieza E2E restringida');
  }
});
