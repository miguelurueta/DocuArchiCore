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
const RUN_LIVE = process.env.RUN_SCRUM357_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM357_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM357_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM357_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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
  const idScript = Number(process.env.SCRUM357_E2E_ID_SCRIPT || 794);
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
    SELECT
      Id_campo_Plantilla,
      Nombre_Campo,
      Tipo_Campo,
      Obligatorio_Campo,
      Campo_Primari_Key,
      Campo_Iidenti_pqr,
      Campo_nombre_pqr,
      Campo_correo_electrnico_pqr,
      Visible_Campo,
      Unico_campo
    FROM campos_plantilla_validacion
    WHERE Plantilla_Validacion_Id_Plantilla_Validacion = ${Number(idPlantillaValidacion)}
    ORDER BY Orden_Campos, Id_campo_Plantilla
  `);
  assert.ok(metadataRows.length > 0, 'debe existir metadata real');

  const metadata = metadataRows.map((row) => ({
    idCampo: Number(row[0]),
    nombre: row[1],
    tipo: row[2] || '',
    obligatorio: Number(row[3]) === 1,
    primaryKey: Number(row[4]) === 1,
    identificacion: Number(row[5]) === 1,
    nombreTercero: Number(row[6]) === 1,
    correo: Number(row[7]) === 1,
    visible: Number(row[8]) === 1,
    unico: Number(row[9]) === 1
  }));

  const primaryKey = metadata.find((campo) => campo.primaryKey)?.nombre;
  const campoIdentificacion = metadata.find((campo) => campo.unico && campo.identificacion && campo.visible);
  const campoNombreUnico = metadata.find((campo) => campo.unico && campo.nombreTercero && campo.visible);
  const campoNoUnico = metadata.find((campo) => !campo.unico && campo.visible && !campo.primaryKey);
  const campoUnico = campoIdentificacion ||
    metadata.find((campo) => campo.unico && campo.visible && !campo.primaryKey);
  assert.ok(primaryKey, 'debe existir campo primary key');
  assert.ok(campoUnico, 'debe existir al menos un campo visible con Unico_campo=1');
  assert.ok(campoIdentificacion, 'debe existir campo identificacion unico para validar documento/NIT');
  assert.ok(campoNombreUnico, 'debe existir campo nombre unico para validar reglas de texto/nombre/tokens');
  assert.ok(campoNoUnico, 'debe existir campo visible no unico para validar que no bloquee');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    campoUnico,
    campoIdentificacion,
    campoNombreUnico,
    campoNoUnico,
    metadata
  };
}

function varcharLength(tipo) {
  const match = String(tipo || '').match(/^(?:VAR)?CHAR\((\d+)\)$/i);
  return match ? Number(match[1]) : null;
}

function fit(value, tipo) {
  const length = varcharLength(tipo);
  return length ? String(value).slice(0, length) : value;
}

function digitsFromMarker(marker, length = 6) {
  const digits = String(marker).replace(/\D/g, '');
  return digits.slice(-length).padStart(length, '0');
}

function buildCampos(scenario, marker, overrides = {}) {
  const campos = {};
  for (const campo of scenario.metadata) {
    if (campo.primaryKey) continue;
    if (!campo.obligatorio && !campo.identificacion && !campo.nombreTercero && !campo.correo) continue;
    if (Object.prototype.hasOwnProperty.call(overrides, campo.nombre)) {
      campos[campo.nombre] = fit(overrides[campo.nombre], campo.tipo);
    } else if (campo.identificacion) {
      campos[campo.nombre] = fit(`357${marker.slice(-8)}`, campo.tipo);
    } else if (campo.nombreTercero) {
      campos[campo.nombre] = fit(`SCRUM357 EMSA ${marker}`, campo.tipo);
    } else if (campo.correo) {
      campos[campo.nombre] = fit(`scrum357.${marker.toLowerCase()}@example.com`, campo.tipo);
    } else if (String(campo.tipo).toUpperCase().startsWith('DATE')) {
      campos[campo.nombre] = '2026-07-28';
    } else {
      campos[campo.nombre] = fit(`E2E ${marker}`, campo.tipo);
    }
  }
  for (const [field, value] of Object.entries(overrides)) {
    if (!Object.prototype.hasOwnProperty.call(campos, field)) {
      const meta = scenario.metadata.find((campo) => campo.nombre === field);
      campos[field] = fit(value, meta?.tipo);
    }
  }
  return campos;
}

function ensureRule(scenario, marker, campo, normalizador, comparador, requiereUnicoCampo = 1) {
  const codigoRegla = `SCRUM357_E2E_${marker}_${normalizador}_${comparador}`.replace(/[^A-Za-z0-9_]/g, '_').slice(0, 110);

  query(`
    INSERT INTO ra_tercero_regla_duplicidad (
      plantilla_validacion_id_plantilla_validacion,
      codigo_regla,
      nombre_regla,
      tipo_regla,
      accion,
      prioridad,
      evaluar_creacion,
      evaluar_edicion,
      activo,
      usuario_creacion,
      fecha_creacion
    )
    VALUES (
      ${scenario.idPlantillaValidacion},
      '${sqlString(codigoRegla)}',
      'SCRUM357 E2E ${sqlString(normalizador)} ${sqlString(comparador)}',
      'SIMPLE',
      'BLOQUEAR',
      1,
      1,
      1,
      1,
      'e2e',
      NOW()
    )
  `);

  const idRegla = Number(rows(`
    SELECT id_regla_duplicidad
    FROM ra_tercero_regla_duplicidad
    WHERE plantilla_validacion_id_plantilla_validacion = ${scenario.idPlantillaValidacion}
      AND codigo_regla = '${sqlString(codigoRegla)}'
    LIMIT 1
  `)[0][0]);

  query(`
    INSERT INTO ra_tercero_regla_duplicidad_campo (
      id_regla_duplicidad,
      id_campo_plantilla,
      rol_campo,
      codigo_normalizador,
      codigo_comparador,
      peso,
      orden_llave,
      obligatorio_para_regla,
      requiere_unico_campo,
      activo,
      fecha_creacion
    )
    VALUES (
      ${idRegla},
      ${campo.idCampo},
      'UNICO',
      '${normalizador}',
      '${comparador}',
      100,
      1,
      1,
      ${Number(requiereUnicoCampo)},
      1,
      NOW()
    )
  `);

  return { idRegla, codigoRegla, normalizador, comparador, campo: campo.nombre, requiereUnicoCampo: Number(requiereUnicoCampo) };
}

function cleanup(scenario, rule, idRegistro) {
  if (idRegistro && process.env.SCRUM357_E2E_KEEP_RECORD !== '1') {
    query(`DELETE FROM ${scenario.nombrePlantillaValidacion} WHERE ${scenario.primaryKey} = ${Number(idRegistro)} LIMIT 1`);
  }
  if (rule && process.env.SCRUM357_E2E_KEEP_RULE !== '1') {
    query(`DELETE FROM ra_tercero_regla_duplicidad WHERE id_regla_duplicidad = ${Number(rule.idRegla)} LIMIT 1`);
  }
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-357-terceros-duplicidad-reglas-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

async function createTercero(httpClient, config, headers, scenario, campos) {
  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
    headers,
    data: {
      IdScript: scenario.idScript,
      Campos: campos
    },
    validateStatus: () => true
  });

  return response;
}

async function updateTercero(httpClient, config, headers, scenario, idRegistro, campos) {
  return httpClient.request({
    method: 'PUT',
    url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${idRegistro}`),
    headers,
    data: {
      IdScript: scenario.idScript,
      Campos: campos
    },
    validateStatus: () => true
  });
}

function assertDuplicidad(response, rule) {
  assert.equal(response.statusCode, 409, JSON.stringify(response.data));
  assert.equal(firstValue(response.data, ['success', 'Success']), false);
  const meta = firstValue(response.data, ['meta', 'Meta']);
  assert.equal(firstValue(meta, ['status', 'Status']), 'TERCEROS_DUPLICIDAD_DETECTADA');
  const duplicidad = firstValue(getData(response.data), ['duplicidad', 'Duplicidad']);
  assert.ok(duplicidad, 'response debe traer detalle Duplicidad');
  assert.equal(firstValue(duplicidad, ['codigoRegla', 'CodigoRegla']), rule.codigoRegla);
  return {
    statusCode: response.statusCode,
    metaStatus: firstValue(meta, ['status', 'Status']),
    codigoRegla: firstValue(duplicidad, ['codigoRegla', 'CodigoRegla'])
  };
}

async function runCreateDuplicateCase(httpClient, config, headers, scenario, testCase, evidence) {
  const marker = `${Date.now()}_${testCase.name}`;
  const rule = ensureRule(scenario, marker, testCase.campo, testCase.normalizador, testCase.comparador);
  let idRegistro = 0;
  let idRegistroDuplicado = 0;

  try {
    const createOverrides = { [testCase.campo.nombre]: testCase.firstValue(marker) };
    const duplicateOverrides = { [testCase.campo.nombre]: testCase.duplicateValue(marker) };
    if (testCase.campo.nombre !== scenario.campoIdentificacion.nombre) {
      createOverrides[scenario.campoIdentificacion.nombre] = `357${String(Date.now()).slice(-9)}`;
      duplicateOverrides[scenario.campoIdentificacion.nombre] = `358${String(Date.now()).slice(-9)}`;
    }

    const crearResponse = await createTercero(
      httpClient,
      config,
      headers,
      scenario,
      buildCampos(scenario, marker, createOverrides));

    assert.equal(crearResponse.statusCode, 200, JSON.stringify(crearResponse.data));
    idRegistro = Number(firstValue(getData(crearResponse.data), ['idRegistro', 'IdRegistro']));
    assert.ok(idRegistro > 0, `${testCase.name}: debe crear tercero base real`);

    const duplicadoResponse = await createTercero(
      httpClient,
      config,
      headers,
      scenario,
      buildCampos(scenario, `${marker}_DUP`, duplicateOverrides));
    if (duplicadoResponse.statusCode === 200) {
      idRegistroDuplicado = Number(firstValue(getData(duplicadoResponse.data), ['idRegistro', 'IdRegistro']));
    }

    evidence.cases.push({
      name: testCase.name,
      field: testCase.campo.nombre,
      normalizador: testCase.normalizador,
      comparador: testCase.comparador,
      createdId: idRegistro,
      firstValue: testCase.firstValue(marker),
      duplicateValue: testCase.duplicateValue(marker),
      duplicate: assertDuplicidad(duplicadoResponse, rule)
    });
  } finally {
    cleanup(scenario, null, idRegistroDuplicado);
    cleanup(scenario, rule, idRegistro);
  }
}

async function runNonUniqueIgnoredCase(httpClient, config, headers, scenario, evidence) {
  const marker = `${Date.now()}_NON_UNIQUE`;
  const rule = ensureRule(scenario, marker, scenario.campoNoUnico, 'TEXTO_BASICO', 'EXACTO_NORMALIZADO', 1);
  const createdIds = [];

  try {
    const sharedNonUniqueValue = `NO_UNICO_${marker}`;
    const firstResponse = await createTercero(
      httpClient,
      config,
      headers,
      scenario,
      buildCampos(scenario, marker, {
        [scenario.campoNoUnico.nombre]: sharedNonUniqueValue,
        [scenario.campoIdentificacion.nombre]: `359${String(Date.now()).slice(-9)}`
      }));

    assert.equal(firstResponse.statusCode, 200, JSON.stringify(firstResponse.data));
    createdIds.push(Number(firstValue(getData(firstResponse.data), ['idRegistro', 'IdRegistro'])));

    const secondResponse = await createTercero(
      httpClient,
      config,
      headers,
      scenario,
      buildCampos(scenario, `${marker}_DUP`, {
        [scenario.campoNoUnico.nombre]: sharedNonUniqueValue,
        [scenario.campoIdentificacion.nombre]: `360${String(Date.now()).slice(-9)}`
      }));

    assert.equal(secondResponse.statusCode, 200, JSON.stringify(secondResponse.data));
    createdIds.push(Number(firstValue(getData(secondResponse.data), ['idRegistro', 'IdRegistro'])));

    evidence.cases.push({
      name: 'REQUIERE_UNICO_CAMPO_IGNORA_CAMPO_NO_UNICO',
      field: scenario.campoNoUnico.nombre,
      normalizador: rule.normalizador,
      comparador: rule.comparador,
      expected: 'No bloquea porque Unico_campo=0 y requiere_unico_campo=1',
      statusCode: secondResponse.statusCode
    });
  } finally {
    for (const id of createdIds) {
      cleanup(scenario, null, id);
    }
    cleanup(scenario, rule, 0);
  }
}

async function runEditDuplicateCase(httpClient, config, headers, scenario, evidence) {
  const marker = `${Date.now()}_EDIT`;
  const rule = ensureRule(scenario, marker, scenario.campoIdentificacion, 'NIT_BASE_DV', 'BASE_IGUAL');
  const createdIds = [];

  try {
    const base = `901${marker.slice(0, 6)}`;
    const firstResponse = await createTercero(
      httpClient,
      config,
      headers,
      scenario,
      buildCampos(scenario, marker, { [scenario.campoIdentificacion.nombre]: `${base}-8` }));
    assert.equal(firstResponse.statusCode, 200, JSON.stringify(firstResponse.data));
    const firstId = Number(firstValue(getData(firstResponse.data), ['idRegistro', 'IdRegistro']));
    createdIds.push(firstId);

    const secondResponse = await createTercero(
      httpClient,
      config,
      headers,
      scenario,
      buildCampos(scenario, `${marker}_B`, { [scenario.campoIdentificacion.nombre]: `902${marker.slice(0, 6)}-9` }));
    assert.equal(secondResponse.statusCode, 200, JSON.stringify(secondResponse.data));
    const secondId = Number(firstValue(getData(secondResponse.data), ['idRegistro', 'IdRegistro']));
    createdIds.push(secondId);

    const sameRecordResponse = await updateTercero(
      httpClient,
      config,
      headers,
      scenario,
      firstId,
      buildCampos(scenario, `${marker}_SELF`, { [scenario.campoIdentificacion.nombre]: `${base}-8` }));
    assert.equal(sameRecordResponse.statusCode, 200, JSON.stringify(sameRecordResponse.data));

    const duplicateUpdateResponse = await updateTercero(
      httpClient,
      config,
      headers,
      scenario,
      secondId,
      buildCampos(scenario, `${marker}_DUP_UPDATE`, { [scenario.campoIdentificacion.nombre]: base }));

    evidence.cases.push({
      name: 'EDITAR_EXCLUYE_MISMO_REGISTRO_Y_BLOQUEA_OTRO',
      field: scenario.campoIdentificacion.nombre,
      normalizador: rule.normalizador,
      comparador: rule.comparador,
      firstId,
      secondId,
      sameRecordStatusCode: sameRecordResponse.statusCode,
      duplicateUpdate: assertDuplicidad(duplicateUpdateResponse, rule)
    });
  } finally {
    for (const id of createdIds) {
      cleanup(scenario, null, id);
    }
    cleanup(scenario, rule, 0);
  }
}

test('SCRUM-357 E2E live valida cada regla configurable de duplicidad de tercero', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM357_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM357_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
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

  const evidence = {
    scenario: {
      idScript: scenario.idScript,
      idPlantillaValidacion: scenario.idPlantillaValidacion,
      nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
      campoIdentificacion: scenario.campoIdentificacion.nombre,
      campoNombreUnico: scenario.campoNombreUnico.nombre,
      campoNoUnico: scenario.campoNoUnico.nombre
    },
    cases: []
  };

  const cases = [
    {
      name: 'TEXTO_BASICO_EXACTO_NORMALIZADO',
      campo: scenario.campoNombreUnico,
      normalizador: 'TEXTO_BASICO',
      comparador: 'EXACTO_NORMALIZADO',
      firstValue: (marker) => ` EMSA   SERVICIOS ${marker} `,
      duplicateValue: (marker) => `emsa servicios ${marker}`
    },
    {
      name: 'DOCUMENTO_COLOMBIA_EXACTO_NORMALIZADO',
      campo: scenario.campoIdentificacion,
      normalizador: 'DOCUMENTO_COLOMBIA',
      comparador: 'EXACTO_NORMALIZADO',
      firstValue: (marker) => `NIT 900.${digitsFromMarker(marker).slice(0, 3)}.${digitsFromMarker(marker).slice(3)}-8`,
      duplicateValue: (marker) => `900${digitsFromMarker(marker)}8`
    },
    {
      name: 'NIT_BASE_DV_BASE_IGUAL',
      campo: scenario.campoIdentificacion,
      normalizador: 'NIT_BASE_DV',
      comparador: 'BASE_IGUAL',
      firstValue: (marker) => `901${digitsFromMarker(marker)}-8`,
      duplicateValue: (marker) => `901${digitsFromMarker(marker)}`
    },
    {
      name: 'NOMBRE_TERCERO_EXACTO_NORMALIZADO',
      campo: scenario.campoNombreUnico,
      normalizador: 'NOMBRE_TERCERO',
      comparador: 'EXACTO_NORMALIZADO',
      firstValue: (marker) => `José   Pérez ${marker}`,
      duplicateValue: (marker) => `JOSE PEREZ ${marker}`
    },
    {
      name: 'NOMBRE_SIN_SUFIJO_JURIDICO_EXACTO_NORMALIZADO',
      campo: scenario.campoNombreUnico,
      normalizador: 'NOMBRE_SIN_SUFIJO_JURIDICO',
      comparador: 'EXACTO_NORMALIZADO',
      firstValue: (marker) => `EMSA ${marker} SAS`,
      duplicateValue: (marker) => `EMSA ${marker}`
    },
    {
      name: 'EMAIL_EXACTO_NORMALIZADO',
      campo: scenario.campoNombreUnico,
      normalizador: 'EMAIL',
      comparador: 'EXACTO_NORMALIZADO',
      firstValue: (marker) => `CONTACTO.${marker}@EXAMPLE.COM`,
      duplicateValue: (marker) => `contacto.${marker}@example.com`
    },
    {
      name: 'TOKENS_COMPARADOR',
      campo: scenario.campoNombreUnico,
      normalizador: 'TEXTO_BASICO',
      comparador: 'TOKENS',
      firstValue: (marker) => `ALFA BETA ${marker}`,
      duplicateValue: (marker) => `${marker} BETA ALFA`
    }
  ];

  for (const testCase of cases) {
    await runCreateDuplicateCase(httpClient, config, headers, scenario, testCase, evidence);
  }

  await runNonUniqueIgnoredCase(httpClient, config, headers, scenario, evidence);
  await runEditDuplicateCase(httpClient, config, headers, scenario, evidence);

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
  assert.equal(evidence.cases.length, 9, 'debe validar 7 reglas de normalizacion/comparacion, campo no unico y edicion');
});
