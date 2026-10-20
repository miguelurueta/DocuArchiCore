const assert=require('node:assert/strict');
const path=require('node:path');
const {spawn}=require('node:child_process');
const {queryRows,snapshot}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

async function runCancellation({connection,fixture,client,config,token,connectorId,evidence,save}) {
  assert.equal(fixture.technicalClone,true);
  const row={id:'contract/cancellation',name:'contract/cancellation',status:'running',executedAtUtc:new Date().toISOString(),
    executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
    expected:{requestCancelled:true,serverObservedWaitingForDisposableState:true,noWrites:true},fixture:{taskId:fixture.taskId,stateId:fixture.stateId}};
  evidence.scenarios.push(row);save(evidence);
  const baseline=()=>({states:snapshot(connection,fixture.taskId),counts:queryRows(connection,`SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
    UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
    UNION ALL SELECT 'outbox',COUNT(*) FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`)});
  let holder,closed,pending;const controller=new AbortController();let released=false;
  const release=async()=>{if(holder&&!released){released=true;holder.stdin.end('release\n');await closed;}};
  try {
    row.persistenceBefore=baseline();
    holder=spawn('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'mysqlHoldWorkflowState.ps1'),
      '-TaskId',String(fixture.taskId),'-StateId',String(fixture.stateId)],{windowsHide:true,env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection},stdio:['pipe','pipe','pipe']});
    closed=new Promise((resolve,reject)=>{holder.once('exit',code=>code===0?resolve():reject(new Error(`Lock helper exited ${code}`)));holder.once('error',reject);});
    closed.catch(()=>{});holder.stdin.on('error',()=>{});
    const lockConnectionId=await new Promise((resolve,reject)=>{
      let output='';const timer=setTimeout(()=>reject(new Error('Lock acquisition timeout')),60000);
      holder.stdout.on('data',chunk=>{output+=chunk.toString();const match=output.match(/LOCK_ACQUIRED:(\d+)/);if(match){clearTimeout(timer);resolve(Number(match[1]));}});
      holder.once('exit',()=>{clearTimeout(timer);if(!output.includes('LOCK_ACQUIRED:'))reject(new Error('Lock helper exited before acquiring row'));});
      holder.once('error',error=>{clearTimeout(timer);reject(error);});holder.stderr.on('data',()=>{});
    });
    pending=client.request({method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${fixture.taskId}/terminaciones`),
      headers:{Authorization:`Bearer ${token}`,'Content-Type':'application/json','Idempotency-Key':`scrum421-cancel-${fixture.taskId}`},
      data:{tokenVersion:fixture.stateId,idConector:connectorId},signal:controller.signal,timeout:60000});
    await new Promise(resolve=>setTimeout(resolve,500));
    const waiting=Number(queryRows(connection,`SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>${lockConnectionId} AND ID<>CONNECTION_ID()
      AND INFO LIKE '%estados_tarea_workflow%' AND UPPER(INFO) LIKE '%FOR UPDATE%' AND INFO LIKE '%${fixture.taskId}%'`)[0][0]);
    row.observed={serverLockWaitCount:waiting,observerConnectionExcluded:true};assert.ok(waiting>0,'Must observe the real API request waiting on the disposable state');
    controller.abort();const response=await pending;
    Object.assign(row.observed,{http:response.statusCode,transportError:response.error,cancelled:!response.ok});
    assert.equal(response.statusCode,0);assert.match(response.error,/cancel/i);
    await release();await new Promise(resolve=>setTimeout(resolve,1000));
    row.persistenceAfter=baseline();assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
    row.assertions=[{name:'Real API POST observed waiting on the row lock before client cancellation',passed:true},
      {name:'Cancellation produced no committed state audit idempotency or outbox changes',passed:true}];row.status='passed';
  } catch(error){row.status='failed';row.error=error.message;throw error;}
  finally {controller.abort();await release();if(pending)await pending;save(evidence);console.log(JSON.stringify({case:row.id,status:row.status,observed:row.observed}));}
}
module.exports={runCancellation};
