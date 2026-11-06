'use strict';
// Una alta y dos envíos autorizados; no reintentos ni reparación de0128.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const {readBatch,configString,startApi,detenerApisPropias,owned}=require('./run-scrum485-real.cjs');
const {loadConfig,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const folder=path.join(root,'Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/Evidencias');
const intentPath=path.join(root,'.tmp/correccion487-virtual/e2e-intencion.json');
const reportPath=path.join(folder,'e2e-actividad-virtual-continuidad.json');
const retomar=process.argv.includes('--resume-rejected-owned');
const ci=(o,k)=>o?.[Object.keys(o||{}).find(x=>x.toLowerCase()===k.toLowerCase())];
const digest=x=>crypto.createHash('sha256').update(Buffer.isBuffer(x)?x:JSON.stringify(x)).digest('hex');
const exigir=(value,code)=>{if(!value)throw Error(code);};
const entero=x=>{const n=Number(x);exigir(Number.isSafeInteger(n)&&n>0,'INVALID_ID');return n;};
const evidence={issueKey:'SCRUM-487',decision:'D-07',requirement:'RQ-06',status:'pending',startedAtUtc:new Date().toISOString(),
 authorization:'Usuario autorizó tareas, implementación y E2E: fixture nuevo con alta y dos envíos; sin reparar0128.',
 environment:'Production',http:[],checks:[],limitations:['No browser navigation','Explicit selection preparation for a new owned state; no modern selection endpoint','External email disabled only for own process','0128/2797 preserved, not repaired']};
let intent;
function save(){fs.mkdirSync(folder,{recursive:true});fs.writeFileSync(reportPath,JSON.stringify(evidence,null,2)+'\n');if(intent)fs.writeFileSync(intentPath,JSON.stringify(intent,null,2)+'\n');}
function check(code,ok){evidence.checks.push({code,passed:!!ok});save();exigir(ok,code);}
const http=(operation,r)=>({operation,status:r.statusCode,success:ci(r.data,'success'),requestId:ci(r.data?.meta,'RequestId'),codes:(r.data?.errors||[]).map(e=>ci(e,'Code')).filter(c=>typeof c==='string'&&/^[A-Z0-9_]+$/.test(c))});
const view=r=>Object.fromEntries(['id_Estado','Inicio_Tareas_Workflow_id_Tarea','Id_Actividad','Id_Usuario','Fecha_Seleccion','Fecha_Fin','Estado_Tarea','ID_FLUJO_TRABAJO','ID_ACTIVIDAD_FLUJO_TRABAJO','ID_USUARIO_WORKFLOW_FLUJO_TRABAJO','ESTADO_ACTIVIDA_MODULO_RAD'].map(k=>[k,ci(r,k)]));
async function main(){
 exigir(process.argv.includes('--current-test-db'),'CURRENT_TEST_DB_REQUIRED');
 const manifest=JSON.parse(fs.readFileSync(path.join(root,'.tmp/correccion487-virtual/manifest.json'),'utf8'));
 for(const item of manifest)exigir(digest(fs.readFileSync(path.join(root,'..',item.path)))===item.after,'PRODUCT_SOURCES_CHANGED');
 exigir(digest(fs.readFileSync(path.join(api,'bin/Debug/net10.0/MiApp.Services.dll')))===digest(fs.readFileSync(path.join(root,'../MiApp.Services/bin/Debug/net10.0/MiApp.Services.dll'))),'RUNTIME_BINARY_MISMATCH');
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA'])
  for(const key of ['USER','PASSWORD'])process.env[prefix+'_'+key]=process.env[prefix+'_'+key]||process.env['E2E_'+key];
 process.env.SCRUM307_MYSQL_DATA_DLL=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
 const conns={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const text=fs.readFileSync(path.join(api,name),'utf8');for(const a of ['DA','WF'])conns[a]=configString(text,'MySqlConnection_'+a)||conns[a];const s=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(s)for(const k of ['Key','Issuer','Audience'])jwt[k]=configString(s[1],k)||jwt[k];}
 const intentoAnterior=retomar?JSON.parse(fs.readFileSync(intentPath,'utf8')):null;
 const [active,recipients,types]=readBatch(conns.DA,[
  'SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0',
  'SELECT id_Remit_Dest_Int,Nombre_Remitente,Relacion_Workflow FROM remit_dest_interno WHERE id_Remit_Dest_Int=141 AND Relacion_Workflow=137 AND Estado_Usuario=1',
  'SELECT id_Tipo_Doc_Entrante,ID_WF_FLUJOS_TRABAJO,util_tipo_modulo_envio FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=298'
 ]);
 const [connectors,groups]=readBatch(conns.WF,[
  'SELECT ID_REGISTRO_ACTIVIDAD_ENVIO,ID_ACTIVIDAD_FUENTE,ID_ACTIVIDAD_DESTINO,IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE,IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO,Estado_soicita_autorizacion,Estado_soicita_autorizacion_firma_digital,Estado_copia_estructura,Estado_asigna_expediente,estado_firma_digital,estado_valida_balanceo,Estado_copia_estructura_total FROM wf_registro_conectores_actividades_envio_flujo_trabajo WHERE ID_REGISTRO_ACTIVIDAD_ENVIO IN (258,272) ORDER BY ID_REGISTRO_ACTIVIDAD_ENVIO',
  'SELECT gw.id_Actividad FROM usuario_workflow uw JOIN grupos_workflow gw ON gw.Id_Grupo=uw.Grupos_Workflow_Id_Grupo WHERE uw.idU_suario=137 AND uw.ESTADO_USUARIO=1 AND gw.Rutas_Workflow_id_Ruta=9 AND gw.Estado_Grupo=1'
 ]);
 exigir((retomar?active.length===1&&Number(active[0].id_estado_radicado)===301:active.length===0)&&recipients.length===1&&groups.length===1&&Number(groups[0].id_Actividad)===91&&types.length===1&&Number(types[0].util_tipo_modulo_envio)===2,'PREFLIGHT_ACTOR_TYPE_OR_ACTIVE_CHANGED');
 exigir(connectors.length===2&&Number(connectors[0].IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO)===179&&Number(connectors[1].IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE)===179&&Number(connectors[1].IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO)===172,'FLOW_CONFIGURATION_CHANGED');
 const blocked=['Estado_soicita_autorizacion','Estado_soicita_autorizacion_firma_digital','Estado_copia_estructura','Estado_asigna_expediente','estado_firma_digital','estado_valida_balanceo','Estado_copia_estructura_total'];
 exigir(connectors.every(c=>blocked.every(k=>Number(c[k]||0)===0)),'UNPLANNED_REQUIREMENTS');
 evidence.preflight={actorGestion:141,actorWorkflow:137,recipientManagement:141,recipientWorkflow:137,effectiveActivity:91,configuredVirtualActivity:130,flow:22,node:179,connectors:[258,272]};
 if(!process.argv.includes('--execute-authorized')){evidence.status='preflight_passed_no_mutations';save();console.log(JSON.stringify({status:evidence.status,preflight:evidence.preflight}));return;}
 if(retomar){
  exigir(process.argv.includes('--execute-authorized')&&intentoAnterior.phase==='termination-started-258'&&!intentoAnterior.resumedAtUtc
   &&intentoAnterior.created?.taskId===1115&&intentoAnterior.created?.radicationStateId===301
   &&intentoAnterior.created?.radicado==='2600466700129'&&intentoAnterior.currentBody?.tokenVersion===2798
   &&intentoAnterior.currentBody?.idConector===258,'REJECTED_INTENT_NOT_RESUMABLE');
  const wf=readBatch(conns.WF,['SELECT id_Estado,Id_Actividad,Id_Usuario,Fecha_Seleccion,Fecha_Fin,Estado_Tarea,ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=1115','SELECT id_terminacion_idempotencia,estado FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=1115','SELECT id_log_workflow FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=1115']);
  const da=readBatch(conns.DA,['SELECT id_estado_radicado,estado,id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=301']);
  const reconciliado=JSON.parse(fs.readFileSync(path.join(root,'.tmp/correccion487-virtual/reconciliacion-primer-envio.json'),'utf8'));
  exigir(digest({wf,da})===digest(reconciliado)&&wf[0].length===1&&wf[1].length===0&&wf[2].length===0&&Number(da[0][0].estado)===0,'REJECTED_TARGET_CHANGED_DO_NOT_RETRY');
  const anterior=JSON.parse(fs.readFileSync(reportPath,'utf8'));
  exigir(anterior.status==='failed_reconcile_before_any_retry'&&anterior.http.at(-1)?.status===409,'PREVIOUS_RESULT_NOT_RECONCILABLE');
  fs.writeFileSync(path.join(folder,'e2e-actividad-virtual-intento1-409.json'),JSON.stringify(anterior,null,2)+'\n',{flag:'wx'});
  evidence.reconciliation={previousReport:'e2e-actividad-virtual-intento1-409.json',unchangedTargetSha256:digest({wf,da}),sameBody:true,sameIdempotencyKey:true,priorCompletedIntentCount:0};
 }else exigir(!fs.existsSync(intentPath),'DURABLE_INTENT_EXISTS_DO_NOT_REPEAT');
 fs.mkdirSync(owned,{recursive:true});
 const protectedQueries=['SELECT id_Estado,Id_Actividad,Id_Usuario,Fecha_Seleccion,Fecha_Fin,ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=1114 ORDER BY id_Estado','SELECT id_terminacion_idempotencia,estado,id_estado_cerrado,id_tarea_sucesora FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=1114'];
 evidence.protected0128Before=digest(readBatch(conns.WF,protectedQueries));
 const payload=structuredClone(JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum485-flujo/entrada-privada.json'),'utf8')).payload);
 payload.Destinatario={Destinatario:recipients[0].Nombre_Remitente,id_Remit_Dest_Int:141};payload.ASUNTO='SCRUM487 continuidad virtual '+crypto.randomUUID();payload.TipoPlantillaRadicado.IdTipoPlantillaRdicado=1;payload.expedienteRelacionado={Expediente:'',idExpediente:0};payload.radicadoRelacionados=[];
 if(retomar){
  evidence.inputSha256=JSON.parse(fs.readFileSync(path.join(folder,'e2e-actividad-virtual-intento1-409.json'),'utf8')).inputSha256;
  evidence.inputSource='Registro real del intento1; no se realiza otro POST de alta.';
 }else{
  fs.writeFileSync(path.join(owned,'entrada-privada.json'),JSON.stringify(payload));evidence.inputSha256=digest(payload);
 }
 const overrides={Logging__EventLog__LogLevel__Default:'None',FeatureFlags__RADICACION_TERMINATION_POLICY:'true',EmailDispatch__EnableDispatchService:'false'};
 for(const [k,v] of Object.entries(jwt))overrides['Jwt__'+k]=v;
 const server=await startApi('scrum487-virtual','Production',overrides);
 const cfg=configForAuthProfile(loadConfig(path.join(__dirname,'config.scrum402.local.json')),'instrumentosManager');cfg.baseUrl=server.baseUrl;cfg.probe={...cfg.probe,timeoutMs:60000,disableKeepAlive:true};
 const client=createHttpClient(cfg);let auth;try{auth=await login(cfg,client);}catch{throw Error('REAL_LOGIN_FAILED');}
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));exigir(Number(ci(claims,'usuarioid'))===141&&Number(ci(claims,'IdUsuarioWorkflow'))===137,'ACTOR_CHANGED');
 const headers={Authorization:'Bearer '+auth.token,'Content-Type':'application/json'};
 let task,daState;
 if(retomar){
  intent=intentoAnterior;intent.resumedAtUtc=new Date().toISOString();evidence.created=intent.created;
  task=1115;daState=301;save();
 }else{
 intent={phase:'registration-started',startedAtUtc:new Date().toISOString(),keys:[crypto.randomUUID(),crypto.randomUUID()]};fs.writeFileSync(intentPath,JSON.stringify(intent,null,2),{flag:'wx'});save();
 const registeredResponse=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',headers,data:payload});evidence.http.push(http('registration',registeredResponse));save();
 exigir(registeredResponse.statusCode===200&&registeredResponse.data?.success===true,'REGISTRATION_FAILED_RECONCILE');
 const registered=ci(registeredResponse.data.data,'ReturnRegistraRadicacion'),number=String(ci(registered,'ConsecutivoRadicado'));daState=entero(ci(registered,'IdEstadoRadicado'));
 const [links]=readBatch(conns.DA,['SELECT id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado='+daState]);exigir(links.length===1,'LINK_NOT_UNIQUE');task=entero(ci(links[0],'id_tarea_workflow'));
 intent.created={radicado:number,radicationStateId:daState,taskId:task};evidence.created=intent.created;intent.phase='registered';save();
 }
 const taskUrl=server.baseUrl+'/api/workflow/tareas/'+task;
 async function send(connector,index){
  const preview=await client.request({method:'GET',url:taskUrl+'/transiciones',headers});evidence.http.push(http('preview-'+connector,preview));save();exigir(preview.statusCode===200&&preview.data?.success===true,'PREVIEW_FAILED_'+connector);
  const data=preview.data.data,rows=ci(data,'Transiciones');exigir(Array.isArray(rows)&&rows.filter(t=>Number(ci(t,'IdConector'))===connector&&ci(t,'Permitida')===true).length===1,'CONNECTOR_NOT_AVAILABLE_'+connector);
  const tokenVersion=entero(ci(data,'TokenVersion'));if(retomar&&connector===258)exigir(tokenVersion===2798,'ORIGINAL_TOKEN_CHANGED_DO_NOT_RETRY');intent.phase='termination-started-'+connector;intent.currentBody={tokenVersion,idConector:connector};save();
  const response=await client.request({method:'POST',url:taskUrl+'/terminaciones',headers:{...headers,'Idempotency-Key':intent.keys[index]},data:intent.currentBody});evidence.http.push(http('termination-'+connector,response));save();exigir(response.statusCode===200&&response.data?.success===true,'TERMINATION_FAILED_RECONCILE_'+connector);
  return {tokenVersion,effectiveActivity:ci(ci(data,'RutaEfectiva'),'IdActividadActual'),connectorIds:rows.map(t=>ci(t,'IdConector'))};
 }
 const policy=await client.request({method:'GET',url:server.baseUrl+'/api/radicacion/estados/'+daState+'/politica-terminacion',headers});evidence.http.push(http('policy',policy));check('INITIAL_POLICY_SUCCESS',policy.statusCode===200&&policy.data?.success===true);
 evidence.initialSend=await send(258,0);
 const [received]=readBatch(conns.WF,['SELECT * FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea='+task+' AND Fecha_Fin IS NULL']);
 check('RECEIVED_EFFECTIVE_ACTIVITY',received.length===1&&Number(ci(received[0],'Id_Actividad'))===91&&Number(ci(received[0],'Id_Usuario'))===137&&Number(ci(received[0],'ID_ACTIVIDAD_FLUJO_TRABAJO'))===179&&ci(received[0],'Fecha_Seleccion')==null);
 const receivedState=entero(ci(received[0],'id_Estado'));intent.receivedStateId=receivedState;evidence.received=view(received[0]);save();
 const [inbox]=readBatch(conns.WF,['SELECT etw.id_Estado FROM estados_tarea_workflow etw INNER JOIN dat_adic_tarcontabilidadccv DAT ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea AND DAT.estado_modulo_radicado=0 WHERE etw.Inicio_Tareas_Workflow_id_Tarea='+task+' AND etw.Id_Actividad=91 AND etw.Id_Usuario=137 AND etw.Fecha_Fin IS NULL AND etw.Estado_Tarea=0 AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0']);
 evidence.inboxAtReception=inbox;check('LEGACY_INBOX_INCLUDES_RECEIVED_STATE',inbox.length===1&&Number(ci(inbox[0],'id_Estado'))===receivedState);
 intent.phase='select-owned-fixture';save();
 try{const output=cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'src/scrum487SeleccionarEstadoPropio.ps1'),'-IdEstado',String(receivedState),'-IdTarea',String(task),'-IntencionPath',intentPath],{env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:conns.WF},encoding:'utf8',windowsHide:true,stdio:['ignore','pipe','pipe'],timeout:30000});evidence.selectionPreparation=JSON.parse(output);}catch{throw Error('OWNED_SELECTION_FAILED_RECONCILE');}
 evidence.continuation=await send(272,1);
 const [states,idempotency]=readBatch(conns.WF,['SELECT * FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea='+task+' ORDER BY id_Estado','SELECT estado,id_estado_cerrado,id_tarea_sucesora,radicacion_actualizada FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea='+task+' ORDER BY id_terminacion_idempotencia']);
 const [daRows]=readBatch(conns.DA,['SELECT estado,id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado='+daState]);
 evidence.finalStates=states.map(view);evidence.idempotency=idempotency;evidence.finalRadication=daRows;
 check('EXACTLY_THREE_STATES_SAME_TASK',states.length===3&&states.every(s=>Number(ci(s,'Inicio_Tareas_Workflow_id_Tarea'))===task));
 const open=states.filter(s=>ci(s,'Fecha_Fin')==null);check('NEXT_FLOW_NODE_172',open.length===1&&Number(ci(open[0],'Id_Actividad'))===92&&Number(ci(open[0],'ID_ACTIVIDAD_FLUJO_TRABAJO'))===172);
 check('BOTH_COMPLETIONS_COMMITTED',idempotency.length===2&&idempotency.every(i=>String(ci(i,'estado'))==='COMPLETED'));
 check('RADICATION_SENT_ONCE',daRows.length===1&&Number(ci(daRows[0],'estado'))===2&&idempotency.filter(i=>ci(i,'radicacion_actualizada')===true||Number(ci(i,'radicacion_actualizada'))===1).length===1);
 check('HISTORICAL0128_UNCHANGED',digest(readBatch(conns.WF,protectedQueries))===evidence.protected0128Before);
 evidence.binaryProvenance=['DocuArchi.Api','MiApp.Services','MiApp.Repository'].map(name=>({name,sha256:digest(fs.readFileSync(path.join(api,'bin/Debug/net10.0',name+'.dll')))}));
 evidence.sourceEvidence=['../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs','../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs','../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs','../MiApp.Services/Service/Workflow/Terminar/ValidadorActividadVirtualOrigenWorkflow.cs','../DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs'].map(file=>({path:file,sha256:digest(fs.readFileSync(path.join(root,file)))}));
 intent.phase='completed';evidence.status='completed_and_verified';save();console.log(JSON.stringify({status:evidence.status,created:evidence.created,received:evidence.received,finalOpen:view(open[0]),http:evidence.http,checks:evidence.checks}));
}
main().catch(e=>{evidence.status=intent?'failed_reconcile_before_any_retry':'preflight_blocked';evidence.failureCode=/^[A-Z0-9_]+$/.test(e.message||'')?e.message:'CONTROLLED_FAILURE_DETAILS_PRIVATE';evidence.failureType=e.name;evidence.missingEnvironmentKeys=[...(e.message||'').matchAll(/E2E_[A-Z0-9_]+/g)].map(m=>m[0]);save();console.log(JSON.stringify({status:evidence.status,failureCode:evidence.failureCode,created:evidence.created}));process.exitCode=1;}).finally(async()=>{save();await detenerApisPropias();});
