'use strict';
// Quinta prueba supervisada: estado activo propio con datos existentes; login real y GET de consulta.
if(process.env.RUN_SCRUM496_REAL_ACTIVE!=='1')throw Error('SCRUM496_REAL_ACTIVE_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'05-estado-activo-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-05',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/radicacion/pendientes/estado-activo'},checks:[],databaseWritesByHarness:0,seededRows:0};
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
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
 const server=await startApi('scrum496-real-05','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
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
 const queries=['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado,util_estado_pendiente_rad FROM system_plantilla_radicado ORDER BY id_Plantilla',actorSql,
  'SELECT id_estado_radicado,id_radicado,consecutivo_radicado,id_tarea_workflow,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla,tipo_plantilla_radicado,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado='+owner+' AND system_plantilla_radicado_id_Plantilla=67 ORDER BY id_estado_radicado ASC',
  "SELECT id_estado_radicado,id_radicado,consecutivo_radicado,id_tarea_workflow,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600466700157' ORDER BY id_estado_radicado",
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado','SELECT COUNT(*) AS Documentos FROM RAD_GESTION','SELECT COUNT(*) AS Estados FROM ra_rad_estados_modulo_radicacion',
  'SELECT COUNT(*) AS OtherOwnerActive FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado<>'+owner+' AND system_plantilla_radicado_id_Plantilla=67'];
 evidence.phase='read_existing_owner_active_states';save();
 const before=readBatch(connection,queries);
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 const activeTemplates=before[1].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_STILL_UNIQUE_67',activeTemplates.length===1&&Number(activeTemplates[0].id_Plantilla)===67&&Number(activeTemplates[0].util_default_radicado)===1&&String(activeTemplates[0].Nombre_Plantilla_Radicado).toUpperCase()==='RAD_GESTION');
 const expected=before[3].reduce((max,row)=>!max||Number(row.id_estado_radicado)>Number(max.id_estado_radicado)?row:max,null);
 evidence.database={environment:before[0][0],queries,ownerActor:actorRows[0],ownActiveStates:before[3],referenceDocumentStates:before[4],otherOwnerActiveCount:Number(before[8][0].OtherOwnerActive),before:{sequence:before[5],documents:Number(before[6][0].Documentos),states:Number(before[7][0].Estados)}};
 evidence.expected={branch:expected?'existing_own_active':'no_own_active',selectedState:expected,activeCount:before[3].length,rule:'Propietario autenticado, plantilla67 y estado0; si hay varios se conserva el contrato previo de mayor ID y advertencia.'};
 evidence.sourceHashes={};
 for(const [name,file] of [['DocuArchi.Api','Controllers/Radicacion/Tramite/RadicacionPendientesController.cs'],['MiApp.Services','Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs'],['MiApp.Services','Service/Radicacion/Tramite/ContextoDocumentalRadicacionMapper.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs'],['MiApp.Repository','Repositorio/GestorDocumental/usuario/RemitDestInternoR.cs'],['MiApp.Repository','Repositorio/Workflow/RutaTrabajo/WorkflowRouteLookupRepository.cs'],['MiApp.DTOs','DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs']])evidence.sourceHashes[name+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',name,file)));
 evidence.requests=[];
 function project(body){
  if(!body||typeof body!=='object')return null;
  const data=body.data,context=data?.ContextoDocumental;
  const pick=(value,keys)=>value?Object.fromEntries(keys.filter(k=>k in value).map(k=>[k,value[k]])):null;
  return {success:body.success,message:body.message==='OK'?'OK':'[omitido]',data:pick(data,['TieneActivoEstado0','IdEstadoRadicado','IdRadicado','ConsecutivoRadicado','IdTareaWorkflow','IdRutaWorkflow','EstadoActual','PlantillaId','TipoPlantillaId','RequiereGestionDocumental','TieneTramiteDocumentalActivoEstado0','DestinoPostRegistro']),contextoDocumental:pick(context,['IdGabinete','IdTipoTramite','TipoPlantillaTramite','UtilEstadoPendienteRad','IdRutaWorkflow','IdRutaWorkflowConfigurada']),textPresence:data?{Remitente:!!data.Remitente,Tramite:!!data.Tramite}:null,meta:safeBody(body.meta),errors:body.errors?.map(e=>({Code:e.Code,Field:/^[A-Za-z0-9_.]+$/.test(e.Field||'')?e.Field:null}))};
 }
 async function call(name,authenticated){
  evidence.phase='request_'+name;save();
  const requestId='scrum496-real-05-'+name+'-'+crypto.randomBytes(6).toString('hex');
  const headers={Accept:'application/json','X-Correlation-ID':requestId};if(authenticated)headers.Authorization='Bearer '+auth.token;
  const response=await client.request({method:'GET',url:server.baseUrl+evidence.request.route,headers});
  const received=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  evidence.requests.push({name,authenticated,http:{status:response.statusCode,durationMs:response.durationMs,requestId:received,responseSha256:hash(JSON.stringify(response.data)),bodyProjection:project(response.data)}});save();
  if(authenticated)check(name+'_REQUEST_CORRELATED',received===requestId);
  else evidence.authorizationProbeScope={expectedStatus:401,correlationObserved:received??null,limitation:'El rechazo global de autorización no ejecuta el filtro MVC FiltroDiagnosticoSeleccionPlantilla. Solo se exige correlación en las respuestas autenticadas del componente; no se certifica la correlación de rechazos globales401.'};
  return response;
 }
 const anonymous=await call('unauthenticated',false);
 check('AUTHORIZATION_REQUIRED_HTTP401',anonymous.statusCode===401);
 const response=await call('real_authenticated_owner',true),data=response.data?.data;
 check('ACTIVE_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true&&response.data.message==='OK');
 check('ACTIVE_DTO_BOOL_AND_DESTINATION_CONTRACT',data&&typeof data.TieneActivoEstado0==='boolean'&&typeof data.RequiereGestionDocumental==='boolean'&&typeof data.TieneTramiteDocumentalActivoEstado0==='boolean'&&typeof data.DestinoPostRegistro==='string');
 let contextSql=null,contextBefore=null,wfConnection=null,wfQueries=null,wfBefore=null;
 if(expected){
  check('ACTIVE_FLAG_AND_STATE_ZERO',data.TieneActivoEstado0===true&&data.EstadoActual===0);
  check('STATE_DOCUMENT_CONSECUTIVE_MATCH_DATABASE',Number(data.IdEstadoRadicado)===Number(expected.id_estado_radicado)&&Number(data.IdRadicado)===Number(expected.id_radicado)&&data.ConsecutivoRadicado===expected.consecutivo_radicado);
  check('ACTIVE_OWNER_AND_TEMPLATE_ISOLATED',Number(expected.id_usuario_radicado)===owner&&data.PlantillaId===67&&Number(data.TipoPlantillaId)===Number(expected.tipo_plantilla_radicado));
  check('WORKFLOW_TASK_ID_FROM_STATE',Number(data.IdTareaWorkflow)===Number(expected.id_tarea_workflow||0));
  check('DOCUMENTAL_REENTRY_FLAGS',data.RequiereGestionDocumental===true&&data.TieneTramiteDocumentalActivoEstado0===true&&data.DestinoPostRegistro==='documentos');
  contextSql='SELECT s.remitente,t.Descripcion_Doc,t.id_gabinete,t.nombre_gabinete_workflow,COALESCE(t.nombre_tramite,t.Descripcion_Doc) AS nombre_tramite,t.id_ruta FROM ra_rad_estados_modulo_radicacion s LEFT JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=s.tipo_doc_entrante_id_Tipo_Doc_Entrante WHERE s.id_estado_radicado='+Number(expected.id_estado_radicado);
  const contextRows=readBatch(connection,[contextSql])[0];check('REAL_CONTEXT_ROW_AVAILABLE',contextRows.length===1);contextBefore=contextRows[0];
  const context=data.ContextoDocumental;
  check('DOCUMENTAL_CONTEXT_PRESENT',context&&typeof context==='object');
  check('CONCRETE_PROCEDURE_ID_FROM_STATE',Number(context.IdTipoTramite)===Number(expected.tipo_doc_entrante_id_Tipo_Doc_Entrante));
  const direction=Number(expected.tipo_plantilla_radicado)===1?'RADICACION ENTRANTE':Number(expected.tipo_plantilla_radicado)===2?'RADICACION SALIENTE':null;
  check('DIRECTION_FROM_PERSISTED_STATE',context.TipoPlantillaTramite===direction);
  check('CABINET_ID_AND_NAME_FROM_CATALOG',context.IdGabinete==contextBefore.id_gabinete&&context.NombreGabinete==contextBefore.nombre_gabinete_workflow);
  check('PROCEDURE_AND_SENDER_TEXT_MATCH_WITHOUT_RECORDING_PERSONAL_DATA',data.Remitente==contextBefore.remitente&&data.Tramite==String(contextBefore.Descripcion_Doc??'')&&context.NombreTramite==contextBefore.nombre_tramite);
  check('CONFIGURED_ROUTE_FROM_PROCEDURE',context.IdRutaWorkflowConfigurada===(Number(contextBefore.id_ruta)>0?Number(contextBefore.id_ruta):null));
  check('PENDING_POLICY_FROM_TEMPLATE',context.UtilEstadoPendienteRad===(Number(activeTemplates[0].util_estado_pendiente_rad)===1));
  let effectiveRoute=null,metaStatus=before[3].length>1?'multiple-active-warning':'ok';
  if(Number(expected.id_tarea_workflow)>0){
   const wfAlias=claims.defaulaliaswf;
   if(!wfAlias){metaStatus='workflow-alias-unavailable';}
   else{
    check('WORKFLOW_ALIAS_CONNECTION_AVAILABLE',typeof wfAlias==='string'&&!!connections['MySqlConnection_'+wfAlias]);
    wfConnection=connections['MySqlConnection_'+wfAlias];assertLocal(wfConnection);
    wfQueries=['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor','SELECT ID_TAREA,Rutas_Workflow_id_Ruta FROM INICIO_TAREAS_WORKFLOW WHERE ID_TAREA='+Number(expected.id_tarea_workflow)];
    wfBefore=readBatch(wfConnection,wfQueries);
    effectiveRoute=Number(wfBefore[1][0]?.Rutas_Workflow_id_Ruta)>0?Number(wfBefore[1][0].Rutas_Workflow_id_Ruta):null;
    if(!effectiveRoute)metaStatus='workflow-route-unresolved';
    evidence.workflow={database:wfBefore[0][0],alias:wfAlias,queries:wfQueries,taskRouteRows:wfBefore[1]};
   }
  }
  check('EFFECTIVE_ROUTE_MATCHES_WORKFLOW_TASK',data.IdRutaWorkflow===effectiveRoute&&context.IdRutaWorkflow===effectiveRoute);
  check('META_STATUS_MATCHES_ACTUAL_SOURCE_STATE',response.data.meta?.Status===metaStatus);
  evidence.contextChecks={cabinetId:contextBefore.id_gabinete,configuredRoute:Number(contextBefore.id_ruta)>0?Number(contextBefore.id_ruta):null,effectiveRoute,metadataStatus:metaStatus,contextQuery:contextSql,freeTextValuesOmitted:true};
  if(metaStatus!=='ok')evidence.observedWarning=metaStatus;
 }else{
  check('NO_ACTIVE_FLAGS_MATCH_DATABASE',data.TieneActivoEstado0===false&&data.EstadoActual===null&&data.RequiereGestionDocumental===false&&data.TieneTramiteDocumentalActivoEstado0===false&&data.DestinoPostRegistro==='resumen'&&data.ContextoDocumental===null);
  check('NO_INVENTED_IDENTITIES_WHEN_EMPTY',data.IdEstadoRadicado===null&&data.IdRadicado===null&&data.IdTareaWorkflow===null&&data.IdRutaWorkflow===null);
  check('NO_ACTIVE_META_STATUS_OK',response.data.meta?.Status==='ok');
 }
 const repeated=await call('repeat_read_only',true);
 check('REPEATED_READ_HTTP200_SUCCESS',repeated.statusCode===200&&repeated.data?.success===true);
 check('REPEATED_READ_SAME_COMPLETE_DTO',JSON.stringify(repeated.data.data)===JSON.stringify(data));
 evidence.phase='verify_read_only_persistence';save();
 const after=readBatch(connection,queries);
 evidence.database.after={sequence:after[5],documents:Number(after[6][0].Documentos),states:Number(after[7][0].Estados)};
 check('TEMPLATE_AND_ACTOR_CONFIGURATION_UNCHANGED',JSON.stringify(before.slice(1,3))===JSON.stringify(after.slice(1,3)));
 check('OWN_ACTIVE_AND_REFERENCE_DOCUMENT_STATES_UNCHANGED',JSON.stringify(before.slice(3,5))===JSON.stringify(after.slice(3,5)));
 check('SEQUENCES_UNCHANGED',JSON.stringify(before[5])===JSON.stringify(after[5]));
 check('DOCUMENT_STATE_AND_FOREIGN_OWNER_COUNTS_UNCHANGED',JSON.stringify(before.slice(6))===JSON.stringify(after.slice(6)));
 if(contextSql)check('DOCUMENTAL_CONTEXT_UNCHANGED',JSON.stringify(readBatch(connection,[contextSql])[0][0])===JSON.stringify(contextBefore));
 if(wfQueries)check('WORKFLOW_TASK_ROUTE_UNCHANGED',JSON.stringify(readBatch(wfConnection,wfQueries))===JSON.stringify(wfBefore));
 evidence.status=expected?'passed':'partial_no_existing_own_active';evidence.technicalChecksStatus='passed';evidence.phase='complete';
 evidence.observations=['Login real; no se fabrican JWT, actores ni estados. Se compara con la relación del actor y la selección persistida por propietario/plantilla/estado.','Remitente y nombres libres se contrastan en memoria pero se omiten del reporte; se conserva el hash de la respuesta completa.','GET y repetición no cambian estados/documentos/consecutivos ni ruta Workflow; el login conserva sus efectos ordinarios.','El registro del usuario puede diferir del radicado de referencia si ese ya no está activo o no es suyo; no se suplanta propietario.','No acredita interfaz React ni despliegue IIS. Una rama no encontrada en datos reales no se presenta como ejecutada.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_ACTIVE_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const active=evidence.requests?.find(r=>r.name==='real_authenticated_owner')?.http.bodyProjection;
  const md=['# REAL-05 — Estado activo con datos existentes','','Resultado: **'+evidence.status+'**.','','GET '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso local propio.','','Usuario Gestión: '+(evidence.auth?.userManagementId??'no resuelto')+'; radicador relacionado: '+(evidence.auth?.relatedRadicadorId??'no resuelto')+'.','','| Solicitud | HTTP | Duración |','|---|---|---|',...(evidence.requests||[]).map(r=>'| '+[r.name,r.http.status,r.http.durationMs+'ms'].join(' | ')+' |'),'','## Resultado de negocio (sin nombres personales)','','```json',JSON.stringify(active??null,null,2),'```','','Activos propios encontrados en BD: '+(evidence.expected?.activeCount??'no leído')+'. Otros propietarios con estado0: '+(evidence.database?.otherOwnerActiveCount??'no leído')+'.','','Advertencia observada: '+(evidence.observedWarning||'Ninguna')+'.','','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo de ejecución: '+(evidence.failureCode||'No')+'.','','El GET no autoriza transición: configuración, identidad, estados, consecutivos, conteos y ruta se contrastan antes/después. El arnés no hace SQL de escritura ni crea fixtures. No certifica IIS ni la interfaz React.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,branch:evidence.expected?.branch,active:active?.data,warning:evidence.observedWarning,failureCode:evidence.failureCode}));
 }
})();
