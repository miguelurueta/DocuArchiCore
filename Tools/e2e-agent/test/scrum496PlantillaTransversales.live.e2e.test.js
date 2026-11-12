'use strict';
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process'),test=require('node:test');
const fx=require('../src/scrum496Fixtures.cjs');
const {startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('../src/httpClient');
const {login}=require('../src/auth');
const {first,decodeClaims}=require('../src/workflowLiveFixtures');
const folder=path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias');
const reportPath=path.join(folder,'e2e-transversales.json');
const digest=value=>crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex');
const safe=value=>{
 if(Array.isArray(value))return value.map(safe);
 if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).map(([k,v])=>[k,/^(token|password|connectionstring|authorization|stacktrace)$/i.test(k)?'[omitido]':safe(v)]));
 if(typeof value==='string'&&(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\s+/i.test(value)||/[A-Za-z]:\\|password\s*=|pwd\s*=/i.test(value)))return '[detalle sensible omitido]';
 return value;
};

test('SCRUM-496: configuraciones inválidas, claims, permisos, vacío y listado contra MySQL propio',{
 skip:process.env.RUN_SCRUM496_TRANSVERSAL_E2E==='1'?false:'Requiere RUN_SCRUM496_TRANSVERSAL_E2E=1 y fixtures propios.',timeout:1200000
},async()=>{
 const evidence={issueKey:'SCRUM-496',startedAtUtc:new Date().toISOString(),environment:'Production',scope:'real_api_real_login_real_mysql_owned_schemas',
  status:'running',http:[],checks:[],sourceRowsCopied:0};
 fs.mkdirSync(folder,{recursive:true});if(fs.existsSync(reportPath)){fs.mkdirSync(path.join(folder,'Historial'),{recursive:true});fs.copyFileSync(reportPath,path.join(folder,'Historial','transversales-'+Date.now()+'.json'));}
 const save=()=>fs.writeFileSync(reportPath,JSON.stringify(evidence,null,2)+'\n');
 const phase=value=>{evidence.phase=value;save();};
 const check=(code,condition)=>{evidence.checks.push({code,passed:Boolean(condition)});save();assert.ok(condition,code);};
 let e,originalTemplates;
 try{
  e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);assert.equal(e.state,'seeded');assert.equal(e.isolation?.state,'prepared');evidence.fixtureRun=e.id;
  const core=JSON.parse(fs.readFileSync(path.join(folder,'e2e-recorrido-real.json'),'utf8'));assert.equal(core.status,'passed');
  const stateId=Number(core.created.stateId),consecutive=core.created.consecutive;assert.ok(stateId>0);
  phase('verify_delivery');
  const receipt=cp.spawnSync(process.execPath,[path.join(fx.root,'Tools/jira-open/local-delivery.cjs'),'verify',fx.root,'SCRUM-496','development'],{encoding:'utf8',windowsHide:true});
  check('LOCAL_DELIVERY_VERIFIED',receipt.status===0&&JSON.parse(receipt.stdout).state==='verified');
  evidence.localDelivery=JSON.parse(receipt.stdout);
  const overrides={DbEngine:'mysql',Jwt__Key:e.jwtKey,Jwt__Issuer:'scrum496-isolated',Jwt__Audience:'scrum496-isolated',Logging__EventLog__LogLevel__Default:'None',
   DataProtection__KeysPath:path.join(fx.directory,'transversal-keys-'+e.id),RuntimePaths__Root:path.join(fx.directory,'transversal-api-'+e.id),
   RuntimePaths__Logs:path.join(fx.directory,'transversal-logs-'+e.id),StoragePaths__Logs:path.join(fx.directory,'transversal-logs-'+e.id),
   EmailDispatch__EnableDispatchService:'false',DocumentProcessing__StorageIntegration__Enabled:'false',
   'Logging__LogLevel__DocuArchi.Api.Infrastructure.Filters.FiltroDiagnosticoSeleccionPlantilla':'Information'};
  for(const file of ['appsettings.json','appsettings.Development.json'])for(const match of fs.readFileSync(path.resolve(fx.root,'../DocuArchi.Api',file),'utf8').matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))
   overrides['ConnectionStrings__'+match[1]]=/_WF/i.test(match[1])?e.connections.WF:e.connections.DA;
  overrides.ConnectionStrings__MySqlConnection_DA=e.connections.DA;overrides.ConnectionStrings__MySqlConnection_WF=e.connections.WF;
  if(e.isolation?.state==='prepared'){
   assert.equal(e.isolation.schema,'scrum496_ctx_'+e.id);
   overrides.ConnectionStrings__MySqlConnection_CTX=e.isolation.connection;
  }
  phase('start_owned_api');fs.mkdirSync(owned,{recursive:true});const server=await startApi('scrum496-transversales','Production',overrides);
  const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}}),sessions={};
  for(const actor of ['A','B']){
   const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:'/api/accout/ValidaUserAplicacion',method:'POST',tokenPath:'data.token',transportRetryAttempts:1,
    body:{IdEmpresa:9001,IdModulo:9001,User:e.actors[actor].login,Password:e.actors[actor].password}}},client);
   check('REAL_LOGIN_'+actor,Number(first(decodeClaims(auth.token),['usuarioid']))===e.actors[actor].id);sessions[actor]=auth.token;
  }
  let contextToken;
  if(e.isolation?.state==='prepared'){
   const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:'/api/accout/ValidaUserAplicacion',method:'POST',tokenPath:'data.token',transportRetryAttempts:1,
    body:{IdEmpresa:9002,IdModulo:9003,User:e.actors.OTRA_EMPRESA.login,Password:e.actors.OTRA_EMPRESA.password}}},client);
   const claims=decodeClaims(auth.token);
   check('REAL_LOGIN_SECOND_CONTEXT',Number(first(claims,['usuarioid']))===e.actors.OTRA_EMPRESA.id&&first(claims,['defaulalias'])==='CTX');
   contextToken=auth.token;
  }
  const payload={IdPlantilla:9999,ASUNTO:'SCRUM496-NEGATIVO-'+e.id,Remitente:{Nombre:'Peticionario sintetico',id_Dest_Ext:9001},
   Destinatario:{Destinatario:'Sintetico A',id_Remit_Dest_Int:e.actors.A.id},Tipo_tramite:{tipo_doc_entrante:9001,Descripcion:'SCRUM496 tramite'},
   TipoRadicado:{IdTipoRadicado:1,TipoRadicacion:'EXTERNA'},TipoPlantillaRadicado:{IdTipoPlantillaRdicado:1,TipoPlantillaRadicado:'NUEVO'},
   RE_flujo_trabajo:{NombreFlujo:'',id_tipo_flujo_workflow:0},expedienteRelacionado:{idExpediente:0,Expediente:''},radicadoRelacionados:[],
   FECHALIMITERESPUESTA:'2026-11-17',numeroFolios:1,ANEXOS_COR:'SIN ANEXOS',Campos:[]};
  const routes=[['GET','/api/PlantillaRadicado/plantilla-default'],['GET','/api/PlantillaRadicado/listaPlantilla'],
   ['POST','/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado',{TextoBuscado:'SCRUM496'}],['POST','/api/radicacion/registrar-entrante',payload],
   ['GET','/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9001&fechaBase=2026-11-01'],
   ['GET','/api/radicacion/pendientes/estado-activo'],['GET','/api/radicacion/pendientes/contador'],
   ['GET','/api/tramite/tramites/apListaRadicadosPendientes'],['POST','/api/tramite/tramites/apListaRadicadosPendientes',{Page:1,PageSize:10}],
   ['POST',`/api/radicacion/pendientes/${stateId}/enviar-pendiente`,{}],['POST',`/api/radicacion/pendientes/${stateId}/tomar`,{}]];
  async function call(name,method,route,body,token=sessions.A){
   phase(name);const requestId='scrum496-'+e.id+'-x'+evidence.http.length;
   const r=await client.request({method,url:server.baseUrl+route,data:body,headers:{...(token?{Authorization:'Bearer '+token}:{}),'Content-Type':'application/json','X-Correlation-ID':requestId}});
   evidence.http.push({name,method,route,httpStatus:r.statusCode,durationMs:r.durationMs,requestId:first(first(r.data,['meta']),['RequestId'])||r.headers['x-correlation-id'],body:safe(r.data)});save();return r;
  }
  const snapshot=()=>{
   const da=fx.readBatch(e.connections.DA,['SELECT * FROM system_plantilla_consecutivo_radicado','SELECT id_Radicado,Consecutivo_Rad FROM scrum496_tramite ORDER BY id_Radicado',
    'SELECT id_Radicado,Consecutivo_Rad FROM scrum496_saliente ORDER BY id_Radicado','SELECT * FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado',
    'SELECT COUNT(*) AS Total FROM ra_registro_general_radicacion','SELECT COUNT(*) AS Total FROM ra_respuesta_radicado']);
   const wf=fx.readBatch(e.connections.WF,['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow ORDER BY id_Tarea']);
   return {digest:digest({da,wf}),daCounts:da.map(rows=>rows.length),workflowTasks:wf[0].length};
  };
  const [templates]=fx.readBatch(e.connections.DA,['SELECT id_Plantilla,Nombre_Plantilla_Radicado,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla']);
  originalTemplates=templates;
  const restore=()=>fx.executeSql(e.connections.DA,templates.map(t=>'UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='+fx.literal(t.Nombre_Plantilla_Radicado)+',Estado_Plantilla='+Number(t.Estado_Plantilla)+',util_default_radicado='+Number(t.util_default_radicado)+' WHERE id_Plantilla='+Number(t.id_Plantilla)).join(';'));
  for(const [name,sql,code] of [
   ['sin-activa','UPDATE system_plantilla_radicado SET Estado_Plantilla=0 WHERE id_Plantilla=9001','PLANTILLA_SIN_ACTIVA'],
   ['sin-marca','UPDATE system_plantilla_radicado SET util_default_radicado=0 WHERE id_Plantilla=9001','PLANTILLA_MARCA_INCOHERENTE'],
   ['metadata-invalida',"UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='metadata invalida' WHERE id_Plantilla=9001",'PLANTILLA_METADATA_INVALIDA'],
   ['dos-una-marcada','UPDATE system_plantilla_radicado SET Estado_Plantilla=1,util_default_radicado=0 WHERE id_Plantilla=8999','PLANTILLA_ACTIVAS_MULTIPLES'],
   ['dos-marcadas','UPDATE system_plantilla_radicado SET Estado_Plantilla=1,util_default_radicado=1 WHERE id_Plantilla=8999','PLANTILLA_ACTIVAS_MULTIPLES']]){
   restore();fx.executeSql(e.connections.DA,sql);const before=snapshot();
   for(const [method,route,body] of routes){const r=await call('config_'+name,method,route,body);check('CONFIG_REJECT_'+name+'_'+evidence.http.length,r.statusCode===400&&r.data?.success===false
     &&r.data.meta?.Metadata?.TechnicalCode===code&&r.data.meta?.Metadata?.Operation==='read-da-template');
    const id=r.data.meta.RequestId;check('CONFIG_LOG_CORRELATED_'+evidence.http.length,typeof id==='string'&&fs.readFileSync(server.log,'utf8').includes(id));}
   check('CONFIG_NO_EFFECTS_'+name,snapshot().digest===before.digest);
  }
  restore();
  phase('real_provider_failure_production');
  const beforeProvider=snapshot();
  fx.executeSql(e.connections.DA,'RENAME TABLE system_plantilla_radicado TO scrum496_plantillas_temporal');
  try{
   for(const [method,route,body] of routes){const r=await call('real_mysql_missing_table',method,route,body);
    check('REAL_PROVIDER_REJECT_'+evidence.http.length,r.statusCode===400&&r.data?.success===false&&r.data.meta?.Metadata?.TechnicalCode==='MYSQL_1146'&&r.data.meta?.Metadata?.Operation==='read-da-template');
    check('REAL_PROVIDER_LOG_CORRELATED_'+evidence.http.length,fs.readFileSync(server.log,'utf8').includes(r.data.meta.RequestId));
   }
  }finally{fx.executeSql(e.connections.DA,'RENAME TABLE scrum496_plantillas_temporal TO system_plantilla_radicado');}
  check('REAL_PROVIDER_FAILURE_NO_EFFECTS',snapshot().digest===beforeProvider.digest);
  if(contextToken){
   let isolated=await call('second_context_default','GET','/api/PlantillaRadicado/plantilla-default?defaultDbAlias=DA&tipoPlantilla=SALIENTE',undefined,contextToken);
   check('SECOND_CONTEXT_IGNORES_CLIENT_ALIAS',isolated.statusCode===200&&isolated.data.success&&Number(isolated.data.data.IdPlantillaRadicado)===19001);
   isolated=await call('second_context_token','POST','/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado',{TextoBuscado:'SCRUM496-ENTRANTE-HISTORICO',defaultDbAlias:'DA'},contextToken);
   check('SECOND_CONTEXT_DOES_NOT_READ_MAIN_DOCUMENTS',isolated.statusCode===200&&isolated.data.success&&(isolated.data.data===null||Array.isArray(isolated.data.data)&&isolated.data.data.length===0));
   const contextSnapshot=()=>hashContext(fx.readBatch(e.isolation.connection,['SELECT * FROM system_plantilla_consecutivo_radicado','SELECT * FROM ra_rad_estados_modulo_radicacion','SELECT * FROM scrum496_ctx_entrante','SELECT * FROM scrum496_ctx_saliente']));
   function hashContext(rows){return digest(rows);}
   const contextBefore=contextSnapshot();
   const restoreContext=()=>fx.executeSql(e.isolation.connection,"UPDATE system_plantilla_radicado SET Estado_Plantilla=1,util_default_radicado=1,Nombre_Plantilla_Radicado='scrum496_ctx_entrante',Tipo_Plantilla='RADICACION ENTRANTE' WHERE id_Plantilla=19001;UPDATE system_plantilla_radicado SET Estado_Plantilla=1,util_default_radicado=1,Tipo_Plantilla='RADICACION SALIENTE' WHERE id_Plantilla=19999");
   try{
    for(const [name,sql,code] of [
     ['sin-activa','UPDATE system_plantilla_radicado SET Estado_Plantilla=0 WHERE id_Plantilla=19001','PLANTILLA_SIN_ACTIVA'],
     ['sin-marca','UPDATE system_plantilla_radicado SET util_default_radicado=0 WHERE id_Plantilla=19001','PLANTILLA_MARCA_INCOHERENTE'],
     ['metadata-invalida',"UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='metadata invalida' WHERE id_Plantilla=19001",'PLANTILLA_METADATA_INVALIDA'],
     ['dos-una-marcada',"UPDATE system_plantilla_radicado SET Tipo_Plantilla='RADICACION ENTRANTE',util_default_radicado=0 WHERE id_Plantilla=19999",'PLANTILLA_ACTIVAS_MULTIPLES'],
     ['dos-marcadas',"UPDATE system_plantilla_radicado SET Tipo_Plantilla='RADICACION ENTRANTE',util_default_radicado=1 WHERE id_Plantilla=19999",'PLANTILLA_ACTIVAS_MULTIPLES']]){
     restoreContext();fx.executeSql(e.isolation.connection,sql);
     for(const [method,route,body] of routes){const r=await call('context_config_'+name,method,route,body,contextToken);
      check('CONTEXT_CONFIG_REJECT_'+evidence.http.length,r.statusCode===400&&r.data?.success===false&&r.data.meta?.Metadata?.TechnicalCode===code&&r.data.meta?.Metadata?.Operation==='read-da-template');
      check('CONTEXT_LOG_CORRELATED_'+evidence.http.length,fs.readFileSync(server.log,'utf8').includes(r.data.meta.RequestId));
     }
    }
   }finally{restoreContext();}
   check('SECOND_CONTEXT_CONFIG_NO_EFFECTS',contextSnapshot()===contextBefore);
  }
  const beforeAuthorization=snapshot();
  function withoutClaim(claim){const decoded=decodeClaims(sessions.A);delete decoded[claim];const header=Buffer.from(JSON.stringify({alg:'HS256',typ:'JWT'})).toString('base64url');
   const body=Buffer.from(JSON.stringify(decoded)).toString('base64url'),data=header+'.'+body;return data+'.'+crypto.createHmac('sha256',e.jwtKey).update(data).digest('base64url');}
  const noAlias=withoutClaim('defaulalias'),noUser=withoutClaim('usuarioid');
  evidence.claimTestNote='JWTs incompletos firmados solo para pruebas negativas; positivos y propietarios usan login real.';
  for(const [method,route,body] of routes){
   let r=await call('no_jwt',method,route,body,null);check('UNAUTHORIZED_'+evidence.http.length,r.statusCode===401);
   r=await call('missing_alias_claim',method,route,body,noAlias);check('MISSING_ALIAS_REJECT_'+evidence.http.length,r.statusCode===400&&r.data?.success===false);
   if(route.includes('/radicacion/')||route.includes('apListaRadicadosPendientes')){r=await call('missing_user_claim',method,route,body,noUser);check('MISSING_USER_REJECT_'+evidence.http.length,r.statusCode===400&&r.data?.success===false);}
  }
  for(const action of ['enviar-pendiente','tomar']){
   const r=await call('foreign_owner_'+action,'POST',`/api/radicacion/pendientes/${stateId}/${action}`,{},sessions.B);
   check('FOREIGN_OWNER_REJECT_'+action,r.statusCode===(action==='tomar'?403:400)&&r.data?.success===false&&r.data.errors.some(error=>String(error.Code).endsWith('_FORBIDDEN')));
  }
  for(const id of [40001,40002,40003])for(const action of ['enviar-pendiente','tomar']){
   const r=await call('historical_direction_state_'+id+'_'+action,'POST',`/api/radicacion/pendientes/${id}/${action}`,{});
   check('HISTORICAL_OR_STATE_REJECT_'+id+'_'+action,(r.statusCode===400||r.statusCode===403)&&r.data?.success===false);
  }
  let r=await call('foreign_procedure_registration','POST','/api/radicacion/registrar-entrante',{...payload,Tipo_tramite:{tipo_doc_entrante:9999,Descripcion:'SCRUM496 saliente'}});
  check('FOREIGN_PROCEDURE_REGISTRATION_REJECT',r.statusCode===400&&r.data?.success===false&&r.data.errors.some(error=>error.Code==='PLANTILLA_RADICACION_TRAMITE_INCOMPATIBLE'));
  check('AUTH_AND_VALIDATION_NO_EFFECTS',snapshot().digest===beforeAuthorization.digest);
  r=await call('empty_token','POST','/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado',{TextoBuscado:'NO-MATCH-'+e.id});
  check('EMPTY_TOKEN_IS_SUCCESS',r.statusCode===200&&r.data?.success===true&&(r.data.data===null||Array.isArray(r.data.data)&&r.data.data.length===0));
  r=await call('date_without_base','GET','/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9001');
  const today=new Intl.DateTimeFormat('en-CA',{timeZone:'America/Bogota',year:'numeric',month:'2-digit',day:'2-digit'}).format(new Date());
  const expected=new Date(today+'T12:00:00Z');
  const business=d=>![0,6].includes(d.getUTCDay())&&d.toISOString().slice(0,10)!=='2026-11-02';
  while(!business(expected))expected.setUTCDate(expected.getUTCDate()+1);
  for(let days=0;days<10;){expected.setUTCDate(expected.getUTCDate()+1);if(business(expected))days++;}
  check('DATE_WITHOUT_BASE_INDEPENDENT_CALENDAR',r.statusCode===200&&r.data.success&&r.data.data.FechaLimiteRespuesta===expected.toISOString().slice(0,10));
  evidence.calendarWithoutBase={serverTimeZone:'America/Bogota',referenceDate:today,expected:expected.toISOString().slice(0,10),algorithm:'Independent UTC-day calendar with normalization, weekends and explicit fixture holiday.'};
  r=await call('counter_fixture','GET','/api/radicacion/pendientes/contador');check('COUNTER_OWN_ONLY',r.statusCode===200&&r.data.success&&Number(r.data.data.TotalPendientes)===2);
  const query={Page:1,PageSize:1,SortField:'id_estado_radicado',SortDir:'DESC',Search:'',IncludeConfig:true};
  r=await call('list_page1','POST','/api/tramite/tramites/apListaRadicadosPendientes',query);
  check('LIST_PAGE1_TOTAL_SORT',r.statusCode===200&&r.data.success&&r.data.data.Pagination.Total===2&&r.data.data.Rows.length===1&&Number(first(r.data.data.Rows[0].Values,['id_estado_radicado','IdEstadoRadicado']))===40005);
  r=await call('list_page2','POST','/api/tramite/tramites/apListaRadicadosPendientes',{...query,Page:2});
  check('LIST_PAGE2_SORT',r.statusCode===200&&r.data.success&&r.data.data.Rows.length===1&&Number(first(r.data.data.Rows[0].Values,['id_estado_radicado','IdEstadoRadicado']))===40004);
  r=await call('list_search','POST','/api/tramite/tramites/apListaRadicadosPendientes',{...query,Search:'SCRUM496-PENDIENTE-1'});
  check('LIST_FILTERED_TOTAL_DISTINCT_FROM_COUNTER',r.statusCode===200&&r.data.success&&r.data.data.Pagination.Total===1&&r.data.data.Rows.length===1&&Number(first(r.data.data.Rows[0].Values,['id_estado_radicado','IdEstadoRadicado']))===40004);
  r=await call('list_get_own','GET','/api/tramite/tramites/apListaRadicadosPendientes');
  check('LIST_GET_ONLY_OWN_ENTRANTE',r.statusCode===200&&r.data.success&&r.data.data.Rows.length===2&&r.data.data.Rows.every(row=>[40004,40005].includes(Number(first(row.Values,['id_estado_radicado','IdEstadoRadicado'])))));
  const [persisted]=fx.readBatch(e.connections.DA,['SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE system_plantilla_radicado_id_Plantilla=9001 AND id_usuario_radicado='+e.actors.A.id+' AND estado=1 ORDER BY id_estado_radicado DESC']);
  check('INDEPENDENT_PERSISTED_PENDING_IDS',JSON.stringify(persisted.map(row=>Number(row.id_estado_radicado)))===JSON.stringify([40005,40004]));
  const beforeTransition=snapshot();
  r=await call('send_owned_again','POST',`/api/radicacion/pendientes/${stateId}/enviar-pendiente`,{});check('SEND_OWNED_HTTP200',r.statusCode===200&&r.data.success);
  r=await call('repeat_send','POST',`/api/radicacion/pendientes/${stateId}/enviar-pendiente`,{});check('REPEAT_SEND_REJECT',r.statusCode===400&&!r.data.success);
  r=await call('active_after_send','GET','/api/radicacion/pendientes/estado-activo');
  check('LEGITIMATE_NO_ACTIVE_AFTER_SEND',r.statusCode===200&&r.data.success&&(r.data.data===null||first(r.data.data,['TieneActivoEstado0'])===false));
  r=await call('counter_after_send','GET','/api/radicacion/pendientes/contador');check('COUNTER_PLUS_ONE',r.statusCode===200&&r.data.success&&Number(r.data.data.TotalPendientes)===3);
  r=await call('take_owned_again','POST',`/api/radicacion/pendientes/${stateId}/tomar`,{});check('TAKE_OWNED_HTTP200',r.statusCode===200&&r.data.success);
  r=await call('repeat_take','POST',`/api/radicacion/pendientes/${stateId}/tomar`,{});check('REPEAT_TAKE_REJECT',r.statusCode===400&&!r.data.success);
  r=await call('counter_after_take','GET','/api/radicacion/pendientes/contador');check('COUNTER_MINUS_ONE',r.statusCode===200&&r.data.success&&Number(r.data.data.TotalPendientes)===2);
  const afterTransition=snapshot();check('ROUNDTRIP_ONLY_EXPECTED_STATE_NO_OTHER_CHANGES',afterTransition.digest===beforeTransition.digest);
  evidence.status='passed';evidence.phase='complete';evidence.limitations=['Falta concurrencia HTTP; las respuestas negativas con claims incompletos se distinguen de los logins reales.'];
 }catch(error){evidence.status='failed';evidence.failureCode=/^SCRUM[0-9]+_[A-Z_]+$/.test(error.message)?error.message:'SCRUM496_TRANSVERSAL_ASSERTION_OR_PRECONDITION';
  evidence.failureLine=error.stack?.split('\n').find(s=>s.includes('scrum496PlantillaTransversales.live.e2e.test.js'))?.match(/test\.js:\d+:\d+/)?.[0];assert.fail('SCRUM496_TRANSVERSAL_FAILED: revisar evidencia segura y reconciliar antes de repetir mutaciones.');
 }finally{
  if(e&&originalTemplates)fx.executeSql(e.connections.DA,originalTemplates.map(t=>'UPDATE system_plantilla_radicado SET Nombre_Plantilla_Radicado='+fx.literal(t.Nombre_Plantilla_Radicado)+',Estado_Plantilla='+Number(t.Estado_Plantilla)+',util_default_radicado='+Number(t.util_default_radicado)+' WHERE id_Plantilla='+Number(t.id_Plantilla)).join(';'));
  await detenerApisPropias();evidence.apiStopped=true;evidence.cleanupStatus='schemas_retained_for_remaining_scenarios';evidence.completedAtUtc=new Date().toISOString();save();
 }
});
