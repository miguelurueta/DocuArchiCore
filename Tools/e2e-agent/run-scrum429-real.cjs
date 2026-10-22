// Reuses config/auth/httpClient/mysqlQuery and the SCRUM-426 process-isolation pattern.
// Original business DB: SELECT / SHOW only. Faults and fixture writes: owned container only.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const net = require('node:net');
const { once } = require('node:events');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const core = path.resolve(__dirname, '../..');
const configCore = process.env.SCRUM429_CONFIG_CORE || core;
const sourceApi = path.resolve(configCore, '../DocuArchi.Api');
const binary = path.resolve(core, '../DocuArchi.Api/bin/Debug/net10.0/DocuArchi.Api.dll');
const marker = 'scrum429-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex');
const owned = path.join(core,'.tmp',marker);
const database = 'scrum429_detail';
const processes = [];
let containerStarted = false;
const delay = ms => new Promise(resolve => setTimeout(resolve,ms));
function check(ok, label) { if (!ok) throw new Error('SCRUM429_' + label); }
function run(program, args, options={}) {
  try { return cp.execFileSync(program,args,{encoding:'utf8',windowsHide:true,stdio:['pipe','pipe','pipe'],timeout:150000,...options}).trim(); }
  catch (error) {
    if (fs.existsSync(owned)) fs.writeFileSync(path.join(owned,'tool-failure.json'),JSON.stringify({program:path.basename(program),exitCode:error.status??null,timeout:error.code==='ETIMEDOUT'}));
    throw new Error('SCRUM429_TOOL_FAILED');
  }
}
function sourceQuery(connection, sql) {
  check(/^\s*(SELECT|SHOW CREATE TABLE)\s/i.test(sql) && !sql.includes(';'),'READ_ONLY_REQUIRED');
  const output = run('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'src/mysqlQuery.ps1'),'-OutputFormat','JsonHex'],
    {input:sql,env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}});
  return output ? output.split(/\r?\n/).map(line=>JSON.parse(Buffer.from(line,'hex').toString('utf8'))) : [];
}
function isolated(sql) {
  check(containerStarted && /^scrum429-\d+-[a-f0-9]+$/.test(marker),'OWNED_CONTAINER_REQUIRED');
  return run('docker',['exec','-i','-e','MYSQL_PWD',marker,'mysql','--default-character-set=utf8mb4','-uroot',database],
    {input:sql,env:{...process.env,MYSQL_PWD:process.env.SCRUM429_CONTAINER_PASSWORD}});
}
function configString(text,key) {
  const match=text.match(new RegExp('"'+key+'"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));
  return match ? JSON.parse(match[1]) : undefined;
}
async function startApi(name, environment, extra={}) {
  const server=net.createServer();server.listen(0,'127.0.0.1');await once(server,'listening');
  const port=server.address().port;await new Promise(resolve=>server.close(resolve));
  const baseUrl='http://127.0.0.1:'+port;
  const log=path.join(owned,name+'.jsonl');const fd=fs.openSync(log,'w');
  const child=cp.spawn('dotnet',[binary,'--urls',baseUrl,'--environment',environment],{
    cwd:sourceApi,windowsHide:true,stdio:['ignore',fd,fd],env:{...process.env,
      DOTNET_ENVIRONMENT:environment,ASPNETCORE_ENVIRONMENT:environment,
      Logging__LogLevel__Default:'Critical',Logging__LogLevel__Microsoft:'Critical',
      'Logging__LogLevel__MiApp.Services.Service.GestorDocumental.Expedientes.ExpedienteService':'Information',
      Logging__Console__FormatterName:'json',DocumentProcessing__OcrWorker__Enabled:'false',
      DocumentProcessing__OfficeWorker__Enabled:'false',RuntimePaths__Root:path.join(owned,name),
      RuntimePaths__Logs:path.join(owned,name,'logs'),StoragePaths__Logs:path.join(owned,name,'logs'),...extra}
  });
  fs.closeSync(fd);processes.push(child);
  const client=createHttpClient({probe:{timeoutMs:2000}});
  for(let attempt=0;attempt<100;attempt++) {
    check(child.exitCode===null,'API_EXITED');
    const response=await client.request({method:'GET',url:baseUrl+'/api/gestion-expedientes/648'});
    if(response.statusCode===401)return {baseUrl,log};
    await delay(500);
  }
  throw new Error('SCRUM429_API_NOT_READY');
}
async function main() {
  check(process.argv.includes('--live'),'EXPLICIT_LIVE_REQUIRED');
  require('dotenv').config({path:path.join(configCore,'Tools/e2e-agent/.env'),quiet:true});
  check((process.env.E2E_USER||'').toUpperCase()==='LUZ.AGUILERA','AUTHORIZED_ACCOUNT_REQUIRED');
  fs.mkdirSync(owned,{recursive:true});
  const source=await startApi('login','Development');
  for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']) {
    process.env[prefix+'_USER']=process.env.E2E_USER;process.env[prefix+'_PASSWORD']=process.env.E2E_PASSWORD;
  }
  const cfg=configForAuthProfile(loadConfig(path.join(configCore,'Tools/e2e-agent/config.scrum402.local.json')),'instrumentosManager');
  cfg.baseUrl=source.baseUrl;
  const auth=await login(cfg,createHttpClient(cfg));
  const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
  check(claims.defaulalias==='DA' && Number(claims.uid||claims.usuarioid)===141 && Number(claims.emp)===2,'REAL_IDENTITY_MISMATCH');
  let sourceConnection;const jwt={};
  for(const name of ['appsettings.json','appsettings.Development.json']) {
    const text=fs.readFileSync(path.join(sourceApi,name),'utf8');
    sourceConnection=configString(text,'MySqlConnection_DA')||sourceConnection;
    const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=configString(section[1],key)||jwt[key];
  }
  check(sourceConnection&&jwt.Key&&jwt.Issuer&&jwt.Audience,'PRIVATE_CONFIGURATION_REQUIRED');
  const sourceBefore=sourceQuery(sourceConnection,'SELECT (SELECT COUNT(*) FROM expediente_archivo) AS expedienteRows,(SELECT COUNT(*) FROM ra_log_expediente) AS auditRows,(SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1) AS sequenceValue')[0];
  process.env.SCRUM429_CONTAINER_PASSWORD=crypto.randomBytes(24).toString('hex');
  run('docker',['run','-d','--name',marker,'--label','scrum429.owner='+marker,'-e','MYSQL_ROOT_PASSWORD','-e','MYSQL_DATABASE='+database,'-p','127.0.0.1::3306','mysql:5.7'],
    {env:{...process.env,MYSQL_ROOT_PASSWORD:process.env.SCRUM429_CONTAINER_PASSWORD}});
  containerStarted=true;
  const port=JSON.parse(run('docker',['inspect',marker]))[0].NetworkSettings.Ports['3306/tcp'][0].HostPort;
  let ready=false;
  for(let i=0;i<100;i++){try{isolated('SELECT 1;');ready=true;break;}catch{await delay(500);}}
  check(ready,'MYSQL_NOT_READY');
  const fixtureDir=path.join(core,'tests/TramiteDiasVencimiento.Tests/Database/ExpedienteDetail');
  isolated(fs.readFileSync(path.join(fixtureDir,'schema.sql'),'utf8')+'\n'+fs.readFileSync(path.join(fixtureDir,'seed.sql'),'utf8'));
  const connection=`server=127.0.0.1;port=${port};database=${database};uid=root;pwd=${process.env.SCRUM429_CONTAINER_PASSWORD};SslMode=Preferred;`;
  const overrides={ConnectionStrings__MySqlConnection_DA:connection,DbEngine:'mysql'};
  for(const [key,value] of Object.entries(jwt))overrides['Jwt__'+key]=value;
  const target=await startApi('detail','Production',overrides);
  const xml=path.join(owned,'existing-index.xml');fs.writeFileSync(xml,'<indice>fixture de solo lectura</indice>');
  const contextFile=path.join(owned,'context.local.json');
  fs.writeFileSync(contextFile,JSON.stringify({marker,container:marker,database,baseUrl:target.baseUrl,logFile:target.log,xml,sourceBefore}),{mode:0o600});
  console.log('SCRUM429: login real validado; API Production completa y MySQL desechable preparados.');
  const child=cp.spawn(process.execPath,['--test',path.join(__dirname,'test/scrum429ExpedienteDetail.live.e2e.test.js')],{
    cwd:core,windowsHide:true,stdio:'inherit',env:{...process.env,SCRUM429_LIVE:'1',SCRUM429_CONTEXT:contextFile,
      E2E_BEARER_TOKEN:auth.token,SCRUM307_MYSQL_CONNECTION_STRING:connection}
  });
  const [code]=await once(child,'exit');
  const sourceAfter=sourceQuery(sourceConnection,'SELECT (SELECT COUNT(*) FROM expediente_archivo) AS expedienteRows,(SELECT COUNT(*) FROM ra_log_expediente) AS auditRows,(SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo LIMIT 1) AS sequenceValue')[0];
  check(JSON.stringify(sourceBefore)===JSON.stringify(sourceAfter),'SOURCE_BUSINESS_COUNTS_CHANGED');
  fs.writeFileSync(path.join(owned,'source-readonly.json'),JSON.stringify({sourceBefore,sourceAfter,businessCountsUnchanged:true}));
  check(code===0,'E2E_FAILED');
  console.log('SCRUM429: E2E aprobado y conteos del origen conservados. Informe local: '+owned);
}
main().catch(error=>{console.error(error.message.startsWith('SCRUM429_')?error.message:'SCRUM429_REAL_E2E_FAILED');process.exitCode=1;})
  .finally(async()=>{
    for(const child of processes.reverse())if(child.exitCode===null){child.kill();await Promise.race([once(child,'exit'),delay(5000)]);}
    if(containerStarted)try{run('docker',['rm','-f',marker]);}catch{process.exitCode=1;console.error('SCRUM429_CONTAINER_CLEANUP_FAILED');}
  });
