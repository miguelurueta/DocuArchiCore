const assert=require('node:assert/strict');
const {queryRows,executeSql,cloneColumns,cloneRadicadoFixture,cleanupFixture,residueChecks,snapshot,first,request}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

async function runRouteEdges({connection,fixture,client,config,token,evidence,save,temporaryGroup,temporaryActivity,connector,destination,
  setGroup,restore,backup,persist}) {
  const journal=[];const columns=new Map();let child;
  const copy=(table,pk,source,overrides)=>{
    if(!columns.has(table))columns.set(table,cloneColumns(connection,table));
    const names=columns.get(table);
    const inserted=executeSql(connection,`INSERT INTO ${table} (${names.map(n=>`\`${n}\``).join(',')}) SELECT ${names.map(n=>overrides[n.toLowerCase()]??`src.\`${n}\``).join(',')} FROM ${table} src WHERE ${pk}=${source}`);
    assert.equal(inserted.affected,1);assert.ok(inserted.lastInsertId>0&&inserted.lastInsertId!==source);
    journal.push({table,pk,id:inserted.lastInsertId});evidence.routeEdgeFixture={status:'running',rows:journal};save(evidence);return inserted.lastInsertId;
  };
  const cleanupConfig=()=>{
    for(const row of [...journal].reverse())executeSql(connection,`DELETE FROM ${row.table} WHERE ${row.pk}=${row.id}${row.id===0?` AND Listado_Actividades_Workflow_Id_Actividad=${temporaryActivity}`:''}`);
    const residues=journal.length?queryRows(connection,journal.map(row=>`SELECT '${row.table}:${row.id}',COUNT(*) FROM ${row.table} WHERE ${row.pk}=${row.id}`).join(' UNION ALL ')):[];
    evidence.routeEdgeFixture={status:residues.every(r=>Number(r[1])===0)?'cleaned':'residue',rows:journal,residues};save(evidence);assert.equal(evidence.routeEdgeFixture.status,'cleaned');
  };
  try {
    const destA=copy('listado_actividades_workflow','Id_Actividad',destination,{nombre_actividad:`'A_EDGE_${fixture.taskId}'`});
    const destZ=copy('listado_actividades_workflow','Id_Actividad',destination,{nombre_actividad:`'Z_EDGE_${fixture.taskId}'`});
    const groupA=copy('grupos_workflow','Id_Grupo',44,{nombre_grupo:`'SCRUM421_DEST_A_${fixture.taskId}'`,id_actividad:String(destA)});
    const groupZ=copy('grupos_workflow','Id_Grupo',44,{nombre_grupo:`'SCRUM421_DEST_Z_${fixture.taskId}'`,id_actividad:String(destZ)});
    const connectorCopy=(dest,priority)=>copy('actividades_disponibles_envio','id_actividades_disponibles_envio',connector,
      {listado_actividades_workflow_id_actividad:String(temporaryActivity),id_actividad_siguiente:String(dest),prioridad_actividad:String(priority)});
    const conA=connectorCopy(destA,100);const conZ=connectorCopy(destZ,1);
    child=cloneRadicadoFixture(connection,{...fixture,activityId:temporaryActivity,sourceFlowId:0},137);
    executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=0,ID_ACTIVIDAD_FLUJO_TRABAJO=0,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0 WHERE id_Estado=${child.stateId};
      UPDATE ${child.dataTable} SET FLUJO_TRABAJO_WF=0 WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${child.taskId}`);
    backup.status='mutation-in-progress';backup.currentCase='route-edges';persist();setGroup(temporaryGroup);
    const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
    const get=()=>request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/transiciones`),headers});
    const post=id=>request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/terminaciones`),
      headers:{...headers,'Idempotency-Key':`scrum421-edge-${child.taskId}-${Date.now()}`},data:{tokenVersion:child.stateId,idConector:id}});
    const ids=r=>(first(first(r.data,['data']),['transiciones'])||[]).map(o=>Number(first(o,['idConector'])));
    const codes=r=>(first(r.data,['errors'])||[]).map(o=>first(o,['code']));
    const state=()=>({states:snapshot(connection,child.taskId),counts:queryRows(connection,`SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${child.taskId}
      UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${child.taskId}
      UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${child.taskId}`)});
    async function check(id,expected,action) {
      const row={id,name:id,status:'running',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',executedAtUtc:new Date().toISOString(),expected,
        fixture:{taskId:child.taskId,stateId:child.stateId,sourceActivity:temporaryActivity,sourceGroup:temporaryGroup}};
      evidence.scenarios.push(row);
      try {row.persistenceBefore=state();await action(row);row.persistenceAfter=state();assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
        row.assertions=[{name:'Real HTTP matches expected connector normalization or administrative replacement',passed:true},{name:'Task states audit idempotency and outbox unchanged',passed:true}];row.status='passed';
      } catch(error){row.status='failed';row.error=error.message;throw error;}
      finally {save(evidence);console.log(JSON.stringify({case:id,status:row.status,observed:row.observed}));}
    }
    await check('normalization/opposite-priority-order',{getHttp:200,connectorIds:[conA,conZ],priorities:[100,1]},async row=>{
      const r=await get();row.observed={getHttp:r.statusCode,connectorIds:ids(r),priorities:queryRows(connection,`SELECT id_actividades_disponibles_envio,Prioridad_Actividad FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio IN (${conA},${conZ}) ORDER BY id_actividades_disponibles_envio`)};
      assert.equal(r.statusCode,200);assert.deepEqual(ids(r),[conA,conZ]);
    });
    await check('normalization/invalid-required-id',{getHttp:409,postHttp:409,code:'WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE'},async row=>{
      assert.equal(Number(queryRows(connection,'SELECT COUNT(*) FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=0')[0][0]),0);
      const names=columns.get('actividades_disponibles_envio');
      journal.push({table:'actividades_disponibles_envio',pk:'id_actividades_disponibles_envio',id:0});save(evidence);
      try {
        // Session-only insertion semantics; no DDL or constraint changes. The helper
        // closes this dedicated connection/process. Avoid @user variables, which
        // the legacy driver interprets as missing parameters in this profile.
        executeSql(connection,`SET SESSION sql_mode=CONCAT_WS(',',@@SESSION.sql_mode,'NO_AUTO_VALUE_ON_ZERO');
          INSERT INTO actividades_disponibles_envio (id_actividades_disponibles_envio,${names.map(n=>`\`${n}\``).join(',')})
          SELECT 0,${names.map(n=>`\`${n}\``).join(',')} FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=${conA}`);
        assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=0 AND Listado_Actividades_Workflow_Id_Actividad=${temporaryActivity}`)[0][0]),1);
        const g=await get();const p=await post(conA);row.observed={getHttp:g.statusCode,postHttp:p.statusCode,getCodes:codes(g),postCodes:codes(p)};
        assert.equal(g.statusCode,409);assert.equal(p.statusCode,409);
        assert.ok(codes(g).includes('WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE'));assert.ok(codes(p).includes('WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE'));
      } finally {executeSql(connection,`DELETE FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=0 AND Listado_Actividades_Workflow_Id_Actividad=${temporaryActivity}`);}
    });
    await check('configuration-change/administrative-group-delete-recreate',{getHttp:200,postHttp:409,oldGroup:groupA,newGroup:groupZ},async row=>{
      const before=await get();assert.equal(before.statusCode,200);assert.ok(ids(before).includes(conA));row.previewBeforeChange=before.data;
      executeSql(connection,`DELETE FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=${conA}`);
      const replacement=connectorCopy(destZ,100);assert.notEqual(replacement,conA);assert.notEqual(groupA,groupZ);
      const after=await get();assert.equal(after.statusCode,200);assert.ok(ids(after).includes(replacement));assert.ok(!ids(after).includes(conA));
      const p=await post(conA);row.observed={getHttp:after.statusCode,postHttp:p.statusCode,connectorIds:ids(after),oldConnector:conA,newConnector:replacement,oldGroup:groupA,newGroup:groupZ,codes:codes(p)};
      assert.equal(p.statusCode,409);assert.ok(codes(p).includes('WORKFLOW_CONNECTOR_NOT_AVAILABLE'));
    });
  } finally {
    const restoredHash=restore();evidence.routeEdgeRestoration={status:'passed',before:backup.userHash,after:restoredHash};save(evidence);
    if(child){cleanupFixture(connection,child);const checks=residueChecks(connection,child);evidence.routeEdgeTask={taskId:child.taskId,status:checks.every(r=>Number(r.at(-1))===0)?'cleaned':'residue',checks};save(evidence);assert.equal(evidence.routeEdgeTask.status,'cleaned');}
    cleanupConfig();
  }
}
module.exports={runRouteEdges};
