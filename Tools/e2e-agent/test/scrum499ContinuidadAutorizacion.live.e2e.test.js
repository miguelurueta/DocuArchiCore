'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const test = require('node:test');
const { prepareEnvironment, cleanupEnvironment, assertOwned, root, directory, readBatch, literal } = require('../src/scrum499ContinuidadFixtures.cjs');
const { startApi, detenerApisPropias, owned } = require('../run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { login } = require('../src/auth');
const { createHttpClient } = require('../src/httpClient');
const { first, decodeClaims, request } = require('../src/workflowLiveFixtures');
const fromCreation = process.env.SCRUM499_FROM_REAL_CREATION === '1';
const evidencePath = path.join(root, 'Docs/Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias', fromCreation ? '14-E2E-Desde-Alta-Real.json' : '04-E2E-Real.json');
const hash = value => crypto.createHash('sha256').update(value).digest('hex');

test('SCRUM-499 Production: entrega gestionada A -> B y Preparacion con sesiones propias', {
  skip: process.env.RUN_SCRUM499_LIVE_E2E === '1' ? false : 'Requiere RUN_SCRUM499_LIVE_E2E=1 y fixtures propios aislados',
  timeout: 600000
}, async () => {
  const evidence = { issueKey: 'SCRUM-499', executedAtUtc: new Date().toISOString(), environment: 'Production',
    transport: 'http-kestrel', database: 'mysql-real-isolated-synthetic', status: 'running', scenarios: [], http: [] };
  if(fs.existsSync(evidencePath)) {
    const history=path.join(path.dirname(evidencePath),'Historial'); fs.mkdirSync(history,{recursive:true});
    fs.copyFileSync(evidencePath,path.join(history,'e2e-'+Date.now()+'.json'));
  }
  let reconcile, environment;
  const save = () => { fs.mkdirSync(path.dirname(evidencePath), { recursive: true }); fs.writeFileSync(evidencePath, JSON.stringify(evidence, null, 2) + '\n'); };
  save();
  try {
    evidence.phase='environment_prepare'; save();
    environment = prepareEnvironment({ fromCreation }); assertOwned(environment);
    evidence.fixtureRun = environment.id;
    const overrides = { DbEngine: 'mysql', Jwt__Key: environment.jwtKey, Jwt__Issuer: 'scrum499-isolated', Jwt__Audience: 'scrum499-isolated',
      DataProtection__KeysPath: path.join(directory, 'keys'), RuntimePaths__Root: directory,
      RuntimePaths__Logs: path.join(directory, 'logs'), StoragePaths__Logs: path.join(directory, 'logs'),
      WorkflowTermination__ManagedDestinationPreviewToken__SharedKeyRingConfirmed: 'true',
      FeatureFlags__RADICACION_TERMINATION_POLICY: 'true',
      'Logging__LogLevel__MiApp.Services.Service.Workflow.Terminar': 'Information',
      'Logging__LogLevel__MiApp.Repository.Repositorio.Workflow.Terminar': 'Information',
      'Logging__LogLevel__DocuArchi.Api.Controllers.Workflow.Terminar': 'Information',
      'Logging__LogLevel__MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaService': 'Information' };
    for (const name of ['appsettings.json','appsettings.Development.json']) {
      const text = fs.readFileSync(path.resolve(root,'../DocuArchi.Api',name),'utf8');
      for (const match of text.matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))
        overrides['ConnectionStrings__'+match[1]] = /_WF/i.test(match[1]) ? environment.connections.WF : environment.connections.DA;
    }
    overrides.ConnectionStrings__MySqlConnection_DA=environment.connections.DA;
    overrides.ConnectionStrings__MySqlConnection_WF=environment.connections.WF;
    evidence.phase='api_startup'; save();
    fs.mkdirSync(owned,{recursive:true});
    const server = await startApi('scrum499', 'Production', overrides);
    for (const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']) {
      process.env[prefix+'_USER'] ||= environment.actors.A.login;
      process.env[prefix+'_PASSWORD'] ||= environment.actors.A.password;
    }
    const base = configForAuthProfile(loadConfig(path.join(__dirname,'../config.scrum402.local.json')), 'instrumentosManager');
    base.baseUrl=server.baseUrl; base.probe={...base.probe,timeoutMs:30000,disableKeepAlive:true};
    const client=createHttpClient(base), sessions={};
    evidence.phase='authentication'; save();
    for (const [name,actor] of Object.entries(environment.actors)) {
      const config={...base,auth:{...base.auth,transportRetryAttempts:1,body:{...base.auth.body,
        IdEmpresa:actor.companyId,IdModulo:actor.companyId===9001?9001:9003,User:actor.login,Password:actor.password}}};
      const auth=await login(config,client), claims=decodeClaims(auth.token);
      assert.equal(Number(first(claims,['usuarioid'])),actor.id);
      assert.equal(Number(first(claims,['IdUsuarioWorkflow'])),actor.workflowId);
      assert.equal(first(claims,['defaulalias']),'DA'); assert.equal(first(claims,['defaulaliaswf']),'WF');
      const permissions=first(claims,['perm']), values=Array.isArray(permissions)?permissions:[permissions];
      assert.equal(values.includes('ra.gestion.respuesta'),name!=='SIN_PERMISO');
      sessions[name]=auth.token;
      evidence.http.push({operation:'login_'+name,method:'POST',route:base.auth.loginUrl,httpStatus:auth.statusCode,actorId:actor.id,workflowUserId:actor.workflowId});
    }
    const call=async(name,actor,method,route,data,headers={})=>{
      const response=await request(client,{method,url:server.baseUrl+route,data,headers:{Authorization:'Bearer '+sessions[actor],Accept:'application/json','Content-Type':'application/json',...headers}});
      if(fromCreation) fs.writeFileSync(path.join(directory,'http-private-'+name+'.json'),JSON.stringify(response.data,null,2),{mode:0o600});
      const safeCode=value=>typeof value==='string'&&/^[A-Z][A-Z0-9_]{0,100}$/.test(value)?value:undefined;
      evidence.http.push({operation:name,actor,actorId:environment.actors[actor].id,method,route,httpStatus:response.statusCode,
        success:first(response.data,['success']),code:safeCode(first(response.data,['message'])),requestId:first(first(response.data,['meta']),['RequestId']),
        errorCodes:(first(response.data,['errors'])||[]).map(error=>safeCode(first(error,['Code']))).filter(Boolean),
        diagnostic:Object.fromEntries(Object.entries(first(first(response.data,['meta']),['Metadata'])||{}).filter(([key])=>['Stage','Operation','TechnicalCode'].includes(key)))});
      save(); return response;
    };
    const snapshot=()=>{
      const da=readBatch(environment.connections.DA,["SELECT ID_RESPUESTA_RADICADO,ID_REMIT_DEST_INT,id_usuario_gestion_propietario,ID_AREA,ID_TAREA_WF,ID_RUTA_WF,ESTADO_RESPUESTA,ESTADO_APROBACION FROM ra_respuesta_radicado ORDER BY ID_RESPUESTA_RADICADO",
        'SELECT id_estado_radicado,id_tarea_workflow,estado FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado']);
      const wf=readBatch(environment.connections.WF,['SELECT id_Estado,Inicio_Tareas_Workflow_id_Tarea,Id_Usuario,Id_Actividad,FECHA_FIN FROM estados_tarea_workflow ORDER BY id_Estado',
        'SELECT COUNT(*) AS Total FROM wf_log_workflow','SELECT COUNT(*) AS Total FROM workflow_terminaciones_idempotencia']);
      return {da,wf,digest:hash(JSON.stringify({da,wf}))};
    };
    reconcile=snapshot;
    let responseId=20001, taskId=20001, stateId=20001;
    if(fromCreation) {
      evidence.phase='real_registration'; save();
      const marker='SCRUM499-ALTA-'+environment.id;
      const [existing]=readBatch(environment.connections.DA,['SELECT COUNT(*) AS Total FROM scrum499_tramite WHERE Asunto='+literal(marker)]);
      assert.equal(Number(existing[0].Total),0,'Reconciliar el alta existente antes de repetir el POST');
      const payload={ASUNTO:marker,Remitente:{Nombre:'Peticionario sintetico SCRUM499',id_Dest_Ext:9001},
        Destinatario:{Destinatario:'Sintetico B',id_Remit_Dest_Int:environment.actors.B.id},
        Tipo_tramite:{tipo_doc_entrante:9001,Descripcion:'SCRUM499 tramite'},
        TipoRadicado:{IdTipoRadicado:1,TipoRadicacion:'EXTERNA'},
        TipoPlantillaRadicado:{IdTipoPlantillaRdicado:1,TipoPlantillaRadicado:'NUEVO'},
        RE_flujo_trabajo:{NombreFlujo:'',id_tipo_flujo_workflow:0},
        expedienteRelacionado:{idExpediente:0,Expediente:''},radicadoRelacionados:[],
        FECHALIMITERESPUESTA:'2099-01-01',numeroFolios:1,ANEXOS_COR:'SIN ANEXOS',Campos:[]};
      const registered=await call('register_A_for_B','A','POST','/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',payload);
      assert.equal(registered.statusCode,200); assert.equal(first(registered.data,['success']),true);
      const data=first(registered.data,['data']), returned=first(data,['ReturnRegistraRadicacion']);
      stateId=Number(first(returned,['IdEstadoRadicado']));
      const radicado=String(first(data,['ConsecutivoRadicado']));
      const [created]=readBatch(environment.connections.DA,['SELECT ID_RESPUESTA_RADICADO,ID_TAREA_WF,ID_REMIT_DEST_INT,id_usuario_gestion_propietario,ID_AREA FROM ra_respuesta_radicado WHERE RADICADO='+literal(radicado)]);
      assert.equal(created.length,1);responseId=Number(created[0].ID_RESPUESTA_RADICADO);taskId=Number(created[0].ID_TAREA_WF);
      for(const id of [responseId,taskId,stateId])assert.ok(Number.isSafeInteger(id)&&id>0);
      assert.equal(Number(created[0].ID_REMIT_DEST_INT),environment.actors.B.id);
      assert.equal(Number(created[0].id_usuario_gestion_propietario),environment.actors.B.id);
      assert.equal(Number(created[0].ID_AREA),environment.actors.B.areaId);
      const [audit]=readBatch(environment.connections.DA,['SELECT ID_USER FROM ra_log_respuesta_radicado WHERE ID_RESPUESTA_RADICADO='+responseId]);
      assert.equal(audit.length,1);assert.equal(Number(audit[0].ID_USER),environment.actors.A.id);
      evidence.creation={status:'passed',radicado,responseId,taskId,stateId,actor:environment.actors.A.id,responsible:environment.actors.B.id,owner:environment.actors.B.id,auditActor:environment.actors.A.id};
    }
    const before=snapshot(); evidence.before=before; evidence.phase='managed_delivery'; save();
    const policyResponse=await call('policy_A','A','GET','/api/radicacion/estados/'+stateId+'/politica-terminacion');
    assert.equal(policyResponse.statusCode,200); const policy=first(policyResponse.data,['data']);
    assert.equal(first(policy,['mode']),'WorkflowManagedDestination');
    const workflow=first(policy,['workflow']), preview=first(workflow,['managedDestinationPreview']);
    const command={tokenVersion:first(workflow,['tokenVersion']),policyVersion:first(policy,['policyVersion']),managedDestinationPreviewToken:first(preview,['previewToken'])};
    assert.ok(command.managedDestinationPreviewToken);
    const key='scrum499-'+environment.id;
    const completed=await call('complete_A_to_B','A','POST','/api/workflow/tareas/'+taskId+'/terminaciones',command,{'Idempotency-Key':key});
    assert.equal(completed.statusCode,200); assert.equal(first(first(completed.data,['data']),['radicacionActualizada']),true);
    const afterDelivery=snapshot(); evidence.afterDelivery=afterDelivery;
    const responseRow=afterDelivery.da[0].find(row=>Number(row.ID_RESPUESTA_RADICADO)===responseId);
    assert.equal(Number(responseRow.ID_REMIT_DEST_INT),environment.actors.B.id);
    assert.equal(Number(responseRow.id_usuario_gestion_propietario),environment.actors[fromCreation?'B':'A'].id);
    assert.equal(Number(responseRow.ID_AREA),environment.actors.B.areaId);
    const successor=afterDelivery.wf[0].filter(row=>Number(row.Inicio_Tareas_Workflow_id_Tarea)===taskId && !row.FECHA_FIN);
    assert.equal(successor.length,1); assert.equal(Number(successor[0].Id_Usuario),environment.actors.B.workflowId);
    assert.equal(Number(afterDelivery.da[1].find(row=>Number(row.id_estado_radicado)===stateId).estado),2);
    const route='/api/gestion-correspondencia/respuestas/'+responseId+'/preparacion?idTareaWf='+taskId;
    const prepared=await call('prepare_B','B','GET',route);
    assert.equal(prepared.statusCode,200); assert.equal(prepared.data?.data?.contexto?.idRespuestaRadicado,responseId);
    assert.equal(prepared.data.data.puedeConfirmar,false); assert.ok(prepared.data.data.bloqueos.length>0);
    assert.equal(prepared.headers['x-request-id'],prepared.data.meta.RequestId);
    evidence.scenarios.push({id:'E2E-01',status:'passed',owner:environment.actors[fromCreation?'B':'A'].id,responsible:environment.actors.B.id});
    for(const actor of ['A','C']) { const denied=await call('deny_'+actor,actor,'GET',route); assert.equal(denied.statusCode,403); assert.equal(denied.data.data,null); assert.equal(denied.data.message,'PREPARACION_FORBIDDEN'); }
    evidence.scenarios.push({id:'E2E-02',status:'passed'});
    const equal=await call('prepare_equal','B','GET','/api/gestion-correspondencia/respuestas/20002/preparacion?idTareaWf=20002');
    assert.equal(equal.statusCode,200); evidence.scenarios.push({id:'E2E-03',status:'passed'});
    const reload=await call('prepare_B_reload','B','GET',route); assert.equal(reload.statusCode,200);
    assert.equal(reload.data.data.referenciaPreparacion,prepared.data.data.referenciaPreparacion);
    const beforeReplay=snapshot(); assert.equal(beforeReplay.digest,afterDelivery.digest);
    const replay=await call('replay_A','A','POST','/api/workflow/tareas/'+taskId+'/terminaciones',command,{'Idempotency-Key':key});
    assert.equal(replay.statusCode,200); assert.deepEqual(first(replay.data,['data']),first(completed.data,['data']));
    evidence.after=snapshot(); assert.equal(evidence.after.digest,afterDelivery.digest);
    evidence.scenarios.push({id:'E2E-04',status:'passed'});
    for(const actor of ['SIN_PERMISO','OTRA_EMPRESA']) {const denied=await call('invalid_'+actor,actor,'GET',route); assert.equal(denied.statusCode,403); assert.equal(denied.data.data,null);}
    const conflict=await call('cross_task_B','B','GET','/api/gestion-correspondencia/respuestas/'+responseId+'/preparacion?idTareaWf=20002'); assert.equal(conflict.statusCode,409);
    evidence.scenarios.push({id:'E2E-05',status:'passed'});
    const log=fs.readFileSync(server.log,'utf8');
    for(const item of evidence.http.filter(item=>item.route.includes('/preparacion'))) assert.ok(log.includes(item.requestId),'Falta correlacion de preparacion');
    evidence.correlation={verified:true,requestIds:evidence.http.filter(item=>item.route.includes('/preparacion')).map(item=>item.requestId)};
    evidence.sources=['../MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs',
      '../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs',
      '../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs',
      '../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs',
      '../DocuArchi.Api/Infrastructure/DependencyInjection/GestionCorrespondenciaRespuestaServiceCollectionExtensions.cs',
      'Tools/e2e-agent/src/scrum499ContinuidadFixtures.cjs','Tools/e2e-agent/test/scrum499ContinuidadAutorizacion.live.e2e.test.js'].map(file=>({path:file,sha256:hash(fs.readFileSync(path.resolve(root,file)))}));
    evidence.binaries=['DocuArchi.Api','MiApp.Services','MiApp.Repository'].map(name=>({name,sha256:hash(fs.readFileSync(path.resolve(root,'../DocuArchi.Api/bin/Debug/net10.0',name+'.dll')))}));
    evidence.phase='complete'; evidence.status='passed';
  } catch(error) {
    evidence.status='failed'; evidence.failure={type:error.name,code:/^SCRUM[0-9]+_[A-Z_]+$/.test(error.message)?error.message:'E2E_PRECONDITION_OR_ASSERTION_FAILED',
      systemCode:/^[A-Z0-9_]+$/.test(String(error.code||''))?error.code:undefined,httpStatus:error.details?.response?.statusCode,
      actual:typeof error.actual==='number'?error.actual:undefined,expected:typeof error.expected==='number'?error.expected:undefined};
    if(reconcile) { try { evidence.reconciliation=reconcile(); } catch { evidence.reconciliation={status:'read_failed'}; } }
    assert.fail('SCRUM499_E2E_FAILED: consultar evidencia sanitizada y logs privados propios');
  } finally {
    await detenerApisPropias(); evidence.apiStopped=true;
    evidence.retention={resources:'owned_isolated_synthetic',cleanup:'pending_after_review',privateDirectory:'.tmp/scrum499-live',hostLogsDirectory:path.relative(root,owned).replaceAll('\\','/')};
    evidence.completedAtUtc=new Date().toISOString(); save();
    if(fromCreation&&evidence.status==='passed') {evidence.cleanup=cleanupEnvironment(environment);evidence.retention.cleanup='passed';save();}
  }
});
