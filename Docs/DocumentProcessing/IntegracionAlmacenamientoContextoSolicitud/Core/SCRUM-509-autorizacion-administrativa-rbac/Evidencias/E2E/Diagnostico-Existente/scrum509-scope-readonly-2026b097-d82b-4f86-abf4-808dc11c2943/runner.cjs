'use strict';
// Readiness/denial probe only. No grants, migrations, processing commands that can pass authorization, or data repair.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process'),net=require('node:net');
const root=process.cwd();if(!fs.existsSync(path.join(root,'DocuArchiCore.csproj')))throw Error('COORDINATOR_CWD_REQUIRED');
const {parseJsonc}=require(path.join(root,'Tools/e2e-agent/src/parseLocalJsonc.cjs'));
const {resolveEnvPlaceholders,configForAuthProfile}=require(path.join(root,'Tools/e2e-agent/src/config'));
const {createHttpClient}=require(path.join(root,'Tools/e2e-agent/src/httpClient'));
const {login}=require(path.join(root,'Tools/e2e-agent/src/auth'));
const sleep=ms=>new Promise(resolve=>setTimeout(resolve,ms)),sha=value=>crypto.createHash('sha256').update(value).digest('hex');
function requireCondition(value,code){if(!value)throw Error(code);}
async function main(){
 requireCondition(process.argv.includes('--live')&&process.argv.includes('--read-only-probe'),'EXPLICIT_READ_ONLY_PROBE_REQUIRED');
 const postSql=process.argv.includes('--post-sql-login-probe');
 const scopeReadOnly=process.argv.includes('--scope-readonly');requireCondition(!scopeReadOnly||postSql,'POST_SQL_MODE_REQUIRED_FOR_SCOPE_PROBE');
 const runId=(scopeReadOnly?'scrum509-scope-readonly-':postSql?'scrum509-post-sql-login-':'scrum509-existing-probe-')+crypto.randomUUID(),docs=path.join(root,'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac');
 const out=path.join(docs,'Evidencias/E2E/Diagnostico-Existente',runId),privateDir=path.join(root,'.tmp/scrum509-existing-probe',runId);fs.mkdirSync(out,{recursive:true});fs.mkdirSync(privateDir,{recursive:true});
 const production=parseJsonc(fs.readFileSync(path.resolve(root,'../DocuArchi.Api/appsettings.Production.json'),'utf8').replace(/^\uFEFF/,''));
 const connection=production.ConnectionStrings?.MySqlConnection_DA;
 requireCondition(typeof connection==='string'&&/(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*;/i.test(connection)&&/(?:database|initial catalog)\s*=\s*docuarchi\s*(?:;|$)/i.test(connection),'EXISTING_LOCAL_DATABASE_REQUIRED');
 const runtime=path.resolve(root,'../DocuArchi.Api/bin/Debug/net10.0'),binary=path.join(runtime,'DocuArchi.Api.dll');
 const report={issueKey:'SCRUM-509',kind:'existing_data_readiness_and_denial_probe',status:'running',startedAtUtc:new Date().toISOString(),normalLoginPlanned:true,syntheticAccounts:false,syntheticJwt:false,clonedDatabase:false,database:'docuarchi',processingMutationsAuthorized:false,sharedSchemaChanges:false,sharedGrantsChanged:false,fullExistingDataE2E:false,runnerSha256:sha(fs.readFileSync(__filename)),http:[],sql:[],sessions:[],blockers:[],runtimeAssemblies:{}};
 for(const name of ['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'])report.runtimeAssemblies[name]=sha(fs.readFileSync(path.join(runtime,name+'.dll')));
 const secrets=Object.values(production.ConnectionStrings||{}).filter(value=>typeof value==='string'&&value.length>3);if(production.Jwt?.Key)secrets.push(production.Jwt.Key);
 function sanitize(value,key=''){if(/password|pasw|token|authorization|cookie|connectionstring|secret|email/i.test(key))return '[OMITIDO]';if(Array.isArray(value))return value.map(item=>sanitize(item));if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).map(([field,item])=>[field,sanitize(item,field)]));if(typeof value==='string')return secrets.reduce((text,secret)=>text.replaceAll(secret,'[OMITIDO]'),value);return value;}
 function query(sql){requireCondition(/^SELECT\s/i.test(sql),'SELECT_ONLY');let output;try{output=cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(root,'Tools/e2e-agent/src/mysqlQuery.ps1'),'-OutputFormat','JsonHex'],{input:sql,encoding:'utf8',windowsHide:true,timeout:60000,stdio:['pipe','pipe','pipe'],env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection,SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS:'30'}}).trim();}catch{throw Error('EXISTING_SQL_READ_FAILED');}const rows=output?output.split(/\r?\n/).map(line=>JSON.parse(Buffer.from(line,'hex').toString('utf8'))):[];report.sql.push({sql,rows});return rows;}
 const safeColumns=new Set(['id','scope_key','cabinet','document_id','status','revision','mode','profile_key','paused','actor_id','request_id','last_error_code','processed_count','skipped_count','failed_count','last_document_id','upper_document_id']);
 function snapshot(){const columns=query("SELECT TABLE_NAME AS table_name,COLUMN_NAME AS column_name FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('ra_docproc_storage_policy','ra_docproc_storage_intent','ra_docproc_storage_admin_operation','ra_docproc_storage_backfill') ORDER BY TABLE_NAME,ORDINAL_POSITION");return [...new Set(columns.map(row=>row.table_name))].map(table=>{requireCondition(/^ra_docproc_storage_[a-z_]+$/.test(table),'TABLE_IDENTIFIER_REJECTED');const selected=columns.filter(row=>row.table_name===table&&safeColumns.has(row.column_name)).map(row=>row.column_name);return {table,columns:selected,rows:query('SELECT '+selected.map(name=>'`'+name+'`').join(',')+' FROM `'+table+'` ORDER BY '+selected.map(name=>'`'+name+'`').join(','))};});}
 let api,origin,before,after;
 try{
  report.server=query('SELECT DATABASE() AS database_name,VERSION() AS mysql_version,@@port AS port');
  before=snapshot();report.documentCandidates=query('SELECT ID FROM CORRESPO WHERE ID IN (10075,10076,10077,10078,10079) ORDER BY ID');
  report.documentProvenance='IDs exist; owner confirmation that these are business documents is pending. This probe does not certify positive documentary acceptance.';
  const port=await new Promise(resolve=>{const listener=net.createServer();listener.listen(0,'127.0.0.1',()=>{const selected=listener.address().port;listener.close(()=>resolve(selected));});});origin='http://127.0.0.1:'+port;
  const env={...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',DbEngine:'mysql',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',DocumentProcessing__StorageIntegration__Dispatch__Enabled:'false',EmailDispatch__EnableDispatchService:'false',EmailDispatch__Broker__UseAzureServiceBus:'false',Radicacion__E2ERequestDump__Enabled:'false',RuntimePaths__Root:privateDir,DataProtection__KeysPath:path.join(privateDir,'keys'),Logging__LogLevel__Default:'Warning'};
  if(scopeReadOnly){env.DocumentProcessing__StorageIntegration__BaseScopes__DA=runId;report.ownedHostScope=runId;report.scopeAppliedOnlyToOwnedHost=true;}
  for(const key of Object.keys(env))if(/^ConnectionStrings__/i.test(key))delete env[key];for(const [key,value]of Object.entries(production.ConnectionStrings))env['ConnectionStrings__'+key]=value;
  for(const name of ['Temp','Uploads','Avatars','Exports','Logs']){const dir=path.join(privateDir,name);fs.mkdirSync(dir,{recursive:true});env['StoragePaths__'+name]=dir;}
  const log=fs.openSync(path.join(privateDir,'api.private.log'),'w');api=cp.spawn('dotnet',[binary,'--urls',origin],{cwd:path.resolve(root,'../DocuArchi.Api'),env,windowsHide:true,stdio:['ignore',log,log]});fs.closeSync(log);
  let ready=false;for(let i=0;i<180;i++){requireCondition(api.exitCode===null&&api.signalCode===null,'OWNED_API_EXITED');try{const response=await fetch(origin+'/swagger/v1/swagger.json',{signal:AbortSignal.timeout(1000)});if(response.ok){ready=true;break;}}catch{}await sleep(250);}requireCondition(ready,'OWNED_API_NOT_READY');
  const config=JSON.parse(fs.readFileSync(path.join(root,'Tools/e2e-agent/config.local.json'),'utf8')),newCapabilities=['ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR'];
  const routePrefix='/api/document-processing/storage',operationId='ffffffffffffffffffffffffffffffff';
  const routes=[['GET','/policy'],['PUT','/policy',{mode:'disabled',expectedRevision:0}],['PUT','/pause',{paused:true,expectedRevision:0}],['GET','/intents?gabinete=CORRESPO'],['GET','/intents/1'],['POST','/intents/1/retry',{expectedRevision:1,idempotencyKey:runId}],['POST','/backfills',{gabinete:'CORRESPO',idempotencyKey:runId,batchSize:1}],['GET','/operations/'+operationId],['POST','/operations/'+operationId+'/resume',{expectedRevision:1,idempotencyKey:runId}],['GET','/documents/10079/text?gabinete=CORRESPO'],['GET','/search?gabinete=CORRESPO&documentId=10079&query=DOCUMENTO&pageSize=1']];
  async function request(method,route,body,session){const correlation=runId+'-'+report.http.length,response=await fetch(origin+routePrefix+route,{method,headers:{'Content-Type':'application/json','X-Correlation-ID':correlation,...(session?{Authorization:'Bearer '+session.token}:{})},body:body===undefined?undefined:JSON.stringify(body),signal:AbortSignal.timeout(45000)}),raw=await response.text(),json=raw?JSON.parse(raw):null;report.http.push({input:{method,path:routePrefix+route,body:body??null,headers:{'Content-Type':'application/json','X-Correlation-ID':correlation},authenticated:!!session,actorId:session?.id??null},output:{status:response.status,headers:{'Content-Type':response.headers.get('Content-Type'),'X-Correlation-ID':response.headers.get('X-Correlation-ID')},body:sanitize(json)}});return {status:response.status,body:json};}
  for(const [method,route,body]of routes.filter(([method],index)=>!scopeReadOnly||(method==='GET'&&index<9)))requireCondition((await request(method,route,body)).status===401,'ANONYMOUS_ROUTE_MUST_BE_401');
  for(const profile of [{id:141,alias:null},{id:136,alias:'carolina'}]){
   const selected=profile.alias?configForAuthProfile(config,profile.alias):config;
   const authConfig=resolveEnvPlaceholders({baseUrl:origin,auth:selected.auth,probe:{timeoutMs:45000,disableKeepAlive:true}});
   requireCondition(authConfig.auth.body.User===(profile.id===141?'LUZ.AGUILERA':'carolina.cruz'),'EXISTING_ACCOUNT_SCOPE_CHANGED');
   if(authConfig.auth.body.Password)secrets.push(authConfig.auth.body.Password);
   const client=createHttpClient(authConfig),capturing={request:async options=>{const response=await client.request(options);report.http.push({input:{method:options.method,path:new URL(options.url).pathname,body:sanitize(options.data),authenticated:false},output:{status:response.statusCode,body:sanitize(response.data)}});return response;}};
   const authenticated=await login(authConfig,capturing);secrets.push(authenticated.token);const claims=JSON.parse(Buffer.from(authenticated.token.split('.')[1],'base64url').toString('utf8'));requireCondition(claims.uid===String(profile.id),'REAL_LOGIN_ACTOR_MISMATCH');
   const permissions=Array.isArray(claims.perm)?claims.perm:claims.perm?[claims.perm]:[];report.sessions.push({actorId:profile.id,normalLogin:true,uid:claims.uid,IdUsuarioDa:claims.IdUsuarioDa??null,defaulalias:claims.defaulalias??null,permissions:permissions.filter(permission=>newCapabilities.includes(permission)||permission==='gd.manager.configuracion')});
   if(postSql&&profile.id===141)requireCondition(newCapabilities.every(permission=>permissions.includes(permission)),'EXPECTED_THREE_NORMAL_LOGIN_CAPABILITIES_MISSING');
   else requireCondition(!permissions.some(permission=>newCapabilities.includes(permission)),'CAPABILITIES_CHANGED_NO_DENIAL_COMMANDS_ALLOWED');
   const session={id:profile.id,token:authenticated.token};
   for(const [method,route,body]of routes.slice(0,9).filter(([method])=>!postSql||method==='GET')){
    const response=await request(method,route,body,session);
    if(postSql&&profile.id===141){
     requireCondition(response.status!==401&&response.status!==403,'ADMIN_LOGIN_NOT_ACCEPTED');
     if(scopeReadOnly&&(route==='/policy'||route.startsWith('/intents?')))requireCondition(response.status===200,'SCOPED_ADMIN_READ_MUST_SUCCEED');
     report.blockers.push({actorId:profile.id,path:routePrefix+route,observedStatus:response.status,code:response.body?.errors?.[0]?.Code??null,reason:'Real login contains all three capabilities; GET observation only, not full positive acceptance'});
    }else requireCondition(response.status===403&&response.body.errors?.[0]?.Code==='STORAGE_PROCESSING_ADMIN_REQUIRED','REAL_PERMISSION_DENIAL_CONTRACT_FAILED');
   }
   for(const [method,route,body]of scopeReadOnly?[]:routes.slice(9)){const response=await request(method,route,body,session);report.blockers.push({actorId:profile.id,path:routePrefix+route,observedStatus:response.status,code:response.body?.errors?.[0]?.Code??null,reason:'Readiness observation, not a positive existing-data acceptance claim'});}
  }
  after=snapshot();report.processingDataUnchanged=sha(JSON.stringify(before))===sha(JSON.stringify(after));requireCondition(report.processingDataUnchanged,'EXISTING_PROCESSING_ROWS_CHANGED');report.status='probe_completed_acceptance_pending';
 }catch(error){fs.writeFileSync(path.join(privateDir,'failure.private.json'),JSON.stringify(sanitize({name:error.name,code:error.code??null,message:error.message,stack:error.stack}),null,2));report.status='failed';report.failure=/^[A-Z][A-Z0-9_]+$/.test(error.message)?error.message:'EXISTING_PROBE_'+error.name.replace(/[^A-Za-z0-9_]/g,'');process.exitCode=1;}
 finally{
  if(api?.exitCode===null&&api.signalCode===null){api.kill();for(let i=0;i<100&&api.exitCode===null&&api.signalCode===null;i++)await sleep(100);}report.ownedHostStopped=!api||api.exitCode!==null||api.signalCode!==null;
  if(before&&!after)try{after=snapshot();report.processingDataUnchanged=sha(JSON.stringify(before))===sha(JSON.stringify(after));}catch{report.afterSnapshotFailed=true;}
  report.finishedAtUtc=new Date().toISOString();
  for(const [file,value]of [['resultado.json',report],['tablas-antes.json',before??null],['tablas-despues.json',after??null],['intercambios-http.json',report.http]])fs.writeFileSync(path.join(out,file),JSON.stringify(sanitize(value),null,2)+'\n');fs.copyFileSync(__filename,path.join(out,'runner.cjs'));
  console.log(JSON.stringify({status:report.status,failure:report.failure??null,http:report.http.length,sessions:report.sessions.length,processingDataUnchanged:report.processingDataUnchanged,ownedHostStopped:report.ownedHostStopped,evidence:path.relative(root,out)}));
 }
}
main().catch(error=>{console.error('SCRUM509_EXISTING_PROBE_FAILED_'+error.name.replace(/[^A-Za-z0-9_]/g,''));process.exitCode=1;});
