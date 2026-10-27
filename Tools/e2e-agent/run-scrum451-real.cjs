const fs=require('fs'),path=require('path'),cp=require('child_process'),net=require('net'),crypto=require('crypto');
const {once}=require('events');
// Reuses the real SCRUM-267/SCRUM-250 fixture, flow:auto, login and mysqlQuery.
// Requires the local test configuration and compiled sibling API. Business documents
// are retained as evidence; only this run's temporary policy/profile are removed.
if(!process.argv.includes('--live'))throw Error('SCRUM451_EXPLICIT_LIVE_REQUIRED');
const root=path.resolve(__dirname,'../..'),agent=__dirname,api=path.resolve(root,'../DocuArchi.Api');
const owned=path.join(root,'.tmp/scrum451/live-'+Date.now());fs.mkdirSync(owned,{recursive:true});
function run(exe,args,opts={}){try{return cp.execFileSync(exe,args,{encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],...opts});}catch(e){throw Error('LIVE_TOOL_FAILED_'+path.basename(exe)+'_'+e.status);}}
function setting(key){for(const file of ['appsettings.Development.json','appsettings.json']){const s=fs.readFileSync(path.join(api,file),'utf8'),m=s.match(new RegExp('"'+key+'"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));if(m)return JSON.parse(m[1]);}throw Error('SETTING_MISSING');}
const connection=setting('MySqlConnection_DA');
if(!/(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*[;:]/i.test(connection))throw Error('SCRUM451_LOCAL_DATABASE_REQUIRED');
function query(sql){const raw=run('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(agent,'src/mysqlQuery.ps1'),'-OutputFormat','JsonHex'],{input:sql,env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}});return raw.trim()?raw.trim().split(/\r?\n/).map(s=>JSON.parse(Buffer.from(s,'hex').toString('utf8'))):[];}
async function main(){
 const enabled=process.argv.includes('--enabled'),engineUnavailable=process.argv.includes('--engine-unavailable'),scope='scrum451-e2e-'+Date.now()+'-'+crypto.randomBytes(3).toString('hex'),profile=scope;
 if(engineUnavailable&&!enabled)throw Error('SCRUM451_ENABLED_REQUIRED');
 const missingExecutable=path.join(owned,'unavailable-ocr.exe');
 if(fs.existsSync(missingExecutable))throw Error('SCRUM451_EXPECTED_UNAVAILABLE_EXECUTABLE');
 let child,evidence;
 const literal=s=>"'"+String(s).replace(/'/g,"''")+"'";
 try{
 if(enabled){
 const columns=query("SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_ocr_profile_config' ORDER BY ORDINAL_POSITION").map(r=>r.COLUMN_NAME).filter(c=>c!=='id');
 const expressions=columns.map(c=>c==='profile_key'?literal(profile):'`'+c+'`');
 query('INSERT INTO ra_ocr_profile_config ('+columns.map(c=>'`'+c+'`').join(',')+') SELECT '+expressions.join(',')+' FROM ra_ocr_profile_config WHERE id=1');
 const encoded=Buffer.concat(['storage-policy-v1',scope,''].flatMap(s=>{const b=Buffer.from(s),n=Buffer.alloc(4);n.writeUInt32BE(b.length);return[n,b];})),key=crypto.createHash('sha256').update(encoded).digest('hex');
 query('INSERT INTO ra_docproc_storage_policy(created_at,scope_key,cabinet,policy_key,mode,profile_key,paused,revision,updated_by,request_id) VALUES(UTC_TIMESTAMP(),'+literal(scope)+",'',"+literal(key)+",'enabled',"+literal(profile)+',0,1,141,'+literal(scope)+')');
 console.log('LIVE_ENABLED_FIXTURE_READY');
 }
 const server=net.createServer();server.listen(0,'127.0.0.1');await once(server,'listening');const port=server.address().port;await new Promise(r=>server.close(r));
 const baseUrl='http://127.0.0.1:'+port,fd=fs.openSync(path.join(owned,'api.log'),'w');
 const engineOverrides=engineUnavailable?Object.fromEntries(['TesseractExecutablePath','OcrMyPdfExecutablePath','GhostscriptExecutablePath'].map(k=>['RespuestaHistoricalContext__Ocr__'+k,missingExecutable])):{};
 child=cp.spawn('dotnet',[path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'),'--urls',baseUrl,'--environment','Development'],{cwd:api,windowsHide:true,stdio:['ignore',fd,fd],env:{...process.env,ASPNETCORE_ENVIRONMENT:'Development',DOTNET_ENVIRONMENT:'Development',RespuestaHistoricalContext__Ocr__Enabled:String(enabled),DocumentProcessing__StorageIntegration__Enabled:String(enabled),DocumentProcessing__StorageIntegration__BaseScopes__DA:scope,DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',StoragePaths__Temp:path.join(owned,'upload-temp'),RuntimePaths__Root:path.join(owned,'runtime'),Logging__LogLevel__Default:'Warning',...engineOverrides}});fs.closeSync(fd);
 let ready=false;for(let n=0;n<100;n++){if(child.exitCode!==null)throw Error('API_EXITED');try{const r=await fetch(baseUrl+'/swagger/v1/swagger.json');if(r.status===200){ready=true;break;}}catch{}await new Promise(r=>setTimeout(r,500));}if(!ready)throw Error('API_NOT_READY');
 const cfg=JSON.parse(fs.readFileSync(path.join(agent,'.tmp/config.scrum267.local.json'),'utf8'));cfg.baseUrl=baseUrl;cfg.probe.timeoutMs=120000;const configFile=path.join(owned,'config.local.json');fs.writeFileSync(configFile,JSON.stringify(cfg));
 const fixture=JSON.parse(fs.readFileSync(path.join(agent,'fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json'),'utf8'));fixture.runId='scrum-451-live-'+Date.now();fixture.requestDefaults.NombreDocumento='SCRUM-451 E2E almacenamiento real';fixture.requestDefaults.RequestId=fixture.runId+'-{{rutaTemporalId}}';const inputFile=path.join(owned,'inputs.json');fs.writeFileSync(inputFile,JSON.stringify(fixture,null,2));
 const output=run(process.execPath,['src/cli.js','e2e-agent','--config',configFile,'--flow','auto','--no-interactive','--target','almacenamiento','--input-file',inputFile,'--fixture','smallPdf','--allow-mutations','--allow-destructive'],{cwd:agent,timeout:240000});fs.writeFileSync(path.join(owned,'runner.log'),output);console.log(output.split(/\r?\n/).filter(s=>/status|steps|Failures|Warnings|report|summary|Missing/i.test(s)).join('\n'));
 const reportPath=output.match(/Report JSON: (.+)/)?.[1]?.trim();if(!reportPath)throw Error('REPORT_MISSING');const report=JSON.parse(fs.readFileSync(reportPath,'utf8'));
 evidence={scope,enabled,ocrEnabled:enabled,workerEnabled:false,engineUnavailable,configuredEngineExecutablesMissing:engineUnavailable&&!fs.existsSync(missingExecutable),sourceFixture:'Tools/e2e-agent/fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json',reportPath:path.relative(root,reportPath).replace(/\\/g,'/'),startedAt:report.startedAt,finishedAt:report.finishedAt,status:report.status,summary:report.summary,steps:report.executedSteps};
 evidence.runnerSha256=crypto.createHash('sha256').update(fs.readFileSync(__filename)).digest('hex');
 evidence.apiBinarySha256=crypto.createHash('sha256').update(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'))).digest('hex');
 evidence.runtimeAssemblies=Object.fromEntries(['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'].map(name=>[name,crypto.createHash('sha256').update(fs.readFileSync(path.join(api,'bin/Debug/net10.0',name+'.dll'))).digest('hex')]));
 evidence.temporaryUploadRemoved=!fs.existsSync(path.join(owned,'upload-temp',report.context.rutaTemporalId));
 evidence.cleanupHttpStatus=report.executedSteps.find(s=>s.method==='DELETE')?.statusCode;
 if(enabled){
 const rows=query('SELECT i.id,i.cabinet,i.document_id,i.status,i.manifest_id,i.content_version,i.policy_snapshot,m.content_version AS manifest_content_version,f.file_hash AS manifest_file_hash,f.size_bytes AS manifest_file_bytes FROM ra_docproc_storage_intent i LEFT JOIN ra_docproc_storage_manifest m ON m.id=i.manifest_id LEFT JOIN ra_docproc_storage_manifest_file f ON f.manifest_id=m.id WHERE i.scope_key='+literal(scope));evidence.intents=rows;
 for(const row of rows){const snapshot=JSON.parse(row.policy_snapshot);delete row.policy_snapshot;const route=query('SELECT ruta_gabi FROM system1rut WHERE gabinete='+literal(row.cabinet)+' AND tipo_rut=1 AND est_rut=1 ORDER BY orden_rut,IDRUT LIMIT 1')[0];const folder=path.join(route.ruta_gabi,snapshot.RelativeDirectory);row.xmlExists=fs.existsSync(path.join(folder,snapshot.RequiredXml));row.files=snapshot.Files.map(f=>{const b=fs.readFileSync(path.join(folder,f.LogicalFileId));return {name:f.LogicalFileId,expectedHash:f.FileHash,actualHash:crypto.createHash('sha256').update(b).digest('hex'),expectedBytes:f.SizeBytes,actualBytes:b.length};});const facts=query('SELECT (SELECT COUNT(*) FROM `'+row.cabinet+'` WHERE ID='+Number(row.document_id)+') AS documentCount,(SELECT COUNT(*) FROM ra_docproc_job WHERE stored_gabinete='+literal(row.cabinet)+' AND stored_id_documento='+Number(row.document_id)+') AS processingJobs')[0];row.databaseDocumentExists=facts.documentCount===1;row.processingJobs=facts.processingJobs;}
 }
 console.log('LIVE_OUTPUT='+owned);
 if(report.status!=='passed'||report.summary.executedSteps!==6||report.executedSteps.find(s=>s.method==='POST'&&s.path==='/api/gestor-documental/almacenamiento')?.statusCode!==200)throw Error('REAL_STORAGE_FLOW_FAILED');
 if(enabled&&!(evidence.intents.length===1&&evidence.intents.every(r=>r.status==='ready'&&r.manifest_id>0&&r.content_version===r.manifest_content_version&&r.xmlExists&&r.databaseDocumentExists&&r.processingJobs===0&&r.files.every(f=>f.actualHash===f.expectedHash&&f.actualBytes===f.expectedBytes&&r.manifest_file_hash===f.actualHash&&r.manifest_file_bytes===f.actualBytes))))throw Error('DURABLE_CONFIRMATION_FAILED');
 if(!evidence.temporaryUploadRemoved)throw Error('SCRUM451_TEMPORARY_UPLOAD_REMAINS');
 evidence.assertionsPassed=true;console.log('LIVE_ASSERTIONS_PASSED');
 }finally{
  if(child?.exitCode===null){child.kill();await Promise.race([once(child,'exit'),new Promise(r=>setTimeout(r,5000))]);}
  try{if(enabled){query('DELETE FROM ra_docproc_storage_policy WHERE scope_key='+literal(scope));query('DELETE FROM ra_ocr_profile_config WHERE profile_key='+literal(profile));console.log('LIVE_TEMPORARY_POLICY_AND_PROFILE_REMOVED');}if(evidence)evidence.temporaryPolicyAndProfileRemoved=true;}
  finally{if(evidence)fs.writeFileSync(path.join(owned,'evidence.json'),JSON.stringify(evidence,null,2));}
 }
}
main().catch(e=>{console.error(e.message);console.error('LIVE_OUTPUT='+owned);process.exitCode=1;});
