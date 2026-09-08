const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_CONFIG_UPLOAD_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const NAME_PROCESO = process.env.CONFIG_UPLOAD_NAME_PROCESO || 'CORRESPO';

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

function readField(row, field) {
  return row?.[field] ?? row?.[field.charAt(0).toLowerCase() + field.slice(1)];
}

async function callConfiguracionUpload(config, httpClient, token, nameProceso) {
  const qs = new URLSearchParams({ nameProceso });
  return httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/configuracion-upload?${qs.toString()}`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

function assertNoNullRequiredFields(row) {
  const requiredFields = [
    'IdConfigUploadGestion',
    'ExtensionUpload',
    'LengUpload',
    'NameProceso',
    'EstadoProceso'
  ];

  for (const field of requiredFields) {
    assert.notEqual(readField(row, field), null, `${field} no debe venir null`);
    assert.notEqual(readField(row, field), undefined, `${field} no debe venir undefined`);
  }
}

function toEvidenceSample(row) {
  return {
    IdConfigUploadGestion: readField(row, 'IdConfigUploadGestion'),
    ExtensionUpload: readField(row, 'ExtensionUpload'),
    LengUpload: readField(row, 'LengUpload'),
    NameProceso: readField(row, 'NameProceso'),
    EstadoProceso: readField(row, 'EstadoProceso')
  };
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'configuracion-upload-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-315 E2E live configuracion-upload retorna contrato frontend poblado', { skip: RUN_LIVE ? false : 'set RUN_CONFIG_UPLOAD_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  try {
    const loginResult = await login(config, httpClient);
    assert.ok(loginResult.token, 'login real debe retornar token');

    const response = await callConfiguracionUpload(config, httpClient, loginResult.token, NAME_PROCESO);
    assert.equal(response.statusCode, 200);
    assert.equal(response.data?.success, true);

    const rows = getRows(response.data);
    assert.ok(rows.length > 0, 'configuracion-upload debe retornar al menos una fila');

    const row = rows.find((item) => String(readField(item, 'NameProceso')).trim() === NAME_PROCESO)
      || rows[0];

    assertNoNullRequiredFields(row);
    assert.ok(Number(readField(row, 'IdConfigUploadGestion')) > 0);
    assert.match(String(readField(row, 'ExtensionUpload')), /\.PDF/i);
    assert.ok(Number(readField(row, 'LengUpload')) > 0);
    assert.equal(String(readField(row, 'NameProceso')).trim(), NAME_PROCESO);
    assert.equal(Number(readField(row, 'EstadoProceso')), 1);

    const evidence = {
      status: 'passed',
      baseUrl: config.baseUrl,
      request: {
        method: 'GET',
        path: '/api/gestor-documental/configuracion-upload',
        query: {
          nameProceso: NAME_PROCESO
        }
      },
      login: {
        statusCode: loginResult.statusCode,
        hasToken: true
      },
      response: {
        statusCode: response.statusCode,
        success: response.data.success,
        message: response.data.message,
        rows: rows.length,
        sample: toEvidenceSample(row)
      },
      assertions: {
        noNullFields: true,
        frontendRequestCompatible: true
      }
    };

    const evidencePath = writeEvidence(evidence);
    assert.ok(fs.existsSync(evidencePath), 'debe persistir evidencia de la corrida live');
  } catch (error) {
    writeEvidence({
      status: 'failed',
      baseUrl: config.baseUrl,
      request: {
        method: 'GET',
        path: '/api/gestor-documental/configuracion-upload',
        query: {
          nameProceso: NAME_PROCESO
        }
      },
      login: {
        statusCode: error?.details?.response?.statusCode ?? null,
        hasToken: false,
        error: error?.message ?? 'unknown'
      },
      response: null,
      assertions: {
        noNullFields: false,
        frontendRequestCompatible: true
      }
    });

    throw error;
  }
});
