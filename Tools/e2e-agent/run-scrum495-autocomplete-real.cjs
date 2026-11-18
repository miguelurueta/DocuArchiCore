'use strict';
// API completa y login real con MySQL local. Sin seeds ni reparación de configuración.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto'),net=require('node:net');
const {once}=require('node:events');
const root=path.resolve(__dirname,'../..'),agent=__dirname,api=path.resolve(root,'../DocuArchi.Api');
const shared=require('./run-scrum485-real.cjs'),delivery=require('../jira-open/local-delivery.cjs');
const {loadConfig}=require('./src/config'),{createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const own=path.join(root,'.tmp','scrum495-real-'+Date.now());fs.mkdirSync(own,{recursive:true});
const evidence=path.join(root,'Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias');
const report={issueKey:'SCRUM-495',scope:'real_api_database',startedAtUtc:new Date().toISOString(),status:'running',phase:'preflight',realLogin:false,syntheticJwt:false,explicitSqlWritesExecuted:0,documentWritesExecuted:0,cases:[],pending:[]};
const ci=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const hash=o=>crypto.createHash('sha256').update(Buffer.isBuffer(o)?o:JSON.stringify(o)).digest('hex');
const save=()=>{fs.writeFileSync(path.join(own,'resultado.json'),JSON.stringify(report,null,2));fs.writeFileSync(path.join(evidence,'e2e-real-actual.json'),JSON.stringify(report,null,2));};
const check=(label,ok)=>{if(!ok)throw Error('CHECK_'+label);};
const delay=ms=>new Promise(r=>setTimeout(r,ms));let child,baseUrl,connection,checkpoint;

function readOnly(queries){
 check('READ_ONLY',queries.every(q=>/^SELECT\s/i.test(q)&&!q.includes(';')));
 const r=cp.spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(agent,'src/scrum426ReadCatalog.ps1')],{
  input:JSON.stringify(queries),encoding:'utf8',windowsHide:true,timeout:180000,maxBuffer:64*1024*1024,env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}});
 if(r.status!==0){fs.writeFileSync(path.join(own,'sql-error-private.json'),JSON.stringify({stdout:r.stdout,stderr:r.stderr}));throw Error('READ_ONLY_QUERY_FAILED');}
 return JSON.parse(r.stdout.replace(/^\uFEFF/,'' )).map(x=>x.rows);
}
function planCost(id){
 const file=path.join(root,'.tmp/scrum495-query-plans',id+'.json');check('QUERY_PLAN_CAPTURE',fs.existsSync(file));
 const source=JSON.parse(fs.readFileSync(file,'utf8'));
 const quote=v=>typeof v==='number'?(Number.isSafeInteger(v)?String(v):(()=>{throw Error('INVALID_PLAN_NUMBER');})()):"'"+String(v).replace(/\\/g,'\\\\').replace(/'/g,"''")+"'";
 const sql=source.sql.replace(/@([A-Za-z][A-Za-z0-9_]*)/g,(_,k)=>{check('PLAN_PARAMETER',Object.hasOwn(source.parametros,k));return quote(source.parametros[k]);});
 check('PLAN_READ_ONLY',/^SELECT\s/i.test(sql)&&!sql.includes(';'));
 const start=performance.now();
 const r=cp.spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(agent,'src/mysqlQuery.ps1'),'-OutputFormat','JsonHex'],{
  input:'EXPLAIN '+sql,encoding:'utf8',windowsHide:true,timeout:180000,maxBuffer:8*1024*1024,env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}});
 if(r.status!==0){fs.writeFileSync(path.join(own,'explain-error-private.json'),JSON.stringify({stdout:r.stdout,stderr:r.stderr}));throw Error('EXPLAIN_FAILED');}
 const rows=r.stdout.trim().split(/\r?\n/).filter(Boolean).map(x=>JSON.parse(Buffer.from(x,'hex').toString('utf8')));
 return {idPlantilla:id,textLength:2,limit:2,sqlCaptureSha256:hash(fs.readFileSync(file)),explainRows:rows,helperDurationMs:Math.round(performance.now()-start),note:'Tiempo del helper incluye arranque PowerShell; las duraciones HTTP repetidas se registran aparte. No demuestra rendimiento de un volumen de producción mayor.'};
}

async function main(){
 check('EXPLICIT_LOCAL_LIVE',process.argv.includes('--live')&&process.argv.includes('--current-test-db'));
 checkpoint=delivery.apiCheck(root,'SCRUM-495',path.join(api,'DocuArchi.Api.csproj'));check('CHECKPOINT',checkpoint.state==='verified');report.runtimeUnit=checkpoint.repos;
 let connections={},jwt={};for(const file of ['appsettings.json','appsettings.Development.json']){
  const text=fs.readFileSync(path.join(api,file),'utf8');for(const a of ['DA','WF'])connections[a]=shared.configString(text,'MySqlConnection_'+a)||connections[a];
  const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=shared.configString(section[1],k)||jwt[k];
 }
 connection=connections.DA;check('LOCAL_DATABASE',connection&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection));
 check('LOCAL_AUTH_DATABASE',connections.WF&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections.WF));
 const dll=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');if(fs.existsSync(dll))process.env.SCRUM307_MYSQL_DATA_DLL=dll;
 report.phase='sql_before';save();
 const [templates]=readOnly(["SELECT id_Plantilla, Nombre_Plantilla_Radicado, Tipo_Plantilla, Estado_Plantilla, util_default_radicado FROM system_plantilla_radicado WHERE Estado_Plantilla=1 AND UPPER(TRIM(Tipo_Plantilla)) IN ('RADICACION ENTRANTE','RADICACION SALIENTE') ORDER BY id_Plantilla"]);
 const selected=['RADICACION ENTRANTE','RADICACION SALIENTE'].map(direction=>{const list=templates.filter(t=>String(ci(t,'Tipo_Plantilla')).trim().toUpperCase()===direction);check('UNIQUE_ACTIVE',list.length===1);return list[0];});
 const tables=[...new Set(selected.map(t=>String(ci(t,'Nombre_Plantilla_Radicado'))))];check('SAFE_TABLES',tables.every(t=>/^[A-Za-z_][A-Za-z0-9_]{0,99}$/.test(t)));
 const queries=[...tables.map(t=>'SELECT * FROM `'+t+'` ORDER BY id_Radicado'),...['ra_registro_general_radicacion','ra_entr_relacion_radicados','ra_relacion_radicados_respuestas','ra_relacion_radicado_externo_expediente','system_plantilla_consecutivo_radicado','system_plantilla_radicado'].map(t=>'SELECT * FROM '+t+' ORDER BY 1'),"SELECT TABLE_NAME,AUTO_INCREMENT FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('rad_gestion','rad_gestionsaliente','ra_registro_general_radicacion') ORDER BY TABLE_NAME"];
 const before=readOnly(queries);fs.writeFileSync(path.join(own,'sql-before-private.json'),JSON.stringify(before));report.sql={beforeSha256:hash(before),queryCount:queries.length,scope:'Documentos completos de tablas seleccionadas, índice, relaciones, configuración/consecutivos y auto-increments.'};
 const datasets=readOnly(selected.map(t=>`SELECT id_Radicado AS IdDocumento, System_Plantilla_Radicado_id_Plantilla AS IdPlantilla, Consecutivo_Rad AS Consecutivo, Asunto, Remitente_Cor AS Remitente, DATE_FORMAT(Fecha_Radicado,'%Y-%m-%d') AS FechaCivil FROM \`${ci(t,'Nombre_Plantilla_Radicado')}\` WHERE System_Plantilla_Radicado_id_Plantilla=${Number(ci(t,'id_Plantilla'))} ORDER BY Consecutivo_Rad ASC,id_Radicado ASC`));
 const general=before[tables.length];
 require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
 for(const p of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[p+'_USER']??=process.env.E2E_USER;process.env[p+'_PASSWORD']??=process.env.E2E_PASSWORD;}
 check('REAL_CREDENTIALS',process.env.E2E_USER&&process.env.E2E_PASSWORD);
 const listener=net.createServer();listener.listen(0,'127.0.0.1');await once(listener,'listening');const port=listener.address().port;await new Promise(r=>listener.close(r));baseUrl='http://127.0.0.1:'+port;
 const fd=fs.openSync(path.join(own,'api-private.jsonl'),'w'),extra={DbEngine:'mysql',ConnectionStrings__MySqlConnection_DA:connections.DA,ConnectionStrings__MySqlConnection_WF:connections.WF};for(const[k,v]of Object.entries(jwt))extra['Jwt__'+k]=v;
 child=cp.spawn('dotnet',[path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'),'--urls',baseUrl,'--environment','Production'],{
  cwd:api,windowsHide:true,stdio:['ignore',fd,fd],env:{...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',Logging__LogLevel__Default:'Critical',Logging__EventLog__LogLevel__Default:'None',Logging__Debug__LogLevel__Default:'None',Logging__LogLevel__Microsoft:'Critical',
  'Logging__LogLevel__MiApp.Services.Service.Radicacion.Radicados.Autocomplete':'Information',Logging__Console__FormatterName:'json',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',Radicacion__E2ERequestDump__Enabled:'false',RuntimePaths__Root:path.join(own,'runtime'),RuntimePaths__Logs:path.join(own,'logs'),StoragePaths__Logs:path.join(own,'logs'),...extra}});fs.closeSync(fd);
 const cfg=loadConfig(path.join(agent,'config.local.json'));cfg.baseUrl=baseUrl;cfg.probe={...cfg.probe,timeoutMs:60000,disableKeepAlive:true};const client=createHttpClient(cfg);
 let ready=false;for(let i=0;i<90;i++){check('HOST_ALIVE',child.exitCode===null);const r=await client.request({method:'POST',url:baseUrl+'/api/radicacion/radicados/autocomplete',data:{}});if(r.statusCode===401){ready=true;break;}await delay(500);}check('HOST_READY',ready);
 report.phase='real_login';save();const auth=await login(cfg,client);const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString());check('REAL_CONTEXT',String(claims.defaulalias).toUpperCase()==='DA'&&Number(claims.usuarioid)>0);report.realLogin=true;
 const privateResponses=[];
 async function call(label,body,expected,expectedRows,authenticated=true){
  const r=await client.request({method:'POST',url:baseUrl+'/api/radicacion/radicados/autocomplete',data:body,headers:{Accept:'application/json',...(authenticated?{Authorization:'Bearer '+auth.token}:{})}});
  privateResponses.push({label,request:body,response:r.data});fs.writeFileSync(path.join(own,'http-private.json'),JSON.stringify(privateResponses));
  const row={label,httpStatus:r.statusCode,durationMs:r.durationMs,requestId:r.data?.meta?.RequestId??null,items:r.data?.data?.items?.length??null,hasMore:r.data?.data?.hasMore??null};report.cases.push(row);save();check('HTTP_'+label,r.statusCode===expected);
  if(expected===200){const data=r.data.data,limit=body.limite??10;check('ROWS_'+label,hash(data.items)===hash(expectedRows.slice(0,limit)));check('HAS_MORE_'+label,data.hasMore===(expectedRows.length>limit));check('META_'+label,r.data.meta.Total===data.items.length&&r.data.meta.PageSize===limit&&r.data.meta.Page===1&&r.data.meta.Status==='ok'&&r.data.meta.RequestId);}
  else if(expected!==401)check('ERROR_CONTRACT_'+label,r.data?.success===false&&r.data.data===null&&r.data.errors?.length>0&&r.data.meta?.RequestId);
  return r;
 }
 for(let i=0;i<selected.length;i++){
  const t=selected[i],id=Number(ci(t,'id_Plantilla')),tipo=i===0?'entrante':'saliente',table=String(ci(t,'Nombre_Plantilla_Radicado')),rows=datasets[i];
  if(Number(ci(t,'util_default_radicado'))!==1){const r=await call(tipo+'_configuracion_invalida',{idPlantilla:id,texto:'00',tipo},500);check('CONFIGURATION_ERROR',r.data.errors[0].Code==='RADICADOS_AUTOCOMPLETE_CONFIGURACION_INVALIDA');report.pending.push('E2E_REAL_'+tipo.toUpperCase()+'_EXITOSA_CONFIGURACION_NO_COHERENTE');continue;}
  const valid=row=>{const s=String(ci(row,'Consecutivo'));const docs=rows.filter(x=>String(ci(x,'Consecutivo'))===s);const refs=general.filter(x=>Number(ci(x,'System_Plantilla_Radicado_id_Plantilla'))===id&&String(ci(x,'Consecutivo_Rad'))===s);return docs.length===1&&refs.length===1&&Number(ci(refs[0],'id_Radicado_plantilla'))===Number(ci(row,'IdDocumento'))&&String(ci(refs[0],'Nombre_plantilla_radicado')).toLowerCase()===table.toLowerCase()&&s.length>=2&&s.length<=60;};
  const clean=rows.filter(valid),chosen=clean.find(r=>Number(ci(r,'IdDocumento'))===(i===0?1049:380))??clean.at(-1);check('REAL_CANDIDATE',chosen);
  const sequence=String(ci(chosen,'Consecutivo'));
  const normalize=v=>v==null||!String(v).trim()?null:String(v);
  const oracle=(text)=>rows.filter(r=>String(ci(r,'Consecutivo')).includes(text)).map(r=>({idRadicado:Number(ci(r,'IdDocumento')),idPlantilla:id,radicado:String(ci(r,'Consecutivo')),label:String(ci(r,'Consecutivo')),tipo,asunto:normalize(ci(r,'Asunto')),remitente:normalize(ci(r,'Remitente')),fechaRadicacion:ci(r,'FechaCivil')??null}));
  const fragments=[sequence,sequence.slice(0,8),sequence.slice(3,9),sequence.slice(-6),'%_','!_','\\x'];
  for(let f=0;f<fragments.length;f++){
   const text=fragments[f],matching=rows.filter(r=>String(ci(r,'Consecutivo')).includes(text));const coherent=matching.slice(0,11).every(valid);
   await call(tipo+'_fragmento_'+f,{idPlantilla:id,texto:text,tipo},coherent?200:409,oracle(text));
  }
  const candidates=[...new Set(clean.flatMap(r=>{const s=String(ci(r,'Consecutivo'));return [s.slice(0,2),s.slice(0,4),s.slice(0,6),s.slice(-2),s.slice(-4)];}))];
  const pageText=candidates.find(text=>{const m=rows.filter(r=>String(ci(r,'Consecutivo')).includes(text));return m.length>=21&&m.slice(0,21).every(valid);});
  if(pageText){for(const limite of [1,20])await call(tipo+'_limite_'+limite,{idPlantilla:id,texto:pageText,tipo,limite},200,oracle(pageText));}
  else report.pending.push('PAGINACION_REAL_'+tipo.toUpperCase()+'_SIN_CANDIDATO_21');
  for(let n=0;n<3;n++)await call(tipo+'_repeticion_'+n,{idPlantilla:id,texto:sequence,tipo,limite:2},200,oracle(sequence));
  const detalle=await client.request({method:'GET',url:baseUrl+'/api/radicacion/consulta-previa/'+encodeURIComponent(sequence)+'/detalle?idPlantilla='+id+'&tipo='+tipo,headers:{Authorization:'Bearer '+auth.token}});
  privateResponses.push({label:tipo+'_detalle',response:detalle.data});fs.writeFileSync(path.join(own,'http-private.json'),JSON.stringify(privateResponses));
  check('DETAIL_COMPATIBILITY',detalle.statusCode===200&&Number(ci(detalle.data?.data,'IdRadicado'))===Number(ci(chosen,'IdDocumento'))&&Number(ci(detalle.data?.data,'IdPlantilla'))===id&&String(ci(detalle.data?.data,'Radicado'))===sequence);
  report.cases.push({label:tipo+'_detalle_compatible',httpStatus:detalle.statusCode,durationMs:detalle.durationMs});
  report.cost??=[];report.cost.push(planCost(id));
 }
 await call('sin_autenticacion',{idPlantilla:67,texto:'00',tipo:'entrante'},401,null,false);
 await call('id_invalido',{idPlantilla:0,texto:'00',tipo:'entrante'},400);
 await call('tipo_cruzado',{idPlantilla:Number(ci(selected[0],'id_Plantilla')),texto:'00',tipo:'saliente'},400);
 await call('plantilla_ausente',{idPlantilla:2147483647,texto:'00',tipo:'entrante'},404);
 report.phase='sql_after';save();const after=readOnly(queries);report.sql.afterSha256=hash(after);check('NO_WRITES',hash(before)===hash(after));
 await delay(250);const logs=fs.readFileSync(path.join(own,'api-private.jsonl'),'utf8');check('CORRELATED_LOGS',report.cases.filter(c=>c.requestId).every(c=>logs.includes(c.requestId)));
 report.correlatedLogs=true;report.runnerSha256=hash(fs.readFileSync(__filename));report.apiAssemblySha256=hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')));
 report.status=report.pending.length?'partial':'passed';report.phase='complete';if(report.pending.length)process.exitCode=2;report.finishedAtUtc=new Date().toISOString();save();
}
let cleaned=false;
async function cleanup(){if(cleaned)return;cleaned=true;if(child&&child.exitCode===null){child.kill();await Promise.race([once(child,'exit'),delay(5000)]);}report.ownedHostStopped=!child||child.exitCode!==null||child.signalCode!==null;
 if(baseUrl){const r=await createHttpClient({probe:{timeoutMs:1500,disableKeepAlive:true}}).request({method:'POST',url:baseUrl+'/api/radicacion/radicados/autocomplete',data:{}});report.ownedPortClosed=r.statusCode===0;}
 if(!report.ownedHostStopped||(baseUrl&&!report.ownedPortClosed)){report.status='failed';report.cleanupError='OWNED_HOST_NOT_CLOSED';process.exitCode=1;}
 save();console.log(JSON.stringify({status:report.status,phase:report.phase,realLogin:report.realLogin,cases:report.cases.length,pending:report.pending,sqlUnchanged:report.sql?.afterSha256===report.sql?.beforeSha256&&Boolean(report.sql?.afterSha256),ownedHostStopped:report.ownedHostStopped,evidence:path.relative(root,path.join(own,'resultado.json'))}));}
if(require.main===module){
 const interrupt=async()=>{report.status='cancelled';process.exitCode=130;await cleanup();process.exit(130);};
 process.once('SIGINT',interrupt);process.once('SIGTERM',interrupt);
 main().catch(error=>{report.status='failed';report.errorCode=/^(CHECK_[A-Z_a-z0-9]+|OPSXJ_LOCAL_DELIVERY_[A-Z_]+|READ_ONLY_QUERY_FAILED|EXPLAIN_FAILED)$/.test(error.message)?error.message:'REAL_API_RUN_FAILED';process.exitCode=1;save();}).finally(cleanup);
}
