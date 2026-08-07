const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM365_ESTADO_ACTIVO_LIVE_E2E === '1';
const REQUIRE_ACTIVE_TASK = process.env.E2E_EXPECT_ACTIVE_TASK !== '0';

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

function getValue(object, camelCase, pascalCase) {
  return object?.[camelCase] ?? object?.[pascalCase] ?? null;
}

function hasProperty(object, camelCase, pascalCase) {
  return Boolean(
    object &&
      (Object.prototype.hasOwnProperty.call(object, camelCase) ||
        Object.prototype.hasOwnProperty.call(object, pascalCase))
  );
}

function hasPascalCaseProperty(object, propertyName) {
  return Boolean(object && Object.prototype.hasOwnProperty.call(object, propertyName));
}

function summarizeResponse(response) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  const errors = payload?.errors ?? payload?.Errors ?? [];
  const contextoDocumental = getValue(data, 'contextoDocumental', 'ContextoDocumental');

  return {
    name: 'GET-estado-activo-radicacion-ruta-workflow',
    status: response.statusCode >= 200 && response.statusCode < 300 && payload?.success === true ? 'passed' : 'failed',
    httpStatus: response.statusCode,
    success: payload?.success,
    requestId: getValue(meta, 'requestId', 'RequestId'),
    metaStatus: getValue(meta, 'status', 'Status'),
    tieneActivoEstado0: getValue(data, 'tieneActivoEstado0', 'TieneActivoEstado0'),
    idTareaWorkflow: getValue(data, 'idTareaWorkflow', 'IdTareaWorkflow'),
    idRutaWorkflowPresente: hasProperty(data, 'idRutaWorkflow', 'IdRutaWorkflow'),
    idRutaWorkflowPascalCasePresente: hasPascalCaseProperty(data, 'IdRutaWorkflow'),
    idRutaWorkflow: getValue(data, 'idRutaWorkflow', 'IdRutaWorkflow'),
    estadoActual: getValue(data, 'estadoActual', 'EstadoActual'),
    destinoPostRegistro: getValue(data, 'destinoPostRegistro', 'DestinoPostRegistro'),
    contextoDocumentalPresente: contextoDocumental !== null,
    idRutaWorkflowLegadoPresente: hasProperty(contextoDocumental, 'idRutaWorkflow', 'IdRutaWorkflow'),
    idRutaWorkflowLegadoPascalCasePresente: hasPascalCaseProperty(contextoDocumental, 'IdRutaWorkflow'),
    idRutaWorkflowLegado: getValue(contextoDocumental, 'idRutaWorkflow', 'IdRutaWorkflow'),
    idRutaWorkflowConfiguradaPresente: hasProperty(
      contextoDocumental,
      'idRutaWorkflowConfigurada',
      'IdRutaWorkflowConfigurada'
    ),
    idRutaWorkflowConfigurada: getValue(
      contextoDocumental,
      'idRutaWorkflowConfigurada',
      'IdRutaWorkflowConfigurada'
    ),
    errorCode: getValue(errors?.[0], 'code', 'Code'),
    errorMessage: getValue(errors?.[0], 'message', 'Message')
  };
}

function assertNullablePositiveInteger(value, fieldName) {
  assert.ok(
    value === null || (Number.isInteger(value) && value > 0),
    `${fieldName} debe ser null o un entero positivo; recibido: ${value}`
  );
}

function assertEstadoActivoRutaWorkflowContract(check) {
  assert.equal(check.status, 'passed', `endpoint debe retornar AppResponses success. Evidencia: ${JSON.stringify(check)}`);
  assert.equal(typeof check.tieneActivoEstado0, 'boolean', 'tieneActivoEstado0 debe ser boolean');
  assert.ok(check.requestId, 'meta.requestId debe existir');

  if (REQUIRE_ACTIVE_TASK) {
    assert.equal(check.tieneActivoEstado0, true, 'la cuenta E2E debe tener una tarea activa para cubrir SCRUM-365');
  }

  if (!check.tieneActivoEstado0) {
    return;
  }

  assert.equal(check.estadoActual, 0, 'activo encontrado debe tener estadoActual=0');
  assert.ok(Number.isInteger(check.idTareaWorkflow) && check.idTareaWorkflow > 0, 'activo debe incluir idTareaWorkflow positivo');
  assert.equal(check.idRutaWorkflowPresente, true, 'data debe incluir idRutaWorkflow junto a idTareaWorkflow');
  assert.equal(check.idRutaWorkflowPascalCasePresente, true, 'la API debe publicar IdRutaWorkflow con la capitalización del contrato vigente');
  assert.equal(check.destinoPostRegistro, 'documentos', 'activo encontrado debe navegar a documentos');
  assert.equal(check.contextoDocumentalPresente, true, 'activo debe incluir contextoDocumental');
  assert.equal(check.idRutaWorkflowLegadoPresente, true, 'contextoDocumental debe conservar el alias legado idRutaWorkflow');
  assert.equal(check.idRutaWorkflowLegadoPascalCasePresente, true, 'el alias legado debe conservar la capitalización PascalCase vigente');
  assert.equal(
    check.idRutaWorkflowConfiguradaPresente,
    true,
    'contextoDocumental debe incluir idRutaWorkflowConfigurada'
  );
  assertNullablePositiveInteger(check.idRutaWorkflow, 'idRutaWorkflow');
  assert.equal(check.idRutaWorkflowLegado, check.idRutaWorkflow, 'el alias legado debe conservar el valor de la ruta efectiva raíz');
  assertNullablePositiveInteger(check.idRutaWorkflowConfigurada, 'idRutaWorkflowConfigurada');
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-365-estado-activo-ruta-workflow-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test(
  'SCRUM-365 E2E live: ruta workflow de estado activo',
  { skip: RUN_LIVE ? false : 'set RUN_SCRUM365_ESTADO_ACTIVO_LIVE_E2E=1 para ejecutar contra API y DB reales' },
  async () => {
    const config = loadLiveConfig();
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    assert.ok(loginResult.token, 'login real debe retornar token');

    const response = await callEstadoActivo(config, httpClient, loginResult.token);
    const check = summarizeResponse(response);
    const evidence = {
      issueKey: 'SCRUM-365',
      baseUrl: config.baseUrl,
      generatedAtUtc: new Date().toISOString(),
      scenario: 'tarea-activa-ruta-workflow-raiz-efectiva-y-configurada',
      requiresActiveTask: REQUIRE_ACTIVE_TASK,
      login: {
        statusCode: loginResult.statusCode,
        durationMs: loginResult.durationMs
      },
      checks: [check]
    };

    const evidencePath = writeEvidence(evidence);
    assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
    assertEstadoActivoRutaWorkflowContract(check);
  }
);
