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
const RUN_LIVE = process.env.RUN_CONSULTA_PREVIA_DETALLE_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.CONSULTA_PREVIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const reportDir = path.resolve(__dirname, '..', 'reports', 'consulta-previa-radicado-detalle');

function readAppSettings(fileName) {
  const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
  if (!fs.existsSync(filePath)) return null;
  return fs.readFileSync(filePath, 'utf8');
}

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const text = readAppSettings(fileName);
    const match = text?.match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.CONSULTA_PREVIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.CONSULTA_PREVIA_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function rows(sql) {
  const output = query(sql);
  if (!output) return [];
  return output.split(/\r?\n/).map((line) => line.split('\t'));
}

function firstValue(object, names) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? object[key] : undefined;
}

function getData(payload) {
  return firstValue(payload, ['data', 'Data']) ?? null;
}

function getSuccess(payload) {
  return firstValue(payload, ['success', 'Success']);
}

function getArray(object, names) {
  const value = firstValue(object, names);
  return Array.isArray(value) ? value : [];
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.CONSULTA_PREVIA_BASE_URL || process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 60000)
  };
  return config;
}

function discoverScenario() {
  const configuredRadicado = process.env.CONSULTA_PREVIA_DETALLE_RADICADO;
  const configuredId = Number(process.env.CONSULTA_PREVIA_ID_PLANTILLA || 0);
  if (configuredRadicado && configuredId > 0) {
    return {
      radicado: configuredRadicado,
      idPlantilla: configuredId,
      tipo: process.env.CONSULTA_PREVIA_TIPO || 'entrante',
      source: 'env'
    };
  }

  const candidates = rows(`
    SELECT
      r.Consecutivo_Rad,
      r.System_Plantilla_Radicado_id_Plantilla,
      CASE WHEN r.Tipo_radicado_plantilla = 2 THEN 'saliente' ELSE 'entrante' END AS tipo,
      r.id_Radicado,
      COUNT(d.id_detalle_plantilla_radicado) AS camposVisibles
    FROM rad_gestion r
    INNER JOIN detalle_plantilla_radicado d
      ON d.System_Plantilla_Radicado_id_Plantilla = r.System_Plantilla_Radicado_id_Plantilla
    WHERE r.System_Plantilla_Radicado_id_Plantilla IS NOT NULL
      AND r.Consecutivo_Rad IS NOT NULL
      AND r.Consecutivo_Rad <> ''
      AND COALESCE(d.Estado_Campo, 0) = 1
    GROUP BY r.Consecutivo_Rad, r.System_Plantilla_Radicado_id_Plantilla, CASE WHEN r.Tipo_radicado_plantilla = 2 THEN 'saliente' ELSE 'entrante' END, r.id_Radicado
    HAVING camposVisibles > 0
    ORDER BY r.id_Radicado DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir un radicado real con plantilla y campos visibles');
  const [radicado, idPlantilla, tipo, idRadicado, camposVisibles] = candidates[0];
  return {
    radicado,
    idPlantilla: Number(idPlantilla),
    tipo: tipo || 'entrante',
    idRadicado: Number(idRadicado),
    camposVisibles: Number(camposVisibles),
    source: 'rad_gestion + detalle_plantilla_radicado'
  };
}

function discoverHiddenField(scenario) {
  const hidden = rows(`
    SELECT Campo_Plantilla
    FROM detalle_plantilla_radicado
    WHERE System_Plantilla_Radicado_id_Plantilla = ${Number(scenario.idPlantilla)}
      AND COALESCE(Estado_Campo, 0) = 0
      AND Campo_Plantilla IS NOT NULL
      AND Campo_Plantilla <> ''
    ORDER BY Orden_Campo ASC, id_detalle_plantilla_radicado ASC
    LIMIT 1
  `);

  return hidden[0]?.[0] || null;
}

async function getDetalle(config, client, token, scenario, extra = {}) {
  const query = new URLSearchParams({
    idPlantilla: String(extra.idPlantilla ?? scenario.idPlantilla),
    tipo: String(extra.tipo ?? scenario.tipo)
  });
  return client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/consulta-previa/${encodeURIComponent(extra.radicado ?? scenario.radicado)}/detalle?${query}`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      ...(extra.headers || {})
    }
  });
}

function assertNoLegacyArtifacts(payload) {
  const text = JSON.stringify(payload);
  for (const forbidden of ['GridView', 'UpdatePanel', 'Hidden', 'FindControl', '__doPostBack', 'GridviewScrollItem_line_cort_tr_flex', 'prevent_scrol']) {
    assert.equal(text.includes(forbidden), false, `payload no debe contener ${forbidden}`);
  }
  assert.equal(/<\s*(table|div|input|select|span)\b/i.test(text), false, 'payload no debe contener HTML WebForms');
  assert.equal(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\b/i.test(text), false, 'payload no debe exponer SQL');
  assert.equal(/[A-Za-z]:\\/.test(text), false, 'payload no debe exponer rutas fisicas Windows');
  assert.equal(/connection\s*string|password|bearer\s+[A-Za-z0-9._-]+/i.test(text), false, 'payload no debe exponer secretos');
}

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  const filePath = path.join(reportDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(filePath, JSON.stringify(evidence, null, 2));
  return filePath;
}

test('SCRUM-352 E2E live detalle vertical de radicado consulta previa', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_CONSULTA_PREVIA_DETALLE_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('CONSULTA_PREVIA_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const config = loadLiveConfig();
  const scenario = discoverScenario();
  const hiddenField = discoverHiddenField(scenario);
  const httpClient = createHttpClient(config);
  const auth = await login(config, httpClient);
  const client = createHttpClient({ ...config, token: auth.token });
  const validacionesNegativas = [];

  const response = await getDetalle(config, client, auth.token, scenario);
  assert.equal(response.statusCode, 200);
  assert.equal(getSuccess(response.data), true);
  assertNoLegacyArtifacts(response.data);

  const detalle = getData(response.data);
  const campos = getArray(detalle, ['campos', 'Campos']);
  const acciones = firstValue(detalle, ['accionesDisponibles', 'AccionesDisponibles']);
  const meta = firstValue(response.data, ['meta', 'Meta']) ?? {};
  assert.equal(String(firstValue(detalle, ['radicado', 'Radicado'])), scenario.radicado);
  assert.equal(Number(firstValue(detalle, ['idPlantilla', 'IdPlantilla'])), scenario.idPlantilla);
  assert.equal(String(firstValue(detalle, ['tipo', 'Tipo'])).toLowerCase(), scenario.tipo.toLowerCase());
  assert.ok(campos.length > 0, 'detalle debe retornar campos visibles reales');
  assert.ok(acciones && typeof acciones === 'object', 'detalle debe retornar accionesDisponibles');
  assert.ok(firstValue(detalle, ['requestId', 'RequestId']), 'detalle debe incluir requestId en data');
  assert.ok(firstValue(meta, ['requestId', 'RequestId']), 'detalle debe incluir requestId en meta');

  const destacados = campos.filter((campo) => firstValue(campo, ['destacado', 'Destacado']) === true);
  assert.ok(destacados.length > 0, 'debe existir al menos un campo destacado cuando hay datos reales');
  assert.equal(campos.some((campo) => firstValue(campo, ['visible', 'Visible']) !== true), false, 'campos[] solo debe contener visibles');
  assert.equal(campos.some((campo) => String(firstValue(campo, ['nombreCampo', 'NombreCampo'])) === hiddenField), false, 'campo oculto de plantilla no debe aparecer');

  const noExiste = await getDetalle(config, client, auth.token, scenario, { radicado: `SCRUM352-NO-EXISTE-${Date.now()}` });
  assert.equal(noExiste.statusCode, 404);
  assert.equal(getSuccess(noExiste.data), false);
  assertNoLegacyArtifacts(noExiste.data);
  validacionesNegativas.push({ escenario: 'radicado inexistente', statusCode: noExiste.statusCode });

  const idPlantillaInvalido = await getDetalle(config, client, auth.token, scenario, { idPlantilla: 0 });
  assert.equal(idPlantillaInvalido.statusCode, 400);
  validacionesNegativas.push({ escenario: 'idPlantilla invalido', statusCode: idPlantillaInvalido.statusCode });

  const tipoInvalido = await getDetalle(config, client, auth.token, scenario, { tipo: 'interno' });
  assert.equal(tipoInvalido.statusCode, 400);
  validacionesNegativas.push({ escenario: 'tipo invalido', statusCode: tipoInvalido.statusCode });

  const noTokenClient = createHttpClient(config);
  const query = new URLSearchParams({ idPlantilla: String(scenario.idPlantilla), tipo: scenario.tipo });
  const sinToken = await noTokenClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/consulta-previa/${encodeURIComponent(scenario.radicado)}/detalle?${query}`),
    headers: { Accept: 'application/json' }
  });
  assert.equal(sinToken.statusCode, 401);
  validacionesNegativas.push({ escenario: 'sin token', statusCode: sinToken.statusCode });

  if (process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS) {
    const sinDefaultAlias = await getDetalle(config, client, process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS, scenario);
    assert.equal(sinDefaultAlias.statusCode, 400);
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: sinDefaultAlias.statusCode });
  } else {
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: 'bloqueado_sin_jwt_fixture' });
  }

  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-352',
    endpoint: '/api/radicacion/consulta-previa/{radicado}/detalle',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    discovery: scenario,
    radicado: scenario.radicado,
    idPlantilla: scenario.idPlantilla,
    tipo: scenario.tipo,
    statusCode: response.statusCode,
    success: true,
    camposCount: campos.length,
    destacadosCount: destacados.length,
    hiddenFieldChecked: hiddenField,
    accionesDisponibles: acciones,
    requestId: firstValue(meta, ['requestId', 'RequestId']),
    resultadoValidacionesNegativas: validacionesNegativas
  });

  t.diagnostic(`SCRUM-352 evidence: ${evidencePath}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
