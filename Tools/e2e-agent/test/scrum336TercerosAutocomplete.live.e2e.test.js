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
const RUN_LIVE = process.env.RUN_SCRUM336_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM336_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM336_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM336_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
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

function discoverScenario() {
  const idScript = Number(process.env.SCRUM336_E2E_ID_SCRIPT || 794);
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
  assert.ok(scriptRows.length > 0, `debe existir script activo ${idScript} con plantilla validacion`);

  const [resolvedIdScript, idPlantillaValidacion, nombrePlantillaValidacion] = scriptRows[0];
  assert.match(nombrePlantillaValidacion, /^[A-Za-z_][A-Za-z0-9_]*$/, 'nombre de plantilla validacion debe ser identificador SQL');

  const metadataRows = rows(`
    SELECT Nombre_Campo
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
      AND tipo_iteractua_campo > 0
      AND Nombre_Campo REGEXP '^[A-Za-z_][A-Za-z0-9_]*$'
  `);
  assert.ok(metadataRows.length > 0, 'debe existir al menos un campo con fuente autocomplete');

  for (const [nombreCampo] of metadataRows) {
    const valueRows = rows(`
      SELECT ${nombreCampo}
      FROM ${nombrePlantillaValidacion}
      WHERE ${nombreCampo} IS NOT NULL
        AND TRIM(${nombreCampo}) <> ''
      LIMIT 1
    `);
    if (valueRows.length > 0) {
      return buildScenario(resolvedIdScript, idPlantillaValidacion, nombrePlantillaValidacion, nombreCampo, valueRows[0][0]);
    }
  }

  assert.fail(`no se encontro dato real para campos autocomplete de ${nombrePlantillaValidacion}`);
}

function buildScenario(idScript, idPlantillaValidacion, nombrePlantillaValidacion, nombreCampo, sampleValue) {
  const textoBuscado = String(sampleValue || '').slice(0, 3);
  assert.ok(textoBuscado.trim().length > 0, 'valor real debe permitir prefijo de busqueda');
  return {
    idScript: Number(idScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    nombreCampo,
    textoBuscado
  };
}

function sanitizePayload(payload) {
  if (!payload || typeof payload !== 'object') return payload;
  const clone = JSON.parse(JSON.stringify(payload).replace(/Bearer\s+[A-Za-z0-9._-]+/g, 'Bearer ***'));
  redactValues(clone);
  return clone;
}

function redactValues(value) {
  if (Array.isArray(value)) {
    value.forEach(redactValues);
    return;
  }

  if (!value || typeof value !== 'object') return;

  for (const key of Object.keys(value)) {
    if (['idValue', 'IdValue', 'texValue', 'TexValue'].includes(key)) {
      value[key] = '***redacted***';
    } else {
      redactValues(value[key]);
    }
  }
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-336-terceros-autocomplete-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-336 E2E live obtiene opciones autocomplete para campo de tercero', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM336_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM336_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const request = {
    IdScript: scenario.idScript,
    NombreCampo: scenario.nombreCampo,
    TextoBuscado: scenario.textoBuscado
  };

  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros/campos/autocomplete'),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: request
  });

  assert.equal(response.statusCode, 200, JSON.stringify(response.data));
  assert.equal(firstValue(response.data, ['success', 'Success']), true, JSON.stringify(response.data));

  const options = getData(response.data);
  assert.ok(Array.isArray(options), 'data debe ser lista de opciones');
  assert.ok(options.length > 0, 'autocomplete debe retornar al menos una opcion para prefijo real');
  assert.ok(options.length <= 10, 'autocomplete debe limitar resultados');
  assert.ok(options.every((option) => firstValue(option, ['texValue', 'TexValue']) !== undefined), 'cada opcion expone texValue');
  assert.ok(options.every((option) => Object.keys(option).some((key) => key.toLowerCase() === 'idvalue')), 'cada opcion expone idValue');

  const evidencePath = writeEvidence({
    scenario: {
      idScript: scenario.idScript,
      idPlantillaValidacion: scenario.idPlantillaValidacion,
      nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
      nombreCampo: scenario.nombreCampo,
      textoBuscadoLength: scenario.textoBuscado.length
    },
    autocomplete: {
      request,
      statusCode: response.statusCode,
      requestId: firstValue(firstValue(response.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
      optionsCount: options.length,
      payload: sanitizePayload(response.data)
    }
  });
  assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
});
