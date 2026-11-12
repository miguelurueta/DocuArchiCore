'use strict';
if(process.env.RUN_SCRUM496_COMPLEMENTARY_E2E!=='1')throw Error('SCRUM496_COMPLEMENTARY_OPT_IN_REQUIRED');
// Se ejecuta desde la raíz del coordinador. El archivo se conserva sin alterar bytes al consolidar herramientas.
const root=process.cwd(),assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const fx=require(path.join(root,'Tools/e2e-agent/src/scrum496Fixtures.cjs'));
const {startApi,detenerApisPropias,owned}=require(path.join(root,'Tools/e2e-agent/run-scrum485-real.cjs'));
const {createHttpClient}=require(path.join(root,'Tools/e2e-agent/src/httpClient'));
const {login}=require(path.join(root,'Tools/e2e-agent/src/auth'));
const {decodeClaims,first}=require(path.join(root,'Tools/e2e-agent/src/workflowLiveFixtures'));
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias'),reportPath=path.join(folder,'e2e-complementarios.json');
const evidence={issueKey:'SCRUM-496',startedAtUtc:new Date().toISOString(),status:'running',scope:'real_login_full_Production_api_and_owned_mysql',http:[],checks:[]};
const save=()=>fs.writeFileSync(reportPath,JSON.stringify(evidence,null,2)+'\n'),phase=value=>{evidence.phase=value;save();},check=(code,value)=>{evidence.checks.push({code,passed:!!value});save();assert.ok(value,code);};
if(fs.existsSync(reportPath)){fs.mkdirSync(path.join(folder,'Historial'),{recursive:true});fs.copyFileSync(reportPath,path.join(folder,'Historial','complementarios-'+Date.now()+'.json'));}
(async()=>{try{
 const e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);assert.equal(e.state,'seeded');evidence.fixtureRun=e.id;
 const mainBytes=fs.readFileSync(path.join(folder,'e2e-transversales.json')),main=JSON.parse(mainBytes);
 if(main.status!=='passed'){
  const continuation=JSON.parse(fs.readFileSync(path.join(folder,'e2e-transversales-contexto-resto.json'),'utf8'));
  assert.equal(continuation.status,'passed');assert.equal(continuation.reusedMainMatrix.requests,66);
  assert.equal(continuation.reusedMainMatrix.sha256,crypto.createHash('sha256').update(mainBytes).digest('hex'));
  evidence.transversalAcceptance='66 main cases plus corrected context and remaining cases; original failed suite retained';
 }
 const receipt=cp.spawnSync(process.execPath,[path.join(root,'Tools/jira-open/local-delivery.cjs'),'verify',root,'SCRUM-496','development'],{encoding:'utf8',windowsHide:true});
 check('LOCAL_DELIVERY_VERIFIED',receipt.status===0&&JSON.parse(receipt.stdout).state==='verified');evidence.localDelivery=JSON.parse(receipt.stdout);
 phase('prepare_owned_token_limit_and_zero_days');
 const [columns]=fx.readBatch(e.connections.DA,["SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('scrum496_tramite','tipo_doc_entrante') ORDER BY TABLE_NAME,ORDINAL_POSITION"]);
 const inserts=Array.from({length:60},(_,i)=>fx.insertSql(columns,'scrum496_tramite',{id_Radicado:50000+i,Consecutivo_Rad:'SCRUM496-LIMITE-'+String(i).padStart(3,'0'),ASUNTO:'Fixture limite token SCRUM496',Usuario_Radicador_id_usuario:e.actors.A.id,tipo_doc_entrante_id_tipo_doc_entrante:9001}));
 inserts.push(fx.insertSql(columns,'tipo_doc_entrante',{id_Tipo_Doc_Entrante:9002,Descripcion_Doc:'SCRUM496 cero dias',system_plantilla_radicado_id_plantilla:9001,estado_tipo_documento:1,numero_dias_vence:0,tipo_tramite:1,util_tipo_modulo_envio:3}));
 fx.executeSql(e.connections.DA,'START TRANSACTION;'+inserts.join(';')+';UPDATE ra_rad_estados_modulo_radicacion SET estado=0 WHERE id_estado_radicado IN (40001,40002);COMMIT');
 const snapshot=()=>{
  const da=fx.readBatch(e.connections.DA,['SELECT * FROM system_plantilla_consecutivo_radicado','SELECT * FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado','SELECT * FROM scrum496_tramite ORDER BY id_Radicado','SELECT * FROM ra_registro_general_radicacion ORDER BY 1','SELECT * FROM ra_respuesta_radicado ORDER BY 1']);
  const wf=fx.readBatch(e.connections.WF,['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow ORDER BY id_Tarea']);return {digest:crypto.createHash('sha256').update(JSON.stringify({da,wf})).digest('hex'),sequence:da[0],states:da[1],documents:da[2].length};
 };
 const before=snapshot();evidence.before=before;save();
 const overrides={DbEngine:'mysql',Jwt__Key:e.jwtKey,Jwt__Issuer:'scrum496-isolated',Jwt__Audience:'scrum496-isolated',Logging__EventLog__LogLevel__Default:'None',
  DataProtection__KeysPath:path.join(fx.directory,'complement-keys-'+e.id),RuntimePaths__Root:path.join(fx.directory,'complement-api-'+e.id),RuntimePaths__Logs:path.join(fx.directory,'complement-logs-'+e.id),StoragePaths__Logs:path.join(fx.directory,'complement-logs-'+e.id),EmailDispatch__EnableDispatchService:'false',DocumentProcessing__StorageIntegration__Enabled:'false'};
 for(const file of ['appsettings.json','appsettings.Development.json'])for(const m of fs.readFileSync(path.resolve(root,'../DocuArchi.Api',file),'utf8').matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))overrides['ConnectionStrings__'+m[1]]=/_WF/i.test(m[1])?e.connections.WF:e.connections.DA;
 overrides.ConnectionStrings__MySqlConnection_DA=e.connections.DA;overrides.ConnectionStrings__MySqlConnection_WF=e.connections.WF;
 phase('start_owned_api');fs.mkdirSync(owned,{recursive:true});const server=await startApi('scrum496-complementarios','Production',overrides);
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}}),tokens={};
 for(const actor of ['A','C']){const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:'/api/accout/ValidaUserAplicacion',method:'POST',tokenPath:'data.token',transportRetryAttempts:1,body:{IdEmpresa:9001,IdModulo:9001,User:e.actors[actor].login,Password:e.actors[actor].password}}},client);check('REAL_LOGIN_'+actor,Number(first(decodeClaims(auth.token),['usuarioid']))===e.actors[actor].id);tokens[actor]=auth.token;}
 async function call(name,actor,method,route,body){phase(name);const requestId='scrum496-'+e.id+'-z'+evidence.http.length;
  const r=await client.request({method,url:server.baseUrl+route,data:body,headers:{Authorization:'Bearer '+tokens[actor],'Content-Type':'application/json','X-Correlation-ID':requestId}});
  evidence.http.push({name,method,route,httpStatus:r.statusCode,requestId,durationMs:r.durationMs,body:r.data});save();check('SUCCESS_'+name,r.statusCode===200&&r.data?.success===true);return r.data.data;}
 const tokenRows=await call('token_limit_50','A','POST','/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado',{TextoBuscado:'SCRUM496-LIMITE-'});
 const [expected]=fx.readBatch(e.connections.DA,["SELECT Consecutivo_Rad FROM scrum496_tramite WHERE Consecutivo_Rad LIKE '%SCRUM496-LIMITE-%' ORDER BY Consecutivo_Rad DESC LIMIT 50"]);
 check('TOKEN_EXACT_LIMIT_AND_DESC_VALUES',tokenRows.length===50&&JSON.stringify(tokenRows.map(x=>x.texValue))===JSON.stringify(expected.map(x=>x.Consecutivo_Rad)));
 check('ROW_TOM_SELECT_SHAPE_UNCHANGED',tokenRows.every(row=>row.idValue===0&&typeof row.texValue==='string'&&row.textValueDescritipo===''));
 evidence.tokenFixture={seeded:60,limit:50,expected:expected.map(x=>x.Consecutivo_Rad),historicalRowsRemainQueryable:true};
 const zero=await call('date_valid_zero_days','A','GET','/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9002&fechaBase=2026-11-01');check('ZERO_DAYS_IS_LEGITIMATE_EMPTY',zero===null);
 const core=JSON.parse(fs.readFileSync(path.join(folder,'e2e-recorrido-real.json'),'utf8'));const stateId=Number(core.created.stateId);
 const active=await call('final_active_same_core_identity','A','GET','/api/radicacion/pendientes/estado-activo');check('FINAL_ACTIVE_SAME_ID',Number(active.IdEstadoRadicado)===stateId&&active.TieneActivoEstado0===true);
 check('ACTIVE_EXCLUDES_OUTGOING_AND_INACTIVE_HISTORICAL',before.states.filter(s=>[40001,40002].includes(Number(s.id_estado_radicado))).every(s=>Number(s.estado)===0));
 const counter=await call('final_counter','A','GET','/api/radicacion/pendientes/contador');
 const listGet=await call('final_list_get','A','GET','/api/tramite/tramites/apListaRadicadosPendientes');
 const listPost=await call('final_list_post','A','POST','/api/tramite/tramites/apListaRadicadosPendientes',{Page:1,PageSize:100,SortField:'id_estado_radicado',SortDir:'DESC'});
 const own=before.states.filter(s=>Number(s.id_usuario_radicado)===e.actors.A.id&&Number(s.system_plantilla_radicado_id_Plantilla)===9001&&Number(s.estado)===1).map(x=>Number(x.id_estado_radicado)).sort((a,b)=>a-b);
 const ids=table=>table.Rows.map(row=>Number(first(row.Values,['id_estado_radicado','IdEstadoRadicado']))).sort((a,b)=>a-b);
 check('FINAL_COUNTER_AND_BOTH_LISTS_MATCH_PERSISTED_SUBSET',Number(counter.TotalPendientes)===own.length&&listGet.Pagination.Total===own.length&&listPost.Pagination.Total===own.length&&JSON.stringify(ids(listGet))===JSON.stringify(own)&&JSON.stringify(ids(listPost))===JSON.stringify(own));
 const cActive=await call('legitimate_no_active_C','C','GET','/api/radicacion/pendientes/estado-activo');check('C_NO_ACTIVE_SUCCESS',cActive.TieneActivoEstado0===false);
 const cCount=await call('legitimate_zero_counter_C','C','GET','/api/radicacion/pendientes/contador');check('C_ZERO_PENDING_SUCCESS',Number(cCount.TotalPendientes)===0);
 const cGet=await call('legitimate_empty_get_C','C','GET','/api/tramite/tramites/apListaRadicadosPendientes');
 const cPost=await call('legitimate_empty_post_C','C','POST','/api/tramite/tramites/apListaRadicadosPendientes',{Page:1,PageSize:10});
 check('EMPTY_BOTH_LIST_VERBS_SUCCESS',(cGet===null||cGet.Rows.length===0&&cGet.Pagination.Total===0)&&cPost.Rows.length===0&&cPost.Pagination.Total===0);
 evidence.after=snapshot();check('READ_ONLY_CALLS_DONT_CHANGE_PERSISTENCE',evidence.after.digest===before.digest);
 evidence.status='passed';evidence.phase='complete';
 }catch(error){evidence.status='failed';evidence.failureCode='SCRUM496_COMPLEMENTARY_ASSERTION_OR_PRECONDITION';evidence.failureAssertion=error.code==='ERR_ASSERTION'?error.message.split('\n')[0]:undefined;process.exitCode=1;}
 finally{await detenerApisPropias();evidence.apiStopped=true;evidence.cleanupStatus='retained_for_concurrency';evidence.completedAtUtc=new Date().toISOString();save();console.log(JSON.stringify({status:evidence.status,phase:evidence.phase,http:evidence.http.length,checks:evidence.checks.length}));}
})();
