const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const runLive = process.env.RUN_SCRUM419_LIVE_E2E === '1';
const canonicalSelection = process.env.RUN_SCRUM421_LIVE_E2E === '1';
const issueKey = canonicalSelection ? 'SCRUM-421' : 'SCRUM-419';
const reportDir = path.resolve(__dirname, '..', 'reports', canonicalSelection
  ? 'scrum-421-workflow-token-version-live' : 'scrum-419-workflow-token-version-live');

const { required, first, decodeClaims, connectionString, queryRows, discoverRadicadoSeed,
  safeIdentifier, cloneRadicadoFixture, cleanupFixture, residueChecks, snapshot, request
} = require('../src/workflowLiveFixtures');

function writeEvidence(value) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(value, null, 2));
}

test(`${issueKey} E2E real: GET entrega StateId numérico y POST valida versión vigente/obsoleta`, {
  skip: runLive ? false : 'set RUN_SCRUM419_LIVE_E2E=1',
  timeout: 3600000
}, async (t) => {
  // Do not leave the previous run's PASS visible while authentication or fixture
  // discovery is still pending (or if either fails before a fixture exists).
  writeEvidence({ issueKey, executedAtUtc: new Date().toISOString(), status: 'preparing', scenarios: [] });
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000),
    disableKeepAlive: canonicalSelection };

  const radicado = String(required('SCRUM419_RADICADO', process.env.SCRUM419_RADICADO));
  assert.equal(process.env.SCRUM419_EMAIL_DISPATCH_DISABLED, '1',
    'la prueba exige confirmar que el despachador de correo está deshabilitado');

  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const workflowAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const radicacionAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const connection = connectionString(workflowAlias);
  const radicacionConnection = connectionString(radicacionAlias, 'radicacion');
  const managementUserId = Number(required('claim usuarioid', first(claims, ['usuarioid', 'uid'])));
  const identity = queryRows(connection, `SELECT idU_suario FROM usuario_workflow
    WHERE Relacion_Gestion=${managementUserId} LIMIT 2`);
  assert.equal(identity.length, 1, 'el usuario autenticado debe tener identidad Workflow unívoca');
  const workflowUserId = Number(identity[0][0]);
  const seed = discoverRadicadoSeed(connection, radicado);
  let seedCorrection = null;
  if (canonicalSelection && seed.sourceFlowId > 0) {
    const activity = queryRows(connection, `SELECT listado_actividades_workflow_Id_Actividad,
      wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO FROM wf_registro_actividaes_flujos_trabajo
      WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${seed.flowActivityId}`);
    assert.equal(activity.length, 1, 'el fixture debe tener actividad de flujo única');
    assert.equal(Number(activity[0][1]), seed.sourceFlowId, 'el flujo debe coincidir con su actividad');
    assert.equal(seed.persistedFlowId, seed.sourceFlowId, 'el flujo del estado debe coincidir con el dato dinámico');
    if (seed.activityId !== Number(activity[0][0])) {
      seedCorrection = { originalActivityId: seed.activityId, clonedActivityId: Number(activity[0][0]),
        scope: 'technical-clone-only', reason: 'original-state-flow-activity-mismatch' };
      seed.activityId = Number(activity[0][0]);
    }
  }
  const registry = queryRows(radicacionConnection, `SELECT Nombre_plantilla_radicado
    FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${radicado}'`);
  assert.equal(registry.length, 1, 'el radicado debe resolver una plantilla única');
  const template = safeIdentifier(registry[0][0]);
  const responsible = queryRows(radicacionConnection,
    `SELECT Destinatario_Externo_id_Dest_Ext FROM ${template} WHERE Consecutivo_Rad='${radicado}'`);
  assert.equal(responsible.length, 1, 'el radicado debe resolver un responsable interno único');
  const internalResponsibleId = Number(responsible[0][0]);
  assert.ok(internalResponsibleId > 0, 'responsable interno inválido');
  const responsibleRelation = queryRows(radicacionConnection, `SELECT Relacion_Workflow
    FROM remit_dest_interno WHERE id_Remit_Dest_Int=${internalResponsibleId}`);
  assert.equal(responsibleRelation.length, 1, 'el responsable debe tener relación Workflow única');
  const destinationWorkflowUserId = Number(responsibleRelation[0][0]);
  assert.ok(destinationWorkflowUserId > 0, 'usuario Workflow destino inválido');
  const destinationIdentity = queryRows(connection, `SELECT Grupos_Workflow_Id_Grupo, ESTADO_USUARIO
    FROM usuario_workflow WHERE idU_suario=${destinationWorkflowUserId}`);
  assert.equal(destinationIdentity.length, 1, 'el usuario Workflow destino debe ser único');
  assert.equal(Number(destinationIdentity[0][1]), 1, 'el usuario Workflow destino debe estar activo');
  const fixture = cloneRadicadoFixture(connection, seed, workflowUserId);
  const taskId = fixture.taskId;
  const idempotencyKey = `scrum419-${Date.now()}`;
  let createdStateId = 0;
  const evidence = {
    schemaVersion: 1, issueKey, executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl, status: 'running', radicado,
    target: { sourceTaskId: seed.taskId, sourceStateId: seed.stateId,
      technicalTaskId: taskId, technicalStateId: fixture.stateId,
      routeId: seed.routeId, routeName: seed.routeName, activityId: seed.activityId,
      sourceFlowId: seed.sourceFlowId, internalResponsibleId, destinationWorkflowUserId },
    environment: { transport: 'http-kestrel', database: 'mysql-real-controlled-fixture',
      emailDispatch: 'disabled-for-e2e' },
    scenarios: [], seedCorrection
  };

  t.after(() => {
    try {
      cleanupFixture(connection, fixture);
      const residue = residueChecks(connection, fixture);
      evidence.cleanup = { status: 'failed', checks: residue };
      for (const row of residue) assert.equal(Number(row.at(-1)), 0,
        `residuo detectado: ${row.join('=')}`);
      evidence.cleanup.status = 'passed';
    } catch (error) {
      evidence.cleanup = { ...evidence.cleanup, status: 'failed', error: error.code || error.name };
      throw error;
    } finally {
      writeEvidence(evidence);
    }
  });

  try {
    // Register cleanup before renewing authentication: a failed login must not leak a clone.
    const executionClient = createHttpClient(config);
    const executionAuth = await login(config, executionClient);
    writeEvidence(evidence);
    const persisted = queryRows(connection, `SELECT id_Estado FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
        AND FECHA_SELECCION IS NOT NULL AND FECHA_FIN IS NULL AND ESTADO_TAREA=0`);
    assert.equal(persisted.length, 1, 'el fixture debe tener exactamente un estado activo seleccionado');
    const stateId = Number(persisted[0][0]);
    assert.ok(Number.isSafeInteger(stateId) && stateId > 0, 'StateId real inválido');

    const beforePreview = snapshot(connection, taskId);
    const preview = await request(executionClient, {
      method: 'GET', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/transiciones`),
      headers: { Authorization: `Bearer ${executionAuth.token}`, Accept: 'application/json' }
    });
    assert.equal(preview.statusCode, 200, JSON.stringify(preview.data));
    assert.equal(first(preview.data, ['success']), true);
    const previewData = required('preview.data', first(preview.data, ['data']));
    const tokenVersion = required('preview.tokenVersion', first(previewData, ['tokenVersion']));
    assert.equal(typeof tokenVersion, 'number', 'tokenVersion debe ser JSON number');
    assert.equal(tokenVersion, stateId, 'tokenVersion debe coincidir exactamente con id_Estado');
    const afterPreview = snapshot(connection, taskId);
    assert.deepEqual(afterPreview, beforePreview, 'el preview alteró los estados');
    const transitions = required('preview.transiciones', first(previewData, ['transiciones']));
    const permitted = transitions.filter((item) => first(item, ['permitida']) === true);
    assert.equal(permitted.length, 1,
      `el fixture debe exponer exactamente una transición permitida; encontradas=${permitted.length}`);
    const connectorId = Number(required('preview.transiciones[0].idConector',
      first(permitted[0], ['idConector'])));
    const connectorTarget = seed.sourceFlowId > 0
      ? queryRows(connection, `SELECT destino.listado_actividades_workflow_id_Actividad,
          destino.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO
        FROM wf_registro_conectores_actividades_envio_flujo_trabajo conector
        INNER JOIN wf_registro_actividaes_flujos_trabajo destino
          ON destino.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=conector.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO
         AND destino.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO
        WHERE conector.ID_REGISTRO_ACTIVIDAD_ENVIO=${connectorId}`)
      : queryRows(connection, `SELECT Id_Actividad_Siguiente, 0
        FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=${connectorId}`);
    assert.equal(connectorTarget.length, 1, 'el conector debe tener un destino persistido único');
    const destinationActivityId = Number(connectorTarget[0][0]);
    const destinationFlowActivityId = Number(connectorTarget[0][1]);
    evidence.target.connectorId = connectorId;
    evidence.target.destinationActivityId = destinationActivityId;
    evidence.target.destinationFlowActivityId = destinationFlowActivityId;
    evidence.scenarios.push({ name: 'preview-contract', http: 200, status: 'passed',
      ...(canonicalSelection ? { id:'contract/numeric-state-token',executedAtUtc:new Date().toISOString(),
        executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
        expected:{http:200,tokenVersion:stateId,type:'number'},observed:{http:preview.statusCode,tokenVersion,type:typeof tokenVersion},
        persistenceBefore:beforePreview,persistenceAfter:afterPreview,
        assertions:[{name:'JSON numeric token equals actual selected StateId',passed:true},{name:'State rows unchanged by GET',passed:true}]} : {}),
      requestId: first(first(preview.data, ['meta']), ['requestId']), tokenVersion, persistedStateId: stateId,
      response: preview.data });
    writeEvidence(evidence);

    const beforeStale = snapshot(connection, taskId);
    if (canonicalSelection && process.env.SCRUM421_ROLLBACK === '1') {
      const { runRollback } = require('../src/scrum421Rollback');
      await runRollback({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, connectorId, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_MANAGED === '1') {
      const { runManaged } = require('../src/scrum421Managed');
      await runManaged({ connection, client: executionClient, config,
        token: executionAuth.token, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_CANCELLATION === '1') {
      const { runCancellation } = require('../src/scrum421Cancellation');
      await runCancellation({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, connectorId, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_GROUP_CHANGES === '1') {
      const { runGroupChanges } = require('../src/scrum421GroupChanges');
      await runGroupChanges({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_IDENTITY_CASES === '1') {
      const { runIdentityCases } = require('../src/scrum421Identity');
      await runIdentityCases({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_FINAL_REGRESSION === '1') {
      const { runFinalRegression } = require('../src/scrum421FinalRegression');
      await runFinalRegression({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_TECHNICAL_FAILURES === '1') {
      const { runTechnicalFailures } = require('../src/scrum421TechnicalFailures');
      await runTechnicalFailures({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_ROUTE_PARITY === '1') {
      const { runRouteParity } = require('../src/scrum421RouteParity');
      await runRouteParity({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_ISOLATED_FLOW === '1') {
      const { runIsolatedFlow } = require('../src/scrum421IsolatedFlow');
      await runIsolatedFlow({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, connectorId, evidence, save: writeEvidence });
    }
    if (canonicalSelection && process.env.SCRUM421_EXTENDED_REJECTIONS === '1') {
      const { runLiveRejections } = require('../src/scrum421LiveRejections');
      await runLiveRejections({ connection, fixture, client: executionClient, config,
        token: executionAuth.token, connectorId, evidence, save: writeEvidence });
    }
    const stale = await request(executionClient, {
      method: 'POST', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/terminaciones`),
      headers: { Authorization: `Bearer ${executionAuth.token}`, Accept: 'application/json',
        'Content-Type': 'application/json', 'Idempotency-Key': `${idempotencyKey}-stale` },
      data: { tokenVersion: tokenVersion + 1, idConector: connectorId }
    });
    assert.equal(stale.statusCode, canonicalSelection ? 409 : 404, JSON.stringify(stale.data));
    if (canonicalSelection) {
      const errors = first(stale.data, ['errors']) || [];
      assert.ok(errors.some(error => first(error, ['code']) === 'WORKFLOW_TASK_CONCURRENCY_CONFLICT'),
        'la versión obsoleta debe devolver WORKFLOW_TASK_CONCURRENCY_CONFLICT');
    }
    assert.equal(first(stale.data, ['success']), false);
    const afterStale = snapshot(connection, taskId);
    assert.deepEqual(afterStale, beforeStale, 'la versión obsoleta produjo escritura parcial');
    evidence.scenarios.push({ name: 'obsolete-version', http: stale.statusCode, status: 'passed',
      ...(canonicalSelection ? { id:'contract/stale-token-409',executedAtUtc:new Date().toISOString(),
        executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
        expected:{http:409,code:'WORKFLOW_TASK_CONCURRENCY_CONFLICT'},
        observed:{http:stale.statusCode,codes:(first(stale.data,['errors'])||[]).map(e=>first(e,['code']))},
        persistenceBefore:beforeStale,persistenceAfter:afterStale,
        assertions:[{name:'Stale token returns HTTP 409 with concurrency code',passed:true},{name:'State rows unchanged after rejection',passed:true}]} : {}),
      request: { tokenVersion: tokenVersion + 1, idConector: connectorId }, response: stale.data,
      persistenceUnchanged: true });
    writeEvidence(evidence);

    const completed = await request(executionClient, {
      method: 'POST', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/terminaciones`),
      headers: { Authorization: `Bearer ${executionAuth.token}`, Accept: 'application/json',
        'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey },
      data: { tokenVersion, idConector: connectorId }
    });
    assert.equal(completed.statusCode, 200, JSON.stringify(completed.data));
    assert.equal(first(completed.data, ['success']), true);
    const completedData = required('completion.data', first(completed.data, ['data']));
    assert.equal(Number(first(completedData, ['idTareaCerrada'])), taskId);
    createdStateId = Number(first(completedData, ['idEstadoCreado']) || 0);
    assert.ok(createdStateId > 0, 'la terminación debe retornar el estado sucesor');
    const successor = queryRows(connection, `SELECT COALESCE(Id_Usuario,0),
        COALESCE(ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,0), Id_Actividad,
        COALESCE(ID_ACTIVIDAD_FLUJO_TRABAJO,0)
      FROM estados_tarea_workflow WHERE id_Estado=${createdStateId}`);
    assert.equal(successor.length, 1, 'debe existir exactamente un estado sucesor');
    assert.equal(Number(successor[0][0]), destinationWorkflowUserId,
      'el sucesor debe asignarse al responsable interno real');
    assert.equal(Number(successor[0][2]), destinationActivityId,
      'el sucesor debe conservar la actividad destino del conector');
    if (seed.sourceFlowId > 0) {
      assert.equal(Number(successor[0][1]), destinationWorkflowUserId,
        'el flujo debe persistir el responsable interno real');
      assert.equal(Number(successor[0][3]), destinationFlowActivityId,
        'el flujo debe avanzar a la actividad de flujo destino');
    }
    evidence.scenarios.push({ name: 'get-to-post-literal-token', http: 200, status: 'passed',
      ...(canonicalSelection ? { id:'regression/normal-transition',executedAtUtc:new Date().toISOString(),
        executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
        expected:{http:200,destinationActivityId,destinationFlowActivityId,destinationWorkflowUserId},
        observed:{http:completed.statusCode,createdStateId,successor},
        persistenceBefore:afterStale,persistenceAfter:snapshot(connection,taskId),
        assertions:[{name:'Real termination creates expected activity and responsible user',passed:true}]} : {}),
      request: { tokenVersion, idConector: connectorId }, response: completed.data,
      sameValueWithoutConversion: true,
      persistence: { createdStateId, internalResponsibleId, destinationWorkflowUserId,
        destinationActivityId, destinationFlowActivityId,
        successorWorkflowUserId: Number(successor[0][0]),
        successorFlowWorkflowUserId: Number(successor[0][1]) } });
    evidence.status = 'passed';
  } catch (error) {
    evidence.status = 'failed';
    evidence.error = error.message;
    throw error;
  } finally {
    writeEvidence(evidence);
  }
});
