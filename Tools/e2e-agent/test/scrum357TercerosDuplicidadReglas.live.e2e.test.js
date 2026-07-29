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
  const campoUnico = metadata.find((campo) => campo.unico && campo.identificacion && campo.visible) ||
    metadata.find((campo) => campo.unico && campo.visible && !campo.primaryKey);
  const campoNombre = metadata.find((campo) => campo.nombreTercero && campo.visible)?.nombre;
  assert.ok(primaryKey, 'debe existir campo primary key');
  assert.ok(campoUnico, 'debe existir al menos un campo visible con Unico_campo=1');
  assert.ok(campoNombre, 'debe existir campo nombre para construir RowTom real');

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    primaryKey,
    campoUnico,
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
  return length ? String(value).slice(0, length) : value;
}

function buildCampos(scenario, marker, uniqueValue) {
  const campos = {};
  for (const campo of scenario.metadata) {
    if (campo.primaryKey) continue;
    if (!campo.obligatorio && !campo.identificacion && !campo.nombreTercero && !campo.correo) continue;
    if (campo.nombre === scenario.campoUnico.nombre) {
      campos[campo.nombre] = fit(uniqueValue, campo.tipo);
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
  return campos;
}

function ensureRule(scenario, marker) {
  const normalizador = scenario.campoUnico.identificacion ? 'NIT_BASE_DV' : 'TEXTO_BASICO';
  const comparador = scenario.campoUnico.identificacion ? 'BASE_IGUAL' : 'EXACTO_NORMALIZADO';
  const codigoRegla = `SCRUM357_E2E_${marker}`;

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
      'SCRUM357 E2E regla temporal',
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
      ${scenario.campoUnico.idCampo},
      'UNICO',
      '${normalizador}',
      '${comparador}',
      100,
      1,
      1,
      1,
      1,
      NOW()
    )
  `);

  return { idRegla, codigoRegla, normalizador, comparador };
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

test('SCRUM-357 E2E live bloquea duplicidad configurable en campo unico real', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM357_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM357_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const marker = String(Date.now());
  const rule = ensureRule(scenario, marker);
  const uniqueBase = scenario.campoUnico.identificacion ? `900${marker.slice(-6)}` : `SCRUM357-${marker}`;
  const firstUnique = scenario.campoUnico.identificacion ? `${uniqueBase}-8` : uniqueBase;
  const duplicateUnique = scenario.campoUnico.identificacion ? uniqueBase : uniqueBase.toLowerCase();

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
        Campos: buildCampos(scenario, marker, firstUnique)
      }
    });

    assert.equal(crearResponse.statusCode, 200, JSON.stringify(crearResponse.data));
    idRegistro = Number(firstValue(getData(crearResponse.data), ['idRegistro', 'IdRegistro']));
    assert.ok(idRegistro > 0, 'debe crear un tercero real');

    const duplicadoResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: buildCampos(scenario, `${marker}_DUP`, duplicateUnique)
      },
      validateStatus: () => true
    });

    assert.equal(duplicadoResponse.statusCode, 409, JSON.stringify(duplicadoResponse.data));
    assert.equal(firstValue(duplicadoResponse.data, ['success', 'Success']), false);
    const meta = firstValue(duplicadoResponse.data, ['meta', 'Meta']);
    assert.equal(firstValue(meta, ['status', 'Status']), 'TERCEROS_DUPLICIDAD_DETECTADA');
    const duplicidad = firstValue(getData(duplicadoResponse.data), ['duplicidad', 'Duplicidad']);
    assert.ok(duplicidad, 'response debe traer detalle Duplicidad');
    assert.equal(firstValue(duplicidad, ['codigoRegla', 'CodigoRegla']), rule.codigoRegla);

    const evidencePath = writeEvidence({
      scenario: {
        idScript: scenario.idScript,
        idPlantillaValidacion: scenario.idPlantillaValidacion,
        nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
        campoUnico: scenario.campoUnico.nombre,
        normalizador: rule.normalizador,
        comparador: rule.comparador
      },
      created: { idRegistro, firstUnique },
      duplicate: {
        duplicateUnique,
        statusCode: duplicadoResponse.statusCode,
        metaStatus: firstValue(meta, ['status', 'Status']),
        codigoRegla: firstValue(duplicidad, ['codigoRegla', 'CodigoRegla'])
      }
    });

    assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
  } finally {
    cleanup(scenario, rule, idRegistro);
  }
});
