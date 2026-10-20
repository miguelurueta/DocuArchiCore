const assert = require('node:assert/strict');
const { queryRows, executeSql, cloneColumns, first, request, safeIdentifier } = require('./workflowLiveFixtures');
const { joinUrl } = require('./utils');

// Only changes the disposable task passed by the fixture creator. Never edits
// an existing business task, user/group relation, or shared connector.
async function runLiveRejections({ connection, fixture, client, config, token, connectorId, evidence, save }) {
  assert.equal(fixture.technicalClone, true);
  assert.notEqual(fixture.taskId, fixture.sourceTaskId);
  const taskId = Number(fixture.taskId);
  const stateId = Number(fixture.stateId);
  assert.ok(Number.isSafeInteger(taskId) && taskId > 0 && Number.isSafeInteger(stateId) && stateId > 0);
  const table = safeIdentifier(fixture.dataTable);
  const stateWhere = `id_Estado=${stateId} AND Inicio_Tareas_Workflow_id_Tarea=${taskId}`;
  const saved = queryRows(connection, `SELECT Id_Usuario,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,
    ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,DATE_FORMAT(FECHA_SELECCION,'%Y-%m-%d %H:%i:%s'),Id_Actividad
    FROM estados_tarea_workflow WHERE ${stateWhere}`)[0];
  assert.ok(saved);
  const otherOwner = Number(queryRows(connection, `SELECT idU_suario FROM usuario_workflow
    WHERE idU_suario<>${Number(saved[0])} AND idU_suario>0 ORDER BY idU_suario LIMIT 1`)[0]?.[0]);
  assert.ok(Number.isSafeInteger(otherOwner) && otherOwner > 0);
  assert.match(saved[4], /^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$/);
  const baseline = () => ({
    states: queryRows(connection, `SELECT *
      FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} ORDER BY id_Estado`),
    counts: queryRows(connection, `SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${taskId}
      UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${taskId}
      UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${taskId}`)
  });
  const restore = () => executeSql(connection, `UPDATE estados_tarea_workflow SET Id_Usuario=${Number(saved[0])},
    ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${Number(saved[1])},ID_FLUJO_TRABAJO=${Number(saved[2])},
    ID_ACTIVIDAD_FLUJO_TRABAJO=${Number(saved[3])},FECHA_SELECCION='${saved[4]}',FECHA_FIN=NULL,Id_Actividad=${Number(saved[5])}
    WHERE ${stateWhere}; UPDATE ${table} SET FLUJO_TRABAJO_WF=${fixture.sourceFlowId} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId};`);
  const cases = [
    { id: 'identity/unselected-task', set: 'FECHA_SELECCION=NULL', http: 404, code: 'WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE' },
    { id: 'identity/closed-task', set: 'FECHA_FIN=NOW()', http: 404, code: 'WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE' },
    { id: 'identity/foreign-owner', set: `Id_Usuario=${otherOwner},ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${otherOwner}`, http: 403, code: 'WORKFLOW_TASK_ACCESS_DENIED' },
    { id: 'identity/contradictory-owner', set: `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${otherOwner}`, http: 403, code: 'WORKFLOW_TASK_ACCESS_DENIED' },
    { id: 'source/contradictory-flow', dynamic: fixture.sourceFlowId > 0 ? 0 : 1, http: 409, code: 'WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE' }
  ];
  if (fixture.sourceFlowId > 0) cases.push({ id: 'source/missing-flow-activity', set: 'ID_ACTIVIDAD_FLUJO_TRABAJO=0',
    http: 409, code: 'WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE' });
  const absentTaskId=999999999999;
  assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=${absentTaskId}`)[0][0]),0);
  cases.push({id:'identity/missing-task',taskId:absentTaskId,http:404,code:'WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE'});
  if(fixture.sourceFlowId>0) cases.push({id:'source/negative-dynamic-flow',dynamic:-taskId,http:409,
    code:'WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE',prepare:()=>{
      assert.ok(taskId<=2147483647);
      assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM wf_flujos_trabajo WHERE ID_WF_FLUJOS_TRABAJO=${-taskId}`)[0][0]),0);
      fixture.negativeFlowId=-taskId;
      evidence.negativeFlowFixture={id:-taskId,status:'preparing'};save(evidence);
      const names=cloneColumns(connection,'wf_flujos_trabajo');
      const result=executeSql(connection,`INSERT INTO wf_flujos_trabajo (ID_WF_FLUJOS_TRABAJO,${names.map(n=>`\`${n}\``).join(',')})
        SELECT ${-taskId},${names.map(n=>n.toLowerCase()==='nombre_flujo_trabajo'?`'E2E_NEG_${taskId}'`:`src.\`${n}\``).join(',')}
        FROM wf_flujos_trabajo src WHERE src.ID_WF_FLUJOS_TRABAJO=${fixture.sourceFlowId}`);
      assert.equal(result.affected,1);
    },cleanup:()=>{
      executeSql(connection,`DELETE FROM wf_flujos_trabajo WHERE ID_WF_FLUJOS_TRABAJO=${-taskId} AND NOMBRE_FLUJO_TRABAJO='E2E_NEG_${taskId}'`);
      const residue=Number(queryRows(connection,`SELECT COUNT(*) FROM wf_flujos_trabajo WHERE ID_WF_FLUJOS_TRABAJO=${-taskId}`)[0][0]);
      evidence.negativeFlowFixture={id:-taskId,status:residue===0?'cleaned':'residue',residue};
      assert.equal(residue,0);
    }});
  const phase=process.env.SCRUM421_REJECTIONS_PHASE || 'all';
  assert.ok(['all','additional'].includes(phase));
  for (const item of cases.filter(item=>phase==='all'||['identity/contradictory-owner','identity/missing-task','source/negative-dynamic-flow'].includes(item.id))) {
    const result = { id: item.id, variant: item.variant, name: item.id, status: 'running', executedAtUtc: new Date().toISOString(),
      executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
      expected: { getHttp: item.http, postHttp: item.http, code: item.code, persistenceUnchanged: true } };
    evidence.scenarios.push(result);
    try {
      if(item.prepare) item.prepare();
      if (item.set) executeSql(connection, `UPDATE estados_tarea_workflow SET ${item.set} WHERE ${stateWhere}`);
      if (item.dynamic !== undefined) executeSql(connection, `UPDATE ${table} SET FLUJO_TRABAJO_WF=${item.dynamic} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`);
      if(item.dynamic!==undefined) {
        result.persistedDynamicFlow=Number(queryRows(connection,`SELECT FLUJO_TRABAJO_WF FROM ${table} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`)[0][0]);
        assert.equal(result.persistedDynamicFlow,item.dynamic);
      }
      result.persistenceBefore = baseline();
      const headers = { Authorization: `Bearer ${token}`, Accept: 'application/json' };
      const requestTaskId=item.taskId ?? taskId;
      const get = await request(client, { method: 'GET', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${requestTaskId}/transiciones`), headers });
      const post = await request(client, { method: 'POST', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${requestTaskId}/terminaciones`),
        headers: { ...headers, 'Idempotency-Key': `scrum421-${taskId}-${item.id.replaceAll('/', '-')}`, 'Content-Type': 'application/json' },
        data: { tokenVersion: stateId, idConector: connectorId } });
      const codes = response => (first(response.data, ['errors']) || []).map(error => first(error, ['code']));
      result.observed = { getHttp: get.statusCode, postHttp: post.statusCode, getCodes: codes(get), postCodes: codes(post) };
      if(item.taskId) {
        result.observed.absentTaskRowsAfter=Number(queryRows(connection,`SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=${item.taskId}`)[0][0]);
        assert.equal(result.observed.absentTaskRowsAfter,0);
      }
      result.persistenceAfter = baseline();
      assert.equal(get.statusCode, item.http);
      assert.equal(post.statusCode, item.http);
      assert.ok(codes(get).includes(item.code));
      assert.ok(codes(post).includes(item.code));
      assert.deepEqual(result.persistenceAfter, result.persistenceBefore);
      result.assertions=[{name:'GET and POST return expected functional code and HTTP status',passed:true},{name:'Full state rows audit idempotency and outbox unchanged',passed:true}];
      result.status = 'passed';
    } catch (error) {
      result.status = 'failed';
      result.error = error.code || error.name;
      throw error;
    } finally {
      try {restore();if(item.cleanup)item.cleanup();}
      finally {save(evidence);console.log(JSON.stringify({ case: item.id, status: result.status, observed: result.observed }));}
    }
  }
}

module.exports = { runLiveRejections };
