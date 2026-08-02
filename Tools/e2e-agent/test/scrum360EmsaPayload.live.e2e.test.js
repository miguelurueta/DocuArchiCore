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
const RUN_LIVE = process.env.RUN_SCRUM360_EMSA_PAYLOAD_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM360_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

const FRONT_PAYLOAD = {
  modal: {
    titulo: 'Crear remitente',
    modoInferido: 'edicion',
    mensaje: {
      tipo: 'error',
      texto: 'Ya existe un tercero con datos equivalentes.'
    },
    acciones: ['Cancelar', 'Guardar cambios']
  },
  tercero: {
    Nombre_Remitente: 'EMSA',
    IDENTIFICACION: '8920022106',
    Direccion_Dest: 'Calle 41 No. 32 - 29 Centro',
    CORREO_ELECTRONICO: 'maum_maum@hotmail.com',
    Telefono: '6626722',
    ubicacion: {
      pais: 'COLOMBIA',
      departamento: 'META',
      municipio: 'VILLAVICENCIO'
    }
  }
};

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM360_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM360_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function getMeta(payload) {
  return firstValue(payload, ['meta', 'Meta']) ?? null;
}

function getMetaStatus(payload) {
  return firstValue(getMeta(payload), ['status', 'Status']);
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
  const idScript = Number(process.env.SCRUM360_E2E_ID_SCRIPT || 794);
  const scriptRows = rows(`
    SELECT rsa.Id_Script, pv.Id_Plantilla_Validacion, pv.Nombre_Plantilla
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
  assert.match(nombrePlantillaValidacion, /^[A-Za-z_][A-Za-z0-9_]*$/);

  const metadataRows = rows(`
    SELECT Nombre_Campo, Campo_Primari_Key, Campo_Iidenti_pqr, Campo_nombre_pqr
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
    ORDER BY Orden_Campos
  `);
  const metadata = metadataRows.map((row) => ({
    nombre: row[0],
    primaryKey: Number(row[1]) === 1,
    identificacion: Number(row[2]) === 1,
    nombreTercero: Number(row[3]) === 1
  }));

  const primaryKey = metadata.find((campo) => campo.primaryKey)?.nombre;
  const campoIdentificacion = metadata.find((campo) => campo.identificacion)?.nombre;
  const campoNombre = metadata.find((campo) => campo.nombreTercero)?.nombre;
  assert.ok(primaryKey, 'debe existir campo primary key');
  assert.ok(campoIdentificacion, 'debe existir campo identificacion');
  assert.ok(campoNombre, 'debe existir campo nombre tercero');

  const emsaRows = rows(`
    SELECT ${primaryKey}, ${campoNombre}, ${campoIdentificacion}
    FROM ${nombrePlantillaValidacion}
    WHERE ${campoNombre} = 'EMSA'
       OR ${campoIdentificacion} = '8920022106'
    ORDER BY ${primaryKey}
    LIMIT 5
  `);
  assert.ok(emsaRows.length > 0, 'debe existir EMSA real o NIT 8920022106 real');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    campoIdentificacion,
    campoNombre,
    baseRows: emsaRows.map((row) => ({
      idRegistro: Number(row[0]),
      nombre: row[1],
      identificacion: row[2]
    }))
  };
}

function buildBackendPayload(scenario) {
  return {
    IdScript: scenario.idScript,
    Campos: {
      Nombre_Remitente: FRONT_PAYLOAD.tercero.Nombre_Remitente,
      IDENTIFICACION: FRONT_PAYLOAD.tercero.IDENTIFICACION,
      Direccion_Dest: FRONT_PAYLOAD.tercero.Direccion_Dest,
      CORREO_ELECTRONICO: FRONT_PAYLOAD.tercero.CORREO_ELECTRONICO,
      Telefono: FRONT_PAYLOAD.tercero.Telefono,
      Pais: FRONT_PAYLOAD.tercero.ubicacion.pais,
      Departemento: FRONT_PAYLOAD.tercero.ubicacion.departamento,
      Municipio: FRONT_PAYLOAD.tercero.ubicacion.municipio
    }
  };
}

function sanitizeResponse(response) {
  const payload = response?.data ? JSON.parse(JSON.stringify(response.data)) : null;
  const data = getData(payload);
  const duplicidad = data ? firstValue(data, ['duplicidad', 'Duplicidad']) : null;
  const homonimia = data ? firstValue(data, ['homonimia', 'Homonimia']) : null;
  return {
    statusCode: response.statusCode,
    success: firstValue(payload, ['success', 'Success']),
    metaStatus: getMetaStatus(payload),
    message: firstValue(payload, ['message', 'Message']),
    duplicidadCodigoRegla: firstValue(duplicidad, ['codigoRegla', 'CodigoRegla']),
    homonimiaCodigoRegla: firstValue(homonimia, ['codigoRegla', 'CodigoRegla']),
    duplicidadCandidatos: countCandidates(duplicidad),
    homonimiaCandidatos: countCandidates(homonimia)
  };
}

function countCandidates(value) {
  const candidates = firstValue(value, ['candidatos', 'Candidatos']);
  return Array.isArray(candidates) ? candidates.length : 0;
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-360-emsa-payload-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`);
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-360 E2E live reproduce payload EMSA y valida contrato backend', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM360_EMSA_PAYLOAD_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM360_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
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

  const frontendRawResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
    headers,
    data: FRONT_PAYLOAD,
    validateStatus: () => true
  });

  const backendResponse = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
    headers,
    data: buildBackendPayload(scenario),
    validateStatus: () => true
  });

  const evidencePath = writeEvidence({
    executedAt: new Date().toISOString(),
    scenario: {
      idScript: scenario.idScript,
      idPlantillaValidacion: scenario.idPlantillaValidacion,
      tabla: scenario.nombrePlantillaValidacion,
      primaryKey: scenario.primaryKey,
      campoNombre: scenario.campoNombre,
      campoIdentificacion: scenario.campoIdentificacion,
      baseRows: scenario.baseRows
    },
    input: {
      modal: FRONT_PAYLOAD.modal,
      tercero: {
        Nombre_Remitente: FRONT_PAYLOAD.tercero.Nombre_Remitente,
        IDENTIFICACION: FRONT_PAYLOAD.tercero.IDENTIFICACION,
        Direccion_Dest: FRONT_PAYLOAD.tercero.Direccion_Dest,
        CORREO_ELECTRONICO: '***redacted***',
        Telefono: FRONT_PAYLOAD.tercero.Telefono,
        ubicacion: FRONT_PAYLOAD.tercero.ubicacion
      }
    },
    frontendRawResponse: sanitizeResponse(frontendRawResponse),
    backendContractResponse: sanitizeResponse(backendResponse),
    conclusion: {
      frontendShapeIsBackendContract: false,
      expectedFrontendMapping: 'POST debe enviar { IdScript, Campos } y ubicacion debe mapear a Pais, Departemento, Municipio.',
      backendObservedStatus: getMetaStatus(backendResponse.data)
    }
  });

  console.log(`\nDetalle E2E SCRUM-360 EMSA payload: ${evidencePath}`);
  console.log(`- Front raw http=${frontendRawResponse.statusCode} status=${getMetaStatus(frontendRawResponse.data)}`);
  console.log(`- Backend contract http=${backendResponse.statusCode} status=${getMetaStatus(backendResponse.data)}`);

  assert.notEqual(frontendRawResponse.statusCode, 200, 'payload modal/tercero no debe aceptarse como contrato backend');
  assert.notEqual(backendResponse.statusCode, 200, 'crear EMSA con NIT existente no debe persistir silenciosamente');
  assert.match(
    String(getMetaStatus(backendResponse.data)),
    /^TERCEROS_(DUPLICIDAD|HOMONIMIA)_/,
    JSON.stringify(backendResponse.data)
  );
});
