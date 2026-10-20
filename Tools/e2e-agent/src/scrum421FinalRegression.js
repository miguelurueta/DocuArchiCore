const assert=require('node:assert/strict');
const {queryRows,executeSql,cloneColumns,cloneRadicadoFixture,cleanupFixture,residueChecks,snapshot,first,request}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

// Reuses SCRUM-379's real final-state/replay assertions against a disposable
// task with a coherent SCRUM-421 source. Existing connectors remain read only.
async function runFinalRegression(context) {
  const {connection,fixture,evidence,save}=context;
  assert.equal(fixture.technicalClone,true);
  const journal=[];
  const copy=(table,pk,source,overrides)=>{
    const names=cloneColumns(connection,table);
    const inserted=executeSql(connection,`INSERT INTO ${table} (${names.map(n=>`\`${n}\``).join(',')})
      SELECT ${names.map(n=>overrides[n.toLowerCase()]??`src.\`${n}\``).join(',')} FROM ${table} src WHERE ${pk}=${source}`);
    assert.equal(inserted.affected,1);assert.ok(inserted.lastInsertId>0 && inserted.lastInsertId!==source);
    journal.push({table,pk,id:inserted.lastInsertId});
    evidence.finalConfigurationFixture={status:'preparing',rows:journal};save(evidence);
    return inserted.lastInsertId;
  };
  try {
    const finalRows=queryRows(connection,`SELECT Id_Actividad FROM listado_actividades_workflow WHERE Rutas_Workflow_id_Ruta=${fixture.routeId} AND actividad_final=1`);
    assert.equal(finalRows.length,1);
    const originalSource=Number(queryRows(connection,`SELECT ID_ACTIVIDAD_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE id_Estado=${fixture.stateId}`)[0][0]);
    const flow=copy('wf_flujos_trabajo','ID_WF_FLUJOS_TRABAJO',fixture.sourceFlowId,{nombre_flujo_trabajo:`'E2E_FINAL_${fixture.taskId}'`});
    const activityTable='wf_registro_actividaes_flujos_trabajo';
    const source=copy(activityTable,'ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO',originalSource,{wf_flujos_trabajo_id_wf_flujos_trabajo:String(flow)});
    const destination=copy(activityTable,'ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO',originalSource,
      {wf_flujos_trabajo_id_wf_flujos_trabajo:String(flow),listado_actividades_workflow_id_actividad:String(Number(finalRows[0][0])),actividad_inicio:'0',actividad_final:'1'});
    copy('wf_registro_conectores_actividades_envio_flujo_trabajo','ID_REGISTRO_ACTIVIDAD_ENVIO',evidence.target.connectorId,
      {wf_flujos_trabajo_id_wf_flujos_trabajo:String(flow),ident_actividad_flujo_trab_fuente:String(source),
        ident_actividad_flujo_trab_destino:String(destination),id_actividad_destino:String(Number(finalRows[0][0])),
        id_usuario_workflow_fuente:'0',id_usuario_workflow_destino:'NULL',estado_evia_correo:'0',estado_soicita_autorizacion:'0',
        estado_soicita_autorizacion_firma_digital:'0',estado_copia_estructura:'0',estado_asigna_expediente:'0',
        estado_firma_digital:'0',estado_valida_balanceo:'0',estado_copia_estructura_total:'0'});
    await runPreparedFinalRegression({...context,fixture:{...fixture,sourceFlowId:flow}});
  } finally {
    for(const row of [...journal].reverse())executeSql(connection,`DELETE FROM ${row.table} WHERE ${row.pk}=${row.id}`);
    const checks=journal.length?queryRows(connection,journal.map(row=>`SELECT '${row.table}:${row.id}',COUNT(*) FROM ${row.table} WHERE ${row.pk}=${row.id}`).join(' UNION ALL ')):[];
    evidence.finalConfigurationFixture={status:checks.every(row=>Number(row.at(-1))===0)?'cleaned':'residue',rows:journal,checks};
    save(evidence);assert.equal(evidence.finalConfigurationFixture.status,'cleaned');
  }
}

async function runPreparedFinalRegression({connection,fixture,client,config,token,evidence,save}) {
  assert.equal(fixture.technicalClone,true);
  const owner=Number(queryRows(connection,`SELECT Id_Usuario FROM estados_tarea_workflow WHERE id_Estado=${fixture.stateId}`)[0]?.[0]);
  assert.ok(owner>0 && fixture.sourceFlowId>0);
  const finalRows=queryRows(connection,`SELECT Id_Actividad FROM listado_actividades_workflow WHERE Rutas_Workflow_id_Ruta=${fixture.routeId} AND actividad_final=1`);
  assert.equal(finalRows.length,1,'Final activity must be unique for the actual route');
  const finalActivity=Number(finalRows[0][0]);
  const candidates=queryRows(connection,`SELECT c.ID_REGISTRO_ACTIVIDAD_ENVIO,c.ID_ACTIVIDAD_FUENTE,c.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE
    FROM wf_registro_conectores_actividades_envio_flujo_trabajo c
    JOIN wf_registro_actividaes_flujos_trabajo src ON src.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=c.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE
      AND src.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=c.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO AND src.listado_actividades_workflow_Id_Actividad=c.ID_ACTIVIDAD_FUENTE
    JOIN wf_registro_actividaes_flujos_trabajo dst ON dst.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=c.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO
      AND dst.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=c.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO AND dst.listado_actividades_workflow_Id_Actividad=c.ID_ACTIVIDAD_DESTINO
    WHERE c.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=${fixture.sourceFlowId} AND c.ID_ACTIVIDAD_DESTINO=${finalActivity}
      AND (c.ID_USUARIO_WORKFLOW_FUENTE IS NULL OR c.ID_USUARIO_WORKFLOW_FUENTE=0 OR c.ID_USUARIO_WORKFLOW_FUENTE=${owner})
      AND c.Estado_soicita_autorizacion=0 AND c.Estado_soicita_autorizacion_firma_digital=0
      AND c.Estado_copia_estructura=0 AND c.Estado_asigna_expediente=0 AND c.estado_firma_digital=0
      AND c.estado_valida_balanceo=0 AND c.Estado_copia_estructura_total=0 ORDER BY c.ID_REGISTRO_ACTIVIDAD_ENVIO`);
  assert.ok(candidates.length>0,'Need a real authorized final connector without document prerequisites');
  const [connectorId,activityId,flowActivityId]=candidates[0].map(Number);
  const child=cloneRadicadoFixture(connection,{...fixture,activityId},owner);
  const row={id:'regression/final-transition-no-successor',name:'regression/final-transition-no-successor',status:'running',
    executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',executedAtUtc:new Date().toISOString(),
    fixture:{taskId:child.taskId,stateId:child.stateId,connectorId,activityId,flowActivityId,finalActivity},
    expected:{getHttp:200,postHttp:200,type:'Final',successorTaskId:null,finalActivity,replayNoWrites:true}};
  evidence.scenarios.push(row);
  const baseline=()=>({states:snapshot(connection,child.taskId),counts:queryRows(connection,
    `SELECT 'task',COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=${child.taskId}
     UNION ALL SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${child.taskId}
     UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${child.taskId}
     UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${child.taskId}`)});
  try {
    executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=${fixture.sourceFlowId},ID_ACTIVIDAD_FLUJO_TRABAJO=${flowActivityId} WHERE id_Estado=${child.stateId} AND Inicio_Tareas_Workflow_id_Tarea=${child.taskId};
      UPDATE ${child.dataTable} SET FLUJO_TRABAJO_WF=${fixture.sourceFlowId} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${child.taskId};`);
    row.persistenceBefore=baseline();
    const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json','Idempotency-Key':`scrum421-final-${child.taskId}`};
    const preview=await request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/transiciones`),headers});
    row.observed={getHttp:preview.statusCode};row.previewEvidence=preview.data;
    assert.equal(preview.statusCode,200);
    assert.equal(first(first(preview.data,['data']),['tokenVersion']),child.stateId);
    const matches=(first(first(preview.data,['data']),['transiciones'])||[]).filter(c=>Number(first(c,['idConector']))===connectorId);
    assert.equal(matches.length,1);assert.equal(first(matches[0],['connectorSource']),'Flujo');
    const confirm=()=>request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/terminaciones`),headers,data:{tokenVersion:child.stateId,idConector:connectorId}});
    const completed=await confirm();row.observed.postHttp=completed.statusCode;row.httpEvidence=completed.data;
    assert.equal(completed.statusCode,200);
    const data=first(completed.data,['data']);
    assert.equal(String(first(data,['tipo'])).toLowerCase(),'final');
    assert.equal(first(data,['idTareaSucesora']),null);
    assert.equal(Number(first(data,['idTareaCerrada'])),child.taskId);
    const createdStateId=Number(first(data,['idEstadoCreado']));assert.ok(createdStateId>0);
    const finalState=queryRows(connection,`SELECT Id_Actividad,Id_Usuario IS NULL,ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO
      FROM estados_tarea_workflow WHERE id_Estado=${createdStateId} AND Inicio_Tareas_Workflow_id_Tarea=${child.taskId}`);
    assert.equal(finalState.length,1);assert.deepEqual(finalState[0].map(Number),[finalActivity,1,0,0,0]);
    assert.equal(Number(queryRows(connection,`SELECT FECHA_FIN IS NOT NULL FROM estados_tarea_workflow WHERE id_Estado=${child.stateId}`)[0][0]),1);
    row.persistenceAfter=baseline();
    assert.equal(row.persistenceAfter.states.length,row.persistenceBefore.states.length+1);
    assert.equal(Number(row.persistenceAfter.counts.find(r=>r[0]==='task')[1]),1);
    assert.equal(Number(row.persistenceAfter.counts.find(r=>r[0]==='audit')[1]),1);
    row.observed.createdStateId=createdStateId;row.observed.finalState=finalState[0].map(Number);
    const replay=await confirm();row.observed.replayHttp=replay.statusCode;
    assert.equal(replay.statusCode,200);assert.deepEqual(first(replay.data,['data']),data);
    row.persistenceAfterReplay=baseline();assert.deepEqual(row.persistenceAfterReplay,row.persistenceAfter);
    row.assertions=[{name:'Preview authorizes actual final connector',passed:true},{name:'Final creates final state on same task with null user and zero successor flow',passed:true},
      {name:'Original state closed and exactly one audit persisted',passed:true},{name:'Replay returns same result without writes',passed:true}];row.status='passed';
  } catch(error){row.status='failed';row.error=error.message;throw error;}
  finally {
    cleanupFixture(connection,child);const checks=residueChecks(connection,child);
    evidence.finalFixture={taskId:child.taskId,status:checks.every(r=>Number(r.at(-1))===0)?'cleaned':'residue',checks};
    save(evidence);assert.equal(evidence.finalFixture.status,'cleaned');
    console.log(JSON.stringify({case:row.id,status:row.status,observed:row.observed}));
  }
}
module.exports={runFinalRegression};
