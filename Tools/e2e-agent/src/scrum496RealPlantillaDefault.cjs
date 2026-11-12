'use strict';
// Primera prueba supervisada con configuración y filas existentes. Solo login y GET de negocio.
if(process.env.RUN_SCRUM496_REAL_DEFAULT!=='1')throw Error('SCRUM496_REAL_DEFAULT_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'01-plantilla-default-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-01',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'GET',route:'/api/PlantillaRadicado/plantilla-default'},checks:[],databaseWritesByHarness:0,seededRows:0};
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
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
 const server=await startApi('scrum496-real-01','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}});
 evidence.phase='real_login';save();
 const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:config.auth.loginUrl,method:config.auth.method,tokenPath:config.auth.tokenPath,transportRetryAttempts:1,body:authBody}},client);
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 check('LOGIN_RESOLVED_REAL_ALIAS',typeof claims.defaulalias==='string'&&!!connections['MySqlConnection_'+claims.defaulalias]);
 evidence.auth.loginHttpStatus=auth.statusCode;evidence.auth.databaseAlias=claims.defaulalias;
 const connection=connections['MySqlConnection_'+claims.defaulalias];assertLocal(connection);
 const sql='SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado,EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA FROM system_plantilla_radicado ORDER BY id_Plantilla';
 const read=()=>readBatch(connection,['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',sql,'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado']);
 evidence.phase='read_existing_database';save();const before=read();
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 const active=before[1].filter(x=>Number(x.Estado_Plantilla)===1&&String(x.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 const marked=active.filter(x=>Number(x.util_default_radicado)===1);
 evidence.database={environment:before[0][0],query:sql,rows:before[1],activeIncomingIds:active.map(x=>Number(x.id_Plantilla)),markedActiveIncomingIds:marked.map(x=>Number(x.id_Plantilla)),beforeSequence:before[2]};
 evidence.expected={businessCandidate:marked.length===1?{IdPlantillaRadicado:Number(marked[0].id_Plantilla),NombrePlantilla:marked[0].Nombre_Plantilla_Radicado,TipoPlantilla:marked[0].Tipo_Plantilla}:null,
  implementedRule:active.length>1?'reject_multiple_active_incoming':'unique_active_incoming_must_be_marked',activeIncomingCount:active.length};
 const requestId='scrum496-real-01-'+crypto.randomBytes(8).toString('hex');
 evidence.phase='request_plantilla_default';save();
 const response=await client.request({method:'GET',url:server.baseUrl+evidence.request.route,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':requestId}});
 evidence.http={status:response.statusCode,durationMs:response.durationMs,requestId:response.data?.meta?.RequestId||response.headers['x-correlation-id'],body:safeBody(response.data)};
 const after=read();evidence.database.afterSequence=after[2];
 check('TEMPLATE_CONFIGURATION_UNCHANGED',hash(JSON.stringify(before[1]))===hash(JSON.stringify(after[1])));
 evidence.database.sequenceUnchanged=hash(JSON.stringify(before[2]))===hash(JSON.stringify(after[2]));
 const code=response.data?.meta?.Metadata?.TechnicalCode;
 evidence.implementationRuleObserved=active.length>1?response.statusCode===400&&response.data?.success===false&&code==='PLANTILLA_ACTIVAS_MULTIPLES':response.statusCode===200&&response.data?.success===true;
 evidence.businessExpectationMet=response.statusCode===200&&response.data?.success===true&&marked.length===1&&Number(response.data.data?.IdPlantillaRadicado)===Number(marked[0].id_Plantilla);
 evidence.status=evidence.businessExpectationMet?'passed':'failed_real_configuration';evidence.phase='complete';
 if(!evidence.businessExpectationMet)evidence.finding='La configuración real no cumple la regla implementada de una sola plantilla activa por dirección. Se requiere decidir compatibilidad funcional antes de publicar; no se alteran las plantillas.';
 }catch(error){evidence.status='execution_failed';evidence.failureCode=/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_DEFAULT_EXECUTION_FAILED';evidence.failureType=error.name;process.exitCode=1;}
 finally{await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-01 — Plantilla predeterminada con datos existentes','',`Resultado: **${evidence.status}**`,
   '',`Empresa: ${evidence.auth?.companyId}; módulo: ${evidence.auth?.moduleId}; alias: ${evidence.auth?.databaseAlias||'no resuelto'}.`,
   `Base: ${evidence.database?.environment?.BaseDeDatos||'no consultada'}. API: implementación SCRUM-496 en proceso local propio.`,
   '', '## Plantillas entrantes activas','', '| ID | Tabla | Empresa | Activa | Predeterminada |','|---|---|---|---|---|',
   ...(evidence.database?.rows||[]).filter(x=>Number(x.Estado_Plantilla)===1&&String(x.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE').map(x=>`| ${x.id_Plantilla} | ${x.Nombre_Plantilla_Radicado} | ${x.EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA} | ${x.Estado_Plantilla} | ${x.util_default_radicado} |`),
   '',`## GET ${evidence.request.route}`,'',`HTTP: **${evidence.http?.status??'no ejecutado'}**`,'','```json',JSON.stringify(evidence.http?.body??{failureCode:evidence.failureCode},null,2),'```','',
   evidence.finding||'Contrastar status/body con la expectativa registrada en el JSON.',
   '',`Filas sembradas: ${evidence.seededRows}. Escrituras SQL del arnés: ${evidence.databaseWritesByHarness}. Configuración intacta: ${evidence.checks.some(x=>x.name==='TEMPLATE_CONFIGURATION_UNCHANGED'&&x.passed)}.`,
   '',`Detalle completo: [JSON](${path.basename(output)}).`];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),httpStatus:evidence.http?.status,activeIncomingIds:evidence.database?.activeIncomingIds,markedIncomingIds:evidence.database?.markedActiveIncomingIds,technicalCode:evidence.http?.body?.meta?.Metadata?.TechnicalCode}));
 }
})();
