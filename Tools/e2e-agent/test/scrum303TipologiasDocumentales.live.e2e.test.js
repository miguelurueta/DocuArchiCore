const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM303_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const MAX_SERIE = Number(process.env.SCRUM303_MAX_SERIE || 500);
const MAX_TRAMITE = Number(process.env.SCRUM303_MAX_TRAMITE || 500);

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG
    || path.resolve(__dirname, '..', 'config.local.json');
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

function getId(row) {
  return Number(row?.id ?? row?.Id);
}

function getDescripcion(row) {
  return String(row?.descripcion ?? row?.Descripcion ?? '').trim();
}

function assertNoLegacyId(payload) {
  const text = JSON.stringify(payload);
  assert.equal(text.includes('ID_TIPO_DOCUMENTAL_CHEQUEO'), false);
  assert.equal(text.includes('IdTipoDocumentalChequeo'), false);
}

function assertDropdownRows(rows, context) {
  assert.ok(rows.length > 0, `${context} debe traer datos reales`);
  for (const row of rows) {
    assert.ok(getId(row) > 0, `${context} debe devolver id canonico positivo`);
    assert.ok(getDescripcion(row).length > 0, `${context} debe devolver descripcion no vacia`);
  }
}

async function callTipologias(config, httpClient, token, query) {
  const qs = new URLSearchParams(Object.entries(query).map(([key, value]) => [key, String(value)]));
  const response = await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/tipologias-documentales?${qs.toString()}`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });

  return response;
}

async function findFirstWithRows({ config, httpClient, token, context, paramName, max, extra = {} }) {
  const attempts = [];
  for (let value = 1; value <= max; value += 1) {
    const response = await callTipologias(config, httpClient, token, {
      contexto: context,
      [paramName]: value,
      ...extra
    });
    const rows = getRows(response.data);
    attempts.push({ value, statusCode: response.statusCode, rows: rows.length });

    if (response.statusCode >= 200 && response.statusCode < 300 && response.data?.success === true && rows.length > 0) {
      return { value, response, rows, attempts };
    }
  }

  assert.fail(`${context} no trajo datos reales entre 1 y ${max}. Intentos: ${JSON.stringify(attempts.slice(-10))}`);
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-303-tipologias-documentales-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-303 E2E live consulta tipologias documentales y trae datos reales', { skip: RUN_LIVE ? false : 'set RUN_SCRUM303_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const token = loginResult.token;

  const serie = await findFirstWithRows({
    config,
    httpClient,
    token,
    context: 'TRD_SERIE',
    paramName: 'idSerie',
    max: MAX_SERIE
  });

  assertDropdownRows(serie.rows, 'TRD_SERIE');
  assertNoLegacyId(serie.response.data);

  const radicacion = await findFirstWithRows({
    config,
    httpClient,
    token,
    context: 'RADICACION',
    paramName: 'idTipoTramite',
    max: MAX_TRAMITE,
    extra: { tipoPlantillaTramite: 'RADICACION ENTRANTE' }
  });

  assertDropdownRows(radicacion.rows, 'RADICACION');
  assertNoLegacyId(radicacion.response.data);

  const evidence = {
    status: 'passed',
    baseUrl: config.baseUrl,
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs,
      hasToken: true
    },
    checks: [
      {
        context: 'TRD_SERIE',
        idSerie: serie.value,
        statusCode: serie.response.statusCode,
        rows: serie.rows.length,
        sample: serie.rows.slice(0, 3).map((row) => ({ id: getId(row), descripcion: getDescripcion(row) }))
      },
      {
        context: 'RADICACION',
        idTipoTramite: radicacion.value,
        tipoPlantillaTramite: 'RADICACION ENTRANTE',
        statusCode: radicacion.response.statusCode,
        rows: radicacion.rows.length,
        sample: radicacion.rows.slice(0, 3).map((row) => ({ id: getId(row), descripcion: getDescripcion(row) }))
      }
    ]
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe persistir evidencia de la corrida live');
});
