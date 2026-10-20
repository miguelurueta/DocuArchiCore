// Disposable managed-destination fixture logic reused from SCRUM-418.
const assert=require('node:assert/strict');
const {queryRows,executeSql}=require('./workflowLiveFixtures');
function tableColumns(connection, table) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  return queryRows(connection, `SHOW COLUMNS FROM \`${table}\``)
    .filter((row) => !String(row[5] || '').toLowerCase().includes('auto_increment'))
    .map((row) => row[0]);
}

function cloneRow(connection, table, idColumn, idValue, overrides = new Map()) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  assert.match(idColumn, /^[A-Za-z_][A-Za-z0-9_]*$/);
  const columns = tableColumns(connection, table);
  const select = columns.map((name) => overrides.get(name.toLowerCase()) ?? `src.\`${name}\``);
  return executeSql(connection, `INSERT INTO \`${table}\`
    (${columns.map((name) => `\`${name}\``).join(',')})
    SELECT ${select.join(',')} FROM \`${table}\` src
    WHERE src.\`${idColumn}\`=${Number(idValue)} LIMIT 1`);
}

function cloneRowByText(connection, table, lookupColumn, lookupValue, overrides = new Map()) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  assert.match(lookupColumn, /^[A-Za-z_][A-Za-z0-9_]*$/);
  const columns = tableColumns(connection, table);
  const select = columns.map((name) => overrides.get(name.toLowerCase()) ?? `src.\`${name}\``);
  const escaped = String(lookupValue).replaceAll("'", "''");
  return executeSql(connection, `INSERT INTO \`${table}\`
    (${columns.map((name) => `\`${name}\``).join(',')})
    SELECT ${select.join(',')} FROM \`${table}\` src
    WHERE src.\`${lookupColumn}\`='${escaped}' LIMIT 1`);
}

function isIdentifier(value) {
  return /^[A-Za-z_][A-Za-z0-9_]*$/.test(String(value || ''));
}

function discoverSeed(daConnection, wfConnection, requestedRadicado, managementUserId, workflowUserId) {
  assert.match(requestedRadicado, /^\d{6,30}$/, 'radicado E2E inválido');
  const responseSeeds = queryRows(daConnection, `SELECT ID_RESPUESTA_RADICADO
    FROM ra_respuesta_radicado ORDER BY ID_RESPUESTA_RADICADO DESC LIMIT 1`);
  assert.equal(responseSeeds.length, 1, 'no existe respuesta utilizable como plantilla técnica');
  const responseSeedId = Number(responseSeeds[0][0]);
  const candidates = queryRows(daConnection, `
    SELECT r.id_estado_radicado, r.consecutivo_radicado, r.system_plantilla_radicado_id_Plantilla,
           p.Nombre_Plantilla_Radicado
    FROM ra_rad_estados_modulo_radicacion r
    INNER JOIN tipo_doc_entrante t
      ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante
     AND t.system_plantilla_radicado_id_plantilla=r.system_plantilla_radicado_id_Plantilla
    INNER JOIN system_plantilla_radicado p
      ON p.id_Plantilla=r.system_plantilla_radicado_id_Plantilla
    WHERE r.consecutivo_radicado='${requestedRadicado}'
      AND t.util_tipo_modulo_envio=2 AND t.requiere_respuesta=1
    ORDER BY r.id_estado_radicado DESC LIMIT 1`);

  for (const row of candidates) {
    const [radicationSeedId, radicado, templateId, templateName] = row;
    if (!isIdentifier(templateName)) continue;
    const relation = queryRows(daConnection, `SELECT Relacion_Workflow FROM remit_dest_interno
      WHERE id_Remit_Dest_Int=${managementUserId} LIMIT 2`);
    if (relation.length !== 1 || Number(relation[0][0]) <= 0) continue;
    const destinationWorkflowUserId = Number(relation[0][0]);
    assert.equal(destinationWorkflowUserId, workflowUserId,
      'la relación Gestión-Workflow del actor debe coincidir con el claim autenticado');
    const destination = queryRows(wfConnection, `SELECT u.idU_suario, u.Grupos_Workflow_Id_Grupo,
        g.Rutas_Workflow_id_Ruta, g.ID_ACTIVIDAD, r.Nombre_Ruta
      FROM usuario_workflow u
      INNER JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
      INNER JOIN rutas_workflow r ON r.id_Ruta=g.Rutas_Workflow_id_Ruta
      INNER JOIN listado_actividades_workflow a ON a.ID_ACTIVIDAD=g.ID_ACTIVIDAD
      WHERE u.idU_suario=${destinationWorkflowUserId} AND u.ESTADO_USUARIO=1 LIMIT 2`);
    if (destination.length !== 1 || Number(destination[0][1]) <= 0 || !isIdentifier(destination[0][4])) continue;
    const destinationGroupId = Number(destination[0][1]);
    const routeId = Number(destination[0][2]);
    const destinationActivityId = Number(destination[0][3]);
    const routeName = String(destination[0][4]);
    const operationalTable = `dat_adic_tar${routeName}`;
    if (!tableExists(wfConnection, operationalTable)) continue;
    const states = queryRows(wfConnection, `SELECT etw.id_Estado, etw.Inicio_Tareas_Workflow_id_Tarea,
          etw.Id_Actividad
        FROM estados_tarea_workflow etw
        INNER JOIN inicio_tareas_workflow itw
          ON itw.id_Tarea=etw.Inicio_Tareas_Workflow_id_Tarea
         AND itw.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
        INNER JOIN \`${operationalTable}\` DAT
          ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
        WHERE etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta=${routeId}
          AND etw.Id_Actividad>0 AND etw.Id_Actividad<>${destinationActivityId}
        ORDER BY etw.id_Estado DESC LIMIT 1`);
    if (states.length !== 1) continue;
    return {
      radicationSeedId: Number(radicationSeedId), radicado: String(radicado),
      templateId: Number(templateId), templateName: String(templateName),
      responseSeedId, workflowStateSeedId: Number(states[0][0]),
      workflowTaskSeedId: Number(states[0][1]), sourceActivityId: Number(states[0][2]),
      routeId, routeName, operationalTable, destinationActivityId,
      internalResponsibleId: managementUserId, destinationWorkflowUserId, destinationGroupId
    };
  }
  throw new Error(`El radicado ${requestedRadicado} no tiene una asignación compatible con destino gestionado`);
}

function createFixture(daConnection, wfConnection, seed, radicationUserId, workflowUserId, progress = () => {}) {
  const technicalRadicado = `${seed.radicado}${Date.now().toString().slice(-6)}`;
  const fixture = { ...seed, technicalRadicado, taskId: 0, workflowStateId: 0,
    radicationStateId: 0, responseId: 0, templateRowCreated: false, operationalRowCreated: false };
  try {
    const header = cloneRow(wfConnection, 'inicio_tareas_workflow', 'id_Tarea', seed.workflowTaskSeedId,
      new Map([['fecha_ini_workflow', 'NOW()']]));
    assert.equal(header.affected, 1);
    fixture.taskId = header.lastInsertId;
    progress(fixture);

    const operational = cloneRowByText(wfConnection, seed.operationalTable,
      'INICIO_TAREAS_WORKFLOW_ID_TAREA', seed.workflowTaskSeedId,
      new Map([
        ['inicio_tareas_workflow_id_tarea', String(fixture.taskId)],
        ['radicado', `'${technicalRadicado}'`], ['estado_modulo_radicado', '1'],
        ['flujo_trabajo_wf', '0']
      ]));
    assert.equal(operational.affected, 1, 'debe existir la fila operativa de la bandeja Workflow');
    fixture.operationalRowCreated = true;
    progress(fixture);

    const state = cloneRow(wfConnection, 'estados_tarea_workflow', 'id_Estado', seed.workflowStateSeedId,
      new Map([
        ['inicio_tareas_workflow_id_tarea', String(fixture.taskId)],
        ['id_usuario', String(workflowUserId)], ['id_usuario_workflow_flujo_trabajo', '0'],
        ['id_flujo_trabajo', '0'], ['id_actividad_flujo_trabajo', '0'],
        ['fecha_inicio', 'NOW()'], ['fecha_seleccion', 'NOW()'], ['fecha_fin', 'NULL'],
        ['estado_tarea', '0'], ['estado_activida_modulo_rad', '0'],
        ['estado_recuperacion_flujo_trabajo', '0']
      ]));
    assert.equal(state.affected, 1);
    fixture.workflowStateId = state.lastInsertId;
    progress(fixture);

    const radication = cloneRow(daConnection, 'ra_rad_estados_modulo_radicacion',
      'id_estado_radicado', seed.radicationSeedId,
      new Map([
        ['id_tarea_workflow', String(fixture.taskId)],
        ['id_usuario_radicado', String(radicationUserId)], ['estado', '0'],
        ['consecutivo_radicado', `'${technicalRadicado}'`]
      ]));
    assert.equal(radication.affected, 1);
    fixture.radicationStateId = radication.lastInsertId;
    progress(fixture);

    const templateRow = cloneRowByText(daConnection, seed.templateName, 'Consecutivo_Rad', seed.radicado,
      new Map([
        ['consecutivo_rad', `'${technicalRadicado}'`],
        ['destinatario_externo_id_dest_ext', String(seed.internalResponsibleId)]
      ]));
    assert.equal(templateRow.affected, 1, 'debe existir la fila técnica de plantilla del radicado');
    fixture.templateRowCreated = true;
    progress(fixture);

    const response = cloneRow(daConnection, 'ra_respuesta_radicado',
      'ID_RESPUESTA_RADICADO', seed.responseSeedId,
      new Map([
        ['id_tarea_wf', String(fixture.taskId)],
        ['radicado', `'${technicalRadicado}'`],
        ['id_remit_dest_int', String(seed.internalResponsibleId)],
        ['fecha_respueta', 'NOW()'],
        ['radicado_respuesta', `'E2E-SCRUM421-${fixture.taskId}'`],
        ['estado_respuesta', '2'],
        ['id_tipo_doc_respuesta', '0'],
        ['id_solicitudes_aprobacion_resp', '0'],
        ['fecha_registro_aprobacion', 'NOW()'],
        ['medio_envio', "'ELECTRONICO'"]
      ]));
    assert.equal(response.affected, 1);
    fixture.responseId = response.lastInsertId;
    progress(fixture);
    return fixture;
  } catch (error) {
    cleanupFixture(daConnection, wfConnection, fixture, '');
    throw error;
  }
}

function tableExists(connection, table) {
  return Number(queryRows(connection, `SELECT COUNT(*) FROM information_schema.tables
    WHERE table_schema=DATABASE() AND table_name='${table}'`)[0][0]) === 1;
}

function cleanupFixture(daConnection, wfConnection, fixture, idempotencyKey) {
  if (fixture.taskId > 0) {
    if (tableExists(wfConnection, 'workflow_event_outbox')) {
      executeSql(wfConnection, `DELETE FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`);
    }
    executeSql(wfConnection, `DELETE FROM workflow_terminaciones_idempotencia
      WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}`);
    executeSql(wfConnection, `DELETE FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}`);
  }
  if (fixture.responseId > 0) executeSql(daConnection,
    `DELETE FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=${fixture.responseId}`);
  if (fixture.templateRowCreated && isIdentifier(fixture.templateName)) executeSql(daConnection,
    `DELETE FROM \`${fixture.templateName}\` WHERE Consecutivo_Rad='${fixture.technicalRadicado}'`);
  if (fixture.radicationStateId > 0) executeSql(daConnection,
    `DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.radicationStateId}`);
  if (fixture.taskId > 0) {
    if (fixture.operationalRowCreated && isIdentifier(fixture.operationalTable)) executeSql(wfConnection,
      `DELETE FROM \`${fixture.operationalTable}\` WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}`);
    executeSql(wfConnection, `DELETE FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`);
    executeSql(wfConnection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}`);
  }
}


module.exports={discoverSeed,createFixture,cleanupFixture};
