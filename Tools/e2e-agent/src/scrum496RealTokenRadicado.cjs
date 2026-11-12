'use strict';
// Tercera prueba supervisada con registros existentes. Login real y POST de consulta; no crea fixtures.
if(process.env.RUN_SCRUM496_REAL_TOKEN!=='1')throw Error('SCRUM496_REAL_TOKEN_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../../..'),agent=path.join(root,'Tools/e2e-agent'),api=path.resolve(root,'../DocuArchi.Api');
require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
const {configString,readBatch,startApi,detenerApisPropias,owned}=require('../run-scrum485-real.cjs');
const {createHttpClient}=require('./httpClient');const {login}=require('./auth');
const folder=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/Validacion-Datos-Reales');
fs.mkdirSync(folder,{recursive:true});
const run=new Date().toISOString().replace(/[:.]/g,'-'),output=path.join(folder,'03-autocomplete-token-'+run+'.json');
const evidence={issueKey:'SCRUM-496',case:'REAL-03',startedAtUtc:new Date().toISOString(),scope:'real_existing_local_data_real_login_actual_implementation',
 status:'running',request:{method:'POST',route:'/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado'},checks:[],databaseWritesByHarness:0,seededRows:0};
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
 const server=await startApi('scrum496-real-03','Production',overrides);evidence.runtime.baseUrl=server.baseUrl;
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}});
 evidence.phase='real_login';save();
 const auth=await login({baseUrl:server.baseUrl,auth:{loginUrl:config.auth.loginUrl,method:config.auth.method,tokenPath:config.auth.tokenPath,transportRetryAttempts:1,body:authBody}},client);
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));
 check('LOGIN_RESOLVED_REAL_ALIAS',typeof claims.defaulalias==='string'&&!!connections['MySqlConnection_'+claims.defaulalias]);
 evidence.auth.loginHttpStatus=auth.statusCode;evidence.auth.databaseAlias=claims.defaulalias;
 const connection=connections['MySqlConnection_'+claims.defaulalias];assertLocal(connection);

 const reference='2600466700157';
 const absent='SIN-COINCIDENCIA-'+crypto.randomBytes(10).toString('hex');
 const literal=value=>"'"+String(value).replace(/'/g,"''")+"'";
 const cases=[{name:'exact',text:reference},{name:'suffix',text:reference.slice(-7)},{name:'prefix_limit',text:reference.slice(0,2)},{name:'empty_result',text:absent}];
 const templateSql='SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla,util_default_radicado FROM system_plantilla_radicado ORDER BY id_Plantilla';
 const sqlFor=text=>'SELECT consecutivo_rad AS token FROM RAD_GESTION WHERE consecutivo_rad LIKE '+literal('%'+text+'%')+' ORDER BY consecutivo_rad DESC LIMIT 50';
 const countFor=text=>'SELECT COUNT(*) AS Matches FROM RAD_GESTION WHERE consecutivo_rad LIKE '+literal('%'+text+'%');
 const queries=['SELECT DATABASE() AS BaseDeDatos,VERSION() AS VersionMotor',templateSql,'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado','SELECT COUNT(*) AS Documentos FROM RAD_GESTION','SELECT COUNT(*) AS Estados FROM ra_rad_estados_modulo_radicacion',...cases.flatMap(c=>[countFor(c.text),sqlFor(c.text)])];
 evidence.phase='read_real_database_expectations';save();
 const before=readBatch(connection,queries);
 const active=before[1].filter(t=>Number(t.Estado_Plantilla)===1&&String(t.Tipo_Plantilla).trim().toUpperCase()==='RADICACION ENTRANTE');
 check('REAL_DEFAULT_STILL_UNIQUE_67',active.length===1&&Number(active[0].id_Plantilla)===67&&Number(active[0].util_default_radicado)===1&&String(active[0].Nombre_Plantilla_Radicado).toUpperCase()==='RAD_GESTION');
 check('EXISTING_DATABASE_NOT_SYNTHETIC',!/^scrum496_/i.test(before[0][0].BaseDeDatos));
 evidence.database={environment:before[0][0],queries,templateId:67,table:'RAD_GESTION',before:{sequence:before[2],documents:Number(before[3][0].Documentos),states:Number(before[4][0].Estados)}};
 evidence.sourceHashes={};
 for(const [name,file] of [['DocuArchi.Api','Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs'],['MiApp.Services','Service/Radicacion/PlantillaRadicado/SolicitaAutoCompleteTokenRadicadoService.cs'],['MiApp.Repository','Repositorio/Radicador/PlantillaRadicado/SolicitaAutoCompleteTokenRadicadoRepository.cs'],['MiApp.DTOs','DTOs/General/GeneralDtos.cs']])evidence.sourceHashes[name+'/'+file]=hash(fs.readFileSync(path.resolve(root,'..',name,file)));
 for(let i=0;i<cases.length;i++){
  const c=cases[i];c.databaseMatchCount=Number(before[5+i*2][0].Matches);
  // El repositorio toma 50 filas ordenadas y después elimina duplicados.
  c.expectedTokens=[...new Set(before[6+i*2].map(r=>String(r.token)))];
 }
 check('REAL_REFERENCE_EXISTS_ONCE',cases[0].databaseMatchCount===1&&cases[0].expectedTokens[0]===reference);
 check('PARTIAL_SEARCH_HAS_REAL_RESULTS',cases[1].databaseMatchCount>0);
 check('REAL_DATA_EXERCISES_LIMIT_50',cases[2].databaseMatchCount>50);
 check('ABSENT_QUERY_CONFIRMED_IN_DATABASE',cases[3].databaseMatchCount===0);
 evidence.cases=[];
 for(const c of cases){
  evidence.phase='request_'+c.name;save();
  const requestId='scrum496-real-03-'+c.name+'-'+crypto.randomBytes(6).toString('hex');
  const body={TextoBuscado:c.text};
  const response=await client.request({method:'POST',url:server.baseUrl+evidence.request.route,headers:{Authorization:'Bearer '+auth.token,Accept:'application/json','X-Correlation-ID':requestId},data:body});
  const rows=response.data?.data;
  const actual=Array.isArray(rows)?rows.map(r=>r.texValue):[];
  const receivedRequestId=response.data?.meta?.RequestId||response.headers['x-correlation-id'];
  const safeRows=Array.isArray(rows)?rows.map(r=>({idValue:typeof r.idValue==='number'?r.idValue:null,texValue:typeof r.texValue==='string'&&/^\d+$/.test(r.texValue)?r.texValue:'[omitido]',textValueDescritipo:r.textValueDescritipo===''?'':'[omitido]'})):null;
  const entry={name:c.name,request:{method:'POST',route:evidence.request.route,body},databaseMatchCount:c.databaseMatchCount,expectedTokens:c.expectedTokens,http:{status:response.statusCode,durationMs:response.durationMs,requestId:receivedRequestId,responseSha256:hash(JSON.stringify(response.data)),bodyProjection:{success:response.data?.success,message:['OK','Sin resultados'].includes(response.data?.message)?response.data.message:'[omitido]',data:safeRows,errors:Array.isArray(response.data?.errors)?response.data.errors.map(e=>({Code:typeof e.Code==='string'&&/^[A-Z0-9_]+$/.test(e.Code)?e.Code:null})):null}},returnedCount:Array.isArray(rows)?rows.length:0};
  evidence.cases.push(entry);save();
  check(c.name+'_HTTP200_SUCCESS',response.statusCode===200&&response.data?.success===true);
  check(c.name+'_REQUEST_CORRELATED',receivedRequestId===requestId);
  check(c.name+'_MATCHES_INDEPENDENT_DATABASE_RESULT',JSON.stringify(actual)===JSON.stringify(c.expectedTokens));
  if(c.expectedTokens.length){
   check(c.name+'_EXISTING_ROWTOMSELECT_CONTRACT',Array.isArray(rows)&&rows.every(r=>r.idValue===0&&typeof r.texValue==='string'&&r.textValueDescritipo===''));
   check(c.name+'_NO_DUPLICATES_AND_MAX_50',new Set(actual).size===actual.length&&actual.length<=50);
   check(c.name+'_MESSAGE_OK',response.data.message==='OK'&&Array.isArray(response.data.errors)&&response.data.errors.length===0);
  }else{
   check(c.name+'_LEGACY_NULL_EMPTY_SEMANTICS',rows===null&&response.data.message==='Sin resultados'&&Array.isArray(response.data.errors)&&response.data.errors.length===0);
  }
 }
 evidence.phase='read_only_effects_verification';save();
 const after=readBatch(connection,queries);
 evidence.database.after={sequence:after[2],documents:Number(after[3][0].Documentos),states:Number(after[4][0].Estados)};
 check('TEMPLATE_CONFIGURATION_UNCHANGED',JSON.stringify(before[1])===JSON.stringify(after[1]));
 check('SEQUENCES_UNCHANGED',JSON.stringify(before[2])===JSON.stringify(after[2]));
 check('DOCUMENT_AND_STATE_COUNTS_UNCHANGED',JSON.stringify(before.slice(3,5))===JSON.stringify(after.slice(3,5)));
 check('SEARCH_EXPECTATIONS_STILL_UNCHANGED',JSON.stringify(before.slice(5))===JSON.stringify(after.slice(5)));
 evidence.observations=['Requests de consulta actuales, sin parámetros nuevos, JWT de login real y oráculos SQL independientes.','Los resultados corresponden a la tabla entrante67; no se altera estado de documentos ni se insertan datos.','La lista vacía conserva data:null y message:Sin resultados.','No se certifica interfaz React, despliegue IIS ni otros endpoints; los efectos ordinarios del login no equivalen a escrituras SQL del arnés.'];
 evidence.status='passed';evidence.phase='complete';
 }catch(error){evidence.status='execution_failed';evidence.failureCode=/^[A-Z0-9_.-]+$/.test(error.message)?error.message:'SCRUM496_REAL_TOKEN_EXECUTION_FAILED';evidence.failureType=error.name;process.exitCode=1;}
 finally{
  await detenerApisPropias();evidence.ownedApiStopped=true;evidence.completedAtUtc=new Date().toISOString();save();
  const md=['# REAL-03 — Autocomplete de radicados con datos existentes','','Resultado: **'+evidence.status+'**','','POST '+evidence.request.route+'. Login real, empresa2/módulo12/aliasDA, base local docuarchi; API completa Production en proceso propio.','','Referencia solicitada por el usuario: **2600466700157**.','','| Búsqueda | Texto | Coincidencias BD | Devueltos API | HTTP | Duración |','|---|---|---|---|---|---|',...(evidence.cases||[]).map(c=>'| '+[c.name,c.request.body.TextoBuscado,c.databaseMatchCount,c.returnedCount,c.http.status,c.http.durationMs+'ms'].join(' | ')+' |'),'','## Respuesta de búsqueda exacta','','```json',JSON.stringify(evidence.cases?.find(c=>c.name==='exact')?.http.bodyProjection??null,null,2),'```','','## Comprobaciones','',...evidence.checks.map(c=>'- '+(c.passed?'PASS':'FAIL')+': '+c.name),'','Fallo: '+(evidence.failureCode||'No')+'.','','Arnés sin escrituras SQL ni filas sembradas. Compara configuración, consecutivos, conteos documentales y resultados SQL antes/después. Omite datos personales y secretos. No acredita interacción de navegador ni despliegue IIS.','','[Detalle JSON]('+path.basename(output)+').'];
  fs.writeFileSync(output.replace(/\.json$/,'.md'),md.join('\n')+'\n');
  console.log(JSON.stringify({status:evidence.status,report:path.relative(root,output),checks:evidence.checks.length,cases:evidence.cases?.map(c=>({name:c.name,status:c.http.status,count:c.returnedCount})),failureCode:evidence.failureCode}));
 }
})();
