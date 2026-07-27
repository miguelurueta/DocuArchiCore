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
const RUN_LIVE = process.env.RUN_SCRUM350_LIVE_E2E === '1' || process.env.RUN_CONSULTA_PREVIA_ESTRUCTURA_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM350_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const ID_PLANTILLA = Number(process.env.CONSULTA_PREVIA_ID_PLANTILLA || 0);
const TIPO = process.env.CONSULTA_PREVIA_TIPO || 'entrante';
const reportDir = path.resolve(__dirname, '..', 'reports', 'consulta-previa-radicado-estructura');
const CAMPOS_FIJOS_ESPERADOS = [
  'radicado',
  'codigoBarras',
  'fechaRadicacion',
  'remitente',
  'destinatario',
  'cargoDestinatario',
  'areaDestinatario',
  'asunto',
  'expedienteRelacionado',
  'descripcionTramite'
];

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM350_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM350_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  const filePath = path.join(reportDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(filePath, JSON.stringify(evidence, null, 2));
  return filePath;
}

function discoverPlantillaEstructura() {
  if (ID_PLANTILLA > 0) {
    return {
      idPlantilla: ID_PLANTILLA,
      source: 'CONSULTA_PREVIA_ID_PLANTILLA'
    };
  }

  const candidates = rows(`
    SELECT
      System_Plantilla_Radicado_id_Plantilla,
      COUNT(*) AS CamposConfigurados,
      SUM(CASE WHEN COALESCE(Estado_Campo, 0) = 1 THEN 1 ELSE 0 END) AS CamposVisibles
    FROM detalle_plantilla_radicado
    WHERE System_Plantilla_Radicado_id_Plantilla IS NOT NULL
      AND Campo_Plantilla IS NOT NULL
      AND Campo_Plantilla <> ''
    GROUP BY System_Plantilla_Radicado_id_Plantilla
    HAVING CamposConfigurados > 0
    ORDER BY CamposVisibles DESC, CamposConfigurados DESC, System_Plantilla_Radicado_id_Plantilla DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir una plantilla radicacion con campos en detalle_plantilla_radicado');
  const [idPlantilla, camposConfigurados, camposVisibles] = candidates[0];

  return {
    idPlantilla: Number(idPlantilla),
    camposConfigurados: Number(camposConfigurados),
    camposVisibles: Number(camposVisibles),
    source: 'detalle_plantilla_radicado'
  };
}

function assertNoLegacyArtifacts(payload) {
  const text = JSON.stringify(payload);
  for (const forbidden of ['GridView', 'UpdatePanel', 'Hidden', 'Button_', 'REE_', 'FindControl', '__doPostBack']) {
    assert.equal(text.includes(forbidden), false, `payload no debe contener ${forbidden}`);
  }
  assert.equal(/<\s*(table|div|input|select|span)\b/i.test(text), false, 'payload no debe contener HTML WebForms');
  assert.equal(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\b/i.test(text), false, 'payload no debe exponer SQL');
  assert.equal(/[A-Za-z]:\\/.test(text), false, 'payload no debe exponer rutas fisicas Windows');
  assert.equal(/connection\s*string|password|bearer\s+[A-Za-z0-9._-]+/i.test(text), false, 'payload no debe exponer secretos');
}

function campoEvidence(campo) {
  return {
    nombreCampo: firstValue(campo, ['nombreCampo', 'NombreCampo']),
    nombreCanonico: firstValue(campo, ['nombreCanonico', 'NombreCanonico']),
    etiqueta: firstValue(campo, ['etiqueta', 'Etiqueta']),
    tipoDato: firstValue(campo, ['tipoDato', 'TipoDato']),
    operador: firstValue(campo, ['operador', 'Operador']),
    visible: firstValue(campo, ['visible', 'Visible']),
    requerido: firstValue(campo, ['requerido', 'Requerido']),
    permiteRango: firstValue(campo, ['permiteRango', 'PermiteRango']),
    esFijo: firstValue(campo, ['esFijo', 'EsFijo']),
    origen: firstValue(campo, ['origen', 'Origen']),
    orden: firstValue(campo, ['orden', 'Orden']),
    longitudMaxima: firstValue(campo, ['longitudMaxima', 'LongitudMaxima'])
  };
}

test('SCRUM-350 E2E live consulta estructura de campos de radicacion', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM350_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM350_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const config = loadLiveConfig();
  const scenario = discoverPlantillaEstructura();
  const endpoint = `/api/radicacion/consulta-previa/plantillas/${scenario.idPlantilla}/estructura?tipo=${encodeURIComponent(TIPO)}`;
  const httpClient = createHttpClient(config);
  const auth = await login(config, httpClient);
  const client = createHttpClient({ ...config, token: auth.token });

  const response = await client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, endpoint),
    headers: {
      Authorization: `Bearer ${auth.token}`,
      Accept: 'application/json'
    }
  });
  const payload = response.data;
  const data = getData(payload);

  assert.equal(response.statusCode, 200);
  assert.equal(getSuccess(payload), true);
  assert.ok(data, 'data debe existir');
  assert.equal(Number(firstValue(data, ['idPlantilla', 'IdPlantilla'])), scenario.idPlantilla);
  assert.equal(String(firstValue(data, ['tipo', 'Tipo'])).toLowerCase(), TIPO.toLowerCase());

  const campos = firstValue(data, ['campos', 'Campos']);
  assert.ok(Array.isArray(campos), 'campos debe ser array');
  assert.ok(campos.length > 0, 'plantilla live debe tener campos configurados');
  if (scenario.camposVisibles != null) {
    assert.ok(campos.length >= scenario.camposVisibles, 'API debe retornar campos visibles de DB mas campos fijos');
  }

  for (const campo of campos) {
    assert.ok(firstValue(campo, ['nombreCanonico', 'NombreCanonico']), 'campo debe tener nombreCanonico');
    assert.ok(firstValue(campo, ['etiqueta', 'Etiqueta']), 'campo debe tener etiqueta');
    assert.ok(firstValue(campo, ['tipoDato', 'TipoDato']), 'campo debe tener tipoDato');
    assert.ok(firstValue(campo, ['operador', 'Operador']), 'campo debe tener operador');
    assert.notEqual(firstValue(campo, ['visible', 'Visible']), undefined, 'campo debe tener visible');
    assert.notEqual(firstValue(campo, ['requerido', 'Requerido']), undefined, 'campo debe tener requerido');
    assert.notEqual(firstValue(campo, ['permiteRango', 'PermiteRango']), undefined, 'campo debe tener permiteRango');
    assert.notEqual(firstValue(campo, ['esFijo', 'EsFijo']), undefined, 'campo debe indicar esFijo');
    assert.ok(firstValue(campo, ['origen', 'Origen']), 'campo debe indicar origen');
  }

  const camposDetalle = campos.map(campoEvidence);
  const nombresCanonicos = camposDetalle.map((campo) => campo.nombreCanonico);
  assert.equal(new Set(nombresCanonicos).size, nombresCanonicos.length, 'nombresCanonicos debe traer datos unicos');
  assert.ok(camposDetalle.some((campo) => campo.etiqueta && campo.tipoDato), 'debe traer metadata consumible por UI');
  for (const fijo of CAMPOS_FIJOS_ESPERADOS) {
    assert.ok(camposDetalle.some((campo) => campo.nombreCanonico === fijo && campo.esFijo === true && campo.origen === 'constante'), `debe traer campo fijo ${fijo}`);
  }

  assertNoLegacyArtifacts(payload);

  const invalidId = await client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/consulta-previa/plantillas/0/estructura?tipo=${encodeURIComponent(TIPO)}`),
    headers: {
      Authorization: `Bearer ${auth.token}`,
      Accept: 'application/json'
    }
  });
  const invalidTipo = await client.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/radicacion/consulta-previa/plantillas/${scenario.idPlantilla}/estructura?tipo=invalido`),
    headers: {
      Authorization: `Bearer ${auth.token}`,
      Accept: 'application/json'
    }
  });
  const noTokenClient = createHttpClient(config);
  const noToken = await noTokenClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, endpoint),
    headers: {
      Accept: 'application/json'
    }
  });

  assert.equal(invalidId.statusCode, 400);
  assert.equal(invalidTipo.statusCode, 400);
  assert.equal(noToken.statusCode, 401);

  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-350',
    endpoint,
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: auth.statusCode,
      durationMs: auth.durationMs
    },
    discovery: scenario,
    idPlantilla: scenario.idPlantilla,
    tipo: TIPO,
    statusCode: response.statusCode,
    success: true,
    cantidadCampos: campos.length,
    cantidadCamposFijos: camposDetalle.filter((campo) => campo.esFijo === true).length,
    cantidadCamposPlantilla: camposDetalle.filter((campo) => campo.origen === 'plantilla').length,
    nombresCanonicos,
    campos: camposDetalle,
    requestId: firstValue(firstValue(payload, ['meta', 'Meta']), ['requestId', 'RequestId']),
    resultadoValidacionesNegativas: [
      { escenario: 'idPlantilla <= 0', statusCode: invalidId.statusCode },
      { escenario: 'tipo invalido', statusCode: invalidTipo.statusCode },
      { escenario: 'sin token', statusCode: noToken.statusCode }
    ]
  });
  t.diagnostic(`SCRUM-350 evidence: ${evidencePath}`);
  t.diagnostic(`SCRUM-350 plantilla=${scenario.idPlantilla}, campos=${campos.length}, source=${scenario.source}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
