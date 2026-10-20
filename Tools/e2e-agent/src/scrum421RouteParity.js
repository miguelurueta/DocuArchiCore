const assert=require('node:assert/strict');
const {queryRows,executeSql,cloneRadicadoFixture,cleanupFixture,residueChecks,first,request}=require('./workflowLiveFixtures');
const {joinUrl}=require('./utils');

// Uses existing authorized Route configuration and a fresh task; never edits a shared group or connector.
async function runRouteParity({connection,fixture,client,config,token,evidence,save}) {
  assert.equal(fixture.technicalClone,true);
  const regression=process.env.SCRUM421_ROUTE_REGRESSION==='1';
  const identity=queryRows(connection,`SELECT u.idU_suario,u.Grupos_Workflow_Id_Grupo,g.ID_ACTIVIDAD,a.RUTAS_WORKFLOW_ID_RUTA
    FROM estados_tarea_workflow e JOIN usuario_workflow u ON u.idU_suario=e.Id_Usuario
    JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
    JOIN listado_actividades_workflow a ON a.Id_Actividad=g.ID_ACTIVIDAD
    WHERE e.id_Estado=${fixture.stateId}`);
  assert.equal(identity.length,1);
  const [owner,group,activity,route]=identity[0].map(Number);
  assert.equal(route,fixture.routeId,'Route fixture must use existing dynamic table for its actual route');
  const expected=queryRows(connection,`SELECT c.id_actividades_disponibles_envio,c.Id_Actividad_Siguiente,a.NOMBRE_ACTIVIDAD,
    c.Estado_evia_correo,c.Estado_soicita_autorizacion,c.Estado_soicita_autorizacion_firma_digital,
    c.Estado_copia_estructura,c.Estado_asigna_expediente,c.estado_firma_digital,c.estado_valida_balanceo
    FROM actividades_disponibles_envio c JOIN listado_actividades_workflow a ON a.Id_Actividad=c.Id_Actividad_Siguiente
    WHERE c.id_Ruta=${route} AND c.Listado_Actividades_Workflow_Id_Actividad=${activity} AND a.RUTAS_WORKFLOW_ID_RUTA=${route}`);
  assert.ok(expected.length>0,'The authorized Route requires real connectors');
  expected.sort((a,b)=>a[2].trim()<b[2].trim()?-1:a[2].trim()>b[2].trim()?1:Number(a[0])-Number(b[0]));
  const candidate=expected.find(row=>row.slice(4).every(flag=>Number(flag)===0));
  assert.ok(candidate,'Need an existing connector without unsatisfied document/signature prerequisites');
  const connectorId=Number(candidate[0]);
  const destinationGroups=queryRows(connection,`SELECT Id_Grupo FROM grupos_workflow WHERE Rutas_Workflow_id_Ruta=${route} AND id_Actividad=${Number(candidate[1])} AND Estado_Grupo=1`);
  assert.equal(destinationGroups.length,1,'Ordinary Route destination must resolve exactly one active group');
  const destinationGroup=Number(destinationGroups[0][0]);
  assert.ok(destinationGroup>0);
  const child=cloneRadicadoFixture(connection,{...fixture,activityId:activity,sourceFlowId:0},owner);
  const taskId=child.taskId;
  const headers={Authorization:`Bearer ${token}`,Accept:'application/json','Content-Type':'application/json'};
  const url=suffix=>joinUrl(config.baseUrl,`/api/workflow/tareas/${taskId}/${suffix}`);
  const get=()=>request(client,{method:'GET',url:url('transiciones'),headers});
  const payload={tokenVersion:child.stateId,idConector:connectorId};
  const key=`scrum421-route-${taskId}`;
  const post=(data=payload,postKey=key)=>request(client,{method:'POST',url:url('terminaciones'),headers:{...headers,'Idempotency-Key':postKey},data});
  const baseline=()=>queryRows(connection,`SELECT 'state',CONVERT(CONCAT_WS('|',id_Estado,Id_Actividad,Id_Usuario,ID_FLUJO_TRABAJO,ESTADO_TAREA,COALESCE(DATE_FORMAT(FECHA_FIN,'%Y-%m-%d %H:%i:%s'),'')) USING utf8) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
    UNION ALL SELECT 'audit',CONVERT(COUNT(*) USING utf8) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${taskId}
    UNION ALL SELECT 'idempotency',CONVERT(COUNT(*) USING utf8) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${taskId}
    UNION ALL SELECT 'outbox',CONVERT(COUNT(*) USING utf8) FROM workflow_event_outbox WHERE task_id=${taskId}`);
  async function check(id,expectedResult,action) {
    const row={id,name:id,status:'running',executedAtUtc:new Date().toISOString(),expected:expectedResult,
      executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',fixture:{taskId,stateId:child.stateId,group,activity,route}};
    evidence.scenarios.push(row);
    try {row.persistenceBefore=baseline();await action(row);row.persistenceAfter=baseline();
      if(expectedResult.noWrites) assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
      row.assertions=[{name:'Real HTTP response and persisted outcome match scenario',passed:true}];row.status='passed';
    } catch(error) {row.status='failed';row.error=error.message;throw error;}
    finally {save(evidence);console.log(JSON.stringify({case:id,status:row.status,observed:row.observed}));}
  }
  try {
    executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=0,ID_ACTIVIDAD_FLUJO_TRABAJO=0,
      ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0 WHERE id_Estado=${child.stateId} AND Inicio_Tareas_Workflow_id_Tarea=${taskId};
      UPDATE ${child.dataTable} SET FLUJO_TRABAJO_WF=0 WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId};`);
    await check('source/route-zero-matches',{http:200,source:'Ruta',ids:expected.map(r=>Number(r[0])),noWrites:true},async row=>{
      const response=await get();const data=first(response.data,['data']);
      const connectors=first(data,['transiciones']) || [];
      row.observed={http:response.statusCode,source:connectors.map(c=>first(c,['connectorSource'])),ids:connectors.map(c=>Number(first(c,['idConector']))),tokenVersion:first(data,['tokenVersion'])};
      row.httpEvidence=response.data;
      assert.equal(response.statusCode,200);assert.equal(row.observed.tokenVersion,child.stateId);
      assert.deepEqual(row.observed.ids,expected.map(r=>Number(r[0])));
      assert.ok(row.observed.source.every(source=>source==='Ruta'));
      const selected=connectors.find(c=>Number(first(c,['idConector']))===connectorId);
      const requirementCodes=(first(selected,['requisitos']) || []).map(r=>first(r,['codigo']));
      assert.equal(requirementCodes.includes('EMAIL_NOTIFICATION_CONFIGURED'),Number(candidate[3])===1);
    });
    if(process.env.SCRUM421_ROUTE_FILTERS==='1') {
      const {runRouteFilters}=require('./scrum421RouteFilters');
      await runRouteFilters({connection,fixture,taskId,route,activity,connectorId,candidate,expected,get,post,payload,check,evidence,save});
      return;
    }
    if(!regression) {
    await check('identity/anonymous',{getHttp:401,postHttp:401,noWrites:true},async row=>{
      const preview=await request(client,{method:'GET',url:url('transiciones'),headers:{Accept:'application/json'}});
      const completion=await request(client,{method:'POST',url:url('terminaciones'),headers:{'Content-Type':'application/json','Idempotency-Key':`${key}-anonymous`},data:payload});
      row.observed={getHttp:preview.statusCode,postHttp:completion.statusCode};
      assert.equal(preview.statusCode,401);assert.equal(completion.statusCode,401);
    });
    await check('identity/invalid-task-id',{getHttp:400,postHttp:400,noWrites:true},async row=>{
      const preview=await request(client,{method:'GET',url:joinUrl(config.baseUrl,'/api/workflow/tareas/0/transiciones'),headers});
      const completion=await request(client,{method:'POST',url:joinUrl(config.baseUrl,'/api/workflow/tareas/0/terminaciones'),headers:{...headers,'Idempotency-Key':`${key}-zero`},data:payload});
      row.observed={getHttp:preview.statusCode,postHttp:completion.statusCode,
        getCodes:(first(preview.data,['errors'])||[]).map(e=>first(e,['code'])),postCodes:(first(completion.data,['errors'])||[]).map(e=>first(e,['code']))};
      assert.equal(preview.statusCode,400);assert.equal(completion.statusCode,400);
      assert.ok(row.observed.getCodes.includes('WORKFLOW_TASK_ID_INVALID'));assert.ok(row.observed.postCodes.includes('WORKFLOW_REQUEST_INVALID'));
    });
    await check('contract/invalid-post-400',{http:400,code:'WORKFLOW_REQUEST_INVALID',noWrites:true},async row=>{
      const response=await post({...payload,tokenVersion:0},`${key}-invalid`);
      row.observed={http:response.statusCode,codes:(first(response.data,['errors'])||[]).map(e=>first(e,['code']))};
      row.httpEvidence=response.data;assert.equal(response.statusCode,400);assert.ok(row.observed.codes.includes('WORKFLOW_REQUEST_INVALID'));
    });
    }
    let completedData;
    await check(regression?'regression/ordinary-destination':'parity/route-get-post-destination-rules',{http:200,destinationActivity:Number(candidate[1]),flowId:0,destinationGroup,individualOwner:null},async row=>{
      const response=await post();row.httpEvidence=response.data;row.observed={http:response.statusCode};
      assert.equal(response.statusCode,200);completedData=first(response.data,['data']);
      const stateId=Number(first(completedData,['idEstadoCreado']));assert.ok(stateId>0);
      const successor=queryRows(connection,`SELECT e.Id_Actividad,e.ID_FLUJO_TRABAJO,COALESCE(e.Id_Usuario,0),e.Id_Usuario IS NULL,g.Id_Grupo
        FROM estados_tarea_workflow e JOIN grupos_workflow g ON g.id_Actividad=e.Id_Actividad
        AND g.Rutas_Workflow_id_Ruta=e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta AND g.Estado_Grupo=1
        WHERE e.id_Estado=${stateId} AND e.Inicio_Tareas_Workflow_id_Tarea=${taskId}`);
      assert.equal(successor.length,1);row.observed.successor={stateId,activity:Number(successor[0][0]),flowId:Number(successor[0][1]),owner:Number(successor[0][2]),ownerIsNull:Number(successor[0][3])===1,group:Number(successor[0][4])};
      assert.equal(row.observed.successor.activity,Number(candidate[1]));assert.equal(row.observed.successor.flowId,0);
      assert.equal(row.observed.successor.owner,0);assert.equal(row.observed.successor.ownerIsNull,true);
      assert.equal(row.observed.successor.group,destinationGroup);
    });
    await check('regression/idempotent-replay',{http:200,noWrites:true,sameResult:true},async row=>{
      const response=await post();row.httpEvidence=response.data;row.observed={http:response.statusCode,data:first(response.data,['data'])};
      assert.equal(response.statusCode,200);assert.deepEqual(row.observed.data,completedData);
    });
    if(regression) {
      await check('regression/audit-once',{http:200,noWrites:true,auditCount:1},async row=>{
        assert.equal(Number(row.persistenceBefore.find(r=>r[0]==='audit')[1]),1);
        const response=await post();
        row.observed={http:response.statusCode,data:first(response.data,['data']),auditCount:Number(queryRows(connection,`SELECT COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${taskId}`)[0][0])};
        assert.equal(response.statusCode,200);assert.deepEqual(row.observed.data,completedData);
        assert.equal(row.observed.auditCount,1);
      });
      await check('regression/idempotency-payload-conflict',{http:409,code:'WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD',noWrites:true},async row=>{
        const changed={...payload,tokenVersion:child.stateId+1};
        const response=await post(changed);
        row.request={original:payload,changed,idempotencyKey:key};
        row.httpEvidence=response.data;
        row.observed={http:response.statusCode,codes:(first(response.data,['errors'])||[]).map(e=>first(e,['code']))};
        assert.equal(response.statusCode,409);
        assert.ok(row.observed.codes.includes('WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD'));
      });
      const concurrent=cloneRadicadoFixture(connection,{...fixture,activityId:activity,sourceFlowId:0},owner);
      const row={id:'regression/concurrent-confirmations',name:'regression/concurrent-confirmations',status:'running',executedAtUtc:new Date().toISOString(),
        executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
        fixture:{taskId:concurrent.taskId,stateId:concurrent.stateId},
        expected:{successCount:1,rejectionCount:1,stateCount:2,auditCount:1,idempotencyCount:1}};
      evidence.scenarios.push(row);save(evidence);
      const counts=()=>queryRows(connection,`SELECT 'states',COUNT(*) FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${concurrent.taskId}
        UNION ALL SELECT 'audit',COUNT(*) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${concurrent.taskId}
        UNION ALL SELECT 'idempotency',COUNT(*) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${concurrent.taskId}`);
      try {
        executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=0,ID_ACTIVIDAD_FLUJO_TRABAJO=0,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0 WHERE id_Estado=${concurrent.stateId};
          UPDATE ${concurrent.dataTable} SET FLUJO_TRABAJO_WF=0 WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${concurrent.taskId}`);
        row.persistenceBefore=counts();
        assert.deepEqual(row.persistenceBefore.map(r=>Number(r[1])),[1,0,0]);
        const responses=await Promise.all([0,1].map(index=>request(client,{method:'POST',
          url:joinUrl(config.baseUrl,`/api/workflow/tareas/${concurrent.taskId}/terminaciones`),
          headers:{...headers,'Idempotency-Key':`scrum421-concurrent-${concurrent.taskId}-${index}`},
          data:{tokenVersion:concurrent.stateId,idConector:connectorId}})));
        row.observed={responses:responses.map(response=>({http:response.statusCode,body:response.data}))};
        assert.equal(responses.filter(r=>r.statusCode===200).length,1);
        const rejected=responses.find(r=>r.statusCode!==200);
        const expectedCodes={404:'WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE',409:'WORKFLOW_TASK_CONCURRENCY_CONFLICT'};
        assert.ok(expectedCodes[rejected.statusCode]);
        assert.ok((first(rejected.data,['errors'])||[]).some(e=>first(e,['code'])===expectedCodes[rejected.statusCode]));
        row.persistenceAfter=counts();assert.deepEqual(row.persistenceAfter.map(r=>Number(r[1])),[2,1,1]);
        const winner=responses.find(r=>r.statusCode===200);
        const created=Number(first(first(winner.data,['data']),['idEstadoCreado']));
        const destination=queryRows(connection,`SELECT Id_Actividad,Id_Usuario IS NULL,ID_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE id_Estado=${created} AND Inicio_Tareas_Workflow_id_Tarea=${concurrent.taskId}`);
        assert.equal(destination.length,1);assert.deepEqual(destination[0].map(Number),[Number(candidate[1]),1,0]);
        row.observed.destinationState=destination[0].map(Number);
        row.assertions=[{name:'Two real concurrent HTTP confirmations with distinct keys allow exactly one transition',passed:true},
          {name:'Exactly two states, one audit and one idempotency row persisted with correct destination',passed:true}];
        row.status='passed';
      } catch(error) {row.status='failed';row.error=error.message;throw error;}
      finally {
        cleanupFixture(connection,concurrent);row.cleanup=residueChecks(connection,concurrent);
        if(!row.cleanup.every(r=>Number(r.at(-1))===0))row.status='cleanup-failed';
        save(evidence);console.log(JSON.stringify({case:row.id,status:row.status,observed:row.observed}));
        assert.ok(row.cleanup.every(r=>Number(r.at(-1))===0));
      }
    }
  } finally {
    cleanupFixture(connection,child);
    const checks=residueChecks(connection,child);
    evidence.routeFixture={taskId,stateId:child.stateId,status:checks.every(row=>Number(row.at(-1))===0)?'cleaned':'residue',checks};
    save(evidence);assert.equal(evidence.routeFixture.status,'cleaned');
  }
}
module.exports={runRouteParity};
