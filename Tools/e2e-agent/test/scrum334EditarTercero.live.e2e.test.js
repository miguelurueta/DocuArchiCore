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
const RUN_LIVE = process.env.RUN_SCRUM334_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM334_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM334_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM334_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function discoverScenario() {
  const idScript = Number(process.env.SCRUM334_E2E_ID_SCRIPT || 794);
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
    SELECT
      Nombre_Campo,
      Tipo_Campo,
      Obligatorio_Campo,
      Campo_Primari_Key,
      Campo_Iidenti_pqr,
      Campo_nombre_pqr,
      Campo_correo_electrnico_pqr,
      Visible_Campo,
      Orden_Campos
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
    ORDER BY Orden_Campos
  `);
  assert.ok(metadataRows.length > 0, 'debe existir metadata de campos para la plantilla');

  const metadata = metadataRows.map((row) => ({
    nombre: row[0],
    tipo: row[1] || '',
    obligatorio: Number(row[2]) === 1,
    primaryKey: Number(row[3]) === 1,
    identificacion: Number(row[4]) === 1,
    nombreTercero: Number(row[5]) === 1,
    correo: Number(row[6]) === 1,
    visible: Number(row[7]) === 1,
    orden: Number(row[8])
  }));

  const primaryKey = metadata.find((campo) => campo.primaryKey)?.nombre;
  const campoIdentificacion = metadata.find((campo) => campo.identificacion)?.nombre;
  const campoNombre = metadata.find((campo) => campo.nombreTercero)?.nombre;
  assert.ok(primaryKey, 'debe existir campo primary key configurado');
  assert.ok(campoIdentificacion, 'debe existir campo identificacion configurado');
  assert.ok(campoNombre, 'debe existir campo nombre configurado');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    campoIdentificacion,
    campoNombre,
    metadata
  };
}

function varcharLength(tipo) {
  const match = String(tipo || '').match(/^(?:VAR)?CHAR\((\d+)\)$/i);
  return match ? Number(match[1]) : null;
}

function fit(value, tipo) {
  const length = varcharLength(tipo);
  if (!length) return value;
  return String(value).slice(0, length);
}

function valueForField(campo, marker) {
  const tipo = String(campo.tipo || '').toUpperCase();
  if (campo.identificacion) return fit(`334${Date.now()}`, campo.tipo);
  if (campo.nombreTercero) return fit(`SCRUM334 E2E ${marker}`, campo.tipo);
  if (campo.correo) return fit(`scrum334.${marker.toLowerCase()}@example.com`, campo.tipo);
  if (tipo.startsWith('INT')) return 1;
  if (tipo.startsWith('DECIMAL') || tipo.startsWith('NUMERIC') || tipo.startsWith('DOUBLE') || tipo.startsWith('FLOAT')) return 1;
  if (tipo.startsWith('DATE')) return '2026-07-22';
  if (tipo.startsWith('DATETIME')) return '2026-07-22T12:00:00';
  return fit(`E2E ${marker}`, campo.tipo);
}

function buildCampos(scenario, marker) {
  const campos = {};
  for (const campo of scenario.metadata) {
    if (campo.primaryKey) continue;
    if (!campo.obligatorio && !campo.identificacion && !campo.nombreTercero && !campo.correo) continue;
    campos[campo.nombre] = valueForField(campo, marker);
  }
  return campos;
}

function sanitizePayload(payload) {
  if (!payload || typeof payload !== 'object') return payload;
  const clone = JSON.parse(JSON.stringify(payload)
    .replace(/Bearer\s+[A-Za-z0-9._-]+/g, 'Bearer ***')
    .replace(/SCRUM334(?:[_\s]E2E)?[_\s][A-Za-z0-9_ -]+/g, 'SCRUM334 ***')
    .replace(/valor '[^']+'/gi, "valor '***redacted***'"));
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
    if (['campos', 'Campos', 'texValue', 'TexValue'].includes(key)) {
      value[key] = '***redacted***';
    } else {
      redactValues(value[key]);
    }
  }
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-334-editar-tercero-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

function cleanupCreatedRecord(scenario, idRegistro) {
  if (!idRegistro || process.env.SCRUM334_E2E_KEEP_RECORD === '1') return;
  query(`
    DELETE FROM ${scenario.nombrePlantillaValidacion}
    WHERE ${scenario.primaryKey} = ${Number(idRegistro)}
    LIMIT 1
  `);
}

test('SCRUM-334 E2E live edita tercero real, verifica persistencia y bloquea primary key', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM334_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM334_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const marker = `SCRUM334_${Date.now()}`;
  const camposCrear = buildCampos(scenario, `${marker}_CREATE`);
  const camposEditar = {
    ...camposCrear,
    [scenario.campoNombre]: fit(`SCRUM334 E2E ${marker} EDITADO`, scenario.metadata.find((campo) => campo.nombre === scenario.campoNombre)?.tipo)
  };
  assert.ok(Object.keys(camposCrear).length > 0, 'debe construir campos para crear tercero');
  assert.notEqual(String(camposEditar[scenario.campoNombre]), String(camposCrear[scenario.campoNombre]));

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const headers = {
    Authorization: `Bearer ${loginResult.token}`,
    Accept: 'application/json',
    'Content-Type': 'application/json'
  };

  let idRegistro = 0;
  try {
    const crearResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: camposCrear
      }
    });

    assert.equal(crearResponse.statusCode, 200, JSON.stringify(crearResponse.data));
    assert.equal(firstValue(crearResponse.data, ['success', 'Success']), true, JSON.stringify(crearResponse.data));
    const crearData = getData(crearResponse.data);
    idRegistro = Number(firstValue(crearData, ['idRegistro', 'IdRegistro']));
    assert.ok(idRegistro > 0, 'crear tercero debe retornar IdRegistro');

    const editarResponse = await httpClient.request({
      method: 'PUT',
      url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${idRegistro}`),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: camposEditar
      }
    });

    assert.equal(editarResponse.statusCode, 200, JSON.stringify(editarResponse.data));
    assert.equal(firstValue(editarResponse.data, ['success', 'Success']), true, JSON.stringify(editarResponse.data));
    const editarData = getData(editarResponse.data);
    assert.equal(Number(firstValue(editarData, ['idRegistro', 'IdRegistro'])), idRegistro);
    const rowTom = firstValue(editarData, ['rowTom', 'RowTom']);
    assert.ok(rowTom, 'editar tercero debe retornar rowTom');

    const persistedRows = rows(`
      SELECT ${scenario.primaryKey}, ${scenario.campoIdentificacion}, ${scenario.campoNombre}
      FROM ${scenario.nombrePlantillaValidacion}
      WHERE ${scenario.primaryKey} = ${idRegistro}
      LIMIT 1
    `);
    assert.equal(persistedRows.length, 1, 'registro editado debe existir en tabla dinamica');
    assert.equal(String(persistedRows[0][1]), String(camposEditar[scenario.campoIdentificacion]));
    assert.equal(String(persistedRows[0][2]), String(camposEditar[scenario.campoNombre]));

    const primaryKeyResponse = await httpClient.request({
      method: 'PUT',
      url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${idRegistro}`),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: {
          [scenario.primaryKey]: idRegistro + 1,
          [scenario.campoNombre]: camposEditar[scenario.campoNombre]
        }
      }
    });

    assert.equal(primaryKeyResponse.statusCode, 400, JSON.stringify(primaryKeyResponse.data));
    assert.equal(firstValue(primaryKeyResponse.data, ['success', 'Success']), false, JSON.stringify(primaryKeyResponse.data));
    assert.match(JSON.stringify(primaryKeyResponse.data), /TERCEROS_EDITAR_PRIMARY_KEY_CHANGE_FORBIDDEN/);

    const evidencePath = writeEvidence({
      scenario: {
        idScript: scenario.idScript,
        idPlantillaValidacion: scenario.idPlantillaValidacion,
        nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
        primaryKey: scenario.primaryKey,
        campoIdentificacion: scenario.campoIdentificacion,
        campoNombre: scenario.campoNombre
      },
      crear: {
        statusCode: crearResponse.statusCode,
        idRegistro,
        requestId: firstValue(firstValue(crearResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId'])
      },
      editar: {
        statusCode: editarResponse.statusCode,
        requestId: firstValue(firstValue(editarResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
        rowTom: sanitizePayload(rowTom),
        persistenceVerified: true
      },
      primaryKeyForbidden: {
        statusCode: primaryKeyResponse.statusCode,
        success: firstValue(primaryKeyResponse.data, ['success', 'Success']),
        requestId: firstValue(firstValue(primaryKeyResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
        sanitizedResponse: sanitizePayload(primaryKeyResponse.data)
      },
      cleanup: {
        keepRecord: process.env.SCRUM334_E2E_KEEP_RECORD === '1'
      }
    });
    assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
  } finally {
    cleanupCreatedRecord(scenario, idRegistro);
  }
});
