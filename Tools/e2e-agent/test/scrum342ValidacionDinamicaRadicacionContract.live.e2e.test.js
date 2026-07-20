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
const RUN_LIVE = process.env.RUN_SCRUM342_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM342_MYSQL_CONNECTION_STRING || process.env.SCRUM341_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING:
          process.env.SCRUM342_MYSQL_CONNECTION_STRING ||
          process.env.SCRUM341_MYSQL_CONNECTION_STRING ||
          APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS:
          process.env.SCRUM342_MYSQL_COMMAND_TIMEOUT_SECONDS ||
          process.env.SCRUM341_MYSQL_COMMAND_TIMEOUT_SECONDS ||
          '60'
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
  const preferredScript = Number(process.env.SCRUM342_E2E_ID_SCRIPT || process.env.SCRUM341_E2E_ID_SCRIPT || 799);
  const candidates = rows(`
    SELECT
      rsa.Id_Script,
      rsa.system_plantilla_radicado_id_Plantilla,
      rsa.NOMBRE_CAMPO,
      pv.Nombre_Plantilla,
      r.Campo_Fuente_Plan_Valid,
      r.Campo_Destino_Plan_Radic,
      d.Tipo_Campo,
      COALESCE(d.tam_campo, 0)
    FROM ra_script_actividades rsa
    INNER JOIN relacion_script_plantilla rsp
      ON rsp.script_actividades_id_script = rsa.Id_Script
    INNER JOIN plantilla_validacion pv
      ON pv.Id_Plantilla_Validacion = rsp.Plantilla_Validacion_Id_Plantilla_Validacion
    INNER JOIN rel_campos_val_radic r
      ON r.Script_actividades_Id_Script = rsa.Id_Script
    INNER JOIN detalle_plantilla_radicado d
      ON d.System_Plantilla_Radicado_id_Plantilla = rsa.system_plantilla_radicado_id_Plantilla
     AND d.Campo_Plantilla = r.Campo_Destino_Plan_Radic
    WHERE rsa.Estado_Script = 1
      AND (${preferredScript} = 0 OR rsa.Id_Script = ${preferredScript})
    ORDER BY rsa.Id_Script DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir script activo con relacion fuente-destino y detalle destino');

  const [
    idScript,
    idPlantillaRadicacion,
    campoRadicacion,
    plantillaValidacion,
    campoFuente,
    campoDestino,
    tipoCampoDestino,
    tamCampoDestino
  ] = candidates[0];

  assert.match(plantillaValidacion, /^[A-Za-z0-9_]+$/, 'nombre de plantilla validacion debe ser identificador SQL');
  assert.match(campoFuente, /^[A-Za-z0-9_]+$/, 'campo fuente debe ser identificador SQL');

  const pkRows = rows(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(plantillaValidacion)}'
      AND COLUMN_KEY = 'PRI'
    ORDER BY ORDINAL_POSITION
    LIMIT 1
  `);
  assert.ok(pkRows.length > 0, `plantilla validacion ${plantillaValidacion} debe tener primary key`);
  const primaryKey = pkRows[0][0];

  const sourceRows = rows(`
    SELECT ${primaryKey}, ${campoFuente}
    FROM ${plantillaValidacion}
    WHERE ${campoFuente} IS NOT NULL AND ${campoFuente} <> ''
    LIMIT 1
  `);
  assert.ok(sourceRows.length > 0, `plantilla validacion ${plantillaValidacion} debe tener registro con ${campoFuente}`);

  return {
    idScript: Number(idScript),
    idPlantillaRadicacion: Number(idPlantillaRadicacion),
    campoRadicacion,
    plantillaValidacion,
    primaryKey,
    idRegistroValidacion: Number(sourceRows[0][0]),
    campoFuente,
    valorFuente: sourceRows[0][1],
    campoDestino,
    tipoCampoDestino,
    tamCampoDestino: Number(tamCampoDestino || 0)
  };
}

function sanitizePayload(payload) {
  if (!payload || typeof payload !== 'object') return payload;
  const clone = JSON.parse(JSON.stringify(payload).replace(/Bearer\s+[A-Za-z0-9._-]+/g, 'Bearer ***'));
  redactSensitiveValues(clone);
  return clone;
}

function redactSensitiveValues(value) {
  if (Array.isArray(value)) {
    value.forEach(redactSensitiveValues);
    return;
  }

  if (!value || typeof value !== 'object') return;

  for (const key of Object.keys(value)) {
    if (key.toLowerCase() === 'valor') {
      value[key] = '***redacted***';
    } else {
      redactSensitiveValues(value[key]);
    }
  }
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-342-validacion-dinamica-contract-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

function discoverRemitenteIdentificacionRemitenteScenario() {
  const candidates = rows(`
    SELECT
      rsa.Id_Script,
      rsa.system_plantilla_radicado_id_Plantilla,
      rsa.NOMBRE_CAMPO,
      pv.Nombre_Plantilla,
      r.Campo_Fuente_Plan_Valid,
      r.Campo_Destino_Plan_Radic,
      CASE WHEN d.Campo_Plantilla IS NULL THEN 'NO_EXISTE_EN_DETALLE' ELSE 'OK' END
    FROM ra_script_actividades rsa
    INNER JOIN relacion_script_plantilla rsp
      ON rsp.script_actividades_id_script = rsa.Id_Script
    INNER JOIN plantilla_validacion pv
      ON pv.Id_Plantilla_Validacion = rsp.Plantilla_Validacion_Id_Plantilla_Validacion
    INNER JOIN rel_campos_val_radic r
      ON r.Script_actividades_Id_Script = rsa.Id_Script
    LEFT JOIN detalle_plantilla_radicado d
      ON d.System_Plantilla_Radicado_id_Plantilla = rsa.system_plantilla_radicado_id_Plantilla
     AND UPPER(d.Campo_Plantilla) = UPPER(r.Campo_Destino_Plan_Radic)
    WHERE rsa.Estado_Script = 1
      AND rsa.system_plantilla_radicado_id_Plantilla = 67
      AND UPPER(rsa.NOMBRE_CAMPO) = 'REMITENTE_COR'
      AND UPPER(r.Campo_Destino_Plan_Radic) = 'IDENTIFICACION_REMITENTE'
    ORDER BY rsa.Id_Script DESC
    LIMIT 1
  `);

  assert.ok(candidates.length > 0, 'debe existir relacion REMITENTE_COR -> IDENTIFICACION_REMITENTE en plantilla 67');

  const [
    idScript,
    idPlantillaRadicacion,
    campoRadicacion,
    plantillaValidacion,
    campoFuente,
    campoDestino,
    estadoDestino
  ] = candidates[0];

  assert.match(plantillaValidacion, /^[A-Za-z0-9_]+$/, 'nombre de plantilla validacion debe ser identificador SQL');
  assert.match(campoFuente, /^[A-Za-z0-9_]+$/, 'campo fuente debe ser identificador SQL');

  const pkRows = rows(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(plantillaValidacion)}'
      AND COLUMN_KEY = 'PRI'
    ORDER BY ORDINAL_POSITION
    LIMIT 1
  `);
  assert.ok(pkRows.length > 0, `plantilla validacion ${plantillaValidacion} debe tener primary key`);
  const primaryKey = pkRows[0][0];

  const sourceRows = rows(`
    SELECT ${primaryKey}, ${campoFuente}
    FROM ${plantillaValidacion}
    WHERE ${campoFuente} IS NOT NULL AND ${campoFuente} <> ''
    LIMIT 1
  `);
  assert.ok(sourceRows.length > 0, `plantilla validacion ${plantillaValidacion} debe tener registro con ${campoFuente}`);

  return {
    idScript: Number(idScript),
    idPlantillaRadicacion: Number(idPlantillaRadicacion),
    campoRadicacion,
    plantillaValidacion,
    primaryKey,
    idRegistroValidacion: Number(sourceRows[0][0]),
    campoFuente,
    campoDestino,
    estadoDestino
  };
}

function writeRemitenteIdentificacionRemitenteEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-342-remitente-identificacion-remitente-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-342 E2E live valida contrato real de asignacion dinamica radicacion', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM342_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM342_MYSQL_CONNECTION_STRING or SCRUM341_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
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

  const listaResponse = await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/listaPlantilla'),
    headers
  });
  assert.equal(listaResponse.statusCode, 200, JSON.stringify(listaResponse.data));
  assert.equal(firstValue(listaResponse.data, ['success', 'Success']), true, JSON.stringify(listaResponse.data));

  const listaData = getData(listaResponse.data);
  assert.ok(Array.isArray(listaData), 'listaPlantilla debe retornar arreglo data');
  const dynamicDestinations = listaData.filter((field) =>
    firstValue(field, ['validacionDinamicaDestino', 'ValidacionDinamicaDestino']) === true
  );
  const dynamicDestinationNames = dynamicDestinations.map((field) =>
    String(firstValue(field, ['nombreCampo', 'NombreCampo', 'name_campo', 'Name_campo', 'Nombre_campo']) || '').toUpperCase()
  );
  assert.deepEqual(dynamicDestinationNames, [scenario.campoDestino.toUpperCase()], 'solo el campo destino configurado debe quedar marcado como validacion dinamica');

  const request = {
    IdScript: scenario.idScript,
    IdPlantillaRadicacion: scenario.idPlantillaRadicacion,
    CampoRadicacion: scenario.campoRadicacion,
    IdRegistroValidacion: String(scenario.idRegistroValidacion)
  };
  const asignacionResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/validacion-dinamica/asignar-campos'),
    headers,
    data: request
  });

  assert.equal(asignacionResponse.statusCode, 200, JSON.stringify(asignacionResponse.data));
  assert.equal(firstValue(asignacionResponse.data, ['success', 'Success']), true, JSON.stringify(asignacionResponse.data));

  const asignacionData = getData(asignacionResponse.data);
  const campos = firstValue(asignacionData, ['campos', 'Campos']);
  assert.ok(Array.isArray(campos), 'asignacion debe retornar data.campos');

  const assigned = campos.find((field) =>
    String(firstValue(field, ['nombreCampo', 'NombreCampo']) || '').toUpperCase() === scenario.campoDestino.toUpperCase()
  );
  assert.ok(assigned, `asignacion debe incluir ${scenario.campoDestino}`);
  assert.equal(firstValue(assigned, ['soloLectura', 'SoloLectura']), true, 'campo asignado debe quedar soloLectura=true');
  assert.equal(firstValue(assigned, ['origen', 'Origen']), 'VALIDACION_DINAMICA', 'campo asignado debe declarar origen');

  const actualValue = String(firstValue(assigned, ['valor', 'Valor']) ?? '');
  const expectedValue = scenario.tamCampoDestino > 0
    ? String(scenario.valorFuente).slice(0, scenario.tamCampoDestino)
    : String(scenario.valorFuente);
  assert.equal(actualValue, expectedValue, 'valor asignado debe venir de la fila fuente real y respetar tam_campo');

  const invalidScriptResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/validacion-dinamica/asignar-campos'),
    headers,
    data: { ...request, IdScript: -1 }
  });
  assert.equal(invalidScriptResponse.statusCode, 400, JSON.stringify(invalidScriptResponse.data));
  assert.equal(firstValue(invalidScriptResponse.data, ['success', 'Success']), false, JSON.stringify(invalidScriptResponse.data));
  assert.match(
    String(firstValue(invalidScriptResponse.data, ['message', 'Message']) || ''),
    /VALIDACION_DINAMICA_REQUEST_INVALID/,
    'idScript invalido debe retornar error funcional controlado'
  );

  const unauthorizedResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/validacion-dinamica/asignar-campos'),
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    data: request
  });
  assert.ok([401, 400].includes(unauthorizedResponse.statusCode), JSON.stringify(unauthorizedResponse.data));

  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-342',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    user: process.env.E2E_USER ? 'E2E_USER configured' : 'missing',
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    discovery: {
      idScript: scenario.idScript,
      idPlantillaRadicacion: scenario.idPlantillaRadicacion,
      campoRadicacion: scenario.campoRadicacion,
      plantillaValidacion: scenario.plantillaValidacion,
      primaryKey: scenario.primaryKey,
      idRegistroValidacion: scenario.idRegistroValidacion,
      campoFuente: scenario.campoFuente,
      campoDestino: scenario.campoDestino,
      tipoCampoDestino: scenario.tipoCampoDestino,
      tamCampoDestino: scenario.tamCampoDestino
    },
    listaPlantilla: {
      httpStatus: listaResponse.statusCode,
      success: firstValue(listaResponse.data, ['success', 'Success']),
      totalCampos: listaData.length,
      dynamicDestinationNames
    },
    asignacion: {
      request,
      httpStatus: asignacionResponse.statusCode,
      success: firstValue(asignacionResponse.data, ['success', 'Success']),
      message: firstValue(asignacionResponse.data, ['message', 'Message']),
      requestId: firstValue(firstValue(asignacionResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
      metaStatus: firstValue(firstValue(asignacionResponse.data, ['meta', 'Meta']), ['status', 'Status']),
      cantidadCampos: campos.length,
      assigned: {
        nombreCampo: firstValue(assigned, ['nombreCampo', 'NombreCampo']),
        tipoCampo: firstValue(assigned, ['tipoCampo', 'TipoCampo']),
        valorLength: actualValue.length,
        expectedValueLength: expectedValue.length,
        soloLectura: firstValue(assigned, ['soloLectura', 'SoloLectura']),
        origen: firstValue(assigned, ['origen', 'Origen'])
      },
      sanitizedResponse: sanitizePayload(asignacionResponse.data)
    },
    negativos: {
      idScriptInvalido: {
        httpStatus: invalidScriptResponse.statusCode,
        success: firstValue(invalidScriptResponse.data, ['success', 'Success']),
        message: firstValue(invalidScriptResponse.data, ['message', 'Message']),
        requestId: firstValue(firstValue(invalidScriptResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
        metaStatus: firstValue(firstValue(invalidScriptResponse.data, ['meta', 'Meta']), ['status', 'Status']),
        sanitizedResponse: sanitizePayload(invalidScriptResponse.data)
      },
      sinToken: {
        httpStatus: unauthorizedResponse.statusCode,
        hasBody: unauthorizedResponse.data != null
      }
    }
  });

  t.diagnostic(`SCRUM-342 evidence: ${evidencePath}`);
  t.diagnostic(`SCRUM-342 scenario: idScript=${scenario.idScript}, campoDestino=${scenario.campoDestino}, idRegistroValidacion=${scenario.idRegistroValidacion}`);
  t.diagnostic(`SCRUM-342 assignment: status=${asignacionResponse.statusCode}, requestId=${firstValue(firstValue(asignacionResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']) || 'n/a'}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});

test('SCRUM-342 E2E live valida REMITENTE_COR hacia IDENTIFICACION_REMITENTE en plantilla 67', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM342_LIVE_E2E=1 y DB real para ejecutar' }, async (t) => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM342_MYSQL_CONNECTION_STRING or SCRUM341_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverRemitenteIdentificacionRemitenteScenario();
  assert.equal(scenario.idScript, 794);
  assert.equal(scenario.idPlantillaRadicacion, 67);
  assert.equal(scenario.campoRadicacion.toUpperCase(), 'REMITENTE_COR');
  assert.equal(scenario.campoDestino.toUpperCase(), 'IDENTIFICACION_REMITENTE');
  assert.equal(scenario.estadoDestino, 'OK', 'IDENTIFICACION_REMITENTE debe existir en detalle_plantilla_radicado de la plantilla 67');

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const request = {
    IdScript: scenario.idScript,
    IdPlantillaRadicacion: scenario.idPlantillaRadicacion,
    CampoRadicacion: scenario.campoRadicacion,
    IdRegistroValidacion: String(scenario.idRegistroValidacion)
  };

  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/validacion-dinamica/asignar-campos'),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: request
  });

  assert.equal(response.statusCode, 200, JSON.stringify(response.data));
  assert.equal(firstValue(response.data, ['success', 'Success']), true, JSON.stringify(response.data));

  const responseData = getData(response.data);
  const campos = firstValue(responseData, ['campos', 'Campos']);
  assert.ok(Array.isArray(campos), 'asignacion debe retornar data.campos');
  const assigned = campos.find((field) =>
    String(firstValue(field, ['nombreCampo', 'NombreCampo']) || '').toUpperCase() === 'IDENTIFICACION_REMITENTE'
  );
  assert.ok(assigned, 'asignacion debe incluir IDENTIFICACION_REMITENTE');
  assert.equal(firstValue(assigned, ['soloLectura', 'SoloLectura']), true, 'campo asignado debe quedar soloLectura=true');
  assert.equal(firstValue(assigned, ['origen', 'Origen']), 'VALIDACION_DINAMICA', 'campo asignado debe declarar origen');

  const evidencePath = writeRemitenteIdentificacionRemitenteEvidence({
    issueKey: 'SCRUM-342',
    scenarioName: 'remitente-identificacion-remitente',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    discovery: scenario,
    request,
    response: {
      httpStatus: response.statusCode,
      success: firstValue(response.data, ['success', 'Success']),
      message: firstValue(response.data, ['message', 'Message']),
      requestId: firstValue(firstValue(response.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
      metaStatus: firstValue(firstValue(response.data, ['meta', 'Meta']), ['status', 'Status']),
      assigned: {
        nombreCampo: firstValue(assigned, ['nombreCampo', 'NombreCampo']),
        tipoCampo: firstValue(assigned, ['tipoCampo', 'TipoCampo']),
        valorLength: String(firstValue(assigned, ['valor', 'Valor']) ?? '').length,
        soloLectura: firstValue(assigned, ['soloLectura', 'SoloLectura']),
        origen: firstValue(assigned, ['origen', 'Origen'])
      },
      sanitizedResponse: sanitizePayload(response.data)
    }
  });

  t.diagnostic(`SCRUM-342 remitente/identificacion evidence: ${evidencePath}`);
  t.diagnostic(`SCRUM-342 remitente/identificacion scenario: idScript=${scenario.idScript}, plantilla=${scenario.idPlantillaRadicacion}, destino=${scenario.campoDestino}, estadoDestino=${scenario.estadoDestino}`);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real remitente/identificacion');
});
