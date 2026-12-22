'use strict';
// Autorización explícita y exclusiva: reemplazo/borrado CORRESPO10077. Sin SQL de escritura.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),net=require('node:net'),crypto=require('node:crypto');
const {once}=require('node:events');
const {parseJsonc}=require('./src/parseLocalJsonc.cjs');
const {resolveEnvPlaceholders,configForAuthProfile}=require('./src/config');
const {createHttpClient}=require('./src/httpClient');
const {login}=require('./src/auth');
const {leerSql}=require('./run-scrum495-contextos-real.cjs');
const ROOT=path.resolve(__dirname,'../..'),API=path.resolve(ROOT,'../DocuArchi.Api'),DOCS=path.join(ROOT,'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud');
const FIXTURE=JSON.parse(fs.readFileSync(path.join(__dirname,'fixtures/scrum-433-invalidacion-10077.inputs.json'),'utf8'));
const TARGET=10077,CABINET='CORRESPO',EXPECTED='ee04845438bd9d8670a3a3f21f53d0dc071f6b6483b235c8e28f45a033d1d299';
const sha=value=>crypto.createHash('sha256').update(value).digest('hex'),delay=ms=>new Promise(r=>setTimeout(r,ms));
function ensure(value,code){if(!value)throw Error(code);}
async function main(){
 const runId='scrum433-m10077-'+crypto.randomUUID().replaceAll('-',''),planFile=path.join(DOCS,'33-Plan-Invalidacion-Real-CORRESPO-10077.md');
 const plan={runId,scope:FIXTURE.scope,baselineContextId:44,cabinet:CABINET,documentId:TARGET,actorId:141,originalExpectedSha256:EXPECTED,authorization:'User autorizado after explicit CORRESPO10077 replacement/deletion question',businessPermissionChanges:false,schemaChanges:false,sqlWrites:false,indexReconciliationUsesProductionRepositories:true,approvedPlanSha256:sha(fs.readFileSync(planFile))};
 if(!process.argv.includes('--live')){console.log(JSON.stringify({status:'dry_run_no_connections_or_writes',plan},null,2));return;}
 ensure(process.argv.includes('--authorized-existing-document'),'EXPLICIT_DOCUMENT_MUTATION_FLAG_REQUIRED');
 ensure(FIXTURE.documentId===10077&&FIXTURE.contextId===44&&FIXTURE.intentId===33&&FIXTURE.operatorId===141&&FIXTURE.readerId===136&&/^scrum433-e2ed-[a-f0-9]{32}$/.test(FIXTURE.scope),'REVIEWED_BASELINE_REQUIRED');
 const owned=path.join(ROOT,'.tmp/m433',runId.slice(-12)),out=path.join(DOCS,'Evidencias/Mutacion-10077',runId);fs.mkdirSync(owned,{recursive:true});fs.mkdirSync(out,{recursive:true});
 fs.writeFileSync(path.join(ROOT,'.tmp/cierre433/mutacion10077-current.json'),JSON.stringify({runId,scope:FIXTURE.scope,owned,evidence:path.relative(ROOT,out)},null,2)+'\n');
 const production=parseJsonc(fs.readFileSync(path.join(API,'appsettings.Production.json'),'utf8')),connection=production.ConnectionStrings?.MySqlConnection_DA;
 ensure(typeof connection==='string'&&/(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*;/i.test(connection)&&/(?:database|initial catalog)\s*=\s*docuarchi\s*(?:;|$)/i.test(connection),'LOCAL_DOCUARCHI_REQUIRED');
 const secrets=Object.values(production.ConnectionStrings||{}).filter(x=>typeof x==='string');if(production.Jwt?.Key)secrets.push(production.Jwt.Key);
 const report={...plan,status:'running',startedAtUtc:new Date().toISOString(),normalLogin:false,syntheticJwt:false,clonedDatabase:false,mocks:false,ddlExecuted:false,http:[],cases:[],cleanup:{},sourceHashes:{},sourceContextIndexInvalidationProven:false,baselineScope:FIXTURE.scope,baselineContext:44};
 function sanitize(v,key=''){
  if(/password|pasw|token|authorization|cookie|connectionstring|secret|email|^user$|^login$/i.test(key)&&typeof v!=='boolean')return '[OMITIDO]';
  if(/rutaarchivofinal|rutarespaldo|rutdocu/i.test(key))return '[RUTA_PRIVADA]';
  if(Array.isArray(v))return v.map(x=>sanitize(x));
  if(v&&typeof v==='object')return Object.fromEntries(Object.entries(v).map(([k,x])=>[k,sanitize(x,k)]));
  if(typeof v==='string'){let s=secrets.reduce((s,x)=>x?s.replaceAll(x,'[OMITIDO]'):s,v);s=s.replace(/[A-Za-z]:[\\/][^\r\n"<>|]*/g,'[RUTA_PRIVADA]');return s;}
  return v;
 }
 const save=(file,v)=>fs.writeFileSync(path.join(out,file),JSON.stringify(sanitize(v),null,2)+'\n');
 fs.copyFileSync(planFile,path.join(out,'plan-ejecutado.md'));save('commands.json',{actual:{executable:process.execPath,arguments:process.argv.slice(1)},plan});
 for(const source of ['Tools/e2e-agent/run-scrum433-invalidacion10077-real.cjs','tests/TramiteDiasVencimiento.Tests/SolicitudIndexacionWorkerE2ETests.cs','tests/TramiteDiasVencimiento.Tests/ComposicionIndexacionReal.cs','Tools/e2e-agent/fixtures/scrum-433-invalidacion-10077.inputs.json','Tools/e2e-agent/src/auth.js','Tools/e2e-agent/src/httpClient.js','Tools/e2e-agent/run-scrum495-contextos-real.cjs'])report.sourceHashes[source]=sha(fs.readFileSync(path.join(ROOT,source)));
 const runtime=path.join(API,'bin/Debug/net10.0');report.runtimeAssemblies=Object.fromEntries(['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'].map(n=>[n,sha(fs.readFileSync(path.join(runtime,n+'.dll')))]));
 const queries=[
  'SELECT ID,DISC,IDEX,PAG,ENLASE,ID_INVENTARIO_DOCUMENTAL,ID_EXPEDIENTE,ESTADO_FIRMA_DIGITAL FROM CORRESPO WHERE ID=10077',
  'SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL,ID_DOCUMENTO_DOCUARCHI_ALMACEN,NOMBRE_GABINETE,RADICADO_DOCUMENTO,EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE,ESTADO_ELIMINA_PRODUCION_DOCUMENTAL,ESTADO_FIRMA_DIGITAL FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=23367',
  'SELECT id,context_status,inventory_complete,documents_found,documents_ready,documents_excluded,documents_stale,context_version FROM ra_contex_solic_context_index WHERE id=44',
  'SELECT id,scope_key,cabinet,document_id,status,revision,manifest_id,content_version,dedupe_key,last_error_code FROM ra_docproc_storage_intent WHERE id=33',
  'SELECT id,context_id,id_documento,extraction_status,source_version,extraction_ref,fragment_count,metadata_json FROM ra_contex_solic_document_index WHERE id=72 AND context_id=44',
  "SELECT Id_log_docuarchi AS audit_id,id_tran,GABINETE,desc_op,MODULO_REGISTRO,DATE_TRANS,HORA_REGISTRO,MD5(CAMPOS) AS fields_hash FROM logdocuarchi WHERE id_tran=10077 AND UPPER(GABINETE)='CORRESPO' ORDER BY DATE_TRANS,HORA_REGISTRO,Id_log_docuarchi",
  "SELECT COUNT(*) AS context_document_count FROM CORRESPO WHERE ENLASE='2600466700160'",
  'SELECT f.id,f.fragment_id,f.extraction_ref,f.source_file_ref,f.page_number FROM ra_contex_solic_document_fragment f WHERE f.document_context_id=72 ORDER BY f.id',
  "SELECT id,event_status,retry_count,next_attempt_at,lease_owner,lease_until,error_code FROM ra_contex_solic_document_event WHERE context_id=44 AND event_type='solicitud-reconcile' ORDER BY id",
  "SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key='"+FIXTURE.scopeHash+"' ORDER BY id"
 ];
 function snapshot(label){const rows=leerSql(connection,queries);save('tablas-'+label+'.json',{readOnly:true,queries:queries.map((query,i)=>({query,rows:rows[i]}))});return rows;}
 let host,origin,session,readerToken,targetPath,xmlPath,original,xmlOriginal,changed=false,deleted=false,phase='preflight',client;
 async function request(label,method,route,data,expected=[200],headers={}){
  phase=label;const requestId=runId+'-'+report.http.length;
  const response=await client.request({method,url:origin+route,headers:{'Content-Type':'application/json','X-Correlation-ID':requestId,...(session?{Authorization:'Bearer '+session}:{}),...headers},data});
  report.http.push({label,input:{method,path:route,actorId:session===readerToken?136:141,requestId,body:Buffer.isBuffer(data)?{binary:true,bytes:data.length,sha256:sha(data)}:data??null},output:{status:response.statusCode,body:response.data}});save('intercambios-http.json',report.http);
  ensure(response.ok&&expected.includes(response.statusCode),'HTTP_'+label.toUpperCase()+'_OBSERVED_'+response.statusCode);return response;
 }
 async function replace(bytes,label){
  const prefix='/api/gestor-documental/documentos/reemplazopdf';
  const init=await request(label+'_init','POST',prefix+'/upload-temporal/init',{NombreOriginal:'scrum433-10077.pdf',TamanoBytes:bytes.length,Extension:'.pdf',HashSha256Esperado:sha(bytes),NumeroChunks:1});
  const ids=init.data?.data;ensure(init.data?.success===true&&typeof ids?.RutaTemporalId==='string'&&typeof ids?.ArchivoTemporalId==='string','UPLOAD_INIT_CONTRACT_INVALID');
  const upload=prefix+'/upload-temporal/'+encodeURIComponent(ids.RutaTemporalId)+'/'+encodeURIComponent(ids.ArchivoTemporalId);
  await request(label+'_chunk','PUT',upload+'/chunk/0',bytes,[200],{'Content-Type':'application/octet-stream','Content-Length':String(bytes.length),'X-Total-Chunks':'1'});
  await request(label+'_complete','POST',upload+'/complete',null);
  const response=await request(label,'POST',prefix,{NombreGabinete:CABINET,IdDocumento:TARGET,RutaTemporalId:ids.RutaTemporalId,ArchivoTemporalId:ids.ArchivoTemporalId,ModuloRegistro:'WORKFLOW',Radicado:'2600466700160',IdRutaWorkflow:9,IdTareaWorkflow:1142,Motivo:'Aceptacion real SCRUM433 '+label,DescOp:'SCRUM433_E2E_'+label.toUpperCase()},[200,400,409,500]);
  ensure(response.statusCode===200&&response.data?.success===true,'REPLACEMENT_NOT_ACCEPTED');
  ensure(fs.existsSync(targetPath)&&sha(fs.readFileSync(targetPath))===sha(bytes),'REPLACEMENT_PHYSICAL_HASH_MISMATCH');
  return response.data.data;
 }
 try{
  const baseline=snapshot('antes');ensure(baseline[0].length===1&&Number(baseline[0][0].DISC)===2&&Number(baseline[0][0].IDEX)===120&&Number(baseline[0][0].PAG)===1&&baseline[0][0].ENLASE==='2600466700160','APPROVED_TARGET_CHANGED');
  ensure(baseline[3].length===1&&baseline[3][0].scope_key===FIXTURE.scope&&baseline[3][0].status==='completed'&&baseline[3][0].dedupe_key===FIXTURE.oldExtractionRef&&baseline[4].length===1&&baseline[4][0].extraction_status==='ready'&&baseline[7].length===1&&baseline[7][0].fragment_id===FIXTURE.oldFragmentId,'REVIEWED_READY_BASELINE_CHANGED');
  const [routes]=leerSql(connection,["SELECT gabinete,ruta_gabi FROM system1rut WHERE UPPER(gabinete)='CORRESPO' AND tipo_rut=1 AND est_rut=1 ORDER BY orden_rut,IDRUT LIMIT 2"]);ensure(routes.length===1,'STORAGE_ROUTE_NOT_UNIQUE');
  const root=path.win32.resolve(routes[0].ruta_gabi),folder=path.win32.resolve(root,'CORRESPO2','00120');ensure(!path.win32.relative(root,folder).startsWith('..'),'STORAGE_PATH_OUTSIDE_ROOT');ensure(!fs.lstatSync(folder).isSymbolicLink(),'STORAGE_REPARSE_POINT');
  targetPath=path.win32.join(folder,'DIG00010077.pdf');xmlPath=path.win32.join(folder,'FXL00010077.xml');
  ensure(!fs.lstatSync(targetPath).isSymbolicLink()&&!fs.lstatSync(xmlPath).isSymbolicLink(),'ORIGINAL_REPARSE_POINT');original=fs.readFileSync(targetPath);xmlOriginal=fs.readFileSync(xmlPath);ensure(sha(original)===EXPECTED&&original.length===1266&&original.subarray(0,5).toString()==='%PDF-','APPROVED_ORIGINAL_HASH_CHANGED');
  const otherFiles=fs.readdirSync(folder).filter(n=>!/^DIG00010077\./i.test(n)&&!/^FXL00010077\.xml$/i.test(n));const otherHashes=otherFiles.map(n=>{const f=path.win32.join(folder,n),s=fs.lstatSync(f);ensure(s.isFile()&&!s.isSymbolicLink(),'UNEXPECTED_FOLDER_ENTRY');return {name:n,size:s.size,sha256:sha(fs.readFileSync(f))};});
  fs.mkdirSync(path.join(owned,'backup'),{recursive:true});fs.writeFileSync(path.join(owned,'backup/original.pdf'),original,{flag:'wx'});fs.writeFileSync(path.join(owned,'backup/original.xml'),xmlOriginal,{flag:'wx'});fs.writeFileSync(path.join(owned,'backup/ubicacion.private.json'),JSON.stringify({targetPath,xmlPath}));
  save('originales-antes.json',{target:{documentId:TARGET,pdf:{bytes:original.length,sha256:sha(original)},xml:{bytes:xmlOriginal.length,sha256:sha(xmlOriginal)}},otherFiles:otherHashes});
  report.privateBackupVerified=sha(fs.readFileSync(path.join(owned,'backup/original.pdf')))===EXPECTED;ensure(sha(xmlOriginal)===FIXTURE.originalFiles.find(f=>/.xml$/i.test(f.name)).sha256,'APPROVED_XML_CHANGED');
  const listener=net.createServer();listener.listen(0,'127.0.0.1');await once(listener,'listening');origin='http://127.0.0.1:'+listener.address().port;await new Promise(r=>listener.close(r));
  const env={...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',DbEngine:'mysql',EmailDispatch__EnableDispatchService:'false',EmailDispatch__Broker__UseAzureServiceBus:'false',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',DocumentProcessing__StorageIntegration__Enabled:'true',DocumentProcessing__StorageIntegration__Dispatch__Enabled:'false',DocumentProcessing__StorageIntegration__BaseScopes__DA:FIXTURE.scope,RuntimePaths__Root:owned,DataProtection__KeysPath:path.join(owned,'keys'),Logging__EventLog__LogLevel__Default:'None',Logging__LogLevel__Default:'Warning'};
  for(const[k,v]of Object.entries(production.ConnectionStrings))env['ConnectionStrings__'+k]=v;for(const[k,v]of Object.entries(production.Jwt))env['Jwt__'+k]=v;
  for(const name of ['Temp','Uploads','Avatars','Exports','Logs']){const dir=path.join(owned,name);fs.mkdirSync(dir,{recursive:true});env['StoragePaths__'+name]=dir;}
  const log=fs.openSync(path.join(owned,'api.private.log'),'w');host=cp.spawn('dotnet',[path.join(runtime,'DocuArchi.Api.dll'),'--urls',origin],{cwd:API,env,windowsHide:true,stdio:['ignore',log,log]});fs.closeSync(log);client=createHttpClient({probe:{timeoutMs:90000,disableKeepAlive:true}});
  let ready=false;for(let n=0;n<160;n++){ensure(host.exitCode===null,'OWNED_HOST_EXITED');try{const r=await fetch(origin+'/swagger/v1/swagger.json',{signal:AbortSignal.timeout(1000)});if(r.ok){ready=true;break;}}catch{}await delay(250);}ensure(ready,'OWNED_HOST_NOT_READY');
  const config=parseJsonc(fs.readFileSync(path.join(__dirname,'config.local.json'),'utf8'));const auth=resolveEnvPlaceholders({baseUrl:origin,auth:config.auth,probe:{timeoutMs:45000,disableKeepAlive:true}});if(auth.auth.body.Password)secrets.push(auth.auth.body.Password);
  const captured={request:async options=>{const r=await client.request(options);report.http.push({label:'login_normal',input:{method:options.method,path:new URL(options.url).pathname,body:sanitize(options.data)},output:{status:r.statusCode,body:sanitize(r.data)}});return r;}};
  const token=await login(auth,captured);session=token.token;secrets.push(session);const claims=JSON.parse(Buffer.from(session.split('.')[1],'base64url').toString('utf8'));ensure(claims.usuarioid==='141'&&claims.defaulalias==='DA'&&claims.emp==='2','REAL_LOGIN_CONTEXT_CHANGED');report.normalLogin=true;
  const readerConfig=configForAuthProfile(config,'carolina');const readerAuth=resolveEnvPlaceholders({baseUrl:origin,auth:readerConfig.auth,probe:{timeoutMs:45000,disableKeepAlive:true}});if(readerAuth.auth.body.Password)secrets.push(readerAuth.auth.body.Password);
  const readerLogin=await login(readerAuth,captured);readerToken=readerLogin.token;secrets.push(readerToken);const readerClaims=JSON.parse(Buffer.from(readerToken.split('.')[1],'base64url').toString('utf8'));ensure(readerClaims.usuarioid==='136'&&readerClaims.defaulalias==='DA'&&readerClaims.emp==='2','READER_CONTEXT_CHANGED');
  fs.writeFileSync(path.join(owned,'reader.private.token'),readerToken);fs.writeFileSync(path.join(owned,'configuration.private.json'),JSON.stringify({...production,DbEngine:'mysql'}));
  async function asReader(label,method,route,body,expected=[200]){const previous=session;session=readerToken;try{return await request(label,method,route,body,expected);}finally{session=previous;}}
  function frame(stage,expected,removed=false){
   const dir=path.join(out,'Indexador',stage);fs.mkdirSync(dir,{recursive:true});
   const input={Scope:FIXTURE.scope,Stage:stage,ActorId:136,ResponseId:767,DocumentId:10077,Cabinet:'CORRESPO',EventOrigin:runId+'-'+stage,Expected:expected,PreparationEnabled:false,NormalLoginTokenFile:path.join(owned,'reader.private.token'),Request:FIXTURE.request,RequirePageNumbers:expected==='ready',ExpectedPhysicalPages:1,ExpectedDocuments:removed?0:1,VerifyRemovedDocument:removed,ExpectedContextIdentity:FIXTURE.contextIdentity};
   const file=path.join(owned,'frame-'+stage+'.private.json');fs.writeFileSync(file,JSON.stringify(input));save('entrada-indexador-'+stage+'.json',{scope:FIXTURE.scope,stage,actorId:136,request:FIXTURE.request,eventOrigin:input.EventOrigin,expected,preparationEnabled:false,backgroundReconciliation:removed});
   const args=['test',path.join(ROOT,'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'),'--no-build','--no-restore','--filter','FullyQualifiedName~SolicitudIndexacionWorkerE2ETests','--logger','trx;LogFileName='+stage+'.trx','--results-directory',dir];
   const run=cp.spawnSync('dotnet',args,{cwd:ROOT,windowsHide:true,encoding:'utf8',stdio:['ignore','pipe','pipe'],timeout:240000,maxBuffer:4*1024*1024,env:{...process.env,SCRUM433_WORKER_E2E:'1',SCRUM433_WORKER_FRAME:file,SCRUM433_WORKER_CONFIG:path.join(owned,'configuration.private.json'),SCRUM433_WORKER_SALIDA:dir}});fs.writeFileSync(path.join(owned,'frame-'+stage+'.private.log'),String(run.stdout||'')+String(run.stderr||''));
   const outputFile=path.join(dir,'resultado.json'),value=fs.existsSync(outputFile)?JSON.parse(fs.readFileSync(outputFile,'utf8')):null;report.frames??=[];report.frames.push({stage,exitCode:run.status,status:value?.status,errorCode:value?.errorCode});save('progreso-indexador.json',report.frames);ensure(run.status===0&&value?.status==='passed','INDEX_FRAME_'+stage.toUpperCase().replaceAll('-','_')+'_FAILED');ensure(value.output.Id===44,'BASELINE_CONTEXT_ID_CHANGED');return value;
  }
  const contextInput=FIXTURE.request;
  const beforeContext=await asReader('contexto_antes','POST','/api/GestionCorrespondencia/solicitudes/contexto-documental',contextInput);ensure(beforeContext.data?.success===true&&beforeContext.data.data.sourceCoverage?.inventoryComplete===true&&beforeContext.data.data.sourceCoverage.authorizedDocumentsEvaluated===1,'CURRENT_CONTEXT_NOT_COMPLETE');
  const beforeIndex=frame('before','ready');ensure(beforeIndex.references.length===1&&beforeIndex.references[0].FragmentId===FIXTURE.oldFragmentId,'OLD_REFERENCE_NOT_ACCREDITED');
  const replacement=Buffer.concat([original,Buffer.from('\n% SCRUM433 autorizacion10077 '+runId+'\n','ascii')]);save('entrada-binaria.json',{source:'PDF real existente mas comentario PDF final, sin paginas/texto OCR inventados',originalBytes:original.length,replacementBytes:replacement.length,originalSha256:EXPECTED,replacementSha256:sha(replacement)});
  await replace(replacement,'reemplazo');changed=true;report.replacementApplied=true;
  const replaced=snapshot('reemplazo');ensure(replaced[3][0].status==='obsolete','REPLACEMENT_DID_NOT_INVALIDATE_COMMON_INTENT');
  const afterIndex=frame('after-replacement','excluded');ensure(afterIndex.references.length===0&&afterIndex.association.SourceVersion===null&&afterIndex.association.ExtractionRef===null&&afterIndex.output.ContextVersion>beforeIndex.output.ContextVersion,'REPLACED_REFERENCE_REMAINED_INDEXED');
  report.replacementIndexInvalidationProven=true;report.cases.push({name:'reemplazo_retiro_referencia_real',status:'passed',contextVersion:afterIndex.output.ContextVersion,oldFragmentId:FIXTURE.oldFragmentId});snapshot('indice-sin-referencia-anterior');
  const beforeDelete=snapshot('antes-borrado');const deleteResponse=await request('borrado','DELETE','/api/gestor-documental/eliminar-documento/10077?nombreGabinete=CORRESPO&sourceModule=WORKFLOW',undefined,[200,400,403,404,409,500]);const afterDelete=snapshot('despues-borrado');
  if(deleteResponse.statusCode===200&&deleteResponse.data?.success===true){
   deleted=true;changed=false;ensure(afterDelete[0].length===0&&!fs.existsSync(targetPath)&&!fs.existsSync(xmlPath),'DELETE_COMMIT_OR_PHYSICAL_MISMATCH');report.deletionApplied=true;
   const removal=frame('after-delete','stale',true);ensure(removal.removedDocumentVerified===true&&removal.references.length===0,'DELETED_DOCUMENT_REMAINED_INDEXED');
   report.sourceContextIndexInvalidationProven=true;report.realBackgroundReconcilerInvoked=true;report.cases.push({name:'borrado_y_reconciliacion_real',status:'passed',contextStatus:removal.output.ContextStatus,contextVersion:removal.output.ContextVersion});snapshot('indice-tras-borrado');
   const sourceAfter=await asReader('contexto_despues_borrado','POST','/api/GestionCorrespondencia/solicitudes/contexto-documental',contextInput,[200,400,403,404,409]);report.contextAfterDeletionHttp=sourceAfter.statusCode;
   if(sourceAfter.statusCode===200)ensure(sourceAfter.data?.data?.sourceCoverage?.documentsReturned===0,'SOURCE_STILL_LISTED_DELETED_DOCUMENT');
  }else{
   ensure(JSON.stringify(beforeDelete.slice(0,5))===JSON.stringify(afterDelete.slice(0,5)),'BLOCKED_DELETE_CHANGED_DOMAIN_ROWS');ensure(sha(fs.readFileSync(targetPath))===sha(replacement)&&sha(fs.readFileSync(xmlPath))===sha(xmlOriginal),'BLOCKED_DELETE_CHANGED_ORIGINALS');report.deletionApplied=false;report.deletionBlock={http:deleteResponse.statusCode,codes:(deleteResponse.data?.errors||[]).map(e=>e.Code||e.code||e.Type)};report.cases.push({name:'borrado_rechazado_sin_mutacion',status:'observed_block',...report.deletionBlock});await replace(original,'restauracion');changed=false;report.cleanup.originalRestoredThroughApi=true;frame('restored','excluded');
  }
  report.cleanup.otherFilesUnchanged=otherHashes.every(f=>fs.existsSync(path.win32.join(folder,f.name))&&sha(fs.readFileSync(path.win32.join(folder,f.name)))===f.sha256);ensure(report.cleanup.otherFilesUnchanged,'UNRELATED_FILES_CHANGED');
  save('originales-despues.json',{targetDeleted:deleted,pdf:fs.existsSync(targetPath)?{bytes:fs.statSync(targetPath).size,sha256:sha(fs.readFileSync(targetPath))}:null,xml:fs.existsSync(xmlPath)?{bytes:fs.statSync(xmlPath).size,sha256:sha(fs.readFileSync(xmlPath))}:null,otherFilesUnchanged:report.cleanup.otherFilesUnchanged});
  if(!deleted){ensure(sha(fs.readFileSync(targetPath))===EXPECTED&&sha(fs.readFileSync(xmlPath))===sha(xmlOriginal),'RESTORATION_HASH_MISMATCH');report.cleanup.originalPdfAndXmlRestored=true;}
  report.status=deleted&&report.sourceContextIndexInvalidationProven?'passed_replacement_and_deletion_index_invalidation':'replacement_index_passed_delete_blocked';
 }catch(error){report.status='failed';report.failure={stage:phase,code:/^[A-Z][A-Z0-9_]+$/.test(error.message||'')?error.message:'UNEXPECTED_RUNNER_FAILURE',diagnostic:error.diagnostico??null};process.exitCode=1;
  if(original&&targetPath&&fs.existsSync(targetPath)&&sha(fs.readFileSync(targetPath))!==EXPECTED&&!deleted&&session){try{await replace(original,'restauracion_tras_fallo');changed=false;report.cleanup.originalRestoredThroughApi=true;}catch{report.cleanup.restorationFailed=true;}}
 }finally{
  try{if(host?.exitCode===null){host.kill();await Promise.race([once(host,'exit'),delay(6000)]);}report.cleanup.ownedHostStopped=!host||host.exitCode!==null||host.signalCode!==null;}catch{report.cleanup.ownedHostStopped=false;}
  report.cleanup.unrestoredMutation=changed&&!deleted;report.cleanup.auditAndBackupsRetained=true;report.finishedAtUtc=new Date().toISOString();save('resultado.json',report);save('entradas-http.json',report.http.map(x=>x.input));save('salidas-http.json',report.http.map(x=>x.output));
  try{snapshot('final');}catch{report.cleanup.finalSqlVerificationFailed=true;save('resultado.json',report);}
  save('manifest.json',{runId,status:report.status,artifacts:fs.readdirSync(out).filter(n=>fs.statSync(path.join(out,n)).isFile()).map(file=>({file,sha256:sha(fs.readFileSync(path.join(out,file)))}))});
  console.log(JSON.stringify({status:report.status,cases:report.cases.length,http:report.http.length,replacementApplied:report.replacementApplied,deletionApplied:report.deletionApplied,block:report.deletionBlock,failure:report.failure,cleanup:report.cleanup,evidence:path.relative(ROOT,out)}));
 }
}
main().catch(()=>{console.error('MUTATION10077_BOOTSTRAP_FAILED');process.exitCode=1;});
