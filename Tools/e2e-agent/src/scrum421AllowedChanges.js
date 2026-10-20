const assert=require('node:assert/strict');
const {queryRows,executeSql,cloneRadicadoFixture,cleanupFixture,residueChecks,first,request,decodeClaims,connectionString,safeIdentifier}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

async function runAllowedChanges({connection,fixture,client,config,token,evidence,save,insertCopy,newConnector,
  flowId,sourceActivity,destinationActivity,currentConnector,target,owner,baseline,mode='allowed'}) {
  const activityTable='wf_registro_actividaes_flujos_trabajo';
  const connectorTable='wf_registro_conectores_actividades_envio_flujo_trabajo';
  const activity=insertCopy('listado_actividades_workflow','Id_Actividad',Number(target[1]),{nombre_actividad:`'SCRUM421_ALLOWED_${fixture.taskId}'`});
  executeSql(connection,`UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${activity} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${destinationActivity};
    UPDATE ${connectorTable} SET ID_ACTIVIDAD_DESTINO=${activity} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector}`);
  const metadata=queryRows(connection,`SELECT UPPER(TRIM(g.Nombre_tipo_actividad)) FROM listado_actividades_workflow a
    JOIN actividades_generales_workflow g ON g.Id_Actividad_General=a.Actividades_Generales_Workflow_Id_Actividad_General WHERE a.Id_Actividad=${activity}`);
  assert.equal(metadata.length,1);assert.equal(metadata[0][0],'USUARIORESPONSABLE');
  let resolvedOwner=evidence.target.destinationWorkflowUserId;
  if(mode==='filing') {
    const claims=decodeClaims(token);const da=connectionString(first(claims,['defaulalias']),'radicacion');assert.ok(da);
    const radicado=process.env.SCRUM419_RADICADO;assert.match(radicado,/^\d{6,30}$/);
    const registry=queryRows(da,`SELECT Nombre_plantilla_radicado FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${radicado}'`);
    assert.equal(registry.length,1);const template=safeIdentifier(registry[0][0]);
    const relation=queryRows(da,`SELECT u.Relacion_Gestion,r.Relacion_Workflow FROM ${template} t
      JOIN usuario_radicador u ON u.id_usuario=t.Usuario_Radicador_id_usuario
      JOIN remit_dest_interno r ON r.id_Remit_Dest_Int=u.Relacion_Gestion WHERE t.Consecutivo_Rad='${radicado}'`);
    assert.equal(relation.length,1);resolvedOwner=Number(relation[0][1]);assert.ok(resolvedOwner>0);
    const destinationRelation=queryRows(connection,`SELECT u.idU_suario,g.Id_Grupo,g.ID_ACTIVIDAD FROM usuario_workflow u
      JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo AND g.Rutas_Workflow_id_Ruta=${fixture.routeId} WHERE u.idU_suario=${resolvedOwner}`);
    assert.equal(destinationRelation.length,1);
    const general=queryRows(connection,"SELECT Id_Actividad_General FROM actividades_generales_workflow WHERE UPPER(TRIM(Nombre_tipo_actividad))='USUARIORESPONSABLERADICADOR'");
    assert.equal(general.length,1);assert.ok(Number(general[0][0])>0);
    executeSql(connection,`UPDATE listado_actividades_workflow SET Actividades_Generales_Workflow_Id_Actividad_General=${Number(general[0][0])} WHERE Id_Actividad=${activity}`);
    metadata[0][0]='USUARIORESPONSABLERADICADOR';
    evidence.filingResponsibleFixture={managementUser:Number(relation[0][0]),workflowUser:resolvedOwner,workflowRelation:destinationRelation[0].map(Number)};save(evidence);
  }
  const codes=response=>(first(response.data,['errors'])||[]).map(e=>first(e,['code']));
  const options=response=>first(first(response.data,['data']),['transiciones'])||[];
  const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
  for(const id of (mode==='filing'?['regression/virtual-filing-responsible']:['configuration-change/added-other-connector-allowed','configuration-change/renamed-destination-allowed',
    'parity/flow-get-post-destination-rules','regression/virtual-responsible','regression/notification-boundary-no-real-email'])) {
    const child=cloneRadicadoFixture(connection,fixture,owner);
    const row={id,name:id,status:'running',executedAtUtc:new Date().toISOString(),executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
      expected:{getHttp:200,postHttp:200,connectorId:currentConnector,activity,flowId,destinationActivity,responsible:resolvedOwner},
      fixture:{taskId:child.taskId,stateId:child.stateId,metadata:metadata[0][0]}};
    evidence.scenarios.push(row);save(evidence);let extra;
    const get=()=>request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/transiciones`),headers});
    try {
      executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=${flowId},ID_ACTIVIDAD_FLUJO_TRABAJO=${sourceActivity} WHERE id_Estado=${child.stateId};
        UPDATE ${child.dataTable} SET FLUJO_TRABAJO_WF=${flowId} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${child.taskId}`);
      row.persistenceBefore=baseline(child.taskId);
      const before=await get();assert.equal(before.statusCode,200);
      const selectedBefore=options(before).find(o=>Number(first(o,['idConector']))===currentConnector);assert.ok(selectedBefore);
      row.previewBeforeChange=before.data;
      assert.deepEqual(baseline(child.taskId),row.persistenceBefore);
      if(id==='configuration-change/added-other-connector-allowed')extra=newConnector({id_actividad_destino:String(activity)});
      if(id==='configuration-change/renamed-destination-allowed')executeSql(connection,`UPDATE listado_actividades_workflow SET NOMBRE_ACTIVIDAD='SCRUM421_RENAMED_${child.taskId}' WHERE Id_Actividad=${activity}`);
      const after=await get();assert.equal(after.statusCode,200);
      const selected=options(after).find(o=>Number(first(o,['idConector']))===currentConnector);assert.ok(selected);
      assert.equal(first(first(after.data,['data']),['tokenVersion']),child.stateId);
      assert.equal(first(selected,['connectorSource']),'Flujo');
      if(extra)assert.ok(options(after).some(o=>Number(first(o,['idConector']))===extra));
      if(id==='configuration-change/renamed-destination-allowed')assert.equal(first(first(selected,['destino']),['nombreActividad']),`SCRUM421_RENAMED_${child.taskId}`);
      const requirements=(first(selected,['requisitos'])||[]).map(r=>first(r,['codigo']));
      assert.ok(requirements.includes('EMAIL_NOTIFICATION_CONFIGURED'));
      assert.deepEqual(baseline(child.taskId),row.persistenceBefore);
      const result=await request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/terminaciones`),
        headers:{...headers,'Idempotency-Key':`scrum421-allowed-${child.taskId}`},data:{tokenVersion:child.stateId,idConector:currentConnector}});
      row.observed={getHttp:after.statusCode,postHttp:result.statusCode,codes:codes(result),connectorIds:options(after).map(o=>Number(first(o,['idConector'])))};
      row.httpEvidence={preview:after.data,completion:result.data};assert.equal(result.statusCode,200);
      if(id==='regression/notification-boundary-no-real-email') {
        assert.equal(process.env.SCRUM419_EMAIL_DISPATCH_DISABLED,'1');
        assert.equal(process.env.EmailDispatch__EnableDispatchService,'false');
        assert.equal(first(first(result.data,['data']),['notificacion']),null);
        row.observed.notification=null;row.observed.emailDispatchDisabled=true;
      }
      const created=Number(first(first(result.data,['data']),['idEstadoCreado']));assert.ok(created>0);
      const successor=queryRows(connection,`SELECT Id_Actividad,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_FLUJO_TRABAJO,Id_Usuario,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO FROM estados_tarea_workflow
        WHERE id_Estado=${created} AND Inicio_Tareas_Workflow_id_Tarea=${child.taskId}`);
      assert.equal(successor.length,1);row.observed.successor=successor[0].map(Number);
      assert.deepEqual(row.observed.successor,[activity,destinationActivity,flowId,resolvedOwner,resolvedOwner]);
      row.persistenceAfter=baseline(child.taskId);
      row.assertions=[{name:'Real previews preserve state and authorize same connector and numeric token',passed:true},
        {name:'Real POST persists the selected flow destination and current virtual responsible user',passed:true}];row.status='passed';
    } catch(error) {row.status='failed';row.error=error.message;throw error;}
    finally {
      if(extra)executeSql(connection,`DELETE FROM ${connectorTable} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${extra}`);
      cleanupFixture(connection,child);row.cleanup=residueChecks(connection,child);
      if(!row.cleanup.every(r=>Number(r.at(-1))===0))row.status='cleanup-failed';
      save(evidence);console.log(JSON.stringify({case:id,status:row.status,observed:row.observed}));
      assert.ok(row.cleanup.every(r=>Number(r.at(-1))===0));
    }
  }
}
module.exports={runAllowedChanges};
