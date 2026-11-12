'use strict';
// Sexta prueba supervisada: contador de pendientes propios; login real y GET sin crear estados.
if(process.env.RUN_SCRUM496_REAL_COUNTER!=='1')throw Error('SCRUM496_REAL_COUNTER_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'06-contador-pendientes-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-06',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/radicacion/pendientes/contador'},checks:[],databaseWritesByHarness:0,seededRows:0};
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
 const server=await startApi('scrum496-real-06','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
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
  'SELECT COUNT(*) AS TotalPendientes FROM ra_rad_estados_modulo_radicacion WHERE estado=1 AND id_usuario_radicado='+owner+' AND system_plantilla_radicado_id_Plantilla=67',
  "SELECT id_estado_radicado,estado,id_usuario_radicado,system_plantilla_radicado_id_Plantilla FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600466700157' ORDER BY id_estado_radicado",
  'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado','SELECT COUNT(*) AS Documentos FROM RAD_GESTION'];
 evidence.phase='read_existing_pending_states';save();
 const before=readBatch(connection,queries);
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 const active=before[1].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_STILL_UNIQUE_67',active.length===1&&Number(active[0].id_Plantilla)===67&&Number(active[0].util_default_radicado)===1&&String(active[0].Nombre_Plantilla_Radicado).toUpperCase()==='RAD_GESTION');
 const states=before[3];
 const pending=states.filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67);
 const count=Number(before[4][0].TotalPendientes);
 check('INDEPENDENT_ROW_FILTER_MATCHES_SQL_COUNT',pending.length===count);
 check('DATABASE_COUNT_IS_NONNEGATIVE_INTEGER',Number.isSafeInteger(count)&&count>=0);
 const otherOwner=states.filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)!==owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67);
 const otherTemplate=states.filter(s=>Number(s.estado)===1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)!==67);
 const otherStatuses=states.filter(s=>Number(s.estado)!==1&&Number(s.id_usuario_radicado)===owner&&Number(s.system_plantilla_radicado_id_Plantilla)===67);
 evidence.database={environment:before[0][0],queries,actor:actorRows[0],selectedPendingStateIds:pending.map(s=>Number(s.id_estado_radicado)),referenceDocumentStates:before[5],allStateMetadataSha256:hash(JSON.stringify(states)),before:{sequence:before[6],documents:Number(before[7][0].Documentos),states:states.length}};
 evidence.expected={TotalPendientes:count,branch:count>0?'existing_own_pending':'no_own_pending',selection:{ownerRadicadorId:owner,templateId:67,state:1},excludedExistingRows:{otherOwnerPending:otherOwner.length,ownPendingOtherTemplate:otherTemplate.length,ownOtherStatuses:otherStatuses.length},oracle:'Filtrado en memoria de metadata de estados y COUNT SQL por conexión independiente, sin usar respuesta API como expectativa.'};
 evidence.sourceHashes={};
 for(const [name,file] of [['DocuArchi.Api','Controllers/Radicacion/Tramite/RadicacionPendientesController.cs'],['MiApp.Services','Service/Radicacion/Tramite/RadicacionPendientesContadorService.cs'],['MiApp.Repository','Repositorio/Radicador/Tramite/RadicacionPendientesContadorRepository.cs'],['MiApp.Repository','Repositorio/GestorDocumental/usuario/RemitDestInternoR.cs'],['MiApp.DTOs','DTOs/Radicacion/Tramite/RadicacionPendientesContadorDto.cs']])evidence.sourceHashes[name+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',name,file)));
 evidence.requests=[];
 async function call(name,authenticated){
  evidence.phase='request_'+name;save();
  const requestId='scrum496-real-06-'+name+'-'+crypto.randomBytes(6).toString('hex');
  const headers={Accept:'application/json','X-Correlation-ID':requestId};if(authenticated)headers.Authorization='Bearer '+auth.token;
  const response=await client.request({method:'GET',url:server.baseUrl+evidence.request.route,headers});
  const received=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  const body=response.data&&typeof response.data==='object'?{success:response.data.success,message:['YES','Sin pendientes'].includes(response.data.message)?response.data.message:'[omitido]',data:response.data.data&&typeof response.data.data==='object'?{TotalPendientes:response.data.data.TotalPendientes}:null,meta:safeBody(response.data.meta),errors:response.data.errors?.map(e=>({Code:e.Code,Field:/^[A-Za-z0-9_.]+$/.test(e.Field||'')?e.Field:null}))}:null;
  evidence.requests.push({name,authenticated,http:{status:response.statusCode,durationMs:response.durationMs,requestId:received??null,responseSha256:hash(JSON.stringify(response.data)),bodyProjection:body}});save();
  if(authenticated){
   check(name+'_REQUEST_CORRELATED',received===requestId);
   check(name+'_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true);
   check(name+'_EXISTING_COUNTER_DTO_CONTRACT',response.data.data&&Object.keys(response.data.data).length===1&&Number.isSafeInteger(response.data.data.TotalPendientes));
   check(name+'_TOTAL_MATCHES_INDEPENDENT_DATABASE_COUNT',response.data.data.TotalPendientes===count);
   check(name+'_NONNEGATIVE_COUNT',response.data.data.TotalPendientes>=0);
   check(name+'_MESSAGE_MATCHES_OBSERVED_COUNT',response.data.message===(count>0?'YES':'Sin pendientes'));
   check(name+'_META_AND_EMPTY_ERRORS',response.data.meta?.Status==='ok'&&response.data.meta?.ResponseVersion==='1.0'&&Array.isArray(response.data.errors)&&response.data.errors.length===0);
  }else{
   check('AUTHORIZATION_REQUIRED_HTTP401',response.statusCode===401);
   evidence.authorizationProbeScope={expectedStatus:401,correlationObserved:received??null,limitation:'El401 global precede al filtro MVC; solo se certifica correlación en las respuestas autenticadas del componente.'};
  }
  return response;
 }
 await call('unauthenticated',false);
 const response=await call('real_authenticated_owner',true);
 const repeated=await call('repeat_read_only',true);
 check('REPEATED_READ_SAME_COMPLETE_DTO',JSON.stringify(response.data.data)===JSON.stringify(repeated.data.data));
 evidence.phase='verify_read_only_persistence';save();
 const after=readBatch(connection,queries);
 evidence.database.after={sequence:after[6],documents:Number(after[7][0].Documentos),states:after[3].length};
 check('TEMPLATE_AND_ACTOR_CONFIGURATION_UNCHANGED',JSON.stringify(before.slice(1,3))===JSON.stringify(after.slice(1,3)));
 check('ALL_STATE_METADATA_UNCHANGED',hash(JSON.stringify(before[3]))===hash(JSON.stringify(after[3])));
 check('PENDING_COUNT_AND_REFERENCE_STATE_UNCHANGED',JSON.stringify(before.slice(4,6))===JSON.stringify(after.slice(4,6)));
 check('SEQUENCES_UNCHANGED',JSON.stringify(before[6])===JSON.stringify(after[6]));
 check('DOCUMENT_COUNT_UNCHANGED',JSON.stringify(before[7])===JSON.stringify(after[7]));
 evidence.status=count>0?'passed':'partial_no_existing_own_pending';evidence.technicalChecksStatus='passed';evidence.phase='complete';
 evidence.observations=['Login y JWT reales del usuario; no se crean pendientes ni se fuerzan transiciones para fabricar un total positivo.','El filtro usa radicador relacionado, plantilla entrante67 y estado1. Los estados0/2 y otras plantillas/propietarios no deben sumarse.','El contador no devuelve filas del listado; se comprueba DTO con solo TotalPendientes y semántica YES/Sin pendientes.','El arnés no escribe SQL ni crea fixtures; el login conserva sus efectos ordinarios. No acredita interfaz React, IIS ni ramas ausentes en datos existentes.'];
 }catch(error){evidence.status='execution_failed';evidence.failureCode=evidence.checks.find(c=>!c.passed)?.name.toUpperCase()||(/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_COUNTER_EXECUTION_FAILED');evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const body=evidence.requests?.find(r=>r.name==='real_authenticated_owner')?.http.bodyProjection;
  const md=['# REAL-06 — Contador de pendientes con datos existentes','','Resultado: **'+evidence.status+'**.','','GET '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA; API completa Production en proceso local propio.','','Usuario Gestión: '+(evidence.auth?.userManagementId??'no resuelto')+'; radicador relacionado: '+(evidence.auth?.relatedRadicadorId??'no resuelto')+'; plantilla67; estado contado1.','','Total esperado por SQL: **'+(evidence.expected?.TotalPendientes??'no leído')+'**.','','| Solicitud | HTTP | Total | Duración |','|---|---|---|---|',...(evidence.requests||[]).map(r=>'| '+[r.name,r.http.status,r.http.bodyProjection?.data?.TotalPendientes??'No aplica',r.http.durationMs+'ms'].join(' | ')+' |'),'','## Respuesta de negocio','','```json',JSON.stringify(body??null,null,2),'```','','## Filas existentes excluidas','','```json',JSON.stringify(evidence.expected?.excludedExistingRows??null,null,2),'```','','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo de ejecución: '+(evidence.failureCode||'No')+'.','','Se contrastan todos los metadatos de estado, configuración, actor, consecutivos, conteos y estado del radicado2600466700157 antes/después. No hay SQL de escritura ni fixtures del arnés. La correlación de rechazos401 globales y la interacción React no se certifican.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,total:evidence.expected?.TotalPendientes,branch:evidence.expected?.branch,requests:evidence.requests?.map(r=>({name:r.name,httpStatus:r.http.status,total:r.http.bodyProjection?.data?.TotalPendientes})),failureCode:evidence.failureCode}));
 }
})();
