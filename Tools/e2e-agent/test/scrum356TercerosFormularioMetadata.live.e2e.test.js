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
const RUN_LIVE = process.env.RUN_SCRUM356_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM356_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM356_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM356_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function resolveMaxLength(tipoCampo) {
  const match = String(tipoCampo || '').trim().match(/^(N?VAR)?CHAR\((\d+)\)$/i);
  return match ? Number(match[2]) : null;
}

function discoverScenario() {
  const idScript = Number(process.env.SCRUM356_E2E_ID_SCRIPT || 794);
  const scriptRows = rows(`
    SELECT
      rsa.Id_Script,
      pv.Id_Plantilla_Validacion,
      pv.Nombre_Plantilla
    FROM ra_script_actividades rsa
    INNER JOIN relacion_script_plantilla rsp
      ON rsp.script_actividades_id_script = rsa.Id_Script
    INNER JOIN plantilla_validacion pv
      ON pv.Id_Plantilla_Validacion = rsp.Plantilla_Validacion_Id_Plantilla_Validacion
    WHERE rsa.Id_Script = ${idScript}
      AND rsa.Estado_Script = 1
      AND pv.Estado_Plantilla = 1
    LIMIT 1
  `);
  assert.ok(scriptRows.length > 0, `debe existir script activo ${idScript}`);

  const [resolvedIdScript, idPlantillaValidacion, nombrePlantillaValidacion] = scriptRows[0];
  const fieldRows = rows(`
    SELECT Nombre_Campo, Tipo_Campo, valida_capital_text
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
      AND Visible_Campo = 1
    ORDER BY Orden_Campos, Id_campo_Plantilla
  `);
  assert.ok(fieldRows.length > 0, 'debe existir metadata visible real');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    fields: fieldRows.map(([nombreCampo, tipoCampo, validaCapitalText]) => ({
      nombreCampo,
      tipoCampo,
      expectedMaxLength: resolveMaxLength(tipoCampo),
      expectedValidaCapitalText: Number(validaCapitalText || 0) === 1
    }))
  };
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-356-terceros-formulario-metadata-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-356 E2E live formulario terceros retorna MaxLength y ValidaCapitalText desde metadata real', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM356_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM356_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros/formulario'),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: {
      IdScript: scenario.idScript,
      Modo: 'crear'
    }
  });

  assert.equal(response.statusCode, 200, JSON.stringify(response.data));
  assert.equal(firstValue(response.data, ['success', 'Success']), true, JSON.stringify(response.data));
  const data = getData(response.data);
  const campos = firstValue(data, ['campos', 'Campos']);
  assert.ok(Array.isArray(campos), 'response debe incluir Campos[]');
  assert.equal(campos.length, scenario.fields.length, 'response debe retornar todos los campos visibles reales');

  const assertions = [];
  for (const expected of scenario.fields) {
    const actual = campos.find((campo) => firstValue(campo, ['nombreCampo', 'NombreCampo']) === expected.nombreCampo);
    assert.ok(actual, `debe retornar campo visible ${expected.nombreCampo}`);
    assert.equal(firstValue(actual, ['maxLength', 'MaxLength']) ?? null, expected.expectedMaxLength, `MaxLength ${expected.nombreCampo}`);
    assert.equal(firstValue(actual, ['validaCapitalText', 'ValidaCapitalText']), expected.expectedValidaCapitalText, `ValidaCapitalText ${expected.nombreCampo}`);
    assertions.push({
      nombreCampo: expected.nombreCampo,
      tipoCampo: expected.tipoCampo,
      expectedMaxLength: expected.expectedMaxLength,
      actualMaxLength: firstValue(actual, ['maxLength', 'MaxLength']) ?? null,
      expectedValidaCapitalText: expected.expectedValidaCapitalText,
      actualValidaCapitalText: firstValue(actual, ['validaCapitalText', 'ValidaCapitalText'])
    });
  }

  const evidencePath = writeEvidence({
    scenario: {
      idScript: scenario.idScript,
      idPlantillaValidacion: scenario.idPlantillaValidacion,
      nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
      visibleFieldsCount: scenario.fields.length
    },
    request: {
      IdScript: scenario.idScript,
      Modo: 'crear'
    },
    statusCode: response.statusCode,
    requestId: firstValue(firstValue(response.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
    assertions
  });

  assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
});
