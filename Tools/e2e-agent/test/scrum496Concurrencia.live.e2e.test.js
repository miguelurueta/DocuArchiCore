'use strict';
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process'),test=require('node:test');
const fx=require(path.join(process.cwd(),'Tools/e2e-agent/src/scrum496Fixtures.cjs'));
const {startApi,detenerApisPropias,owned}=require(path.join(process.cwd(),'Tools/e2e-agent/run-scrum485-real.cjs'));
const {createHttpClient}=require(path.join(process.cwd(),'Tools/e2e-agent/src/httpClient'));
const {login}=require(path.join(process.cwd(),'Tools/e2e-agent/src/auth'));
const {first,decodeClaims}=require(path.join(process.cwd(),'Tools/e2e-agent/src/workflowLiveFixtures'));
const folder=path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias');
const reportPath=path.join(folder,'e2e-concurrencia.json');
const hash=x=>crypto.createHash('sha256').update(JSON.stringify(x)).digest('hex');
const delay=ms=>new Promise(resolve=>setTimeout(resolve,ms));
test('SCRUM-496: barreras externas, rollback real y competencia por activo único',{
 skip:process.env.RUN_SCRUM496_CONCURRENCY_E2E==='1'?false:'Requiere opt-in y fixtures propios.',timeout:600000
},async()=>{
 const evidence={issueKey:'SCRUM-496',startedAtUtc:new Date().toISOString(),status:'running',http:[],checks:[],barriers:[],scope:'Production_real_login_real_mysql_external_lock_barriers'};
 const save=()=>fs.writeFileSync(reportPath,JSON.stringify(evidence,null,2)+'\n');
 if(fs.existsSync(reportPath)){fs.mkdirSync(path.join(folder,'Historial'),{recursive:true});fs.copyFileSync(reportPath,path.join(folder,'Historial','concurrencia-'+Date.now()+'.json'));}
 const phase=x=>{evidence.phase=x;save();},check=(code,value)=>{evidence.checks.push({code,passed:!!value});save();assert.ok(value,code);};
 const children=[],barriers=[];let e;
 async function waitFor(fn,code,timeout=22000){const until=Date.now()+timeout;while(Date.now()<until){const value=fn();if(value)return value;await delay(50);}assert.fail(code);}
 function barrier(mode){
  const directory=path.join(fx.directory,'barrier-'+mode+'-'+crypto.randomBytes(6).toString('hex'));fs.mkdirSync(directory,{recursive:true});
  const child=cp.spawn('dotnet',[path.join(fx.root,'Tools/e2e-agent/Scrum496.BarreraMySql/bin/Debug/net10.0/Scrum496.BarreraMySql.dll'),mode,directory],{
   env:{...process.env,SCRUM496_BARRIER_CONNECTION:e.connections.DA},windowsHide:true,stdio:'ignore'});
  const b={mode,directory,child,done:new Promise(resolve=>{child.once('error',()=>resolve(-1));child.once('exit',resolve);}),
   read:()=>{try{return JSON.parse(fs.readFileSync(path.join(directory,'estado.json'),'utf8'));}catch{return null;}}};
  b.release=async()=>{fs.writeFileSync(path.join(directory,'release'),'1');const exit=await b.done;return {exit,...b.read()};};
  children.push(child);barriers.push(b);return b;
 }
 try{
  e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);assert.equal(e.state,'seeded');evidence.fixtureRun=e.id;
  const mainBytes=fs.readFileSync(path.join(folder,'e2e-transversales.json')),main=JSON.parse(mainBytes);
  if(main.status!=='passed'){
   const continuation=JSON.parse(fs.readFileSync(path.join(folder,'e2e-transversales-contexto-resto.json'),'utf8'));
   assert.equal(continuation.status,'passed');assert.equal(continuation.reusedMainMatrix.requests,66);
   assert.equal(continuation.reusedMainMatrix.sha256,crypto.createHash('sha256').update(mainBytes).digest('hex'));
   evidence.transversalAcceptance='66 main cases plus corrected context and remaining cases; original failed suite retained';
  }
  const receipt=cp.spawnSync(process.execPath,[path.join(fx.root,'Tools/jira-open/local-delivery.cjs'),'verify',fx.root,'SCRUM-496','development'],{encoding:'utf8',windowsHide:true});
  check('LOCAL_DELIVERY_VERIFIED',receipt.status===0&&JSON.parse(receipt.stdout).state==='verified');evidence.localDelivery=JSON.parse(receipt.stdout);
  const overrides={DbEngine:'mysql',Jwt__Key:e.jwtKey,Jwt__Issuer:'scrum496-isolated',Jwt__Audience:'scrum496-isolated',Logging__EventLog__LogLevel__Default:'None',
   DataProtection__KeysPath:path.join(fx.directory,'concurrency-keys-'+e.id),RuntimePaths__Root:path.join(fx.directory,'concurrency-api-'+e.id),
   RuntimePaths__Logs:path.join(fx.directory,'concurrency-logs-'+e.id),StoragePaths__Logs:path.join(fx.directory,'concurrency-logs-'+e.id),
   EmailDispatch__EnableDispatchService:'false',DocumentProcessing__StorageIntegration__Enabled:'false'};
  for(const file of ['appsettings.json','appsettings.Development.json'])for(const match of fs.readFileSync(path.resolve(fx.root,'../DocuArchi.Api',file),'utf8').matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))overrides['ConnectionStrings__'+match[1]]=/_WF/i.test(match[1])?e.connections.WF:e.connections.DA;
  overrides.ConnectionStrings__MySqlConnection_DA=e.connections.DA;overrides.ConnectionStrings__MySqlConnection_WF=e.connections.WF;
  phase('start_owned_api');fs.mkdirSync(owned,{recursive:true});const server=await startApi('scrum496-concurrency','Production',overrides);
  const client=createHttpClient({probe:{timeoutMs:45000,disableKeepAlive:true}}),tokens={};
  for(const actor of ['A','C']){const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:'/api/accout/ValidaUserAplicacion',method:'POST',tokenPath:'data.token',transportRetryAttempts:1,
   body:{IdEmpresa:9001,IdModulo:9001,User:e.actors[actor].login,Password:e.actors[actor].password}}},client);check('REAL_LOGIN_'+actor,Number(first(decodeClaims(auth.token),['usuarioid']))===e.actors[actor].id);tokens[actor]=auth.token;}
  // Ajusta únicamente la pertenencia del actor sintético, necesaria para el alta real.
  fx.executeSql(e.connections.WF,'UPDATE usuario_workflow SET Grupos_Workflow_Id_Grupo=9001,Grupos_Workflow_Rutas_Workflow_id_Ruta=9001 WHERE idU_suario='+e.actors.C.workflowId);
  fx.executeSql(e.connections.DA,'UPDATE remit_dest_interno SET Areas_Dep_Radicacion_id_Areas_Dep=9001 WHERE id_Remit_Dest_Int='+e.actors.C.id);
  const snapshot=()=>{
   const da=fx.readBatch(e.connections.DA,['SELECT * FROM system_plantilla_consecutivo_radicado','SELECT id_Radicado,Consecutivo_Rad,Asunto FROM scrum496_tramite ORDER BY id_Radicado',
    'SELECT id_Radicado,Consecutivo_Rad FROM scrum496_saliente ORDER BY id_Radicado','SELECT * FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado',
    'SELECT * FROM ra_registro_general_radicacion ORDER BY 1','SELECT * FROM ra_respuesta_radicado ORDER BY 1']);
   const wf=fx.readBatch(e.connections.WF,['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow ORDER BY id_Tarea']);return {da,wf,digest:hash({da,wf})};
  };
  function payload(actor,tag){return {IdPlantilla:9999,ASUNTO:'SCRUM496-CONC-'+tag+'-'+e.id,Remitente:{Nombre:'Peticionario sintetico SCRUM496',id_Dest_Ext:9001},Destinatario:{Destinatario:'Sintetico '+actor,id_Remit_Dest_Int:e.actors[actor].id},
   Tipo_tramite:{tipo_doc_entrante:9001,Descripcion:'SCRUM496 tramite'},TipoRadicado:{IdTipoRadicado:1,TipoRadicacion:'EXTERNA'},TipoPlantillaRadicado:{IdTipoPlantillaRdicado:1,TipoPlantillaRadicado:'NUEVO'},
   RE_flujo_trabajo:{NombreFlujo:'',id_tipo_flujo_workflow:0},expedienteRelacionado:{idExpediente:0,Expediente:''},radicadoRelacionados:[],FECHALIMITERESPUESTA:'2026-11-17',numeroFolios:1,ANEXOS_COR:'SIN ANEXOS',Campos:[]};}
  let requestNumber=0;
  async function call(name,actor,route,body={}){
   const requestId='scrum496-'+e.id+'-c'+requestNumber++;
   const r=await client.request({method:'POST',url:server.baseUrl+route,data:body,headers:{Authorization:'Bearer '+tokens[actor],'Content-Type':'application/json','X-Correlation-ID':requestId}});
   evidence.http.push({name,method:'POST',route,httpStatus:r.statusCode,requestId,body:r.data});save();return r;
  }
  const register=(tag,actor='C')=>call(tag,actor,'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',payload(actor,tag));
  phase('configuration_changes_after_initial_selection');
  const initial=snapshot();check('C_HAS_NO_ACTIVE',!initial.da[3].some(s=>Number(s.id_usuario_radicado)===e.actors.C.id&&Number(s.estado)===0));
  let b=barrier('sequence');await waitFor(()=>b.read()?.state==='ready','SEQUENCE_BARRIER_READY');
  let pending=register('revalidate_changed');
  const sequenceObserved=await waitFor(()=>b.read()?.sequenceWaits>0&&b.read(),'HTTP_Q01_LOCK_WAIT');evidence.barriers.push({case:'revalidation',...sequenceObserved});save();
  fx.executeSql(e.connections.DA,'UPDATE system_plantilla_radicado SET Estado_Plantilla=0 WHERE id_Plantilla=9001');
  await b.release();let r=await pending;
  check('CONTRADICTION_REJECTS_BEFORE_WRITES',r.statusCode===400&&!r.data.success&&r.data.meta?.Metadata?.Operation==='revalidate-da-template');
  fx.executeSql(e.connections.DA,'UPDATE system_plantilla_radicado SET Estado_Plantilla=1 WHERE id_Plantilla=9001');
  const afterContradiction=snapshot();check('CONTRADICTION_ROLLS_BACK_ALL_DA_WF',afterContradiction.digest===initial.digest);
  phase('provider_failure_after_document_insert');
  fx.executeSql(e.connections.DA,'CREATE TABLE scrum496_error_sink(id INT NOT NULL PRIMARY KEY) ENGINE=InnoDB;INSERT INTO scrum496_error_sink VALUES(1);CREATE TRIGGER scrum496_fail_general BEFORE INSERT ON ra_registro_general_radicacion FOR EACH ROW INSERT INTO scrum496_error_sink VALUES(1)');
  try{r=await register('q05_failure');check('Q05_PROVIDER_FAILURE_HTTP400',r.statusCode===400&&!r.data.success);evidence.rollback={expectedProviderCode:'MYSQL_1062',observedTechnicalCode:r.data.meta?.Metadata?.TechnicalCode};}
  finally{fx.executeSql(e.connections.DA,'DROP TRIGGER IF EXISTS scrum496_fail_general;DROP TABLE IF EXISTS scrum496_error_sink');}
  const afterFailure=snapshot();check('Q05_ROLLBACK_NO_SEQUENCE_DOCUMENT_STATE_OR_WF_PARTIALS',afterFailure.digest===initial.digest);
  phase('template_lock_protects_until_commit');
  b=barrier('document-gap');await waitFor(()=>b.read()?.state==='ready','DOCUMENT_GAP_READY');pending=register('protected_commit');
  const insertObserved=await waitFor(()=>b.read()?.documentInsertWaits>0&&b.read(),'HTTP_Q03_INSERT_LOCK_WAIT');
  const admin=barrier('update-template');
  const updateObserved=await waitFor(()=>b.read()?.templateUpdateWaits>0&&b.read(),'ADMIN_UPDATE_LOCK_WAIT');
  evidence.barriers.push({case:'protected_commit',insertObserved,updateObserved});save();
  await b.release();r=await pending;const adminExit=await admin.done;
  check('VALID_TRANSACTION_COMMITS_BEFORE_ADMIN_CHANGE',r.statusCode===200&&r.data.success&&adminExit===0&&admin.read()?.state==='committed');
  fx.executeSql(e.connections.DA,'UPDATE system_plantilla_radicado SET Estado_Plantilla=1 WHERE id_Plantilla=9001');
  const committed=snapshot();evidence.protectedCommit={before:initial,after:committed};save();
  check('PROTECTED_COMMIT_EXACT_ONE_DOCUMENT_AND_INCREMENT',committed.da[1].length===initial.da[1].length+1&&Number(committed.da[0][0].Consecutivo_Rad)===Number(initial.da[0][0].Consecutivo_Rad)+1);
  phase('prepare_two_real_pending_for_same_owner');
  const core=JSON.parse(fs.readFileSync(path.join(folder,'e2e-recorrido-real.json'),'utf8'));const firstState=Number(core.created.stateId);
  r=await call('send_first','A',`/api/radicacion/pendientes/${firstState}/enviar-pendiente`);check('FIRST_REAL_PENDING',r.statusCode===200&&r.data.success);
  r=await register('second_pending','A');check('SECOND_REAL_REGISTRATION',r.statusCode===200&&r.data.success);
  const secondState=Number(r.data.data.ReturnRegistraRadicacion.IdEstadoRadicado);check('SECOND_DISTINCT_ID',secondState>0&&secondState!==firstState);
  r=await call('send_second','A',`/api/radicacion/pendientes/${secondState}/enviar-pendiente`);check('SECOND_REAL_PENDING',r.statusCode===200&&r.data.success);
  const beforeRace=snapshot();
  b=barrier('template');await waitFor(()=>b.read()?.state==='ready','TEMPLATE_BARRIER_READY');
  const take1=call('competing_take_first','A',`/api/radicacion/pendientes/${firstState}/tomar`),take2=call('competing_take_second','A',`/api/radicacion/pendientes/${secondState}/tomar`);
  const competitors=await waitFor(()=>b.read()?.templateReadWaits>=2&&b.read(),'TWO_HTTP_TAKE_LOCK_WAITS');evidence.barriers.push({case:'two_take',...competitors});save();
  await b.release();const outcomes=await Promise.all([take1,take2]);
  check('ONLY_ONE_COMPETING_TAKE_SUCCEEDS',outcomes.filter(x=>x.statusCode===200&&x.data.success).length===1&&outcomes.filter(x=>x.statusCode===400&&!x.data.success).length===1);
  const afterRace=snapshot();evidence.competingTake={ids:[firstState,secondState],before:beforeRace,after:afterRace};save();
  const active=afterRace.da[3].filter(s=>Number(s.id_usuario_radicado)===e.actors.A.id&&Number(s.estado)===0&&Number(s.system_plantilla_radicado_id_Plantilla)===9001);
  check('PERSISTED_EXACTLY_ONE_ACTIVE_FOR_OWNER',active.length===1&&[firstState,secondState].includes(Number(active[0].id_estado_radicado)));
  check('NO_DUPLICATED_DOCUMENTS_SEQUENCE_OR_WF_TASKS',hash(beforeRace.da.slice(0,3))===hash(afterRace.da.slice(0,3))&&hash(beforeRace.da.slice(4))===hash(afterRace.da.slice(4))&&hash(beforeRace.wf)===hash(afterRace.wf));
  check('OTHER_STATES_UNCHANGED',hash(beforeRace.da[3].filter(s=>![firstState,secondState].includes(Number(s.id_estado_radicado))))===hash(afterRace.da[3].filter(s=>![firstState,secondState].includes(Number(s.id_estado_radicado)))));
  evidence.status='passed';evidence.phase='complete';
 }catch(error){evidence.status='failed';evidence.failureCode='SCRUM496_CONCURRENCY_ASSERTION_OR_PRECONDITION';evidence.failureLine=error.stack?.split('\n').find(x=>x.includes('scrum496Concurrencia.live.e2e.test.js'))?.match(/test\.js:\d+:\d+/)?.[0];assert.fail('SCRUM496_CONCURRENCY_FAILED: revisar evidencia y reconciliar mutaciones antes de repetir.');}
 finally{
  for(const b of barriers){if(!b.child.killed&&b.child.exitCode===null){fs.writeFileSync(path.join(b.directory,'release'),'1');await b.done;}}
  if(e){fx.executeSql(e.connections.DA,'UPDATE system_plantilla_radicado SET Estado_Plantilla=1 WHERE id_Plantilla=9001;DROP TRIGGER IF EXISTS scrum496_fail_general;DROP TABLE IF EXISTS scrum496_error_sink');}
  await detenerApisPropias();evidence.apiStopped=true;evidence.completedAtUtc=new Date().toISOString();evidence.cleanupStatus='schemas_retained_until_evidence_consolidation';save();
 }
});
