const assert=require('node:assert/strict');
const {first,decodeClaims,connectionString,queryRows,snapshot,request,safeIdentifier}=require('./workflowLiveFixtures');
const {discoverSeed,createFixture,cleanupFixture}=require('./scrum421ManagedFixtures');
const {joinUrl}=require('./utils');

async function runManaged({connection,client,config,token,evidence,save}) {
  const claims=decodeClaims(token);const management=Number(first(claims,['usuarioid','uid']));
  const owner=Number(first(claims,['IdUsuarioWorkflow']));assert.ok(management>0&&owner>0);
  const da=connectionString(first(claims,['defaulalias']),'radicacion');assert.ok(da);
  // SCRUM-418's existing seed is read only. Every state, template and response written is a disposable clone.
  const sourceRadicado='2600466700075';
  const seed=discoverSeed(da,connection,sourceRadicado,management,owner);
  const radicators=queryRows(da,`SELECT Relacion_Id_Usuario_Radicacion FROM remit_dest_interno WHERE id_Remit_Dest_Int=${management}`);
  assert.equal(radicators.length,1);assert.ok(Number(radicators[0][0])>0);
  let fixture;
  const row={id:'regression/managed-destination',name:'regression/managed-destination',status:'running',executedAtUtc:new Date().toISOString(),
    executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',expected:{getHttp:200,postHttp:200,radicationState:2,source:'managed_destination',noConnector:true}};
  evidence.scenarios.push(row);save(evidence);
  try {
    fixture=createFixture(da,connection,seed,Number(radicators[0][0]),owner,value=>{
      fixture={...value};evidence.managedFixture={status:'preparing',...fixture};save(evidence);
    });
    row.fixture={taskId:fixture.taskId,stateId:fixture.workflowStateId,radicationStateId:fixture.radicationStateId,responseId:fixture.responseId,technicalRadicado:fixture.technicalRadicado,sourceRadicado};
    const state=()=>({states:snapshot(connection,fixture.taskId),radication:queryRows(da,`SELECT estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.radicationStateId}`),
      counts:queryRows(connection,`SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
        UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}`)});
    row.persistenceBefore=state();
    const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
    const policy=await request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/radicacion/estados/${fixture.radicationStateId}/politica-terminacion`),headers});
    row.observed={getHttp:policy.statusCode};assert.equal(policy.statusCode,200);
    const data=first(policy.data,['data']);assert.equal(first(data,['mode']),'WorkflowManagedDestination');
    const workflow=first(data,['workflow']);const preview=first(workflow,['managedDestinationPreview']);
    const previewToken=first(preview,['previewToken']);assert.ok(previewToken);
    const tokenVersion=Number(first(workflow,['tokenVersion']));assert.equal(tokenVersion,fixture.workflowStateId);
    assert.deepEqual(state(),row.persistenceBefore);
    const post=()=>request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${fixture.taskId}/terminaciones`),
      headers:{...headers,'Idempotency-Key':`scrum421-managed-${fixture.taskId}`},
      data:{tokenVersion,policyVersion:first(data,['policyVersion']),managedDestinationPreviewToken:previewToken}});
    const response=await post();row.observed.postHttp=response.statusCode;row.completion=response.data;assert.equal(response.statusCode,200);
    const result=first(response.data,['data']);const created=Number(first(result,['idEstadoCreado']));assert.ok(created>0);
    assert.equal(first(result,['radicacionActualizada']),true);
    const successor=queryRows(connection,`SELECT Id_Usuario,Id_Actividad,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,FECHA_FIN IS NULL FROM estados_tarea_workflow WHERE id_Estado=${created}`);
    assert.equal(successor.length,1);assert.deepEqual(successor[0].map(Number),[fixture.destinationWorkflowUserId,fixture.destinationActivityId,fixture.routeId,1]);
    const closed=queryRows(connection,`SELECT FECHA_FIN IS NOT NULL FROM estados_tarea_workflow WHERE id_Estado=${fixture.workflowStateId}`);assert.equal(Number(closed[0][0]),1);
    const audit=queryRows(connection,`SELECT datos_operacion FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}`);
    assert.equal(audit.length,1);assert.match(audit[0][0],/origen=managed_destination/);assert.match(audit[0][0],/conector=null/);
    row.persistenceAfter=state();assert.equal(Number(row.persistenceAfter.radication[0][0]),2);
    assert.equal(row.persistenceAfter.states.length,row.persistenceBefore.states.length+1);
    const replay=await post();assert.equal(replay.statusCode,200);assert.deepEqual(first(replay.data,['data']),result);assert.deepEqual(state(),row.persistenceAfter);
    Object.assign(row.observed,{createdStateId:created,successor:{stateId:created,activity:fixture.destinationActivityId,owner:fixture.destinationWorkflowUserId},radicationState:2,replayHttp:replay.statusCode,previewTokenPresent:true});
    row.assertions=[{name:'Real managed policy produces signed preview and accepts POST without connector',passed:true},
      {name:'Workflow successor Radicacion update audit and replay match current persistence',passed:true}];row.status='passed';
  } catch(error){row.status='failed';row.error=error.message;throw error;}
  finally {
    if(fixture){
      cleanupFixture(da,connection,fixture,'');
      const wf=queryRows(connection,`SELECT 'task',COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}
        UNION ALL SELECT 'state',COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}
        UNION ALL SELECT 'dynamic',COUNT(*) FROM ${safeIdentifier(fixture.operationalTable)} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}
        UNION ALL SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
        UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
        UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`);
      const rad=queryRows(da,`SELECT 'radication',COUNT(*) FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.radicationStateId}
        UNION ALL SELECT 'response',COUNT(*) FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=${fixture.responseId}
        UNION ALL SELECT 'template',COUNT(*) FROM ${safeIdentifier(fixture.templateName)} WHERE Consecutivo_Rad='${fixture.technicalRadicado}'`);
      row.cleanup=[...wf,...rad];evidence.managedFixture={...fixture,status:row.cleanup.every(r=>Number(r.at(-1))===0)?'cleaned':'residue',checks:row.cleanup};
      save(evidence);assert.equal(evidence.managedFixture.status,'cleaned');
    }
    save(evidence);console.log(JSON.stringify({case:row.id,status:row.status,observed:row.observed}));
  }
}
module.exports={runManaged};
