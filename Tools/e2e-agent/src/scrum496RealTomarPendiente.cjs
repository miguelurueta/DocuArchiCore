'use strict';
// Undécima prueba supervisada: toma del pendiente real328 y reutilización de tarea1140, sin alta ni tarea nueva.
if(process.env.RUN_SCRUM496_REAL_TAKE!=='1')throw Error('SCRUM496_REAL_TAKE_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'11-tomar-pendiente-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-11',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'POST',route:'/api/radicacion/pendientes/328/tomar'},checks:[],databaseWritesByHarness:0,seededRows:0};
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
evidence.harness={path:path.relative(root,__filename),sha256:hash(fs.readFileSync(__filename))};
const save=()=>fs.writeFileSync(output,JSON.stringify(evidence,null,2)+'\n');
const check=(name,passed)=>{evidence.checks.push({name,passed:!!passed});save();if(!passed)throw Error(name);};
function git(repo,...args){return cp.execFileSync('git',['-c','safe.directory='+repo,'-C',repo,...args],{encoding:'utf8',windowsHide:true,stdio:['ignore','pipe','pipe']}).trim();}
function assertLocal(connection){check('LOCAL_DATABASE_REQUIRED',/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection));}
function safeBody(value){
 if(Array.isArray(value))return value.map(safeBody);
 if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).map(([k,v])=>[k,/^(token|password|connectionstring|authorization|stacktrace)$/i.test(k)?'[omitido]':safeBody(v)]));
 if(typeof value==='string'&&(/\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE)\s+/i.test(value)||/[A-Za-z]:\\|password\s*=|pwd\s*=/i.test(value)))return '[detalle sensible omitido]';
 return value;
}
(async()=>{try{
 evidence.phase='configuration';save();
 const config=JSON.parse(fs.readFileSync(path.join(agent,'config.local.json'),'utf8'));
 const authBody=Object.fromEntries(Object.entries(config.auth?.body||{}).map(([key,value])=>[key,typeof value==='string'?value.replace(/\$\{([A-Z0-9_]+)\}/gi,(_,name)=>process.env[name]||''):value]));
 check('REAL_CREDENTIALS_CONFIGURED',!!authBody.User&&!!authBody.Password);
 check('EXPECTED_AUTH_COMPANY_AND_MODULE',Number(authBody.IdEmpresa)===2&&Number(authBody.IdModulo)===12);
 evidence.auth={companyId:Number(authBody.IdEmpresa),moduleId:Number(authBody.IdModulo),kind:'real_login_with_existing_local_credentials'};
 const connections={},jwt={};
 for(const file of ['appsettings.json','appsettings.Development.json']){
  const source=fs.readFileSync(path.join(api,file),'utf8');
  for(const m of source.matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))connections[m[1]]=configString(source,m[1])||connections[m[1]];
  const section=source.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=configString(section[1],key)||jwt[key];
 }
 check('EXISTING_DA_CONNECTION_CONFIGURED',!!connections.MySqlConnection_DA);assertLocal(connections.MySqlConnection_DA);
 check('REAL_JWT_CONFIGURATION_AVAILABLE',!!jwt.Key&&!!jwt.Issuer&&!!jwt.Audience);
 const snapshots=JSON.parse(fs.readFileSync(path.join(root,'openspec/changes/scrum-496-prompt-be-06-correcci-n-de-plantilla-pre/implementation-snapshots.json'),'utf8'));
 evidence.runtime={environment:'Production',host:'owned_local_process_not_IIS',repositories:[],binaryHashes:{}};
 for(const name of ['DocuArchi.Api','MiApp.Models','MiApp.Repository','MiApp.Services']){
  const repo=path.resolve(root,'..',name),expected=snapshots.repositories.find(x=>x.repo===name).sha,actual=git(repo,'rev-parse','HEAD');
  check('TESTED_IMPLEMENTATION_'+name,actual===expected);evidence.runtime.repositories.push({name,commit:actual});
  const assembly=path.join(api,'bin/Debug/net10.0',name+'.dll'),built=path.join(repo,'bin/Debug/net10.0',name+'.dll');
  check('RUNTIME_ASSEMBLY_MATCH_'+name,hash(fs.readFileSync(assembly))===hash(fs.readFileSync(built)));evidence.runtime.binaryHashes[name]=hash(fs.readFileSync(assembly));
 }
 const overrides={DbEngine:'mysql',Logging__EventLog__LogLevel__Default:'None',EmailDispatch__EnableDispatchService:'false',EmailDispatch__Broker__UseAzureServiceBus:'false',
  DocumentProcessing__StorageIntegration__Enabled:'false',DataProtection__KeysPath:path.join(owned,'keys'),StoragePaths__Temp:path.join(owned,'temp'),
  'Logging__LogLevel__DocuArchi.Api.Infrastructure.Filters.FiltroDiagnosticoSeleccionPlantilla':'Information'};
 for(const [key,value] of Object.entries(connections))overrides['ConnectionStrings__'+key]=value;
 for(const [key,value] of Object.entries(jwt))overrides['Jwt__'+key]=value;
 fs.mkdirSync(owned,{recursive:true});evidence.phase='start_current_implementation';save();
 const server=await startApi('scrum496-real-11','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}});
 evidence.phase='real_login';save();
 const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:config.auth.loginUrl,method:config.auth.method,tokenPath:config.auth.tokenPath,transportRetryAttempts:1,body:authBody}},client);
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 check('LOGIN_RESOLVED_REAL_ALIAS',typeof claims.defaulalias==='string'&&!!connections['MySqlConnection_'+claims.defaulalias]);
 evidence.auth.loginHttpStatus=auth.statusCode;evidence.auth.databaseAlias=claims.defaulalias;
 const connection=connections['MySqlConnection_'+claims.defaulalias];assertLocal(connection);

 const userId=Number(claims.usuarioid);
 check('REAL_AUTHENTICATED_USER_ID_AVAILABLE',Number.isSafeInteger(userId)&&userId>0);
 const actorSql='SELECT id_Remit_Dest_Int,Relacion_Id_Usuario_Radicacion FROM remit_dest_interno WHERE id_Remit_Dest_Int='+userId;
 const actorRows=readBatch(connection,[actorSql])[0];
 check('AUTHENTICATED_USER_RELATION_EXISTS_ONCE',actorRows.length===1);
 const owner=Number(actorRows[0].Relacion_Id_Usuario_Radicacion);
 check('REAL_RADICADOR_ID_POSITIVE',Number.isSafeInteger(owner)&&owner>0);
 evidence.auth.userManagementId=userId;evidence.auth.relatedRadicadorId=owner;


 check('EXPLICIT_TAKE_WRITE_OPT_IN',process.env.RUN_SCRUM496_REAL_TAKE_WRITE==='1');
 const createdFile=path.join(folder,'09-Resultado-Consolidado.json'),createdReport=JSON.parse(fs.readFileSync(createdFile,'utf8'));
 check('TARGET_IS_OWN_REAL09_TEST_RECORD',createdReport.status==='passed'&&createdReport.created.idEstadoRadicado===328&&createdReport.created.idRadicado===1050&&createdReport.created.consecutivoRadicado==='2600466700158');
 evidence.target={...createdReport.created};evidence.precedingEvidence={path:path.relative(root,createdFile),sha256:hash(fs.readFileSync(createdFile))};
 const sentFile=path.join(folder,'10-enviar-pendiente-2026-11-12T16-08-56-607Z.json'),sentEvidence=JSON.parse(fs.readFileSync(sentFile,'utf8'));
 check('REAL10_CONFIRMS_SAME_RECORD_WAS_SENT_PENDING',sentEvidence.status==='passed'&&sentEvidence.after.state.id_estado_radicado===328&&sentEvidence.after.state.estado===1);
 evidence.precedingSendEvidence={path:path.relative(root,sentFile),sha256:hash(fs.readFileSync(sentFile))};
 const journalPath=path.join(root,'.tmp/scrum496-real11-attempt.json');
 if(fs.existsSync(journalPath))check('NO_BLIND_TAKE_RETRY_AFTER_PRIOR_ATTEMPT',JSON.parse(fs.readFileSync(journalPath,'utf8')).takeAttempted!==true);
 const wfAlias=claims.defaulaliaswf;check('WORKFLOW_CONNECTION_AVAILABLE',typeof wfAlias==='string'&&!!connections['MySqlConnection_'+wfAlias]);
 const wfConnection=connections['MySqlConnection_'+wfAlias];assertLocal(wfConnection);
 const queries=[
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla',actorSql,
  'SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado,id_usuario_radicado,id_tarea_workflow,system_plantilla_radicado_id_Plantilla,tipo_plantilla_radicado,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado',
  'SELECT id_Radicado,Consecutivo_Rad,Asunto,System_Plantilla_Radicado_id_Plantilla,Destinatario_Externo_id_Dest_Ext,Remit_Dest_Interno_id_Remit_Dest_Int FROM RAD_GESTION WHERE id_Radicado=1050',
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
  'SELECT COUNT(*) AS Documents FROM RAD_GESTION','SELECT COUNT(*) AS General FROM ra_registro_general_radicacion','SELECT COUNT(*) AS Responses FROM ra_respuesta_radicado',
  "SELECT ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_RUTA_WF,ID_TAREA_WF,codigo_dest_externo FROM ra_respuesta_radicado WHERE RADICADO='2600466700158'",
  'SELECT COUNT(*) AS Pending FROM ra_rad_estados_modulo_radicacion WHERE estado=1 AND id_usuario_radicado='+owner+' AND system_plantilla_radicado_id_Plantilla=67'];
 const wfQueries=['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=1140',
  'SELECT Id_Usuario,Id_Actividad,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=1140',
  'SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA FROM dat_adic_tarCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=1140','SELECT COUNT(*) AS Tasks FROM INICIO_TAREAS_WORKFLOW','SELECT COUNT(*) AS WorkflowStates FROM ESTADOS_TAREA_WORKFLOW','SELECT COUNT(*) AS RouteRows FROM dat_adic_tarCONTABILIDADCCV'];
 evidence.phase='read_before_transition';save();
 const before=readBatch(connection,queries),wfBefore=readBatch(wfConnection,wfQueries);
 const templates=before[0].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('DEFAULT_TEMPLATE_UNIQUE_67',templates.length===1&&Number(templates[0].id_Plantilla)===67&&Number(templates[0].util_default_radicado)===1);
 const state=before[2].find(s=>Number(s.id_estado_radicado)===328),pendingBefore=Number(before[9][0].Pending);
 check('TARGET_PENDING_OWN_TEMPLATE_AND_DOCUMENT',state&&Number(state.estado)===1&&Number(state.id_usuario_radicado)===owner&&Number(state.id_radicado)===1050&&state.consecutivo_radicado==='2600466700158'&&Number(state.system_plantilla_radicado_id_Plantilla)===67&&Number(state.id_tarea_workflow)===1140);
 check('TARGET_TEST_MARKER_MATCHES_REAL09',before[3].length===1&&before[3][0].Asunto===createdReport.created.marker);
 check('NO_OTHER_OWN_ACTIVE_BEFORE_TAKING',before[2].filter(s=>Number(s.estado)===0&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67).length===0);
 check('EXPECTED_WORKFLOW_TASK_ROUTE_ALREADY_EXISTS',wfBefore[0].length===1&&Number(wfBefore[0][0].Rutas_Workflow_id_Ruta)===9&&wfBefore[2].length===1);
 evidence.before={state,pending:pendingBefore,sequence:before[4],documents:Number(before[5][0].Documents),states:before[2].length,general:Number(before[6][0].General),responses:Number(before[7][0].Responses),workflow:wfBefore};
 evidence.databaseQueries={da:queries,workflow:wfQueries};
 evidence.sourceHashes={};
 for(const [repo,file] of [['DocuArchi.Api','Controllers/Radicacion/Tramite/RadicacionPendientesController.cs'],['MiApp.Services','Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs'],['MiApp.DTOs','DTOs/Radicacion/Tramite/TomarRadicadoPendienteDtos.cs']])evidence.sourceHashes[repo+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',repo,file)));
 function projection(value){
  if(Array.isArray(value))return value.map(projection);
  if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).filter(([k])=>!/^(Remitente|Tramite|NombreGabinete|NombreTramite|UserClaims)$/i.test(k)).map(([k,v])=>[k,projection(v)]));
  return safeBody(value);
 }
 evidence.requests=[];
 async function call(name,method,route,body,authenticated=true){
  evidence.phase='request_'+name;save();
  const id='scrum496-real-11-'+name+'-'+crypto.randomBytes(6).toString('hex');
  const headers={Accept:'application/json','X-Correlation-ID':id};if(authenticated)headers.Authorization='Bearer '+auth.token;
  const response=await client.request({method,url:server.baseUrl+route,headers,data:body});
  const received=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  evidence.requests.push({name,method,route,requestBody:body,http:{status:response.statusCode,durationMs:response.durationMs,requestId:received??null,responseSha256:hash(JSON.stringify(response.data)),bodyProjection:projection(response.data)}});save();
  if(authenticated)check(name+'_CORRELATED',received===id);
  return response;
 }
 const counterBefore=await call('COUNTER_BEFORE','GET','/api/radicacion/pendientes/contador');
 check('BEFORE_COUNTER_MATCHES_PERSISTED_ROWS',counterBefore.statusCode===200&&counterBefore.data?.success===true&&counterBefore.data.data.TotalPendientes===pendingBefore);
 const activeBefore=await call('ACTIVE_BEFORE','GET','/api/radicacion/pendientes/estado-activo');
 check('NO_ACTIVE_BEFORE_TAKING',activeBefore.statusCode===200&&activeBefore.data?.success===true&&activeBefore.data.data.TieneActivoEstado0===false&&activeBefore.data.data.IdEstadoRadicado===null);
 const body={};
 const anonymous=await call('UNAUTHENTICATED','POST',evidence.request.route,body,false);
 check('UNAUTHENTICATED_REJECTED_401',anonymous.statusCode===401);
 const journal={issueKey:'SCRUM-496',case:'REAL-11',stateId:328,radicado:'2600466700158',takeAttempted:true,startedAtUtc:new Date().toISOString(),pendingBefore,phase:'take_attempt_started',report:path.relative(root,output)};
 fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 const taken=await call('TAKE','POST',evidence.request.route,body);
 evidence.phase='reconcile_after_take';save();
 const after=readBatch(connection,queries),wfAfter=readBatch(wfConnection,wfQueries),newState=after[2].find(s=>Number(s.id_estado_radicado)===328);
 evidence.after={state:newState,pending:Number(after[9][0].Pending),sequence:after[4],documents:Number(after[5][0].Documents),states:after[2].length,general:Number(after[6][0].General),responses:Number(after[7][0].Responses),workflow:wfAfter};
 journal.phase='take_persistence_reconciled';journal.httpStatus=taken.statusCode;journal.persistedState=newState?.estado;fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 check('TAKE_HTTP200_SUCCESS',taken.statusCode===200&&taken.data?.success===true&&taken.data.message==='OK');
 const data=taken.data.data;
 check('TAKE_RESPONSE_SAME_ID_AND_STRICT_TRANSITION',data?.IdEstadoRadicado===328&&data.ConsecutivoRadicado==='2600466700158'&&data.EstadoAnterior===1&&data.EstadoActual===0);
 check('TAKE_RESPONSE_COMPATIBLE_DESTINATION',data.RequiereGestionDocumental===true&&data.TieneTramiteDocumentalActivoEstado0===true&&data.DestinoPostRegistro==='documentos');
 check('EXISTING_WORKFLOW_TASK_REUSED_WITHOUT_CREATION',data.IdRadicado===1050&&data.IdTareaWorkflow===1140&&data.MetadataOperativa?.WorkflowFueCreado===false);
 check('TAKE_OPERATIONAL_METADATA_CORRELATED',data.MetadataOperativa?.RequestId===evidence.requests.find(r=>r.name==='TAKE').http.requestId&&Number.isFinite(data.MetadataOperativa?.DurationMs)&&data.MetadataOperativa.DurationMs>=0);
 check('TAKE_CONTEXT_CONCRETE_PROCEDURE_AND_CONFIGURED_ROUTE',data.ContextoDocumental?.IdTipoTramite===1&&data.ContextoDocumental.TipoPlantillaTramite==='RADICACION ENTRANTE'&&data.ContextoDocumental.IdRutaWorkflowConfigurada===9);
 check('PERSISTED_STATE_IS_ACTIVE_ZERO',Number(newState?.estado)===0);
 check('EXACTLY_TARGET_STATE_COLUMN_CHANGED',JSON.stringify(after[2])===JSON.stringify(before[2].map(s=>Number(s.id_estado_radicado)===328?{...s,estado:0}:s)));
 check('PENDING_COUNT_DECREASES_EXACTLY_ONE',Number(after[9][0].Pending)===pendingBefore-1);
 check('DOCUMENT_SEQUENCES_GENERAL_AND_RESPONSE_UNCHANGED',JSON.stringify(before.slice(3,9))===JSON.stringify(after.slice(3,9)));
 check('TEMPLATE_ACTOR_AND_WORKFLOW_UNCHANGED',JSON.stringify(before.slice(0,2))===JSON.stringify(after.slice(0,2))&&JSON.stringify(wfBefore)===JSON.stringify(wfAfter));
 const counterAfter=await call('COUNTER_AFTER','GET','/api/radicacion/pendientes/contador');
 check('AFTER_COUNTER_EQUALS_DATABASE_MINUS_ONE',counterAfter.statusCode===200&&counterAfter.data?.success===true&&counterAfter.data.data.TotalPendientes===pendingBefore-1);
 const activeAfter=await call('ACTIVE_AFTER','GET','/api/radicacion/pendientes/estado-activo');
 check('CREATED_RECORD_ACTIVE_AFTER_TAKE',activeAfter.statusCode===200&&activeAfter.data?.success===true&&activeAfter.data.data.TieneActivoEstado0===true&&activeAfter.data.data.IdEstadoRadicado===328&&activeAfter.data.data.IdRadicado===1050&&activeAfter.data.data.IdTareaWorkflow===1140&&activeAfter.data.data.IdRutaWorkflow===9&&activeAfter.data.data.ContextoDocumental?.IdTipoTramite===1);
 const list=await call('LIST_PENDING_AFTER','POST','/api/tramite/tramites/apListaRadicadosPendientes',{SearchType:1,Search:'2600466700158',SortField:'id_estado_radicado',SortDir:'DESC',Page:1,PageSize:10,IncludeConfig:true});
 check('TAKEN_RECORD_REMOVED_FROM_PENDING_LIST',list.statusCode===200&&list.data?.success===true&&list.data.data.Pagination.Total===0&&list.data.data.Rows.length===0);
 // Solo tras confirmar la transición en BD se hace la prueba deliberada de repetición.
 const repeated=await call('DELIBERATE_REPEAT','POST',evidence.request.route,body);
 check('REPEAT_REJECTED_HTTP400_ALREADY_ACTIVE',repeated.statusCode===400&&repeated.data?.success===false&&repeated.data.errors?.some(e=>e.Code==='RADICACION_TOMAR_PENDIENTE_ALREADY_ACTIVE'));
 const finalRows=readBatch(connection,queries),finalWf=readBatch(wfConnection,wfQueries);
 check('REJECTION_AND_READS_HAVE_NO_ADDITIONAL_DATABASE_EFFECTS',JSON.stringify(after)===JSON.stringify(finalRows)&&JSON.stringify(wfAfter)===JSON.stringify(finalWf));
 evidence.status='passed';evidence.phase='complete';evidence.mutationOutcome={successfulTransitions:1,deliberateRejectedRepeat:1,sqlWritesByHarness:0,registrationPosts:0,finalState:0,pendingBefore,pendingAfter:pendingBefore-1,keptFor:'review_active_test_record'};
 journal.phase='verified_active_after_REAL11';journal.pendingAfter=pendingBefore-1;journal.deliberateRepeatStatus=repeated.statusCode;fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 evidence.observations=['Solo cambia el estado328 de1 a0; se conserva documento1050/radicado2600466700158 y tarea1140.','El body vacío demuestra resolución de tarea desde el vínculo persistido; WorkflowFueCreado:false y conteos Workflow estables.','La repetición es deliberada y posterior a la reconciliación; no hay reintentos automáticos ni SQL de escritura del arnés.','Queda activo el registro marcado como prueba. No certifica otra modalidad, provisión de tarea ausente, competencia concurrente ni interfaz React/IIS.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_TAKE_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-11 — Tomar el pendiente real de prueba','','Resultado: **'+evidence.status+'**.','','Radicado **2600466700158**, documento1050, estado328, tarea1140/ruta9. Login real empresa2/módulo12/aliasDA, Gestión141/radicador27. API completa Production en proceso propio.','','| Solicitud | HTTP | Duración |','|---|---|---|',...(evidence.requests||[]).map(r=>'| '+[r.name,r.http.status,r.http.durationMs+'ms'].join(' | ')+' |'),'','## Transición y contador','','```json',JSON.stringify({before:evidence.before,after:evidence.after,outcome:evidence.mutationOutcome},null,2),'```','','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo: '+(evidence.failureCode||'No')+'.','','No se crea otro radicado ni se escriben datos mediante SQL del arnés. Solo cambia estado1→0 del registro de prueba; se compara el resto de estados y vínculos antes/después. La segunda solicitud es una comprobación deliberada de rechazo tras reconciliar la primera transición, no un reintento automático. El registro de prueba queda activo para revisión.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,beforeState:evidence.before?.state?.estado,afterState:evidence.after?.state?.estado,pendingBefore:evidence.before?.pending,pendingAfter:evidence.after?.pending,requests:evidence.requests?.map(r=>({name:r.name,status:r.http.status})),failureCode:evidence.failureCode}));
 }
})();
