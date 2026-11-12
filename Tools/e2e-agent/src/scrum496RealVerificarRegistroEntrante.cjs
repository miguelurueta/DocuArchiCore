'use strict';
// Continuación REAL-09: verifica en solo lectura el registro ya creado; no contiene llamada de alta.
if(process.env.RUN_SCRUM496_REAL_REGISTER_VERIFY!=='1')throw Error('SCRUM496_REAL_REGISTER_VERIFY_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'09-verificacion-registro-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-09-VERIFY',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/radicacion/pendientes/estado-activo'},checks:[],databaseWritesByHarness:0,seededRows:0};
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
 const server=await startApi('scrum496-real-09-verify','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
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


 const folderRelative=path.relative(root,folder),initialName='09-registro-entrante-2026-11-12T15-54-43-141Z.json';
 const initial=JSON.parse(fs.readFileSync(path.join(folder,initialName),'utf8'));
 check('ONE_INITIAL_REGISTRATION_HTTP200_WITH_CREATED_IDENTITIES',initial.registration.httpStatus===200&&initial.registration.bodyProjection.success===true&&initial.mutationPolicy.registrationPosts===1&&initial.created.idRadicado===1050&&initial.created.idEstadoRadicado===328);
 check('INITIAL_HARNESS_SOURCE_PRESERVED',initial.harness.sha256===hash(fs.readFileSync(path.join(folder,'Fuentes/REAL-09-arnes-inicial.cjs'))));
 const journalPath=path.join(root,'.tmp/scrum496-real09-attempt.json'),journal=JSON.parse(fs.readFileSync(journalPath,'utf8'));
 check('JOURNAL_PREVENTS_ANOTHER_POST',journal.postAttempted===true&&journal.marker===initial.marker&&journal.markedDocuments.length===1);
 evidence.initialEvidence={path:path.join(folderRelative,initialName),sha256:hash(fs.readFileSync(path.join(folder,initialName))),status:initial.status,scopeCorrection:'El arnés interpretó como remitente una columna física que históricamente guarda al destinatario interno. Se corrige la expectativa; no se cambia producción ni se repite el alta.'};
 evidence.created={...initial.created};
 const wfAlias=claims.defaulaliaswf;
 check('REAL_WORKFLOW_ALIAS_AVAILABLE',typeof wfAlias==='string'&&!!connections['MySqlConnection_'+wfAlias]);
 const wfConnection=connections['MySqlConnection_'+wfAlias];assertLocal(wfConnection);
 const queries=[
  "SELECT r.id_Radicado,r.Consecutivo_Rad,r.System_Plantilla_Radicado_id_Plantilla,r.Remit_Dest_Interno_id_Remit_Dest_Int AS ExternalSenderId,r.Destinatario_Externo_id_Dest_Ext AS InternalRecipientId,r.Usuario_Radicador_id_usuario,r.FECHALIMITERESPUESTA,CASE WHEN e.id_Dest_Ext IS NOT NULL THEN 1 ELSE 0 END AS SenderExists,CASE WHEN m.id_Remit_Dest_Int IS NOT NULL THEN 1 ELSE 0 END AS RecipientExists,CASE WHEN BINARY TRIM(COALESCE(r.IDENTIFICACION_REMITENTE,''))=BINARY TRIM(COALESCE(e.IDENTIFICACION,'')) AND LENGTH(TRIM(COALESCE(e.IDENTIFICACION,'')))>0 THEN 1 ELSE 0 END AS IdentityMatchesSender,CASE WHEN BINARY TRIM(COALESCE(r.Remitente_Cor,''))=BINARY TRIM(COALESCE(e.Nombre_Remitente,'')) THEN 1 ELSE 0 END AS NameMatchesSender FROM RAD_GESTION r LEFT JOIN destinatario_externo e ON e.id_Dest_Ext=r.Remit_Dest_Interno_id_Remit_Dest_Int LEFT JOIN remit_dest_interno m ON m.id_Remit_Dest_Int=r.Destinatario_Externo_id_Dest_Ext WHERE r.id_Radicado IN (1049,1050) ORDER BY r.id_Radicado",
  'SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado,id_usuario_radicado,id_tarea_workflow,system_plantilla_radicado_id_Plantilla,tipo_plantilla_radicado,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado IN (327,328) ORDER BY id_estado_radicado',
  'SELECT id_registro_general_radicado,System_Plantilla_Radicado_id_Plantilla,id_Radicado_plantilla,Nombre_plantilla_radicado,Consecutivo_Rad,Consecutivo_CodBarra FROM ra_registro_general_radicacion WHERE System_Plantilla_Radicado_id_Plantilla=67 AND id_Radicado_plantilla=1050',
  "SELECT ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_RUTA_WF,ID_TAREA_WF,codigo_dest_externo FROM ra_respuesta_radicado WHERE RADICADO='2600466700158'",
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
  'SELECT COUNT(*) AS Documents FROM RAD_GESTION',
  'SELECT COUNT(*) AS States FROM ra_rad_estados_modulo_radicacion',
  'SELECT COUNT(*) AS Pending FROM ra_rad_estados_modulo_radicacion WHERE estado=1 AND id_usuario_radicado='+owner+' AND system_plantilla_radicado_id_Plantilla=67',
  "SELECT CASE WHEN BINARY TRIM(COALESCE(n.PLACA,''))=BINARY TRIM(COALESCE(r.PLACA,'')) THEN 1 ELSE 0 END AS PlacaMatches,CASE WHEN BINARY TRIM(COALESCE(n.MEDIORECEPCION,''))=BINARY TRIM(COALESCE(r.MEDIORECEPCION,'')) THEN 1 ELSE 0 END AS MedioMatches,CASE WHEN BINARY TRIM(COALESCE(n.GRUPOSOCIAL,''))=BINARY TRIM(COALESCE(r.GRUPOSOCIAL,'')) THEN 1 ELSE 0 END AS GrupoMatches,CASE WHEN BINARY TRIM(COALESCE(n.CODIGOCLIENTE,''))=BINARY TRIM(COALESCE(r.CODIGOCLIENTE,'')) THEN 1 ELSE 0 END AS CodigoMatches FROM RAD_GESTION n INNER JOIN RAD_GESTION r ON r.id_Radicado=1049 WHERE n.id_Radicado=1050"];
 const wfQueries=['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=1140',
  'SELECT Id_Usuario,Id_Actividad,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=1140',
  'SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA FROM dat_adic_tarCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=1140'];
 evidence.phase='read_created_records_correct_legacy_mapping';save();
 const before=readBatch(connection,queries),wfBefore=readBatch(wfConnection,wfQueries);
 evidence.database={queries,rows:before,workflowQueries:wfQueries,workflowRows:wfBefore};
 const oldDoc=before[0].find(r=>Number(r.id_Radicado)===1049),doc=before[0].find(r=>Number(r.id_Radicado)===1050),state=before[1].find(r=>Number(r.id_estado_radicado)===328);
 check('NEW_DOCUMENT_SENDER_AND_RECIPIENT_VALID_UNDER_LEGACY_MAPPING',doc&&Number(doc.ExternalSenderId)===7&&Number(doc.InternalRecipientId)===userId&&Number(doc.SenderExists)===1&&Number(doc.RecipientExists)===1);
 check('NEW_DOCUMENT_IDENTITY_AND_NAME_MATCH_REAL_SENDER',Number(doc.IdentityMatchesSender)===1&&Number(doc.NameMatchesSender)===1);
 check('HISTORICAL_REFERENCE_HAS_VALID_SENDER_AND_RECIPIENT',oldDoc&&Number(oldDoc.ExternalSenderId)===7&&Number(oldDoc.InternalRecipientId)===136&&Number(oldDoc.SenderExists)===1&&Number(oldDoc.RecipientExists)===1&&Number(oldDoc.IdentityMatchesSender)===1&&Number(oldDoc.NameMatchesSender)===1);
 check('NEW_DOCUMENT_OWNER_TEMPLATE_AND_DATE_MATCH_REQUEST',Number(doc.Usuario_Radicador_id_usuario)===owner&&Number(doc.System_Plantilla_Radicado_id_Plantilla)===67&&String(doc.FECHALIMITERESPUESTA).slice(0,10)===initial.requestPreview.body.FECHALIMITERESPUESTA);
 check('NEW_DYNAMIC_VALUES_MATCH_SELECTED_REAL_INPUT',before[8].length===1&&Object.values(before[8][0]).every(v=>Number(v)===1));
 check('NEW_STATE_MATCHES_DOCUMENT_OWNER_AND_ACTIVE_ZERO',state&&Number(state.id_radicado)===1050&&state.consecutivo_radicado==='2600466700158'&&Number(state.estado)===0&&Number(state.id_usuario_radicado)===owner&&Number(state.system_plantilla_radicado_id_Plantilla)===67&&Number(state.id_tarea_workflow)===1140);
 check('GENERAL_RECORD_MATCHES_SAME_DOCUMENT_TEMPLATE_AND_NUMBER',before[2].length===1&&Number(before[2][0].id_Radicado_plantilla)===1050&&before[2][0].Consecutivo_Rad==='2600466700158'&&String(before[2][0].Nombre_plantilla_radicado).toUpperCase()==='RAD_GESTION');
 check('RESPONSE_LINK_MATCHES_SENDER_RECIPIENT_TASK_AND_ROUTE',before[3].length===1&&Number(before[3][0].codigo_dest_externo)===7&&Number(before[3][0].ID_REMIT_DEST_INT)===userId&&Number(before[3][0].ID_TAREA_WF)===1140&&Number(before[3][0].ID_RUTA_WF)===9);
 check('COUNTERS_AND_COUNTS_CONFIRM_ONE_ORIGINAL_REGISTRATION',Number(before[4][0].Consecutivo_Rad)===158&&Number(before[4][0].Consecutivo_CodBarra)===158&&Number(before[5][0].Documents)===942&&Number(before[6][0].States)===308&&Number(before[7][0].Pending)===131);
 check('WORKFLOW_TASK_ROUTE_EXISTS_ONCE',wfBefore[0].length===1&&Number(wfBefore[0][0].Rutas_Workflow_id_Ruta)===9&&wfBefore[2].length===1);
 check('WORKFLOW_ACTOR_AND_ACTIVITY_MATCH_CANONICAL_RELATION',wfBefore[1].some(s=>Number(s.Id_Usuario)===137&&Number(s.Id_Actividad)===91&&Number(s.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta)===9));
 const builderPath='Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs',repo=path.resolve(root,'../MiApp.Repository');
 const current=fs.readFileSync(path.join(repo,builderPath),'utf8');
 const baseline=git(repo,'show','f828ad0e0e69bd16c65c06c23366891d1910ba58:'+builderPath);
 check('PHYSICAL_MAPPING_PREEXISTS_SCRUM496',current.replace(/\r\n/g,'\n').trim()===baseline.replace(/\r\n/g,'\n').trim());
 check('SOURCE_EXPLICITLY_PRESERVES_LEGACY_MAPPING',current.includes('AddColumn("Destinatario_Externo_id_Dest_Ext", values.RemitDestInternoId)')&&current.includes('AddColumn("Remit_Dest_Interno_id_Remit_Dest_Int", values.DestinatarioExternoId)'));
 evidence.mappingReview={path:'../MiApp.Repository/'+builderPath,sha256:hash(fs.readFileSync(path.join(repo,builderPath))),baseCommit:'f828ad0e0e69bd16c65c06c23366891d1910ba58',unchangedSinceBase:true,physicalToFunctional:{Destinatario_Externo_id_Dest_Ext:'Destinatario interno: remit_dest_interno.id_Remit_Dest_Int',Remit_Dest_Interno_id_Remit_Dest_Int:'Remitente externo: destinatario_externo.id_Dest_Ext'},existingTest:{path:'tests/TramiteDiasVencimiento.Tests/RegistrarRadicacionEntranteRepositoryTransactionTests.cs',sha256:hash(fs.readFileSync(path.join(root,'tests/TramiteDiasVencimiento.Tests/RegistrarRadicacionEntranteRepositoryTransactionTests.cs'))),scope:'Fuente revisada: asserts del mapeo en líneas92/93; no se afirma ejecución nueva de esa prueba unitaria.'}};
 evidence.phase='real_positive_active_api';save();
 const requestId='scrum496-real-09-verify-active-'+crypto.randomBytes(6).toString('hex');
 const response=await client.request({method:'GET',url:server.baseUrl+evidence.request.route,headers:{Authorization:'Bearer '+auth.token,'X-Correlation-ID':requestId}});
 const data=response.data?.data,context=data?.ContextoDocumental;
 evidence.active={httpStatus:response.statusCode,durationMs:response.durationMs,requestId:response.data?.meta?.RequestId,responseSha256:hash(JSON.stringify(response.data)),data:data?{TieneActivoEstado0:data.TieneActivoEstado0,IdEstadoRadicado:data.IdEstadoRadicado,IdRadicado:data.IdRadicado,ConsecutivoRadicado:data.ConsecutivoRadicado,IdTareaWorkflow:data.IdTareaWorkflow,IdRutaWorkflow:data.IdRutaWorkflow,EstadoActual:data.EstadoActual,PlantillaId:data.PlantillaId,TipoPlantillaId:data.TipoPlantillaId,RequiereGestionDocumental:data.RequiereGestionDocumental,TieneTramiteDocumentalActivoEstado0:data.TieneTramiteDocumentalActivoEstado0,DestinoPostRegistro:data.DestinoPostRegistro,ContextoDocumental:context?{IdGabinete:context.IdGabinete,IdTipoTramite:context.IdTipoTramite,TipoPlantillaTramite:context.TipoPlantillaTramite,IdRutaWorkflow:context.IdRutaWorkflow,IdRutaWorkflowConfigurada:context.IdRutaWorkflowConfigurada}:null}:null};save();
 check('ACTIVE_HTTP200_AND_REQUEST_CORRELATED',response.statusCode===200&&response.data?.success===true&&response.data.meta?.RequestId===requestId);
 check('ACTIVE_IDENTITY_IS_CREATED_DOCUMENT',data.TieneActivoEstado0===true&&data.IdEstadoRadicado===328&&data.IdRadicado===1050&&data.ConsecutivoRadicado==='2600466700158'&&data.PlantillaId===67&&data.EstadoActual===0);
 check('ACTIVE_DOCUMENTAL_CONTEXT_AND_EFFECTIVE_ROUTE',data.IdTareaWorkflow===1140&&data.IdRutaWorkflow===9&&context?.IdTipoTramite===1&&context.TipoPlantillaTramite==='RADICACION ENTRANTE'&&context.IdRutaWorkflow===9&&context.IdRutaWorkflowConfigurada===9&&data.RequiereGestionDocumental===true&&data.TieneTramiteDocumentalActivoEstado0===true&&data.DestinoPostRegistro==='documentos');
 const after=readBatch(connection,queries),wfAfter=readBatch(wfConnection,wfQueries);
 check('ALL_VERIFIED_RECORDS_UNCHANGED_DURING_READ_ONLY_CONTINUATION',JSON.stringify(before)===JSON.stringify(after)&&JSON.stringify(wfBefore)===JSON.stringify(wfAfter));
 evidence.status='passed';evidence.phase='complete';journal.state='verified_existing_registration_and_legacy_mapping';journal.created={idRadicado:1050,idEstadoRadicado:328,consecutivoRadicado:'2600466700158',idTareaWorkflow:1140,marker:initial.marker};journal.verificationReport=path.relative(root,output);fs.writeFileSync(journalPath,JSON.stringify(journal,null,2)+'\n');
 evidence.observations=['No contiene llamada de registro ni SQL de escritura. Verifica el documento creado por el único POST original.','Se retira la conclusión de remitente faltante del radicado2600466700157: los nombres físicos de columnas son históricos y no representan su papel funcional.','La fecha usa el calendario configurado y no cierra REAL-04.2. La asignación de campos se probó por API, no la interacción visual de React.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_REGISTER_VERIFY_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-09 — Verificación del registro existente y mapeo histórico','','Resultado: **'+evidence.status+'**.','','Radicado **2600466700158**, documento1050, estado328 y tarea1140. Solo lectura: no se repite el alta.','','## Correspondencia física y funcional','','| Columna física | Papel real |','|---|---|','| Destinatario_Externo_id_Dest_Ext | Destinatario interno |','| Remit_Dest_Interno_id_Remit_Dest_Int | Remitente externo |','','Mapeo explícito e intacto respecto al commit base; se contrastó con RegistroPlantillaBuilder y una prueba existente. El arnés inicial interpretó mal esas columnas. La referencia2600466700157 tiene remitente7 y destinatario136 existentes; se retira el supuesto dato faltante.','','## Activo consultado por API real','','```json',JSON.stringify(evidence.active??null,null,2),'```','','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo: '+(evidence.failureCode||'No')+'.','','Se conservan el primer reporte y arnés con su fallo para trazabilidad. No se cambió producción ni se repararon datos históricos. Documento/tarea de prueba quedan para REAL-10/11.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,created:evidence.created,active:evidence.active?.data,failureCode:evidence.failureCode}));
 }
})();
