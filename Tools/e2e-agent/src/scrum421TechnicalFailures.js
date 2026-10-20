const assert=require('node:assert/strict');
const {queryRows,executeSql,cloneColumns,cloneRadicadoFixture,cleanupFixture,residueChecks,snapshot,first,request}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

// A disposable route references a nonexistent dynamic table. This provokes a
// real persistence error without dropping/renaming tables or changing live configuration.
async function runTechnicalFailures({connection,fixture,client,config,token,evidence,save}) {
  assert.equal(fixture.technicalClone,true);
  const owner=Number(queryRows(connection,`SELECT Id_Usuario FROM estados_tarea_workflow WHERE id_Estado=${fixture.stateId}`)[0]?.[0]);
  assert.ok(owner>0);
  const routeName=`SCRUM421_E2E_${fixture.taskId}`;
  const journal=[];
  let child;
  const copy=(table,pk,sourceId,overrides)=>{
    const columns=cloneColumns(connection,table);
    const result=executeSql(connection,`INSERT INTO ${table} (${columns.map(n=>`\`${n}\``).join(',')})
      SELECT ${columns.map(n=>overrides[n.toLowerCase()]??`src.\`${n}\``).join(',')}
      FROM ${table} src WHERE ${pk}=${sourceId}`);
    assert.equal(result.affected,1);assert.ok(result.lastInsertId>0 && result.lastInsertId!==sourceId);
    journal.push({table,pk,id:result.lastInsertId});
    evidence.technicalFailureFixture={status:'preparing',rows:journal};save(evidence);
    return result.lastInsertId;
  };
  try {
    assert.equal(Number(queryRows(connection,`SELECT COUNT(*) FROM information_schema.tables WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='DAT_ADIC_TAR${routeName}'`)[0][0]),0);
    const routeId=copy('rutas_workflow','id_Ruta',fixture.routeId,{nombre_ruta:`'${routeName}'`,descripcion_ruta:"'Disposable technical error E2E'"});
    const activityId=copy('listado_actividades_workflow','Id_Actividad',fixture.activityId,{rutas_workflow_id_ruta:String(routeId)});
    child=cloneRadicadoFixture(connection,{...fixture,routeId,routeName,activityId,sourceFlowId:0},owner);
    executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=0,ID_ACTIVIDAD_FLUJO_TRABAJO=0,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0
      WHERE id_Estado=${child.stateId} AND Inicio_Tareas_Workflow_id_Tarea=${child.taskId};`);
    const baseline=()=>({states:snapshot(connection,child.taskId),counts:queryRows(connection,
      `SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${child.taskId}
       UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${child.taskId}
       UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${child.taskId}`)});
    const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
    for(const [method,id,suffix,code] of [
      ['GET','contract/get-unexpected-500-sanitized','transiciones','WORKFLOW_PREVIEW_UNEXPECTED_ERROR'],
      ['POST','contract/post-unexpected-500-sanitized','terminaciones','WORKFLOW_TRANSACTION_UNEXPECTED_ERROR']]) {
      const row={id,name:id,status:'running',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',executedAtUtc:new Date().toISOString(),
        fixture:{taskId:child.taskId,routeId,activityId,missingDynamicTableVerified:true},expected:{http:500,code,noWrites:true,sanitized:true}};
      evidence.scenarios.push(row);
      try {
        row.persistenceBefore=baseline();
        const response=await request(client,{method,url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/${suffix}`),
          headers:{...headers,'Idempotency-Key':`scrum421-technical-${child.taskId}`},
          ...(method==='POST'?{data:{tokenVersion:child.stateId,idConector:evidence.target.connectorId}}:{})});
        const errors=first(response.data,['errors'])||[];
        row.observed={http:response.statusCode,codes:errors.map(e=>first(e,['code'])),requestId:first(first(response.data,['meta']),['requestId'])};
        row.httpEvidence=response.data;
        assert.equal(response.statusCode,500);assert.ok(row.observed.codes.includes(code));assert.ok(row.observed.requestId);
        assert.doesNotMatch(JSON.stringify(response.data),/DAT_ADIC_TAR|SCRUM421_E2E_|\bSELECT\b|\bMySql\b|stacktrace|connectionstring/i);
        row.persistenceAfter=baseline();assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
        row.assertions=[{name:'Real persistence failure returns expected HTTP 500 and functional code',passed:true},{name:'Response has requestId without SQL or physical table details',passed:true},{name:'No partial transition',passed:true}];row.status='passed';
      } catch(error){row.status='failed';row.error=error.message;throw error;}
      finally{save(evidence);console.log(JSON.stringify({case:id,status:row.status,observed:row.observed}));}
    }
  } finally {
    let checks=[];
    if(child){cleanupFixture(connection,child);checks=residueChecks(connection,child);}
    for(const entry of [...journal].reverse())executeSql(connection,`DELETE FROM ${entry.table} WHERE ${entry.pk}=${entry.id}`);
    if(journal.length)checks.push(...queryRows(connection,journal.map(entry=>`SELECT '${entry.table}:${entry.id}',COUNT(*) FROM ${entry.table} WHERE ${entry.pk}=${entry.id}`).join(' UNION ALL ')));
    evidence.technicalFailureFixture={status:checks.every(row=>Number(row.at(-1))===0)?'cleaned':'residue',rows:journal,checks};
    save(evidence);assert.equal(evidence.technicalFailureFixture.status,'cleaned');
  }
}
module.exports={runTechnicalFailures};
