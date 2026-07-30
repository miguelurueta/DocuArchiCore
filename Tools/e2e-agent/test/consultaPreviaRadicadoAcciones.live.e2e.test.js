const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_CONSULTA_PREVIA_ACCIONES_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.CONSULTA_PREVIA_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const reportDir = path.resolve(__dirname, '..', 'reports', 'consulta-previa-radicado-acciones');

function readAppSettings(fileName) {
  const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
  if (!fs.existsSync(filePath)) return null;
  return fs.readFileSync(filePath, 'utf8');
}

function readSetting(name, fallback = '') {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const text = readAppSettings(fileName);
    const match = text?.match(new RegExp(`"${name}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return fallback;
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

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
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

function base64Url(input) {
  return Buffer.from(input)
    .toString('base64')
    .replace(/=/g, '')
    .replace(/\+/g, '-')
    .replace(/\//g, '_');
}

function signJwt(payload) {
  const header = base64Url(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = base64Url(JSON.stringify(payload));
  const key = readSetting('Key');
  assert.ok(key, 'Jwt:Key debe existir para firmar token fixture');
  const signature = crypto
    .createHmac('sha256', key)
    .update(`${header}.${body}`)
    .digest('base64')
    .replace(/=/g, '')
    .replace(/\+/g, '-')
    .replace(/\//g, '_');
  return `${header}.${body}.${signature}`;
}

async function resolveAuth(config, httpClient) {
  if (process.env.CONSULTA_PREVIA_ACCIONES_TOKEN) {
    return { token: process.env.CONSULTA_PREVIA_ACCIONES_TOKEN, statusCode: 'env-token', durationMs: 0, source: 'env' };
  }

  try {
    return { ...(await login(config, httpClient)), source: 'login' };
  } catch (error) {
    const now = Math.floor(Date.now() / 1000);
    return {
      token: signJwt({
        iss: readSetting('Issuer', 'DocuArchiCore'),
        aud: readSetting('Audience', 'DocuArchiCore.Client'),
        iat: now,
        nbf: now - 10,
        exp: now + 3600,
        defaulalias: DEFAULT_ALIAS,
        usuarioid: process.env.CONSULTA_PREVIA_ACCIONES_USUARIO_ID || '5',
        permission: [
          'ra.radicado.editar',
          'ra.consulta-previa.anexar-expediente',
          'ra.consulta-previa.relacionar-radicado'
        ]
      }),
      statusCode: error?.details?.response?.statusCode ?? 'login-fallback',
      durationMs: error?.details?.response?.durationMs ?? 0,
      source: 'signed-fixture',
      loginError: String(error?.message || error)
    };
  }
}

function discoverScenario() {
  const configuredOrigen = process.env.CONSULTA_PREVIA_ACCIONES_RADICADO_ORIGEN;
  const configuredDestino = process.env.CONSULTA_PREVIA_ACCIONES_RADICADO_DESTINO;
  if (configuredOrigen && configuredDestino) {
    return {
      radicadoOrigen: configuredOrigen,
      radicadoDestino: configuredDestino,
      source: 'env'
    };
  }

  const candidates = rows(`
    SELECT
      r1.Consecutivo_Rad,
      r1.id_Radicado,
      r1.System_Plantilla_Radicado_id_Plantilla,
      r1.id_Expediente,
      COALESCE(e.CODIGO_UNICO, r1.Expediente),
      r2.Consecutivo_Rad,
      r2.id_Radicado,
      r2.System_Plantilla_Radicado_id_Plantilla
    FROM rad_gestion r1
    INNER JOIN rad_gestion r2
      ON r2.id_Expediente = r1.id_Expediente
      AND r2.id_Radicado <> r1.id_Radicado
    LEFT JOIN expediente_archivo e
      ON e.ID_EXPEDIENTE = r1.id_Expediente
    WHERE r1.id_Expediente > 0
      AND r1.Consecutivo_Rad IS NOT NULL
      AND r2.Consecutivo_Rad IS NOT NULL
    ORDER BY r1.Fecha_Radicado DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir pareja real de radicados con expediente');
  const [radicadoOrigen, idRadicadoOrigen, idPlantillaOrigen, idExpediente, expediente, radicadoDestino, idRadicadoDestino, idPlantillaDestino] = candidates[0];
  return {
    radicadoOrigen,
    idRadicadoOrigen: Number(idRadicadoOrigen),
    idPlantillaOrigen: Number(idPlantillaOrigen),
    idExpediente: Number(idExpediente),
    expediente,
    radicadoDestino,
    idRadicadoDestino: Number(idRadicadoDestino),
    idPlantillaDestino: Number(idPlantillaDestino),
    source: 'rad_gestion + expediente_archivo'
  };
}

async function post(config, client, token, endpoint, body) {
  return client.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, endpoint),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: body
  });
}

function assertNoLegacyArtifacts(payload) {
  const text = JSON.stringify(payload);
  for (const forbidden of ['CheckBox_', 'Button_', 'Hidden_', 'FindControl', 'UpdatePanel', '__doPostBack', 'GridView']) {
    assert.equal(text.includes(forbidden), false, `payload no debe contener ${forbidden}`);
  }
  assert.equal(/<\s*(table|div|input|select|span|script)\b/i.test(text), false, 'payload no debe contener HTML WebForms');
  assert.equal(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\b/i.test(text), false, 'payload no debe exponer SQL');
  assert.equal(/[A-Za-z]:\\/.test(text), false, 'payload no debe exponer rutas fisicas Windows');
  assert.equal(/connection\s*string|password|bearer\s+[A-Za-z0-9._-]+/i.test(text), false, 'payload no debe exponer secretos');
}

function cleanupRelation(scenario) {
  query(`
    DELETE FROM ra_entr_relacion_radicados
    WHERE ID_RADICADO_GENERAL_PADRE = '${sqlString(scenario.radicadoOrigen)}'
      AND ID_RADICADO_GENERAL_HIJO = '${sqlString(scenario.radicadoDestino)}'
      AND ID_RADICADO_PLANTILLA_PADRE = ${scenario.idRadicadoOrigen}
      AND ID_RADICADO_PLANTILLA_HIJO = ${scenario.idRadicadoDestino}
  `);
}

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  const filePath = path.join(reportDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(filePath, JSON.stringify(evidence, null, 2));
  return filePath;
}

test('SCRUM-354 E2E live anexar expediente y relacionar radicados consulta previa', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_CONSULTA_PREVIA_ACCIONES_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('CONSULTA_PREVIA_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const config = loadLiveConfig();
  const scenario = discoverScenario();
  cleanupRelation(scenario);

  const httpClient = createHttpClient(config);
  const auth = await resolveAuth(config, httpClient);
  const client = createHttpClient({ ...config, token: auth.token });
  const validacionesNegativas = [];

  const anexar = await post(config, client, auth.token, '/api/radicacion/consulta-previa/anexar-expediente', {
    radicadoOrigen: scenario.radicadoOrigen,
    radicadoDestino: scenario.radicadoDestino,
    expedienteOrigen: scenario.expediente,
    modo: 'agrega',
    confirmar: false
  });

  assert.equal(anexar.statusCode, 200, `anexar response=${JSON.stringify(anexar.data)}`);
  assert.equal(getSuccess(anexar.data), true);
  assertNoLegacyArtifacts(anexar.data);
  const anexarData = getData(anexar.data);
  assert.equal(firstValue(anexarData, ['radicadoOrigen', 'RadicadoOrigen']), scenario.radicadoOrigen);
  assert.equal(firstValue(anexarData, ['radicadoDestino', 'RadicadoDestino']), scenario.radicadoDestino);
  assert.equal(firstValue(anexarData, ['aplicado', 'Aplicado']), false);
  assert.equal(firstValue(anexarData, ['requiereConfirmacion', 'RequiereConfirmacion']), true);

  const relacionDryRun = await post(config, client, auth.token, '/api/radicacion/consulta-previa/relacionar', {
    radicadoOrigen: scenario.radicadoOrigen,
    radicadoDestino: scenario.radicadoDestino,
    modo: 'agrega',
    tipoRelacion: 'relacionado',
    confirmar: false
  });
  assert.equal(relacionDryRun.statusCode, 200, `relacion dry-run response=${JSON.stringify(relacionDryRun.data)}`);
  assert.equal(getSuccess(relacionDryRun.data), true);
  assertNoLegacyArtifacts(relacionDryRun.data);

  const relacionPersistida = await post(config, client, auth.token, '/api/radicacion/consulta-previa/relacionar', {
    radicadoOrigen: scenario.radicadoOrigen,
    radicadoDestino: scenario.radicadoDestino,
    modo: 'agrega',
    tipoRelacion: 'relacionado',
    confirmar: true
  });
  assert.equal(relacionPersistida.statusCode, 200);
  assert.equal(getSuccess(relacionPersistida.data), true);

  const duplicado = await post(config, client, auth.token, '/api/radicacion/consulta-previa/relacionar', {
    radicadoOrigen: scenario.radicadoOrigen,
    radicadoDestino: scenario.radicadoDestino,
    modo: 'agrega',
    tipoRelacion: 'relacionado',
    confirmar: true
  });
  assert.equal(duplicado.statusCode, 200);
  assert.equal(getSuccess(duplicado.data), true);
  assert.equal(firstValue(getData(duplicado.data), ['duplicadoEvitado', 'DuplicadoEvitado']), true);

  const modoInvalido = await post(config, client, auth.token, '/api/radicacion/consulta-previa/relacionar', {
    radicadoOrigen: scenario.radicadoOrigen,
    radicadoDestino: scenario.radicadoDestino,
    modo: 'mergeLegacy',
    tipoRelacion: 'relacionado'
  });
  const origenNoExiste = await post(config, client, auth.token, '/api/radicacion/consulta-previa/relacionar', {
    radicadoOrigen: `SCRUM354-NO-EXISTE-${Date.now()}`,
    radicadoDestino: scenario.radicadoDestino,
    modo: 'agrega',
    tipoRelacion: 'relacionado'
  });
  const sinTokenClient = createHttpClient(config);
  const sinToken = await sinTokenClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/consulta-previa/relacionar'),
    headers: {
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: {
      radicadoOrigen: scenario.radicadoOrigen,
      radicadoDestino: scenario.radicadoDestino,
      modo: 'agrega',
      tipoRelacion: 'relacionado'
    }
  });

  assert.equal(modoInvalido.statusCode, 400);
  assert.equal(origenNoExiste.statusCode, 404);
  assert.equal(sinToken.statusCode, 401);
  assertNoLegacyArtifacts(modoInvalido.data);
  assertNoLegacyArtifacts(origenNoExiste.data);

  validacionesNegativas.push(
    { escenario: 'modo invalido', statusCode: modoInvalido.statusCode },
    { escenario: 'radicado origen inexistente', statusCode: origenNoExiste.statusCode },
    { escenario: 'sin token', statusCode: sinToken.statusCode },
    { escenario: 'duplicado controlado', statusCode: duplicado.statusCode, duplicadoEvitado: true }
  );

  if (process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS) {
    const sinDefaultAlias = await post(config, client, process.env.CONSULTA_PREVIA_TOKEN_SIN_DEFAULTALIAS, '/api/radicacion/consulta-previa/relacionar', {
      radicadoOrigen: scenario.radicadoOrigen,
      radicadoDestino: scenario.radicadoDestino,
      modo: 'agrega',
      tipoRelacion: 'relacionado'
    });
    assert.equal(sinDefaultAlias.statusCode, 400);
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: sinDefaultAlias.statusCode });
  } else {
    validacionesNegativas.push({ escenario: 'sin defaulalias', statusCode: 'bloqueado_sin_jwt_fixture' });
  }

  cleanupRelation(scenario);
  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-354',
    endpoints: [
      '/api/radicacion/consulta-previa/anexar-expediente',
      '/api/radicacion/consulta-previa/relacionar'
    ],
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    discovery: scenario,
    login: {
      statusCode: auth.statusCode,
      durationMs: auth.durationMs
    },
    radicadoOrigen: scenario.radicadoOrigen,
    radicadoDestino: scenario.radicadoDestino,
    idRadicacionTemporal: null,
    modo: 'agrega',
    tipoRelacion: 'relacionado',
    statusCode: relacionDryRun.statusCode,
    success: true,
    aplicado: firstValue(getData(relacionDryRun.data), ['aplicado', 'Aplicado']),
    duplicadoEvitado: firstValue(getData(duplicado.data), ['duplicadoEvitado', 'DuplicadoEvitado']),
    requestId: firstValue(getData(relacionDryRun.data), ['requestId', 'RequestId']),
    resultadoValidacionesNegativas: validacionesNegativas,
    cleanup: 'ra_entr_relacion_radicados exact pair removed after duplicate validation'
  });

  t.diagnostic(`SCRUM-354 evidence: ${evidencePath}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
