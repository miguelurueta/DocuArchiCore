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
const RUN_LIVE = process.env.RUN_SCRUM396_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const TEMP_ADDITIONAL_AREA = Number(process.env.SCRUM396_TEMP_ADDITIONAL_AREA || 0);

function readConnectionString() {
  if (process.env.SCRUM396_MYSQL_CONNECTION_STRING) return process.env.SCRUM396_MYSQL_CONNECTION_STRING;
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${DEFAULT_ALIAS}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

const CONNECTION_STRING = readConnectionString();

function queryRows(sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: {
      ...process.env,
      SCRUM307_MYSQL_CONNECTION_STRING: CONNECTION_STRING,
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM396_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
    },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function executeSql(sql) { queryRows(sql); }

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function dataOf(payload) { return first(payload, ['data']); }
function decodeJwt(token) {
  const segment = token.split('.')[1];
  assert.ok(segment, 'JWT real debe contener payload');
  return JSON.parse(Buffer.from(segment, 'base64url').toString('utf8'));
}

function userIdOf(token) {
  const payload = decodeJwt(token);
  const value = payload.usuarioid ?? payload.uid ?? payload.nameid ?? payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];
  assert.ok(Number(value) > 0, 'JWT restringido debe publicar usuarioId/uid/nameidentifier');
  return Number(value);
}

function testConfig(profile) {
  const loaded = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  loaded.baseUrl = process.env.E2E_BASE_URL || loaded.baseUrl;
  loaded.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 60000);
  return configForAuthProfile(loaded, profile);
}

async function request(client, cfg, token, route) {
  return client.request({
    method: 'GET', url: joinUrl(cfg.baseUrl, route),
    headers: token ? { Accept: 'application/json', Authorization: `Bearer ${token}` } : { Accept: 'application/json' }
  });
}

function normalizedSeries(payload) {
  const rows = dataOf(payload);
  assert.ok(Array.isArray(rows), 'Data debe ser una lista');
  return rows.map((row) => ({
    idSerie: Number(first(row, ['idSerie'])),
    codigoSerie: String(first(row, ['codigoSerie'])),
    nombreSerie: String(first(row, ['nombreSerie'])),
    idInstrumento: Number(first(row, ['idInstrumento'])),
    idArea: first(row, ['idArea']) == null ? null : Number(first(row, ['idArea'])),
    seleccionable: first(row, ['seleccionable'])
  })).sort((a, b) => a.idSerie - b.idSerie);
}

function expectedSeries(idInstrumento, areaIds) {
  const areaFilter = areaIds == null ? '' : `AND Areas_Depart_Radicacion_Codigo_Area IN (${areaIds.join(',')})`;
  return queryRows(`
    SELECT Id_Series, Consecutivo_serie, COALESCE(NOMBRE_SERIE, ''),
           Ra_registro_instrumento_archivistico_id_instrumento,
           Areas_Depart_Radicacion_Codigo_Area, Estado_Publico_Serie
    FROM series_documentales
    WHERE Ra_registro_instrumento_archivistico_id_instrumento = ${Number(idInstrumento)}
      ${areaFilter}
    ORDER BY Id_Series
  `).map((row) => ({
    idSerie: Number(row[0]), codigoSerie: String(row[1]), nombreSerie: String(row[2]),
    idInstrumento: Number(row[3]), idArea: row[4] === '' ? null : Number(row[4]), seleccionable: Number(row[5]) === 1
  }));
}

function expectedSeriesByInstrument(instruments, areaIds) {
  assert.ok(instruments.length > 0, 'se requiere al menos un instrumento candidato');
  const ids = instruments.map((item) => Number(item.id)).join(',');
  const areaFilter = areaIds == null ? '' : `AND Areas_Depart_Radicacion_Codigo_Area IN (${areaIds.join(',')})`;
  const grouped = new Map(instruments.map((item) => [item.id, []]));
  for (const row of queryRows(`
    SELECT Id_Series, Consecutivo_serie, COALESCE(NOMBRE_SERIE, ''),
           Ra_registro_instrumento_archivistico_id_instrumento,
           Areas_Depart_Radicacion_Codigo_Area, Estado_Publico_Serie
    FROM series_documentales
    WHERE Ra_registro_instrumento_archivistico_id_instrumento IN (${ids})
      ${areaFilter}
    ORDER BY Id_Series
  `)) {
    const mapped = {
      idSerie: Number(row[0]), codigoSerie: String(row[1]), nombreSerie: String(row[2]),
      idInstrumento: Number(row[3]), idArea: row[4] === '' ? null : Number(row[4]), seleccionable: Number(row[5]) === 1
    };
    if (grouped.has(mapped.idInstrumento)) grouped.get(mapped.idInstrumento).push(mapped);
  }
  return grouped;
}

function authorizedAreas(userId, activeOrg) {
  return queryRows(`
    SELECT DISTINCT scope.IdArea
    FROM (
      SELECT Areas_Dep_Radicacion_id_Areas_Dep AS IdArea
      FROM remit_dest_interno WHERE id_Remit_Dest_Int = ${userId}
      UNION
      SELECT AREA_ARCHIVO_ID_AREA AS IdArea
      FROM ra_area_departamento_permitida_usuario_gestion
      WHERE remit_dest_interno_id_Remit_Dest_Int = ${userId}
    ) scope
    INNER JOIN areas_depart_radicacion area ON area.Codigo_Area = scope.IdArea
    WHERE area.Registro_Organigrama_Id_Organigrama = ${activeOrg}
    ORDER BY scope.IdArea
  `).map((row) => Number(row[0]));
}

function instrumentRows(payload) {
  const rows = dataOf(payload);
  assert.ok(Array.isArray(rows) && rows.length > 0, 'deben existir instrumentos reales visibles');
  return rows.map((row) => ({
    id: Number(first(row, ['idInstrumento'])), type: String(first(row, ['tipoInstrumento'])).toUpperCase()
  }));
}

async function validateTypes(client, cfg, token, instruments, areaIds, label) {
  const evidence = [];
  const expectedByInstrument = expectedSeriesByInstrument(instruments, areaIds);
  for (const type of ['TRD', 'TVD']) {
    const candidates = instruments.filter((item) => item.type === type);
    assert.ok(candidates.length > 0, `${label}: falta instrumento real ${type}`);
    const candidate = candidates.find((item) => expectedByInstrument.get(item.id)?.length > 0);
    const selected = candidate ? { candidate, expected: expectedByInstrument.get(candidate.id) } : null;
    assert.ok(selected, `${label}: falta instrumento ${type} con series reales para el alcance esperado`);
    const response = await request(client, cfg, token, `/api/instrumentos-archivisticos/${selected.candidate.id}/series`);
    assert.equal(response.statusCode, 200, JSON.stringify(response.data));
    const actual = normalizedSeries(response.data);
    assert.deepEqual(actual, selected.expected, `${label} ${type}: API debe coincidir exactamente con base real`);
    evidence.push({ type, idInstrumento: selected.candidate.id, rowCount: actual.length, areaIds: [...new Set(actual.map((x) => x.idArea))] });
  }
  return evidence;
}

function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-396-series-live');
  fs.mkdirSync(dir, { recursive: true });
  const file = path.join(dir, 'summary.json');
  fs.writeFileSync(file, JSON.stringify({ executedAtUtc: new Date().toISOString(), ...evidence }, null, 2));
  return file;
}

async function loginProfile(profile, cfg, client) {
  try { return await login(cfg, client); }
  catch (error) {
    error.message = `${profile}: ${error.message}`;
    throw error;
  }
}

test('SCRUM-396 E2E real valida series manager/restringido, TRD/TVD y no filtración', {
  skip: RUN_LIVE && CONNECTION_STRING ? false : 'set RUN_SCRUM396_LIVE_E2E=1 y configure credenciales/DB reales'
}, async () => {
  const managerCfg = testConfig('instrumentosManager');
  const restrictedCfg = testConfig('instrumentosOrganigrama');
  const managerClient = createHttpClient(managerCfg);
  const restrictedClient = createHttpClient(restrictedCfg);
  const evidence = { status: 'failed', baseUrl: managerCfg.baseUrl };
  let temporaryPermission;
  try {
    const managerAuth = await loginProfile('manager', managerCfg, managerClient);
    const restrictedAuth = await loginProfile('restringido', restrictedCfg, restrictedClient);
    const userId = userIdOf(restrictedAuth.token);
    const activeOrgRows = queryRows('SELECT ID_ORGANIGRAMA FROM registro_organigrama WHERE ESTADO_ORGANIGRAMA = 1 ORDER BY ID_ORGANIGRAMA LIMIT 1');
    assert.equal(activeOrgRows.length, 1, 'debe existir organigrama activo real');
    const activeOrg = Number(activeOrgRows[0][0]);
    const primaryAreaRows = queryRows(`SELECT Areas_Dep_Radicacion_id_Areas_Dep FROM remit_dest_interno WHERE id_Remit_Dest_Int = ${userId}`);
    assert.equal(primaryAreaRows.length, 1, 'usuario restringido debe tener un área principal real');
    const primaryAreaId = Number(primaryAreaRows[0][0]);
    if (TEMP_ADDITIONAL_AREA > 0) {
      const validAdditional = queryRows(`SELECT Codigo_Area FROM areas_depart_radicacion WHERE Codigo_Area = ${TEMP_ADDITIONAL_AREA} AND Registro_Organigrama_Id_Organigrama = ${activeOrg}`);
      assert.equal(validAdditional.length, 1, 'área adicional temporal debe pertenecer al organigrama activo');
      const previous = queryRows(`SELECT ID_RELACION FROM ra_area_departamento_permitida_usuario_gestion WHERE remit_dest_interno_id_Remit_Dest_Int = ${userId} AND AREA_ARCHIVO_ID_AREA = ${TEMP_ADDITIONAL_AREA}`);
      assert.equal(previous.length, 0, 'el permiso temporal no debe reemplazar un permiso preexistente');
      executeSql(`INSERT INTO ra_area_departamento_permitida_usuario_gestion (AREA_ARCHIVO_ID_AREA, remit_dest_interno_id_Remit_Dest_Int) VALUES (${TEMP_ADDITIONAL_AREA}, ${userId})`);
      const inserted = queryRows(`SELECT ID_RELACION FROM ra_area_departamento_permitida_usuario_gestion WHERE remit_dest_interno_id_Remit_Dest_Int = ${userId} AND AREA_ARCHIVO_ID_AREA = ${TEMP_ADDITIONAL_AREA} ORDER BY ID_RELACION DESC LIMIT 1`);
      assert.equal(inserted.length, 1, 'no se pudo confirmar el permiso temporal');
      temporaryPermission = { idRelacion: Number(inserted[0][0]), areaId: TEMP_ADDITIONAL_AREA };
    }
    const areaIds = authorizedAreas(userId, activeOrg);
    assert.ok(areaIds.length > 0, 'usuario restringido debe tener área principal o adicional dentro del organigrama activo');
    assert.ok(areaIds.includes(primaryAreaId), 'el alcance debe incluir el área principal');
    if (temporaryPermission) assert.ok(areaIds.includes(temporaryPermission.areaId), 'el alcance debe incluir el área adicional temporal');

    const managerList = await request(managerClient, managerCfg, managerAuth.token, '/api/instrumentos-archivisticos?soloActivos=true');
    const restrictedList = await request(restrictedClient, restrictedCfg, restrictedAuth.token, '/api/instrumentos-archivisticos?soloActivos=true');
    assert.equal(managerList.statusCode, 200);
    assert.equal(restrictedList.statusCode, 200);
    const managerChecks = await validateTypes(managerClient, managerCfg, managerAuth.token, instrumentRows(managerList.data), null, 'manager');
    const restrictedInstruments = instrumentRows(restrictedList.data);
    const restrictedChecks = await validateTypes(restrictedClient, restrictedCfg, restrictedAuth.token, restrictedInstruments, areaIds, 'restringido');
    const restrictedResultAreas = new Set(restrictedChecks.flatMap((item) => item.areaIds));
    assert.ok(restrictedResultAreas.has(primaryAreaId), 'los resultados restringidos deben demostrar el área principal');
    if (temporaryPermission) assert.ok(restrictedResultAreas.has(temporaryPermission.areaId), 'los resultados restringidos deben demostrar el área adicional');

    const testedIds = restrictedChecks.map((item) => item.idInstrumento).join(',');
    const unauthorized = queryRows(`
      SELECT Id_Series, Areas_Depart_Radicacion_Codigo_Area
      FROM series_documentales
      WHERE Ra_registro_instrumento_archivistico_id_instrumento IN (${testedIds})
        AND Areas_Depart_Radicacion_Codigo_Area NOT IN (${areaIds.join(',')})
      LIMIT 1
    `);
    assert.ok(unauthorized.length > 0, 'precondición obligatoria: debe existir una serie real de área no autorizada');
    for (const check of restrictedChecks) {
      const response = await request(restrictedClient, restrictedCfg, restrictedAuth.token, `/api/instrumentos-archivisticos/${check.idInstrumento}/series`);
      assert.equal(normalizedSeries(response.data).some((row) => row.idSerie === Number(unauthorized[0][0])), false, 'no debe filtrarse la serie de área no autorizada');
    }

    const invalid = await request(managerClient, managerCfg, managerAuth.token, '/api/instrumentos-archivisticos/0/series');
    assert.equal(invalid.statusCode, 400);
    const maxId = Number(queryRows('SELECT COALESCE(MAX(id_instrumento), 0) + 1000 FROM ra_registro_instrumento_archivistico')[0][0]);
    const missing = await request(managerClient, managerCfg, managerAuth.token, `/api/instrumentos-archivisticos/${maxId}/series`);
    assert.equal(missing.statusCode, 404);
    const unauthenticated = await request(managerClient, managerCfg, null, `/api/instrumentos-archivisticos/${managerChecks[0].idInstrumento}/series`);
    assert.ok([401, 403].includes(unauthenticated.statusCode));

    const restrictedExpected = expectedSeriesByInstrument(restrictedInstruments, areaIds);
    const emptyCandidate = restrictedInstruments.find((item) => restrictedExpected.get(item.id)?.length === 0);
    assert.ok(emptyCandidate, 'precondición obligatoria: debe existir instrumento autorizado sin series en las áreas permitidas');
    const empty = await request(restrictedClient, restrictedCfg, restrictedAuth.token, `/api/instrumentos-archivisticos/${emptyCandidate.id}/series`);
    assert.equal(empty.statusCode, 200);
    assert.deepEqual(normalizedSeries(empty.data), []);

    evidence.status = 'passed';
    evidence.fixture = { restrictedUserId: userId, activeOrganigramaId: activeOrg, primaryAreaId, additionalAreaIds: areaIds.filter((id) => id !== primaryAreaId), authorizedAreaIds: areaIds };
    evidence.checks = { manager: managerChecks, restricted: restrictedChecks, unauthorizedSeriesId: Number(unauthorized[0][0]), emptyInstrumentId: emptyCandidate.id, invalid: 400, missing: 404, unauthenticated: unauthenticated.statusCode };
    assert.ok(fs.existsSync(writeEvidence(evidence)));
  } catch (error) {
    evidence.error = { name: error?.name, message: error?.message };
    writeEvidence(evidence);
    throw error;
  } finally {
    if (temporaryPermission) {
      executeSql(`DELETE FROM ra_area_departamento_permitida_usuario_gestion WHERE ID_RELACION = ${temporaryPermission.idRelacion} AND AREA_ARCHIVO_ID_AREA = ${temporaryPermission.areaId}`);
      const remaining = queryRows(`SELECT ID_RELACION FROM ra_area_departamento_permitida_usuario_gestion WHERE ID_RELACION = ${temporaryPermission.idRelacion}`);
      assert.equal(remaining.length, 0, 'no se pudo retirar el permiso temporal');
    }
  }
});
