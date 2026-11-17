'use strict';
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto'),net=require('node:net');
const {once}=require('node:events');
const root=path.resolve(__dirname,'../..'),agent=path.join(root,'Tools/e2e-agent'),primaryApi=path.resolve(root,'../DocuArchi.Api');
const shared=require(path.join(agent,'run-scrum485-real.cjs'));
const {loadConfig}=require(path.join(agent,'src/config')),{createHttpClient}=require(path.join(agent,'src/httpClient')),{login}=require(path.join(agent,'src/auth'));
const delivery=require(path.join(root,'Tools/jira-open/local-delivery.cjs'));
const baseline=process.argv.includes('--baseline');
const additionalExisting=process.argv.includes('--additional-existing');
const ownedFixture=process.argv.includes('--owned-fixture');
const arg=process.argv.indexOf('--api-root'),api=arg<0?primaryApi:path.resolve(process.argv[arg+1]);
const own=path.join(root,'.tmp/scrum494-'+(ownedFixture?'fixture':baseline?'baseline':'aceptacion')+'-'+Date.now());fs.mkdirSync(own,{recursive:true});
const report={issueKey:'SCRUM-494',stage:baseline?'baseline_http':'acceptance_http',startedAtUtc:new Date().toISOString(),realLogin:false,syntheticJwt:false,documentWritesExecuted:0,cases:[],checks:[],phase:'preflight'};
const ci=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const hash=o=>crypto.createHash('sha256').update(Buffer.isBuffer(o)?o:JSON.stringify(o)).digest('hex');
const check=(name,passed)=>{report.checks.push({name,passed:Boolean(passed)});if(!passed)throw Error('CHECK_'+name);};
const save=()=>fs.writeFileSync(path.join(own,'resultado.json'),JSON.stringify(report,null,2));
const delay=ms=>new Promise(r=>setTimeout(r,ms));
let child,baseUrl;
async function main(){
 check('explicit_local_live_opt_in',process.argv.includes('--live')&&process.argv.includes('--current-test-db'));
 check('compatible_run_options',!additionalExisting||(!baseline&&!process.argv.includes('--metadata-only')));
 check('owned_fixture_options',!ownedFixture||(!additionalExisting&&!baseline&&!process.argv.includes('--metadata-only')&&!process.argv.includes('--with-form-metadata')));
 report.scenario=ownedFixture?'approved_owned_inactive_and_zero_ids':additionalExisting?'existing_outgoing_other_table':'existing_incoming';
 let connections={},jwt={};for(const name of ['appsettings.json','appsettings.Development.json']){const text=fs.readFileSync(path.join(primaryApi,name),'utf8');for(const a of ['DA','WF'])connections[a]=shared.configString(text,'MySqlConnection_'+a)||connections[a];const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const k of ['Key','Issuer','Audience'])jwt[k]=shared.configString(section[1],k)||jwt[k];}
 check('local_database',connections.DA&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connections.DA));
 const checkpoint=delivery.apiCheck(root,'SCRUM-494',path.join(api,'DocuArchi.Api.csproj'));check('development_checkpoint',checkpoint.state==='verified');report.runtimeUnit=checkpoint.repos;report.checkpointStage=checkpoint.stage;
 report.runtimeAssemblies=Object.fromEntries(['DocuArchi.Api','MiApp.Models','MiApp.Repository','MiApp.Services','MiApp.DTOs','DocuArchiCore.Abstractions'].map(n=>[n,hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0',n+'.dll')))]));
 const ddl=path.join(process.env.USERPROFILE,'.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');if(fs.existsSync(ddl))process.env.SCRUM307_MYSQL_DATA_DLL=ddl;
 const queries=additionalExisting?[
  'SELECT r.* FROM rad_gestionsaliente r WHERE r.id_Radicado IN (379,380,381) ORDER BY r.id_Radicado',
  'SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad IN (SELECT Consecutivo_Rad FROM rad_gestionsaliente WHERE id_Radicado IN (379,380,381)) ORDER BY id_Radicado_plantilla',
  'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla FROM system_plantilla_radicado WHERE id_Plantilla=69'
 ]:["SELECT r.* FROM rad_gestion r WHERE r.id_Radicado IN (1049,1055,1051,1024,957) ORDER BY r.id_Radicado","SELECT * FROM ra_registro_general_radicacion WHERE System_Plantilla_Radicado_id_Plantilla=67 AND id_Radicado_plantilla IN (1049,1055,1051,1024,957) ORDER BY id_Radicado_plantilla"];
 const before=shared.readBatch(connections.DA,queries),expectedCount=additionalExisting?3:5;check('selected_real_documents',before[0].length===expectedCount&&before[1].length===expectedCount);report.sql={beforeSha256:hash(before),queryCount:queries.length};
 if(additionalExisting){
  const template=before[2][0];
  check('configured_outgoing_table',before[2].length===1&&String(ci(template,'Nombre_Plantilla_Radicado')).toUpperCase()==='RAD_GESTIONSALIENTE'&&String(ci(template,'Tipo_Plantilla')).trim().toUpperCase()==='RADICACION SALIENTE'&&Number(ci(template,'Estado_Plantilla'))===1);
  for(const r of before[0]){
   const matches=before[1].filter(g=>String(ci(g,'Consecutivo_Rad'))===String(ci(r,'Consecutivo_Rad')));
   check('globally_unique_index_'+ci(r,'id_Radicado'),matches.length===1&&Number(ci(r,'System_Plantilla_Radicado_id_Plantilla'))===69&&Number(ci(matches[0],'System_Plantilla_Radicado_id_Plantilla'))===69&&Number(ci(matches[0],'id_Radicado_plantilla'))===Number(ci(r,'id_Radicado'))&&String(ci(matches[0],'Nombre_plantilla_radicado')).toUpperCase()==='RAD_GESTIONSALIENTE');
  }
 }
 const [externalCatalog,internalCatalog]=shared.readBatch(connections.DA,[
  'SELECT id_Dest_Ext,Nombre_Remitente FROM destinatario_externo WHERE id_Dest_Ext IN (7,269,190,136,32,144)',
  'SELECT id_Remit_Dest_Int,Nombre_Remitente,Estado_Usuario FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (7,269,190,136,32,144)'
 ]);
 const norm=v=>String(v??'').trim().toUpperCase();
 const expectations=new Map(before[0].map(r=>{
  const sender=Number(ci(r,'Remit_Dest_Interno_id_Remit_Dest_Int')),recipient=Number(ci(r,'Destinatario_Externo_id_Dest_Ext'));
  const e=externalCatalog.find(c=>Number(ci(c,'id_Dest_Ext'))===sender),i=internalCatalog.find(c=>Number(ci(c,'id_Remit_Dest_Int'))===recipient);
  return [String(ci(r,'Consecutivo_Rad')),{sender,recipient,senderText:ci(r,'Remitente_Cor'),recipientText:ci(r,'Destinatario_Cor'),subject:ci(r,'Asunto_Cor'),senderAvailable:!additionalExisting&&Boolean(e)&&norm(ci(e,'Nombre_Remitente'))===norm(ci(r,'Remitente_Cor')),recipientAvailable:!additionalExisting&&Boolean(i)&&Number(ci(i,'Estado_Usuario'))===1&&norm(ci(i,'Nombre_Remitente'))===norm(ci(r,'Destinatario_Cor'))}];
 }));
 require(path.join(agent,'node_modules/dotenv')).config({path:path.join(agent,'.env'),quiet:true});for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[prefix+'_USER']??=process.env.E2E_USER;process.env[prefix+'_PASSWORD']??=process.env.E2E_PASSWORD;}
 check('real_credentials_available',process.env.E2E_USER&&process.env.E2E_PASSWORD);
 const listener=net.createServer();listener.listen(0,'127.0.0.1');await once(listener,'listening');const port=listener.address().port;await new Promise(r=>listener.close(r));baseUrl='http://127.0.0.1:'+port;
 const fd=fs.openSync(path.join(own,'api-production-private.jsonl'),'w'),extra={DbEngine:'mysql',ConnectionStrings__MySqlConnection_DA:connections.DA,ConnectionStrings__MySqlConnection_WF:connections.WF};for(const[k,v]of Object.entries(jwt))extra['Jwt__'+k]=v;
 child=cp.spawn('dotnet',[path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'),'--urls',baseUrl,'--environment','Production'],{cwd:api,windowsHide:true,stdio:['ignore',fd,fd],env:{...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',Logging__LogLevel__Default:'Critical',Logging__EventLog__LogLevel__Default:'None',Logging__Debug__LogLevel__Default:'None',Logging__LogLevel__Microsoft:'Critical','Logging__LogLevel__MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones.ConsultaPreviaRadicadoActionService':'Information',Logging__Console__FormatterName:'json',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',Radicacion__E2ERequestDump__Enabled:'false',RuntimePaths__Root:path.join(own,'runtime'),RuntimePaths__Logs:path.join(own,'logs'),StoragePaths__Logs:path.join(own,'logs'),...extra}});fs.closeSync(fd);
 const cfg=loadConfig(path.join(agent,'config.local.json'));cfg.baseUrl=baseUrl;cfg.probe={...cfg.probe,timeoutMs:60000,disableKeepAlive:true};const client=createHttpClient(cfg);
 let ready=false;for(let i=0;i<90;i++){check('host_alive_'+i,child.exitCode===null);const r=await client.request({method:'POST',url:baseUrl+'/api/gestion-expedientes',data:{}});if(r.statusCode===401){ready=true;break;}await delay(500);}check('production_host_ready',ready);
 report.phase='real_login';save();const auth=await login(cfg,client);const claims=JSON.parse(Buffer.from(auth.token.split('.')[1],'base64url').toString());check('real_claims',String(claims.defaulalias).toUpperCase()==='DA'&&Number(claims.usuarioid)>0);report.realLogin=true;report.loginStatus=auth.statusCode;
 if(ownedFixture){
  await require('./src/scrum494OwnedFixture.cjs').run({root,own,connection:connections.DA,client,baseUrl,auth,claims,report,check,save});
  report.status='real_owned_fixture_http_passed';report.phase='complete';report.finishedAtUtc=new Date().toISOString();report.runnerSha256=hash(fs.readFileSync(__filename));report.apiAssemblySha256=report.runtimeAssemblies['DocuArchi.Api'];save();return;
 }
 if(process.argv.includes('--metadata-only')||process.argv.includes('--with-form-metadata')){
  const metadata=await client.request({method:'GET',url:baseUrl+'/api/PlantillaRadicado/listaPlantilla',headers:{Accept:'application/json',Authorization:'Bearer '+auth.token}});
  check('capture_form_metadata_http',metadata.statusCode===200&&ci(metadata.data,'success')===true&&Array.isArray(ci(metadata.data,'data')));
  fs.writeFileSync(path.join(own,'campos-formulario-privados.json'),JSON.stringify(metadata.data,null,2));
  report.formMetadata={route:'/api/PlantillaRadicado/listaPlantilla',status:metadata.statusCode,sha256:hash(metadata.data),fieldNames:ci(metadata.data,'data').map(f=>ci(f,'name_campo'))};
  if(process.argv.includes('--metadata-only')){
   const after=shared.readBatch(connections.DA,queries);report.sql.afterSha256=hash(after);check('metadata_document_rows_unchanged',hash(before)===hash(after));
   report.apiAssemblySha256=hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')));report.status='real_form_metadata_read';report.phase='complete';report.finishedAtUtc=new Date().toISOString();save();return;
  }
 }
 report.phase='copy_previews';save();const privateResponses=[];
 async function request(name,body,expectedStatus=200,token=true){
  const r=await client.request({method:'POST',url:baseUrl+'/api/radicacion/consulta-previa/copiar-datos',data:body,headers:{Accept:'application/json',...(token?{Authorization:'Bearer '+auth.token}:{})}});
  const data=ci(r.data,'data'),fields=ci(data,'Campos')||[],refs=fields.filter(f=>ci(f,'Referencia')).map(f=>{const v=ci(f,'Referencia');return{canonical:ci(f,'NombreCanonico'),role:ci(v,'Rol'),type:ci(v,'Tipo'),id:ci(v,'Id'),targetKey:ci(v,'NombreCampoIdDestino')};});
  const expected=expectations.get(body.RadicadoOrigen),row={name,status:r.statusCode,expectedStatus,success:ci(r.data,'success')??null,durationMs:r.durationMs,errorCodes:(ci(r.data,'errors')||[]).map(e=>ci(e,'Code')),references:refs,fieldCount:fields.length,specialFields:fields.filter(f=>['remitente','destinatario'].includes(ci(f,'NombreCanonico'))).map(f=>({canonical:ci(f,'NombreCanonico'),strategy:ci(f,'Estrategia'),hasReference:Boolean(ci(f,'Referencia'))})),matchesStorage:expected?(expected.senderAvailable?refs.some(f=>f.role==='remitente'&&f.id===expected.sender):!refs.some(f=>f.role==='remitente'))&&(expected.recipientAvailable?refs.some(f=>f.role==='destinatario'&&f.id===expected.recipient):!refs.some(f=>f.role==='destinatario')):null};
  report.cases.push(row);privateResponses.push({name,request:body,response:r.data});save();check('http_'+name,r.statusCode===expectedStatus);if(!baseline&&expectedStatus===200){
   check('correct_references_'+name,row.matchesStorage);
   for(const [role,available] of [['remitente',expected.senderAvailable],['destinatario',expected.recipientAvailable]]){
    const field=fields.find(f=>ci(f,'NombreCanonico')===role);check('strategy_'+name+'_'+role,field&&ci(field,'Estrategia')===(available?'copiar':'sugerir'));
    if(additionalExisting)check('source_text_'+name+'_'+role,norm(ci(field,'Valor'))===norm(role==='remitente'?expected.senderText:expected.recipientText));
   }
   if(additionalExisting){const subject=fields.find(f=>ci(f,'NombreCanonico')==='asunto'),stored=before[0].find(r=>String(ci(r,'Consecutivo_Rad'))===body.RadicadoOrigen),source=ci(stored,ci(subject,'NombreCampoOrigen'));check('ordinary_subject_'+name,subject&&source!==undefined&&norm(ci(subject,'Valor'))===norm(source));}
  }return row;
 }
 const base={RadicadoOrigen:'2600466700157',IdPlantillaOrigen:additionalExisting?69:67,IdPlantillaDestino:additionalExisting?69:67,TipoDestino:additionalExisting?'saliente':'entrante',Modo:'agrega',CamposDestinoActuales:{}};
 if(baseline)await request('radicado_confirmado_antes',base);else{
  for(const s of expectations.keys())for(const mode of ['agrega','remplaza'])await request('documento_'+before[0].findIndex(r=>String(ci(r,'Consecutivo_Rad'))===s)+'_'+mode,{...base,RadicadoOrigen:s,Modo:mode});
  if(!additionalExisting){await request('sin_autenticacion',base,401,false);await request('request_invalido',{...base,IdPlantillaOrigen:0},400);await request('tipo_invalido',{...base,TipoDestino:'interno'},400);await request('origen_ausente',{...base,RadicadoOrigen:'SCRUM494-NO-EXISTE'},404);}
 }
 fs.writeFileSync(path.join(own,'respuestas-privadas.json'),JSON.stringify(privateResponses,null,2));
 const after=shared.readBatch(connections.DA,queries);report.sql.afterSha256=hash(after);check('document_rows_and_index_unchanged',hash(before)===hash(after));
 report.status=baseline?'baseline_captured':'real_http_passed';report.phase='complete';report.finishedAtUtc=new Date().toISOString();report.runnerSha256=hash(fs.readFileSync(__filename));report.apiAssemblySha256=hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')));save();
}
async function cleanup(){if(child&&child.exitCode===null){child.kill();await Promise.race([once(child,'exit'),delay(5000)]);}report.ownedHostStopped=!child||child.exitCode!==null||child.signalCode!==null;if(baseUrl){const r=await createHttpClient({probe:{timeoutMs:1500,disableKeepAlive:true}}).request({method:'POST',url:baseUrl+'/api/gestion-expedientes',data:{}});report.ownedPortClosed=r.statusCode===0;}save();console.log(JSON.stringify({status:report.status,phase:report.phase,cases:report.cases,sqlUnchanged:report.sql?.afterSha256?report.sql.afterSha256===report.sql.beforeSha256:null,ownedHostStopped:report.ownedHostStopped,evidence:path.relative(root,path.join(own,'resultado.json'))}));}
main().catch(e=>{report.status='failed';report.reason=/^[A-Za-z0-9_]+$/.test(e.message)?e.message:'REAL_HTTP_FAILED';save();process.exitCode=1;}).finally(cleanup);
