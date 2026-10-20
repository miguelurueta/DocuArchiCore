const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const {queryRows,executeSql,cloneColumns,cloneRadicadoFixture,cleanupFixture,residueChecks,snapshot,first,request}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

async function runGroupChanges({connection,fixture,client,config,token,evidence,save}) {
  assert.equal(fixture.technicalClone,true);
  const original=queryRows(connection,'SELECT Relacion_Gestion,Grupos_Workflow_Id_Grupo,Grupos_Workflow_Rutas_Workflow_id_Ruta FROM usuario_workflow WHERE idU_suario=137');
  assert.equal(original.length,1);const [management,group,route]=original[0].map(Number);
  assert.equal(group,44);assert.equal(route,fixture.routeId);
  const namesUser=queryRows(connection,'SHOW COLUMNS FROM usuario_workflow').map(r=>r[0]);
  const namesGroup=queryRows(connection,'SHOW COLUMNS FROM grupos_workflow').map(r=>r[0]);
  const hash=(table,names,where)=>{
    const rows=queryRows(connection,`SELECT SHA1(CONCAT_WS('|',${names.map(n=>`IFNULL(HEX(\`${n}\`),'NULL')`).join(',')})) FROM ${table} WHERE ${where}`);
    assert.equal(rows.length,1);return rows[0][0];
  };
  const userHash=()=>hash('usuario_workflow',namesUser,'idU_suario=137');
  const groupHash=()=>hash('grupos_workflow',namesGroup,`Id_Grupo=44 AND Rutas_Workflow_id_Ruta=${route}`);
  const backup={issueKey:'SCRUM-421',fingerprintAlgorithm:'SHA1',taskId:fixture.taskId,owner:137,management,group,route,
    userHash:userHash(),groupHash:groupHash(),duplicateUserId:null,status:'saved'};
  const file=path.resolve(__dirname,'../../../.tmp',`scrum421-identity-restore-${fixture.taskId}.json`);
  const persist=()=>fs.writeFileSync(file,JSON.stringify(backup,null,2));persist();
  evidence.groupChangeFixture={status:'preparing',original:{owner:137,management,group,route,userHash:backup.userHash,groupHash:backup.groupHash},backupPath:path.relative(path.resolve(__dirname,'../../..'),file)};save(evidence);
  const setGroup=id=>executeSql(connection,`UPDATE usuario_workflow SET Grupos_Workflow_Id_Grupo=${id} WHERE idU_suario=137`);
  const restore=()=>{setGroup(44);const restoredHash=userHash();assert.equal(restoredHash,backup.userHash);backup.status='restored-between-cases';persist();return restoredHash;};
  let temporaryGroup,temporaryActivity;
  try {
    const source=queryRows(connection,`SELECT id_Actividad FROM grupos_workflow WHERE Id_Grupo=44 AND Rutas_Workflow_id_Ruta=${route}`);
    assert.equal(source.length,1);const activity=Number(source[0][0]);
    const candidates=queryRows(connection,`SELECT c.id_actividades_disponibles_envio,c.Id_Actividad_Siguiente,g.Id_Grupo
      FROM actividades_disponibles_envio c JOIN grupos_workflow g ON g.id_Actividad=c.Id_Actividad_Siguiente AND g.Rutas_Workflow_id_Ruta=c.id_Ruta AND g.Estado_Grupo=1
      WHERE c.id_Ruta=${route} AND c.Listado_Actividades_Workflow_Id_Actividad=${activity}
        AND c.Estado_soicita_autorizacion=0 AND c.Estado_soicita_autorizacion_firma_digital=0 AND c.Estado_copia_estructura=0
        AND c.Estado_asigna_expediente=0 AND c.estado_firma_digital=0 AND c.estado_valida_balanceo=0
      ORDER BY c.id_actividades_disponibles_envio`);
    assert.ok(candidates.length>0);const [connector,destination,destinationGroup]=candidates[0].map(Number);
    assert.notEqual(destination,activity);
    const activityColumns=cloneColumns(connection,'listado_actividades_workflow');
    const createdActivity=executeSql(connection,`INSERT INTO listado_actividades_workflow (${activityColumns.map(n=>`\`${n}\``).join(',')})
      SELECT ${activityColumns.map(n=>n.toLowerCase()==='nombre_actividad'?`'SCRUM421_GROUP_ACT_${fixture.taskId}'`:`src.\`${n}\``).join(',')}
      FROM listado_actividades_workflow src WHERE Id_Actividad=${activity} AND Rutas_Workflow_id_Ruta=${route}`);
    assert.equal(createdActivity.affected,1);temporaryActivity=createdActivity.lastInsertId;assert.ok(temporaryActivity>0&&temporaryActivity!==activity);
    backup.temporaryActivityId=temporaryActivity;persist();
    const columns=cloneColumns(connection,'grupos_workflow');
    const overrides={nombre_grupo:`'SCRUM421_GROUP_${fixture.taskId}'`,id_actividad:String(temporaryActivity)};
    const inserted=executeSql(connection,`INSERT INTO grupos_workflow (${columns.map(n=>`\`${n}\``).join(',')})
      SELECT ${columns.map(n=>overrides[n.toLowerCase()]??`src.\`${n}\``).join(',')} FROM grupos_workflow src WHERE Id_Grupo=44 AND Rutas_Workflow_id_Ruta=${route}`);
    assert.equal(inserted.affected,1);temporaryGroup=inserted.lastInsertId;assert.ok(temporaryGroup>0&&temporaryGroup!==44);
    backup.temporaryGroupId=temporaryGroup;persist();
    evidence.groupChangeFixture={...evidence.groupChangeFixture,status:'running',temporaryGroup,temporaryActivity};save(evidence);
    if(process.env.SCRUM421_ROUTE_EDGES==='1') {
      const {runRouteEdges}=require('./scrum421RouteEdges');
      await runRouteEdges({connection,fixture,client,config,token,evidence,save,temporaryGroup,temporaryActivity,connector,destination,
        setGroup,restore,backup,persist});
      return;
    }
    for(const allowed of [false,true]) {
      // The group's activity controls whether the existing Route connector is still eligible.
      const child=cloneRadicadoFixture(connection,{...fixture,activityId:activity,sourceFlowId:0},137);
      const id=allowed?'configuration-change/new-group-still-authorized':'route-filter/wrong-effective-group';
      const row={id,name:id,status:'running',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',executedAtUtc:new Date().toISOString(),
        fixture:{taskId:child.taskId,stateId:child.stateId,originalGroup:44,temporaryGroup,connector,activity,destination,destinationGroup},
        expected:{previewBefore:200,getHttp:200,postHttp:allowed?200:409,connectorStillAllowed:allowed,restoreUser:true}};
      evidence.scenarios.push(row);
      const baseline=()=>({states:snapshot(connection,child.taskId),counts:queryRows(connection,
        `SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${child.taskId}
         UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${child.taskId}
         UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${child.taskId}`)});
      const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
      const get=()=>request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/transiciones`),headers});
      const ids=response=>(first(first(response.data,['data']),['transiciones'])||[]).map(c=>Number(first(c,['idConector'])));
      try {
        executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=0,ID_ACTIVIDAD_FLUJO_TRABAJO=0,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0 WHERE id_Estado=${child.stateId};
          UPDATE ${child.dataTable} SET FLUJO_TRABAJO_WF=0 WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${child.taskId}`);
        row.persistenceBefore=baseline();
        const before=await get();assert.equal(before.statusCode,200);assert.ok(ids(before).includes(connector));
        row.previewBeforeChange=before.data;
        let completed;
        try {
          backup.status='mutation-in-progress';backup.currentCase=id;persist();
          executeSql(connection,`UPDATE grupos_workflow SET id_Actividad=${allowed?activity:temporaryActivity} WHERE Id_Grupo=${temporaryGroup} AND Rutas_Workflow_id_Ruta=${route}`);
          setGroup(temporaryGroup);
          assert.equal(Number(queryRows(connection,'SELECT Grupos_Workflow_Id_Grupo FROM usuario_workflow WHERE idU_suario=137')[0][0]),temporaryGroup);
          const preview=await get();row.observed={getHttp:preview.statusCode,connectorIds:ids(preview)};row.previewAfterChange=preview.data;
          assert.equal(preview.statusCode,200);assert.equal(ids(preview).includes(connector),allowed);
          if(!allowed)assert.deepEqual(ids(preview),[]);
          completed=await request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/terminaciones`),
            headers:{...headers,'Idempotency-Key':`scrum421-group-${child.taskId}`},data:{tokenVersion:child.stateId,idConector:connector}});
          row.observed.postHttp=completed.statusCode;row.httpEvidence=completed.data;
          row.observed.codes=(first(completed.data,['errors'])||[]).map(e=>first(e,['code']));
          assert.equal(completed.statusCode,allowed?200:409);
          if(!allowed)assert.ok(row.observed.codes.includes('WORKFLOW_CONNECTOR_NOT_AVAILABLE'));
        } finally {const restoredHash=restore();executeSql(connection,`UPDATE grupos_workflow SET id_Actividad=${temporaryActivity} WHERE Id_Grupo=${temporaryGroup} AND Rutas_Workflow_id_Ruta=${route}`);row.restoration={status:'passed',userHashBefore:backup.userHash,userHashAfter:restoredHash};}
        row.persistenceAfter=baseline();
        if(!allowed)assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
        else {
          const created=Number(first(first(completed.data,['data']),['idEstadoCreado']));assert.ok(created>0);
          const actual=queryRows(connection,`SELECT Id_Actividad,Id_Usuario IS NULL,ID_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE id_Estado=${created} AND Inicio_Tareas_Workflow_id_Tarea=${child.taskId}`);
          assert.equal(actual.length,1);assert.deepEqual(actual[0].map(Number),[destination,1,0]);
          row.observed.createdStateId=created;row.observed.destinationState=actual[0].map(Number);
          assert.equal(row.persistenceAfter.states.length,row.persistenceBefore.states.length+1);
          assert.equal(Number(row.persistenceAfter.counts.find(r=>r[0]==='audit')[1]),1);
        }
        row.assertions=[{name:'Same token and connector revalidated against actual new group',passed:true},{name:allowed?'Transition persisted correct ordinary destination':'Rejected connector without task writes',passed:true},{name:'Original user fingerprint restored',passed:true}];row.status='passed';
      } catch(error){row.status='failed';row.error=error.message;throw error;}
      finally {cleanupFixture(connection,child);row.cleanup=residueChecks(connection,child);save(evidence);assert.ok(row.cleanup.every(r=>Number(r.at(-1))===0));
        console.log(JSON.stringify({case:id,status:row.status,observed:row.observed,restoration:row.restoration?.status}));}
    }
  } finally {
    restore();
    if(temporaryGroup)executeSql(connection,`DELETE FROM grupos_workflow WHERE Id_Grupo=${temporaryGroup} AND Rutas_Workflow_id_Ruta=${route} AND Nombre_Grupo='SCRUM421_GROUP_${fixture.taskId}'`);
    if(temporaryActivity)executeSql(connection,`DELETE FROM listado_actividades_workflow WHERE Id_Actividad=${temporaryActivity} AND Rutas_Workflow_id_Ruta=${route} AND Nombre_Actividad='SCRUM421_GROUP_ACT_${fixture.taskId}'`);
    const residueQueries=[];
    if(temporaryGroup)residueQueries.push(`SELECT COUNT(*) FROM grupos_workflow WHERE Id_Grupo=${temporaryGroup}`);
    if(temporaryActivity)residueQueries.push(`SELECT COUNT(*) FROM listado_actividades_workflow WHERE Id_Actividad=${temporaryActivity}`);
    const residues=residueQueries.length?queryRows(connection,residueQueries.join(' UNION ALL ')).reduce((sum,row)=>sum+Number(row[0]),0):0;
    const restoredGroupHash=groupHash();assert.equal(restoredGroupHash,backup.groupHash);assert.equal(residues,0);
    backup.status='restored';persist();evidence.groupChangeFixture={...evidence.groupChangeFixture,status:'restored',residues,restoredGroupHash};save(evidence);
  }
}
module.exports={runGroupChanges};
