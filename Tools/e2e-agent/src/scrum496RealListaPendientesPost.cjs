'use strict';
// Octava prueba supervisada: listado POST paginado, búsqueda y orden sobre pendientes existentes.
if(process.env.RUN_SCRUM496_REAL_LIST_POST!=='1')throw Error('SCRUM496_REAL_LIST_POST_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'08-listado-pendientes-post-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-08',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'POST',route:'/api/tramite/tramites/apListaRadicadosPendientes'},checks:[],databaseWritesByHarness:0,seededRows:0};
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
 const server=await startApi('scrum496-real-08','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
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
 evidence.expected={total:count,orderedStateIds:expectedIds,selection:{ownerRadicadorId:owner,templateId:67,state:1},excluded:{otherOwnerPending:before[3].filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)!==owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67).length,ownPendingOtherTemplate:before[3].filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)!==67).length,ownOtherStatuses:before[3].filter(s=>Number(s.estado)!==1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67).length},contract:'POST aplica paginación/búsqueda/orden server-side en el contexto autenticado. Expectativas por conexión SQL independiente.'};

 check('REAL_DATA_EXERCISES_MULTIPLE_PAGES_AND_LIMIT_100',count>100);
 const searchToken=String(expected.find(r=>/^\d+$/.test(String(r.consecutivo_radicado)))?.consecutivo_radicado??'');
 check('EXISTING_PENDING_RADICADO_SEARCH_TOKEN_AVAILABLE',searchToken.length>0);
 const lastPage=Math.ceil(count/10),emptyToken='SIN-RESULTADO-'+crypto.randomBytes(8).toString('hex');
 const requestBody=(patch={})=>({SearchType:1,Search:'',SortField:'id_estado_radicado',SortDir:'DESC',Page:1,PageSize:10,IncludeConfig:true,...patch});
 const cases=[
  {name:'PAGE_1_DESC',body:requestBody(),page:1,size:10,dir:'desc',search:''},
  {name:'PAGE_2_DESC',body:requestBody({Page:2}),page:2,size:10,dir:'desc',search:''},
  {name:'LAST_PAGE',body:requestBody({Page:lastPage}),page:lastPage,size:10,dir:'desc',search:''},
  {name:'OUT_OF_RANGE_PAGE',body:requestBody({Page:lastPage+1}),page:lastPage+1,size:10,dir:'desc',search:''},
  {name:'ASCENDING_SORT',body:requestBody({SortDir:'ASC'}),page:1,size:10,dir:'asc',search:''},
  {name:'EXISTING_RADICADO_SEARCH_TRIMMED',body:requestBody({Search:' '+searchToken+' '}),page:1,size:10,dir:'desc',search:searchToken},
  {name:'NO_MATCH_PAGINATED',body:requestBody({Search:emptyToken}),page:1,size:10,dir:'desc',search:emptyToken},
  {name:'UNPAGED_ALL',body:requestBody({PageSize:0}),page:1,size:0,dir:'desc',search:''},
  {name:'NO_MATCH_UNPAGED',body:requestBody({PageSize:0,Search:emptyToken}),page:1,size:0,dir:'desc',search:emptyToken},
  {name:'PAGE_SIZE_CAPPED_100',body:requestBody({PageSize:999}),page:1,size:100,dir:'desc',search:''},
  {name:'NORMALIZED_INVALID_PAGE_SIZE_SORT',body:requestBody({Page:0,PageSize:-1,SortField:'campo_no_configurado',SortDir:'INVALID',IncludeConfig:false}),page:1,size:25,dir:'desc',search:''}
 ];
 const literal=value=>"'"+String(value).replace(/'/g,"''")+"'";
 const whereFor=c=>' WHERE s.estado=1 AND s.id_usuario_radicado='+owner+' AND s.system_plantilla_radicado_id_Plantilla=67'+(c.search?' AND (s.consecutivo_radicado LIKE '+literal('%'+c.search+'%')+' OR s.remitente LIKE '+literal('%'+c.search+'%')+' OR t.Descripcion_Doc LIKE '+literal('%'+c.search+'%')+')':'');
 const join=' FROM ra_rad_estados_modulo_radicacion s LEFT JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=s.tipo_doc_entrante_id_Tipo_Doc_Entrante';
 const oracleQueries=cases.flatMap(c=>['SELECT COUNT(*) AS Total'+join+whereFor(c),"SELECT s.id_estado_radicado,s.consecutivo_radicado,s.remitente,COALESCE(t.Descripcion_Doc,'') AS tramite,DATE(s.fecha_registro) AS fecha_registro,COALESCE(s.id_tarea_workflow,0) AS id_tarea_workflow"+join+whereFor(c)+' ORDER BY s.id_estado_radicado '+c.dir.toUpperCase()+(c.size>0?' LIMIT '+c.size+' OFFSET '+((c.page-1)*c.size):'')]);
 evidence.phase='read_independent_post_case_oracles';save();
 const oracleBefore=readBatch(connection,oracleQueries);
 for(let i=0;i<cases.length;i++){cases[i].expectedTotal=Number(oracleBefore[2*i][0].Total);cases[i].expectedRows=oracleBefore[2*i+1];}
 check('REAL_SEARCH_MATCHES_PERSISTED_PENDING',cases[5].expectedTotal>0&&cases[5].expectedRows.some(r=>r.consecutivo_radicado===searchToken));
 check('NO_MATCH_INPUT_CONFIRMED_BY_DATABASE',cases[6].expectedTotal===0&&cases[8].expectedTotal===0);
 check('OUT_OF_RANGE_ORACLE_EMPTY_WITH_REAL_TOTAL',cases[3].expectedRows.length===0&&cases[3].expectedTotal===count);
 evidence.postOracleQueries=oracleQueries;
 evidence.frontendRequest={checkout:'D:/imagenesda/React/DocuArchiCore.react',source:'src/modules/radicacion/adapters/radicacionPendientesTableRequestMapper.ts',sha256:hash(fs.readFileSync('D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/adapters/radicacionPendientesTableRequestMapper.ts')),fields:['SearchType','Search','SortField','SortDir','Page','PageSize','IncludeConfig'],limits:'Mismo formato de request observado en React; no se ejecuta navegador.'};
 evidence.sourceHashes={};
 for(const [name,file] of [['DocuArchi.Api','Controllers/Radicacion/Tramite/TramiteController.cs'],['MiApp.Services','Service/Radicacion/Tramite/ListaRadicadosPendientesService.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/ListaRadicadosPendientesRepository.cs'],['MiApp.Services','Service/UI/MuiTable/DynamicUiTableService.cs'],['MiApp.Services','Service/Mapping/Radicacion/Tramite/ListaRadicadosPendientesMapping.cs'],['MiApp.DTOs','DTOs/UI/MuiTable/DynamicUiTableDtos.cs']])evidence.sourceHashes[name+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',name,file)));
 evidence.cases=[];
 const project=body=>{
  if(!body||typeof body!=='object')return null;const t=body.data;
  return {success:body.success,message:['OK','Sin resultados'].includes(body.message)?body.message:'[omitido]',data:t?{TableId:t.TableId,Pagination:t.Pagination,Sorting:t.Sorting,ColumnKeys:t.Columns?.map(c=>c.Key),Rows:t.Rows?.map(r=>({id_estado_radicado:r.Values?.id_estado_radicado,consecutivo_radicado:/^\d+$/.test(String(r.Values?.consecutivo_radicado??''))?r.Values.consecutivo_radicado:'[omitido]',fecha_registro:r.Values?.fecha_registro,id_tarea_workflow:r.Values?.id_tarea_workflow}))}:null,meta:safeBody(body.meta),errors:body.errors?.map(e=>({Code:e.Code,Field:/^[A-Za-z0-9_.]+$/.test(e.Field||'')?e.Field:null}))};
 };
 const anon=await client.request({method:'POST',url:server.baseUrl+evidence.request.route,headers:{Accept:'application/json'},data:requestBody()});
 evidence.authorization={httpStatus:anon.statusCode,scope:'Solo se verifica401 del rechazo global anterior a MVC; no se certifica su correlación.'};
 check('AUTHORIZATION_REQUIRED_HTTP401',anon.statusCode===401);
 for(const c of cases){
  evidence.phase='request_'+c.name;save();
  const requestId='scrum496-real-08-'+c.name+'-'+crypto.randomBytes(6).toString('hex');
  const response=await client.request({method:'POST',url:server.baseUrl+evidence.request.route,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':requestId},data:c.body});
  const t=response.data?.data,received=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  const entry={name:c.name,request:{method:'POST',route:evidence.request.route,body:c.body},expected:{total:c.expectedTotal,page:c.page,pageSize:c.size>0?c.size:Math.max(c.expectedRows.length,1),sortField:'id_estado_radicado',sortDir:c.dir,stateIds:c.expectedRows.map(r=>Number(r.id_estado_radicado))},http:{status:response.statusCode,durationMs:response.durationMs,requestId:received??null,responseSha256:hash(JSON.stringify(response.data)),bodyProjection:project(response.data)},returnedRows:Array.isArray(t?.Rows)?t.Rows.length:0};
  evidence.cases.push(entry);save();
  check(c.name+'_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true);
  check(c.name+'_REQUEST_CORRELATED',received===requestId);
  if(c.size===0&&c.expectedTotal===0){
   check(c.name+'_LEGACY_UNPAGED_EMPTY_IS_NULL',t===null&&response.data.message==='Sin resultados');
   continue;
  }
  check(c.name+'_DYNAMIC_TABLE_CONTRACT',t&&t.TableId==='lista-radicados-pendientes'&&Array.isArray(t.Rows)&&Array.isArray(t.Columns)&&t.Pagination&&t.Sorting);
  check(c.name+'_TOTAL_AND_NORMALIZED_PAGINATION',t.Pagination.Total===c.expectedTotal&&t.Pagination.Page===c.page&&t.Pagination.PageSize===entry.expected.pageSize);
  check(c.name+'_NORMALIZED_SORT_METADATA',t.Sorting.SortField==='id_estado_radicado'&&String(t.Sorting.SortDir).toLowerCase()===c.dir);
  const actualIds=t.Rows.map(r=>Number(r.Values?.id_estado_radicado));
  check(c.name+'_EXACT_ORDERED_ROWS_FROM_SQL',JSON.stringify(actualIds)===JSON.stringify(entry.expected.stateIds));
  check(c.name+'_ROW_FIELDS_MATCH_SQL_WITHOUT_PERSISTING_NAMES',t.Rows.every((r,i)=>{const v=r.Values,e=c.expectedRows[i];return v&&v.consecutivo_radicado===e.consecutivo_radicado&&String(v.remitente??'')===String(e.remitente??'')&&String(v.tramite??'')===String(e.tramite??'')&&v.fecha_registro===String(e.fecha_registro).slice(0,10)&&Number(v.id_tarea_workflow)===Number(e.id_tarea_workflow);}));
  check(c.name+'_ONLY_OWN_PENDING_STATE_IDS',actualIds.every(id=>pending.some(r=>Number(r.id_estado_radicado)===id))&&new Set(actualIds).size===actualIds.length);
  check(c.name+'_COLUMNS_ALWAYS_INCLUDED',JSON.stringify(t.Columns.map(col=>col.Key))===JSON.stringify(['id_estado_radicado','id_tarea_workflow','consecutivo_radicado','remitente','tramite','fecha_registro','actions']));
  check(c.name+'_MESSAGE_AND_EMPTY_ERRORS',response.data.message==='OK'&&Array.isArray(response.data.errors)&&response.data.errors.length===0);
 }
 const resultFor=name=>evidence.cases.find(c=>c.name===name);
 check('FIRST_TWO_PAGES_DO_NOT_OVERLAP',resultFor('PAGE_1_DESC').expected.stateIds.every(id=>!resultFor('PAGE_2_DESC').expected.stateIds.includes(id)));
 check('PAGINATED_EMPTY_HAS_TABLE_TOTAL_ZERO',resultFor('NO_MATCH_PAGINATED').http.bodyProjection.data?.Rows.length===0&&resultFor('NO_MATCH_PAGINATED').http.bodyProjection.data?.Pagination.Total===0);
 check('UNPAGED_MATCHES_COMPLETE_REAL_COLLECTION',resultFor('UNPAGED_ALL').returnedRows===count);
 check('PAGE_SIZE_999_REALLY_CAPS_AT_100',resultFor('PAGE_SIZE_CAPPED_100').returnedRows===100&&resultFor('PAGE_SIZE_CAPPED_100').http.bodyProjection.data.Pagination.PageSize===100);
 evidence.phase='counter_consistency';save();
 const counterId='scrum496-real-08-counter-'+crypto.randomBytes(6).toString('hex');
 const counter=await client.request({method:'GET',url:server.baseUrl+'/api/radicacion/pendientes/contador',headers:{Authorization:'Bearer '+auth.token,'X-Correlation-ID':counterId}});
 evidence.counter={httpStatus:counter.statusCode,totalPendientes:counter.data?.data?.TotalPendientes,requestId:counter.data?.meta?.RequestId};
 check('UNFILTERED_LIST_TOTAL_EQUALS_CURRENT_COUNTER',counter.statusCode===200&&counter.data?.success===true&&counter.data.data.TotalPendientes===count&&resultFor('PAGE_1_DESC').http.bodyProjection.data.Pagination.Total===counter.data.data.TotalPendientes);
 check('FILTERED_TOTAL_DIFFERS_FROM_GENERAL_COUNTER',resultFor('EXISTING_RADICADO_SEARCH_TRIMMED').expected.total>0&&resultFor('EXISTING_RADICADO_SEARCH_TRIMMED').expected.total<count);
 evidence.phase='verify_read_only_persistence';save();
 const after=readBatch(connection,queries),oracleAfter=readBatch(connection,oracleQueries);
 evidence.database.after={sequence:after[6],documents:Number(after[7][0].Documentos),states:after[3].length};
 check('ALL_STATE_METADATA_AND_CONFIGURATION_UNCHANGED',JSON.stringify(before.slice(1,4))===JSON.stringify(after.slice(1,4)));
 check('SOURCE_ROWS_AND_COUNT_UNCHANGED',JSON.stringify(before.slice(4,6))===JSON.stringify(after.slice(4,6)));
 check('SEQUENCES_DOCUMENT_COUNT_REFERENCE_STATE_UNCHANGED',JSON.stringify(before.slice(6))===JSON.stringify(after.slice(6)));
 check('EVERY_POST_SQL_ORACLE_UNCHANGED',JSON.stringify(oracleBefore)===JSON.stringify(oracleAfter));
 evidence.status='passed';evidence.phase='complete';
 evidence.observations=['Once POST autenticados con datos existentes y formato de request de React; una comprobación401 sin JWT y lectura del contador. No se ejecutan acciones de filas.','Búsqueda positiva usa un consecutivo pendiente obtenido por SQL; ausencia usa texto cuya inexistencia se comprueba por SQL. No se crean fixtures.','Se distinguen tabla paginada vacía (Rows:[],Total:0) y búsqueda no paginada vacía (data:null). PageSize0 conserva colección completa y PageSize999 se limita a100.','Nombres y textos personales solo se contrastan en memoria; la evidencia proyecta metadatos e incluye SHA del cuerpo completo.','No hay SQL de escritura del arnés; el login conserva sus efectos ordinarios. No certifica navegador/IIS ni orden por todos los campos permitidos.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_LIST_POST_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-08 — Listado POST con datos existentes','','Resultado: **'+evidence.status+'**.','','POST '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA, Gestión141/radicador27, plantilla67/estado1. API completa Production en proceso propio.','','Total general esperado: **'+(evidence.expected?.total??'no leído')+'**.','','| Caso | Página | Tamaño pedido | Total SQL | Filas API | HTTP | Duración |','|---|---|---|---|---|---|---|',...(evidence.cases||[]).map(c=>'| '+[c.name,c.request.body.Page,c.request.body.PageSize,c.expected.total,c.returnedRows,c.http.status,c.http.durationMs+'ms'].join(' | ')+' |'),'','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo: '+(evidence.failureCode||'No')+'.','','Las filas se contrastan con consultas SQL independientes incluyendo búsqueda y orden. Se omiten remitentes y textos personales; el JSON conserva IDs y proyecciones seguras. Los estados, fuentes de filas, consultas de casos, configuración y consecutivos se comparan antes/después. No hay SQL de escritura ni fixtures del arnés. No acredita interfaz React ni despliegue IIS.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,total:evidence.expected?.total,cases:evidence.cases?.map(c=>({name:c.name,http:c.http.status,rows:c.returnedRows,total:c.expected.total})),failureCode:evidence.failureCode}));
 }
})();
