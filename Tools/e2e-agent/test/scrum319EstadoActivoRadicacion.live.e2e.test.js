const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM319_ESTADO_ACTIVO_LIVE_E2E === '1';
const repoRoot = path.resolve(__dirname, '..', '..', '..');

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  return config;
}

async function callEstadoActivo(config, httpClient, token) {
  return await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, '/api/radicacion/pendientes/estado-activo'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

function getData(payload) {
  return payload?.data ?? payload?.Data ?? null;
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function decodeClaims(token) {
  return JSON.parse(Buffer.from(String(token).split('.')[1].replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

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
  assert.ok(connection, 'conexion MySQL real requerida para certificar estado-activo contra BD');
  const output = execFileSync('powershell.exe', [
    '-NoProfile',
    '-ExecutionPolicy',
    'Bypass',
    '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function mapTipoPlantillaTramite(tipoPlantillaRadicado) {
  if (Number(tipoPlantillaRadicado) === 1) return 'RADICACION ENTRANTE';
  if (Number(tipoPlantillaRadicado) === 2) return 'RADICACION SALIENTE';
  return null;
}

function certifyTipoPlantillaTramiteFromDatabase(token, idEstadoRadicado) {
  const id = Number(idEstadoRadicado);
  assert.ok(Number.isInteger(id) && id > 0, 'idEstadoRadicado activo requerido para certificacion BD');
  const claims = decodeClaims(token);
  const alias = first(claims, ['defaulalias']);
  const rows = queryRows(connectionString(alias), `
SELECT r.tipo_plantilla_radicado,
       CASE r.tipo_plantilla_radicado
            WHEN 1 THEN 'RADICACION ENTRANTE'
            WHEN 2 THEN 'RADICACION SALIENTE'
            ELSE NULL
       END AS tipo_plantilla_tramite,
       tde.tipo_tramite
FROM ra_rad_estados_modulo_radicacion r
LEFT JOIN tipo_doc_entrante tde
       ON tde.id_Tipo_Doc_Entrante = r.tipo_doc_entrante_id_Tipo_Doc_Entrante
WHERE r.id_estado_radicado = ${id}
  AND r.estado = 0
LIMIT 1`);
  const row = rows[0];
  assert.ok(row, 'estado activo devuelto por API debe existir activo en BD');
  return {
    idEstadoRadicado: id,
    tipoPlantillaRadicado: row[0] === 'NULL' ? null : Number(row[0]),
    tipoPlantillaTramite: row[1] === 'NULL' ? null : row[1],
    idTipoTramite: row[2] === 'NULL' ? null : Number(row[2])
  };
}

function summarizeResponse(response) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  const errors = payload?.errors ?? payload?.Errors ?? [];
  return {
    name: 'GET-estado-activo-radicacion',
    status: response.statusCode >= 200 && response.statusCode < 300 && payload?.success === true ? 'passed' : 'failed',
    httpStatus: response.statusCode,
    success: payload?.success,
    requestId: meta.requestId ?? meta.RequestId,
    metaStatus: meta.status ?? meta.Status,
    tieneActivoEstado0: data?.tieneActivoEstado0 ?? data?.TieneActivoEstado0,
    idEstadoRadicado: data?.idEstadoRadicado ?? data?.IdEstadoRadicado,
    idRadicado: data?.idRadicado ?? data?.IdRadicado,
    consecutivoRadicado: data?.consecutivoRadicado ?? data?.ConsecutivoRadicado,
    idTareaWorkflow: data?.idTareaWorkflow ?? data?.IdTareaWorkflow,
    estadoActual: data?.estadoActual ?? data?.EstadoActual,
    tramite: data?.tramite ?? data?.Tramite,
    remitente: data?.remitente ?? data?.Remitente,
    plantillaId: data?.plantillaId ?? data?.PlantillaId,
    tipoPlantillaId: data?.tipoPlantillaId ?? data?.TipoPlantillaId,
    requiereGestionDocumental: data?.requiereGestionDocumental ?? data?.RequiereGestionDocumental,
    tieneTramiteDocumentalActivoEstado0:
      data?.tieneTramiteDocumentalActivoEstado0 ?? data?.TieneTramiteDocumentalActivoEstado0,
    destinoPostRegistro: data?.destinoPostRegistro ?? data?.DestinoPostRegistro,
    contextoDocumental: data?.contextoDocumental ?? data?.ContextoDocumental ?? null,
    idTipoTramite:
      data?.contextoDocumental?.idTipoTramite ??
      data?.ContextoDocumental?.IdTipoTramite ??
      null,
    tipoPlantillaTramite:
      data?.contextoDocumental?.tipoPlantillaTramite ??
      data?.ContextoDocumental?.TipoPlantillaTramite ??
      null,
    errorCode: errors?.[0]?.code ?? errors?.[0]?.Code ?? null,
    errorMessage: errors?.[0]?.message ?? errors?.[0]?.Message ?? null,
    rawPayload: JSON.stringify(payload).slice(0, 1600)
  };
}

function assertEstadoActivoContract(check) {
  assert.equal(check.status, 'passed', `endpoint debe retornar AppResponses success. Evidencia: ${JSON.stringify(check)}`);
  assert.equal(typeof check.tieneActivoEstado0, 'boolean', 'tieneActivoEstado0 debe ser boolean');
  assert.equal(typeof check.requiereGestionDocumental, 'boolean', 'requiereGestionDocumental debe ser boolean');
  assert.equal(
    typeof check.tieneTramiteDocumentalActivoEstado0,
    'boolean',
    'tieneTramiteDocumentalActivoEstado0 debe ser boolean'
  );
  assert.ok(['documentos', 'resumen'].includes(check.destinoPostRegistro), 'destinoPostRegistro debe ser documentos o resumen');
  assert.ok(check.requestId, 'meta.requestId debe existir');

  if (check.tieneActivoEstado0) {
    assert.equal(check.estadoActual, 0, 'activo encontrado debe tener estadoActual=0');
    assert.ok(check.idEstadoRadicado, 'activo encontrado debe incluir idEstadoRadicado');
    assert.equal(check.destinoPostRegistro, 'documentos', 'activo encontrado debe navegar a documentos');
    assert.equal(check.tieneTramiteDocumentalActivoEstado0, true, 'activo encontrado debe habilitar documentos');
    assert.ok(Number(check.idTipoTramite) > 0, 'activo encontrado debe incluir ContextoDocumental.IdTipoTramite');
    assert.ok(
      ['RADICACION ENTRANTE', 'RADICACION SALIENTE'].includes(check.tipoPlantillaTramite),
      'activo encontrado debe incluir ContextoDocumental.TipoPlantillaTramite canonico'
    );
  } else {
    assert.equal(check.destinoPostRegistro, 'resumen', 'sin activo debe iniciar en resumen');
    assert.equal(check.tieneTramiteDocumentalActivoEstado0, false, 'sin activo no debe habilitar documentos');
  }
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-319-estado-activo-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-319 E2E live estado activo radicacion', { skip: RUN_LIVE ? false : 'set RUN_SCRUM319_ESTADO_ACTIVO_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const response = await callEstadoActivo(config, httpClient, loginResult.token);
  const check = summarizeResponse(response);
  const dbCertification = check.tieneActivoEstado0
    ? certifyTipoPlantillaTramiteFromDatabase(loginResult.token, check.idEstadoRadicado)
    : null;
  const evidence = {
    issueKey: 'SCRUM-319',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    checks: [check],
    dbCertification
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
  assertEstadoActivoContract(check);
  if (dbCertification) {
    assert.equal(
      check.tipoPlantillaTramite,
      mapTipoPlantillaTramite(dbCertification.tipoPlantillaRadicado),
      'TipoPlantillaTramite debe corresponder a ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado'
    );
    assert.equal(
      Number(check.idTipoTramite),
      dbCertification.idTipoTramite,
      'IdTipoTramite debe corresponder a tipo_doc_entrante.tipo_tramite'
    );
  }
});
