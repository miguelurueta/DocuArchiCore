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
const sqlLiteral = (value) => `'${String(value).replace(/'/g, "''")}'`;
const keysOf = (value) => value && typeof value === 'object' && !Array.isArray(value) ? Object.keys(value).sort() : [];

function decodeClaims(token) {
  return JSON.parse(Buffer.from(String(token).split('.')[1].replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  const apiRoot = process.env.SCRUM424_API_ROOT || path.resolve(coreRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function mysql(script, connection, sql) {
  return execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(coreRoot, `Tools/e2e-agent/src/${script}`)], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).replace(/\r?\n$/, '');
}

function queryRows(connection, sql) {
  const output = mysql('mysqlQuery.ps1', connection, sql);
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function execute(connection, sql) { return mysql('mysqlExecute.ps1', connection, sql); }

function quotedIdentifier(value) {
  assert.match(String(value), /^[A-Za-z0-9_]+$/, `Identificador SQL inesperado: ${value}`);
  return `\`${value}\``;
}

function cloneFixtureRow(connection, table, sourceIdColumn, sourceId, overrides) {
  const columns = queryRows(connection, `SELECT COLUMN_NAME,EXTRA
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=${sqlLiteral(table)}
ORDER BY ORDINAL_POSITION`);
  assert.ok(columns.length > 0, `Esquema real no contiene ${table}`);
  const insertable = columns.filter(([, extra]) => !String(extra).toLowerCase().includes('auto_increment'));
  const normalizedOverrides = new Map(Object.entries(overrides).map(([name, expression]) => [name.toLowerCase(), expression]));
  for (const requiredOverride of normalizedOverrides.keys()) {
    assert.ok(insertable.some(([name]) => name.toLowerCase() === requiredOverride), `${table}.${requiredOverride} no existe en esquema real`);
  }
  const columnSql = insertable.map(([name]) => quotedIdentifier(name)).join(',');
  const valueSql = insertable.map(([name]) => normalizedOverrides.get(name.toLowerCase()) ?? quotedIdentifier(name)).join(',');
  const result = execute(connection, `INSERT INTO ${quotedIdentifier(table)} (${columnSql})
SELECT ${valueSql} FROM ${quotedIdentifier(table)}
WHERE ${quotedIdentifier(sourceIdColumn)}=${Number(sourceId)} LIMIT 1`);
  const [affected, insertedId] = result.split('\t').map(Number);
  assert.equal(affected, 1, `No fue posible clonar fixture en ${table}`);
  assert.ok(insertedId > 0, `${table} no retornó LastInsertedId`);
  return insertedId;
}

function config() {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(coreRoot, 'Tools/e2e-agent/config.local.json'));
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 120000) };
  return configForAuthProfile(cfg, 'instrumentosManager');
}

async function request(client, cfg, token, method, route, body) {
  return client.request({
    method,
    url: joinUrl(cfg.baseUrl, route),
    headers: token ? { Accept: 'application/json', 'Content-Type': 'application/json', Authorization: `Bearer ${token}` } : { Accept: 'application/json' },
    data: body
  });
}

function assertOk(response, name) {
  assert.equal(response.statusCode, 200, `${name}: HTTP ${response.statusCode}`);
  assert.equal(first(response.data, ['success']), true, name);
  required(`${name}.requestId`, requestIdOf(response.data));
  return dataOf(response.data);
}

function percentile95(values) {
  const ordered = [...values].sort((a, b) => a - b);
  return ordered[Math.max(0, Math.ceil(ordered.length * 0.95) - 1)];
}

test('SCRUM-424 E2E real recorre las ocho APIs y crea con jerarquía coherente', async () => {
  const cfg = config();
  const client = createHttpClient(cfg);
  let auth;
  try {
    auth = await login(cfg, client);
  } catch (error) {
    const payload = error?.details?.response?.data;
    const errors = first(payload, ['errors']);
    const safeErrors = Array.isArray(errors)
      ? errors.map((item) => ({ field: first(item, ['field']), type: first(item, ['type']), message: first(item, ['message']) }))
      : [];
    throw new Error(`Login real rechazado: ${JSON.stringify({ status: error?.details?.response?.statusCode, message: first(payload, ['message']), errors: safeErrors })}`);
  }
  const token = required('JWT manager', auth.token);
  const claims = decodeClaims(token);
  const alias = required('claim defaulalias', first(claims, ['defaulalias']));
  const db = connectionString(alias);
  const evidence = { issueKey: 'SCRUM-424', executedAtUtc: new Date().toISOString(), status: 'failed', apis: [], cleanup: false };
  const createdArtifacts = [];
  const fixture = { marker: `E2E424NP_${Date.now().toString(36)}_${process.pid}`, instrumentId: null, seriesId: null };

  try {
    const openApiResponse = await request(client, cfg, '', 'GET', '/swagger/gestor-documental/swagger.json');
    assert.equal(openApiResponse.statusCode, 200, `OpenAPI oficial: HTTP ${openApiResponse.statusCode}`);
    const officialOperations = [
      ['get', '/api/gestion-expedientes/create-model'],
      ['get', '/api/estructura-organica/areas'],
      ['get', '/api/instrumentos-archivisticos'],
      ['get', '/api/instrumentos-archivisticos/{idInstrumento}/series'],
      ['get', '/api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries'],
      ['get', '/api/instrumentos-archivisticos/{idInstrumento}/ciclos'],
      ['post', '/api/gestion-expedientes/campos/autocomplete'],
      ['post', '/api/gestion-expedientes']
    ];
    for (const [verb, route] of officialOperations) {
      required(`OpenAPI ${verb.toUpperCase()} ${route}`, openApiResponse.data?.paths?.[route]?.[verb]);
    }
    evidence.officialContract = {
      url: '/swagger/gestor-documental/swagger.json',
      status: 200,
      operationsValidated: officialOperations.map(([verb, route]) => `${verb.toUpperCase()} ${route}`)
    };

    const modelResponse = await request(client, cfg, token, 'GET', '/api/gestion-expedientes/create-model');
    const model = assertOk(modelResponse, 'create-model');
    const defaults = required('defaults', first(model, ['defaults']));
    const expectedDefaults = ['idOrganigrama', 'idArea', 'idInstrumento', 'idCiclo', 'idTipoExpediente', 'idTipoUnidadDocumental', 'idFondo', 'idUnidadConservacion', 'fechaExtremaInicial'];
    assert.deepEqual(Object.keys(defaults).sort(), expectedDefaults.sort());
    assert.equal(Object.prototype.hasOwnProperty.call(defaults, 'idResponsable'), false);
    const collection = (name) => required(name, first(model, [name]));
    const defaultId = (name) => first(defaults, [name]);
    const assertMember = (defaultName, collectionName, idName) => {
      const value = defaultId(defaultName);
      if (value != null) assert.ok(collection(collectionName).some((item) => Number(first(item, [idName])) === Number(value)), `${defaultName} pertenece a ${collectionName}`);
    };
    assertMember('idOrganigrama', 'organigramas', 'idOrganigrama');
    assertMember('idArea', 'areasIniciales', 'idArea');
    assertMember('idInstrumento', 'instrumentosIniciales', 'idInstrumento');
    assertMember('idCiclo', 'ciclos', 'idCiclo');
    assertMember('idTipoExpediente', 'tiposExpediente', 'idTipoExpediente');
    assertMember('idTipoUnidadDocumental', 'tiposUnidadDocumental', 'idTipoUnidadDocumental');
    assertMember('idFondo', 'fondos', 'idFondo');
    assertMember('idUnidadConservacion', 'unidadesConservacion', 'idTipoUnidadConservacion');
    const firstDocumentType = [...collection('tiposUnidadDocumental')]
      .sort((a, b) => Number(first(a, ['idTipoUnidadDocumental'])) - Number(first(b, ['idTipoUnidadDocumental'])))[0];
    assert.equal(Number(defaultId('idTipoUnidadDocumental')), Number(first(firstDocumentType, ['idTipoUnidadDocumental'])), 'catálogo sin activo usa el primero');
    assert.equal(String(defaultId('fechaExtremaInicial')).slice(0, 10), new Date().toISOString().slice(0, 10));
    evidence.apis.push({
      api: 'GET create-model', status: 200, requestId: requestIdOf(modelResponse.data),
      responseFields: keysOf(model), defaultFields: keysOf(defaults)
    });

    const seed = required('clasificación compatible', queryRows(db, `
SELECT te.ID_TIPO_EXPEDIENTE,te.REQUIERE_UNIDAD_CONSERVACION,tud.ID_TIPO_UNIDAD_DOCUMENTAL,
       i.id_instrumento,i.registro_organigrama_ID_ORGANIGRAMA,s.Areas_Depart_Radicacion_Codigo_Area,
       s.Id_Series,c.Id_tipos_ciclo_archivo,COALESCE(uc.ID_TIPO_UNIDAD,0)
FROM ra_tipo_expediente te
CROSS JOIN tipos_unidad_documental tud
JOIN ra_registro_instrumento_archivistico i ON i.Estado_instrumento=1 AND i.id_tipo_instrumento IN (1,2)
JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento
 AND s.Estado_Publico_Serie=1
JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area
 AND s.Areas_Depart_Radicacion_Codigo_Area=a.Codigo_Area
 AND a.Registro_Organigrama_Id_Organigrama=i.registro_organigrama_ID_ORGANIGRAMA
JOIN ra_de_tipos_ciclos_archivo c ON c.estado_ciclo_archivo=i.id_tipo_instrumento
LEFT JOIN tipo_unidad_conservacion uc ON uc.ACTIVO_PARA_EXPEDIENTE=1
WHERE te.ESTADO_TIPO=1 AND a.Estado_Area=1 AND a.Estado_Publico_Area=1
  AND ((i.id_tipo_instrumento=1 AND s.Tiempo_Ret_Arch_Gestion>0)
    OR (i.id_tipo_instrumento=2 AND s.Tiempo_Ret_Arch_Central>0))
  AND (te.REQUIERE_UNIDAD_CONSERVACION=0 OR uc.ID_TIPO_UNIDAD IS NOT NULL)
ORDER BY i.id_instrumento,s.Id_Series,c.Id_tipos_ciclo_archivo LIMIT 1`)[0]);
    const [typeId, requiresUnit, documentTypeId, instrumentId, organizationId, areaId, seriesId, cycleId, unitId] = seed.map(Number);

    const areas = assertOk(await request(client, cfg, token, 'GET', `/api/estructura-organica/areas?organigramaId=${organizationId}`), 'areas');
    assert.ok(areas.some((item) => Number(first(item, ['idArea'])) === areaId));
    assert.ok(areas.every((item) => Number(first(item, ['idOrganigrama'])) === organizationId && first(item, ['activo']) === true));
    evidence.apis.push({ api: 'GET areas', status: 200, count: areas.length, itemFields: keysOf(areas[0]) });

    fixture.instrumentId = cloneFixtureRow(db, 'ra_registro_instrumento_archivistico', 'id_instrumento', instrumentId, {
      nombre_instrumento: sqlLiteral(fixture.marker),
      estado_instrumento: '1',
      registro_organigrama_id_organigrama: String(organizationId),
      descripcion: sqlLiteral(fixture.marker)
    });
    fixture.seriesId = cloneFixtureRow(db, 'series_documentales', 'Id_Series', seriesId, {
      nombre_serie: sqlLiteral(fixture.marker),
      estado_serie: '1',
      estado_publico_serie: '0',
      codigo_arbitrario: sqlLiteral(fixture.marker),
      ra_registro_instrumento_archivistico_id_instrumento: String(fixture.instrumentId),
      areas_depart_radicacion_codigo_area: String(areaId)
    });
    assert.equal(Number(queryRows(db, `SELECT COUNT(*) FROM series_documentales
WHERE Id_Series=${fixture.seriesId}
 AND Ra_registro_instrumento_archivistico_id_instrumento=${fixture.instrumentId}
 AND Areas_Depart_Radicacion_Codigo_Area=${areaId}
 AND Estado_Publico_Serie<>1`)[0]?.[0]), 1, 'fixture no público creado con relación real');

    const instruments = assertOk(await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos?soloActivos=true&organigramaId=${organizationId}&areaId=${areaId}`), 'instrumentos');
    assert.ok(instruments.some((item) => Number(first(item, ['idInstrumento'])) === instrumentId));
    assert.ok(instruments.every((item) => Number(first(item, ['idOrganigrama'])) === organizationId && first(item, ['activo']) === true));
    const expectedInstrumentIds = queryRows(db, `
SELECT DISTINCT i.id_instrumento
FROM ra_registro_instrumento_archivistico i
JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento
JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area
 AND a.Registro_Organigrama_Id_Organigrama=i.registro_organigrama_ID_ORGANIGRAMA
WHERE i.Estado_instrumento=1
 AND i.registro_organigrama_ID_ORGANIGRAMA=${organizationId}
 AND s.Areas_Depart_Radicacion_Codigo_Area=${areaId}
 AND s.Estado_Publico_Serie=1 AND a.Estado_Area=1 AND a.Estado_Publico_Area=1
ORDER BY i.id_tipo_instrumento,i.id_instrumento`).map((row) => Number(row[0]));
    const actualInstrumentIds = instruments.map((item) => Number(first(item, ['idInstrumento'])));
    assert.deepEqual(actualInstrumentIds, expectedInstrumentIds, 'instrumentos contextualizados coinciden exactamente con MySQL');
    const excludedInstrumentCandidates = queryRows(db, `
SELECT motivo,id_instrumento FROM (
 SELECT 'INACTIVO' motivo,i.id_instrumento
 FROM ra_registro_instrumento_archivistico i
 WHERE i.Estado_instrumento<>1 AND i.registro_organigrama_ID_ORGANIGRAMA=${organizationId}
 UNION ALL
 SELECT 'OTRO_ORGANIGRAMA',i.id_instrumento
 FROM ra_registro_instrumento_archivistico i
 WHERE i.Estado_instrumento=1 AND i.registro_organigrama_ID_ORGANIGRAMA<>${organizationId}
 UNION ALL
 SELECT 'SERIE_NO_PUBLICA',i.id_instrumento
 FROM ra_registro_instrumento_archivistico i
 JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento
 WHERE i.Estado_instrumento=1 AND i.registro_organigrama_ID_ORGANIGRAMA=${organizationId}
  AND s.Areas_Depart_Radicacion_Codigo_Area=${areaId} AND s.Estado_Publico_Serie<>1
  AND NOT EXISTS (SELECT 1 FROM series_documentales sv WHERE sv.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento AND sv.Areas_Depart_Radicacion_Codigo_Area=${areaId} AND sv.Estado_Publico_Serie=1)
 UNION ALL
 SELECT 'SIN_SERIES_AREA',i.id_instrumento
 FROM ra_registro_instrumento_archivistico i
 WHERE i.Estado_instrumento=1 AND i.registro_organigrama_ID_ORGANIGRAMA=${organizationId}
  AND NOT EXISTS (SELECT 1 FROM series_documentales s WHERE s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento AND s.Areas_Depart_Radicacion_Codigo_Area=${areaId})
) candidatos ORDER BY motivo,id_instrumento`);
    for (const [reason, excludedId] of excludedInstrumentCandidates) {
      assert.equal(actualInstrumentIds.includes(Number(excludedId)), false, `${reason}: instrumento ${excludedId} excluido`);
    }
    assert.ok(excludedInstrumentCandidates.some(([reason, id]) => reason === 'SERIE_NO_PUBLICA' && Number(id) === fixture.instrumentId), 'fixture prueba exclusión por única serie no pública');
    evidence.apis.push({
      api: 'GET instrumentos contextual', status: 200, count: instruments.length,
      exactMySqlIds: expectedInstrumentIds, excludedRealCandidates: excludedInstrumentCandidates.map(([reason, id]) => ({ reason, id: Number(id) })),
      fixtureValidation: { reason: 'SERIE_NO_PUBLICA', instrumentId: fixture.instrumentId, seriesId: fixture.seriesId },
      itemFields: keysOf(instruments[0])
    });

    const globalInstruments = assertOk(await request(client, cfg, token, 'GET', '/api/instrumentos-archivisticos?soloActivos=true'), 'instrumentos-global');
    assert.ok(globalInstruments.some((item) => Number(first(item, ['idInstrumento'])) === instrumentId), 'modo global preserva instrumento contextual');
    assert.ok(globalInstruments.some((item) => Number(first(item, ['idInstrumento'])) === fixture.instrumentId), 'modo global preserva instrumento activo aunque no sea seleccionable en creación');
    evidence.variants = [{ api: 'GET instrumentos global', status: 200, count: globalInstruments.length }];

    const series = assertOk(await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${instrumentId}/series?areaId=${areaId}`), 'series');
    assert.ok(series.some((item) => Number(first(item, ['idSerie'])) === seriesId));
    assert.ok(series.every((item) => Number(first(item, ['idArea'])) === areaId));
    const expectedSeriesIds = queryRows(db, `SELECT Id_Series FROM series_documentales
WHERE Ra_registro_instrumento_archivistico_id_instrumento=${instrumentId}
 AND Areas_Depart_Radicacion_Codigo_Area=${areaId} AND Estado_Publico_Serie=1
ORDER BY Consecutivo_serie,Id_Series`).map((row) => Number(row[0]));
    const actualSeriesIds = series.map((item) => Number(first(item, ['idSerie'])));
    assert.deepEqual(actualSeriesIds, expectedSeriesIds, 'series coinciden exactamente con instrumento+área en MySQL');
    const otherAreaSeries = queryRows(db, `SELECT Id_Series,Areas_Depart_Radicacion_Codigo_Area FROM series_documentales
WHERE Ra_registro_instrumento_archivistico_id_instrumento=${instrumentId}
 AND Areas_Depart_Radicacion_Codigo_Area<>${areaId} AND Estado_Publico_Serie=1
ORDER BY Id_Series LIMIT 1`)[0];
    if (otherAreaSeries) assert.equal(actualSeriesIds.includes(Number(otherAreaSeries[0])), false, 'serie real de otra área excluida');
    evidence.apis.push({
      api: 'GET series', status: 200, count: series.length, exactMySqlIds: expectedSeriesIds,
      excludedOtherAreaCandidate: otherAreaSeries ? { idSerie: Number(otherAreaSeries[0]), idArea: Number(otherAreaSeries[1]) } : null,
      itemFields: keysOf(series[0])
    });

    const subseries = assertOk(await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${instrumentId}/series/${seriesId}/subseries`), 'subseries');
    assert.ok(subseries.every((item) => Number(first(item, ['idInstrumento'])) === instrumentId && Number(first(item, ['idSerie'])) === seriesId));
    const subseriesSeed = required('tupla real con subserie pública', queryRows(db, `
SELECT ss.Ra_registro_instrumento_archivistico_id_instrumento,ss.Series_Documentales_Id_Series,ss.Id_SubSeries
FROM subseries_documentales ss
JOIN series_documentales s ON s.Id_Series=ss.Series_Documentales_Id_Series
 AND s.Ra_registro_instrumento_archivistico_id_instrumento=ss.Ra_registro_instrumento_archivistico_id_instrumento
WHERE ss.Estado_SubSerie=1 AND ss.Estado_Publico_Sub_Serie=1 AND s.Estado_Publico_Serie=1
ORDER BY ss.Id_SubSeries LIMIT 1`)[0]);
    const [subseriesInstrumentId, subseriesSeriesId, expectedSubseriesId] = subseriesSeed.map(Number);
    const realSubseries = assertOk(await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${subseriesInstrumentId}/series/${subseriesSeriesId}/subseries`), 'subseries-tupla-real');
    assert.ok(realSubseries.some((item) => Number(first(item, ['idSubSerie'])) === expectedSubseriesId), 'subserie real incluida');
    assert.ok(realSubseries.every((item) => Number(first(item, ['idInstrumento'])) === subseriesInstrumentId && Number(first(item, ['idSerie'])) === subseriesSeriesId));
    const alienSeries = required('serie real ajena al instrumento', queryRows(db, `SELECT Id_Series FROM series_documentales
WHERE Ra_registro_instrumento_archivistico_id_instrumento<>${subseriesInstrumentId} AND Estado_Publico_Serie=1
ORDER BY Id_Series LIMIT 1`)[0]);
    const alienSubseries = await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${subseriesInstrumentId}/series/${Number(alienSeries[0])}/subseries`);
    assert.equal(alienSubseries.statusCode, 404, 'serie ajena al instrumento responde 404 contextual');
    required('subseries ajena requestId', requestIdOf(alienSubseries.data));
    evidence.apis.push({
      api: 'GET subseries', status: 200, count: realSubseries.length,
      validatedTuple: { idInstrumento: subseriesInstrumentId, idSerie: subseriesSeriesId, idSubSerie: expectedSubseriesId },
      alienTuple: { idInstrumento: subseriesInstrumentId, idSerie: Number(alienSeries[0]), status: alienSubseries.statusCode, requestId: requestIdOf(alienSubseries.data) },
      itemFields: keysOf(realSubseries[0])
    });

    const cycles = assertOk(await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${instrumentId}/ciclos`), 'ciclos');
    assert.ok(cycles.some((item) => Number(first(item, ['idCiclo'])) === cycleId));
    evidence.apis.push({ api: 'GET ciclos', status: 200, count: cycles.length, itemFields: keysOf(cycles[0]) });

    const instrumentsByType = queryRows(db, `
SELECT i.id_tipo_instrumento,MIN(i.id_instrumento)
FROM ra_registro_instrumento_archivistico i
JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento AND s.Estado_Publico_Serie=1
JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area AND a.Registro_Organigrama_Id_Organigrama=i.registro_organigrama_ID_ORGANIGRAMA AND a.Estado_Area=1 AND a.Estado_Publico_Area=1
WHERE i.Estado_instrumento=1 AND i.id_tipo_instrumento IN (1,2)
GROUP BY i.id_tipo_instrumento ORDER BY i.id_tipo_instrumento`);
    for (const expectedType of [1, 2]) {
      const typed = required(`instrumento real tipo ${expectedType}`, instrumentsByType.find((row) => Number(row[0]) === expectedType));
      const typedCycles = assertOk(await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${Number(typed[1])}/ciclos`), `ciclos-tipo-${expectedType}`);
      assert.ok(typedCycles.length > 0);
      assert.ok(typedCycles.every((item) => Number(first(item, ['idTipoInstrumento'])) === expectedType));
      evidence.variants.push({ api: `GET ciclos tipo ${expectedType === 1 ? 'TRD' : 'TVD'}`, status: 200, count: typedCycles.length });
    }

    const samples = queryRows(db, `SELECT TEMA_EXPEDIENTE,ALEAS_EXPEDIENTE,NOMBRE_RESPONSABLE_EXPEDIENTE,IDENFICACION_RESPONSABLE_EXPEDIENTE FROM expediente_archivo WHERE TEMA_EXPEDIENTE IS NOT NULL AND LENGTH(TRIM(TEMA_EXPEDIENTE))>=2 AND ALEAS_EXPEDIENTE IS NOT NULL AND LENGTH(TRIM(ALEAS_EXPEDIENTE))>=2 AND NOMBRE_RESPONSABLE_EXPEDIENTE IS NOT NULL AND LENGTH(TRIM(NOMBRE_RESPONSABLE_EXPEDIENTE))>=2 AND IDENFICACION_RESPONSABLE_EXPEDIENTE IS NOT NULL AND LENGTH(TRIM(IDENFICACION_RESPONSABLE_EXPEDIENTE))>=2 LIMIT 1`)[0];
    if (samples) {
      const fields = ['nombreExpediente', 'aliasExpediente', 'nombreResponsable', 'identificacionResponsable'];
      const durations = [];
      for (let index = 0; index < fields.length; index += 1) {
        const response = await request(client, cfg, token, 'POST', '/api/gestion-expedientes/campos/autocomplete', {
          campo: fields[index], texto: String(samples[index]).trim().slice(0, 2), limite: 10
        });
        const data = assertOk(response, `autocomplete-${fields[index]}`);
        assert.deepEqual(keysOf(data), ['campo', 'hasMore', 'items']);
        const items = first(data, ['items']);
        assert.ok(Array.isArray(items));
        assert.ok(items.length <= 10);
        assert.ok(items.every((item) => keysOf(item).includes('valor') && keysOf(item).includes('etiqueta')));
        const normalized = items.map((item) => fields[index].includes('Responsable')
          ? `${String(first(item, ['nombreResponsable']) || '').trim().toLocaleLowerCase()}|${String(first(item, ['identificacionResponsable']) || '').trim().toLocaleLowerCase()}`
          : String(first(item, ['valor']) || '').trim().toLocaleLowerCase());
        assert.equal(new Set(normalized).size, normalized.length, `${fields[index]} sin duplicados`);
        durations.push(response.durationMs);
      }
      for (const texto of ['%%', '__', '\\\\']) {
        const special = await request(client, cfg, token, 'POST', '/api/gestion-expedientes/campos/autocomplete', { campo: 'nombreExpediente', texto, limite: 20 });
        const specialData = assertOk(special, `autocomplete-especial-${texto}`);
        assert.ok(first(specialData, ['items']).length <= 20);
        durations.push(special.durationMs);
      }
      const shortText = await request(client, cfg, token, 'POST', '/api/gestion-expedientes/campos/autocomplete', { campo: 'nombreExpediente', texto: 'A', limite: 10 });
      assert.equal(shortText.statusCode, 400);
      required('autocomplete corto requestId', requestIdOf(shortText.data));
      for (let index = 0; index < 20; index += 1) {
        const response = await request(client, cfg, token, 'POST', '/api/gestion-expedientes/campos/autocomplete', {
          campo: 'nombreExpediente', texto: String(samples[0]).trim().slice(0, 2), limite: 20
        });
        assert.equal(response.statusCode, 200);
        durations.push(response.durationMs);
      }
      const p95 = percentile95(durations);
      assert.ok(p95 < 1000, `autocomplete p95=${p95}ms`);
      evidence.apis.push({
        api: 'POST autocomplete', status: 200, fields: 4, p95Ms: p95,
        responseFields: ['campo', 'hasMore', 'items'], itemFields: ['valor', 'etiqueta', 'nombreResponsable', 'identificacionResponsable'],
        specialCharacters: ['percent', 'underscore', 'escape'], shortTextStatus: 400
      });
    }

    const marker = `SCRUM424-${Date.now()}`;
    const validPayload = {
      nombreExpediente: marker,
      aliasExpediente: marker,
      idTipoExpediente: typeId,
      idTipoUnidadDocumental: documentTypeId,
      idInstrumento: instrumentId,
      idCiclo: cycleId,
      idFondo: null,
      idOrganigrama: organizationId,
      idArea: areaId,
      idSerie: seriesId,
      idSubSerie: null,
      fechaExtremaInicial: new Date().toISOString().slice(0, 10),
      fechaExtremaFinal: null,
      numeroFolios: 1,
      nombreResponsable: 'Responsable E2E',
      identificacionResponsable: 'SCRUM424',
      idUnidadConservacion: requiresUnit === 1 ? unitId : null
    };

    const previousDay = new Date(Date.now() - 86400000).toISOString().slice(0, 10);
    const negativeMarker = `SCRUM424-NEG-${Date.now()}`;
    const sequenceBefore = Number(required('consecutivo previo', queryRows(db, 'SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1')[0])[0]);
    const negativeCases = [
      {
        expected: 400,
        name: 'fechas-invalidas',
        payload: { ...validPayload, nombreExpediente: negativeMarker, aliasExpediente: negativeMarker, fechaExtremaFinal: previousDay }
      },
      {
        expected: 404,
        name: 'instrumento-inexistente',
        payload: { ...validPayload, nombreExpediente: negativeMarker, aliasExpediente: negativeMarker, idInstrumento: 2147483647 }
      },
      {
        expected: 422,
        name: 'serie-incompatible',
        payload: { ...validPayload, nombreExpediente: negativeMarker, aliasExpediente: negativeMarker, idSerie: 2147483647 }
      }
    ];
    const negativeEvidence = [];
    for (const negativeCase of negativeCases) {
      const response = await request(client, cfg, token, 'POST', '/api/gestion-expedientes', negativeCase.payload);
      assert.equal(response.statusCode, negativeCase.expected, `${negativeCase.name}: HTTP ${response.statusCode}`);
      required(`${negativeCase.name}.requestId`, requestIdOf(response.data));
      negativeEvidence.push({ case: negativeCase.name, status: response.statusCode, requestId: requestIdOf(response.data) });
    }
    assert.equal(Number(queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE TEMA_EXPEDIENTE=${sqlLiteral(negativeMarker)}`)[0]?.[0] || 0), 0, 'fallos POST sin persistencia parcial');
    assert.equal(Number(queryRows(db, 'SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1')[0]?.[0]), sequenceBefore, 'fallos POST no consumen consecutivo');

    const create = await request(client, cfg, token, 'POST', '/api/gestion-expedientes', validPayload);
    assert.equal(create.statusCode, 201, `crear: ${first(create.data, ['message'])}`);
    const created = required('create.data', dataOf(create.data));
    const createdId = Number(required('idExpediente', first(created, ['idExpediente'])));
    const createdConsecutive = Number(required('consecutivo', first(created, ['consecutivo'])));
    assert.equal(createdConsecutive, sequenceBefore + 1, 'respuesta retorna el consecutivo transaccional esperado');
    assert.equal(Number(queryRows(db, 'SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1')[0]?.[0]), createdConsecutive, 'consecutivo persistido');
    const createdArtifact = { id: createdId, xmlPath: '' };
    createdArtifacts.push(createdArtifact);
    const persisted = required('expediente persistido', queryRows(db, `SELECT e.ID_USUARIO_GESTION,e.NOMBRE_RESPONSABLE_EXPEDIENTE,e.IDENFICACION_RESPONSABLE_EXPEDIENTE,e.ID_DISCO,r.RUTA FROM expediente_archivo e JOIN ra_ruta_expediente r ON r.DISCO=e.ID_DISCO WHERE e.ID_EXPEDIENTE=${createdId} LIMIT 1`)[0]);
    assert.ok(Number(persisted[0]) > 0, 'ID_USUARIO_GESTION conserva al autenticado');
    assert.equal(persisted[1], 'Responsable E2E');
    assert.equal(persisted[2], 'SCRUM424');
    assert.equal(Number(queryRows(db, `SELECT COUNT(*) FROM ra_log_expediente WHERE ID_UNIDAD=${createdId} AND desc_op='CREA EXPEDIENTE' AND MODULO_REGISTRO='DOCUARCHI_API'`)[0]?.[0]), 1, 'log transaccional persistido');
    const xmlPath = path.join(String(persisted[4]).replace(/[\\/]+/g, path.sep), String(persisted[3]).padStart(9, '0'), String(createdId).padStart(9, '0') + '.xml');
    createdArtifact.xmlPath = xmlPath;
    assert.ok(fs.existsSync(xmlPath), 'XML creado');

    const noResponsibleMarker = `SCRUM424-NR-${Date.now()}`;
    const noResponsiblePayload = { ...validPayload, nombreExpediente: noResponsibleMarker, aliasExpediente: noResponsibleMarker };
    delete noResponsiblePayload.nombreResponsable;
    delete noResponsiblePayload.identificacionResponsable;
    const noResponsibleCreate = await request(client, cfg, token, 'POST', '/api/gestion-expedientes', noResponsiblePayload);
    assert.equal(noResponsibleCreate.statusCode, 201, 'crear sin responsable textual');
    const noResponsibleId = Number(required('idExpediente sin responsable', first(dataOf(noResponsibleCreate.data), ['idExpediente'])));
    const noResponsibleConsecutive = Number(required('consecutivo sin responsable', first(dataOf(noResponsibleCreate.data), ['consecutivo'])));
    assert.equal(noResponsibleConsecutive, createdConsecutive + 1, 'segundo consecutivo sin saltos');
    const noResponsibleArtifact = { id: noResponsibleId, xmlPath: '' };
    createdArtifacts.push(noResponsibleArtifact);
    const noResponsiblePersisted = required('expediente sin responsable persistido', queryRows(db, `SELECT e.NOMBRE_RESPONSABLE_EXPEDIENTE,e.IDENFICACION_RESPONSABLE_EXPEDIENTE,e.ID_DISCO,r.RUTA FROM expediente_archivo e JOIN ra_ruta_expediente r ON r.DISCO=e.ID_DISCO WHERE e.ID_EXPEDIENTE=${noResponsibleId} LIMIT 1`)[0]);
    assert.ok(noResponsiblePersisted[0] == null || noResponsiblePersisted[0] === '');
    assert.ok(noResponsiblePersisted[1] == null || noResponsiblePersisted[1] === '');
    assert.equal(Number(queryRows(db, `SELECT COUNT(*) FROM ra_log_expediente WHERE ID_UNIDAD=${noResponsibleId} AND desc_op='CREA EXPEDIENTE' AND MODULO_REGISTRO='DOCUARCHI_API'`)[0]?.[0]), 1, 'log sin responsable persistido');
    const noResponsibleXml = path.join(String(noResponsiblePersisted[3]).replace(/[\\/]+/g, path.sep), String(noResponsiblePersisted[2]).padStart(9, '0'), String(noResponsibleId).padStart(9, '0') + '.xml');
    noResponsibleArtifact.xmlPath = noResponsibleXml;
    assert.ok(fs.existsSync(noResponsibleXml), 'XML sin responsable creado');
    evidence.apis.push({
      api: 'POST expediente', status: 201, requestId: requestIdOf(create.data),
      responseFields: keysOf(created), responsibleVariants: ['textual', 'absent'],
      negativeCases: negativeEvidence, consecutive: { before: sequenceBefore, first: createdConsecutive, second: noResponsibleConsecutive },
      logsVerified: 2, xmlVerified: 2, rollbackVerified: true
    });

    const invalidSeries = await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${instrumentId}/series?areaId=2147483647`);
    assert.ok([403, 404].includes(invalidSeries.statusCode));
    const invalidSubseries = await request(client, cfg, token, 'GET', `/api/instrumentos-archivisticos/${instrumentId}/series/2147483647/subseries`);
    assert.equal(invalidSubseries.statusCode, 404);
    const invalidCycle = await request(client, cfg, token, 'GET', '/api/instrumentos-archivisticos/2147483647/ciclos');
    assert.equal(invalidCycle.statusCode, 404);

    evidence.status = 'passed';
  } finally {
    if (createdArtifacts.length > 0) {
      for (const artifact of [...createdArtifacts].reverse()) {
        execute(db, `DELETE FROM ra_log_expediente WHERE ID_UNIDAD=${artifact.id}`);
        execute(db, `DELETE FROM expediente_archivo WHERE ID_EXPEDIENTE=${artifact.id}`);
        if (artifact.xmlPath && fs.existsSync(artifact.xmlPath)) fs.unlinkSync(artifact.xmlPath);
      }
      evidence.cleanup = createdArtifacts.every((artifact) =>
        queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE ID_EXPEDIENTE=${artifact.id}`)[0]?.[0] === '0'
        && (!artifact.xmlPath || !fs.existsSync(artifact.xmlPath)));
      assert.equal(evidence.cleanup, true, 'limpieza E2E');
    }
    if (fixture.seriesId != null) {
      execute(db, `DELETE FROM series_documentales
WHERE Id_Series=${fixture.seriesId}
 AND Ra_registro_instrumento_archivistico_id_instrumento=${fixture.instrumentId}
 AND Nombre_Serie=${sqlLiteral(fixture.marker)}`);
    }
    if (fixture.instrumentId != null) {
      execute(db, `DELETE FROM ra_registro_instrumento_archivistico
WHERE id_instrumento=${fixture.instrumentId}
 AND nombre_instrumento=${sqlLiteral(fixture.marker)}`);
    }
    const fixtureSeriesRemaining = fixture.seriesId == null ? 0 : Number(queryRows(db, `SELECT COUNT(*) FROM series_documentales WHERE Id_Series=${fixture.seriesId}`)[0]?.[0] || 0);
    const fixtureInstrumentRemaining = fixture.instrumentId == null ? 0 : Number(queryRows(db, `SELECT COUNT(*) FROM ra_registro_instrumento_archivistico WHERE id_instrumento=${fixture.instrumentId}`)[0]?.[0] || 0);
    evidence.fixtureCleanup = {
      marker: fixture.marker,
      instrumentId: fixture.instrumentId,
      seriesId: fixture.seriesId,
      remainingRows: fixtureSeriesRemaining + fixtureInstrumentRemaining
    };
    if (fixture.instrumentId != null || fixture.seriesId != null) {
      assert.equal(fixtureSeriesRemaining, 0, 'limpieza exacta de serie fixture');
      assert.equal(fixtureInstrumentRemaining, 0, 'limpieza exacta de instrumento fixture');
    }
    evidence.cleanup = evidence.cleanup && fixtureSeriesRemaining === 0 && fixtureInstrumentRemaining === 0;
    const reportDir = path.resolve(coreRoot, 'Tools/e2e-agent/reports/scrum-424-expediente-dependencies-live');
    fs.mkdirSync(reportDir, { recursive: true });
    fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(evidence, null, 2));
  }
});
