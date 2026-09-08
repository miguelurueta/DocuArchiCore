const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM326_LIVE_E2E === '1';
const RUN_CONCURRENCY = RUN_LIVE && process.env.SCRUM326_RUN_CONCURRENCY_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB_ENV = Boolean(process.env.SCRUM326_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) continue;
    const parsed = JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
    const value = parsed?.ConnectionStrings?.[`MySqlConnection_${alias}`];
    if (value) return value;
  }
  return '';
}

function stripJsonComments(text) {
  return text
    .split(/\r?\n/)
    .map((line) => line.replace(/\s+\/\/.*$/, ''))
    .join('\n');
}

function query(sql) {
  return execFileSync(
    'powershell.exe',
    [
      '-NoProfile',
      '-ExecutionPolicy',
      'Bypass',
      '-File',
      path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
    ],
    {
      input: sql,
      encoding: 'utf8',
      env: {
        ...process.env,
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM326_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM326_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function rows(sql) {
  const output = query(sql);
  if (!output) return [];
  return output.split(/\r?\n/).filter(Boolean).map((line) => line.split('\t'));
}

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
}

function sqlNumberList(values) {
  const ids = Array.from(new Set(values.map((value) => Number(value)).filter((value) => Number.isInteger(value) && value > 0)));
  return ids.length ? ids.join(',') : '';
}

function percentile(values, p) {
  const sorted = values.filter((value) => Number.isFinite(value)).sort((a, b) => a - b);
  if (sorted.length === 0) return 0;

  const rank = Math.ceil((p / 100) * sorted.length) - 1;
  return sorted[Math.min(sorted.length - 1, Math.max(0, rank))];
}

function summarizePerformance(results, durationMs) {
  const durations = results.map((result) => result.durationMs).filter((value) => Number.isFinite(value));
  const httpStatus = {};
  for (const result of results) {
    const key = String(result.statusCode || 0);
    httpStatus[key] = (httpStatus[key] || 0) + 1;
  }

  const sum = durations.reduce((total, value) => total + value, 0);
  return {
    totalRequests: results.length,
    durationMs,
    throughputRequestsPerSecond: durationMs > 0 ? Number((results.length / (durationMs / 1000)).toFixed(4)) : 0,
    httpStatus,
    minMs: durations.length ? Math.min(...durations) : 0,
    avgMs: durations.length ? Number((sum / durations.length).toFixed(2)) : 0,
    p50Ms: percentile(durations, 50),
    p90Ms: percentile(durations, 90),
    p95Ms: percentile(durations, 95),
    p99Ms: percentile(durations, 99),
    maxMs: durations.length ? Math.max(...durations) : 0
  };
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 60000)
  };
  return config;
}

function buildPayload() {
  const tipoPlantilla = Number(process.env.SCRUM326_ID_TIPO_PLANTILLA_RADICADO || 1);
  return {
    IdPlantilla: Number(process.env.SCRUM326_ID_PLANTILLA || 67),
    ASUNTO: process.env.SCRUM326_ASUNTO || 'Prueba',
    Remitente: {
      Nombre: process.env.SCRUM326_REMITENTE_NOMBRE || 'EMSA',
      id_Dest_Ext: Number(process.env.SCRUM326_ID_DEST_EXT || 7)
    },
    Destinatario: {
      Destinatario: process.env.SCRUM326_DESTINATARIO || 'Carolina Cruz Villareal Nunes',
      id_Remit_Dest_Int: Number(process.env.SCRUM326_ID_REMIT_DEST_INT || 136)
    },
    Tipo_tramite: {
      Descripcion: process.env.SCRUM326_TIPO_TRAMITE_DESCRIPCION || 'SOLICITUD DE AFILIACION',
      tipo_doc_entrante: Number(process.env.SCRUM326_TIPO_DOC_ENTRANTE || 302)
    },
    RE_flujo_trabajo: {
      NombreFlujo: '',
      id_tipo_flujo_workflow: 0
    },
    TipoRadicado: {
      TipoRadicacion: process.env.SCRUM326_TIPO_RADICACION || 'EXTERNA',
      IdTipoRadicado: Number(process.env.SCRUM326_ID_TIPO_RADICADO || 1)
    },
    TipoPlantillaRadicado: {
      TipoPlantillaRadicado: process.env.SCRUM326_TIPO_PLANTILLA_TEXTO || 'RADICACION',
      IdTipoPlantillaRdicado: tipoPlantilla
    },
    expedienteRelacionado: {
      Expediente: '',
      idExpediente: 0
    },
    radicadoRelacionados: [
      {
        consecutivoRelacionadohijo: '',
        idregistroradicadohijo: 0,
        idplantillahijo: 0
      }
    ],
    ANEXOS_COR: process.env.SCRUM326_ANEXOS_COR || 'NO TIENE',
    FECHALIMITERESPUESTA: process.env.SCRUM326_FECHA_LIMITE || '2026-01-01',
    numeroFolios: Number(process.env.SCRUM326_NUMERO_FOLIOS || 10),
    Campos: [
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'IDENTIFICACION_REMITENTE', Valor: process.env.SCRUM326_IDENTIFICACION_REMITENTE || '8920022106' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'GRUPOSOCIAL', Valor: process.env.SCRUM326_GRUPO_SOCIAL || 'NO APLICA' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'MEDIORECEPCION', Valor: process.env.SCRUM326_MEDIO_RECEPCION || 'CORREO CONTRATADO' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'CODIGOCLIENTE', Valor: process.env.SCRUM326_CODIGO_CLIENTE || '125487755' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'PLACA', Valor: process.env.SCRUM326_PLACA || '4555555' }
    ]
  };
}

function buildPayloadWithMarker(marker, index) {
  const payload = buildPayload();
  payload.ASUNTO = `${payload.ASUNTO} ${marker}-${index}`;
  payload.ANEXOS_COR = `${payload.ANEXOS_COR} ${marker}-${index}`;

  for (const campo of payload.Campos) {
    if (campo.NombreCampo === 'CODIGOCLIENTE') {
      campo.Valor = `${campo.Valor}-${index}`;
    }
    if (campo.NombreCampo === 'PLACA') {
      campo.Valor = `${campo.Valor}-${index}`;
    }
  }

  return payload;
}

function getData(payload) {
  return payload?.data ?? payload?.Data ?? null;
}

function findIdRadicado(data) {
  const returnData = data?.returnRegistraRadicacion ?? data?.ReturnRegistraRadicacion ?? {};
  const metadata = data?.metadataOperativa ?? data?.MetadataOperativa ?? {};
  return (
    data?.idRadicado ??
    data?.IdRadicado ??
    returnData?.idRadicado ??
    returnData?.IdRadicado ??
    metadata?.idRadicado ??
    metadata?.IdRadicado ??
    null
  );
}

function findIdRespuesta(data) {
  const metadata = data?.metadataOperativa ?? data?.MetadataOperativa ?? {};
  return (
    data?.idRespuestaRadicado ??
    data?.IdRespuestaRadicado ??
    data?.returnRegistraRadicacion?.idRespuestaRadicado ??
    data?.ReturnRegistraRadicacion?.IdRespuestaRadicado ??
    metadata?.idRespuestaRadicado ??
    metadata?.IdRespuestaRadicado ??
    null
  );
}

function collectNewRespuestaIds(beforeMaxRespuesta, marker) {
  const rowsByMarker = rows(`
    SELECT ID_RESPUESTA_RADICADO
    FROM ra_respuesta_radicado
    WHERE ID_RESPUESTA_RADICADO > ${Number(beforeMaxRespuesta || 0)}
      AND (
        COALESCE(asunto, '') LIKE '%${sqlString(marker)}%'
        OR COALESCE(Asunto, '') LIKE '%${sqlString(marker)}%'
      )
    ORDER BY ID_RESPUESTA_RADICADO
  `).map((row) => Number(row[0])).filter((value) => value > 0);

  if (rowsByMarker.length > 0) {
    return rowsByMarker;
  }

  return rows(`
    SELECT ID_RESPUESTA_RADICADO
    FROM ra_respuesta_radicado
    WHERE ID_RESPUESTA_RADICADO > ${Number(beforeMaxRespuesta || 0)}
    ORDER BY ID_RESPUESTA_RADICADO
  `).map((row) => Number(row[0])).filter((value) => value > 0);
}

function resolveLogRespuestaIdColumn() {
  const output = query(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'ra_log_respuesta_radicado'
      AND COLUMN_NAME IN ('id_respuesta', 'id_respuesta_radicado')
    ORDER BY CASE COLUMN_NAME WHEN 'id_respuesta' THEN 1 ELSE 2 END
  `);
  const column = output.split(/\r?\n/)[0]?.split('\t')[0] || '';
  assert.ok(column, 'ra_log_respuesta_radicado debe tener columna id_respuesta o id_respuesta_radicado');
  return column;
}

function resolveExistingColumn(tableName, candidates) {
  const names = candidates.map((candidate) => `'${sqlString(candidate)}'`).join(',');
  if (!names) return '';

  const output = query(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(tableName)}'
      AND COLUMN_NAME IN (${names})
    ORDER BY FIELD(COLUMN_NAME, ${names})
  `);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function resolvePlantillaTableName(idPlantilla) {
  const output = query(`
    SELECT Nombre_Plantilla_Radicado
    FROM system_plantilla_radicado
    WHERE id_Plantilla = ${Number(idPlantilla || 0)}
    LIMIT 1
  `);
  const tableName = output.split(/\r?\n/)[0]?.split('\t')[0] || '';
  return /^[A-Za-z0-9_]+$/.test(tableName) ? tableName : '';
}

function resolvePrimaryKeyColumn(tableName) {
  if (!tableName) return '';

  const output = query(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(tableName)}'
      AND COLUMN_KEY = 'PRI'
    ORDER BY ORDINAL_POSITION
    LIMIT 1
  `);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function deleteByIds(tableName, columnName, ids, cleanup) {
  const list = sqlNumberList(ids);
  if (!tableName || !columnName || !list) return;

  const count = Number(scalar(`SELECT COUNT(*) FROM ${tableName} WHERE ${columnName} IN (${list})`) || 0);
  if (count > 0) {
    query(`DELETE FROM ${tableName} WHERE ${columnName} IN (${list})`);
  }

  cleanup.push({ tableName, columnName, attemptedIds: ids.length, deletedRows: count });
}

function cleanupCreatedRecords({ payload, respuestaIds, radicadoIds }) {
  const cleanup = [];
  const logRespuestaIdColumn = resolveExistingColumn('ra_log_respuesta_radicado', ['id_respuesta', 'id_respuesta_radicado']);
  deleteByIds('ra_log_respuesta_radicado', logRespuestaIdColumn, respuestaIds, cleanup);
  deleteByIds('ra_respuesta_radicado', 'ID_RESPUESTA_RADICADO', respuestaIds, cleanup);

  deleteByIds('ra_registro_pqr', resolveExistingColumn('ra_registro_pqr', ['id_radicado_plantilla', 'id_radicado']), radicadoIds, cleanup);
  deleteByIds('ra_rad_estados_modulo_radicacion', resolveExistingColumn('ra_rad_estados_modulo_radicacion', ['id_radicado', 'id_radicado_plantilla']), radicadoIds, cleanup);
  deleteByIds('ra_entr_relacion_radicados', resolveExistingColumn('ra_entr_relacion_radicados', ['id_radicado_plantilla', 'ID_RADICADO_PLANTILLA_PADRE']), radicadoIds, cleanup);
  deleteByIds('ra_registro_general_radicacion', resolveExistingColumn('ra_registro_general_radicacion', ['id_radicado_plantilla', 'id_radicado']), radicadoIds, cleanup);

  const plantillaTable = resolvePlantillaTableName(payload.IdPlantilla);
  const plantillaPk = resolvePrimaryKeyColumn(plantillaTable);
  deleteByIds(plantillaTable, plantillaPk, radicadoIds, cleanup);

  return cleanup;
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-326-modulo-registro-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-326 E2E live exige API, DB, JWT y payload real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM326_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB_ENV) missing.push('SCRUM326_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
});

test('SCRUM-326 E2E live registrar entrante no falla por ModuloRegistro Q07', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM326_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const payload = buildPayload();
  const beforeMaxRespuesta = Number(scalar('SELECT COALESCE(MAX(ID_RESPUESTA_RADICADO), 0) FROM ra_respuesta_radicado'));
  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1'),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: payload
  });

  const body = response.data || {};
  const text = JSON.stringify(body);
  assert.equal(text.includes('ModuloRegistro invalido para radicacion'), false, text);
  assert.equal(text.includes('RAD_TXN_Q07'), false, text);
  assert.ok(response.statusCode < 500, `la API no debe retornar 5xx: ${text}`);

  const data = getData(body);
  const idRespuestaFromPayload = findIdRespuesta(data);
  const idRespuesta = Number(idRespuestaFromPayload || scalar(`
    SELECT COALESCE(MAX(ID_RESPUESTA_RADICADO), 0)
    FROM ra_respuesta_radicado
    WHERE ID_RESPUESTA_RADICADO > ${beforeMaxRespuesta}
  `));

  let moduloRegistro = '';
  let cleanup = [];
  if (body.success === true && idRespuesta > 0) {
    const logRespuestaIdColumn = resolveLogRespuestaIdColumn();
    moduloRegistro = scalar(`
      SELECT COALESCE(MAX(MODULO_REGISTRO), '')
      FROM ra_log_respuesta_radicado
      WHERE ${logRespuestaIdColumn} = ${idRespuesta}
    `);
    assert.equal(moduloRegistro, 'RADICACION');
  }

  if (body.success === true) {
    cleanup = cleanupCreatedRecords({
      payload,
      respuestaIds: idRespuesta > 0 ? [idRespuesta] : [],
      radicadoIds: [Number(findIdRadicado(data) || 0)]
    });
  }

  const evidence = {
    issueKey: 'SCRUM-326',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    request: {
      idPlantilla: payload.IdPlantilla,
      tipoPlantillaRadicado: payload.TipoPlantillaRadicado.IdTipoPlantillaRdicado,
      tipoDocEntrante: payload.Tipo_tramite.tipo_doc_entrante,
      remitente: payload.Remitente.id_Dest_Ext,
      destinatario: payload.Destinatario.id_Remit_Dest_Int
    },
    response: {
      statusCode: response.statusCode,
      success: body.success,
      message: body.message ?? body.Message,
      idRespuestaRadicado: idRespuesta || null,
      moduloRegistro
    },
    cleanup
  };
  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');

  if (body.success !== true) {
    const message = body.message ?? body.Message ?? text;
    assert.match(
      `${message} ${text}`,
      /validacion|validaci[oó]n|requerido|configur|workflow|usuario|Unknown column 'Id_Actvidad'/i,
      `fallo no exitoso debe ser controlado/pre-Q07 y no ModuloRegistro: ${text}`
    );
  }
});

test('SCRUM-326 E2E live concurrencia registrar entrante con cleanup acotado', { skip: RUN_CONCURRENCY && HAS_DB_ENV ? false : 'set RUN_SCRUM326_LIVE_E2E=1, SCRUM326_RUN_CONCURRENCY_E2E=1 y DB real para ejecutar' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const concurrency = Math.max(2, Number(process.env.SCRUM326_CONCURRENCY || 3));
  const marker = `SCRUM-326-CONC-${Date.now()}`;
  const beforeMaxRespuesta = Number(scalar('SELECT COALESCE(MAX(ID_RESPUESTA_RADICADO), 0) FROM ra_respuesta_radicado'));
  const payloads = Array.from({ length: concurrency }, (_, index) => buildPayloadWithMarker(marker, index + 1));

  const started = Date.now();
  const results = await Promise.all(payloads.map(async (payload, index) => {
    const requestStarted = Date.now();
    const response = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1'),
      headers: {
        Authorization: `Bearer ${loginResult.token}`,
        Accept: 'application/json',
        'Content-Type': 'application/json'
      },
      data: payload
    });

    const body = response.data || {};
    const text = JSON.stringify(body);
    assert.equal(text.includes('ModuloRegistro invalido para radicacion'), false, text);
    assert.equal(text.includes('RAD_TXN_Q07'), false, text);
    assert.ok(response.statusCode < 500, `la API no debe retornar 5xx: ${text}`);

    return {
      index: index + 1,
      statusCode: response.statusCode,
      success: body.success,
      message: body.message ?? body.Message,
      durationMs: Date.now() - requestStarted,
      text,
      idRadicado: Number(findIdRadicado(getData(body)) || 0),
      idRespuestaRadicado: Number(findIdRespuesta(getData(body)) || 0)
    };
  }));

  const responseIds = results.map((result) => result.idRespuestaRadicado).filter((value) => value > 0);
  const radicadoIds = results.map((result) => result.idRadicado).filter((value) => value > 0);
  const discoveredResponseIds = responseIds.length > 0 ? responseIds : collectNewRespuestaIds(beforeMaxRespuesta, marker);
  const cleanup = cleanupCreatedRecords({
    payload: payloads[0],
    respuestaIds: discoveredResponseIds,
    radicadoIds
  });

  const unexpectedFailures = results.filter((result) => {
    if (result.success === true) return false;
    return !/validacion|validaci[oó]n|requerido|configur|workflow|usuario|Unknown column 'Id_Actvidad'/i.test(`${result.message} ${result.text}`);
  });
  assert.deepEqual(unexpectedFailures, [], `fallos no exitosos deben ser controlados/pre-Q07: ${JSON.stringify(unexpectedFailures)}`);

  const durationMs = Date.now() - started;
  const evidence = {
    issueKey: 'SCRUM-326',
    scenario: 'concurrency-live-cleanup',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    marker,
    concurrency,
    durationMs,
    performance: summarizePerformance(results, durationMs),
    beforeMaxRespuesta,
    created: {
      idRespuestaRadicado: discoveredResponseIds,
      idRadicado: radicadoIds
    },
    cleanup,
    results: results.map(({ text, ...result }) => result)
  };
  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de concurrencia real');
});
