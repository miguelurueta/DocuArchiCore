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
const RUN_LIVE = process.env.RUN_SCRUM332_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM332_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM332_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM332_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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
  const idScript = Number(process.env.SCRUM332_E2E_ID_SCRIPT || 794);
  const scriptRows = rows(`
    SELECT
      rsa.Id_Script,
      rsa.NOMBRE_CAMPO,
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

  const [resolvedIdScript, campoScript, idPlantillaValidacion, nombrePlantillaValidacion] = scriptRows[0];
  assert.match(nombrePlantillaValidacion, /^[A-Za-z0-9_]+$/, 'nombre de plantilla validacion debe ser identificador SQL');

  const pkRows = rows(`
    SELECT Nombre_Campo
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
      AND Campo_Primari_Key = 1
    LIMIT 1
  `);
  assert.ok(pkRows.length > 0, 'debe existir campo primary key configurado');
  const primaryKey = pkRows[0][0];

  const fieldCountRows = rows(`
    SELECT
      COUNT(*) AS totalCampos,
      SUM(CASE WHEN Visible_Campo = 1 THEN 1 ELSE 0 END) AS totalCamposVisibles,
      SUM(CASE WHEN Visible_Campo <> 1 OR Visible_Campo IS NULL THEN 1 ELSE 0 END) AS totalCamposNoVisibles
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
  `);
  assert.ok(fieldCountRows.length > 0, 'debe existir conteo de campos configurados');
  const [totalCampos, totalCamposVisibles, totalCamposNoVisibles] = fieldCountRows[0].map((value) => Number(value || 0));

  const identificationRows = rows(`
    SELECT Nombre_Campo
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
      AND Campo_Iidenti_pqr = 1
    LIMIT 1
  `);
  assert.ok(identificationRows.length > 0, 'debe existir campo de identificacion configurado');
  const campoIdentificacion = identificationRows[0][0];

  const recordRows = rows(`
    SELECT ${primaryKey}, ${campoIdentificacion}
    FROM ${nombrePlantillaValidacion}
    WHERE ${campoIdentificacion} IS NOT NULL
      AND ${campoIdentificacion} <> ''
    LIMIT 1
  `);
  assert.ok(recordRows.length > 0, `debe existir registro en ${nombrePlantillaValidacion}`);

  return {
    idScript: Number(resolvedIdScript),
    campoScript,
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    totalCampos,
    totalCamposVisibles,
    totalCamposNoVisibles,
    idRegistro: Number(recordRows[0][0]),
    campoIdentificacion,
    valorIdentificacion: recordRows[0][1]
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
    if (key.toLowerCase() === 'valor' || key.toLowerCase() === 'valoridentificacion') {
      value[key] = '***redacted***';
    } else {
      redactValues(value[key]);
    }
  }
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-332-terceros-formulario-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-332 E2E live obtiene formulario dinamico de tercero en modo crear y editar', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM332_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM332_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const headers = {
    Authorization: `Bearer ${loginResult.token}`,
    Accept: 'application/json',
    'Content-Type': 'application/json'
  };

  const crearRequest = {
    IdScript: scenario.idScript,
    Modo: 'crear'
  };

  const crearResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros/formulario'),
    headers,
    data: crearRequest
  });

  assert.equal(crearResponse.statusCode, 200, JSON.stringify(crearResponse.data));
  assert.equal(firstValue(crearResponse.data, ['success', 'Success']), true, JSON.stringify(crearResponse.data));
  const crearData = getData(crearResponse.data);
  assert.equal(Number(firstValue(crearData, ['idScript', 'IdScript'])), scenario.idScript);
  assert.equal(firstValue(crearData, ['nombrePlantillaValidacion', 'NombrePlantillaValidacion']), scenario.nombrePlantillaValidacion);
  assert.equal(firstValue(crearData, ['campoPrimaryKey', 'CampoPrimaryKey']), scenario.primaryKey);
  const crearCampos = firstValue(crearData, ['campos', 'Campos']);
  assert.ok(Array.isArray(crearCampos) && crearCampos.length > 0, 'modo crear debe retornar campos');
  assert.equal(crearCampos.length, scenario.totalCamposVisibles, 'modo crear debe retornar solo campos visibles');
  assert.ok(crearCampos.every((campo) => firstValue(campo, ['visible', 'Visible']) === true), 'modo crear no debe retornar campos con visible=false');
  assert.ok(crearCampos.some((campo) => firstValue(campo, ['nombreCampo', 'NombreCampo']) === scenario.campoIdentificacion), 'modo crear debe incluir campo identificacion');

  const editarRequest = {
    IdScript: scenario.idScript,
    Modo: 'editar',
    IdRegistro: scenario.idRegistro
  };

  const editarResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros/formulario'),
    headers,
    data: editarRequest
  });

  assert.equal(editarResponse.statusCode, 200, JSON.stringify(editarResponse.data));
  assert.equal(firstValue(editarResponse.data, ['success', 'Success']), true, JSON.stringify(editarResponse.data));
  const editarData = getData(editarResponse.data);
  const editarCampos = firstValue(editarData, ['campos', 'Campos']);
  assert.equal(editarCampos.length, scenario.totalCamposVisibles, 'modo editar debe retornar solo campos visibles');
  assert.ok(editarCampos.every((campo) => firstValue(campo, ['visible', 'Visible']) === true), 'modo editar no debe retornar campos con visible=false');
  const campoIdentificacion = editarCampos.find((campo) => firstValue(campo, ['nombreCampo', 'NombreCampo']) === scenario.campoIdentificacion);
  assert.ok(campoIdentificacion, 'modo editar debe incluir campo identificacion');
  assert.equal(String(firstValue(campoIdentificacion, ['valor', 'Valor'])), String(scenario.valorIdentificacion));

  const evidence = {
    scenario: {
      ...scenario,
      valorIdentificacion: '***redacted***'
    },
    crear: {
      request: crearRequest,
      statusCode: crearResponse.statusCode,
      requestId: firstValue(firstValue(crearResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
      fieldsCount: crearCampos.length,
      expectedVisibleFieldsCount: scenario.totalCamposVisibles,
      hiddenFieldsFilteredOut: scenario.totalCamposNoVisibles,
      payload: sanitizePayload(crearResponse.data)
    },
    editar: {
      request: { ...editarRequest, IdRegistro: scenario.idRegistro },
      statusCode: editarResponse.statusCode,
      requestId: firstValue(firstValue(editarResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
      fieldsCount: editarCampos.length,
      expectedVisibleFieldsCount: scenario.totalCamposVisibles,
      hiddenFieldsFilteredOut: scenario.totalCamposNoVisibles,
      validatedField: scenario.campoIdentificacion,
      payload: sanitizePayload(editarResponse.data)
    }
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
});
