// Real HTTP + hosted-worker proof. No application database mutations.
// The live mode uses a GUID-owned local database and synthetic document files.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const net = require('node:net');
const os = require('node:os');
const { once } = require('node:events');
const root = path.resolve(__dirname, '../..');
const api = path.resolve(root, '../DocuArchi.Api');
function check(value, code) { if (!value) throw new Error('SCRUM452_' + code); }
function setting(key) {
  for (const file of ['appsettings.Development.json', 'appsettings.json']) {
    const source = fs.readFileSync(path.join(api, file), 'utf8');
    const match = source.match(new RegExp('"' + key + '"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));
    if (match) return JSON.parse(match[1]);
  }
  throw new Error('SCRUM452_LOCAL_SETTING_REQUIRED');
}
const sourceConnection = (process.env.SCRUM452_E2E_SOURCE_CONNECTION || setting('MySqlConnection_DA')).replace(/(?:server|host)\s*=\s*localhost\s*;/i,'server=127.0.0.1;');
const runnerSourceHash=crypto.createHash('sha256').update(fs.readFileSync(__filename)).digest('hex');
let activeStage = 'source_schema';
check(/(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*;/i.test(sourceConnection), 'LOCAL_DB_REQUIRED');
function query(sql, connection = sourceConnection) {
  try {
    const result = cp.execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'src/mysqlQuery.ps1'), '-OutputFormat', 'JsonHex'], {
      input: sql, encoding: 'utf8', windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'],
      env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: connection }
    }).trim();
    return result ? result.split(/\r?\n/).map(line => JSON.parse(Buffer.from(line, 'hex').toString('utf8'))) : [];
  } catch (error) {
    const diagnostic=String(error.stderr??'');
    const known=diagnostic.match(/Unknown column ['"]([A-Za-z0-9_]+)['"]/)?.[1];
    const missing=diagnostic.match(/Table ['"]([A-Za-z0-9_.]+)['"] doesn't exist/)?.[1];
    const category=/key was too long/i.test(diagnostic)?'_INDEX_LENGTH':/already exists/i.test(diagnostic)?'_ALREADY_EXISTS':/foreign key/i.test(diagnostic)?'_FOREIGN_KEY':'';
    throw new Error('SCRUM452_LOCAL_DB_QUERY_FAILED_'+activeStage+(known?'_COLUMN_'+known:'')+(missing?'_MISSING_'+missing:'')+category);
  }
}
function identifier(value) { check(/^[A-Za-z0-9_]+$/.test(value), 'INVALID_IDENTIFIER'); return '`' + value + '`'; }
function batch(statements,connection){
  try{
    cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'src/scrum452MysqlBatch.ps1')],{
      input:JSON.stringify(statements),encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}
    });
  }catch(error){const index=String(error.stderr??'').match(/SCRUM452_BATCH_STATEMENT_FAILED_\d+/)?.[0]??'BATCH_FAILED';throw new Error('SCRUM452_'+activeStage+'_'+index);}
}
function literal(value) { return 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)'; }
const schema = query('SELECT DATABASE() AS name,VERSION() AS version')[0];
const columns = table => query('SELECT COLUMN_NAME AS name FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=' + literal(table) + ' ORDER BY ORDINAL_POSITION').map(row => row.name);
if (process.argv.includes('--inspect')) {
  for (const table of ['system1', 'system1rut', 'detalle_gabienete', 'disco_detalle', 'configuracion_gabinete'])
    console.log(JSON.stringify({ table, columns: columns(table) }));
  process.exit(0);
}
check(process.argv.includes('--live'), 'EXPLICIT_LIVE_REQUIRED');

async function main() {
  const runId = 'scrum452-live-' + crypto.randomUUID();
  const database = 'scrum452_e2e_' + crypto.randomBytes(16).toString('hex');
  const owned = path.join(root, '.tmp', 'scrum452', runId);
  fs.mkdirSync(owned, { recursive: true });
  // Legacy system1rut has a short VARCHAR path. Use an owned short temp root
  // rather than changing that legacy schema for the test.
  const storage = path.join(os.tmpdir(), 's452-' + crypto.randomBytes(4).toString('hex'));
  fs.mkdirSync(storage, { recursive: true });
  const targetConnection = sourceConnection.replace(/(?:database|initial catalog)\s*=\s*[^;]*/i, 'database=' + database);
  check(targetConnection !== sourceConnection, 'DATABASE_SETTING_REQUIRED');
  const db = sql => query(sql, targetConnection);
  const cabinet = 'ra_e2e452_documents';
  const sourceCabinet = 'CORRESPO';
  let child, created = false;
  const result = { runId, startedAt: new Date().toISOString(), outcome: 'running', mysqlVersion: schema.version,
    boundary: 'external API process + authenticated HTTP storage + automatic hosted OCR/Office + HTTP job lookup',
    mocks: false, manuallyInvokedWorkers: false, sourceDatabaseMutated: false, documents: [], http: [] };
  try {
    activeStage='create_owned_database';
    query('CREATE DATABASE ' + identifier(database) + ' CHARACTER SET utf8 COLLATE utf8_bin'); created = true;
    const required = ['system1', 'system1rut', 'detalle_gabienete', 'disco_detalle', 'logdocuarchi', 'registro_producion_documental',
      'ra_cert_indice_expediente', 'ra_log_sotorage_compensacion', 'ra_tipo_documento', 'da_extension'];
    const tables = query('SELECT TABLE_NAME AS name FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE=\'BASE TABLE\'').map(row => row.name);
    const selected = tables.filter(table => required.includes(table.toLowerCase()) || /^ra_(?:docproc|ocr|office)_/.test(table.toLowerCase()) && !/^ra_docproc_storage_/.test(table.toLowerCase()));
    check(tables.some(t => t.toUpperCase() === sourceCabinet), 'SOURCE_CABINET_SCHEMA_REQUIRED');
    const ddl = selected.map(table => 'CREATE TABLE ' + identifier(table) + ' LIKE ' + identifier(schema.name) + '.' + identifier(table));
    ddl.push('CREATE TABLE ' + identifier(cabinet) + ' LIKE ' + identifier(schema.name) + '.' + identifier(tables.find(t => t.toUpperCase() === sourceCabinet)));
    // LIKE copies schema only. No source document, job, credential, user or
    // document text is copied. No stored routine or trigger is created.
    activeStage='clone_schema';batch(ddl,targetConnection);
    const sourceTable = name => identifier(schema.name) + '.' + identifier(name);
    const storageSeed=[
      'INSERT INTO system1 SELECT * FROM ' + sourceTable('system1') + ' WHERE UPPER(NOMBRE)=' + literal(sourceCabinet),
      'INSERT INTO system1rut SELECT * FROM ' + sourceTable('system1rut') + ' WHERE UPPER(gabinete)=' + literal(sourceCabinet),
      'INSERT INTO detalle_gabienete SELECT * FROM ' + sourceTable('detalle_gabienete') + ' WHERE UPPER(GABINETE)=' + literal(sourceCabinet),
      'INSERT INTO disco_detalle SELECT * FROM ' + sourceTable('disco_detalle') + ' WHERE UPPER(GABINETE)=' + literal(sourceCabinet),
      'INSERT INTO da_extension SELECT * FROM '+sourceTable('da_extension'),
      'UPDATE system1 SET NOMBRE=' + literal(cabinet) + ',DISCO=1,PROXID=700001,NUMCARP=1,NUMPAG_CARP=0,TAMDISC=572523149,INVENTARIO_DOCUMENTAL=0,APLICA_TRD=0,ASIGNA_UNIDAD=0',
      'UPDATE system1rut SET gabinete=' + literal(cabinet) + ',ruta_gabi=' + literal(storage),
      'UPDATE detalle_gabienete SET GABINETE=' + literal(cabinet) + ',IS_REQUIRED_BACKEND=0',
      'UPDATE disco_detalle SET GABINETE=' + literal(cabinet) + ',NUMERO_IMAGENES=1,NUMPAG_CARP=0',
      'ALTER TABLE ' + identifier(cabinet) + ' ENGINE=InnoDB'
    ];
    activeStage='seed_storage';batch(storageSeed,targetConnection);
    for (const file of [
      'Docs/Architecture/ServicioDocumentProcessing/Sql/01-create-ra-docproc-mysql51.sql',
      'Docs/Architecture/SevicioOCR/Sql/01-create-ra-ocr-mysql51.sql',
      'Docs/Architecture/ServicioOfficeExtraction/Sql/01-create-ra-office-mysql51.sql',
      'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Sql/01-up-mysql51.sql',
      'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/Sql/01-up-mysql51.sql'
    ]) {
      activeStage='schema_'+path.basename(path.dirname(file))+'_'+path.basename(file);
      const sql = fs.readFileSync(path.join(root, file), 'utf8').replace(/^\s*--.*$/gm, '');
      // Do not execute files containing stored procedures, even in a fixture.
      check(!/\bCREATE\s+(?:PROCEDURE|FUNCTION|TRIGGER)\b/i.test(sql), 'ROUTINE_FORBIDDEN');
      batch(sql.split(';').filter(s=>s.trim()),targetConnection);
    }
    const scope = runId;
    const policyKey = canonical('storage-policy-v1', scope, '');
    activeStage='seed_processing';db([
      "INSERT INTO ra_ocr_engine_config(id,engine_key,provider,display_name,languages,timeout_seconds,max_parallel_jobs,created_at) VALUES(1000,'scrum452-live','OcrMyPdfLocal','SCRUM452 isolated test','eng',90,1,UTC_TIMESTAMP())",
      "INSERT INTO ra_ocr_profile_config(id,profile_key,engine_config_id,source_kind,file_extensions,force_ocr,redo_ocr,skip_text,deskew,optimize_level,min_text_length,min_mean_confidence,created_at) VALUES(1000,'scrum452-live',1000,'generic','*',1,0,0,0,0,10,0,UTC_TIMESTAMP())",
      'INSERT INTO ra_docproc_storage_policy(scope_key,cabinet,policy_key,mode,profile_key,paused,revision,updated_by,request_id,created_at) VALUES(' + literal(scope) + ",''," + literal(policyKey) + ",'enabled','scrum452-live',0,1,7," + literal(runId) + ',UTC_TIMESTAMP())'
    ].join(';'));
    console.log('SCRUM452_ISOLATED_FIXTURE_READY');
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const baseUrl = 'http://127.0.0.1:' + listener.address().port; await new Promise(resolve => listener.close(resolve));
    const signingKey = crypto.randomBytes(48).toString('hex');
    const config = {
      ASPNETCORE_ENVIRONMENT: 'Production', DOTNET_ENVIRONMENT: 'Production', DbEngine: 'mysql',
      Jwt__Key: signingKey, Jwt__Issuer: 'scrum452-isolated', Jwt__Audience: 'scrum452-isolated',
      FeatureFlags__StorageEngineV2: 'true', EmailDispatch__EnableDispatchService: 'false',
      StorageUpload__AllowedExtensions__0: '.pdf', StorageUpload__AllowedExtensions__1: '.docx',
      DocumentProcessing__StorageIntegration__Enabled: 'true', DocumentProcessing__StorageIntegration__BaseScopes__DA: scope,
      DocumentProcessing__StorageIntegration__Dispatch__Enabled: 'true',
      DocumentProcessing__OcrWorker__Enabled: 'true', DocumentProcessing__OcrWorker__DefaultDbAlias: 'DA', DocumentProcessing__OcrWorker__PollIntervalSeconds: '1',
      DocumentProcessing__OfficeWorker__Enabled: 'true', DocumentProcessing__OfficeWorker__DefaultDbAlias: 'DA', DocumentProcessing__OfficeWorker__PollIntervalSeconds: '1',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__Enabled: 'true',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__TesseractExecutablePath: 'C:/Program Files/Tesseract-OCR/tesseract.exe',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__OcrMyPdfExecutablePath: 'C:/Python314/Scripts/ocrmypdf.exe',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__GhostscriptExecutablePath: 'C:/Program Files/gs/gs10.07.1/bin/gswin64c.exe',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactsRootPath: path.join(owned, 'native'),
      RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactStorage__RootPath: path.join(owned, 'ocr'),
      RespuestaHistoricalContext__DocumentExtraction__Office__ArtifactStorage__RootPath: path.join(owned, 'office'),
      StoragePaths__Temp: path.join(owned, 'uploads'), RuntimePaths__Root: path.join(owned, 'runtime'),
      StoragePaths__Logs: path.join(owned, 'logs'), DataProtection__KeysPath: path.join(owned, 'keys'),
      Logging__LogLevel__Default: 'Warning', Logging__LogLevel__Microsoft: 'Warning',
      Logging__EventLog__LogLevel__Default: 'None',
      ['Logging__LogLevel__DocuArchi.Api.Infrastructure.HostedServices']: 'Information',
      ['Logging__LogLevel__MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud']: 'Information'
    };
    // Override every configured alias, so this API cannot write to any normal DB.
    for (const file of ['appsettings.json', 'appsettings.Development.json', 'appsettings.Production.json']) {
      const filePath = path.join(api, file); if (!fs.existsSync(filePath)) continue;
      for (const match of fs.readFileSync(filePath, 'utf8').matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g)) config['ConnectionStrings__' + match[1]] = targetConnection;
    }
    config.ConnectionStrings__MySqlConnection_DA = targetConnection;
    const binary = path.join(api, 'bin/Debug/net10.0/DocuArchi.Api.dll');
    result.apiBinarySha256 = sha(fs.readFileSync(binary));
    result.runtimeAssemblies = Object.fromEntries(['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'].map(name => [name,sha(fs.readFileSync(path.join(api,'bin/Debug/net10.0',name+'.dll')))]));
    const log = fs.openSync(path.join(owned, 'api.private.log'), 'w');
    child = cp.spawn('dotnet', [binary, '--urls', baseUrl, '--environment', 'Production'], { cwd: api, windowsHide: true, stdio: ['ignore', log, log], env: { ...process.env, ...config } }); fs.closeSync(log);
    let ready = false;
    for (let i=0;i<100;i++) {
      check(child.exitCode === null, 'API_EXITED');
      try { if ((await fetch(baseUrl+'/swagger/v1/swagger.json')).status===200) { ready=true; break; } } catch {}
      await new Promise(resolve=>setTimeout(resolve,500));
    }
    check(ready,'API_NOT_READY');
    const token = jwt(signingKey);
    async function request(method, route, body, extra={}) {
      const start=Date.now();
      const response=await fetch(baseUrl+route,{method,headers:{Authorization:'Bearer '+token,'Content-Type':'application/json',...extra},body:body===undefined?undefined:Buffer.isBuffer(body)?body:JSON.stringify(body),signal:AbortSignal.timeout(120000)});
      const json=await response.json();
      result.http.push({method,path:route,status:response.status,success:json.success,requestId:json.meta?.RequestId??json.meta?.requestId,durationMs:Date.now()-start});
      return {status:response.status,json};
    }
    const office=zipSingle('word/document.xml','<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body><w:p><w:r><w:t>SCRUM 452 actual HTTP storage and automatic Office extraction evidence.</w:t></w:r></w:p></w:body></w:document>');
    const cases=[{name:'scanned-pdf',extension:'.pdf',bytes:fs.readFileSync(path.join(__dirname,'fixtures/files/scrum451-ocr-scanned.pdf'))},
      {name:'textual-pdf',extension:'.pdf',bytes:textPdf('SCRUM 452 actual HTTP and automatic hosted OCR verification for a textual PDF.')},{name:'office-docx',extension:'.docx',bytes:office}];
    for (const scenario of cases) {
      let uploadId;
      const docs=[];
      for (const [index,input] of [scenario.bytes].entries()) {
        const extension=scenario.extension;
        const name=scenario.name+extension;
        const init=await request('POST','/api/gestor-documental/almacenamiento/upload-temporal/init',{NombreOriginal:name,TamanoBytes:input.length,Extension:extension,HashSha256Esperado:sha(input),NumeroChunks:1,...(uploadId?{RutaTemporalId:uploadId}:{})});
        requireResponse(init,'UPLOAD_INIT');
        const data=init.json.data;const current=field(data,'RutaTemporalId'); const file=field(data,'ArchivoTemporalId');
        if(uploadId)check(current===uploadId,'UPLOAD_SESSION_MISMATCH'); else uploadId=current;
        const prefix='/api/gestor-documental/almacenamiento/upload-temporal/'+current+'/'+file;
        requireResponse(await request('PUT',prefix+'/chunk/0',input,{'Content-Type':'application/octet-stream','X-Total-Chunks':'1'}),'UPLOAD_CHUNK');
        requireResponse(await request('POST',prefix+'/complete',{}),'UPLOAD_COMPLETE');
        docs.push({IdDocumento:'SCRUM452-'+index,ArchivoTemporalId:file,NombreOriginal:name,Extension:extension,NumeroPaginas:1});
      }
      const requestId=runId+'-'+scenario.name;
      const stored=await request('POST','/api/gestor-documental/almacenamiento',{NombreGabinete:cabinet,RutaTemporalId:uploadId,NombreDocumento:scenario.name,RequestId:requestId,Documentos:docs,NumeroPaginasDeclaradas:1,CamposIndexacion:[{NombreCampo:'REMITENTE',Valor:'SCRUM452 SYNTHETIC E2E',EsObligatorio:false}]});
      requireResponse(stored,'STORAGE');
      const storedDocument=field(stored.json.data,'Documento');const documentId=Number(field(storedDocument,'IdAlmacen'));check(documentId>0,'DOCUMENT_ID_MISSING');
      const proof={scenario:scenario.name,documentId,requestId,storageHttpStatus:stored.status,observations:[],sourceHashes:[sha(scenario.bytes)]};result.documents.push(proof);
      console.log('SCRUM452_HTTP_STORED '+scenario.name);
      const deadline=Date.now()+180000;
      let row;
      while(Date.now()<deadline) {
        row=db('SELECT id,status,last_error_code,manifest_id FROM ra_docproc_storage_intent WHERE document_id='+documentId+' AND cabinet='+literal(cabinet)+' ORDER BY id DESC LIMIT 1')[0];
        if(row&&proof.observations.at(-1)?.status!==row.status)proof.observations.push({at:new Date().toISOString(),status:row.status});
        if(row?.status==='completed')break;
        check(!['failed','obsolete','cancelled'].includes(row?.status),'INTENT_'+String(row?.last_error_code??row?.status));
        await new Promise(resolve=>setTimeout(resolve,1000));
      }
      check(row?.status==='completed','AUTOMATIC_PROCESSING_TIMEOUT');proof.intentId=row.id;
      const jobs=db('SELECT d.docproc_job_id,d.ocr_job_id,d.office_job_id,d.dispatch_key,f.logical_file_id,f.file_hash,f.size_bytes FROM ra_docproc_storage_dispatch d JOIN ra_docproc_storage_manifest_file f ON f.id=d.manifest_file_id WHERE d.intent_id='+Number(row.id)+' ORDER BY f.ordinal');
      check(jobs.length===1,'WHOLE_SET_DISPATCH_REQUIRED');proof.jobs=[];
      for(const job of jobs) {
        const response=await request('GET','/api/document-processing/jobs/'+Number(job.docproc_job_id));requireResponse(response,'JOB_LOOKUP');
        check(field(response.json.data,'Status')==='ready','JOB_NOT_READY');
        const kind=job.ocr_job_id?'ocr':'office';const childId=Number(job.ocr_job_id??job.office_job_id);
        const artifact=db('SELECT id,artifact_path,artifact_hash FROM ra_'+kind+'_artifact WHERE '+kind+'_job_id='+childId+" AND artifact_type='plain_text' ORDER BY id LIMIT 1")[0];
        check(artifact&&fs.existsSync(artifact.artifact_path),'ARTIFACT_MISSING');
        const text=fs.readFileSync(artifact.artifact_path);check(text.toString('utf8').trim().length>10,'REAL_TEXT_REQUIRED');check(sha(text)===artifact.artifact_hash,'ARTIFACT_HASH');
        const stats=db('SELECT COUNT(*) AS chunks FROM ra_'+kind+'_text_chunk WHERE '+kind+'_job_id='+childId)[0];check(stats.chunks>0,'CHUNKS_REQUIRED');
        proof.jobs.push({jobId:job.docproc_job_id,processor:kind,status:'ready',artifactId:artifact.id,textBytes:text.length,textSha256:sha(text),chunks:stats.chunks,logicalFile:job.logical_file_id,artifactFile:path.relative(root,artifact.artifact_path).replace(/\\/g,'/')});
      }
      const snapshot=JSON.parse(db('SELECT policy_snapshot FROM ra_docproc_storage_intent WHERE id='+Number(row.id))[0].policy_snapshot);
      for (const file of snapshot.Files)check(sha(fs.readFileSync(path.join(storage,snapshot.RelativeDirectory,file.LogicalFileId)))===file.FileHash,'ORIGINAL_HASH_CHANGED');
      proof.originalBytesPreserved=true;
      // Leave multiple automatic host iterations without manual dispatch calls.
      await new Promise(resolve=>setTimeout(resolve,2500));
      const count=db('SELECT COUNT(*) AS total FROM ra_docproc_storage_dispatch WHERE intent_id='+Number(row.id))[0].total;
      check(count===1,'REPLAY_DUPLICATED_JOBS');proof.noDuplicatesAfterHostTicks=true;
      console.log('SCRUM452_AUTOMATIC_EXTRACTION_VERIFIED '+scenario.name);
    }
    result.outcome='passed';
  } catch(error) {
    result.outcome='failed';result.failure=error.message.startsWith('SCRUM452_')?error.message:'SCRUM452_LIVE_FAILED_'+String(error.code??error.name).replace(/[^A-Za-z0-9_]/g,'');
    throw error;
  } finally {
    if(child?.exitCode===null) { child.kill(); await Promise.race([once(child,'exit'),new Promise(resolve=>setTimeout(resolve,5000))]); }
    if(created) {
      activeStage='cleanup_owned_database';
      check(/^scrum452_e2e_[a-f0-9]{32}$/.test(database),'OWNED_DATABASE_REQUIRED');
      query('DROP DATABASE '+identifier(database));result.ownedDatabaseRemoved=true;
    }
    result.finishedAt=new Date().toISOString();result.runnerSha256=runnerSourceHash;
    fs.writeFileSync(path.join(owned,'evidence.json'),JSON.stringify(result,null,2));
    console.log('SCRUM452_LIVE_EVIDENCE '+path.relative(root,path.join(owned,'evidence.json')));
  }
}
function sha(bytes){return crypto.createHash('sha256').update(bytes).digest('hex');}
function canonical(...parts){return sha(Buffer.concat(parts.flatMap(value=>{const bytes=Buffer.from(value);const size=Buffer.alloc(4);size.writeUInt32BE(bytes.length);return[size,bytes];})));}
function field(value,key){return value?.[key]??value?.[key[0].toLowerCase()+key.slice(1)];}
function requireResponse(response,stage){
  if(response.status>=400||response.json.success!==true){
    const codes=(response.json.errors??[]).map(e=>e.Code??e.code).filter(v=>/^[A-Z0-9_]+$/.test(v??''));
    throw new Error('SCRUM452_'+stage+'_FAILED_'+(codes.join('_')||response.status));
  }
}
function jwt(key){
  const encode=value=>Buffer.from(JSON.stringify(value)).toString('base64url');
  const now=Math.floor(Date.now()/1000);
  const content=encode({alg:'HS256',typ:'JWT'})+'.'+encode({iss:'scrum452-isolated',aud:'scrum452-isolated',sub:'7',usuarioid:'7',uid:'7',login:'scrum452-e2e',defaulalias:'DA',iat:now,nbf:now-5,exp:now+1800});
  return content+'.'+crypto.createHmac('sha256',key).update(content).digest('base64url');
}
function textPdf(text){
  const stream='BT /F1 14 Tf 60 720 Td ('+text+') Tj ET';
  const objects=['<< /Type /Catalog /Pages 2 0 R >>','<< /Type /Pages /Kids [3 0 R] /Count 1 >>','<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>','<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>','<< /Length '+Buffer.byteLength(stream)+' >>\nstream\n'+stream+'\nendstream'];
  let pdf='%PDF-1.4\n';const offsets=[0];
  objects.forEach((obj,i)=>{offsets.push(Buffer.byteLength(pdf));pdf+=(i+1)+' 0 obj\n'+obj+'\nendobj\n';});
  const xref=Buffer.byteLength(pdf);pdf+='xref\n0 6\n0000000000 65535 f \n'+offsets.slice(1).map(offset=>String(offset).padStart(10,'0')+' 00000 n \n').join('')+'trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n'+xref+'\n%%EOF\n';return Buffer.from(pdf);
}
function zipSingle(name,content){
  const filename=Buffer.from(name),data=Buffer.from(content);let crc=0xffffffff;
  for(const byte of data){crc^=byte;for(let bit=0;bit<8;bit++)crc=(crc>>>1)^((crc&1)?0xedb88320:0);}crc=(crc^0xffffffff)>>>0;
  const local=Buffer.alloc(30);local.writeUInt32LE(0x04034b50);local.writeUInt16LE(20,4);local.writeUInt32LE(crc,14);local.writeUInt32LE(data.length,18);local.writeUInt32LE(data.length,22);local.writeUInt16LE(filename.length,26);
  const central=Buffer.alloc(46);central.writeUInt32LE(0x02014b50);central.writeUInt16LE(20,4);central.writeUInt16LE(20,6);central.writeUInt32LE(crc,16);central.writeUInt32LE(data.length,20);central.writeUInt32LE(data.length,24);central.writeUInt16LE(filename.length,28);
  const end=Buffer.alloc(22);end.writeUInt32LE(0x06054b50);end.writeUInt16LE(1,8);end.writeUInt16LE(1,10);end.writeUInt32LE(central.length+filename.length,12);end.writeUInt32LE(local.length+filename.length+data.length,16);
  return Buffer.concat([local,filename,data,central,filename,end]);
}
main().catch(error => { console.error(error.message.startsWith('SCRUM452_') ? error.message : 'SCRUM452_LIVE_FAILED'); process.exitCode = 1; });
