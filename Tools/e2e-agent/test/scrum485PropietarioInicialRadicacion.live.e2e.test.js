const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { login } = require('../src/auth');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const root = path.resolve(__dirname, '../../..');
const live = process.env.RUN_SCRUM485_LIVE_E2E === '1';
const positive = value => { const n = Number(value); assert.ok(Number.isSafeInteger(n) && n > 0, 'Identificador de fixture inválido'); return n; };
const identifier = value => { assert.match(value, /^[A-Za-z_][A-Za-z0-9_]*$/, 'Identificador SQL de fixture inválido'); return value; };
const literal = value => String(value).replaceAll("'", "''");

function query(sql, alias) {
  const connection = process.env[alias === 'WF' ? 'SCRUM485_MYSQL_WF_CONNECTION_STRING' : 'SCRUM485_MYSQL_DA_CONNECTION_STRING'];
  assert.ok(connection, `Falta configuración local de conexión ${alias}`);
  try {
    return execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
      path.join(root, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
      input: sql, encoding: 'utf8', windowsHide: true, timeout: 60000,
      env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection,
        SCRUM307_MYSQL_DATA_DLL: process.env.SCRUM307_MYSQL_DATA_DLL || path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll') }, stdio: ['pipe', 'pipe', 'pipe']
    }).trim().split(/\r?\n/).filter(Boolean).map(line => line.split('\t'));
  } catch { throw Error(`SCRUM485_QUERY_FAILED: no fue posible completar la consulta ${alias}; revisar diagnóstico local sanitizado.`); }
}

function one(sql, alias) { const rows = query(sql, alias); assert.equal(rows.length, 1, 'Se esperaba una fila única del fixture'); return rows[0]; }

test('SCRUM-485 E2E real: actor y destinatario diferentes con persistencia y limpieza acotada', {
  skip: live ? false : 'Requiere --live --current-test-db en el arranque SCRUM-485.', timeout: 420000
}, async (context) => {
  assert.equal(process.env.SCRUM485_CURRENT_TEST_DB, '1', 'Se debe habilitar explícitamente la base local de pruebas.');
  const configPath = process.env.SCRUM485_CONFIG_PATH;
  const inputsPath = process.env.SCRUM485_INPUTS_PATH;
  assert.ok(configPath && inputsPath, 'Faltan SCRUM485_CONFIG_PATH/SCRUM485_INPUTS_PATH.');
  const config = configForAuthProfile(loadConfig(configPath), 'instrumentosManager');
  const inputs = JSON.parse(fs.readFileSync(inputsPath, 'utf8'));
  assert.equal(inputs.environment, 'current-local-test-db');
  assert.equal(new URL(config.baseUrl).origin, new URL(inputs.testApiOrigin).origin, 'La API no coincide con el entorno de pruebas declarado.');
  assert.match(inputs.servicesCommit, /^[0-9a-f]{40}$/, 'Falta procedencia del binario Services probado.');
  assert.match(inputs.repositoryCommit, /^[0-9a-f]{40}$/, 'Falta procedencia del binario Repository probado.');
  assert.equal(inputs.requestDumpDisabled, true, 'El entorno debe tener el volcado E2E desactivado.');
  const payload = structuredClone(inputs.request);
  assert.equal(payload.radicadoRelacionados?.length ?? 0, 0, 'Usar un alta de fixture sin relaciones históricas.');
  assert.equal(payload.expedienteRelacionado?.idExpediente ?? 0, 0, 'El fixture no vincula expedientes existentes.');
  const marker = 'SCRUM485-' + crypto.randomUUID();
  const resultPath = path.join(process.env.SCRUM485_REPORT_DIRECTORY || path.join(root, 'Tools/e2e-agent/reports/scrum-485-owner-live'), 'result.json');
  const result = { status: 'preflight', marker, servicesCommit: inputs.servicesCommit, repositoryCommit: inputs.repositoryCommit, cleanup: 'not_needed' };
  context.after(() => {
    if (result.status === 'preflight') { result.status = 'failed'; result.primaryFailure = 'SCRUM485_PREFLIGHT_FAILED'; }
    fs.mkdirSync(path.dirname(resultPath), { recursive: true });
    fs.writeFileSync(resultPath, JSON.stringify(result, null, 2));
  });
  payload.ASUNTO = marker;
  for (const campo of payload.Campos ?? []) if (String(campo.NombreCampo).toUpperCase() === 'ASUNTO') campo.Valor = marker;
  const template = identifier(inputs.templateTable);
  const routeTable = identifier(inputs.workflowRouteTable);
  const http = createHttpClient(config);
  let auth;
  const loginConfig = { ...config, baseUrl: inputs.loginApiOrigin ?? config.baseUrl };
  try { auth = await login(loginConfig, http); } catch { throw Error('SCRUM485_LOGIN_FAILED: el login real no está disponible; no se registra la respuesta ni credenciales.'); }
  let claims;
  try { claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8')); }
  catch { throw Error('SCRUM485_TOKEN_INVALID: no se pudo identificar al actor autenticado.'); }
  const actor = positive(claims.usuarioid);
  const destination = positive(payload.Destinatario.id_Remit_Dest_Int);
  assert.notEqual(actor, destination, 'Este caso exige actor diferente del destinatario.');
  const actorRelation = one(`SELECT Relacion_Workflow,Relacion_Id_Usuario_Radicacion FROM remit_dest_interno WHERE id_Remit_Dest_Int=${actor}`, 'DA').map(positive);
  const actorWorkflow = actorRelation[0], radicador = actorRelation[1];
  const identity = one(`SELECT u.idU_suario,u.Grupos_Workflow_Id_Grupo,u.Grupos_Workflow_Rutas_Workflow_id_Ruta,g.id_Actividad FROM usuario_workflow u INNER JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo WHERE u.Relacion_Gestion=${actor} LIMIT 2`, 'WF').map(positive);
  assert.equal(identity[0], actorWorkflow, 'Las relaciones directa/inversa del fixture no coinciden.');
  const destinationWorkflow = positive(one(`SELECT Relacion_Workflow FROM remit_dest_interno WHERE id_Remit_Dest_Int=${destination}`, 'DA')[0]);
  const destinationContext = one(`SELECT u.Grupos_Workflow_Id_Grupo,g.id_Actividad FROM usuario_workflow u INNER JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo WHERE u.idU_suario=${destinationWorkflow}`, 'WF').map(positive);
  assert.notEqual(actorWorkflow, destinationWorkflow, 'Las identidades Workflow del fixture deben ser diferentes.');
  assert.notEqual(identity[1], destinationContext[0], 'Los grupos del fixture deben ser diferentes.');
  assert.notEqual(identity[3], destinationContext[1], 'Las actividades del fixture deben ser diferentes.');
  const configuredTemplate = one(`SELECT Nombre_Plantilla_Radicado FROM system_plantilla_radicado WHERE id_Plantilla=${positive(payload.IdPlantilla)}`, 'DA')[0];
  assert.equal(template.toUpperCase(), configuredTemplate.toUpperCase(), 'Tabla de plantilla distinta de la configuración backend.');
  const configuredRoute = one(`SELECT Nombre_Ruta FROM rutas_workflow WHERE id_Ruta=${identity[2]}`, 'WF')[0];
  assert.equal(routeTable.toUpperCase(), ('DAT_ADIC_TAR' + configuredRoute).toUpperCase(), 'Tabla de ruta distinta de la configuración backend.');
  // Verificar los nombres utilizados por la limpieza ANTES de crear registros.
  for (const [table, columns] of [
    [template, ['Id_Radicado', 'ASUNTO']],
    ['ra_log_respuesta_radicado', ['ID_RESPUESTA_RADICADO']],
    ['ra_respuesta_radicado', ['ID_RESPUESTA_RADICADO', 'RADICADO', 'ID_TAREA_WF', 'ID_RUTA_WF', 'ID_REMIT_DEST_INT']],
    ['ra_registro_general_radicacion', ['id_radicado_plantilla', 'system_plantilla_radicado_id_plantilla']]
  ]) {
    const actual = query(`SELECT COLUMN_NAME FROM information_schema.columns WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='${table}'`, 'DA').map(x => x[0].toUpperCase());
    for (const column of columns) assert.ok(actual.includes(column.toUpperCase()), `El esquema actual no contiene ${table}.${column}, requerido por la prueba.`);
  }
  const previousTask = Number(one('SELECT COALESCE(MAX(id_Tarea),0) FROM INICIO_TAREAS_WORKFLOW', 'WF')[0]);
  const previousState = Number(one('SELECT COALESCE(MAX(id_estado_radicado),0) FROM ra_rad_estados_modulo_radicacion', 'DA')[0]);
  const previousRecord = Number(one(`SELECT COALESCE(MAX(Id_Radicado),0) FROM ${template}`, 'DA')[0]);
  result.status = 'running';
  let created;
  try {
    result.cleanup = 'requires_review'; // Un timeout/HTTP fallido puede haber dejado un alta parcial.
    const response = await http.request({ method: 'POST', url: joinUrl(config.baseUrl, '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1'),
      headers: { Authorization: `Bearer ${auth.token}`, 'Content-Type': 'application/json' }, data: payload });
    const safeCode = value => typeof value === 'string' && /^[A-Z][A-Z0-9_]{0,100}$/.test(value) ? value : undefined;
    result.httpStatus = response.statusCode;
    result.httpDurationMs = response.durationMs;
    if (!response.ok) result.transportFailure = /timeout/i.test(response.error ?? '') ? 'TIMEOUT' : /socket hang up|ECONNRESET/i.test(response.error ?? '') ? 'CONNECTION_RESET' : 'TRANSPORT_UNAVAILABLE';
    result.errorCodes = (response.data?.errors ?? []).map(error => safeCode(error.Code)).filter(Boolean);
    result.validationFields = (response.data?.errors ?? []).map(error => error.Field).filter(value => typeof value === 'string' && /^[A-Za-z_][A-Za-z0-9_]{0,80}$/.test(value));
    assert.equal(response.statusCode, 200, 'El registro no respondió HTTP 200; no se imprime el payload ni el cuerpo documental.');
    assert.equal(response.data?.success, true, 'El alta no terminó correctamente.');
    const data = response.data.data;
    const stateId = positive(data.ReturnRegistraRadicacion?.IdEstadoRadicado);
    const radicadoId = positive(data.ReturnRegistraRadicacion?.IdRadicado);
    const row = one(`SELECT id_tarea_workflow,id_usuario_radicado,consecutivo_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${stateId} AND id_radicado=${radicadoId}`, 'DA');
    const taskId = positive(row[0]), consecutive = row[2];
    result.created = { stateId, radicadoId, taskId };
    result.cleanup = 'requires_review';
    assert.ok(stateId > previousState && radicadoId > previousRecord && taskId > previousTask,
      'La prueba no puede limpiar una tarea/registro anterior; requiere un alta completamente nueva.');
    assert.equal(Number(one(`SELECT COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE id_tarea_workflow=${taskId}`, 'DA')[0]), 1,
      'La tarea está vinculada a otro estado; no se limpia.');
    created = { stateId, radicadoId, taskId, consecutive };
    result.created = { stateId, radicadoId, taskId };
    result.cleanup = 'pending';
    assert.equal(Number(row[1]), radicador);
    const task = one(`SELECT Id_Usuario,Id_Actividad,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,IF(FECHA_SELECCION IS NULL,0,1),ESTADO_ACTIVIDA_MODULO_RAD FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}`, 'WF').map(Number);
    assert.equal(task[0], actorWorkflow);
    assert.equal(task[1], identity[3]);
    assert.equal(task[2], identity[2]);
    assert.ok(task[3] === 0 || task[3] === actorWorkflow);
    assert.equal(task[4], 1);
    assert.equal(task[5], 0);
    const answer = one(`SELECT ID_REMIT_DEST_INT,ID_TAREA_WF,ID_RUTA_WF FROM ra_respuesta_radicado WHERE RADICADO='${literal(consecutive)}'`, 'DA').map(Number);
    assert.equal(answer[0], destination);
    assert.equal(answer[1], taskId);
    assert.equal(answer[2], identity[2]);
    assert.equal(positive(one(`SELECT COUNT(*) FROM ${template} WHERE Id_Radicado=${radicadoId} AND ASUNTO='${literal(marker)}'`, 'DA')[0]), 1);
    result.status = 'passed';
  } catch (error) {
    result.status = 'failed';
    result.primaryFailure = 'SCRUM485_VERIFICATION_FAILED';
    // Error de la prueba contiene únicamente mensajes controlados del escenario.
    throw error;
  } finally {
    try {
      if (created && inputs.keepCreated === true) {
        result.cleanup = 'retained_for_followup';
        result.retainedReason = 'Alta de prueba conservada para ampliar escenarios por instrucción del usuario.';
      } else if (created) {
        const { stateId, radicadoId, taskId, consecutive } = created;
        assert.equal(Number(one(`SELECT COUNT(*) FROM ${template} WHERE Id_Radicado=${radicadoId} AND ASUNTO='${literal(marker)}'`, 'DA')[0]), 1, 'No se comprobó pertenencia del registro al fixture; no se limpia.');
        query(`START TRANSACTION; DELETE FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} AND Id_Usuario=${actorWorkflow}; DELETE FROM ${routeTable} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}; DELETE FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=${taskId}; COMMIT;`, 'WF');
        query(`START TRANSACTION; DELETE l FROM ra_log_respuesta_radicado l INNER JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO='${literal(consecutive)}' AND r.ID_TAREA_WF=${taskId}; DELETE FROM ra_respuesta_radicado WHERE RADICADO='${literal(consecutive)}' AND ID_TAREA_WF=${taskId}; DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${stateId} AND id_radicado=${radicadoId}; DELETE FROM ra_registro_general_radicacion WHERE id_radicado_plantilla=${radicadoId} AND system_plantilla_radicado_id_plantilla=${positive(payload.IdPlantilla)}; DELETE FROM ${template} WHERE Id_Radicado=${radicadoId} AND ASUNTO='${literal(marker)}'; COMMIT;`, 'DA');
        result.cleanup = 'passed';
      }
    } catch {
      result.cleanup = 'failed';
      result.secondaryFailure = 'SCRUM485_CLEANUP_FAILED';
      result.status = 'failed';
      throw Error('SCRUM485_CLEANUP_FAILED: revisar los IDs nuevos del reporte; no se restablecen consecutivos globales.');
    } finally {
      fs.mkdirSync(path.dirname(resultPath), { recursive: true });
      fs.writeFileSync(resultPath, JSON.stringify(result, null, 2));
    }
  }
});
