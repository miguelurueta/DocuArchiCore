'use strict';
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto'),net=require('node:net');
const {once}=require('node:events');
const root=path.resolve(__dirname,'..'),api=path.resolve(root,'../DocuArchi.Api'),agent=path.join(root,'Tools/e2e-agent');
const shared=require(path.join(agent,'run-scrum485-real.cjs'));
const {loadConfig}=require(path.join(agent,'src/config')),{createHttpClient}=require(path.join(agent,'src/httpClient')),{login}=require(path.join(agent,'src/auth'));
const delivery=require(path.join(root,'Tools/jira-open/local-delivery.cjs'));
const own=path.join(root,'.tmp/scrum493-baseline-'+Date.now());fs.mkdirSync(own,{recursive:true});
const ev=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-493-anexar-expediente-relacionar-radicados/Evidencias');
const afterIdentityReads=process.argv.includes('--after-identity-reads');
const report={issueKey:'SCRUM-493',stage:afterIdentityReads?'partial_identity_reads_real_http':'existing_production_api_baseline',startedAtUtc:new Date().toISOString(),acceptanceOfNewImplementation:false,newIdentityReadsUsed:afterIdentityReads,confirmedWritesStillPending:true,documentWritesExecuted:0,checks:[],http:[],phase:'preflight'};
const hash=v=>crypto.createHash('sha256').update(Buffer.isBuffer(v)?v:JSON.stringify(v)).digest('hex');
const ci=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const check=(name,passed)=>{report.checks.push({name,passed:Boolean(passed)});if(!passed)throw Error('BASELINE_CHECK_FAILED_'+name);};
const save=()=>fs.writeFileSync(path.join(own,'resultado.json'),JSON.stringify(report,null,2));
const ident=v=>{check('table_identifier_safe',/^[A-Za-z_][A-Za-z0-9_]{0,99}$/.test(v));return '`'+v+'`';};
const literal=v=>'CONVERT(0x'+Buffer.from(String(v),'utf8').toString('hex')+' USING utf8)';
const delay=ms=>new Promise(r=>setTimeout(r,ms));
let child,server;
async function start(extra){
 const listener=net.createServer();listener.listen(0,'127.0.0.1');await once(listener,'listening');
 const port=listener.address().port;await new Promise(r=>listener.close(r));
 const baseUrl='http://127.0.0.1:'+port,log=path.join(own,'api-production-private.jsonl'),fd=fs.openSync(log,'w');
 child=cp.spawn('dotnet',[path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'),'--urls',baseUrl,'--environment','Production'],{cwd:api,windowsHide:true,stdio:['ignore',fd,fd],env:{...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',Logging__LogLevel__Default:'Critical',Logging__LogLevel__Microsoft:'Critical','Logging__LogLevel__MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones.ConsultaPreviaRadicadoActionService':'Information',Logging__Console__FormatterName:'json',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',Radicacion__E2ERequestDump__Enabled:'false',RuntimePaths__Root:path.join(own,'runtime'),RuntimePaths__Logs:path.join(own,'logs'),StoragePaths__Logs:path.join(own,'logs'),...extra}});
 fs.closeSync(fd);server={baseUrl,port};report.host={completeApi:true,environment:'Production',baseUrl,ownedPid:child.pid,assemblySha256:hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')))};save();
 const client=createHttpClient({probe:{timeoutMs:1500}});
 for(let n=0;n<90;n++){
  check('owned_api_alive',child.exitCode===null);
  const response=await client.request({method:'POST',url:baseUrl+'/api/gestion-expedientes',data:{}});
  if(response.statusCode===401){report.host={completeApi:true,environment:'Production',baseUrl,ownedPid:child.pid,assemblySha256:hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')))};return;}
  await delay(500);
 }
 throw Error('OWNED_PRODUCTION_API_NOT_READY');
}
function schema(v,depth=0){if(v===null)return'null';if(depth>6)return typeof v;if(Array.isArray(v))return{type:'array',length:v.length,sample:v.length?schema(v[0],depth+1):null};if(typeof v==='object')return Object.fromEntries(Object.entries(v).map(([k,x])=>[k,schema(x,depth+1)]));return typeof v;}
async function main(){
 const compatible=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');if(fs.existsSync(compatible))process.env.SCRUM307_MYSQL_DATA_DLL=compatible;
 const connections={},jwt={};
 for(const name of ['appsettings.json','appsettings.Development.json']){
  const text=fs.readFileSync(path.join(api,name),'utf8');for(const alias of ['DA','WF'])connections[alias]=shared.configString(text,'MySqlConnection_'+alias)||connections[alias];
  const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=shared.configString(section[1],key)||jwt[key];
 }
 check('local_database',Boolean(connections.DA&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections.DA)));
 const selection=JSON.parse(fs.readFileSync(path.join(root,'.tmp/scrum493-datos-privado.json'),'utf8')).templates;
 const incoming=selection.find(t=>t.active&&/ENTRANTE/.test(t.type)&&t.samples.length>1),outgoing=selection.find(t=>t.active&&/SALIENTE/.test(t.type)&&t.samples.length);
 check('both_active_directions_available',incoming&&outgoing);
 for(const template of [incoming,outgoing]){
  check('safe_template_id',Number.isSafeInteger(template.id)&&template.id>0);
  const [indexed]=shared.readBatch(connections.DA,[`SELECT r.id_Radicado,r.System_Plantilla_Radicado_id_Plantilla,r.Consecutivo_Rad,r.id_Expediente,r.Expediente FROM ${ident(template.table)} r INNER JOIN ra_registro_general_radicacion g ON g.System_Plantilla_Radicado_id_Plantilla=r.System_Plantilla_Radicado_id_Plantilla AND g.id_Radicado_plantilla=r.id_Radicado AND g.Consecutivo_Rad=r.Consecutivo_Rad WHERE r.System_Plantilla_Radicado_id_Plantilla=${template.id} ORDER BY (r.id_Expediente>0 AND r.Expediente IS NOT NULL AND r.Expediente<>'') DESC,r.id_Radicado DESC LIMIT 6`]);
  template.samples=indexed;
 }
 const origin=incoming.samples.find(s=>Number(ci(s,'id_Expediente'))>0&&String(ci(s,'Expediente')||'').trim()),dest=incoming.samples.find(s=>s!==origin),out=outgoing.samples[0];
 check('existing_origin_with_file',Boolean(origin));check('distinct_destination',Boolean(dest));
 const source=String(ci(origin,'Consecutivo_Rad')),destination=String(ci(dest,'Consecutivo_Rad')),outSequence=String(ci(out,'Consecutivo_Rad'));
 const snapshots=[];
 for(const [t,rows]of [[incoming,[origin,dest]],[outgoing,[out]]]){
  const ids=rows.map(r=>Number(ci(r,'id_Radicado')));check('safe_document_ids',ids.every(n=>Number.isSafeInteger(n)&&n>0));
  snapshots.push('SELECT * FROM '+ident(t.table)+' WHERE id_Radicado IN ('+ids.join(',')+') ORDER BY id_Radicado');
 }
 snapshots.push('SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad IN ('+[source,destination,outSequence].map(literal).join(',')+') ORDER BY id_registro_general_radicado');
 for(const table of ['ra_relacion_radicado_externo_expediente','ra_entr_relacion_radicados','ra_relacion_radicados_respuestas'])snapshots.push('SELECT * FROM '+ident(table)+' ORDER BY 1');
 snapshots.push('SELECT * FROM system_plantilla_consecutivo_radicado ORDER BY 1','SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla FROM system_plantilla_radicado ORDER BY id_Plantilla');
 const before=shared.readBatch(connections.DA,snapshots);check('selected_documents_have_persisted_index',before[2].length===3);
 report.sql={queryCount:snapshots.length,beforeSha256:hash(before),scope:'Selected documents/index, complete three link sets, sequence configuration and template identities',identitySample:[{templateId:incoming.id,documentId:Number(ci(origin,'id_Radicado')),direction:'incoming'},{templateId:incoming.id,documentId:Number(ci(dest,'id_Radicado')),direction:'incoming'},{templateId:outgoing.id,documentId:Number(ci(out,'id_Radicado')),direction:'outgoing'}]};
 report.phase='official_development_checkpoint';save();const checkpoint=delivery.apiCheck(root,'SCRUM-493',path.join(api,'DocuArchi.Api.csproj'));check('development_checkpoint_verified',checkpoint.state==='verified');report.checkpoint={state:checkpoint.state,stage:checkpoint.stage??'development'};
 require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[prefix+'_USER']??=process.env.E2E_USER;process.env[prefix+'_PASSWORD']??=process.env.E2E_PASSWORD;}
 check('real_login_configured',Boolean(process.env.E2E_USER&&process.env.E2E_PASSWORD));
 const extra={DbEngine:'mysql',ConnectionStrings__MySqlConnection_DA:connections.DA,ConnectionStrings__MySqlConnection_WF:connections.WF};for(const [key,value]of Object.entries(jwt))extra['Jwt__'+key]=value;
 report.phase='starting_production_host';save();await start(extra);
 const cfg=loadConfig(path.join(agent,'config.local.json'));cfg.baseUrl=server.baseUrl;cfg.probe={...cfg.probe,timeoutMs:60000,disableKeepAlive:true};
 report.phase='real_login';save();const client=createHttpClient(cfg),auth=await login(cfg,client);
 const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString('utf8'));check('real_alias_and_actor',String(claims.defaulalias).toUpperCase()==='DA'&&Number(claims.usuarioid)>0);
 report.auth={realLogin:true,loginStatus:auth.statusCode,actorResolved:true,aliasMatchesDatabase:true,noSyntheticJwt:true};
 const missing='SCRUM493-NO-EXISTE-'+crypto.randomBytes(8).toString('hex');
 const baseline={RadicadoOrigen:source,RadicadoDestino:destination,Modo:'agrega',Confirmar:false};
 async function request(name,operation,body,expected,withToken=true){
  if(body&&body.Confirmar!==false)throw Error('ONLY_READONLY_PREVIEW_ALLOWED');
  const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/consulta-previa/'+operation,data:body,headers:{Accept:'application/json',...(withToken?{Authorization:'Bearer '+auth.token}:{})}});
  const payload=response.data,data=ci(payload,'data'),meta=ci(payload,'meta');
  const row={case:name,method:'POST',route:'/api/radicacion/consulta-previa/'+operation,status:response.statusCode,expectedBaselineStatus:expected,matchedBaseline:response.statusCode===expected,durationMs:response.durationMs,success:ci(payload,'success')??null,errorCodes:(ci(payload,'errors')||[]).map(e=>ci(e,'Code')),requestId:ci(meta,'RequestId')??null,contractSchema:schema(payload),messageSha256:hash(ci(payload,'message')??null),responseSha256:hash(payload),dataFlags:{Aplicado:ci(data,'Aplicado')??null,RequiereConfirmacion:ci(data,'RequiereConfirmacion')??null,DuplicadoEvitado:ci(data,'DuplicadoEvitado')??null,TotalRelaciones:ci(data,'TotalRelaciones')??null}};
  report.http.push(row);save();check('http_received_'+name,response.statusCode>0);
  if(response.statusCode===200)check('preview_never_applied_'+name,row.dataFlags.Aplicado===false&&(operation!=='anexar-expediente'||row.dataFlags.RequiereConfirmacion===true));
  return row;
 }
 report.phase='readonly_action_requests';save();
 for(const operation of ['anexar-expediente','relacionar']){
  const requestBase={...baseline,...(operation==='relacionar'?{TipoRelacion:'relacionado'}:{})};
  await request(operation+'_preview_entrante',operation,requestBase,200);
  await request(operation+'_sin_token',operation,requestBase,401,false);
  await request(operation+'_request_invalido',operation,{Confirmar:false},400);
  await request(operation+'_modo_invalido',operation,{...requestBase,Modo:'reemplazar'},400);
  await request(operation+'_temporal_sin_destino',operation,{...requestBase,RadicadoDestino:null,IdRadicacionTemporal:493},400);
  await request(operation+'_origen_ausente',operation,{...requestBase,RadicadoOrigen:missing},404);
  await request(operation+'_destino_ausente',operation,{...requestBase,RadicadoDestino:missing},400);
  await request(operation+'_preview_destino_saliente'+(afterIdentityReads?'_identidad_resuelta':'_defecto_actual'),operation,{...requestBase,RadicadoDestino:outSequence},afterIdentityReads?200:400);
 }
 for(const type of ['antecedente','respuesta','otro'])await request('relacionar_preview_'+type,'relacionar',{...baseline,TipoRelacion:type},200);
 for(const operation of ['anexar-expediente','relacionar'])await request(operation+'_preview_remplaza',operation,{...baseline,Modo:'remplaza',...(operation==='relacionar'?{TipoRelacion:'relacionado'}:{})},200);
 const after=shared.readBatch(connections.DA,snapshots);report.sql.afterSha256=hash(after);check('independent_sql_unchanged',hash(before)===hash(after));
 report.observations=[{finding:afterIdentityReads?'DESTINO_SALIENTE_RECONOCIDO_EN_PREVIEW':'DESTINO_SALIENTE_NO_RECONOCIDO_POR_ACCIONES_ACTUALES',cases:report.http.filter(x=>x.case.includes('destino_saliente')).map(x=>({case:x.case,status:x.status,errorCodes:x.errorCodes})),expectedAfterImplementation:200,confirmedWritesCovered:false},{finding:'SIN_USUARIO_REAL_SIN_PERMISO_NO_SE_FABRICA_403',state:'pending_controlled_or_authorized_real_actor'}];
 check('all_baseline_expectations_recorded',report.http.every(x=>x.matchedBaseline));
 report.status='baseline_captured';report.phase='complete';report.finishedAtUtc=new Date().toISOString();report.runnerSha256=hash(fs.readFileSync(__filename));save();
}
async function cleanup(){
 if(child&&child.exitCode===null){child.kill();await Promise.race([once(child,'exit'),delay(5000)]);}
 report.ownedHostStopped=!child||child.exitCode!==null||child.signalCode!==null;
 report.hostExit=child?{exitCode:child.exitCode,signalCode:child.signalCode}:null;
 if(server){const client=createHttpClient({probe:{timeoutMs:1500}});const response=await client.request({method:'POST',url:server.baseUrl+'/api/gestion-expedientes',data:{}});report.ownedPortClosed=response.statusCode===0;}
 save();if(report.status==='baseline_captured'&&report.ownedHostStopped&&report.ownedPortClosed)fs.writeFileSync(path.join(ev,afterIdentityReads?'preview-lecturas-resueltas.json':'baseline-http.json'),JSON.stringify(report,null,2));
 console.log(JSON.stringify({status:report.status,phase:report.phase,httpCases:report.http.map(x=>({case:x.case,status:x.status,matchedBaseline:x.matchedBaseline})),sqlUnchanged:report.sql?.afterSha256?report.sql.beforeSha256===report.sql.afterSha256:null,ownedHostStopped:report.ownedHostStopped,ownedPortClosed:report.ownedPortClosed,evidence:path.relative(root,path.join(own,'resultado.json'))}));
}
main().catch(error=>{report.status='failed';report.reason=/^[A-Z0-9_a-z]+$/.test(error.message)?error.message:'BASELINE_RUNTIME_FAILED';save();process.exitCode=1;}).finally(cleanup);
