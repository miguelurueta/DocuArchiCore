const assert=require('node:assert/strict');
const fs=require('node:fs');
const {queryRows,snapshot,request,first}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

async function runRollback({connection,fixture,client,config,token,connectorId,evidence,save}) {
  assert.equal(fixture.technicalClone,true);assert.ok(process.env.SCRUM421_ROLLBACK_EVIDENCE);
  const baseline=()=>({states:snapshot(connection,fixture.taskId),counts:queryRows(connection,`SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
    UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
    UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`)});
  const row={id:'regression/rollback-after-write',name:'regression/rollback-after-write',status:'running',executedAtUtc:new Date().toISOString(),
    executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
    expected:{http:500,code:'WORKFLOW_TRANSACTION_UNEXPECTED_ERROR',successorObservedInsideTransaction:1,persistenceUnchanged:true},
    faultInjection:'Test-only decorator throws after production successor repository inserts a real MySQL row; controller service and transaction remain production implementations.'};
  evidence.scenarios.push(row);save(evidence);
  try {
    row.persistenceBefore=baseline();
    const response=await request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${fixture.taskId}/terminaciones`),
      headers:{Authorization:`Bearer ${token}`,'Content-Type':'application/json','Idempotency-Key':`scrum421-rollback-${fixture.taskId}`},
      data:{tokenVersion:fixture.stateId,idConector:connectorId}});
    row.observed={http:response.statusCode,codes:(first(response.data,['errors'])||[]).map(e=>first(e,['code']))};row.httpEvidence=response.data;
    assert.equal(response.statusCode,500);assert.ok(row.observed.codes.includes('WORKFLOW_TRANSACTION_UNEXPECTED_ERROR'));
    assert.doesNotMatch(JSON.stringify(response.data),/controlled failure|INSERT INTO|SELECT COUNT|stackTrace/i);
    const records=fs.readFileSync(process.env.SCRUM421_ROLLBACK_EVIDENCE,'utf8').trim().split(/\r?\n/).filter(Boolean).map(line=>JSON.parse(line)).filter(r=>r.taskId===fixture.taskId);
    assert.equal(records.length,1);assert.equal(records[0].observedRowsInsideTransaction,1);assert.equal(records[0].stage,'AfterRealSuccessorInsert');
    row.observed.injectedFailure=records[0];
    const remaining=Number(queryRows(connection,`SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado=${Number(records[0].createdStateId)} AND Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`)[0][0]);
    assert.equal(remaining,0);row.observed.successorRowsAfterRollback=remaining;
    row.persistenceAfter=baseline();assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
    row.assertions=[{name:'Real successor INSERT observed inside MySQL transaction before controlled fault',passed:true},
      {name:'HTTP 500 sanitized and source state successor audit idempotency outbox rolled back',passed:true}];row.status='passed';
  } catch(error){row.status='failed';row.error=error.message;throw error;}
  finally {save(evidence);console.log(JSON.stringify({case:row.id,status:row.status,observed:row.observed}));}
}
module.exports={runRollback};
