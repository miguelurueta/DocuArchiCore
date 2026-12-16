// Real HTTP + hosted-worker proof. No application database mutations.
// The live mode uses a GUID-owned local database and synthetic document files.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const net = require('node:net');
const os = require('node:os');
const { once } = require('node:events');
const { parseJsonc } = require('./src/parseLocalJsonc.cjs');
const root = path.resolve(__dirname, '../..');
const api = path.resolve(root, '../DocuArchi.Api');
const scrum509 = process.argv.includes('--scrum509');
const issueKey = scrum509 ? 'SCRUM-509' : 'SCRUM-453';
const administrativePermissions = scrum509 ? [
  'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR', 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR', 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR'
] : ['gd.manager.configuracion'];
function check(value, code) { if (!value) throw new Error('SCRUM453_' + code); }
function setting(key) {
  for (const file of ['appsettings.Development.json', 'appsettings.Production.json', 'appsettings.json']) {
    const location=path.join(api,file); if(!fs.existsSync(location))continue;
    const config=parseJsonc(fs.readFileSync(location,'utf8').replace(/^\uFEFF/,''));
    const value=config.ConnectionStrings?.[key];
    if(typeof value==='string'&&/(?:server|host)\s*=\s*(?:localhost|127\.0\.0\.1)\s*;/i.test(value))return value;
  }
  throw new Error('SCRUM453_LOCAL_SETTING_REQUIRED');
}
const sourceConnection = (process.env.SCRUM453_E2E_SOURCE_CONNECTION || setting('MySqlConnection_DA')).replace(/(?:server|host)\s*=\s*localhost\s*;/i,'server=127.0.0.1;');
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
    throw new Error('SCRUM453_LOCAL_DB_QUERY_FAILED_'+activeStage+(known?'_COLUMN_'+known:'')+(missing?'_MISSING_'+missing:'')+category);
  }
}
function identifier(value) { check(/^[A-Za-z0-9_]+$/.test(value), 'INVALID_IDENTIFIER'); return '`' + value + '`'; }
function batch(statements,connection){
  try{
    cp.execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'src/scrum453MysqlBatch.ps1')],{
      input:JSON.stringify(statements),encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}
    });
  }catch(error){const index=String(error.stderr??'').match(/SCRUM453_BATCH_STATEMENT_FAILED_\d+/)?.[0]??'BATCH_FAILED';throw new Error('SCRUM453_'+activeStage+'_'+index);}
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
  const runId = 'scrum453-live-' + crypto.randomUUID();
  const database = 'scrum453_e2e_' + crypto.randomBytes(16).toString('hex');
  const owned = path.join(root, '.tmp', scrum509 ? 'scrum509-e2e' : 'scrum453', runId);
  fs.mkdirSync(owned, { recursive: true });
  // Legacy system1rut has a short VARCHAR path. Use an owned short temp root
  // rather than changing that legacy schema for the test.
  const storage = path.join(os.tmpdir(), 's453-' + crypto.randomBytes(4).toString('hex'));
  fs.mkdirSync(storage, { recursive: true });
  const targetConnection = sourceConnection.replace(/(?:database|initial catalog)\s*=\s*[^;]*/i, 'database=' + database);
  check(targetConnection !== sourceConnection, 'DATABASE_SETTING_REQUIRED');
  const db = sql => query(sql, targetConnection);
  const cabinet = 'ra_e2e453_documents';
  const sourceCabinet = 'CORRESPO';
  let child, created = false; const secondDatabase = database + "_other";
  const result = { issueKey, runId, startedAt: new Date().toISOString(), outcome: 'running', mysqlVersion: schema.version,
    authentication: { mode: 'synthetic_signed_jwt_isolated_host', normalLoginProved: false, administrativePermissions },
    syntheticDocuments: true, existingDataE2E: false,
    boundary: 'external API process + authenticated HTTP storage + automatic hosted OCR/Office + HTTP job lookup',
    mocks: false, manuallyInvokedWorkers: false, sourceDatabaseMutated: false, documents: [], http: [], endpoints: [], flows: [] };
  function snapshotDatabase() {
    const metadata = db("SELECT TABLE_NAME AS tableName,COLUMN_NAME AS columnName,ORDINAL_POSITION AS position FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND (TABLE_NAME LIKE 'ra_docproc_storage_%' OR TABLE_NAME IN ('ra_docproc_job','ra_ocr_job','ra_office_job','permisos_usuarios_gabinetes')) ORDER BY TABLE_NAME,ORDINAL_POSITION");
    const safeColumns = new Set(['id','scope_key','cabinet','document_id','status','revision','last_error_code','processed_count','skipped_count','failed_count','last_document_id','upper_document_id','actor_id','request_id','created_at','updated_at','operation_id','kind','target_id','manifest_id','intent_id','manifest_file_id','docproc_job_id','ocr_job_id','office_job_id','checkpoint_version','paused','mode','profile_key','updated_by','USUARIOS_DA_Clave_Usuario','NOMBRE_GABINETE','CONSULTA_IMAGEN']);
    const tables = [...new Set(metadata.map(row => row.tableName))];
    return tables.flatMap(table => {
      const selected = metadata.filter(row => row.tableName === table && safeColumns.has(row.columnName)).map(row => row.columnName);
      if (!selected.length) return [];
      const sql = 'SELECT ' + selected.map(identifier).join(',') + ' FROM ' + identifier(table) + ' ORDER BY ' + selected.map(identifier).join(',');
      return [{ table, columns: selected, sql, rows: db(sql) }];
    });
  }
  try {
    activeStage='create_owned_database';
    query('CREATE DATABASE ' + identifier(database) + ' CHARACTER SET utf8 COLLATE utf8_bin'); created = true;
    query('CREATE DATABASE ' + identifier(secondDatabase) + ' CHARACTER SET utf8 COLLATE utf8_bin');
    const required = ['system1', 'system1rut', 'detalle_gabienete', 'disco_detalle', 'logdocuarchi', 'registro_producion_documental',
      'ra_cert_indice_expediente', 'ra_log_sotorage_compensacion', 'ra_tipo_documento', 'da_extension', 'relacion_usu_grup', 'permisos_grupos_gabinetes', 'permisos_usuarios_gabinetes'];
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
      'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/Sql/01-up-mysql51.sql',
      'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql'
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
      "INSERT INTO ra_ocr_engine_config(id,engine_key,provider,display_name,languages,timeout_seconds,max_parallel_jobs,created_at) VALUES(1000,'scrum453-live','OcrMyPdfLocal','SCRUM453 isolated test','eng',90,1,UTC_TIMESTAMP())",
      "INSERT INTO ra_ocr_profile_config(id,profile_key,engine_config_id,source_kind,file_extensions,force_ocr,redo_ocr,skip_text,deskew,optimize_level,min_text_length,min_mean_confidence,created_at) VALUES(1000,'scrum453-live',1000,'generic','*',1,0,0,0,0,10,0,UTC_TIMESTAMP())",
      'INSERT INTO ra_docproc_storage_policy(scope_key,cabinet,policy_key,mode,profile_key,paused,revision,updated_by,request_id,created_at) VALUES(' + literal(scope) + ",''," + literal(policyKey) + ",'enabled','scrum453-live',0,1,7," + literal(runId) + ',UTC_TIMESTAMP())'
    ].join(';'));
    db('INSERT INTO permisos_usuarios_gabinetes(USUARIOS_DA_Clave_Usuario,NOMBRE_GABINETE,CONSULTA_IMAGEN) VALUES(42,'+literal(cabinet)+',1)');
    const secondConnection = targetConnection.replace('database=' + database, 'database=' + secondDatabase);
    const ownTables = db("SELECT TABLE_NAME AS name FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'").map(row => row.name);
    batch(ownTables.map(table => 'CREATE TABLE ' + identifier(table) + ' LIKE ' + identifier(database) + '.' + identifier(table)), secondConnection);
    batch(['system1','system1rut','detalle_gabienete','disco_detalle'].map(table => 'INSERT INTO '+identifier(table)+' SELECT * FROM '+identifier(database)+'.'+identifier(table)),secondConnection);
    batch(['INSERT INTO permisos_usuarios_gabinetes(USUARIOS_DA_Clave_Usuario,NOMBRE_GABINETE,CONSULTA_IMAGEN) VALUES(42,'+literal(cabinet)+',0)'],secondConnection);
    if (scrum509) result.databaseBefore = snapshotDatabase();
    console.log('SCRUM453_ISOLATED_FIXTURE_READY');
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const baseUrl = 'http://127.0.0.1:' + listener.address().port; await new Promise(resolve => listener.close(resolve));
    const signingKey = crypto.randomBytes(48).toString('hex');
    const config = {
      ASPNETCORE_ENVIRONMENT: 'Production', DOTNET_ENVIRONMENT: 'Production', DbEngine: 'mysql',
      Jwt__Key: signingKey, Jwt__Issuer: 'scrum453-isolated', Jwt__Audience: 'scrum453-isolated',
      FeatureFlags__StorageEngineV2: 'true', EmailDispatch__EnableDispatchService: 'false',
      StorageUpload__AllowedExtensions__0: '.pdf', StorageUpload__AllowedExtensions__1: '.docx',
      DocumentProcessing__StorageIntegration__Enabled: 'true', DocumentProcessing__StorageIntegration__BaseScopes__DA: scope,
      DocumentProcessing__StorageIntegration__Dispatch__Enabled: 'true', DocumentProcessing__StorageIntegration__Dispatch__MaxTransientAttempts: '1',
      DocumentProcessing__StorageIntegration__BaseScopes__other: scope + '-other',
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
    config['Logging__LogLevel__DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud']='Information';
    // Override every configured alias, so this API cannot write to any normal DB.
    for (const file of ['appsettings.json', 'appsettings.Development.json', 'appsettings.Production.json']) {
      const filePath = path.join(api, file); if (!fs.existsSync(filePath)) continue;
      for (const match of fs.readFileSync(filePath, 'utf8').matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g)) config['ConnectionStrings__' + match[1]] = targetConnection;
    }
    config.ConnectionStrings__MySqlConnection_DA = targetConnection;
    config.ConnectionStrings__MySqlConnection_other = secondConnection;
    const binary = path.resolve(process.env.SCRUM453_E2E_API_BINARY || path.join(root, '.tmp/scrum453-implementation/artifacts/bin/DocuArchi.Api/debug/DocuArchi.Api.dll'));
    const binaryDirectory = path.dirname(binary);
    result.apiBinarySha256 = sha(fs.readFileSync(binary));
    result.runtimeAssemblies = Object.fromEntries(['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'].map(name => [name,sha(fs.readFileSync(path.join(binaryDirectory,name+'.dll')))]));
    async function stop() {
      if(child?.exitCode === null && child.signalCode === null) { child.kill(); await Promise.race([once(child,'exit'),new Promise(resolve=>setTimeout(resolve,5000))]); check(child.exitCode !== null || child.signalCode !== null,'OWNED_API_STOP_TIMEOUT'); }
    }
    async function start(overrides={}) {
      await stop();
      const log = fs.openSync(path.join(owned, 'api.private.log'), 'a');
      child = cp.spawn('dotnet',[binary,'--urls',baseUrl,'--environment','Production'],{cwd:api,windowsHide:true,stdio:['ignore',log,log],env:{...process.env,...config,...overrides}});fs.closeSync(log);
      let ready=false;
      for(let i=0;i<100;i++){check(child.exitCode===null&&child.signalCode===null,'API_EXITED');try{if((await fetch(baseUrl+'/swagger/v1/swagger.json')).status===200){ready=true;break;}}catch{}await new Promise(resolve=>setTimeout(resolve,500));}
      check(ready,'API_NOT_READY');
    }
    const stoppedWorkers={DocumentProcessing__StorageIntegration__Dispatch__Enabled:'false',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false'};
    await start(stoppedWorkers);
    const token = jwt(signingKey);
    const capabilityTokens = scrum509 ? new Map(administrativePermissions.map(permission => [permission,jwt(signingKey,{perm:[permission]})])) : new Map();
    function defaultRequestToken(method,route) {
      if(!scrum509)return token;
      const pathname=route.split('?')[0],prefix='/api/document-processing/storage';
      let permission;
      if(pathname===prefix+'/policy')permission=method==='GET'?administrativePermissions[0]:method==='PUT'?administrativePermissions[1]:undefined;
      else if(pathname===prefix+'/pause'&&method==='PUT'||pathname===prefix+'/backfills'&&method==='POST')permission=administrativePermissions[2];
      else if(pathname===prefix+'/intents'||pathname.startsWith(prefix+'/intents/')||pathname.startsWith(prefix+'/operations/'))permission=method==='GET'?administrativePermissions[0]:method==='POST'?administrativePermissions[2]:undefined;
      return capabilityTokens.get(permission)??token;
    }
    if(scrum509)result.authentication.positiveAdministrativeSessions='Each normal administrative request uses only its required capability; explicit negative/other-base sessions are preserved in exchanges.';
    async function request(method, route, body, extra={}) {
      const start=Date.now();
      const {'X-Anonymous':anonymous,'X-Test-Token':testToken,...publicHeaders}=extra;
      const requestToken=testToken??defaultRequestToken(method,route);
      const correlationId=runId+'-'+result.http.length;
      const response=await fetch(baseUrl+route,{method,headers:{...(anonymous?{}:{Authorization:'Bearer '+requestToken}),'Content-Type':'application/json','X-Correlation-ID':correlationId,...publicHeaders},body:body===undefined?undefined:Buffer.isBuffer(body)?body:JSON.stringify(body),signal:AbortSignal.timeout(120000)});
      const raw=await response.text(); const json=raw?JSON.parse(raw):{};
      let actualInput = body ?? null;
      if (scrum509 && Buffer.isBuffer(body)) {
        const inputFolder=path.join(owned,'entradas');fs.mkdirSync(inputFolder,{recursive:true});
        const file=path.join(inputFolder,sha(body)+'.bin');fs.writeFileSync(file,body);
        actualInput={binaryFile:path.relative(owned,file),length:body.length,sha256:sha(body)};
      }
      result.http.push({method,path:route,status:response.status,success:json.success,requestId:json.meta?.RequestId??json.meta?.requestId,durationMs:Date.now()-start,
        ...(scrum509 ? { input:{body:actualInput,headers:{'Content-Type':publicHeaders['Content-Type']??'application/json','X-Correlation-ID':correlationId},authenticated:!anonymous,
          claims:anonymous?null:JSON.parse(Buffer.from(requestToken.split('.')[1],'base64url').toString('utf8'))},
          output:{body:json,headers:{'Content-Type':response.headers.get('Content-Type'),'X-Correlation-ID':response.headers.get('X-Correlation-ID'),Location:response.headers.get('Location')}} } : {}),
        codes:(json.errors??[]).map(error=>error.Code).filter(code=>/^[A-Z0-9_]{1,100}$/.test(code??'')),technicalCode:json.meta?.Metadata?.TechnicalCode,
        ...(method==='GET'&&route.startsWith('/api/document-processing/storage/operations/')&&json.data?{durableState:Object.fromEntries(['status','revision','processedCount','skippedCount','failedCount','checkpoint'].map(key=>[key,json.data[key]]))}:{})});
      return {status:response.status,json,location:response.headers.get("Location")};
    }
    const prefix='/api/document-processing/storage';
    const proofByCase=new Map();
    function record(caseId,flowId,expected,observed,assertions){
      const proof={caseId,flowId,expected,observed,assertions,status:'passed',at:new Date().toISOString()};
      result.endpoints.push(proof);proofByCase.set(caseId,proof);
    }
    async function expectHttp(method,route,body,status,code,claims){
      const response=await request(method,route,body,claims?{'X-Test-Token':jwt(signingKey,claims)}:{});
      check(response.status===status,'HTTP_'+status+'_EXPECTED_'+response.status+'_'+(response.json.errors?.[0]?.Code??'NO_CODE'));
      if(code)check(response.json.errors?.[0]?.Code===code,'PUBLIC_CODE_'+code);
      return response;
    }
    const absentId='ffffffffffffffffffffffffffffffff';
    const routeMatrix=[['GET','/policy'],['PUT','/policy',{mode:'disabled',expectedRevision:0}],['PUT','/pause',{paused:true,expectedRevision:1}],
      ['GET','/intents?gabinete='+cabinet],['GET','/intents/1'],['POST','/intents/1/retry',{expectedRevision:1,idempotencyKey:'auth'}],
      ['POST','/backfills',{gabinete:cabinet,idempotencyKey:'auth',batchSize:1}],['GET','/operations/'+absentId],
      ['POST','/operations/'+absentId+'/resume',{expectedRevision:1,idempotencyKey:'auth'}],['GET','/documents/1/text?gabinete='+cabinet],['GET','/search?gabinete='+cabinet+'&query=SCRUM']];
    for(const [index,[method,route,body]] of routeMatrix.entries()){
      check((await request(method,prefix+route,body,{'X-Anonymous':'1'})).status===401,'AUTHENTICATION_ROUTE_'+index);
      if(index<9)await expectHttp(method,prefix+route,body,403,'STORAGE_PROCESSING_ADMIN_REQUIRED',{perm:[]});
      if(scrum509&&index<9){
        const required=[0,1,2,0,0,2,2,0,2][index];
        for(const permission of ['gd.manager.configuracion',...administrativePermissions.filter((_,i)=>i!==required)])
          await expectHttp(method,prefix+route,body,403,'STORAGE_PROCESSING_ADMIN_REQUIRED',{perm:[permission]});
      }
    }
    const initial=await expectHttp('GET',prefix+'/policy',undefined,200);
    check(initial.json.data.revision===1 && initial.json.data.effectiveEnabled===true,'BASE_POLICY');
    await expectHttp('GET',prefix+'/policy?gabinete=bad%3Bname',undefined,400);
    const otherPolicy=await expectHttp('GET',prefix+'/policy',undefined,200,undefined,{defaulalias:'other'});
    check(otherPolicy.json.data.revision===0&&!otherPolicy.json.data.effectiveEnabled,'OTHER_BASE_POLICY');
    record('E2E-01','F-01','200 scoped policy; 400 malformed; 401/403 enforced','base revision 1; other physical base disabled revision 0',['server scope','authentication','admin permission','canonical cabinet syntax']);
    const auditBefore=Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_policy_audit')[0].n);
    const competitors=await Promise.all([8,9].map(maxPages=>request('PUT',prefix+'/policy',{mode:'enabled',profileKey:'scrum453-live',maxPages,expectedRevision:1})));
    check(competitors.filter(r=>r.status===200).length===1&&competitors.filter(r=>r.status===409).length===1,'POLICY_CONCURRENT_REVISION');
    check(Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_policy_audit')[0].n)===auditBefore+1,'POLICY_AUDIT_ATOMIC');
    await expectHttp('PUT',prefix+'/policy',{mode:'enabled',profileKey:'absent',expectedRevision:2},400,'STORAGE_PROCESSING_PROFILE_INVALID');
    check(Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_policy_audit')[0].n)===auditBefore+1,'INVALID_PROFILE_NO_AUDIT');
    await expectHttp('PUT',prefix+'/policy',{gabinete:cabinet,mode:'inherit',expectedRevision:0},200);
    const inherited=await expectHttp('GET',prefix+'/policy?gabinete='+cabinet,undefined,200);
    check(inherited.json.data.mode==='inherit'&&inherited.json.data.effectiveEnabled&&inherited.json.data.baseRevision===2,'POLICY_INHERITANCE');
    record('E2E-02','F-01','one 200 and one 409; invalid profile 400 without audit','single base update and audit; cabinet inherits enabled',['independent concurrent HTTP requests','audit count','profile validation','inheritance']);
    await expectHttp('PUT',prefix+'/pause',{paused:true,expectedRevision:2},200);
    const cabinetPause=await expectHttp('PUT',prefix+'/pause',{gabinete:cabinet,paused:false,expectedRevision:1},200);
    check(cabinetPause.json.data.effectivePaused===true,'BASE_PAUSE_PRECEDENCE');
    await expectHttp('PUT',prefix+'/pause',{paused:false,expectedRevision:2},409,'STORAGE_PROCESSING_REVISION_CONFLICT');
    let pauseProved=false;

    await start();
    const office=zipSingle('word/document.xml','<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body><w:p><w:r><w:t>SCRUM 453 actual HTTP storage and automatic Office extraction evidence.</w:t></w:r></w:p></w:body></w:document>');
    const cases=[{name:'scanned-pdf',extension:'.pdf',bytes:fs.readFileSync(path.join(__dirname,'fixtures/files/scrum451-ocr-scanned.pdf'))},
      {name:'textual-pdf',extension:'.pdf',bytes:textPdf('SCRUM 453 actual HTTP and automatic hosted OCR verification for a textual PDF.')},{name:'office-docx',extension:'.docx',bytes:office}];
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
        docs.push({IdDocumento:'SCRUM453-'+index,ArchivoTemporalId:file,NombreOriginal:name,Extension:extension,NumeroPaginas:1});
      }
      const requestId=runId+'-'+scenario.name;
      const stored=await request('POST','/api/gestor-documental/almacenamiento',{NombreGabinete:cabinet,RutaTemporalId:uploadId,NombreDocumento:scenario.name,RequestId:requestId,Documentos:docs,NumeroPaginasDeclaradas:1,CamposIndexacion:[{NombreCampo:'REMITENTE',Valor:'SCRUM453 SYNTHETIC E2E',EsObligatorio:false}]});
      requireResponse(stored,'STORAGE');
      const storedDocument=field(stored.json.data,'Documento');const documentId=Number(field(storedDocument,'IdAlmacen'));check(documentId>0,'DOCUMENT_ID_MISSING');
      const proof={scenario:scenario.name,documentId,requestId,storageHttpStatus:stored.status,observations:[],sourceHashes:[sha(scenario.bytes)]};result.documents.push(proof);
      console.log('SCRUM453_HTTP_STORED '+scenario.name);
      if(!pauseProved){
        await new Promise(resolve=>setTimeout(resolve,2500));
        check(Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_dispatch')[0].n)===0,'PAUSED_POLICY_NO_DISPATCH');
        const pausedIntent=db('SELECT status FROM ra_docproc_storage_intent WHERE document_id='+documentId+' ORDER BY id DESC LIMIT 1')[0];
        check(pausedIntent?.status==='paused','PAUSED_INTENT');
        await expectHttp('PUT',prefix+'/pause',{paused:false,expectedRevision:3},200);
        check(Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_backfill')[0].n)===0,'UNPAUSE_NO_IMPLICIT_BACKFILL');
        pauseProved=true;
        record('E2E-03','F-01','base pause dominates override; paused intent creates no job; unpause does not start backfill','persisted paused intent with zero dispatches; explicit unpause then processing',['base/override pause','worker real','optimistic conflict','no implicit backfill']);
      }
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
      console.log('SCRUM453_AUTOMATIC_EXTRACTION_VERIFIED '+scenario.name);
    }
    // Stop only the owned API. Read-only calls now run with every processing gate off.
    await start({...stoppedWorkers,DocumentProcessing__StorageIntegration__Enabled:'false'});
    const first=result.documents[0], officeDoc=result.documents.find(doc=>doc.scenario==='office-docx');
    const jobsBefore=Number(db('SELECT COUNT(*) AS n FROM ra_docproc_job')[0].n);
    const intentsBefore=Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_intent')[0].n);
    for(const doc of result.documents){
      const text=await expectHttp('GET',prefix+'/documents/'+doc.documentId+'/text?gabinete='+cabinet,undefined,200);
      check(text.json.data.availability==='ready'&&text.json.data.fragments.length>0,'READ_REAL_TEXT_'+doc.scenario);
      doc.searchTerm=text.json.data.fragments.map(fragment=>fragment.text).join(' ').match(/[A-Za-z]{3,}/)?.[0];
      check(text.json.data.fragments.every(fragment=>fragment.referenceKey&&fragment.logicalFileId&&!('path' in fragment)),'SAFE_FRAGMENT_REFERENCE');
    }
    const officeText=await expectHttp('GET',prefix+'/documents/'+officeDoc.documentId+'/text?gabinete='+cabinet,undefined,200);
    check(officeText.json.data.fragments.some(fragment=>fragment.text.includes('SCRUM 453')),'EXPECTED_OFFICE_TEXT');
    if(scrum509){
      const reader=await expectHttp('GET',prefix+'/documents/'+officeDoc.documentId+'/text?gabinete='+cabinet,undefined,200,undefined,{perm:[]});
      check(reader.json.data.availability==='ready'&&reader.json.data.fragments.length>0,'DOCUMENTARY_READER_WITHOUT_ADMIN');
      result.documentaryReaderWithoutAdmin={status:reader.status,availability:reader.json.data.availability,administrativePermissions:[],httpIndex:result.http.length-1};
    }
    const search1=await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=SCRUM&pageSize=1',undefined,200);
    check(search1.json.data.total>=2&&search1.json.data.items.length===1,'SEARCH_TOTAL_BEFORE_PAGE');
    const search2=await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=SCRUM&pageSize=1&page=2',undefined,200);
    check(search2.json.data.total===search1.json.data.total&&search2.json.data.items.length===1,'SEARCH_STABLE_PAGE');
    check(search1.json.data.items[0].documentId!==search2.json.data.items[0].documentId,'PAGE_DOCUMENT_ORDER');
    check((await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=%25%25%25',undefined,200)).json.data.total===0,'LITERAL_WILDCARD');
    await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=ab',undefined,400);
    await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=SCRUM&pageSize=101',undefined,400);
    await start({...stoppedWorkers,DocumentProcessing__StorageIntegration__Enabled:'false',DocumentProcessing__StorageIntegration__Query__MaxDocuments:'1'});
    const bounded=await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=SCRUM',undefined,400,'STORAGE_PROCESSING_QUERY_BUDGET');
    check(bounded.json.data===null,'BUDGET_NO_PARTIAL_PAGE');
    await start({...stoppedWorkers,DocumentProcessing__StorageIntegration__Enabled:'false'});
    const hiddenCabinet='ra_e2e453_hidden';
    db('CREATE TABLE '+identifier(hiddenCabinet)+' LIKE '+identifier(cabinet));
    db('INSERT INTO '+identifier(hiddenCabinet)+' SELECT * FROM '+identifier(cabinet));
    db('INSERT INTO system1rut(IDRUT,gabinete,Est_rut,tipo_rut,ruta_gabi,orden_rut) SELECT COALESCE(MAX(IDRUT),0)+1,'+literal(hiddenCabinet)+',1,1,'+literal(storage)+',1 FROM system1rut');
    db('INSERT INTO permisos_usuarios_gabinetes(USUARIOS_DA_Clave_Usuario,NOMBRE_GABINETE,CONSULTA_IMAGEN) VALUES(42,'+literal(hiddenCabinet)+',0)');
    await expectHttp('GET',prefix+'/documents/'+first.documentId+'/text?gabinete='+hiddenCabinet,undefined,404,'STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE');
    await expectHttp('GET',prefix+'/search?gabinete='+hiddenCabinet+'&query=SCRUM',undefined,404,'STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE');
    db('UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0 WHERE USUARIOS_DA_Clave_Usuario=42');
    await expectHttp('GET',prefix+'/documents/'+first.documentId+'/text?gabinete='+cabinet,undefined,404,'STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE');
    await expectHttp('GET',prefix+'/search?gabinete='+cabinet+'&query=SCRUM',undefined,404,'STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE');
    db('UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=1 WHERE USUARIOS_DA_Clave_Usuario=42');
    batch(['INSERT INTO '+identifier(cabinet)+' SELECT * FROM '+identifier(database)+'.'+identifier(cabinet)],secondConnection);
    await expectHttp('GET',prefix+'/documents/'+first.documentId+'/text?gabinete='+cabinet,undefined,404,'STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE',{defaulalias:'other'});
    const snapshot=JSON.parse(db('SELECT policy_snapshot FROM ra_docproc_storage_intent WHERE id='+Number(first.intentId))[0].policy_snapshot);
    const physical=path.join(storage,snapshot.RelativeDirectory,snapshot.Files[0].LogicalFileId), original=fs.readFileSync(physical);
    check(first.searchTerm,'FIRST_DOCUMENT_SEARCH_TERM');
    const currentQuery=prefix+'/search?gabinete='+cabinet+'&documentId='+first.documentId+'&query='+encodeURIComponent(first.searchTerm);
    check((await expectHttp('GET',currentQuery,undefined,200)).json.data.total>0,'CURRENT_DOCUMENT_MATCH');
    try{
      fs.writeFileSync(physical,Buffer.concat([original,Buffer.from('\nchanged synthetic version')]));
      const obsolete=await expectHttp('GET',prefix+'/documents/'+first.documentId+'/text?gabinete='+cabinet,undefined,200);
      check(obsolete.json.data.availability==='obsolete'&&obsolete.json.data.fragments.length===0,'OLD_TEXT_EXCLUDED_WITH_GATE_OFF');
      check((await expectHttp('GET',currentQuery,undefined,200)).json.data.total===0,'OLD_SEARCH_TEXT_EXCLUDED');
    }finally{fs.writeFileSync(physical,original);}
    check(Number(db('SELECT COUNT(*) AS n FROM ra_docproc_job')[0].n)===jobsBefore&&Number(db('SELECT COUNT(*) AS n FROM ra_docproc_storage_intent')[0].n)===intentsBefore,'GET_NO_JOBS_OR_INTENTS');
    record('E2E-10','F-03','authorized current OCR/Office text with processing off; revoked/other base 404; substituted version obsolete','three real provider results readable; revocation and physical replacement rejected',['scanned PDF','textual PDF','DOCX','same token revocation','physical hash','no writes on GET']);
    record('E2E-11','F-03','exact total before page; literal escaping; invalid request rejected; revoked and other base hidden','stable total and two pages; wildcard literal zero; 400/404 variants',['current authorization before count','literal LIKE','query validation','OCR disabled']);
    result.flows.push({flowId:'F-03',status:'passed'});
    const list=await expectHttp('GET',prefix+'/intents?gabinete='+cabinet+'&pageSize=1',undefined,200);
    check(list.json.data.total===intentsBefore&&list.json.data.items.length===1,'ADMIN_LIST_TOTAL');
    await expectHttp('GET',prefix+'/intents?gabinete='+cabinet+'&status=bad',undefined,400);
    await expectHttp('GET',prefix+'/intents?gabinete='+cabinet+'&pageSize=101',undefined,400);
    const detail=await expectHttp('GET',prefix+'/intents/'+first.intentId,undefined,200);
    check(detail.json.data.documentId===first.documentId&&detail.json.data.status==='completed'&&!('policySnapshot' in detail.json.data),'SAFE_INTENT_DETAIL');
    await expectHttp('GET',prefix+'/intents/'+first.intentId,undefined,404,'STORAGE_PROCESSING_INTENT_NOT_FOUND',{defaulalias:'other'});
    await expectHttp('POST',prefix+'/intents/'+first.intentId+'/retry',{expectedRevision:detail.json.data.revision,idempotencyKey:'completed-not-retryable'},409,'STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE');
    record('E2E-04','F-02','scoped and filtered total/page; invalid state/page rejected','count matches durable intentions; one item page; 400 alternatives',['scope','paging','no snapshots']);
    record('E2E-05','F-02','safe durable state; other physical base 404','completed identity and versions; other base denied',['current persisted state','anti-enumeration']);
    // Accept paused backfill without any worker and prove its checkpoint survives restart.
    let policy=await expectHttp('GET',prefix+'/policy',undefined,200);
    await expectHttp('PUT',prefix+'/pause',{paused:true,expectedRevision:policy.json.data.revision},200);
    const backfillBody={gabinete:cabinet,idempotencyKey:'backfill-main',batchSize:1};
    const backfill=await expectHttp('POST',prefix+'/backfills',backfillBody,202);
    check(backfill.location===backfill.json.data.statusUrl&&backfill.json.data.status==='paused','PAUSED_BACKFILL_ACCEPTANCE');
    const operationId=backfill.json.data.operationId;
    const replay=await expectHttp('POST',prefix+'/backfills',backfillBody,202);
    check(replay.json.data.operationId===operationId,'BACKFILL_REPLAY');
    await expectHttp('POST',prefix+'/backfills',{...backfillBody,batchSize:2},409,'STORAGE_PROCESSING_OPERATION_CONFLICT');
    await expectHttp('POST',prefix+'/backfills',{...backfillBody,batchSize:101},400);
    const beforeRestart=await expectHttp('GET',prefix+'/operations/'+operationId,undefined,200);
    check(beforeRestart.json.data.status==='paused'&&beforeRestart.json.data.checkpoint,'OPAQUE_CHECKPOINT');
    await start({...stoppedWorkers,DocumentProcessing__StorageIntegration__Enabled:'false'});
    const afterRestart=await expectHttp('GET',prefix+'/operations/'+operationId,undefined,200);
    check(afterRestart.json.data.checkpoint===beforeRestart.json.data.checkpoint,'DURABLE_CHECKPOINT_AFTER_RESTART');
    await expectHttp('GET',prefix+'/operations/'+operationId,undefined,404,'STORAGE_PROCESSING_OPERATION_NOT_FOUND',{defaulalias:'other'});
    policy=await expectHttp('GET',prefix+'/policy',undefined,200);
    await expectHttp('PUT',prefix+'/pause',{paused:false,expectedRevision:policy.json.data.revision},200);
    const resumeBody={expectedRevision:afterRestart.json.data.revision,idempotencyKey:'resume-main'};
    const resumed=await expectHttp('POST',prefix+'/operations/'+operationId+'/resume',resumeBody,202);
    check(resumed.json.data.operationId===operationId&&resumed.json.data.status==='paused','DISABLED_GATE_RESUME_PAUSED');
    const resumeReplay=await expectHttp('POST',prefix+'/operations/'+operationId+'/resume',resumeBody,202);
    check(resumeReplay.json.data.operationId===operationId,'RESUME_REPLAY');
    await expectHttp('POST',prefix+'/operations/'+operationId+'/resume',{...resumeBody,expectedRevision:resumeBody.expectedRevision+1},409,'STORAGE_PROCESSING_OPERATION_CONFLICT');
    const paused=await expectHttp('GET',prefix+'/operations/'+operationId,undefined,200);
    await start();
    await expectHttp('POST',prefix+'/operations/'+operationId+'/resume',{expectedRevision:paused.json.data.revision,idempotencyKey:'resume-enabled'},202);
    let complete,checkpointAdvanced=false;const deadline=Date.now()+120000;
    while(Date.now()<deadline){
      complete=await expectHttp('GET',prefix+'/operations/'+operationId,undefined,200);
      if(!checkpointAdvanced&&complete.json.data.skippedCount>0&&complete.json.data.status!=='completed'){
        policy=await expectHttp('GET',prefix+'/policy',undefined,200);
        await expectHttp('PUT',prefix+'/pause',{paused:true,expectedRevision:policy.json.data.revision},200);
        let interrupted;const pauseDeadline=Date.now()+15000;
        while(Date.now()<pauseDeadline){interrupted=await expectHttp('GET',prefix+'/operations/'+operationId,undefined,200);if(interrupted.json.data.status==='paused')break;await new Promise(resolve=>setTimeout(resolve,100));}
        check(interrupted?.json.data.status==='paused'&&interrupted.json.data.skippedCount>0,'BACKFILL_PAUSED_AFTER_PROGRESS');
        await start(stoppedWorkers);
        const durable=await expectHttp('GET',prefix+'/operations/'+operationId,undefined,200);
        check(durable.json.data.checkpoint===interrupted.json.data.checkpoint&&durable.json.data.skippedCount===interrupted.json.data.skippedCount,'PROGRESS_SURVIVES_RESTART');
        result.checkpointProof={skippedCount:durable.json.data.skippedCount,checkpoint:durable.json.data.checkpoint,preservedAfterRestart:true};
        policy=await expectHttp('GET',prefix+'/policy',undefined,200);
        await expectHttp('PUT',prefix+'/pause',{paused:false,expectedRevision:policy.json.data.revision},200);
        await start();
        await expectHttp('POST',prefix+'/operations/'+operationId+'/resume',{expectedRevision:durable.json.data.revision,idempotencyKey:'resume-progress'},202);
        checkpointAdvanced=true;
      }
      if(complete.json.data.status==='completed')break;
      await new Promise(resolve=>setTimeout(resolve,100));
    }
    check(complete?.json.data.status==='completed','BACKFILL_COMPLETION');
    check(checkpointAdvanced,'NONZERO_CHECKPOINT_PROOF_REQUIRED');
    check(complete.json.data.skippedCount>=3,'BACKFILL_SKIPS_CURRENT_TEXT');
    check(Number(db('SELECT COUNT(*) AS n FROM ra_docproc_job')[0].n)===jobsBefore,'BACKFILL_NO_DUPLICATE_JOBS');
    await expectHttp('POST',prefix+'/operations/'+operationId+'/resume',{expectedRevision:complete.json.data.revision,idempotencyKey:'completed-resume'},409,'STORAGE_PROCESSING_REVISION_CONFLICT');
    record('E2E-07','F-02','paused 202 durable backfill; replay; no duplicate jobs','one original operation and backfill; skips three extracted documents',['paused acceptance','replay','payload conflict','invalid batch','checkpoint']);
    record('E2E-08','F-02','state and checkpoint correspond to original operation across restart','same paused checkpoint; completed counters; other base 404',['durable original ID','opaque checkpoint','physical base isolation']);
    record('E2E-09','F-02','resume preserves original identity and checkpoint; disabled gate remains paused','202 replay stable; payload conflict; real worker completes',['restart','gate off','revision conflict','no duplicate processing']);
    // Suspend one direct, owned provider process to produce a real timeout.
    // Recovery reruns the actual engine with the original job/configuration/snapshot.
    db('UPDATE ra_ocr_engine_config SET timeout_seconds=15 WHERE id=1000');
    const faultScript=path.join(__dirname,'src/scrum453PauseOwnedProvider.ps1');
    result.providerFaultHelperSha256=sha(fs.readFileSync(faultScript));
    const fault=cp.spawn('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',faultScript,
      '-ApiProcessId',String(child.pid),'-OwnedStorageRoot',storage,
      ...(scrum509?['-ExpectedApiBinaryPath',binary,'-ExpectedApiBinarySha256',result.apiBinarySha256,'-RunnerProcessId',String(process.pid)]:[])],{windowsHide:true,stdio:['ignore','pipe','pipe']});
    let faultOutput='',faultError='';fault.stdout.on('data',data=>{faultOutput+=data.toString();});fault.stderr.on('data',data=>{faultError+=data.toString();});
    const faultDone=once(fault,'exit');
    const bytes=fs.readFileSync(path.join(__dirname,'fixtures/files/scrum451-ocr-scanned.pdf'));
    const upload=await request('POST','/api/gestor-documental/almacenamiento/upload-temporal/init',
      {NombreOriginal:'retry-timeout.pdf',TamanoBytes:bytes.length,Extension:'.pdf',HashSha256Esperado:sha(bytes),NumeroChunks:1});requireResponse(upload,'RETRY_UPLOAD_INIT');
    const session=field(upload.json.data,'RutaTemporalId'),fileId=field(upload.json.data,'ArchivoTemporalId');
    const uploadPrefix='/api/gestor-documental/almacenamiento/upload-temporal/'+session+'/'+fileId;
    requireResponse(await request('PUT',uploadPrefix+'/chunk/0',bytes,{'Content-Type':'application/octet-stream','X-Total-Chunks':'1'}),'RETRY_CHUNK');
    requireResponse(await request('POST',uploadPrefix+'/complete',{}),'RETRY_COMPLETE');
    const storedRetry=await request('POST','/api/gestor-documental/almacenamiento',{NombreGabinete:cabinet,RutaTemporalId:session,NombreDocumento:'retry-timeout',RequestId:runId+'-timeout',
      Documentos:[{IdDocumento:'SCRUM453-RETRY',ArchivoTemporalId:fileId,NombreOriginal:'retry-timeout.pdf',Extension:'.pdf',NumeroPaginas:1}],NumeroPaginasDeclaradas:1,
      CamposIndexacion:[{NombreCampo:'REMITENTE',Valor:'SCRUM453 SYNTHETIC RETRY',EsObligatorio:false}]});requireResponse(storedRetry,'RETRY_STORAGE');
    const retryDocumentId=Number(field(field(storedRetry.json.data,'Documento'),'IdAlmacen'));
    let failed;const faultDeadline=Date.now()+90000;
    while(Date.now()<faultDeadline){failed=db('SELECT id,status,revision,last_error_code FROM ra_docproc_storage_intent WHERE document_id='+retryDocumentId+' ORDER BY id DESC LIMIT 1')[0];if(failed?.status==='failed')break;await new Promise(resolve=>setTimeout(resolve,500));}
    await faultDone;
    result.providerFault={exitCode:fault.exitCode,suspended:faultOutput.includes('SCRUM453_OWNED_PROVIDER_SUSPENDED'),
      safeCodes:[...new Set(faultError.match(/SCRUM453_[A-Z0-9_]+/g)??[])]};
    check(fault.exitCode===0&&result.providerFault.suspended,'REAL_PROVIDER_FAULT');
    check(failed?.status==='failed','REAL_PROVIDER_TIMEOUT_REQUIRED');
    const childBefore=db('SELECT d.docproc_job_id,d.ocr_job_id,j.attempt_count,j.selected_config_json,j.error_code FROM ra_docproc_storage_dispatch d JOIN ra_ocr_job j ON j.id=d.ocr_job_id WHERE d.intent_id='+Number(failed.id))[0];
    check(['CTX_HIST_OCR_TIMEOUT','OCR_TIMEOUT','OCR_JOB_TIMEOUT'].includes(childBefore.error_code),'KNOWN_REAL_TIMEOUT');
    await start(stoppedWorkers);
    const attemptBody={expectedRevision:Number(failed.revision),idempotencyKey:'retry-real-timeout'};
    const retryAccepted=await expectHttp('POST',prefix+'/intents/'+failed.id+'/retry',attemptBody,202);
    const retryId=retryAccepted.json.data.operationId;
    check(retryAccepted.location===retryAccepted.json.data.statusUrl,'RETRY_LOCATION');
    const retryReplay=await expectHttp('POST',prefix+'/intents/'+failed.id+'/retry',attemptBody,202);
    check(retryReplay.json.data.operationId===retryId,'RETRY_REPLAY');
    await expectHttp('POST',prefix+'/intents/'+failed.id+'/retry',{...attemptBody,expectedRevision:attemptBody.expectedRevision+1},409,'STORAGE_PROCESSING_OPERATION_CONFLICT');
    const childStopped=db('SELECT attempt_count FROM ra_ocr_job WHERE id='+Number(childBefore.ocr_job_id))[0];
    check(childStopped.attempt_count===childBefore.attempt_count,'HTTP_DOES_NOT_EXTRACT');
    await start();let recovered;const retryDeadline=Date.now()+120000;
    while(Date.now()<retryDeadline){recovered=await expectHttp('GET',prefix+'/operations/'+retryId,undefined,200);if(['completed','failed'].includes(recovered.json.data.status))break;await new Promise(resolve=>setTimeout(resolve,1000));}
    result.retryObservation=db('SELECT i.status AS intent_status,i.revision,d.status AS dispatch_status,j.status AS child_status,j.attempt_count,j.error_code FROM ra_docproc_storage_intent i JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id JOIN ra_ocr_job j ON j.id=d.ocr_job_id WHERE i.id='+Number(failed.id));
    check(recovered?.json.data.status==='completed','REAL_RETRY_RECOVERY');
    const childAfter=db('SELECT d.docproc_job_id,d.ocr_job_id,j.attempt_count,j.selected_config_json FROM ra_docproc_storage_dispatch d JOIN ra_ocr_job j ON j.id=d.ocr_job_id WHERE d.intent_id='+Number(failed.id));
    check(childAfter.length===1&&childAfter[0].ocr_job_id===childBefore.ocr_job_id&&childAfter[0].docproc_job_id===childBefore.docproc_job_id,'RETRY_SAME_JOBS');
    check(Number(childAfter[0].attempt_count)>Number(childBefore.attempt_count)&&childAfter[0].selected_config_json===childBefore.selected_config_json,'RETRY_PRESERVES_SNAPSHOT');
    const retrySnapshot=JSON.parse(db('SELECT policy_snapshot FROM ra_docproc_storage_intent WHERE id='+Number(failed.id))[0].policy_snapshot);
    const retryPhysical=path.join(storage,retrySnapshot.RelativeDirectory,retrySnapshot.Files[0].LogicalFileId),retryOriginal=fs.readFileSync(retryPhysical);
    try{
      fs.writeFileSync(retryPhysical,Buffer.concat([retryOriginal,Buffer.from('\nsubsequent synthetic replacement')]));
      const finalReplay=await expectHttp('POST',prefix+'/intents/'+failed.id+'/retry',attemptBody,202);
      check(finalReplay.json.data.operationId===retryId,'RETRY_REPLAY_AFTER_VERSION_CHANGE');
    }finally{fs.writeFileSync(retryPhysical,retryOriginal);}
    record('E2E-06','F-02','real provider timeout followed by durable retry and recovery with same jobs','202 original operation replay; actual engine recovers original child',['real timeout fault','no state fabrication','no selected-config rewrite','no HTTP extraction','same job IDs','real successful recovery']);
    check(pauseProved,'PAUSE_DISPATCH_PROOF_PENDING');
    result.flows.push({flowId:'F-01',status:'passed'},{flowId:'F-02',status:'passed'});
    check(proofByCase.size===11,'ELEVEN_ENDPOINT_PROOFS_REQUIRED');

    result.outcome='passed';
  } catch(error) {
    result.outcome='failed';result.failure=error.message.startsWith('SCRUM453_')?error.message:'SCRUM453_LIVE_FAILED_'+String(error.code??error.name).replace(/[^A-Za-z0-9_]/g,'');
    throw error;
  } finally {
    if(child?.exitCode===null&&child.signalCode===null) { child.kill(); await Promise.race([once(child,'exit'),new Promise(resolve=>setTimeout(resolve,5000))]); }
    if(created) {
      activeStage='cleanup_owned_database';
      if (scrum509) {
        try { result.databaseAfter = snapshotDatabase(); }
        catch { result.databaseSnapshotFailure = true; result.outcome = 'failed'; process.exitCode = 1; }
      }
      check(/^scrum453_e2e_[a-f0-9]{32}$/.test(database),'OWNED_DATABASE_REQUIRED');
      check(/^scrum453_e2e_[a-f0-9]{32}_other$/.test(secondDatabase),'OWNED_SECOND_DATABASE_REQUIRED');
      query('DROP DATABASE IF EXISTS '+identifier(secondDatabase));query('DROP DATABASE '+identifier(database));result.ownedDatabaseRemoved=true;
    }
    result.finishedAt=new Date().toISOString();result.runnerSha256=runnerSourceHash;
    fs.writeFileSync(path.join(owned,'evidence.json'),JSON.stringify(result,null,2));
    const resolvedStorage=path.resolve(storage), tempRoot=path.resolve(os.tmpdir());
    check(path.dirname(resolvedStorage)===tempRoot && /^s453-[a-f0-9]{8}$/.test(path.basename(resolvedStorage)),'OWNED_STORAGE_REQUIRED');
    fs.rmSync(resolvedStorage,{recursive:true,force:true});result.ownedStorageRemoved=true;
    fs.writeFileSync(path.join(owned,'evidence.json'),JSON.stringify(result,null,2));
    console.log('SCRUM453_LIVE_EVIDENCE '+path.relative(root,path.join(owned,'evidence.json')));
  }
}
function sha(bytes){return crypto.createHash('sha256').update(bytes).digest('hex');}
function canonical(...parts){return sha(Buffer.concat(parts.flatMap(value=>{const bytes=Buffer.from(value);const size=Buffer.alloc(4);size.writeUInt32BE(bytes.length);return[size,bytes];})));}
function field(value,key){return value?.[key]??value?.[key[0].toLowerCase()+key.slice(1)];}
function requireResponse(response,stage){
  if(response.status>=400||response.json.success!==true){
    const codes=(response.json.errors??[]).map(e=>e.Code??e.code).filter(v=>/^[A-Z0-9_]+$/.test(v??''));
    throw new Error('SCRUM453_'+stage+'_FAILED_'+(codes.join('_')||response.status));
  }
}
function jwt(key,claims={}){
  const encode=value=>Buffer.from(JSON.stringify(value)).toString('base64url');
  const now=Math.floor(Date.now()/1000);
  const content=encode({alg:'HS256',typ:'JWT'})+'.'+encode({iss:'scrum453-isolated',aud:'scrum453-isolated',sub:'7',usuarioid:'7',uid:'7',login:'scrum453-e2e',defaulalias:'DA',IdUsuarioDa:'42',perm:administrativePermissions,...claims,iat:now,nbf:now-5,exp:now+1800});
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
main().catch(error => { console.error(error.message.startsWith('SCRUM453_') ? error.message : 'SCRUM453_LIVE_FAILED'); process.exitCode = 1; });
