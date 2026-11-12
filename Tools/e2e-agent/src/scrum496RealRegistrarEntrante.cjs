'use strict';
// Novena prueba supervisada: una sola alta real por API local, con datos existentes y marcador visible de prueba.
if(process.env.RUN_SCRUM496_REAL_REGISTER!=='1')throw Error('SCRUM496_REAL_REGISTER_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'09-registro-entrante-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-09',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'POST',route:'/api/radicacion/registrar-entrante?tipoModuloRadicacion=1'},checks:[],databaseWritesByHarness:0,seededRows:0};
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
 const server=await startApi('scrum496-real-09','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
 const client=createHttpClient({probe:{timeoutMs:120000,disableKeepAlive:true}});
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


 check('EXPLICIT_REAL_REGISTRATION_WRITE_OPT_IN',process.env.RUN_SCRUM496_REAL_REGISTER_WRITE==='1');
 const journalPath=path.join(root,'.tmp/scrum496-real09-attempt.json');
 if(fs.existsSync(journalPath)){const old=JSON.parse(fs.readFileSync(journalPath,'utf8'));check('NO_BLIND_RETRY_AFTER_RECORDED_POST',old.postAttempted!==true);}
 const marker='PRUEBA SCRUM-496 REAL-09 '+new Date().toISOString().replace(/[:.]/g,'-');
 evidence.marker=marker;evidence.mutationPolicy={registrationPosts:0,sqlWritesByHarness:0,keepCreated:true,automaticRetries:false,existingRecordsEdited:false};
 const literal=value=>"'"+String(value).replace(/'/g,"''")+"'";
 const selectBody=['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla',
  "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600466700157'",
  'SELECT * FROM detalle_plantilla_radicado WHERE System_Plantilla_Radicado_id_Plantilla=67 ORDER BY id_detalle_plantilla_radicado',
  'SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,system_plantilla_radicado_id_plantilla,requiere_respuesta,util_tipo_modulo_envio,id_ruta,numero_dias_vence,ID_WF_FLUJOS_TRABAJO FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=1',
  "SELECT e.id_Dest_Ext,e.Nombre_Remitente,e.IDENTIFICACION FROM destinatario_externo e INNER JOIN RAD_GESTION r ON TRIM(e.IDENTIFICACION)=TRIM(r.IDENTIFICACION_REMITENTE) AND TRIM(e.Nombre_Remitente)=TRIM(r.Remitente_Cor) WHERE r.Consecutivo_Rad='2600466700157' ORDER BY e.id_Dest_Ext",
  'SELECT id_Remit_Dest_Int,Nombre_Remitente,Relacion_Workflow,Relacion_Id_Usuario_Radicacion,Areas_Dep_Radicacion_id_Areas_Dep FROM remit_dest_interno WHERE id_Remit_Dest_Int='+userId];
 evidence.phase='prepare_existing_real_entities';save();
 const entities=readBatch(connection,selectBody);
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(entities[0][0].BaseDeDatos));
 const active=entities[1].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_UNIQUE_67',active.length===1&&Number(active[0].id_Plantilla)===67&&Number(active[0].util_default_radicado)===1&&String(active[0].Nombre_Plantilla_Radicado).toUpperCase()==='RAD_GESTION');
 check('REFERENCE_DOCUMENT_AND_PROCEDURE_AVAILABLE',entities[2].length===1&&entities[4].length===1&&Number(entities[4][0].system_plantilla_radicado_id_plantilla)===67);
 check('REAL_SENDER_MATCHES_REFERENCE_NAME_AND_IDENTIFICATION_ONCE',entities[5].length===1&&Number(entities[5][0].id_Dest_Ext)>0);
 check('REAL_RECIPIENT_IS_AUTHENTICATED_MANAGEMENT_USER',entities[6].length===1&&Number(entities[6][0].id_Remit_Dest_Int)===userId);
 const reference=entities[2][0],details=entities[3],procedure=entities[4][0],sender=entities[5][0],recipient=entities[6][0];
 const wfAlias=claims.defaulaliaswf;
 check('REAL_WORKFLOW_ALIAS_AVAILABLE',typeof wfAlias==='string'&&!!connections['MySqlConnection_'+wfAlias]);
 const wfConnection=connections['MySqlConnection_'+wfAlias];assertLocal(wfConnection);
 const wfEntities=readBatch(wfConnection,[
  'SELECT u.idU_suario,u.Relacion_Gestion,u.Grupos_Workflow_Id_Grupo,u.Grupos_Workflow_Rutas_Workflow_id_Ruta,g.id_Actividad FROM usuario_workflow u INNER JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo WHERE u.Relacion_Gestion='+userId,
  'SELECT id_Ruta,Nombre_Ruta,Estado_Ruta FROM rutas_workflow WHERE id_Ruta='+Number(procedure.id_ruta)]);
 check('CANONICAL_WORKFLOW_ACTOR_AND_ACTIVE_ROUTE',wfEntities[0].length===1&&wfEntities[1].length===1&&Number(wfEntities[0][0].idU_suario)===Number(recipient.Relacion_Workflow)&&Number(wfEntities[1][0].Estado_Ruta)===1);
 const wfActor=wfEntities[0][0],route=wfEntities[1][0],routeTable='dat_adic_tar'+route.Nombre_Ruta;
 check('SAFE_REAL_WORKFLOW_TABLE',/^[A-Za-z0-9_]+$/.test(routeTable));
 check('ACTOR_GROUP_BELONGS_TO_PROCEDURE_ROUTE',Number(wfActor.Grupos_Workflow_Rutas_Workflow_id_Ruta)===Number(procedure.id_ruta));
 evidence.entities={environment:entities[0][0],templateId:67,procedureId:1,senderId:Number(sender.id_Dest_Ext),recipientManagementId:userId,ownerRadicadorId:owner,actorWorkflowId:Number(wfActor.idU_suario),actorGroupId:Number(wfActor.Grupos_Workflow_Id_Grupo),actorActivityId:Number(wfActor.id_Actividad),routeId:Number(route.id_Ruta),routeTable,senderSelection:'Coinciden identificación y nombre del registro de referencia; datos personales no registrados.',calendarLimitation:'Se conserva la fecha devuelta por la configuración actual; REAL-04.2 sobre festivos2026 sigue pendiente.'};
 evidence.http=[];
 async function readApi(name,method,apiRoute,data){
  const id='scrum496-real-09-'+name+'-'+crypto.randomBytes(6).toString('hex');
  const response=await client.request({method,url:server.baseUrl+apiRoute,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':id},data});
  evidence.http.push({name,method,route:apiRoute,status:response.statusCode,durationMs:response.durationMs,requestId:response.data?.meta?.RequestId||response.headers['x-correlation-id'],responseSha256:hash(JSON.stringify(response.data))});save();
  check(name+'_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true);
  return response;
 }
 evidence.phase='real_api_preparation';save();
 const defaultResponse=await readApi('DEFAULT','GET','/api/PlantillaRadicado/plantilla-default');
 check('DEFAULT_API_AGREES_WITH_DATABASE_67',defaultResponse.data.data.IdPlantillaRadicado===67);
 const structure=await readApi('STRUCTURE','GET','/api/PlantillaRadicado/listaPlantilla');
 const identityControl=structure.data.data.find(c=>String(c.name_campo).toUpperCase()==='IDENTIFICACION_REMITENTE');
 check('FIXED_DESTINATION_METADATA_AVAILABLE',identityControl?.validacionDinamicaDestino===true&&identityControl.idScriptOrigen===794&&identityControl.validacionDinamicaOrigen==='REMITENTE_COR');
 const assignment=await readApi('ASSIGN_IDENTITY','POST','/api/PlantillaRadicado/validacion-dinamica/asignar-campos',{idScript:794,campoRadicacion:'REMITENTE_COR',idPlantillaRadicacion:67,idRegistroValidacion:String(sender.id_Dest_Ext)});
 const ci=(o,k)=>o&&Object.keys(o).find(x=>x.toLowerCase()===k.toLowerCase());
 const val=(o,k)=>o?.[ci(o,k)];
 const identityAssignment=val(assignment.data.data,'campos')?.find(c=>String(val(c,'nombreCampo')).toUpperCase()==='IDENTIFICACION_REMITENTE');
 check('REAL_API_ASSIGNED_IDENTITY_MATCHES_SOURCE',identityAssignment&&String(val(identityAssignment,'valor')).trim()===String(sender.IDENTIFICACION).trim()&&val(identityAssignment,'soloLectura')===true);
 const due=await readApi('DUE_DATE','GET','/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1');
 const dueDate=due.data.data.FechaLimiteRespuesta;
 check('CONFIGURED_DATE_AVAILABLE',/^\d{4}-\d{2}-\d{2}$/.test(dueDate));
 const fields=details.filter(d=>Number(d.Estado_Campo)===1&&!['CITARADICADO','FECHALIMITERESPUESTA'].includes(String(d.Campo_Plantilla).toUpperCase())).map(d=>({IdDetallePlantillaRadicado:Number(d.id_detalle_plantilla_radicado),NombreCampo:d.Campo_Plantilla,Valor:String(String(d.Campo_Plantilla).toUpperCase()==='IDENTIFICACION_REMITENTE'?val(identityAssignment,'valor'):(reference[d.Campo_Plantilla]??''))}));
 check('REQUIRED_DYNAMIC_FIELDS_PRESENT_WITH_REAL_VALUES',details.filter(d=>Number(d.Estado_Campo)===1&&Number(d.Campo_Obligatorio)===1).every(d=>fields.some(f=>f.NombreCampo===d.Campo_Plantilla&&f.Valor.trim().length>0)));
 check('NO_UNIQUE_FIELD_VALUES_COPIED',details.filter(d=>Number(d.Estado_Campo)===1).every(d=>!/UNICO/i.test(String(d.Comportamiento_Campo)+' '+String(d.TagSesion))));
 const request={tipoModuloRadicacion:1,ASUNTO:marker,Remitente:{Nombre:sender.Nombre_Remitente,id_Dest_Ext:Number(sender.id_Dest_Ext)},Destinatario:{Destinatario:recipient.Nombre_Remitente,id_Remit_Dest_Int:userId},Tipo_tramite:{Descripcion:procedure.Descripcion_Doc,tipo_doc_entrante:1},RE_flujo_trabajo:{NombreFlujo:'',id_tipo_flujo_workflow:0},TipoRadicado:{IdTipoRadicado:Number(reference.IdTipoRadicado),TipoRadicacion:reference.TipoRadicado},TipoPlantillaRadicado:{IdTipoPlantillaRdicado:1,TipoPlantillaRadicado:'NUEVO'},expedienteRelacionado:{idExpediente:0,Expediente:''},radicadoRelacionados:[],ANEXOS_COR:'SIN ANEXOS - PRUEBA SCRUM-496',FECHALIMITERESPUESTA:dueDate,numeroFolios:1,Campos:fields};
 check('REQUEST_REQUIRED_TYPE_AND_TEXT_AVAILABLE',request.TipoRadicado.IdTipoRadicado>0&&!!request.TipoRadicado.TipoRadicacion&&!!request.Remitente.Nombre&&!!request.Destinatario.Destinatario&&!!request.Tipo_tramite.Descripcion);
 evidence.requestPreview={route:evidence.request.route,body:{...request,Remitente:{Nombre:'[omitido]',id_Dest_Ext:request.Remitente.id_Dest_Ext},Destinatario:{Destinatario:'[omitido]',id_Remit_Dest_Int:userId},Campos:fields.map(f=>({...f,Valor:'[valor existente omitido]'}))},fullRequestSha256:hash(JSON.stringify(request)),personalValuesPersistedInEvidence:false};save();
 const snapshotQueries=[
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
  'SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION ORDER BY id_Radicado',
  'SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado,id_usuario_radicado,id_tarea_workflow,system_plantilla_radicado_id_Plantilla,tipo_plantilla_radicado,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado',
  'SELECT id_registro_general_radicado,System_Plantilla_Radicado_id_Plantilla,id_Radicado_plantilla,Consecutivo_Rad FROM ra_registro_general_radicacion ORDER BY id_registro_general_radicado',
  'SELECT ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_RUTA_WF,ID_TAREA_WF FROM ra_respuesta_radicado ORDER BY ID_RESPUESTA_RADICADO',
  'SELECT COUNT(*) AS Outgoing FROM RAD_GESTIONSALIENTE',
  'SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE ASUNTO='+literal(marker),
  'SELECT COUNT(*) AS Pending FROM ra_rad_estados_modulo_radicacion WHERE estado=1 AND id_usuario_radicado='+owner+' AND system_plantilla_radicado_id_Plantilla=67'];
 const wfSnapshotQueries=['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM INICIO_TAREAS_WORKFLOW ORDER BY id_Tarea'];
 evidence.phase='snapshot_before_one_registration';save();
 const before=readBatch(connection,snapshotQueries),wfBefore=readBatch(wfConnection,wfSnapshotQueries);
 check('NO_EXISTING_MARKED_TEST_DOCUMENT',before[6].length===0);
 check('ONE_GLOBAL_SEQUENCE_ROW',before[0].length===1);
 check('NO_OTHER_OWN_ACTIVE_BEFORE_REGISTRATION',before[2].filter(s=>Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67&&Number(s.estado)===0).length===0);
 evidence.before={sequence:before[0],documents:before[1].length,states:before[2].length,general:before[3].length,responses:before[4].length,outgoing:Number(before[5][0].Outgoing),pending:Number(before[7][0].Pending),workflowTasks:wfBefore[0].length};
 const journal={issueKey:'SCRUM-496',case:'REAL-09',marker,report:path.relative(root,output),requestSha256:evidence.requestPreview.fullRequestSha256,postAttempted:true,recordedAtUtc:new Date().toISOString(),state:'one_post_attempt_started'};
 fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 evidence.mutationPolicy.registrationPosts=1;evidence.phase='single_registration_post';save();
 const requestId='scrum496-real-09-register-'+crypto.randomBytes(8).toString('hex');
 const response=await client.request({method:'POST',url:server.baseUrl+evidence.request.route,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':requestId},data:request});
 const data=response.data?.data;
 evidence.registration={httpStatus:response.statusCode,durationMs:response.durationMs,requestId:response.data?.meta?.RequestId||response.headers['x-correlation-id'],responseSha256:hash(JSON.stringify(response.data)),bodyProjection:{success:response.data?.success,message:response.data?.success===true?'[éxito registrado]':'[error: ver códigos]',data:data?{ConsecutivoRadicado:data.ConsecutivoRadicado,ReturnRegistraRadicacion:data.ReturnRegistraRadicacion,EstadoAsignacion:data.EstadoAsignacion,PlantillaId:data.PlantillaId,TipoPlantillaId:data.TipoPlantillaId,EstadoActual:data.EstadoActual,IdTareaWorkflow:data.IdTareaWorkflow,IdRutaWorkflow:data.IdRutaWorkflow,RequiereGestionDocumental:data.RequiereGestionDocumental,DestinoPostRegistro:data.DestinoPostRegistro}:null,errors:response.data?.errors?.map(e=>({Code:e.Code,Type:e.Type,Field:e.Field,Message:safeBody(e.UserMessage??e.Message)})),meta:safeBody(response.data?.meta)}};save();
 evidence.phase='reconcile_persistence_after_single_post';save();
 const after=readBatch(connection,snapshotQueries),wfAfter=readBatch(wfConnection,wfSnapshotQueries);
 evidence.after={sequence:after[0],documents:after[1].length,states:after[2].length,general:after[3].length,responses:after[4].length,outgoing:Number(after[5][0].Outgoing),pending:Number(after[7][0].Pending),workflowTasks:wfAfter[0].length,markedDocuments:after[6]};
 journal.state=response.statusCode===200&&response.data?.success===true?'registration_response_received':'failed_response_persistence_reconciled';journal.markedDocuments=after[6];journal.httpStatus=response.statusCode;fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 check('REGISTRATION_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true);
 check('REGISTRATION_REQUEST_CORRELATED',evidence.registration.requestId===requestId);
 const ids=data.ReturnRegistraRadicacion,consecutive=String(data.ConsecutivoRadicado);
 check('CREATED_IDENTITIES_POSITIVE',Number(ids?.IdRadicado)>0&&Number(ids?.IdEstadoRadicado)>0&&/^\d+$/.test(consecutive)&&ids.ConsecutivoRadicado===consecutive);
 evidence.created={idRadicado:Number(ids.IdRadicado),idEstadoRadicado:Number(ids.IdEstadoRadicado),consecutivoRadicado:consecutive,marker};save();
 check('EXACTLY_ONE_NEW_INCOMING_DOCUMENT',after[1].length===before[1].length+1&&after[6].length===1&&Number(after[6][0].id_Radicado)===evidence.created.idRadicado);
 check('GLOBAL_SEQUENCES_INCREMENTED_ONCE',Number(after[0][0].Consecutivo_Rad)===Number(before[0][0].Consecutivo_Rad)+1&&Number(after[0][0].Consecutivo_CodBarra)===Number(before[0][0].Consecutivo_CodBarra)+1);
 check('ONE_STATE_GENERAL_AND_RESPONSE_INSERTED',after[2].length===before[2].length+1&&after[3].length===before[3].length+1&&after[4].length===before[4].length+1);
 check('NO_OUTGOING_DOCUMENT_OR_PENDING_COUNT_CHANGE',Number(after[5][0].Outgoing)===Number(before[5][0].Outgoing)&&Number(after[7][0].Pending)===Number(before[7][0].Pending));
 const state=after[2].find(s=>Number(s.id_estado_radicado)===evidence.created.idEstadoRadicado);
 evidence.created.state=state;
 check('NEW_STATE_HAS_OWN_DOCUMENT_TEMPLATE_AND_ZERO',state&&Number(state.id_radicado)===evidence.created.idRadicado&&state.consecutivo_radicado===consecutive&&Number(state.estado)===0&&Number(state.id_usuario_radicado)===owner&&Number(state.system_plantilla_radicado_id_Plantilla)===67&&Number(state.tipo_doc_entrante_id_Tipo_Doc_Entrante)===1);
 check('EXISTING_STATE_METADATA_UNCHANGED',JSON.stringify(after[2].filter(s=>Number(s.id_estado_radicado)!==evidence.created.idEstadoRadicado))===JSON.stringify(before[2]));
 const taskId=Number(state.id_tarea_workflow);evidence.created.idTareaWorkflow=taskId;
 check('ONE_WORKFLOW_TASK_CREATED_AND_LINKED',taskId>0&&wfAfter[0].length===wfBefore[0].length+1&&wfAfter[0].some(t=>Number(t.id_Tarea)===taskId&&Number(t.Rutas_Workflow_id_Ruta)===Number(route.id_Ruta)));
 const stored=readBatch(connection,[
  'SELECT id_Radicado,System_Plantilla_Radicado_id_Plantilla,Destinatario_Externo_id_Dest_Ext,Remit_Dest_Interno_id_Remit_Dest_Int,Usuario_Radicador_id_usuario,Consecutivo_Rad,IDENTIFICACION_REMITENTE,ASUNTO,FECHALIMITERESPUESTA FROM RAD_GESTION WHERE id_Radicado='+evidence.created.idRadicado,
  'SELECT id_Radicado,Consecutivo_Rad,Destinatario_Externo_id_Dest_Ext,IDENTIFICACION_REMITENTE FROM RAD_GESTION WHERE id_Radicado=1049',
  'SELECT ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_RUTA_WF,ID_TAREA_WF,codigo_dest_externo FROM ra_respuesta_radicado WHERE RADICADO='+literal(consecutive)]);
 // Contrato físico legado documentado en RegistroPlantillaBuilder: los nombres no representan el papel funcional.
 check('STORED_SENDER_ID_AND_IDENTIFICATION_MATCH_EXISTING_SOURCE',stored[0].length===1&&Number(stored[0][0].Remit_Dest_Interno_id_Remit_Dest_Int)===Number(sender.id_Dest_Ext)&&String(stored[0][0].IDENTIFICACION_REMITENTE).trim()===String(sender.IDENTIFICACION).trim());
 check('STORED_RECIPIENT_OWNER_AND_REQUEST_VALUES',Number(stored[0][0].Destinatario_Externo_id_Dest_Ext)===userId&&Number(stored[0][0].Usuario_Radicador_id_usuario)===owner&&stored[0][0].ASUNTO===marker&&String(stored[0][0].FECHALIMITERESPUESTA).slice(0,10)===dueDate);
 check('HISTORICAL_REFERENCE_NOT_REPAIRED_OR_MODIFIED',stored[1].length===1&&Number(stored[1][0].Destinatario_Externo_id_Dest_Ext)===Number(reference.Destinatario_Externo_id_Dest_Ext)&&String(stored[1][0].IDENTIFICACION_REMITENTE)===String(reference.IDENTIFICACION_REMITENTE));
 check('RESPONSE_REQUEST_LINKS_SAME_TASK_ROUTE_AND_SENDER',stored[2].length===1&&Number(stored[2][0].ID_TAREA_WF)===taskId&&Number(stored[2][0].ID_RUTA_WF)===Number(route.id_Ruta)&&Number(stored[2][0].codigo_dest_externo)===Number(sender.id_Dest_Ext));
 const wfStored=readBatch(wfConnection,[
  'SELECT Id_Usuario,Id_Actividad,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea='+taskId,
  'SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA FROM '+routeTable+' WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA='+taskId]);
 evidence.created.workflowState=wfStored[0];evidence.created.workflowDataRows=wfStored[1].length;
 check('WORKFLOW_ACTOR_OWNS_TASK_AND_ROUTE_DATA_EXISTS',wfStored[0].some(s=>Number(s.Id_Usuario)===Number(wfActor.idU_suario)&&Number(s.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta)===Number(route.id_Ruta))&&wfStored[1].length===1);
 const activeResponse=await readApi('ACTIVE_AFTER_REGISTER','GET','/api/radicacion/pendientes/estado-activo');
 const activeData=activeResponse.data.data,context=activeData.ContextoDocumental;
 evidence.activeAfter={TieneActivoEstado0:activeData.TieneActivoEstado0,IdEstadoRadicado:activeData.IdEstadoRadicado,IdRadicado:activeData.IdRadicado,ConsecutivoRadicado:activeData.ConsecutivoRadicado,IdTareaWorkflow:activeData.IdTareaWorkflow,IdRutaWorkflow:activeData.IdRutaWorkflow,PlantillaId:activeData.PlantillaId,TipoPlantillaId:activeData.TipoPlantillaId,EstadoActual:activeData.EstadoActual,DestinoPostRegistro:activeData.DestinoPostRegistro,ContextoDocumental:context?{IdTipoTramite:context.IdTipoTramite,TipoPlantillaTramite:context.TipoPlantillaTramite,IdRutaWorkflow:context.IdRutaWorkflow,IdRutaWorkflowConfigurada:context.IdRutaWorkflowConfigurada}:null};
 check('REAL_ACTIVE_API_RETURNS_CREATED_DOCUMENT',activeData.TieneActivoEstado0===true&&Number(activeData.IdEstadoRadicado)===evidence.created.idEstadoRadicado&&Number(activeData.IdRadicado)===evidence.created.idRadicado&&activeData.ConsecutivoRadicado===consecutive&&activeData.PlantillaId===67&&activeData.EstadoActual===0);
 check('REAL_ACTIVE_CONTEXT_CONCRETE_PROCEDURE_AND_EFFECTIVE_ROUTE',Number(activeData.IdTareaWorkflow)===taskId&&activeData.IdRutaWorkflow===Number(route.id_Ruta)&&Number(context?.IdTipoTramite)===1&&context.IdRutaWorkflow===Number(route.id_Ruta)&&context.TipoPlantillaTramite==='RADICACION ENTRANTE'&&activeData.DestinoPostRegistro==='documentos');
 evidence.status='passed';evidence.phase='complete';journal.state='verified_created_keep_for_REAL10_11';journal.created=evidence.created;fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 evidence.observations=['Una sola alta por API con JWT real y entidades existentes; ningún SQL de escritura del arnés, sin reintentos ni limpieza automática.','El asunto está marcado como PRUEBA SCRUM-496 REAL-09. Se conserva el documento/estado/tarea para REAL-10 y REAL-11.','El ID de remitente se tomó del catálogo existente; la identificación vino de asignar-campos real y se contrastó con BD sin registrar su valor.','La fecha límite usa configuración actual; no cierra el hallazgo de festivos2026. No certifica navegador ni despliegue IIS.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_REGISTER_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-09 — Registro entrante sobre datos existentes','','Resultado: **'+evidence.status+'**.','','Marcador: **'+(evidence.marker||'no generado')+'**.','','POST '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso propio.','','## Entidades existentes (sin textos personales)','','```json',JSON.stringify(evidence.entities??null,null,2),'```','','## Resultado del registro','','```json',JSON.stringify(evidence.registration??null,null,2),'```','','## Creado y conservado','','```json',JSON.stringify(evidence.created??null,null,2),'```','','## Persistencia antes y después','','```json',JSON.stringify({before:evidence.before,after:evidence.after},null,2),'```','','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo: '+(evidence.failureCode||'No')+'.','','El arnés no escribe SQL, no reintenta el alta ni borra el registro. Una sola solicitud puede persistir un documento y tarea; el journal de intento obliga a reconciliar antes de otra ejecución. No se registran nombres/identificaciones del remitente ni se modifican registros previos. La fecha sigue condicionada al calendario2026 pendiente.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,httpStatus:evidence.registration?.httpStatus,created:evidence.created,posts:evidence.mutationPolicy?.registrationPosts,failureCode:evidence.failureCode}));
 }
})();
