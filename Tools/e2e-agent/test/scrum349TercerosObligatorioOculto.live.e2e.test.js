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
const RUN_LIVE = process.env.RUN_SCRUM349_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM349_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM349_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM349_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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
  const idScript = Number(process.env.SCRUM349_E2E_ID_SCRIPT || 794);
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
      Id_campo_Plantilla,
      Nombre_Campo,
      Tipo_Campo,
      Obligatorio_Campo,
      Campo_Primari_Key,
      Campo_Iidenti_pqr,
      Campo_nombre_pqr,
      Campo_correo_electrnico_pqr,
      Visible_Campo_pqr,
      Orden_Campos
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
    ORDER BY Orden_Campos
  `);
  assert.ok(metadataRows.length > 0, 'debe existir metadata de campos para la plantilla');

  const metadata = metadataRows.map((row) => ({
    idCampoPlantilla: Number(row[0]),
    nombre: row[1],
    tipo: row[2] || '',
    obligatorio: Number(row[3]) === 1,
    primaryKey: Number(row[4]) === 1,
    identificacion: Number(row[5]) === 1,
    nombreTercero: Number(row[6]) === 1,
    correo: Number(row[7]) === 1,
    visiblePqr: Number(row[8]) === 1,
    orden: Number(row[9])
  }));

  const primaryKey = metadata.find((campo) => campo.primaryKey)?.nombre;
  const campoIdentificacion = metadata.find((campo) => campo.identificacion)?.nombre;
  const campoNombre = metadata.find((campo) => campo.nombreTercero)?.nombre;
  assert.ok(primaryKey, 'debe existir campo primary key configurado');
  assert.ok(campoIdentificacion, 'debe existir campo identificacion configurado');
  assert.ok(campoNombre, 'debe existir campo nombre configurado');

  const forcedFieldName = process.env.SCRUM349_E2E_HIDDEN_REQUIRED_FIELD;
  const candidate = forcedFieldName
    ? metadata.find((campo) => campo.nombre.toLowerCase() === forcedFieldName.toLowerCase())
    : metadata.find((campo) => !campo.primaryKey && !campo.identificacion && !campo.nombreTercero && !campo.correo && !campo.obligatorio)
      ?? metadata.find((campo) => !campo.primaryKey && !campo.identificacion && !campo.nombreTercero && !campo.correo);

  assert.ok(candidate, 'debe existir un campo no primary/identificacion/nombre/correo para ocultar como obligatorio');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    campoIdentificacion,
    campoNombre,
    metadata,
    candidate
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
  if (campo.identificacion) return fit(`349${Date.now()}`, campo.tipo);
  if (campo.nombreTercero) return fit(`SCRUM349 E2E ${marker}`, campo.tipo);
  if (campo.correo) return fit(`scrum349.${marker.toLowerCase()}@example.com`, campo.tipo);
  if (tipo.startsWith('INT')) return 1;
  if (tipo.startsWith('DECIMAL') || tipo.startsWith('NUMERIC') || tipo.startsWith('DOUBLE') || tipo.startsWith('FLOAT')) return 1;
  if (tipo.startsWith('DATE')) return '2026-07-24';
  if (tipo.startsWith('DATETIME')) return '2026-07-24T12:00:00';
  return fit(`E2E ${marker}`, campo.tipo);
}

function buildCampos(scenario, marker, omittedFieldName) {
  const campos = {};
  for (const campo of scenario.metadata) {
    if (campo.primaryKey || campo.nombre === omittedFieldName) continue;
    if (!campo.obligatorio && !campo.identificacion && !campo.nombreTercero && !campo.correo) continue;
    campos[campo.nombre] = valueForField(campo, marker);
  }
  return campos;
}

function updateCandidateMetadata(candidate, visiblePqr, obligatorio) {
  query(`
    UPDATE campos_plantilla_validacion
    SET Visible_Campo_pqr = ${Number(visiblePqr)}, Obligatorio_Campo = ${Number(obligatorio)}
    WHERE Id_campo_Plantilla = ${Number(candidate.idCampoPlantilla)}
    LIMIT 1
  `);
}

function restoreCandidateMetadata(candidate) {
  updateCandidateMetadata(candidate, candidate.visiblePqr ? 1 : 0, candidate.obligatorio ? 1 : 0);
}

function sanitizePayload(payload) {
  if (!payload || typeof payload !== 'object') return payload;
  const clone = JSON.parse(JSON.stringify(payload)
    .replace(/Bearer\s+[A-Za-z0-9._-]+/g, 'Bearer ***')
    .replace(/SCRUM349(?:[_\s]E2E)?[_\s][A-Za-z0-9_ -]+/g, 'SCRUM349 ***')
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
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-349-terceros-obligatorio-oculto-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

function cleanupCreatedRecord(scenario, idRegistro) {
  if (!idRegistro || process.env.SCRUM349_E2E_KEEP_RECORD === '1') return;
  query(`
    DELETE FROM ${scenario.nombrePlantillaValidacion}
    WHERE ${scenario.primaryKey} = ${Number(idRegistro)}
    LIMIT 1
  `);
}

test('SCRUM-349 E2E live valida que campo obligatorio oculto no bloquea crear ni actualizar terceros', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM349_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM349_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const marker = `SCRUM349_${Date.now()}`;
  const camposCrear = buildCampos(scenario, `${marker}_CREATE`, scenario.candidate.nombre);
  assert.ok(Object.keys(camposCrear).length > 0, 'debe construir campos para crear tercero omitiendo el campo candidato');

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
  let visibleRequiredCreateResponse;
  let visibleRequiredUpdateResponse;
  let hiddenRequiredCreateResponse;
  let hiddenRequiredUpdateResponse;

  try {
    updateCandidateMetadata(scenario.candidate, 1, 1);

    visibleRequiredCreateResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: camposCrear
      }
    });

    assert.equal(visibleRequiredCreateResponse.statusCode, 400, JSON.stringify(visibleRequiredCreateResponse.data));
    assert.equal(firstValue(visibleRequiredCreateResponse.data, ['success', 'Success']), false, JSON.stringify(visibleRequiredCreateResponse.data));
    assert.match(JSON.stringify(visibleRequiredCreateResponse.data), /TERCEROS_CREAR_REQUIRED_FIELD/);

    updateCandidateMetadata(scenario.candidate, 0, 1);

    hiddenRequiredCreateResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: camposCrear
      }
    });

    assert.equal(hiddenRequiredCreateResponse.statusCode, 200, JSON.stringify(hiddenRequiredCreateResponse.data));
    assert.equal(firstValue(hiddenRequiredCreateResponse.data, ['success', 'Success']), true, JSON.stringify(hiddenRequiredCreateResponse.data));
    const crearData = getData(hiddenRequiredCreateResponse.data);
    idRegistro = Number(firstValue(crearData, ['idRegistro', 'IdRegistro']));
    assert.ok(idRegistro > 0, 'crear con campo obligatorio oculto debe retornar IdRegistro');

    updateCandidateMetadata(scenario.candidate, 1, 1);

    const camposEditar = {
      ...camposCrear,
      [scenario.campoNombre]: fit(`SCRUM349 E2E ${marker} EDITADO`, scenario.metadata.find((campo) => campo.nombre === scenario.campoNombre)?.tipo)
    };

    visibleRequiredUpdateResponse = await httpClient.request({
      method: 'PUT',
      url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${idRegistro}`),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: camposEditar
      }
    });

    assert.equal(visibleRequiredUpdateResponse.statusCode, 400, JSON.stringify(visibleRequiredUpdateResponse.data));
    assert.equal(firstValue(visibleRequiredUpdateResponse.data, ['success', 'Success']), false, JSON.stringify(visibleRequiredUpdateResponse.data));
    assert.match(JSON.stringify(visibleRequiredUpdateResponse.data), /TERCEROS_EDITAR_REQUIRED_FIELD/);

    updateCandidateMetadata(scenario.candidate, 0, 1);

    hiddenRequiredUpdateResponse = await httpClient.request({
      method: 'PUT',
      url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${idRegistro}`),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: camposEditar
      }
    });

    assert.equal(hiddenRequiredUpdateResponse.statusCode, 200, JSON.stringify(hiddenRequiredUpdateResponse.data));
    assert.equal(firstValue(hiddenRequiredUpdateResponse.data, ['success', 'Success']), true, JSON.stringify(hiddenRequiredUpdateResponse.data));

    const persistedRows = rows(`
      SELECT ${scenario.primaryKey}, ${scenario.campoNombre}
      FROM ${scenario.nombrePlantillaValidacion}
      WHERE ${scenario.primaryKey} = ${idRegistro}
      LIMIT 1
    `);
    assert.equal(persistedRows.length, 1, 'registro actualizado debe existir en tabla dinamica');
    assert.equal(String(persistedRows[0][1]), String(camposEditar[scenario.campoNombre]));

    const evidencePath = writeEvidence({
      scenario: {
        idScript: scenario.idScript,
        idPlantillaValidacion: scenario.idPlantillaValidacion,
        nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
        primaryKey: scenario.primaryKey,
        campoNombre: scenario.campoNombre,
        hiddenRequiredField: scenario.candidate.nombre,
        hiddenRequiredFieldId: scenario.candidate.idCampoPlantilla,
        originalVisibleCampoPqr: scenario.candidate.visiblePqr ? 1 : 0,
        originalObligatorioCampo: scenario.candidate.obligatorio ? 1 : 0
      },
      visibleRequiredCreate: {
        statusCode: visibleRequiredCreateResponse.statusCode,
        sanitizedResponse: sanitizePayload(visibleRequiredCreateResponse.data)
      },
      hiddenRequiredCreate: {
        statusCode: hiddenRequiredCreateResponse.statusCode,
        idRegistro,
        requestId: firstValue(firstValue(hiddenRequiredCreateResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId'])
      },
      visibleRequiredUpdate: {
        statusCode: visibleRequiredUpdateResponse.statusCode,
        sanitizedResponse: sanitizePayload(visibleRequiredUpdateResponse.data)
      },
      hiddenRequiredUpdate: {
        statusCode: hiddenRequiredUpdateResponse.statusCode,
        requestId: firstValue(firstValue(hiddenRequiredUpdateResponse.data, ['meta', 'Meta']), ['requestId', 'RequestId']),
        persistenceVerified: true
      },
      cleanup: {
        keepRecord: process.env.SCRUM349_E2E_KEEP_RECORD === '1',
        metadataRestored: true
      }
    });
    assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
  } finally {
    restoreCandidateMetadata(scenario.candidate);
    cleanupCreatedRecord(scenario, idRegistro);
  }
});
