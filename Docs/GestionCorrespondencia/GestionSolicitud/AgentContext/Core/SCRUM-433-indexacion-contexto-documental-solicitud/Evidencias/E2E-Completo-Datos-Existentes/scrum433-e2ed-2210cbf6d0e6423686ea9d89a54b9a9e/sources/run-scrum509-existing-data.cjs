'use strict';
// Composición E2E-D: helpers de login/HTTP existentes, lector SQL 509 y fallo nativo 453.
// Solo el gabinete y los efectos autorizados en Plan-E2ED-PROTOCOLO.md.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto'),net=require('node:net');
const {once}=require('node:events');
const {parseJsonc}=require('./src/parseLocalJsonc.cjs');
const {resolveEnvPlaceholders,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient');
const {login}=require('./src/auth');
const ROOT=path.resolve(__dirname,'../..'),PARA433=process.argv.includes('--scrum433'),OFFICE433=PARA433&&process.argv.includes('--office'),MULTIARCHIVO433=PARA433&&process.argv.includes('--multiarchivo');
const SELECCION433=PARA433?JSON.parse(fs.readFileSync(path.join(__dirname,'fixtures',OFFICE433?'scrum-433-indexacion-office.inputs.json':MULTIARCHIVO433?'scrum-433-indexacion-multiarchivo.inputs.json':process.argv.includes('--multipagina')?'scrum-433-indexacion-multipagina.inputs.json':'scrum-433-indexacion-datos-existentes.inputs.json'),'utf8')):null;
const DOCS=path.join(ROOT,PARA433?'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud':'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac');
const PREFIX='/api/document-processing/storage',CABINET=PARA433?'CORRESPO':'PROTOCOLO',IDS=PARA433?(SELECCION433.documents||[SELECCION433]).map(d=>d.documentId):[5006,5007,5008,5009];
const OFFICE_EXECUTABLE='C:/Program Files/LibreOffice/program/soffice.com';
const sha=value=>crypto.createHash('sha256').update(value).digest('hex'),sleep=ms=>new Promise(resolve=>setTimeout(resolve,ms));
const ensure=(value,code)=>{if(!value)throw Error(code);};
const lit=value=>{ensure(/^[A-Za-z0-9_-]+$/.test(value),'SQL_LITERAL_REJECTED');return "'"+value+"'";};
const ident=value=>{ensure(/^[A-Za-z0-9_]+$/.test(value),'SQL_IDENTIFIER_REJECTED');return '`'+value+'`';};
async function main(){
 const runId=(PARA433?'scrum433-e2ed-':'scrum509-e2ed-')+crypto.randomUUID().replaceAll('-',''),scope=PARA433?runId:'scrum509-e2ed-protocolo-'+runId.slice(-16);
 const verificaEventos=process.argv.includes('--verificar-eventos');
 const preflightInvalidacion=process.argv.includes('--preflight-invalidation');
 ensure(!preflightInvalidacion||(PARA433&&!MULTIARCHIVO433&&!OFFICE433&&!verificaEventos&&!process.argv.includes('--multipagina')),'DELETE_PREFLIGHT_REQUIRES_DEFAULT_433_FIXTURE');
 ensure(!verificaEventos||(PARA433&&MULTIARCHIVO433&&!OFFICE433),'EVENT_REPLAY_REQUIRES_BOUNDED_MULTIFILE_CONTEXT');
 const planPath=path.join(DOCS,preflightInvalidacion?'32-Preflight-Invalidacion-Con-Pipeline-Real.md':verificaEventos?'30-Aceptacion-Eventos-Duplicados-Y-Tardios.md':OFFICE433?'23-Plan-E2E-Office-Real.md':MULTIARCHIVO433?'27-Validacion-Multiarchivo-Real.md':PARA433?'12-Plan-E2E-Datos-Existentes.md':'Pruebas/Plan-E2ED-PROTOCOLO.md');
 const plan={issue:'SCRUM-509',runId,scope,cabinet:CABINET,documentIds:IDS,database:'docuarchi',port:3306,actor:141,readers:[136,140],maximumDocuments:4,batchSize:1,maximumMinutes:15,approvedPlanSha256:sha(fs.readFileSync(planPath)),approvalContext:'User: continua, after the concrete PROTOCOLO plan and authorization question; this is execution approval, not OpenSpec approval',commands:['policy','pause','one backfill with replay','one resume with replay','at most one retry with replay'],originals:'read only',schemaChanges:false,rbacChanges:false,workers:'owned API, OCR DA only; no other producers during the authorized window'};
 if(PARA433){ensure(Number.isSafeInteger(SELECCION433.documentId)&&SELECCION433.documentId>0&&(SELECCION433.responseId==null||Number.isSafeInteger(SELECCION433.responseId)&&SELECCION433.responseId>0)&&[141,136].includes(SELECCION433.actorId),'SCRUM433_BOUNDED_SELECTION_REQUIRED');ensure(SELECCION433.responseId!=null||SELECCION433.request&&['RADICACION','WORKFLOW'].includes(SELECCION433.request.resolutionSource),'EXPLICIT_PRIMARY_CONTEXT_REQUIRED');ensure(IDS.length>=1&&IDS.length<=3&&new Set(IDS).size===IDS.length,'BOUNDED_REAL_CONTEXT_REQUIRED');Object.assign(plan,{issue:'SCRUM-433',selection:SELECCION433,maximumDocuments:IDS.length,readers:[SELECCION433.actorId],commands:['own policy','indexer one-document admission','real worker','index reconciliation','idempotency','ready reuse with policy disabled'],workers:OFFICE433?'owned API, Office DA only; same common dispatcher/backfill, no OCR host':'owned API, OCR DA only; no other producers during the authorized window',approvalContext:OFFICE433?'User: continua con la prueba, after authenticated discovery of CORRESPO8019; original read-only, no DDL or business permission changes.':'User: continua con la prueba completa; reuse existing E2E and real data.'});}
 if(verificaEventos){plan.commands.push('duplicate and delayed real projection events','stale projection CAS rejection with unchanged checkpoint');plan.eventReplayPlan=path.relative(ROOT,planPath).replaceAll('\\','/');}
 if(preflightInvalidacion){plan.commands=['normal login','authorized complete context reads','read-only real delete restriction pipeline'];plan.workers='owned API with OCR/Office/storage dispatch disabled';plan.additionalReadOnlyDocuments=[9701,9702];plan.maximumDocuments=3;}
 if(!process.argv.includes('--live')){console.log(JSON.stringify({status:'dry_run_no_connections_or_writes',plan},null,2));return;}
 ensure(process.argv.includes('--authorized-shared-test'),'EXPLICIT_SHARED_TEST_FLAG_REQUIRED');
 // LibreOffice crea un árbol de perfil profundo; una ruta corta evita exceder MAX_PATH en Windows.
 const out=path.join(DOCS,PARA433?'Evidencias/E2E-Completo-Datos-Existentes':'Evidencias/E2E/D',runId),owned=OFFICE433?path.join(ROOT,'.tmp/o433',runId.slice(-12)):path.join(ROOT,PARA433?'.tmp/scrum433-e2ed':'.tmp/scrum509-e2ed',runId);fs.mkdirSync(out,{recursive:true});fs.mkdirSync(owned,{recursive:true});
 const production=parseJsonc(fs.readFileSync(path.resolve(ROOT,'../DocuArchi.Api/appsettings.Production.json'),'utf8').replace(/^\uFEFF/,''));
 const connection=production.ConnectionStrings?.MySqlConnection_DA;
 ensure(typeof connection==='string'&&/(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*;/i.test(connection)&&/(?:database|initial catalog)\s*=\s*docuarchi\s*(?:;|$)/i.test(connection),'LOCAL_SOURCE_REQUIRED');
 const secrets=Object.values(production.ConnectionStrings||{}).filter(x=>typeof x==='string');if(production.Jwt?.Key)secrets.push(production.Jwt.Key);
 const report={...plan,startedAtUtc:new Date().toISOString(),status:'running',normalLogin:true,syntheticJwt:false,syntheticDocuments:false,clonedDatabase:false,mocks:false,manuallyInvokedWorkers:false,http:[],sql:[],cases:[],sessions:[],hosts:[],cleanup:{},sources:[]};
 function sanitize(v,key=''){
  if(/password|pasw|token|authorization|cookie|connectionstring|secret|email|^user$/i.test(key)&&typeof v!=='boolean')return '[OMITIDO]';
  if(Array.isArray(v))return v.map(x=>sanitize(x));
  if(v&&typeof v==='object')return Object.fromEntries(Object.entries(v).map(([k,x])=>[k,sanitize(x,k)]));
  if(typeof v==='string')return secrets.reduce((s,x)=>x?s.replaceAll(x,'[OMITIDO]'):s,v);
  return v;
 }
 function publicBody(v,location='',redactions=[]){
  if(Array.isArray(v))return v.map((x,i)=>publicBody(x,location+'['+i+']',redactions));
  if(v&&typeof v==='object')return Object.fromEntries(Object.entries(v).map(([k,x])=>{
   const field=location?location+'.'+k:k;
   if(typeof x==='string'&&/^(text|snippet|snippetText)$/i.test(k)){redactions.push({field,originalType:'string',characters:x.length,sha256:sha(Buffer.from(x))});return [k,'[TEXTO_PRIVADO]'];}
   return [k,publicBody(x,field,redactions)];
  }));
  return v;
 }
 const save=(name,value)=>fs.writeFileSync(path.join(out,name),JSON.stringify(sanitize(value),null,2)+'\n');
 save('commands.json',{actual:{executable:process.execPath,arguments:process.argv.slice(1),cwd:ROOT},...plan});
 fs.writeFileSync(path.join(ROOT,'.tmp/scrum509-e2ed-current.json'),JSON.stringify({runId,evidence:path.relative(ROOT,out),owned,scope},null,2)+'\n');
 function query(statements){
  let rows;try{rows=JSON.parse(cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'src/scrum509MysqlReadOnly.ps1')],{input:JSON.stringify({statements}),encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],timeout:90000,maxBuffer:32*1024*1024,env:{...process.env,SCRUM509_MYSQL_ADMIN_CONNECTION:connection}}));}catch(error){fs.writeFileSync(path.join(owned,'sql-failure.private.json'),JSON.stringify({statements,stderr:String(error.stderr||''),code:error.code},null,2));const missing=String(error.stderr||'').match(/Unknown column ['"]([A-Za-z0-9_.]+)['"]/)?.[1];throw Error('READ_ONLY_SQL_FAILED'+(missing?'_COLUMN_'+missing.replaceAll('.','_'):''));}
  report.sql.push(...rows);return rows;
 }
 const rows=sql=>query([sql])[0].rows;
 let metadata=[],baselineBounds,api,origin,client,admin,reader,denied,before,after,physicalBefore,lastRevision=0,policyCreated=false,fault,faultOutput='',faultError='',deadline=Infinity,currentStep='preflight';
 const runtime=path.resolve(ROOT,'../DocuArchi.Api/bin/Debug/net10.0'),binary=path.join(runtime,'DocuArchi.Api.dll'),provider='C:/Program Files/Tesseract-OCR/tesseract.exe';
 const record=(name,details)=>{report.cases.push({name,status:'passed',recordedAtUtc:new Date().toISOString(),...details});save('progreso.json',{step:currentStep,cases:report.cases,http:report.http.length});console.log('SCRUM509_E2ED_'+name);};
 const checkTime=()=>ensure(Date.now()<deadline,'EXECUTION_BUDGET_EXCEEDED');
 function physical(){
  const q=query([`SELECT ID,DISC,IDEX,PAG,DBT FROM ${CABINET}${PARA433?' WHERE ID IN ('+IDS.join(',')+')':''} ORDER BY ID`,`SELECT IDRUT,gabinete,ruta_gabi,orden_rut FROM system1rut WHERE gabinete='${CABINET}' AND tipo_rut=1 AND Est_rut=1 ORDER BY orden_rut,IDRUT`]);
  // Routes are private configuration, never copied into public SQL evidence.
  const routeRows=q[1].rows;report.sql[report.sql.length-1]={sql:q[1].sql,rows:routeRows.map(r=>({...r,ruta_gabi:'[RUTA_PRIVADA]',routeSha256:sha(Buffer.from(r.ruta_gabi))}))};
  ensure(JSON.stringify(q[0].rows.map(x=>Number(x.ID)))===JSON.stringify(IDS)&&q[0].rows.reduce((n,r)=>n+Number(r.PAG),0)===(PARA433?(SELECCION433.documents||[SELECCION433]).reduce((n,d)=>n+(OFFICE433?d.legacyPageCount:d.pages),0):17),'CABINET_SELECTION_CHANGED');ensure(routeRows.length>0,'ACTIVE_ROUTE_REQUIRED');
  const base=path.win32.resolve(routeRows[0].ruta_gabi),documents=[];
  for(const row of q[0].rows){
   const dir=path.win32.resolve(base,CABINET+row.DISC,String(row.IDEX).padStart(5,'0')),relative=path.win32.relative(base,dir);
   ensure(!relative.startsWith('..')&&!path.win32.isAbsolute(relative)&&!fs.lstatSync(dir).isSymbolicLink(),'UNSAFE_ORIGINAL_DIRECTORY');
   const stem='DIG'+String(row.ID).padStart(8,'0'),xml='FXL'+String(row.ID).padStart(8,'0')+'.xml';
   const files=fs.readdirSync(dir).filter(n=>n.toUpperCase().startsWith(stem+'.')||n.toUpperCase()===xml.toUpperCase()).sort().map(name=>{
    const file=path.win32.join(dir,name),st=fs.lstatSync(file);ensure(st.isFile()&&!st.isSymbolicLink()&&st.size<=20*1024*1024,'ORIGINAL_OUTSIDE_APPROVED_LIMIT');return {name,size:st.size,sha256:sha(fs.readFileSync(file))};
   });
   if(OFFICE433||MULTIARCHIVO433){const expected=(SELECCION433.documents||[SELECCION433]).find(d=>d.documentId===Number(row.ID))?.originalFiles;ensure(expected&&JSON.stringify(files)===JSON.stringify(expected),'APPROVED_ORIGINAL_SET_CHANGED');}else ensure(files.some(f=>f.name.toUpperCase()===xml.toUpperCase())&&files.some(f=>f.name.toUpperCase().startsWith(stem+'.')),'ORIGINAL_SET_INCOMPLETE');
   documents.push({...row,directorySha256:sha(Buffer.from(dir)),files});
  }
  return documents;
 }
 function snapshot(label){
  const safe=new Set(['id','id_permiso','id_perfil','id_Remit_Dest_Int','scope_key','cabinet','document_id','status','revision','mode','paused','profile_key','actor_id','updated_by','request_id','created_at','updated_at','operation_id','kind','target_id','backfill_id','expected_revision','manifest_id','intent_id','manifest_file_id','docproc_job_id','ocr_job_id','office_job_id','attempt_count','attempts','processed_count','skipped_count','failed_count','last_document_id','upper_document_id','last_error_code','error_code','lease_owner','lease_until','next_attempt_at','processor_type','page_number','chunk_index','char_start','char_end','chunk_hash']);
  const tables=[...new Set(metadata.map(r=>r.TABLE_NAME))];
  if(!baselineBounds){
   baselineBounds=new Map();
   const bounds=query(tables.map(table=>{const id=metadata.find(r=>r.TABLE_NAME===table&&r.COLUMN_NAME.toLowerCase()==='id')?.COLUMN_NAME;return 'SELECT CAST(COUNT(*) AS CHAR) AS row_count,'+(id?'CAST(MAX('+ident(id)+') AS CHAR)':'NULL')+' AS max_id FROM '+ident(table);}));
   tables.forEach((table,i)=>{const id=metadata.find(r=>r.TABLE_NAME===table&&r.COLUMN_NAME.toLowerCase()==='id')?.COLUMN_NAME,max=bounds[i].rows[0].max_id;ensure(!id||max===null||/^\d+$/.test(max),'NON_NUMERIC_SNAPSHOT_BOUND');baselineBounds.set(table,{id,max:max??'0',rowCount:bounds[i].rows[0].row_count});});
  }
  const statements=[],specs=tables.map(table=>{
   const cols=metadata.filter(r=>r.TABLE_NAME===table),selected=cols.filter(r=>safe.has(r.COLUMN_NAME)).map(r=>r.COLUMN_NAME);
   const hashParts=cols.map(r=>`IFNULL(CAST(${ident(r.COLUMN_NAME)} AS CHAR),'<NULL>')`).join(',');
   const bound=baselineBounds.get(table),oldWhere=bound.id?' WHERE '+ident(bound.id)+'<='+bound.max:'',rowHash='MD5(CONCAT_WS(CHAR(31),'+hashParts+'))';
   const fingerprintSql='SELECT CAST(COUNT(*) AS CHAR) AS row_count,CAST(BIT_XOR(CAST(CONV(SUBSTRING(row_hash,1,16),16,10) AS UNSIGNED)) AS CHAR) AS xor_hi,CAST(BIT_XOR(CAST(CONV(SUBSTRING(row_hash,17,16),16,10) AS UNSIGNED)) AS CHAR) AS xor_lo,CAST(COALESCE(SUM(CRC32(row_hash)),0) AS CHAR) AS hash_crc_sum FROM (SELECT '+rowHash+' AS row_hash FROM '+ident(table)+oldWhere+') fingerprint_rows';
   const index=statements.length;statements.push(fingerprintSql);
   const addedSql=bound.id?'SELECT '+(selected.length?selected.map(ident).join(',')+',':'')+'CAST('+rowHash+' AS CHAR) AS row_hash FROM '+ident(table)+' WHERE '+ident(bound.id)+'>'+bound.max+' ORDER BY '+ident(bound.id)+' LIMIT 1001':null;
   if(addedSql)statements.push(addedSql);
   return {table,bound,index,fingerprintSql,addedSql};
  });
  const executed=query(statements),result=specs.map(s=>{const added=s.addedSql?executed[s.index+1].rows:[];ensure(added.length<=1000,'ADDED_ROWS_EXCEED_PLAN_CAPTURE_LIMIT');return {table:s.table,preexistingIdCeiling:s.bound.id?s.bound.max:null,preexistingRowCount:s.bound.rowCount,fingerprintSql:s.fingerprintSql,fingerprint:executed[s.index].rows[0],addedRowsSql:s.addedSql,rows:added};});
  save('tablas-'+label+'.json',result);return result;
 }
 function foreignPending(){
  const r=query([`SELECT j.id,j.status FROM ra_ocr_job j WHERE j.status IN ('queued','retry_pending') AND NOT EXISTS (SELECT 1 FROM ra_docproc_storage_dispatch d JOIN ra_docproc_storage_intent i ON i.id=d.intent_id WHERE d.ocr_job_id=j.id AND i.scope_key=${lit(scope)})`,OFFICE433?`SELECT j.id,j.status FROM ra_office_job j WHERE j.status IN ('queued','processing','retry_pending') AND NOT EXISTS (SELECT 1 FROM ra_docproc_storage_dispatch d JOIN ra_docproc_storage_intent i ON i.id=d.intent_id WHERE d.office_job_id=j.id AND i.scope_key=${lit(scope)})`:`SELECT id,status FROM ra_office_job WHERE status IN ('queued','retry_pending')`]);
  ensure(r.every(x=>x.rows.length===0),'FOREIGN_PENDING_JOBS_DETECTED');
 }
 async function stop(){
  if(api?.exitCode===null&&api.signalCode===null){api.kill();await Promise.race([once(api,'exit'),sleep(6000)]);ensure(api.exitCode!==null||api.signalCode!==null,'OWNED_API_STOP_FAILED');}
 }
 async function start(workers=false){
  await stop();if(workers)foreignPending();
  const env={...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',DbEngine:'mysql',EmailDispatch__EnableDispatchService:'false',EmailDispatch__Broker__UseAzureServiceBus:'false',Radicacion__E2ERequestDump__Enabled:'false',DocumentProcessing__StorageIntegration__Enabled:'true',DocumentProcessing__StorageIntegration__BaseScopes__DA:scope,DocumentProcessing__StorageIntegration__Dispatch__Enabled:workers?'true':'false',DocumentProcessing__StorageIntegration__Dispatch__BatchSize:'1',DocumentProcessing__StorageIntegration__Dispatch__MaxTransientAttempts:'1',DocumentProcessing__StorageIntegration__Dispatch__MaxConcurrentDocuments:'1',DocumentProcessing__OcrWorker__Enabled:workers&&!OFFICE433?'true':'false',DocumentProcessing__OcrWorker__DefaultDbAlias:'DA',DocumentProcessing__OcrWorker__PollIntervalSeconds:'1',DocumentProcessing__OcrWorker__MaxBatchSize:'1',DocumentProcessing__OfficeWorker__Enabled:workers&&OFFICE433?'true':'false',RespuestaHistoricalContext__DocumentExtraction__Ocr__Enabled:'true',RespuestaHistoricalContext__DocumentExtraction__Ocr__TesseractExecutablePath:provider,RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactsRootPath:path.join(owned,'native'),RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactStorage__RootPath:path.join(owned,'ocr'),RuntimePaths__Root:path.join(owned,'runtime'),DataProtection__KeysPath:path.join(owned,'keys'),Logging__LogLevel__Default:'Warning'};
  if(PARA433){env.Logging__EventLog__LogLevel__Default='None';env.RespuestaHistoricalContext__DocumentExtraction__Ocr__OcrMyPdfExecutablePath='C:/Python314/Scripts/ocrmypdf.exe';env.RespuestaHistoricalContext__DocumentExtraction__Ocr__GhostscriptExecutablePath='C:/Program Files/gs/gs10.07.1/bin/gswin64c.exe';}
  if(OFFICE433){Object.assign(env,{DocumentProcessing__OfficeWorker__DefaultDbAlias:'DA',DocumentProcessing__OfficeWorker__PollIntervalSeconds:'1',DocumentProcessing__OfficeWorker__MaxBatchSize:'1',RespuestaHistoricalContext__DocumentExtraction__Office__EnableLegacyDocConversion:'true',RespuestaHistoricalContext__DocumentExtraction__Office__ArtifactsRoot:path.join(owned,'office'),RespuestaHistoricalContext__DocumentExtraction__Office__ArtifactStorage__RootPath:path.join(owned,'office'),RespuestaHistoricalContext__DocumentExtraction__Office__LibreOfficeExecutablePath:OFFICE_EXECUTABLE});}
  for(const key of Object.keys(env))if(/^ConnectionStrings__/i.test(key)||/^DocumentProcessing__StorageIntegration__BaseScopes__/i.test(key))delete env[key];
  env.DocumentProcessing__StorageIntegration__BaseScopes__DA=scope;
  for(const [k,v]of Object.entries(production.ConnectionStrings))env['ConnectionStrings__'+k]=v;
  for(const name of ['Temp','Uploads','Avatars','Exports','Logs']){const p=path.join(owned,name);fs.mkdirSync(p,{recursive:true});env['StoragePaths__'+name]=p;}
  const log=fs.openSync(path.join(owned,'api.private.log'),'a');api=cp.spawn('dotnet',[binary,'--urls',origin,'--environment','Production'],{cwd:path.resolve(ROOT,'../DocuArchi.Api'),env,windowsHide:true,stdio:['ignore',log,log]});fs.closeSync(log);
  fs.writeFileSync(path.join(owned,'owner.json'),JSON.stringify({scenario:'scrum509-existing',runnerPid:process.pid,apiPid:api.pid,runId,scope}));report.hosts.push({pid:api.pid,workers,startedAtUtc:new Date().toISOString()});
  let ready=false;for(let i=0;i<160;i++){ensure(api.exitCode===null&&api.signalCode===null,'OWNED_API_EXITED');try{const res=await fetch(origin+'/swagger/v1/swagger.json',{signal:AbortSignal.timeout(1000)});if(res.ok){ready=true;break;}}catch{}await sleep(250);}ensure(ready,'OWNED_API_NOT_READY');
 }
 async function request(label,method,route,expected,body,session=admin){
  currentStep=label;checkTime();const correlation=runId+'-'+report.http.length,startedAtUtc=new Date().toISOString();
  const response=await client.request({method,url:origin+PREFIX+route,headers:{'Content-Type':'application/json','X-Correlation-ID':correlation,...(session?{Authorization:'Bearer '+session.token}:{})},data:body});
  const redactions=[],bodyForEvidence=publicBody(response.data,'',redactions),url=new URL(origin+PREFIX+route),term=url.searchParams.get('query');
  if(term!==null)url.searchParams.set('query','[TEXTO_PRIVADO]');
  report.http.push({label,startedAtUtc,input:{method,path:url.pathname+url.search,querySha256:term===null?undefined:sha(Buffer.from(term)),actorId:session?.actor??null,body:body??null,headers:{'X-Correlation-ID':correlation}},output:{status:response.statusCode,durationMs:response.durationMs,headers:{'Content-Type':response.headers?.['content-type']??null,'X-Correlation-ID':response.headers?.['x-correlation-id']??null,Location:response.headers?.location??null},body:bodyForEvidence,redactions}});
  save('intercambios-http.json',report.http);ensure(response.statusCode===expected,'HTTP_'+label.replace(/[^A-Za-z0-9_]/g,'_')+'_EXPECTED_'+expected+'_OBSERVED_'+response.statusCode);return {data:response.data?.data,body:response.data,location:response.headers?.location};
 }
 async function authenticate(actor,alias,rbac=false){
  const file=path.join(__dirname,rbac?'config.scrum504.local.json':'config.local.json'),config=JSON.parse(fs.readFileSync(file,'utf8').replace(/^\uFEFF/,'')),selected=alias?configForAuthProfile(config,alias):config;
  const cfg=resolveEnvPlaceholders({baseUrl:origin,auth:selected.auth,probe:{timeoutMs:45000,disableKeepAlive:true}});if(cfg.auth.body.Password)secrets.push(cfg.auth.body.Password);
  const captured={request:async options=>{const response=await client.request(options);report.http.push({label:'normal_login_'+actor,input:{method:options.method,path:new URL(options.url).pathname,body:sanitize(options.data)},output:{status:response.statusCode,durationMs:response.durationMs,body:sanitize(response.data)}});return response;}};
  const value=await login(cfg,captured);secrets.push(value.token);const claims=JSON.parse(Buffer.from(value.token.split('.')[1],'base64url').toString('utf8'));ensure(claims.uid===String(actor)&&claims.defaulalias==='DA'&&claims.emp==='2'&&claims.mod==='12','LOGIN_CONTEXT_CHANGED');
  const permissions=Array.isArray(claims.perm)?claims.perm:claims.perm?[claims.perm]:[],caps=['CONSULTAR','CONFIGURAR','OPERAR'].map(x=>'ADM_PROCESAMIENTO_ALMACENAMIENTO_'+x);
  ensure(actor===141?caps.every(x=>permissions.includes(x)):caps.every(x=>!permissions.includes(x)),'LOGIN_CAPABILITIES_CHANGED');report.sessions.push({actor,IdUsuarioDa:claims.IdUsuarioDa,permissions:permissions.filter(x=>caps.includes(x)),normalLogin:true});return {actor,token:value.token};
 }
 const policy=()=>request('read_policy','GET','/policy?gabinete='+CABINET,200);
 const operation=id=>request('operation_status','GET','/operations/'+id,200);
 async function setPolicy(mode){const result=await request('policy_'+mode,'PUT','/policy',200,{gabinete:CABINET,mode,profileKey:mode==='enabled'?(PARA433?SELECCION433.profileKey:'image-raster-default'):null,expectedRevision:lastRevision});lastRevision=result.data.revision;policyCreated=true;return result;}
 async function pause(value){const result=await request('pause_'+value,'PUT','/pause',200,{gabinete:CABINET,paused:value,expectedRevision:lastRevision});lastRevision=result.data.revision;return result;}
 try{
  if(OFFICE433)ensure(fs.existsSync(OFFICE_EXECUTABLE),'NATIVE_LIBREOFFICE_CONSOLE_REQUIRED');
  if(!OFFICE433)ensure(fs.existsSync(provider),'NATIVE_TESSERACT_REQUIRED');report.provider={processor:OFFICE433?'OFFICE':'OCR',executableSha256:sha(fs.readFileSync(OFFICE433?OFFICE_EXECUTABLE:provider))};
  report.runtimeAssemblies={};for(const name of ['DocuArchi.Api','DocuArchiCore.Abstractions','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'])report.runtimeAssemblies[name]=sha(fs.readFileSync(path.join(runtime,name+'.dll')));
  for(const source of ['Tools/e2e-agent/run-scrum509-existing-data.cjs','Tools/e2e-agent/src/scrum453PauseOwnedProvider.ps1','Tools/e2e-agent/src/scrum509MysqlReadOnly.ps1','Tools/e2e-agent/src/auth.js','Tools/e2e-agent/src/httpClient.js',...(PARA433?['Tools/e2e-agent/src/scrum433IndexacionExistente.cjs','tests/TramiteDiasVencimiento.Tests/SolicitudIndexacionWorkerE2ETests.cs','tests/TramiteDiasVencimiento.Tests/ComposicionIndexacionReal.cs']:[])]){const file='sources/'+path.basename(source)+(source.endsWith('.cs')?'.txt':'');fs.mkdirSync(path.dirname(path.join(out,file)),{recursive:true});fs.copyFileSync(path.join(ROOT,source),path.join(out,file));report.sources.push({source,file,sha256:sha(fs.readFileSync(path.join(ROOT,source)))});}
  const profileKey=PARA433?SELECCION433.profileKey:'image-raster-default',engineId=PARA433?SELECCION433.engineId:2;
  const initial=query(["SELECT DATABASE() AS name,@@port AS port",`SELECT profile_key,engine_config_id,is_active FROM ${OFFICE433?'ra_office_profile_config':'ra_ocr_profile_config'} WHERE profile_key=${lit(profileKey)}`,`SELECT id,provider,timeout_seconds,is_active FROM ${OFFICE433?'ra_office_engine_config':'ra_ocr_engine_config'} WHERE id=${engineId}`,`SELECT id FROM ra_docproc_storage_policy WHERE scope_key=${lit(scope)}`,"SELECT TABLE_NAME,COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (TABLE_NAME REGEXP '^ra_(docproc|ocr|office)_' OR "+(PARA433?"TABLE_NAME LIKE 'ra_contex_solic_%' OR ":'')+"TABLE_NAME IN ('adm_permiso','adm_perfil','adm_perfil_permiso','adm_usuario_perfil','"+CABINET+"')) ORDER BY TABLE_NAME,ORDINAL_POSITION"]);
  ensure(initial[0].rows[0].name==='docuarchi'&&Number(initial[0].rows[0].port)===3306,'WRONG_DATABASE');ensure(initial[1].rows.length===1&&initial[1].rows[0].is_active&&Number(initial[1].rows[0].engine_config_id)===engineId,'IMAGE_PROFILE_UNAVAILABLE');
  const engine=initial[2].rows[0];ensure(engine?.is_active&&engine.provider===(PARA433?SELECCION433.provider:'TesseractLocal')&&engine.timeout_seconds>0&&engine.timeout_seconds<=(PARA433?1800:350),'APPROVED_NATIVE_ENGINE_UNAVAILABLE');ensure(initial[3].rows.length===0,'OWNED_SCOPE_ALREADY_EXISTS');metadata=initial[4].rows;
  physicalBefore=physical();save('originales-antes.json',physicalBefore);foreignPending();before=snapshot('antes');
  const port=await new Promise(resolve=>{const listener=net.createServer();listener.listen(0,'127.0.0.1',()=>{const value=listener.address().port;listener.close(()=>resolve(value));});});origin='http://127.0.0.1:'+port;client=createHttpClient({probe:{timeoutMs:45000,disableKeepAlive:true}});
  await start(false);admin=await authenticate(141);
  if(PARA433){
   const actor=SELECCION433.actorId===141?admin:await authenticate(136,'carolina');deadline=Date.now()+15*60*1000;
   await require('./src/scrum433IndexacionExistente.cjs').ejecutar({root:ROOT,selection:SELECCION433,scope,runId,owned,out,report,production,actor,admin,client,origin,query,save,record,request,setPolicy,start,stop,snapshot,foreignPending,ensure});
   report.status='passed';return;
  }
  reader=await authenticate(136,'carolina');denied=await authenticate(140,'rbacConsulta',true);
  for(const session of [admin,reader,denied]){
   const visible=session.actor!==140;
   await request('initial_text_'+session.actor,'GET','/documents/5009/text?gabinete='+CABINET,visible?200:404,undefined,session);
   await request('initial_search_'+session.actor,'GET','/search?gabinete='+CABINET+'&documentId=5009&query=DOCUMENTO&pageSize=1',visible?200:404,undefined,session);
  }
  await request('reader_admin_denied','GET','/policy?gabinete='+CABINET,403,undefined,reader);
  ensure((await policy()).data.revision===0,'NEW_SCOPE_POLICY_NOT_EMPTY');record('PREFLIGHT',{documents:4,originalsHashed:true,queuesClear:true,approvedPlanSha256:plan.approvedPlanSha256});
  deadline=Date.now()+15*60*1000;
  await setPolicy('enabled');const staleRevision=lastRevision;await pause(true);
  await request('stale_policy_revision','PUT','/policy',409,{gabinete:CABINET,mode:'disabled',expectedRevision:staleRevision});record('POLICY_PAUSE',{lastRevision});
  const backfillBody={gabinete:CABINET,batchSize:1,idempotencyKey:runId+'-backfill'};
  const accepted=await request('backfill_accept','POST','/backfills',202,backfillBody),operationId=accepted.data.operationId;report.backfillOperationId=operationId;
  ensure(accepted.location===accepted.data.statusUrl&&accepted.data.status==='paused','PAUSED_DURABLE_ACCEPTANCE_REQUIRED');
  ensure((await request('backfill_replay','POST','/backfills',202,backfillBody)).data.operationId===operationId,'BACKFILL_REPLAY_ID_CHANGED');
  const paused=(await operation(operationId)).data;await start(false);const restarted=(await operation(operationId)).data;
  ensure(restarted.checkpoint===paused.checkpoint&&restarted.revision===paused.revision,'CHECKPOINT_CHANGED_ACROSS_RESTART');record('BACKFILL_DURABLE_RESTART',{operationId,checkpoint:restarted.checkpoint,revision:restarted.revision});
  snapshot('admitida-pausada');
  await start(true);
  const faultScript=path.join(__dirname,'src/scrum453PauseOwnedProvider.ps1');fault=cp.spawn('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',faultScript,'-ApiProcessId',String(api.pid),'-OwnedStorageRoot',owned,'-ExpectedApiBinaryPath',binary,'-ExpectedApiBinarySha256',report.runtimeAssemblies['DocuArchi.Api'],'-RunnerProcessId',String(process.pid),'-Scenario','scrum509-existing','-HoldSeconds',String(Number(engine.timeout_seconds)+5),'-ExpectedProviderPath',provider,'-ExpectedProviderSha256',report.provider.executableSha256],{windowsHide:true,stdio:['ignore','pipe','pipe']});
  fault.stdout.on('data',b=>faultOutput+=b);fault.stderr.on('data',b=>faultError+=b);
  for(let i=0;i<120&&!faultOutput.includes('WATCH_READY')&&fault.exitCode===null;i++)await sleep(100);ensure(faultOutput.includes('WATCH_READY'),'PROVIDER_WATCH_NOT_READY');
  await pause(false);const resumeRevision=(await operation(operationId)).data.revision,resumeBody={expectedRevision:resumeRevision,idempotencyKey:runId+'-resume'};
  ensure((await request('resume_accept','POST','/operations/'+operationId+'/resume',202,resumeBody)).data.operationId===operationId,'RESUME_CHANGED_ORIGINAL_ID');
  ensure((await request('resume_replay','POST','/operations/'+operationId+'/resume',202,resumeBody)).data.operationId===operationId,'RESUME_REPLAY_CHANGED_ID');
  record('RESUME_ACCEPTED',{operationId,revision:resumeRevision});
  let failed,complete;
  while(Date.now()<deadline){
   foreignPending();const state=(await operation(operationId)).data;report.backfillObserved=state;
   const intents=(await request('poll_intents','GET','/intents?gabinete='+CABINET+'&pageSize=25',200)).data.items;failed=intents.find(x=>x.status==='failed');
   if(state.status==='completed')complete=state;
   if(failed&&complete)break;
   if(fault.exitCode!==null&&!faultOutput.includes('OWNED_PROVIDER_SUSPENDED')&&complete)throw Error('APPROVED_NATIVE_FAULT_NOT_OBSERVED');
   await sleep(1000);
  }
  ensure(complete,'BACKFILL_DID_NOT_FINISH');record('BACKFILL_COMPLETED',{observed:complete});
  if(fault.exitCode===null)await Promise.race([once(fault,'exit'),sleep(Number(engine.timeout_seconds)*1000+15000)]);
  report.providerFault={exitCode:fault.exitCode,suspended:faultOutput.includes('OWNED_PROVIDER_SUSPENDED'),safeCodes:[...new Set(faultError.match(/SCRUM(?:453|509)_[A-Z0-9_]+/g)||[])]};
  ensure(report.providerFault.suspended&&fault.exitCode===0&&failed,'REAL_RETRYABLE_TIMEOUT_NOT_OBSERVED');
  await start(false);
  const jobsBefore=rows(`SELECT d.docproc_job_id,d.ocr_job_id,j.attempt_count,j.error_code,CAST(MD5(j.selected_config_json) AS CHAR) AS config_hash FROM ra_docproc_storage_dispatch d JOIN ra_ocr_job j ON j.id=d.ocr_job_id WHERE d.intent_id=${Number(failed.intentId)}`);ensure(jobsBefore.length>0,'RETRY_JOB_REQUIRED');report.retryJobsBefore=jobsBefore;
  const latest=(await request('failed_intent','GET','/intents/'+failed.intentId,200)).data,retryBody={expectedRevision:latest.revision,idempotencyKey:runId+'-retry'};
  const retry=await request('retry_accept','POST','/intents/'+failed.intentId+'/retry',202,retryBody),retryId=retry.data.operationId;report.retryOperationId=retryId;
  ensure((await request('retry_replay','POST','/intents/'+failed.intentId+'/retry',202,retryBody)).data.operationId===retryId,'RETRY_REPLAY_CHANGED_ID');
  snapshot('retry-admitido');await start(true);
  let recovered;while(Date.now()<deadline){foreignPending();recovered=(await operation(retryId)).data;if(['completed','failed','cancelled'].includes(recovered.status))break;await sleep(1000);}
  report.retryRecovered=recovered;ensure(recovered?.status==='completed','REAL_RETRY_RECOVERY_NOT_COMPLETED');
  await stop();await start(false);
  const jobsAfter=rows(`SELECT d.docproc_job_id,d.ocr_job_id,j.attempt_count,j.error_code,CAST(MD5(j.selected_config_json) AS CHAR) AS config_hash FROM ra_docproc_storage_dispatch d JOIN ra_ocr_job j ON j.id=d.ocr_job_id WHERE d.intent_id=${Number(failed.intentId)}`);report.retryJobsAfter=jobsAfter;
  ensure(jobsAfter.length===jobsBefore.length&&jobsAfter.every((r,i)=>r.docproc_job_id===jobsBefore[i].docproc_job_id&&r.ocr_job_id===jobsBefore[i].ocr_job_id&&r.config_hash===jobsBefore[i].config_hash)&&jobsAfter.some((r,i)=>r.attempt_count>jobsBefore[i].attempt_count),'RETRY_DID_NOT_PRESERVE_JOBS_AND_CONFIG');
  record('RETRY_RECOVERED',{intentId:failed.intentId,operationId:retryId,sameJobs:true,sameSelectedConfiguration:true});
  for(const session of [admin,reader,denied]){
   const visible=session.actor!==140,result=await request('final_text_'+session.actor,'GET','/documents/'+latest.documentId+'/text?gabinete='+CABINET,visible?200:404,undefined,session);
   if(visible)ensure(result.data.availability==='ready'&&result.data.fragments.length>0,'READY_DOCUMENT_TEXT_REQUIRED');
   const term=visible?result.data.fragments.map(x=>x.text).join(' ').match(/[A-Za-z]{4,}/)?.[0]:'DOCUMENTO';ensure(term,'SEARCH_TERM_NOT_AVAILABLE');
   const searched=await request('final_search_'+session.actor,'GET','/search?gabinete='+CABINET+'&documentId='+latest.documentId+'&query='+encodeURIComponent(term)+'&pageSize=1',visible?200:404,undefined,session);
   // Query term can contain business text: redact the literal in public URLs after receiving the actual request.
   if(visible){const item=report.http.at(-1);item.input.path=item.input.path.replace('query='+encodeURIComponent(term),'query=[TEXTO_PRIVADO]');item.input.querySha256=sha(Buffer.from(term));ensure(searched.data.total>0&&searched.data.items.length>0,'REAL_SEARCH_MATCH_REQUIRED');}
  }
  record('EXISTING_DOCUMENT_TEXT_AND_ACL',{documentId:latest.documentId,administrativeAndDocumentaryReaders:true,deniedActor:140});
  report.status='passed';
 }catch(error){report.status='failed';report.failedStep=currentStep;report.failure=/^[A-Z][A-Za-z0-9_]+$/.test(error.message)?error.message:'E2ED_'+error.name;fs.writeFileSync(path.join(owned,'failure.private.json'),JSON.stringify({name:error.name,message:error.message,stack:error.stack},null,2));process.exitCode=1;}
 finally{
  // The bounded provider helper releases its process in finally; never terminate that helper while it owns a suspension.
  try{if(fault?.exitCode===null)await Promise.race([once(fault,'exit'),sleep(1000)]);await stop();}catch{report.cleanup.stopFailed=true;}
  const oldDeadline=deadline;deadline=Infinity;
  if(policyCreated)try{
   await start(false);snapshot('antes-restauracion');await setPolicy('inherit');await pause(false);report.cleanup.policyRestored=true;report.cleanup.finalRevision=lastRevision;
  }catch(error){report.cleanup.policyRestored=false;report.cleanup.failure=/^[A-Z][A-Za-z0-9_]+$/.test(error.message)?error.message:'RESTORATION_FAILED';process.exitCode=1;report.status='failed';}
  try{await stop();report.cleanup.ownedHostStopped=!api||api.exitCode!==null||api.signalCode!==null;}catch{report.cleanup.ownedHostStopped=false;process.exitCode=1;}
  deadline=oldDeadline;
  try{
   if(metadata.length){after=snapshot('despues');if(before){report.cleanup.preexistingRowsPreserved=before.every(t=>JSON.stringify(t.fingerprint)===JSON.stringify(after.find(x=>x.table===t.table)?.fingerprint));ensure(report.cleanup.preexistingRowsPreserved,'PREEXISTING_ROWS_CHANGED');}}
   if(physicalBefore){const afterPhysical=physical();save('originales-despues.json',afterPhysical);report.cleanup.originalsUnchanged=JSON.stringify(afterPhysical)===JSON.stringify(physicalBefore);ensure(report.cleanup.originalsUnchanged,'ORIGINAL_DOCUMENTS_CHANGED');}
  }catch(error){report.cleanup.verificationFailure=/^[A-Z][A-Za-z0-9_]+$/.test(error.message)?error.message:'CLEANUP_CHECK_FAILED';report.status='failed';process.exitCode=1;}
  report.finishedAtUtc=new Date().toISOString();report.cleanup.auditAndDerivedRowsRetained=true;save('resultado.json',report);save('intercambios-http.json',report.http);save('entradas-http.json',report.http.map(x=>x.input));save('salidas-http.json',report.http.map(x=>x.output));
  save('manifiesto.json',{issue:'SCRUM-509',status:report.status,artifacts:fs.readdirSync(out).filter(n=>fs.statSync(path.join(out,n)).isFile()).map(file=>({file,sha256:sha(fs.readFileSync(path.join(out,file)))}))});
  console.log(JSON.stringify({status:report.status,failure:report.failure,cases:report.cases.length,http:report.http.length,cleanup:report.cleanup,evidence:path.relative(ROOT,out)}));
 }
}
main().catch(error=>{console.error('SCRUM509_E2ED_BOOTSTRAP_'+error.name);process.exitCode=1;});
