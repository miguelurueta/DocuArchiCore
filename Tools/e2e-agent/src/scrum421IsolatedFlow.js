const assert = require('node:assert/strict');
const { queryRows, executeSql, cloneColumns, first, request, safeIdentifier,
  cloneRadicadoFixture, cleanupFixture, residueChecks } = require('./workflowLiveFixtures');
const { joinUrl } = require('./utils');

// All configuration writes target IDs inserted by this invocation. Source rows are read only.
async function runIsolatedFlow({ connection, fixture, client, config, token, connectorId, evidence, save }) {
  assert.equal(fixture.technicalClone, true);
  assert.notEqual(fixture.taskId, fixture.sourceTaskId);
  assert.ok(fixture.sourceFlowId > 0);
  const phase=process.env.SCRUM421_FLOW_PHASE || 'all';
  assert.ok(['all','normalization','ordering','revalidation','spoof','allowed','filing'].includes(phase),'Unknown isolated Flow phase');
  const flowTable = 'wf_flujos_trabajo';
  const activityTable = 'wf_registro_actividaes_flujos_trabajo';
  const connectorTable = 'wf_registro_conectores_actividades_envio_flujo_trabajo';
  const journal = [];
  const columns = new Map();
  const insertCopy = (table, pk, sourceId, overrides = {}) => {
    if (!columns.has(table)) columns.set(table, cloneColumns(connection, table));
    const names = columns.get(table);
    const inserted = executeSql(connection, `INSERT INTO ${table} (${names.map(n=>`\`${n}\``).join(',')})
      SELECT ${names.map(n=>overrides[n.toLowerCase()] ?? `src.\`${n}\``).join(',')}
      FROM ${table} src WHERE src.${pk}=${sourceId}`);
    assert.equal(inserted.affected, 1);
    assert.ok(inserted.lastInsertId > 0 && inserted.lastInsertId !== sourceId);
    journal.push({table,pk,id:inserted.lastInsertId});
    evidence.isolatedFlowFixture = {status:'running', rows:journal};
    save(evidence);
    return inserted.lastInsertId;
  };
  const taskId = fixture.taskId;
  const stateWhere = `id_Estado=${fixture.stateId} AND Inicio_Tareas_Workflow_id_Tarea=${taskId}`;
  const dataTable = safeIdentifier(fixture.dataTable);
  const original = queryRows(connection, `SELECT ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,Id_Actividad,
    ID_USUARIO_WORKFLOW_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE ${stateWhere}`)[0];
  assert.ok(original);
  const owner = Number(original[3]);
  assert.ok(owner > 0);
  const otherOwner=Number(queryRows(connection,`SELECT idU_suario FROM usuario_workflow WHERE idU_suario>0 AND idU_suario<>${owner} ORDER BY idU_suario LIMIT 1`)[0]?.[0]);
  assert.ok(otherOwner>0 && otherOwner!==owner);
  const target = queryRows(connection, `SELECT IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO,ID_ACTIVIDAD_DESTINO
    FROM ${connectorTable} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${connectorId}`)[0];
  assert.ok(target);
  const baseline = (snapshotTaskId=taskId) => queryRows(connection, `SELECT 'state',CONVERT(CONCAT_WS('|',id_Estado,Id_Actividad,Id_Usuario,
    ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,ESTADO_TAREA,
    COALESCE(DATE_FORMAT(FECHA_FIN,'%Y-%m-%d %H:%i:%s'),'')) USING utf8)
    FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${snapshotTaskId}
    UNION ALL SELECT 'audit',CONVERT(COUNT(*) USING utf8) FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${snapshotTaskId}
    UNION ALL SELECT 'idempotency',CONVERT(COUNT(*) USING utf8) FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${snapshotTaskId}
    UNION ALL SELECT 'outbox',CONVERT(COUNT(*) USING utf8) FROM workflow_event_outbox WHERE task_id=${snapshotTaskId}`);
  const headers = {Authorization:`Bearer ${token}`,Accept:'application/json'};
  const get = () => request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${taskId}/transiciones`),headers});
  const post = (id,extra={}) => request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${taskId}/terminaciones`),
    headers:{...headers,'Content-Type':'application/json','Idempotency-Key':`scrum421-isolated-${taskId}-${Date.now()}`},
    data:{...extra,tokenVersion:fixture.stateId,idConector:id}});
  const options = response => first(first(response.data,['data']),['transiciones']) || [];
  const ids = response => options(response).map(c=>Number(first(c,['idConector'])));
  const code = response => {
    const errors=first(response.data,['errors']);
    return Array.isArray(errors)?errors.map(e=>first(e,['code'])):[];
  };
  let flowId, sourceActivity, destinationActivity, currentConnector;
  try {
    flowId = insertCopy(flowTable,'ID_WF_FLUJOS_TRABAJO',fixture.sourceFlowId,
      {nombre_flujo_trabajo:`'E2E SCRUM421 ${taskId}'`,descripcion_flujo:`'Disposable SCRUM421 ${taskId}'`});
    sourceActivity = insertCopy(activityTable,'ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO',Number(original[1]),
      {wf_flujos_trabajo_id_wf_flujos_trabajo:String(flowId)});
    destinationActivity = insertCopy(activityTable,'ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO',Number(target[0]),
      {wf_flujos_trabajo_id_wf_flujos_trabajo:String(flowId)});
    const newConnector = (extra={}) => insertCopy(connectorTable,'ID_REGISTRO_ACTIVIDAD_ENVIO',connectorId,{
      wf_flujos_trabajo_id_wf_flujos_trabajo:String(flowId),ident_actividad_flujo_trab_fuente:String(sourceActivity),
      ident_actividad_flujo_trab_destino:String(destinationActivity),id_usuario_workflow_fuente:'0',...extra});
    currentConnector = newConnector();
    executeSql(connection,`UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=${flowId},ID_ACTIVIDAD_FLUJO_TRABAJO=${sourceActivity} WHERE ${stateWhere};
      UPDATE ${dataTable} SET FLUJO_TRABAJO_WF=${flowId} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId};`);
    const update = values => executeSql(connection,`UPDATE ${connectorTable} SET ${values} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector}`);
    async function check(id,{setup,restore,visible=[currentConnector],getHttp=200,postId,postCode,postHttp=409,variant,preflight=false,postExtra={}}={}) {
      const row={id,variant,name:variant?`${id}/${variant}`:id,status:'running',executedAtUtc:new Date().toISOString(),
        executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
        expected:{getHttp,connectorIds:visible,postHttp:postId===undefined?null:postHttp,postCode,persistenceUnchanged:true}};
      evidence.scenarios.push(row);
      try {
        if(preflight) {
          const beforePreview=baseline();
          const preview=await get();
          row.preflight={http:preview.statusCode,connectorIds:ids(preview),response:preview.data,
            persistenceBefore:beforePreview,persistenceAfter:baseline()};
          assert.equal(preview.statusCode,200);
          assert.ok(ids(preview).includes(currentConnector));
          assert.deepEqual(row.preflight.persistenceAfter,beforePreview);
        }
        if(setup) await setup();
        row.persistenceBefore=baseline();
        const preview=await get();
        row.observed={getHttp:preview.statusCode,connectorIds:ids(preview),getCodes:code(preview),getResponse:preview.data};
        assert.equal(preview.statusCode,getHttp);
        if(getHttp===200) {
          assert.deepEqual(ids(preview),visible);
          for(const item of options(preview)) assert.equal(first(item,['connectorSource']),'Flujo');
        } else {
          assert.ok(code(preview).includes('WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE'));
          assert.deepEqual(ids(preview),[],'Configuration rejection must not publish a partial connector list');
        }
        if(postId!==undefined) {
          row.request={tokenVersion:fixture.stateId,idConector:postId,...postExtra};
          const completion=await post(postId,postExtra);
          Object.assign(row.observed,{postHttp:completion.statusCode,postCodes:code(completion),postResponse:completion.data});
          assert.equal(completion.statusCode,postHttp);
          if(postCode) assert.ok(code(completion).includes(postCode));
          if(postHttp===400) {
            const validation=first(completion.data,['errors']);
            assert.ok(validation && !Array.isArray(validation));
            assert.match(JSON.stringify(validation),/idUsuarioWorkflow/i,'Unknown context field must be rejected by the HTTP contract');
          }
        }
        row.persistenceAfter=baseline();
        assert.deepEqual(row.persistenceAfter,row.persistenceBefore);
        row.assertions=[{name:'Real GET expected status and connector set',passed:true},{name:'State audit idempotency outbox unchanged',passed:true}];
        if(postId!==undefined) row.assertions.push({name:'Real POST expected rejection and functional code',passed:true});
        if(preflight) row.assertions.push({name:'Preview authorized selected connector before configuration change without writing',passed:true});
        row.status='passed';
      } catch(error) {row.status='failed';row.error=error.message;throw error;}
      finally {
        try {if(restore) await restore();}
        catch(error) {row.restoreStatus='failed';throw error;}
        finally {save(evidence);console.log(JSON.stringify({case:row.name,status:row.status,restoreStatus:row.restoreStatus,observed:row.observed && {getHttp:row.observed.getHttp,ids:row.observed.connectorIds,postHttp:row.observed.postHttp,codes:row.observed.postCodes}}));}
      }
    }
    await check('source/positive-flow-matches');
    if(['allowed','filing'].includes(phase)) {
      const {runAllowedChanges}=require('./scrum421AllowedChanges');
      await runAllowedChanges({connection,fixture,client,config,token,evidence,save,insertCopy,newConnector,
        flowId,sourceActivity,destinationActivity,currentConnector,target,owner,baseline,mode:phase});
      if(phase==='filing')return;
      await check('configuration-change/new-unsatisfied-requirement',{
        preflight:true,setup:()=>update('Estado_soicita_autorizacion=1'),restore:()=>update('Estado_soicita_autorizacion=0'),
        postId:currentConnector,postHttp:503,postCode:'WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE'});
      for(const flag of ['Estado_soicita_autorizacion','Estado_soicita_autorizacion_firma_digital','Estado_copia_estructura',
        'Estado_asigna_expediente','estado_firma_digital','Estado_copia_estructura_total']) {
        await check('regression/document-requirements',{variant:flag,
          setup:()=>update(`${flag}=1`),restore:()=>update(`${flag}=0`),postId:currentConnector,
          postHttp:503,postCode:'WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE'});
      }
      return;
    }
    if(['revalidation','spoof'].includes(phase)) {
      if(phase==='revalidation') {
      await check('parity/preview-no-writes');
      await check('configuration-change/source-becomes-inconsistent',{
        preflight:true,
        setup:()=>executeSql(connection,`UPDATE ${dataTable} SET FLUJO_TRABAJO_WF=0 WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`),
        restore:()=>executeSql(connection,`UPDATE ${dataTable} SET FLUJO_TRABAJO_WF=${flowId} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`),
        getHttp:409,visible:[],postId:currentConnector,postCode:'WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE'});
      }
      for(const id of (phase==='spoof'?['contract/spoofed-context-not-authoritative']:['parity/post-revalidates-current-context','contract/unavailable-connector-409','contract/spoofed-context-not-authoritative'])) {
        await check(id,{preflight:true,
          setup:()=>update(`ID_USUARIO_WORKFLOW_FUENTE=${otherOwner}`),
          restore:()=>update('ID_USUARIO_WORKFLOW_FUENTE=0'),
          visible:[],postId:currentConnector,
          postHttp:id==='contract/spoofed-context-not-authoritative'?400:409,
          postCode:id==='contract/spoofed-context-not-authoritative'?undefined:'WORKFLOW_CONNECTOR_NOT_AVAILABLE',
          postExtra:id==='contract/spoofed-context-not-authoritative'?{
            idUsuarioWorkflow:otherOwner,idUsuario:otherOwner,idGrupo:44,idRuta:fixture.routeId,
            idActividad:Number(original[2]),idFlujoTrabajo:flowId,connectorSource:'Ruta',alias:'WF'}:{}});
      }
      return;
    }
    if(phase==='ordering') {
      const originalName=queryRows(connection,`SELECT NOMBRE_ACTIVIDAD FROM listado_actividades_workflow WHERE Id_Actividad=${Number(target[1])} AND RUTAS_WORKFLOW_ID_RUTA=${fixture.routeId}`);
      assert.equal(originalName.length,1);
      const orderedCandidates=[{id:currentConnector,name:originalName[0][0]}];
      // Insertion order differs from ordinal order and from case-insensitive
      // collations. Only newly inserted destination metadata is changed.
      for(const name of [`a_lower_${taskId}`,`Z_upper_${taskId}`,`A_upper_${taskId}`]) {
        const activity=insertCopy('listado_actividades_workflow','Id_Actividad',Number(target[1]),{nombre_actividad:`'${name}'`});
        const flowActivity=insertCopy(activityTable,'ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO',Number(target[0]),
          {wf_flujos_trabajo_id_wf_flujos_trabajo:String(flowId),listado_actividades_workflow_id_actividad:String(activity)});
        const connector=newConnector({id_actividad_destino:String(activity),ident_actividad_flujo_trab_destino:String(flowActivity)});
        orderedCandidates.push({id:connector,name});
      }
      const expected=[...orderedCandidates].sort((a,b)=>a.name<b.name?-1:a.name>b.name?1:a.id-b.id);
      evidence.ordinalOrderingFixture={insertionOrder:orderedCandidates,expectedOrder:expected};
      await check('normalization/ordinal-name-id-order',{visible:expected.map(item=>item.id)});
      return;
    }
    const unavailable='WORKFLOW_CONNECTOR_NOT_AVAILABLE';
    const incomplete='WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE';
    if(phase==='all') {
    let duplicateState;
    await check('identity/multiple-selected-states',{
      setup:()=>{duplicateState=insertCopy('estados_tarea_workflow','id_Estado',fixture.stateId);},
      restore:()=>duplicateState && executeSql(connection,`DELETE FROM estados_tarea_workflow WHERE id_Estado=${duplicateState} AND Inicio_Tareas_Workflow_id_Tarea=${taskId}`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    const dynamicId=Number(queryRows(connection,`SELECT ID_DAT FROM ${dataTable} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`)[0]?.[0]);
    assert.ok(dynamicId>0);
    const dataColumns=cloneColumns(connection,dataTable);
    await check('source/missing-dynamic-row',{
      setup:()=>executeSql(connection,`DELETE FROM ${dataTable} WHERE ID_DAT=${dynamicId} AND INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`),
      restore:()=>executeSql(connection,`INSERT INTO ${dataTable} (ID_DAT,${dataColumns.map(n=>`\`${n}\``).join(',')})
        SELECT ${dynamicId},${dataColumns.map(n=>n.toLowerCase()==='inicio_tareas_workflow_id_tarea'?String(taskId):n.toLowerCase()==='flujo_trabajo_wf'?String(flowId):`src.\`${n}\``).join(',')}
        FROM ${dataTable} src WHERE src.INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.sourceTaskId}`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    let duplicateDynamic;
    await check('source/multiple-dynamic-rows',{
      setup:()=>{duplicateDynamic=insertCopy(dataTable,'ID_DAT',dynamicId);},
      restore:()=>duplicateDynamic && executeSql(connection,`DELETE FROM ${dataTable} WHERE ID_DAT=${duplicateDynamic} AND INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    await check('source/foreign-flow-activity',{
      setup:()=>executeSql(connection,`UPDATE estados_tarea_workflow SET ID_ACTIVIDAD_FLUJO_TRABAJO=${Number(original[1])} WHERE ${stateWhere}`),
      restore:()=>executeSql(connection,`UPDATE estados_tarea_workflow SET ID_ACTIVIDAD_FLUJO_TRABAJO=${sourceActivity} WHERE ${stateWhere}`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    await check('source/different-workflow-activity',{
      setup:()=>executeSql(connection,`UPDATE estados_tarea_workflow SET Id_Actividad=${Number(target[1])} WHERE ${stateWhere}`),
      restore:()=>executeSql(connection,`UPDATE estados_tarea_workflow SET Id_Actividad=${Number(original[2])} WHERE ${stateWhere}`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    await check('flow-filter/foreign-user',{setup:()=>update(`ID_USUARIO_WORKFLOW_FUENTE=${otherOwner}`),restore:()=>update('ID_USUARIO_WORKFLOW_FUENTE=0'),visible:[],postId:currentConnector,postCode:unavailable});
    await check('flow-filter/wrong-flow',{setup:()=>update(`wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=${fixture.sourceFlowId}`),restore:()=>update(`wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=${flowId}`),visible:[],postId:currentConnector,postCode:unavailable});
    await check('flow-filter/wrong-source-flow-activity',{setup:()=>update(`IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=${destinationActivity}`),restore:()=>update(`IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=${sourceActivity}`),visible:[],postId:currentConnector,postCode:unavailable});
    await check('flow-filter/missing-destination',{setup:()=>update('IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO=0'),restore:()=>update(`IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO=${destinationActivity}`),visible:[],postId:currentConnector,postCode:unavailable});
    await check('flow-filter/foreign-flow-destination',{setup:()=>update(`IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO=${Number(target[0])}`),restore:()=>update(`IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO=${destinationActivity}`),visible:[],postId:currentConnector,postCode:unavailable});
    await check('flow-filter/mismatched-workflow-destination',{setup:()=>update(`ID_ACTIVIDAD_DESTINO=${Number(original[2])}`),restore:()=>update(`ID_ACTIVIDAD_DESTINO=${Number(target[1])}`),visible:[],postId:currentConnector,postCode:unavailable});
    }
    // The observed activity PK is composite (activity, route, general activity).
    // Two disposable rows with the same new activity ID can therefore exercise
    // actual JOIN duplicates without duplicating a connector PK or changing DDL.
    const workflowActivityTable='listado_actividades_workflow';
    const otherRoute=insertCopy('rutas_workflow','id_Ruta',fixture.routeId,
      {nombre_ruta:`'SCRUM421_DUP_${taskId}'`,descripcion_ruta:"'Disposable duplicate JOIN E2E'"});
    const copiedActivity=insertCopy(workflowActivityTable,'Id_Actividad',Number(target[1]),{nombre_actividad:"'E2E SCRUM421 destination'"});
    const activityColumns=columns.get(workflowActivityTable);
    executeSql(connection,`INSERT INTO ${workflowActivityTable} (Id_Actividad,${activityColumns.map(n=>`\`${n}\``).join(',')})
      SELECT ${copiedActivity},${activityColumns.map(n=>n.toLowerCase()==='rutas_workflow_id_ruta'?String(otherRoute):`src.\`${n}\``).join(',')}
      FROM ${workflowActivityTable} src WHERE src.Id_Actividad=${copiedActivity} AND src.Rutas_Workflow_id_Ruta=${fixture.routeId};
      UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${copiedActivity} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${destinationActivity};
      UPDATE ${connectorTable} SET ID_ACTIVIDAD_DESTINO=${copiedActivity} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector};`);
    await check('normalization/equivalent-duplicates');
    await check('normalization/conflicting-duplicates',{
      setup:()=>executeSql(connection,`UPDATE ${workflowActivityTable} SET NOMBRE_ACTIVIDAD='E2E conflicting destination' WHERE Id_Actividad=${copiedActivity} AND Rutas_Workflow_id_Ruta=${otherRoute}`),
      restore:()=>executeSql(connection,`UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${Number(target[1])} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${destinationActivity};
        UPDATE ${connectorTable} SET ID_ACTIVIDAD_DESTINO=${Number(target[1])} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector};
        DELETE FROM ${workflowActivityTable} WHERE Id_Actividad=${copiedActivity} AND Rutas_Workflow_id_Ruta=${otherRoute};
        UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${copiedActivity} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${destinationActivity};
        UPDATE ${connectorTable} SET ID_ACTIVIDAD_DESTINO=${copiedActivity} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector};`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    await check('normalization/empty-destination-name',{
      setup:()=>executeSql(connection,`UPDATE ${workflowActivityTable} SET NOMBRE_ACTIVIDAD='' WHERE Id_Actividad=${copiedActivity} AND Rutas_Workflow_id_Ruta=${fixture.routeId}`),
      restore:()=>executeSql(connection,`UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${Number(target[1])} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${destinationActivity};
        UPDATE ${connectorTable} SET ID_ACTIVIDAD_DESTINO=${Number(target[1])} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector};`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    const flags=['Estado_evia_correo','Estado_soicita_autorizacion','Estado_soicita_autorizacion_firma_digital','Estado_copia_estructura','Estado_asigna_expediente','estado_firma_digital','estado_valida_balanceo','Estado_copia_estructura_total'];
    const values=queryRows(connection,`SELECT ${flags.join(',')} FROM ${connectorTable} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector}`)[0];
    for(let index=0;index<flags.length;index++) await check('normalization/nonbinary-flags',{
      variant:flags[index],setup:()=>update(`${flags[index]}=2`),restore:()=>update(`${flags[index]}=${Number(values[index])}`),
      getHttp:409,visible:[],postId:currentConnector,postCode:incomplete});
    const second=newConnector();
    const third=newConnector();
    await check('normalization/distinct-ids-same-destination',{visible:[currentConnector,second,third]});
    await check('normalization/more-than-two-connectors',{visible:[currentConnector,second,third]});
    executeSql(connection,`DELETE FROM ${connectorTable} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO IN (${second},${third})`);
    // Make Route a real competing alternative before proving that an empty Flow
    // does not fall back: the authenticated group has an existing Route connector.
    const routeAlternative=queryRows(connection,`SELECT g.ID_ACTIVIDAD,c.id_actividades_disponibles_envio
      FROM usuario_workflow u JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
      JOIN actividades_disponibles_envio c ON c.Listado_Actividades_Workflow_Id_Actividad=g.ID_ACTIVIDAD
      JOIN listado_actividades_workflow a ON a.Id_Actividad=c.Id_Actividad_Siguiente AND a.RUTAS_WORKFLOW_ID_RUTA=c.id_Ruta
      WHERE u.idU_suario=${owner} AND c.id_Ruta=${fixture.routeId} ORDER BY c.id_actividades_disponibles_envio LIMIT 1`)[0];
    assert.ok(routeAlternative,'Need an actual Route alternative to prove no fallback');
    const routeSource=Number(routeAlternative[0]);
    executeSql(connection,`UPDATE estados_tarea_workflow SET Id_Actividad=${routeSource} WHERE ${stateWhere};
      UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${routeSource} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${sourceActivity};
      UPDATE ${connectorTable} SET ID_ACTIVIDAD_FUENTE=${routeSource} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector};`);
    // Capture the actual old preview before administration removes its ID.
    const oldPreview=await get();
    assert.deepEqual(ids(oldPreview),[currentConnector]);
    evidence.configurationChangePreview=oldPreview.data;
    await check('configuration-change/deleted-connector',{setup:()=>executeSql(connection,`DELETE FROM ${connectorTable} WHERE ID_REGISTRO_ACTIVIDAD_ENVIO=${currentConnector}`),visible:[],postId:currentConnector,postCode:unavailable});
    evidence.competingRouteConnector={id:Number(routeAlternative[1]),activity:routeSource};
    await check('source/empty-flow-no-route-fallback',{visible:[],postId:Number(routeAlternative[1]),postCode:unavailable});
    const previous=currentConnector;
    currentConnector=newConnector({id_actividad_fuente:String(routeSource)});
    assert.notEqual(currentConnector,previous);
    await check('configuration-change/recreated-id-same-destination',{visible:[currentConnector],postId:previous,postCode:unavailable});
    for(const [caseId,sourceUser] of [['flow-filter/global-zero-user','0'],['flow-filter/global-null-user','NULL'],['flow-filter/effective-user',String(owner)]]) {
      update(`ID_USUARIO_WORKFLOW_FUENTE=${sourceUser}`);
      const child=cloneRadicadoFixture(connection,{...fixture,activityId:routeSource,sourceFlowId:flowId},owner);
      const row={id:caseId,name:caseId,status:'running',executedAtUtc:new Date().toISOString(),
        executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
        expected:{getHttp:200,postHttp:200,connectorId:currentConnector,sourceUser,destinationActivity:Number(target[1]),destinationFlowActivity:destinationActivity},
        fixture:{taskId:child.taskId,stateId:child.stateId,flowId}};
      evidence.scenarios.push(row);
      try {
        row.persistenceBefore=baseline(child.taskId);
        const preview=await request(client,{method:'GET',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/transiciones`),headers});
        row.observed={getHttp:preview.statusCode,connectorIds:ids(preview)};
        assert.equal(preview.statusCode,200);assert.deepEqual(ids(preview),[currentConnector]);
        const completion=await request(client,{method:'POST',url:joinUrl(config.baseUrl,`/api/workflow/tareas/${child.taskId}/terminaciones`),
          headers:{...headers,'Content-Type':'application/json','Idempotency-Key':`scrum421-source-${child.taskId}`},
          data:{tokenVersion:child.stateId,idConector:currentConnector}});
        Object.assign(row.observed,{postHttp:completion.statusCode,response:completion.data});
        assert.equal(completion.statusCode,200);
        const successorId=Number(first(first(completion.data,['data']),['idEstadoCreado']));assert.ok(successorId>0);
        const successor=queryRows(connection,`SELECT Id_Actividad,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_FLUJO_TRABAJO,Id_Usuario,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO
          FROM estados_tarea_workflow WHERE id_Estado=${successorId} AND Inicio_Tareas_Workflow_id_Tarea=${child.taskId}`);
        assert.equal(successor.length,1);row.observed.successor=successor[0].map(Number);
        assert.deepEqual(row.observed.successor,[Number(target[1]),destinationActivity,flowId,evidence.target.destinationWorkflowUserId,evidence.target.destinationWorkflowUserId]);
        row.persistenceAfter=baseline(child.taskId);
        row.assertions=[{name:'Real GET and POST authorize the same NULL/zero/effective-user connector',passed:true},{name:'Successor persists expected flow activity and responsible user',passed:true}];
        row.status='passed';
      } catch(error) {row.status='failed';row.error=error.message;throw error;}
      finally {cleanupFixture(connection,child);row.cleanup=residueChecks(connection,child);
        if(!row.cleanup.every(r=>Number(r.at(-1))===0)) row.status='cleanup-failed';
        save(evidence);
        assert.ok(row.cleanup.every(r=>Number(r.at(-1))===0));
        console.log(JSON.stringify({case:caseId,status:row.status,observed:row.observed}));}
    }
  } finally {
    // Restore the disposable task before deleting its disposable configuration.
    executeSql(connection,`UPDATE estados_tarea_workflow SET Id_Actividad=${Number(original[2])},ID_FLUJO_TRABAJO=${Number(original[0])},ID_ACTIVIDAD_FLUJO_TRABAJO=${Number(original[1])} WHERE ${stateWhere};
      UPDATE ${dataTable} SET FLUJO_TRABAJO_WF=${fixture.sourceFlowId} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId};`);
    if(destinationActivity) executeSql(connection,`UPDATE ${activityTable} SET listado_actividades_workflow_Id_Actividad=${Number(target[1])} WHERE ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=${destinationActivity};
      UPDATE ${connectorTable} SET ID_ACTIVIDAD_DESTINO=${Number(target[1])} WHERE wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=${flowId};`);
    for(const entry of [...journal].reverse()) executeSql(connection,`DELETE FROM ${entry.table} WHERE ${entry.pk}=${entry.id}`);
    const residues=journal.length ? queryRows(connection,journal.map(entry=>`SELECT '${entry.table}:${entry.id}',COUNT(*) FROM ${entry.table} WHERE ${entry.pk}=${entry.id}`).join(' UNION ALL ')) : [];
    evidence.isolatedFlowFixture={status:residues.every(row=>Number(row[1])===0)?'cleaned':'residue',rows:journal,residues};
    save(evidence);
    assert.ok(residues.every(row=>Number(row[1])===0),'Disposable configuration residue');
  }
}
module.exports={runIsolatedFlow};
