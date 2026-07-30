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
const RUN_LIVE = process.env.RUN_SCRUM358_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB = Boolean(process.env.SCRUM358_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const ERROR_CODE = 'TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES';

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) continue;
    const parsed = JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
    const value = parsed?.ConnectionStrings?.[`MySqlConnection_${alias}`];
    if (value) return value;
  }
  return '';
}

function stripJsonComments(text) {
  return text
    .split(/\r?\n/)
    .map((line) => line.replace(/\s+\/\/.*$/, ''))
    .join('\n');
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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM358_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM358_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function rows(sql) {
  const output = query(sql);
  if (!output) return [];
  return output.split(/\r?\n/).filter(Boolean).map((line) => line.split('\t'));
}

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
}

function sqlNumberList(values) {
  const ids = Array.from(new Set(values.map((value) => Number(value)).filter((value) => Number.isInteger(value) && value > 0)));
  return ids.length ? ids.join(',') : '';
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
  const idScript = Number(process.env.SCRUM358_E2E_ID_SCRIPT || 794);
  const scriptRows = rows(`
    SELECT
      rsa.Id_Script,
      rsa.system_plantilla_radicado_id_Plantilla,
      pv.Id_Plantilla_Validacion,
      pv.Nombre_Plantilla,
      spr.Nombre_Plantilla_Radicado
    FROM ra_script_actividades rsa
    INNER JOIN relacion_script_plantilla rsp
      ON rsp.script_actividades_id_script = rsa.Id_Script
    INNER JOIN plantilla_validacion pv
      ON pv.Id_Plantilla_Validacion = rsp.Plantilla_Validacion_Id_Plantilla_Validacion
    INNER JOIN system_plantilla_radicado spr
      ON spr.id_Plantilla = rsa.system_plantilla_radicado_id_Plantilla
    WHERE rsa.Id_Script = ${idScript}
      AND rsa.Estado_Script = 1
      AND pv.Estado_Plantilla = 1
      AND COALESCE(spr.Nombre_Plantilla_Radicado, '') <> ''
    LIMIT 1
  `);
  assert.ok(scriptRows.length > 0, `debe existir script activo ${idScript} con plantilla validacion y radicacion`);

  const [
    resolvedIdScript,
    idPlantillaRadicacion,
    idPlantillaValidacion,
    nombrePlantillaValidacion,
    nombrePlantillaRadicacion
  ] = scriptRows[0];

  assert.match(nombrePlantillaValidacion, /^[A-Za-z_][A-Za-z0-9_]*$/, 'nombre de plantilla validacion debe ser identificador SQL');
  assert.match(nombrePlantillaRadicacion, /^[A-Za-z_][A-Za-z0-9_]*$/, 'nombre de plantilla radicacion debe ser identificador SQL');

  const radicacionColumn = scalar(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(nombrePlantillaRadicacion)}'
      AND COLUMN_NAME = 'Destinatario_Externo_id_Dest_Ext'
    LIMIT 1
  `);
  assert.equal(radicacionColumn, 'Destinatario_Externo_id_Dest_Ext', `${nombrePlantillaRadicacion} debe tener columna de remitente externo`);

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
  assert.ok(metadataRows.length > 0, 'debe existir metadata de campos para crear tercero');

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

  const primaryKeyValidacion = metadata.find((campo) => campo.primaryKey)?.nombre;
  assert.ok(primaryKeyValidacion, 'debe existir campo primary key de tercero');

  const primaryKeyRadicacion = scalar(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(nombrePlantillaRadicacion)}'
      AND COLUMN_KEY = 'PRI'
    ORDER BY ORDINAL_POSITION
    LIMIT 1
  `);
  assert.ok(primaryKeyRadicacion, `debe existir primary key en ${nombrePlantillaRadicacion}`);

  return {
    idScript: Number(resolvedIdScript),
    idPlantillaRadicacion: Number(idPlantillaRadicacion),
    idPlantillaValidacion: Number(idPlantillaValidacion),
    nombrePlantillaValidacion,
    nombrePlantillaRadicacion,
    primaryKeyValidacion,
    primaryKeyRadicacion,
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

function valueForField(campo, marker) {
  const tipo = String(campo.tipo || '').toUpperCase();
  if (campo.identificacion) return fit(`358${Date.now()}`, campo.tipo);
  if (campo.nombreTercero) return fit(`SCRUM358 E2E ${marker}`, campo.tipo);
  if (campo.correo) return fit(`scrum358.${marker.toLowerCase()}@example.com`, campo.tipo);
  if (tipo.startsWith('INT')) return 1;
  if (tipo.startsWith('DECIMAL') || tipo.startsWith('NUMERIC') || tipo.startsWith('DOUBLE') || tipo.startsWith('FLOAT')) return 1;
  if (tipo.startsWith('DATE')) return '2026-07-30';
  if (tipo.startsWith('DATETIME')) return '2026-07-30T12:00:00';
  return fit(`E2E ${marker}`, campo.tipo);
}

function buildCamposTercero(scenario, marker) {
  const campos = {};
  for (const campo of scenario.metadata) {
    if (campo.primaryKey) continue;
    if (!campo.obligatorio && !campo.identificacion && !campo.nombreTercero && !campo.correo) continue;
    campos[campo.nombre] = valueForField(campo, marker);
  }
  return campos;
}

function buildRadicacionPayload(scenario, terceroId, marker) {
  return {
    IdPlantilla: scenario.idPlantillaRadicacion,
    ASUNTO: `SCRUM358 bloqueo eliminar tercero ${marker}`,
    Remitente: {
      Nombre: `SCRUM358 E2E ${marker}`,
      id_Dest_Ext: Number(terceroId)
    },
    Destinatario: {
      Destinatario: process.env.SCRUM358_DESTINATARIO || 'Carolina Cruz Villareal Nunes',
      id_Remit_Dest_Int: Number(process.env.SCRUM358_ID_REMIT_DEST_INT || 136)
    },
    Tipo_tramite: {
      Descripcion: process.env.SCRUM358_TIPO_TRAMITE_DESCRIPCION || 'SOLICITUD DE AFILIACION',
      tipo_doc_entrante: Number(process.env.SCRUM358_TIPO_DOC_ENTRANTE || 302)
    },
    RE_flujo_trabajo: {
      NombreFlujo: '',
      id_tipo_flujo_workflow: 0
    },
    TipoRadicado: {
      TipoRadicacion: process.env.SCRUM358_TIPO_RADICACION || 'EXTERNA',
      IdTipoRadicado: Number(process.env.SCRUM358_ID_TIPO_RADICADO || 1)
    },
    TipoPlantillaRadicado: {
      TipoPlantillaRadicado: process.env.SCRUM358_TIPO_PLANTILLA_TEXTO || 'RADICACION',
      IdTipoPlantillaRdicado: Number(process.env.SCRUM358_ID_TIPO_PLANTILLA_RADICADO || 1)
    },
    expedienteRelacionado: {
      Expediente: '',
      idExpediente: 0
    },
    radicadoRelacionados: [
      {
        consecutivoRelacionadohijo: '',
        idregistroradicadohijo: 0,
        idplantillahijo: 0
      }
    ],
    ANEXOS_COR: `NO TIENE ${marker}`,
    FECHALIMITERESPUESTA: process.env.SCRUM358_FECHA_LIMITE || '2026-12-31',
    numeroFolios: Number(process.env.SCRUM358_NUMERO_FOLIOS || 1),
    Campos: [
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'IDENTIFICACION_REMITENTE', Valor: `358${String(Date.now()).slice(-9)}` },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'GRUPOSOCIAL', Valor: process.env.SCRUM358_GRUPO_SOCIAL || 'NO APLICA' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'MEDIORECEPCION', Valor: process.env.SCRUM358_MEDIO_RECEPCION || 'CORREO CONTRATADO' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'CODIGOCLIENTE', Valor: `358-${String(Date.now()).slice(-8)}` },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'PLACA', Valor: `358${String(Date.now()).slice(-5)}` }
    ]
  };
}

function findIdRadicado(data) {
  const returnData = data?.returnRegistraRadicacion ?? data?.ReturnRegistraRadicacion ?? {};
  const metadata = data?.metadataOperativa ?? data?.MetadataOperativa ?? {};
  return (
    data?.idRadicado ??
    data?.IdRadicado ??
    returnData?.idRadicado ??
    returnData?.IdRadicado ??
    metadata?.idRadicado ??
    metadata?.IdRadicado ??
    null
  );
}

function findIdRespuesta(data) {
  const metadata = data?.metadataOperativa ?? data?.MetadataOperativa ?? {};
  return (
    data?.idRespuestaRadicado ??
    data?.IdRespuestaRadicado ??
    data?.returnRegistraRadicacion?.idRespuestaRadicado ??
    data?.ReturnRegistraRadicacion?.IdRespuestaRadicado ??
    metadata?.idRespuestaRadicado ??
    metadata?.IdRespuestaRadicado ??
    null
  );
}

function resolveExistingColumn(tableName, candidates) {
  const names = candidates.map((candidate) => `'${sqlString(candidate)}'`).join(',');
  if (!names) return '';

  return scalar(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(tableName)}'
      AND COLUMN_NAME IN (${names})
    ORDER BY FIELD(COLUMN_NAME, ${names})
  `);
}

function deleteByIds(tableName, columnName, ids, cleanup) {
  const list = sqlNumberList(ids);
  if (!tableName || !columnName || !list) return;

  const count = Number(scalar(`SELECT COUNT(*) FROM ${tableName} WHERE ${columnName} IN (${list})`) || 0);
  if (count > 0) {
    query(`DELETE FROM ${tableName} WHERE ${columnName} IN (${list})`);
  }

  cleanup.push({ tableName, columnName, attemptedIds: ids.length, deletedRows: count });
}

function cleanupRadicacionRecords(scenario, respuestaIds, radicadoIds) {
  const cleanup = [];
  deleteByIds('ra_log_respuesta_radicado', resolveExistingColumn('ra_log_respuesta_radicado', ['id_respuesta', 'id_respuesta_radicado']), respuestaIds, cleanup);
  deleteByIds('ra_respuesta_radicado', 'ID_RESPUESTA_RADICADO', respuestaIds, cleanup);
  deleteByIds('ra_registro_pqr', resolveExistingColumn('ra_registro_pqr', ['id_radicado_plantilla', 'id_radicado']), radicadoIds, cleanup);
  deleteByIds('ra_rad_estados_modulo_radicacion', resolveExistingColumn('ra_rad_estados_modulo_radicacion', ['id_radicado', 'id_radicado_plantilla']), radicadoIds, cleanup);
  deleteByIds('ra_entr_relacion_radicados', resolveExistingColumn('ra_entr_relacion_radicados', ['id_radicado_plantilla', 'ID_RADICADO_PLANTILLA_PADRE']), radicadoIds, cleanup);
  deleteByIds('ra_registro_general_radicacion', resolveExistingColumn('ra_registro_general_radicacion', ['id_radicado_plantilla', 'id_radicado']), radicadoIds, cleanup);
  deleteByIds(scenario.nombrePlantillaRadicacion, scenario.primaryKeyRadicacion, radicadoIds, cleanup);
  return cleanup;
}

function sanitizePayload(payload) {
  if (!payload || typeof payload !== 'object') return payload;
  const clone = JSON.parse(JSON.stringify(payload)
    .replace(/Bearer\s+[A-Za-z0-9._-]+/g, 'Bearer ***')
    .replace(/SCRUM358[_\s][A-Za-z0-9_ -]+/g, 'SCRUM358 ***')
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
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-358-bloqueo-eliminar-tercero-radicado-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

async function deleteTercero(httpClient, config, headers, scenario, idRegistro) {
  return httpClient.request({
    method: 'DELETE',
    url: joinUrl(config.baseUrl, `/api/PlantillaRadicado/terceros/${idRegistro}`),
    headers,
    data: {
      IdScript: scenario.idScript
    }
  });
}

function cleanupTerceroDirect(scenario, idRegistro) {
  if (!idRegistro || process.env.SCRUM358_E2E_KEEP_TERCERO === '1') return false;
  query(`
    DELETE FROM ${scenario.nombrePlantillaValidacion}
    WHERE ${scenario.primaryKeyValidacion} = ${Number(idRegistro)}
    LIMIT 1
  `);
  return true;
}

test('SCRUM-358 E2E live bloquea eliminar tercero usado como remitente externo radicado', { skip: RUN_LIVE && HAS_DB ? false : 'set RUN_SCRUM358_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB) missing.push('SCRUM358_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  const scenario = discoverScenario();
  const marker = `SCRUM358_${Date.now()}`;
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
  let idRadicado = 0;
  let idRespuesta = 0;
  let cleanup = [];
  let cleanupDeleteResponse = null;
  let directTerceroCleanup = false;

  try {
    const crearResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/PlantillaRadicado/terceros'),
      headers,
      data: {
        IdScript: scenario.idScript,
        Campos: buildCamposTercero(scenario, marker)
      }
    });

    assert.equal(crearResponse.statusCode, 200, JSON.stringify(crearResponse.data));
    assert.equal(firstValue(crearResponse.data, ['success', 'Success']), true, JSON.stringify(crearResponse.data));
    idRegistro = Number(firstValue(getData(crearResponse.data), ['idRegistro', 'IdRegistro']));
    assert.ok(idRegistro > 0, 'crear tercero debe retornar IdRegistro');

    const radicacionPayload = buildRadicacionPayload(scenario, idRegistro, marker);
    const radicacionResponse = await httpClient.request({
      method: 'POST',
      url: joinUrl(config.baseUrl, '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1'),
      headers,
      data: radicacionPayload
    });

    const radicacionText = JSON.stringify(radicacionResponse.data);
    assert.ok(radicacionResponse.statusCode < 500, `radicacion no debe retornar 5xx: ${radicacionText}`);
    assert.equal(firstValue(radicacionResponse.data, ['success', 'Success']), true, `radicacion debe ser exitosa: ${radicacionText}`);

    const radicacionData = getData(radicacionResponse.data);
    idRadicado = Number(findIdRadicado(radicacionData) || 0);
    idRespuesta = Number(findIdRespuesta(radicacionData) || 0);
    assert.ok(idRadicado > 0, 'registrar-entrante debe retornar idRadicado');

    const radicadoReferenceRows = rows(`
      SELECT ${scenario.primaryKeyRadicacion}, Destinatario_Externo_id_Dest_Ext
      FROM ${scenario.nombrePlantillaRadicacion}
      WHERE ${scenario.primaryKeyRadicacion} = ${idRadicado}
        AND Destinatario_Externo_id_Dest_Ext = ${idRegistro}
      LIMIT 1
    `);
    assert.equal(radicadoReferenceRows.length, 1, 'BD debe registrar el tercero externo en Destinatario_Externo_id_Dest_Ext');

    const eliminarResponse = await deleteTercero(httpClient, config, headers, scenario, idRegistro);
    assert.equal(eliminarResponse.statusCode, 400, JSON.stringify(eliminarResponse.data));
    assert.equal(firstValue(eliminarResponse.data, ['success', 'Success']), false, JSON.stringify(eliminarResponse.data));
    assert.equal(firstValue(firstValue(eliminarResponse.data, ['meta', 'Meta']), ['status', 'Status']), ERROR_CODE, JSON.stringify(eliminarResponse.data));
    assert.equal(JSON.stringify(eliminarResponse.data).includes('remit_dest_interno_id_remit_dest_int'), false, 'response no debe exponer ni depender de la columna interna');

    const terceroStillExists = Number(scalar(`
      SELECT COUNT(*)
      FROM ${scenario.nombrePlantillaValidacion}
      WHERE ${scenario.primaryKeyValidacion} = ${idRegistro}
    `));
    assert.equal(terceroStillExists, 1, 'tercero debe seguir existiendo despues del bloqueo');

    cleanup = cleanupRadicacionRecords(
      scenario,
      idRespuesta > 0 ? [idRespuesta] : [],
      [idRadicado]);

    cleanupDeleteResponse = await deleteTercero(httpClient, config, headers, scenario, idRegistro);
    if (firstValue(cleanupDeleteResponse.data, ['success', 'Success']) !== true) {
      directTerceroCleanup = cleanupTerceroDirect(scenario, idRegistro);
    }

    const evidencePath = writeEvidence({
      issueKey: 'SCRUM-358',
      baseUrl: config.baseUrl,
      generatedAtUtc: new Date().toISOString(),
      login: {
        statusCode: loginResult.statusCode,
        durationMs: loginResult.durationMs
      },
      scenario: {
        idScript: scenario.idScript,
        idPlantillaValidacion: scenario.idPlantillaValidacion,
        nombrePlantillaValidacion: scenario.nombrePlantillaValidacion,
        idPlantillaRadicacion: scenario.idPlantillaRadicacion,
        nombrePlantillaRadicacion: scenario.nombrePlantillaRadicacion,
        primaryKeyValidacion: scenario.primaryKeyValidacion,
        primaryKeyRadicacion: scenario.primaryKeyRadicacion,
        blockingColumn: 'Destinatario_Externo_id_Dest_Ext'
      },
      created: {
        idRegistro,
        idRadicado,
        idRespuesta: idRespuesta || null
      },
      blockedDelete: {
        statusCode: eliminarResponse.statusCode,
        success: firstValue(eliminarResponse.data, ['success', 'Success']),
        metaStatus: firstValue(firstValue(eliminarResponse.data, ['meta', 'Meta']), ['status', 'Status']),
        sanitizedResponse: sanitizePayload(eliminarResponse.data),
        terceroStillExists: true
      },
      cleanup: {
        radicacion: cleanup,
        deleteAfterRadicacionCleanup: {
          statusCode: cleanupDeleteResponse.statusCode,
          success: firstValue(cleanupDeleteResponse.data, ['success', 'Success']),
          metaStatus: firstValue(firstValue(cleanupDeleteResponse.data, ['meta', 'Meta']), ['status', 'Status'])
        },
        directTerceroCleanup
      }
    });
    assert.ok(fs.existsSync(evidencePath), `evidencia E2E debe quedar escrita en ${evidencePath}`);
  } finally {
    if (idRadicado > 0 && cleanup.length === 0) {
      cleanupRadicacionRecords(scenario, idRespuesta > 0 ? [idRespuesta] : [], [idRadicado]);
    }
    if (idRegistro > 0 && cleanupDeleteResponse == null) {
      const cleanupResponse = await deleteTercero(httpClient, config, headers, scenario, idRegistro);
      if (firstValue(cleanupResponse.data, ['success', 'Success']) !== true) {
        cleanupTerceroDirect(scenario, idRegistro);
      }
    }
  }
});
