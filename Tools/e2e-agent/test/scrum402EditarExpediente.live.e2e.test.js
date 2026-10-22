const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');

const required = (name, value) => {
  assert.ok(value, `Precondición E2E faltante: ${name}`);
  return value;
};

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) =>
    names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function decodeClaims(token) {
  return JSON.parse(Buffer.from(String(token).split('.')[1].replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function config(profile = 'instrumentosManager') {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.scrum402.local.json'));
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 120000) };
  return configForAuthProfile(cfg, profile);
}

function redact(value) {
  return JSON.parse(JSON.stringify(value, (key, item) => /token|password|connection/i.test(key) ? '[REDACTED]' : item));
}

function clone(value) {
  return JSON.parse(JSON.stringify(value));
}

function sqlLiteral(value) {
  return `'${String(value).replace(/'/g, "''")}'`;
}

function dataOf(response) {
  return required('AppResponses.data', first(response.data, ['data']));
}

function successOf(response) {
  return first(response.data, ['success']);
}

function messageOf(response) {
  return first(response.data, ['message']);
}

function field(value, names) {
  return first(value, names);
}

async function request(client, cfg, token, method, url, body) {
  return client.request({
    method,
    url: joinUrl(cfg.baseUrl, url),
    headers: {
      Accept: 'application/json',
      ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
      ...(token ? { Authorization: `Bearer ${token}` } : {})
    },
    ...(body === undefined ? {} : { data: body })
  });
}

function createEvidence() {
  return {
    issueKey: 'SCRUM-402',
    correctionIssueKey: 'SCRUM-423',
    executedAtUtc: new Date().toISOString(),
    status: 'running',
    scenarios: []
  };
}

function writeEvidence(evidence) {
  const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-402-editar-expediente-live');
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(redact(evidence), null, 2));
  const rows = evidence.scenarios.map((item) =>
    `<tr><td>${item.name}</td><td>${item.status}</td><td>${item.expectedHttp ?? ''}</td><td>${item.actualHttp ?? ''}</td><td>${item.code ?? ''}</td><td>${item.durationMs ?? ''}</td></tr>`).join('');
  fs.writeFileSync(path.join(reportDir, 'report.html'),
    `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-402 E2E</title></head><body><h1>SCRUM-402: ${evidence.status}</h1><table><tr><th>Escenario</th><th>Estado</th><th>HTTP esperado</th><th>HTTP obtenido</th><th>Código</th><th>ms</th></tr>${rows}</table></body></html>`);
}

function seedRequest(db, userId, marker) {
  const rows = queryRows(db, `
SELECT te.ID_TIPO_EXPEDIENTE,te.REQUIERE_UNIDAD_CONSERVACION,
       tud.ID_TIPO_UNIDAD_DOCUMENTAL,i.id_instrumento,i.registro_organigrama_ID_ORGANIGRAMA,
       s.Areas_Depart_Radicacion_Codigo_Area,s.Id_Series,c.Id_tipos_ciclo_archivo,
       COALESCE(uc.ID_TIPO_UNIDAD,0)
FROM ra_tipo_expediente te
CROSS JOIN tipos_unidad_documental tud
JOIN ra_registro_instrumento_archivistico i ON i.Estado_instrumento=1 AND i.id_tipo_instrumento IN (1,2)
JOIN series_documentales s ON s.Ra_registro_instrumento_archivistico_id_instrumento=i.id_instrumento
 AND ((i.id_tipo_instrumento=1 AND s.Tiempo_Ret_Arch_Gestion>0) OR (i.id_tipo_instrumento=2 AND s.Tiempo_Ret_Arch_Central>0))
JOIN ra_de_tipos_ciclos_archivo c ON c.estado_ciclo_archivo=i.id_tipo_instrumento
LEFT JOIN tipo_unidad_conservacion uc ON uc.ACTIVO_PARA_EXPEDIENTE=1
WHERE te.ESTADO_TIPO=1
  AND (te.REQUIERE_UNIDAD_CONSERVACION=0 OR uc.ID_TIPO_UNIDAD IS NOT NULL)
LIMIT 1`);
  const seed = required('combinación archivística real compatible', rows[0]);
  return {
    nombreExpediente: marker,
    aliasExpediente: marker,
    idTipoExpediente: Number(seed[0]),
    idTipoUnidadDocumental: Number(seed[2]),
    idInstrumento: Number(seed[3]),
    idCiclo: Number(seed[7]),
    idFondo: null,
    idOrganigrama: Number(seed[4]),
    idArea: Number(seed[5]),
    idSerie: Number(seed[6]),
    idSubSerie: null,
    fechaExtremaInicial: '2026-01-15',
    fechaExtremaFinal: null,
    numeroFolios: 1,
    idResponsable: userId,
    idUnidadConservacion: Number(seed[1]) === 1 ? Number(seed[8]) : null
  };
}

function editRequestFrom(base, editModel, marker) {
  const expediente = dataOf(editModel).expediente;
  return {
    nombreExpediente: `${marker} EDITADO`,
    aliasExpediente: `${marker} EDITADO`,
    idTipoExpediente: base.idTipoExpediente,
    idTipoUnidadDocumental: base.idTipoUnidadDocumental,
    idInstrumento: base.idInstrumento,
    idCiclo: base.idCiclo,
    idFondo: base.idFondo,
    idOrganigrama: base.idOrganigrama,
    idArea: base.idArea,
    idSerie: base.idSerie,
    idSubSerie: base.idSubSerie,
    fechaExtremaInicial: '2025-01-15',
    fechaExtremaFinal: null,
    numeroFolios: 2,
    idResponsable: base.idResponsable,
    idUnidadConservacion: base.idUnidadConservacion,
    rowVersion: String(required('rowVersion edit-model', field(expediente, ['rowVersion'])))
  };
}

test('SCRUM-402 E2E live edita expediente y valida reglas QA focales', async () => {
  const hasDedicatedOrganigramaCredentials = Boolean(
    process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER
    && process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD);
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  required('E2E_INSTRUMENTOS_MANAGER_USER o E2E_USER', process.env.E2E_INSTRUMENTOS_MANAGER_USER);
  required('E2E_INSTRUMENTOS_MANAGER_PASSWORD o E2E_PASSWORD', process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD);

  const evidence = createEvidence();
  const cfg = config();
  const client = createHttpClient(cfg);
  const auth = process.env.E2E_BEARER_TOKEN
    ? { token: process.env.E2E_BEARER_TOKEN }
    : await login(cfg, client);
  const claims = decodeClaims(required('JWT manager real', auth.token));
  const alias = required('claim defaulalias', first(claims, ['defaulalias']));
  const userId = Number(required('claim uid/usuarioid', first(claims, ['uid', 'usuarioid'])));
  const db = connectionString(alias);
  const marker = `SCRUM-402 E2E ${new Date().toISOString()}`;
  const createBody = seedRequest(db, userId, marker);

  async function scenario(name, expectedHttp, action, expectedCode = null) {
    const started = Date.now();
    try {
      const response = await action();
      const code = messageOf(response) ?? null;
      assert.equal(response.statusCode, expectedHttp, `${name}: ${JSON.stringify(response.data)}`);
      if (expectedCode) assert.equal(code, expectedCode, name);
      evidence.scenarios.push({ name, status: 'passed', expectedHttp, actualHttp: response.statusCode, code, durationMs: Date.now() - started });
      return response;
    } catch (error) {
      evidence.scenarios.push({ name, status: 'failed', expectedHttp, error: error.message, durationMs: Date.now() - started });
      throw error;
    } finally {
      writeEvidence(evidence);
    }
  }

  const createModel = await scenario('regresion-create-model-ciclos-contextuales-200', 200,
    () => request(client, cfg, auth.token, 'GET', '/api/gestion-expedientes/create-model'));
  const createCycles = field(dataOf(createModel), ['ciclos']) || [];
  assert.ok(createCycles.length > 0, 'create-model debe conservar ciclos contextualizados');
  for (const cycle of createCycles) {
    assert.ok(Number(field(cycle, ['idInstrumento'])) > 0, 'idInstrumento contextual debe ser positivo');
    assert.ok(Number(field(cycle, ['idTipoInstrumento'])) > 0, 'idTipoInstrumento contextual debe ser positivo');
    assert.ok(String(field(cycle, ['tipoInstrumento']) || '').trim(), 'tipoInstrumento contextual es obligatorio');
    assert.ok(Number(field(cycle, ['idCiclo'])) > 0, 'idCiclo contextual debe ser positivo');
  }

  const created = await scenario('setup-crea-expediente-fixture-201', 201,
    () => request(client, cfg, auth.token, 'POST', '/api/gestion-expedientes', createBody));
  assert.equal(successOf(created), true);
  const createdData = dataOf(created);
  const idExpediente = Number(required('idExpediente creado', field(createdData, ['idExpediente'])));
  const codigoUnico = String(required('codigoUnico creado', field(createdData, ['codigoUnico'])));

  const missing = await scenario('edit-model-inexistente-404', 404,
    () => request(client, cfg, auth.token, 'GET', '/api/gestion-expedientes/2147483647/edit-model'),
    'EXPEDIENTE_EDIT_NOT_FOUND');
  assert.equal(successOf(missing), false);

  const editModel = await scenario('edit-model-existente-200', 200,
    () => request(client, cfg, auth.token, 'GET', `/api/gestion-expedientes/${idExpediente}/edit-model`));
  assert.equal(successOf(editModel), true);
  const editData = dataOf(editModel);
  assert.equal(field(editData.expediente, ['codigoUnico']), codigoUnico);
  assert.ok(Object.prototype.hasOwnProperty.call(editData.expediente, 'identificacionResponsable'),
    'edit-model debe publicar identificacionResponsable de forma aditiva');
  assert.equal(field(editData.capabilities, ['puedeEditar']), true);
  assert.ok(!Object.prototype.hasOwnProperty.call(editData, 'contenidoDocumental'), 'edit-model no debe exponer contenido documental');
  assert.ok(!Object.prototype.hasOwnProperty.call(editData, 'xml'), 'edit-model no debe exponer XML');

  const responsibleBefore = queryRows(db, `SELECT NOMBRE_RESPONSABLE_EXPEDIENTE,IDENFICACION_RESPONSABLE_EXPEDIENTE FROM expediente_archivo WHERE ID_EXPEDIENTE=${idExpediente} LIMIT 1`)[0];
  assert.equal(field(editData.expediente, ['nombreResponsable']), responsibleBefore?.[0] || null);
  assert.equal(field(editData.expediente, ['identificacionResponsable']), responsibleBefore?.[1] || null);

  const generalDetail = await scenario('regresion-detalle-general-compatible-200', 200,
    () => request(client, cfg, auth.token, 'GET', `/api/gestion-expedientes/${idExpediente}`));
  const detailData = dataOf(generalDetail);
  assert.equal(field(detailData, ['identificacionResponsable']) ?? null,
    field(editData.expediente, ['identificacionResponsable']) ?? null,
    'el detalle conserva la identificación persistida del responsable');
  assert.equal(field(detailData, ['idOrganigrama']) ?? null,
    field(editData.expediente, ['idOrganigrama']) ?? null, 'misma relación de organigrama');
  assert.equal(field(detailData, ['rowVersion']), field(editData.expediente, ['rowVersion']),
    'misma fecha persistida produce versión compatible con edit-model');

  const editBody = { ...editRequestFrom(createBody, editModel, marker), idResponsable: null };
  const edited = await scenario('put-editar-expediente-200', 200,
    () => request(client, cfg, auth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, editBody));
  assert.equal(successOf(edited), true);
  assert.equal(field(dataOf(edited), ['idExpediente']), idExpediente);
  assert.equal(field(dataOf(edited), ['codigoUnico']), codigoUnico);
  assert.equal(field(dataOf(edited), ['actualizado']), true);

  const afterEdit = await scenario('get-edit-model-verifica-persistencia-200', 200,
    () => request(client, cfg, auth.token, 'GET', `/api/gestion-expedientes/${idExpediente}/edit-model`));
  const afterExpediente = dataOf(afterEdit).expediente;
  assert.equal(field(afterExpediente, ['codigoUnico']), codigoUnico, 'CodigoUnico no debe regenerarse');
  assert.equal(field(afterExpediente, ['nombreExpediente']), editBody.nombreExpediente);
  assert.equal(field(afterExpediente, ['aliasExpediente']), editBody.aliasExpediente);
  assert.equal(Number(field(afterExpediente, ['numeroFolios'])), editBody.numeroFolios);
  assert.equal(field(afterExpediente, ['nombreResponsable']), responsibleBefore?.[0] || null,
    'idResponsable null debe preservar el nombre histórico');
  assert.equal(field(afterExpediente, ['identificacionResponsable']), responsibleBefore?.[1] || null,
    'idResponsable null debe preservar la identificación histórica');
  assert.notEqual(String(field(afterExpediente, ['rowVersion'])), editBody.rowVersion, 'rowVersion debe cambiar después de editar');
  assert.ok(field(afterExpediente, ['fechaRetencionGestion']) || field(afterExpediente, ['fechaRetencionCentral']),
    'la edición debe exponer retención recalculada/configurada');

  const stale = await scenario('put-rowversion-viejo-409', 409,
    () => request(client, cfg, auth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, {
      ...editBody,
      aliasExpediente: `${marker} STALE`,
      rowVersion: editBody.rowVersion
    }),
    'EXPEDIENTE_EDIT_CONCURRENCY');
  assert.equal(successOf(stale), false);

  await scenario('put-instrumento-invalido-404', 404,
    () => request(client, cfg, auth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, {
      ...editBody,
      rowVersion: String(field(afterExpediente, ['rowVersion'])),
      idInstrumento: 2147483647
    }),
    'EXPEDIENTE_EDIT_INSTRUMENT_NOT_FOUND');

  await scenario('put-fechas-invertidas-400', 400,
    () => request(client, cfg, auth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, {
      ...editBody,
      rowVersion: String(field(afterExpediente, ['rowVersion'])),
      fechaExtremaInicial: '2026-01-15',
      fechaExtremaFinal: '2025-01-15'
    }),
    'EXPEDIENTE_EDIT_DATES_INVALID');

  await scenario('put-sin-jwt-401', 401,
    () => request(client, cfg, null, 'PUT', `/api/gestion-expedientes/${idExpediente}`, editBody));

  if (hasDedicatedOrganigramaCredentials) {
    const orgCfg = config('instrumentosOrganigrama');
    const orgAuth = await login(orgCfg, client);
    const restricted = await request(client, orgCfg, orgAuth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, {
      ...editBody,
      rowVersion: String(field(afterExpediente, ['rowVersion'])),
      aliasExpediente: `${marker} RESTRINGIDO`
    });
    assert.ok([403, 409].includes(restricted.statusCode) || restricted.statusCode === 200,
      `usuario organigrama debe responder controlado, no 500: ${JSON.stringify(restricted.data)}`);
    evidence.scenarios.push({
      name: 'usuario-organigrama-controlado-no-500',
      status: restricted.statusCode === 500 ? 'failed' : 'passed',
      expectedHttp: '200|403|409',
      actualHttp: restricted.statusCode,
      code: messageOf(restricted) ?? null,
      durationMs: restricted.durationMs
    });
  }

  const protectedOriginal = required('estado y autorregistro originales', queryRows(db, `
SELECT ESTADO_EXPEDIENTE,ra_auto_registro_expediente_id_auto_registro
FROM expediente_archivo WHERE ID_EXPEDIENTE=${idExpediente} LIMIT 1`)[0]);
  const originalState = Number(protectedOriginal[0]);
  const originalAutoRegistro = protectedOriginal[1] ? Number(protectedOriginal[1]) : null;
  const autoRegistroCandidate = Number(required('autorregistro real para regla protegida', queryRows(db, `
SELECT ra_auto_registro_expediente_id_auto_registro
FROM expediente_archivo
WHERE ra_auto_registro_expediente_id_auto_registro IS NOT NULL
  AND ra_auto_registro_expediente_id_auto_registro<>0
LIMIT 1`)[0])?.[0]);
  try {
    queryRows(db, `UPDATE expediente_archivo SET ESTADO_EXPEDIENTE=0 WHERE ID_EXPEDIENTE=${idExpediente}`);
    const closedEditModel = await scenario('edit-model-estado-cerrado-readonly-200', 200,
      () => request(client, cfg, auth.token, 'GET', `/api/gestion-expedientes/${idExpediente}/edit-model`));
    const closedCapabilities = field(dataOf(closedEditModel), ['capabilities']);
    assert.equal(field(closedCapabilities, ['puedeEditar']), false);
    assert.ok(field(closedCapabilities, ['razonesBloqueo']).includes('estadoExpediente'));
    await scenario('put-estado-cerrado-409', 409,
      () => request(client, cfg, auth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, {
        ...editBody,
        rowVersion: String(field(afterExpediente, ['rowVersion']))
      }),
      'EXPEDIENTE_EDIT_STATE_BLOCKED');

    queryRows(db, `UPDATE expediente_archivo
SET ESTADO_EXPEDIENTE=1,
    ra_auto_registro_expediente_id_auto_registro=${autoRegistroCandidate}
WHERE ID_EXPEDIENTE=${idExpediente}`);
    const autoRegistroEditModel = await scenario('edit-model-autorregistro-readonly-200', 200,
      () => request(client, cfg, auth.token, 'GET', `/api/gestion-expedientes/${idExpediente}/edit-model`));
    const autoRegistroCapabilities = field(dataOf(autoRegistroEditModel), ['capabilities']);
    assert.equal(field(autoRegistroCapabilities, ['puedeEditar']), false);
    assert.ok(field(autoRegistroCapabilities, ['razonesBloqueo']).includes('autoRegistro'));
    await scenario('put-autorregistro-409', 409,
      () => request(client, cfg, auth.token, 'PUT', `/api/gestion-expedientes/${idExpediente}`, {
        ...editBody,
        rowVersion: String(field(afterExpediente, ['rowVersion']))
      }),
      'EXPEDIENTE_EDIT_AUTOREG_BLOCKED');
  } finally {
    queryRows(db, `UPDATE expediente_archivo
SET ESTADO_EXPEDIENTE=${originalState},
    ra_auto_registro_expediente_id_auto_registro=${originalAutoRegistro ?? 'NULL'}
WHERE ID_EXPEDIENTE=${idExpediente}`);
  }

  const logRows = queryRows(db, `SELECT COUNT(*), MAX(desc_op) FROM ra_log_expediente WHERE ID_UNIDAD=${idExpediente} AND desc_op='EDITA UNIDAD'`);
  assert.ok(Number(logRows[0]?.[0]) >= 1, 'debe registrar log funcional EDITA UNIDAD');

  const dbRows = queryRows(db, `SELECT CODIGO_UNICO,TEMA_EXPEDIENTE,ALEAS_EXPEDIENTE,NUMERO_FOLIOS_CONTENIDOS FROM expediente_archivo WHERE ID_EXPEDIENTE=${idExpediente} LIMIT 1`);
  assert.equal(dbRows[0]?.[0], codigoUnico);
  assert.equal(dbRows[0]?.[1], editBody.nombreExpediente);
  assert.equal(dbRows[0]?.[2], editBody.aliasExpediente);
  assert.equal(Number(dbRows[0]?.[3]), editBody.numeroFolios);

  const rejectedRows = queryRows(db, `SELECT COUNT(*) FROM expediente_archivo WHERE TEMA_EXPEDIENTE LIKE ${sqlLiteral(marker + ' STALE%')}`);
  assert.equal(Number(rejectedRows[0]?.[0]), 0, 'el intento con rowVersion viejo no debe persistir cambios');

  evidence.status = evidence.scenarios.every((item) => item.status === 'passed') ? 'passed' : 'failed';
  evidence.fixture = { idExpediente, codigoUnico, alias, userId };
  evidence.verification = {
    codigoUnicoPreservado: true,
    persistenciaVerificada: true,
    logEditaUnidad: Number(logRows[0]?.[0]),
    staleRejectedRows: 0,
    contratoResponsableHistoricoPreservado: true,
    detalleGeneralSinCambio: true,
    ciclosContextualesPositivos: true,
    estadoCerradoBloqueaGetYPut: true,
    autoRegistroBloqueaGetYPut: true,
    reglasProtegidasRestauradas: true,
    reportDir: 'Tools/e2e-agent/reports/scrum-402-editar-expediente-live'
  };
  writeEvidence(evidence);
  assert.equal(evidence.status, 'passed', `E2E SCRUM-402 ${evidence.status}; revisar evidencia`);
});
