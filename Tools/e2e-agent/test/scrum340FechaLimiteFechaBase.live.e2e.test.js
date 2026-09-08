const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM340_FECHA_LIMITE_LIVE_E2E === '1';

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

async function callFechaLimite(config, httpClient, token, idTipoTramite, fechaBase) {
  const url = new URL(joinUrl(config.baseUrl, '/api/tramite/tramites/solicitaFechaLimiteRespuesta'));
  url.searchParams.set('idTipoTramite', String(idTipoTramite));
  if (fechaBase) {
    url.searchParams.set('fechaBase', fechaBase);
  }

  return httpClient.request({
    method: 'GET',
    url: url.toString(),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

async function callFeriados(config, httpClient, token) {
  return httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, '/api/tramite/tramites/solicitaListaDiasFeriados'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

function getValue(source, name) {
  if (!source || typeof source !== 'object') return undefined;
  return source[name] ?? source[name[0].toLowerCase() + name.slice(1)];
}

function parseDateOnly(value) {
  const [year, month, day] = String(value).slice(0, 10).split('-').map(Number);
  return new Date(Date.UTC(year, month - 1, day));
}

function formatDateOnly(date) {
  return date.toISOString().slice(0, 10);
}

function calculateBusinessDueDate(startDateText, businessDays, holidays) {
  const holidaySet = new Set(holidays.map((item) => String(item).slice(0, 10)));
  const current = parseDateOnly(startDateText);
  let added = 0;

  while (added < businessDays) {
    current.setUTCDate(current.getUTCDate() + 1);
    const day = current.getUTCDay();
    if (day === 0 || day === 6) continue;
    if (holidaySet.has(formatDateOnly(current))) continue;
    added += 1;
  }

  return formatDateOnly(current);
}

function candidateIds() {
  return String(process.env.SCRUM340_E2E_TIPO_TRAMITE_IDS || '1,200,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20')
    .split(',')
    .map((item) => Number(item.trim()))
    .filter((item) => Number.isInteger(item) && item > 0);
}

async function findConfiguredTipoTramite(config, httpClient, token) {
  const attempts = [];
  for (const idTipoTramite of candidateIds()) {
    const response = await callFechaLimite(config, httpClient, token, idTipoTramite, null);
    const payload = response.data;
    const data = getValue(payload, 'data');
    attempts.push({
      idTipoTramite,
      httpStatus: response.statusCode,
      success: getValue(payload, 'success'),
      hasData: Boolean(data),
      diasVencimiento: data ? getValue(data, 'DiasVencimiento') : null,
      fechaLimiteRespuesta: data ? getValue(data, 'FechaLimiteRespuesta') : null,
      message: getValue(payload, 'message')
    });

    if (response.statusCode >= 200 && response.statusCode < 300 && getValue(payload, 'success') === true && data) {
      const diasVencimiento = Number(getValue(data, 'DiasVencimiento'));
      if (diasVencimiento > 0) {
        return { idTipoTramite, response, data, attempts };
      }
    }
  }

  return { idTipoTramite: null, response: null, data: null, attempts };
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-340-fecha-limite-fecha-base-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-340 E2E live fecha limite con fechaBase opcional', { skip: RUN_LIVE ? false : 'set RUN_SCRUM340_FECHA_LIMITE_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const token = loginResult.token;
  const fechaBase = process.env.SCRUM340_E2E_FECHA_BASE || '2026-07-16';
  const configured = await findConfiguredTipoTramite(config, httpClient, token);
  assert.ok(configured.idTipoTramite, `debe existir un tipo tramite con vencimiento configurado. Intentos: ${JSON.stringify(configured.attempts)}`);

  const feriadosResponse = await callFeriados(config, httpClient, token);
  assert.equal(feriadosResponse.statusCode, 200, 'feriados debe responder 200');
  assert.equal(getValue(feriadosResponse.data, 'success'), true, 'feriados debe responder success=true');
  const feriados = getValue(feriadosResponse.data, 'data') || [];

  const fechaBaseResponse = await callFechaLimite(config, httpClient, token, configured.idTipoTramite, fechaBase);
  assert.equal(fechaBaseResponse.statusCode, 200, 'fecha limite con fechaBase debe responder 200');
  assert.equal(getValue(fechaBaseResponse.data, 'success'), true, 'fecha limite con fechaBase debe responder success=true');

  const fechaBaseData = getValue(fechaBaseResponse.data, 'data');
  assert.ok(fechaBaseData, 'fecha limite con fechaBase debe retornar data');
  const diasVencimiento = Number(getValue(fechaBaseData, 'DiasVencimiento'));
  const actualFechaLimite = getValue(fechaBaseData, 'FechaLimiteRespuesta');
  const expectedFechaLimite = calculateBusinessDueDate(fechaBase, diasVencimiento, feriados);

  const evidence = {
    issueKey: 'SCRUM-340',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    selectedTipoTramite: configured.idTipoTramite,
    candidateAttempts: configured.attempts,
    fechaBase,
    feriadosCount: feriados.length,
    withoutFechaBase: {
      httpStatus: configured.response.statusCode,
      success: getValue(configured.response.data, 'success'),
      data: configured.data
    },
    withFechaBase: {
      httpStatus: fechaBaseResponse.statusCode,
      success: getValue(fechaBaseResponse.data, 'success'),
      data: fechaBaseData,
      expectedFechaLimite,
      actualFechaLimite
    }
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
  assert.equal(actualFechaLimite, expectedFechaLimite, `fecha limite debe respetar dias habiles desde ${fechaBase}`);
});
