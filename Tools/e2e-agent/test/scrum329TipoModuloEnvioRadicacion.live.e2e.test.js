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
const RUN_LIVE = process.env.RUN_SCRUM329_LIVE_E2E === '1';
const SKIP_CLEANUP = process.env.SCRUM329_SKIP_CLEANUP === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const WORKFLOW_ALIAS = process.env.E2E_WORKFLOW_ALIAS || 'WF';
const DEFAULT_DUMP_PATH = path.resolve(repoRoot, '..', 'e2e-dumps', 'radicacion-entrante-e2e-20260711-070737-908.json');
const DUMP_PATH = process.env.SCRUM329_E2E_DUMP_PATH || DEFAULT_DUMP_PATH;
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const APPSETTINGS_WORKFLOW_CONNECTION_STRING = loadAppSettingsConnectionString(WORKFLOW_ALIAS);
const HAS_DB_ENV = Boolean(process.env.SCRUM329_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const HAS_WORKFLOW_DB_ENV = Boolean(process.env.SCRUM329_MYSQL_WORKFLOW_CONNECTION_STRING || APPSETTINGS_WORKFLOW_CONNECTION_STRING);

function stripJsonComments(text) {
  return text
    .split(/\r?\n/)
    .map((line) => line.replace(/\s+\/\/.*$/, ''))
    .join('\n');
}

function loadAppSettings(fileName) {
  const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
  if (!fs.existsSync(filePath)) return null;
  return JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
}

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const parsed = loadAppSettings(fileName);
    const value = parsed?.ConnectionStrings?.[`MySqlConnection_${alias}`];
    if (value) return value;
  }
  return '';
}

function isE2EDumpEnabled() {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const parsed = loadAppSettings(fileName);
    if (parsed?.Radicacion?.E2ERequestDump?.Enabled === true) return true;
  }
  return false;
}

function query(sql, connectionString = process.env.SCRUM329_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING) {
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
        SCRUM307_MYSQL_CONNECTION_STRING: connectionString,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM329_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql, connectionString) {
  const output = query(sql, connectionString);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function workflowConnectionString() {
  return process.env.SCRUM329_MYSQL_WORKFLOW_CONNECTION_STRING || APPSETTINGS_WORKFLOW_CONNECTION_STRING;
}

function scalarWorkflow(sql) {
  return scalar(sql, workflowConnectionString());
}

function sqlString(value) {
  return String(value ?? '').replace(/'/g, "''");
}

function sqlNumberList(values) {
  const ids = Array.from(new Set(values.map((value) => Number(value)).filter((value) => Number.isInteger(value) && value > 0)));
  return ids.length ? ids.join(',') : '';
}

function resolveExistingColumn(tableName, candidates) {
  const names = candidates.map((candidate) => `'${sqlString(candidate)}'`).join(',');
  const output = query(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(tableName)}'
      AND COLUMN_NAME IN (${names})
    ORDER BY FIELD(COLUMN_NAME, ${names})
    LIMIT 1
  `);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function resolvePlantillaTableName(idPlantilla) {
  const tableName = scalar(`
    SELECT Nombre_Plantilla_Radicado
    FROM system_plantilla_radicado
    WHERE id_Plantilla = ${Number(idPlantilla || 0)}
    LIMIT 1
  `);
  return /^[A-Za-z0-9_]+$/.test(tableName) ? tableName : '';
}

function resolvePrimaryKeyColumn(tableName) {
  if (!tableName) return '';

  return scalar(`
    SELECT COLUMN_NAME
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = '${sqlString(tableName)}'
      AND COLUMN_KEY = 'PRI'
    ORDER BY ORDINAL_POSITION
    LIMIT 1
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

function deleteWorkflowTask(idTareaWorkflow, cleanup) {
  const id = Number(idTareaWorkflow || 0);
  if (!id || !HAS_WORKFLOW_DB_ENV) return;

  const conn = workflowConnectionString();
  const nombreRuta = scalar(`
    SELECT rw.Nombre_Ruta
    FROM INICIO_TAREAS_WORKFLOW itw
    INNER JOIN rutas_workflow rw ON rw.id_Ruta = itw.Rutas_Workflow_id_Ruta
    WHERE itw.ID_TAREA = ${id}
    LIMIT 1
  `, conn);
  const tablaRuta = /^[A-Za-z0-9_]+$/.test(nombreRuta) ? `DAT_ADIC_TAR${nombreRuta}` : '';

  if (tablaRuta) {
    query(`DELETE FROM ${tablaRuta} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA = ${id}`, conn);
  }
  query(`DELETE FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea = ${id}`, conn);
  query(`DELETE FROM INICIO_TAREAS_WORKFLOW WHERE ID_TAREA = ${id}`, conn);
  cleanup.push({ workflowCleanup: true, idTareaWorkflow: id, tablaRuta: tablaRuta || null });
}

function cleanupCreatedRecords(payload, idRadicadoPlantilla, idPlantilla) {
  const cleanup = [];
  const radicadoIds = [Number(idRadicadoPlantilla || 0)];

  deleteByIds('ra_registro_pqr', resolveExistingColumn('ra_registro_pqr', ['id_radicado_plantilla', 'id_radicado']), radicadoIds, cleanup);
  deleteByIds('ra_rad_estados_modulo_radicacion', resolveExistingColumn('ra_rad_estados_modulo_radicacion', ['id_radicado', 'id_radicado_plantilla']), radicadoIds, cleanup);
  deleteByIds('ra_entr_relacion_radicados', resolveExistingColumn('ra_entr_relacion_radicados', ['id_radicado_plantilla', 'ID_RADICADO_PLANTILLA_PADRE']), radicadoIds, cleanup);
  deleteByIds('ra_registro_general_radicacion', resolveExistingColumn('ra_registro_general_radicacion', ['id_radicado_plantilla', 'id_radicado']), radicadoIds, cleanup);

  const plantillaTable = resolvePlantillaTableName(idPlantilla || getCaseInsensitive(payload, 'IdPlantilla'));
  const plantillaPk = resolvePrimaryKeyColumn(plantillaTable);
  deleteByIds(plantillaTable, plantillaPk, radicadoIds, cleanup);

  return cleanup;
}

function readEstadoModulo(idRadicado, estadoColumn) {
  const output = query(`
    SELECT id_estado_radicado, estado, COALESCE(id_tarea_workflow, 0), consecutivo_radicado, COALESCE(tipo_plantilla_radicado, 0)
    FROM ra_rad_estados_modulo_radicacion
    WHERE ${estadoColumn} = ${Number(idRadicado || 0)}
    ORDER BY id_estado_radicado DESC
    LIMIT 1
  `);
  const [idEstadoRadicado, estado, idTareaWorkflow, consecutivoRadicado, tipoPlantillaRadicado] = output.split(/\r?\n/)[0]?.split('\t') || [];
  return {
    idEstadoRadicado: Number(idEstadoRadicado || 0),
    estado: Number(estado || 0),
    idTareaWorkflow: Number(idTareaWorkflow || 0),
    consecutivoRadicado: consecutivoRadicado || '',
    tipoPlantillaRadicado: Number(tipoPlantillaRadicado || 0)
  };
}

function readWorkflowAssertions(idTareaWorkflow) {
  const id = Number(idTareaWorkflow || 0);
  assert.ok(HAS_WORKFLOW_DB_ENV, 'SCRUM329_MYSQL_WORKFLOW_CONNECTION_STRING or appsettings MySqlConnection_WF requerido para validar workflow real');
  const conn = workflowConnectionString();
  const inicioCount = Number(scalar(`SELECT COUNT(*) FROM INICIO_TAREAS_WORKFLOW WHERE ID_TAREA = ${id}`, conn));
  const estadoWorkflowCount = Number(scalar(`SELECT COUNT(*) FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea = ${id}`, conn));
  const nombreRuta = scalar(`
    SELECT rw.Nombre_Ruta
    FROM INICIO_TAREAS_WORKFLOW itw
    INNER JOIN rutas_workflow rw ON rw.id_Ruta = itw.Rutas_Workflow_id_Ruta
    WHERE itw.ID_TAREA = ${id}
    LIMIT 1
  `, conn);
  const tablaRuta = /^[A-Za-z0-9_]+$/.test(nombreRuta) ? `DAT_ADIC_TAR${nombreRuta}` : '';
  const datAdicCount = tablaRuta
    ? Number(scalar(`SELECT COUNT(*) FROM ${tablaRuta} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA = ${id}`, conn))
    : 0;

  return {
    inicioCount,
    estadoWorkflowCount,
    nombreRuta,
    tablaRuta,
    datAdicCount
  };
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

function getCaseInsensitive(object, propertyName) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) => candidate.toLowerCase() === propertyName.toLowerCase());
  return key ? object[key] : undefined;
}

function setCaseInsensitive(object, propertyName, value) {
  const key = Object.keys(object).find((candidate) => candidate.toLowerCase() === propertyName.toLowerCase()) || propertyName;
  object[key] = value;
}

function loadDumpFixture() {
  assert.ok(fs.existsSync(DUMP_PATH), `No existe dump base SCRUM-329: ${DUMP_PATH}`);
  return JSON.parse(fs.readFileSync(DUMP_PATH, 'utf8'));
}

function readTipoDocEntrante(payload) {
  return Number(getCaseInsensitive(getCaseInsensitive(payload, 'Tipo_tramite'), 'tipo_doc_entrante') || 0);
}

function readIdPlantilla(payload, dump) {
  return Number(
    getCaseInsensitive(payload, 'IdPlantilla') ||
    dump?.repositoryCall?.parameters?.estructuraPlantilla?.id_Plantilla ||
    0
  );
}

function buildPayload() {
  if (process.env.SCRUM329_USE_SYNTHETIC_PAYLOAD !== '1') {
    const dump = loadDumpFixture();
    const payload = structuredClone(dump.request);
    const marker = `SCRUM-329-${Date.now()}`;
    setCaseInsensitive(payload, 'tipoModuloRadicacion', Number(dump.call?.tipoModuloRadicacion || 1));
    setCaseInsensitive(payload, 'asunto', `E2E real desde dump ${marker}`);
    setCaseInsensitive(payload, 'anexoS_COR', `E2E real desde dump ${marker}`);

    const campos = getCaseInsensitive(payload, 'campos');
    const codigoCliente = Array.isArray(campos)
      ? campos.find((campo) => String(getCaseInsensitive(campo, 'nombreCampo')).toUpperCase() === 'CODIGOCLIENTE')
      : null;
    if (codigoCliente) {
      setCaseInsensitive(codigoCliente, 'valor', marker);
    }

    return payload;
  }

  const tipoPlantilla = Number(process.env.SCRUM329_ID_TIPO_PLANTILLA_RADICADO || 1);
  const marker = `SCRUM-329-${Date.now()}`;

  return {
    IdPlantilla: Number(process.env.SCRUM329_ID_PLANTILLA || 67),
    ASUNTO: process.env.SCRUM329_ASUNTO || `Prueba tipo modulo envio ${marker}`,
    Remitente: {
      Nombre: process.env.SCRUM329_REMITENTE_NOMBRE || 'EMSA',
      id_Dest_Ext: Number(process.env.SCRUM329_ID_DEST_EXT || 7)
    },
    Destinatario: {
      Destinatario: process.env.SCRUM329_DESTINATARIO || 'Carolina Cruz Villareal Nunes',
      id_Remit_Dest_Int: Number(process.env.SCRUM329_ID_REMIT_DEST_INT || 136)
    },
    Tipo_tramite: {
      Descripcion: process.env.SCRUM329_TIPO_TRAMITE_DESCRIPCION || 'SOLICITUD DE AFILIACION',
      tipo_doc_entrante: Number(process.env.SCRUM329_TIPO_DOC_ENTRANTE || 302)
    },
    RE_flujo_trabajo: {
      NombreFlujo: '',
      id_tipo_flujo_workflow: 0
    },
    TipoRadicado: {
      TipoRadicacion: process.env.SCRUM329_TIPO_RADICACION || 'EXTERNA',
      IdTipoRadicado: Number(process.env.SCRUM329_ID_TIPO_RADICADO || 1)
    },
    TipoPlantillaRadicado: {
      TipoPlantillaRadicado: process.env.SCRUM329_TIPO_PLANTILLA_TEXTO || 'RADICACION',
      IdTipoPlantillaRdicado: tipoPlantilla
    },
    expedienteRelacionado: {
      Expediente: '',
      idExpediente: 0
    },
    radicadoRelacionados: [],
    ANEXOS_COR: process.env.SCRUM329_ANEXOS_COR || `NO TIENE ${marker}`,
    FECHALIMITERESPUESTA: process.env.SCRUM329_FECHA_LIMITE || '2026-01-01',
    numeroFolios: Number(process.env.SCRUM329_NUMERO_FOLIOS || 10),
    Campos: [
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'IDENTIFICACION_REMITENTE', Valor: process.env.SCRUM329_IDENTIFICACION_REMITENTE || '8920022106' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'GRUPOSOCIAL', Valor: process.env.SCRUM329_GRUPO_SOCIAL || 'NO APLICA' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'MEDIORECEPCION', Valor: process.env.SCRUM329_MEDIO_RECEPCION || 'CORREO CONTRATADO' },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'CODIGOCLIENTE', Valor: process.env.SCRUM329_CODIGO_CLIENTE || marker },
      { IdDetallePlantillaRadicado: 0, NombreCampo: 'PLACA', Valor: process.env.SCRUM329_PLACA || marker }
    ]
  };
}

function getData(payload) {
  return payload?.data ?? payload?.Data ?? null;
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

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-329-tipo-modulo-envio-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-329 E2E live exige API, DB, JWT, dump inactivo y payload real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM329_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB_ENV) missing.push('SCRUM329_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  if (!HAS_WORKFLOW_DB_ENV) missing.push('SCRUM329_MYSQL_WORKFLOW_CONNECTION_STRING or appsettings MySqlConnection_WF');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
  assert.ok(fs.existsSync(DUMP_PATH), `dump base requerido no existe: ${DUMP_PATH}`);
  assert.equal(isE2EDumpEnabled(), false, 'Radicacion:E2ERequestDump:Enabled debe estar false para ejecutar radicacion real');
});

test('SCRUM-329 E2E live registra estado por util_tipo_modulo_envio aunque front envie tipoModuloRadicacion=1', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM329_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  assert.equal(isE2EDumpEnabled(), false, 'Radicacion:E2ERequestDump:Enabled=true bloquea la radicacion real');

  const payload = buildPayload();
  const tipoDocEntrante = readTipoDocEntrante(payload);
  const idPlantilla = readIdPlantilla(payload, loadDumpFixture());
  const utilTipoModuloEnvio = Number(scalar(`
    SELECT COALESCE(util_tipo_modulo_envio, 0)
    FROM tipo_doc_entrante
    WHERE id_Tipo_Doc_Entrante = ${tipoDocEntrante}
    LIMIT 1
  `));
  assert.ok(
    utilTipoModuloEnvio === 2 || utilTipoModuloEnvio === 3,
    `El tipo documental ${tipoDocEntrante} debe tener util_tipo_modulo_envio 2 o 3; valor actual ${utilTipoModuloEnvio}`
  );

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1'),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: payload
  });

  const body = response.data || {};
  const text = JSON.stringify(body);
  assert.equal(body.success, true, text);

  const data = getData(body);
  const idRadicado = Number(findIdRadicado(data) || 0);
  assert.ok(idRadicado > 0, `la respuesta debe incluir idRadicado: ${text}`);

  const estadoColumn = resolveExistingColumn('ra_rad_estados_modulo_radicacion', ['id_radicado', 'id_radicado_plantilla']);
  assert.ok(estadoColumn, 'ra_rad_estados_modulo_radicacion debe tener columna id_radicado o id_radicado_plantilla');
  const estadoCount = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_rad_estados_modulo_radicacion
    WHERE ${estadoColumn} = ${idRadicado}
  `));
  assert.ok(estadoCount > 0, 'debe registrar ra_rad_estados_modulo_radicacion por util_tipo_modulo_envio backend');
  const estadoModulo = readEstadoModulo(idRadicado, estadoColumn);
  assert.equal(estadoModulo.estado, 0, 'ra_rad_estados_modulo_radicacion.estado debe quedar 0 activo/asignado');
  assert.equal(estadoModulo.tipoPlantillaRadicado, 1, 'ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado debe venir de TipoPlantillaRadicado, no del id de plantilla');

  let workflowAssertions = null;
  if (utilTipoModuloEnvio === 2) {
    assert.ok(estadoModulo.idTareaWorkflow > 0, 'tipo envio 2 debe relacionar id_tarea_workflow real');
    workflowAssertions = readWorkflowAssertions(estadoModulo.idTareaWorkflow);
    assert.ok(workflowAssertions.inicioCount > 0, 'debe existir INICIO_TAREAS_WORKFLOW');
    assert.ok(workflowAssertions.datAdicCount > 0, 'debe existir DAT_ADIC_TAR{ruta}');
    assert.ok(workflowAssertions.estadoWorkflowCount > 0, 'debe existir ESTADOS_TAREA_WORKFLOW');
  }

  const registroGeneralColumn = resolveExistingColumn('ra_registro_general_radicacion', ['id_radicado_plantilla', 'id_radicado']);
  const registroGeneralCount = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_registro_general_radicacion
    WHERE ${registroGeneralColumn} = ${idRadicado}
  `));
  assert.ok(registroGeneralCount > 0, 'debe registrar ra_registro_general_radicacion');

  const cleanup = SKIP_CLEANUP
    ? [{ skipped: true, reason: 'SCRUM329_SKIP_CLEANUP=1' }]
    : cleanupCreatedRecords(payload, idRadicado, idPlantilla);
  if (!SKIP_CLEANUP && estadoModulo.idTareaWorkflow > 0) {
    deleteWorkflowTask(estadoModulo.idTareaWorkflow, cleanup);
  }
  const evidencePath = writeEvidence({
    issueKey: 'SCRUM-329',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    request: {
      tipoModuloRadicacionQuery: 1,
      dumpPath: DUMP_PATH,
      idPlantilla,
      tipoDocEntrante,
      utilTipoModuloEnvioBackend: utilTipoModuloEnvio
    },
    response: {
      statusCode: response.statusCode,
      success: body.success,
      message: body.message ?? body.Message,
      idRadicado
    },
    assertions: {
      estadoCount,
      estadoModulo,
      registroGeneralCount,
      workflow: workflowAssertions
    },
    cleanup
  });
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
});
