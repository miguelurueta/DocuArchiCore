'use strict';
// Séptima prueba supervisada: listado GET completo con datos existentes; no activa paginación POST.
if(process.env.RUN_SCRUM496_REAL_LIST_GET!=='1')throw Error('SCRUM496_REAL_LIST_GET_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'07-listado-pendientes-get-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-07',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/tramite/tramites/apListaRadicadosPendientes'},checks:[],databaseWritesByHarness:0,seededRows:0};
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
 const server=await startApi('scrum496-real-07','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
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
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla',actorSql,
  'SELECT id_estado_radicado,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado',
  "SELECT s.id_estado_radicado,s.consecutivo_radicado,s.remitente,COALESCE(t.Descripcion_Doc,'') AS tramite,DATE(s.fecha_registro) AS fecha_registro,COALESCE(s.id_tarea_workflow,0) AS id_tarea_workflow FROM ra_rad_estados_modulo_radicacion s LEFT JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=s.tipo_doc_entrante_id_Tipo_Doc_Entrante WHERE s.estado=1 AND s.id_usuario_radicado="+owner+' AND s.system_plantilla_radicado_id_Plantilla=67 ORDER BY s.id_estado_radicado ASC',
  'SELECT COUNT(*) AS TotalPendientes FROM ra_rad_estados_modulo_radicacion WHERE estado=1 AND id_usuario_radicado='+owner+' AND system_plantilla_radicado_id_Plantilla=67',
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado','SELECT COUNT(*) AS Documentos FROM RAD_GESTION',
  "SELECT id_estado_radicado,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600466700157' ORDER BY id_estado_radicado"];
 evidence.phase='read_existing_pending_rows';save();
 const before=readBatch(connection,queries);
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 const active=before[1].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_STILL_UNIQUE_67',active.length===1&&Number(active[0].id_Plantilla)===67&&Number(active[0].util_default_radicado)===1&&String(active[0].Nombre_Plantilla_Radicado).toUpperCase()==='RAD_GESTION');
 const pending=before[3].filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67);
 const expected=before[4].slice().sort((a,b)=>Number(b.id_estado_radicado)-Number(a.id_estado_radicado));
 const count=Number(before[5][0].TotalPendientes),expectedIds=expected.map(r=>Number(r.id_estado_radicado));
 check('REAL_PENDING_ROWS_AVAILABLE',expected.length>0);
 check('INDEPENDENT_ROWS_METADATA_AND_COUNT_AGREE',expected.length===pending.length&&expected.length===count&&JSON.stringify(expectedIds.slice().sort((a,b)=>a-b))===JSON.stringify(pending.map(r=>Number(r.id_estado_radicado)).sort((a,b)=>a-b)));
 evidence.database={environment:before[0][0],queries,actor:actorRows[0],referenceDocumentStates:before[8],allStateMetadataSha256:hash(JSON.stringify(before[3])),before:{sequence:before[6],documents:Number(before[7][0].Documentos),states:before[3].length}};
 evidence.expected={total:count,orderedStateIds:expectedIds,selection:{ownerRadicadorId:owner,templateId:67,state:1},excluded:{otherOwnerPending:before[3].filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)!==owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67).length,ownPendingOtherTemplate:before[3].filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)!==67).length,ownOtherStatuses:before[3].filter(s=>Number(s.estado)!==1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67).length},contract:'GET sin argumentos devuelve toda la colección, ID de estado descendente; paginación/búsqueda server-side corresponden al POST de REAL-08.'};
 evidence.sourceHashes={};
 for(const [name,file] of [['DocuArchi.Api','Controllers/Radicacion/Tramite/TramiteController.cs'],['MiApp.Services','Service/Radicacion/Tramite/ListaRadicadosPendientesService.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/ListaRadicadosPendientesRepository.cs'],['MiApp.Services','Service/UI/MuiTable/DynamicUiTableService.cs'],['MiApp.Services','Service/Mapping/Radicacion/Tramite/ListaRadicadosPendientesMapping.cs'],['MiApp.DTOs','DTOs/Radicacion/Tramite/ListaRadicadosPendientesDto.cs'],['MiApp.DTOs','DTOs/UI/MuiTable/DynamicUiTableDtos.cs']])evidence.sourceHashes[name+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',name,file)));
 evidence.requests=[];
 function project(body,isCounter){
  if(!body||typeof body!=='object')return null;
  const t=body.data;
  const safeRow=r=>({id_estado_radicado:r.Values?.id_estado_radicado,consecutivo_radicado:/^\d+$/.test(String(r.Values?.consecutivo_radicado??''))?r.Values.consecutivo_radicado:'[omitido]',fecha_registro:r.Values?.fecha_registro,id_tarea_workflow:r.Values?.id_tarea_workflow});
  return {success:body.success,message:['OK','YES','Sin pendientes','Sin resultados'].includes(body.message)?body.message:'[omitido]',data:isCounter?{TotalPendientes:t?.TotalPendientes}:t?{TableId:t.TableId,Pagination:t.Pagination,Sorting:t.Sorting,Columns:t.Columns?.map(c=>({Key:c.Key,ColumnName:c.ColumnName,DataIndex:c.DataIndex,Field:c.Field,Visible:c.Visible,RenderType:c.RenderType,IsActionColumn:c.IsActionColumn})),Rows:t.Rows?.map(safeRow),CellActions:t.CellActions}:null,meta:safeBody(body.meta),errors:body.errors?.map(e=>({Code:e.Code,Field:/^[A-Za-z0-9_.]+$/.test(e.Field||'')?e.Field:null}))};
 }
 async function call(name,authenticated,route=evidence.request.route){
  evidence.phase='request_'+name;save();
  const requestId='scrum496-real-07-'+name+'-'+crypto.randomBytes(6).toString('hex');
  const headers={Accept:'application/json','X-Correlation-ID':requestId};if(authenticated)headers.Authorization='Bearer '+auth.token;
  const response=await client.request({method:'GET',url:server.baseUrl+route,headers});
  const received=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  evidence.requests.push({name,authenticated,route,http:{status:response.statusCode,durationMs:response.durationMs,requestId:received??null,responseSha256:hash(JSON.stringify(response.data)),bodyProjection:project(response.data,route.endsWith('/contador'))}});save();
  if(authenticated)check(name+'_REQUEST_CORRELATED',received===requestId);
  else check('AUTHORIZATION_REQUIRED_HTTP401',response.statusCode===401);
  return response;
 }
 await call('unauthenticated',false);
 const response=await call('complete_get',true),table=response.data?.data;
 check('LIST_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true&&response.data.message==='OK');
 check('EXISTING_DYNAMIC_TABLE_CONTRACT',table&&table.TableId==='lista-radicados-pendientes'&&Array.isArray(table.Rows)&&Array.isArray(table.Columns)&&table.Pagination&&table.Sorting);
 const rows=table.Rows;
 check('GET_RETURNS_COMPLETE_COLLECTION',rows.length===count);
 check('ALL_ROW_VALUE_FIELDS_PRESENT',rows.every(r=>r.Values&&['id_estado_radicado','consecutivo_radicado','remitente','tramite','fecha_registro','id_tarea_workflow','opciones'].every(k=>k in r.Values)));
 check('ROW_IDENTITY_NUMERIC_CONTRACT',rows.every(r=>Number.isSafeInteger(r.Values.id_estado_radicado)&&Number.isSafeInteger(r.Values.id_tarea_workflow)));
 const actualIds=rows.map(r=>Number(r.Values.id_estado_radicado));
 check('ORDERED_STATE_IDS_MATCH_INDEPENDENT_DATABASE',JSON.stringify(actualIds)===JSON.stringify(expectedIds));
 check('STATE_IDS_UNIQUE',new Set(actualIds).size===actualIds.length);
 check('NO_OTHER_OWNER_TEMPLATE_OR_STATE_ROWS',actualIds.every(id=>pending.some(r=>Number(r.id_estado_radicado)===id)));
 evidence.rowComparisons=rows.map((row,i)=>{
  const v=row.Values,e=expected[i];
  return {stateId:Number(v.id_estado_radicado),consecutive:v.consecutivo_radicado===e.consecutivo_radicado,sender:String(v.remitente??'')===String(e.remitente??''),procedure:String(v.tramite??'')===String(e.tramite??''),date:v.fecha_registro===String(e.fecha_registro).slice(0,10),workflowTask:Number(v.id_tarea_workflow)===Number(e.id_tarea_workflow)};
 });
 check('ALL_ROW_FIELDS_MATCH_DATABASE_WITHOUT_RECORDING_PERSONAL_TEXT',evidence.rowComparisons.every(c=>c.consecutive&&c.sender&&c.procedure&&c.date&&c.workflowTask));
 check('COMPATIBLE_ROW_ALIASES_MATCH',rows.every(r=>r.Id===r.RowId&&JSON.stringify(r.Values)===JSON.stringify(r.Cells)));
 check('GET_METADATA_TOTAL_MATCHES_DATABASE',table.Pagination.Total===count);
 check('LEGACY_GET_METADATA_SINGLE_COMPLETE_PAGE',table.Pagination.Page===1&&table.Pagination.PageSize===count);
 check('LEGACY_GET_DESCENDING_SORT_METADATA',table.Sorting.SortField==='id_estado_radicado'&&String(table.Sorting.SortDir).toLowerCase()==='desc');
 const columnKeys=['id_estado_radicado','id_tarea_workflow','consecutivo_radicado','remitente','tramite','fecha_registro','actions'];
 check('FIXED_COLUMNS_AND_ACTION_COLUMN_PRESENT',JSON.stringify(table.Columns.map(c=>c.Key))===JSON.stringify(columnKeys));
 check('COLUMN_ALIASES_NORMALIZED',table.Columns.every(c=>c.Key===c.ColumnName&&c.Key===c.DataIndex&&c.Key===c.Field&&typeof c.HeaderName==='string'&&c.HeaderName.length>0&&c.Title===c.HeaderName));
 check('IDENTITY_COLUMNS_HIDDEN_BUT_PRESERVED',table.Columns.filter(c=>['id_estado_radicado','id_tarea_workflow'].includes(c.Key)).every(c=>c.Visible===false&&c.RenderType==='hidden'));
 check('ACTION_COLUMN_RENDERING_CONTRACT',table.Columns.find(c=>c.Key==='actions')?.IsActionColumn===true);
 const action=table.CellActions?.find(c=>c.ColumnKey==='actions')?.Action;
 check('ASSIGNMENT_ACTION_IS_CLIENT_EVENT',action?.ActionId==='asignacion-tarea'&&action.Behavior==='client_event'&&action.Placement==='row');
 check('ASSIGNMENT_PAYLOAD_USES_STATE_TASK_AND_CONSECUTIVE',action?.Request?.RowIdField==='id_estado_radicado'&&['id_estado_radicado','id_tarea_workflow','consecutivo_radicado'].every(k=>action.Request.PayloadFields?.[k]===k));
 check('REFERENCE_NONPENDING_RADICADO_NOT_LISTED',before[8].filter(r=>Number(r.estado)!==1).every(r=>!actualIds.includes(Number(r.id_estado_radicado))));
 const counter=await call('counter_consistency',true,'/api/radicacion/pendientes/contador');
 check('CURRENT_COUNTER_EQUALS_LIST_TOTAL',counter.statusCode===200&&counter.data?.success===true&&counter.data.data?.TotalPendientes===count&&counter.data.data.TotalPendientes===table.Pagination.Total);
 const repeated=await call('repeat_get',true);
 check('REPEATED_GET_HTTP200_SUCCESS',repeated.statusCode===200&&repeated.data?.success===true);
 check('REPEATED_GET_COMPLETE_TABLE_UNCHANGED',JSON.stringify(repeated.data.data)===JSON.stringify(table));
 evidence.phase='verify_read_only_persistence';save();
 const after=readBatch(connection,queries);
 evidence.database.after={sequence:after[6],documents:Number(after[7][0].Documentos),states:after[3].length};
 check('TEMPLATE_AND_ACTOR_CONFIGURATION_UNCHANGED',JSON.stringify(before.slice(1,3))===JSON.stringify(after.slice(1,3)));
 check('ALL_STATE_METADATA_UNCHANGED',hash(JSON.stringify(before[3]))===hash(JSON.stringify(after[3])));
 check('SOURCE_ROWS_AND_PENDING_COUNT_UNCHANGED',JSON.stringify(before.slice(4,6))===JSON.stringify(after.slice(4,6)));
 check('SEQUENCES_DOCUMENT_COUNT_REFERENCE_STATE_UNCHANGED',JSON.stringify(before.slice(6))===JSON.stringify(after.slice(6)));
 evidence.status='passed';evidence.phase='complete';
 evidence.observations=['GET legado sin parámetros; devuelve toda la colección, con metadata de una página completa. No acredita paginación ni búsqueda POST de REAL-08.','Remitentes/trámites se comparan en memoria y no se guardan sus textos; Rows/Cells se reducen a metadata en el reporte, con hash del cuerpo completo.','Se comprueba la definición de la acción cliente, sin ejecutarla ni tomar/enviar registros.','No hay SQL de escritura ni fixtures del arnés; el login conserva sus efectos ordinarios. No certifica interacción React ni despliegue IIS.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_LIST_GET_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const list=evidence.requests?.find(r=>r.name==='complete_get')?.http.bodyProjection?.data;
  const md=['# REAL-07 — Listado GET con datos existentes','','Resultado: **'+evidence.status+'**.','','GET '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso local propio.','','Usuario Gestión: '+(evidence.auth?.userManagementId??'no resuelto')+'; radicador relacionado: '+(evidence.auth?.relatedRadicadorId??'no resuelto')+'; plantilla67; estado1.','','Total esperado: **'+(evidence.expected?.total??'no leído')+'**; filas API: **'+(list?.Rows?.length??'no leídas')+'**.','','| Solicitud | HTTP | Duración |','|---|---|---|',...(evidence.requests||[]).map(r=>'| '+[r.name,r.http.status,r.http.durationMs+'ms'].join(' | ')+' |'),'','## Metadatos de tabla','','```json',JSON.stringify({Pagination:list?.Pagination,Sorting:list?.Sorting,Columns:list?.Columns},null,2),'```','','## Filas verificadas (sin textos personales)','','| Estado | Radicado | Fecha | Tarea Workflow |','|---|---|---|---|',...(list?.Rows||[]).map(r=>'| '+[r.id_estado_radicado,r.consecutivo_radicado,r.fecha_registro,r.id_tarea_workflow].join(' | ')+' |'),'','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo: '+(evidence.failureCode||'No')+'.','','GET completo: la paginación y búsqueda server-side pertenecen al POST (REAL-08). Se comparan nombres en memoria sin registrarlos, además de identidad, orden, fechas, tareas y metadata. No hay SQL de escritura ni ejecución de acciones del arnés.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,total:evidence.expected?.total,returnedRows:list?.Rows?.length,pagination:list?.Pagination,requests:evidence.requests?.map(r=>({name:r.name,status:r.http.status})),failureCode:evidence.failureCode}));
 }
})();
