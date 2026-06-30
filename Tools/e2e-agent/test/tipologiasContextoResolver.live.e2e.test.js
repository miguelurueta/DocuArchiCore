const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_TIPDOC_CONTEXT_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const MAX_TRAMITE = Number(process.env.TIPDOC_MAX_TRAMITE || 500);

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  config.defaults = {
    ...(config.defaults || {}),
    defaultAlias: DEFAULT_ALIAS
  };
  return config;
}

function getRows(payload) {
  const rows = payload?.data ?? payload?.Data ?? [];
  return Array.isArray(rows) ? rows : [];
}

function getCode(payload) {
  const errors = payload?.errors ?? payload?.Errors ?? [];
  return Array.isArray(errors) && errors.length > 0
    ? errors[0].code ?? errors[0].Code
    : undefined;
}

function maskQuery(query) {
  return Object.fromEntries(Object.entries(query).map(([key, value]) => {
    if (/token|authorization|password/i.test(key)) {
      return [key, '[secret]'];
    }

    return [key, value];
  }));
}

async function callTipologias(config, httpClient, token, query) {
  const qs = new URLSearchParams(Object.entries(query)
    .filter(([, value]) => value !== undefined && value !== null && value !== '')
    .map(([key, value]) => [key, String(value)]));

  const url = joinUrl(config.baseUrl, `/api/gestor-documental/tipologias-documentales?${qs.toString()}`);
  const response = await httpClient.request({
    method: 'GET',
    url,
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });

  return { ...response, publicUrl: url };
}

async function findDirectRadicacion(config, httpClient, token) {
  for (let idTipoTramite = 1; idTipoTramite <= MAX_TRAMITE; idTipoTramite += 1) {
    const query = {
      contexto: 'RADICACION',
      idTipoTramite,
      tipoPlantillaTramite: 'RADICACION ENTRANTE'
    };
    const response = await callTipologias(config, httpClient, token, query);
    const rows = getRows(response.data);
    if (response.statusCode >= 200 && response.statusCode < 300 && response.data?.success === true && rows.length > 0) {
      return {
        name: 'compatibilidad-directa-radicacion',
        status: 'passed',
        query: maskQuery(query),
        url: response.publicUrl,
        httpStatus: response.statusCode,
        success: response.data.success,
        rows: rows.length
      };
    }
  }

  return {
    name: 'compatibilidad-directa-radicacion',
    status: 'failed',
    reason: `No se encontraron tipologias reales entre idTipoTramite 1 y ${MAX_TRAMITE}`
  };
}

async function runRequiredScenario(config, httpClient, token, name, query, requiredKeys) {
  const missing = requiredKeys.filter((key) => query[key] === undefined || query[key] === null || query[key] === '');
  if (missing.length > 0) {
    assert.fail(`${name} requiere fixture real obligatorio. Faltan variables: ${missing.join(', ')}`);
  }

  const response = await callTipologias(config, httpClient, token, query);
  const rows = getRows(response.data);
  const check = {
    name,
    status: response.statusCode >= 200 && response.statusCode < 300 && response.data?.success === true && rows.length > 0 ? 'passed' : 'failed',
    query: maskQuery(query),
    url: response.publicUrl,
    httpStatus: response.statusCode,
    success: response.data?.success,
    rows: rows.length,
    code: getCode(response.data)
  };

  assert.equal(check.status, 'passed', `${name} debe consultar API real y traer filas reales. Evidencia: ${JSON.stringify(check)}`);
  return check;
}

async function runRequiredErrorScenario(config, httpClient, token, name, query, expectedCodes) {
  const response = await callTipologias(config, httpClient, token, query);
  const code = getCode(response.data);
  const check = {
    name,
    status: response.statusCode === 400 && response.data?.success === false && expectedCodes.includes(code) ? 'passed' : 'failed',
    query: maskQuery(query),
    url: response.publicUrl,
    httpStatus: response.statusCode,
    success: response.data?.success,
    code
  };

  assert.equal(check.status, 'passed', `${name} debe retornar error funcional real. Evidencia: ${JSON.stringify(check)}`);
  return check;
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'tipologias-contexto-resolver-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));

  const canonicalSummary = path.resolve(__dirname, '..', 'reports', 'summary.json');
  fs.writeFileSync(canonicalSummary, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-304 E2E live resolver contexto tipologias externas', { skip: RUN_LIVE ? false : 'set RUN_TIPDOC_CONTEXT_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const token = loginResult.token;
  const checks = [];
  checks.push(await findDirectRadicacion(config, httpClient, token));

  checks.push(await runRequiredScenario(
    config,
    httpClient,
    token,
    'workflow-sin-idTipoTramite-solo-idTareaWf',
    {
      contexto: 'WORKFLOW',
      idTareaWf: process.env.TIPDOC_E2E_ID_TAREA_WF
    },
    ['idTareaWf']));

  checks.push(await runRequiredScenario(
    config,
    httpClient,
    token,
    'workflow-sin-idTipoTramite-idRutaWf-cero',
    {
      contexto: 'WORKFLOW',
      idTareaWf: process.env.TIPDOC_E2E_ID_TAREA_WF,
      idRutaWf: 0
    },
    ['idTareaWf']));

  checks.push(await runRequiredScenario(
    config,
    httpClient,
    token,
    'workflow-sin-idTipoTramite-idRutaWf-correcto',
    {
      contexto: 'WORKFLOW',
      idTareaWf: process.env.TIPDOC_E2E_ID_TAREA_WF,
      idRutaWf: process.env.TIPDOC_E2E_ID_RUTA_WF
    },
    ['idTareaWf', 'idRutaWf']));

  checks.push(await runRequiredErrorScenario(
    config,
    httpClient,
    token,
    'workflow-ruta-inconsistente',
    {
      contexto: 'WORKFLOW',
      idTareaWf: process.env.TIPDOC_E2E_ID_TAREA_WF,
      idRutaWf: process.env.TIPDOC_E2E_ID_RUTA_WF_INVALID || 999999
    },
    ['TIPDOC-WF-ROUTE-MISMATCH']));

  checks.push(await runRequiredScenario(
    config,
    httpClient,
    token,
    'radicado-externo-expediente',
    {
      contexto: 'RADICACION',
      radicadoExterno: process.env.TIPDOC_E2E_RADICADO_EXTERNO
    },
    ['radicadoExterno']));

  checks.push(await runRequiredScenario(
    config,
    httpClient,
    token,
    'sii-cache-expediente',
    {
      contexto: 'RADICACION',
      matricula: process.env.TIPDOC_E2E_MATRICULA,
      nombreGabinete: process.env.TIPDOC_E2E_NOMBRE_GABINETE
    },
    ['matricula', 'nombreGabinete']));

  checks.push(await runRequiredErrorScenario(
    config,
    httpClient,
    token,
    'error-controlado-workflow-sin-datos',
    { contexto: 'WORKFLOW' },
    ['TIPDOC-CTX-NOT-RESOLVED']));

  const evidence = {
    status: checks.every((check) => check.status === 'passed') ? 'passed' : 'failed',
    baseUrl: config.baseUrl,
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs,
      hasToken: true
    },
    checks
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe persistir evidencia de la corrida live');
  for (const check of checks) {
    assert.equal(check.status, 'passed', `${check.name} es obligatorio y debe pasar con datos reales`);
  }
});
