'use strict';
// Complete Production API + real login + existing local MySQL. Only the approved ownership manifest may be mutated.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto'),net=require('node:net');
const {once}=require('node:events');
const root=path.resolve(__dirname,'../..'),api=path.resolve(root,'../DocuArchi.Api');
const shared=require('./run-scrum485-real.cjs');
const {loadConfig}=require('./src/config'),{createHttpClient}=require('./src/httpClient'),{login}=require('./src/auth');
const delivery=require('../jira-open/local-delivery.cjs');
const ev=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-493-anexar-expediente-relacionar-radicados/Evidencias');
const manifestPath=path.join(ev,'plan-fixtures-delimitados.json');
const plan=JSON.parse(fs.readFileSync(manifestPath,'utf8'));
if(!process.argv.includes('--allow-owned-writes')||plan.authorization!=='approved_bounded_fixture_scope')throw Error('BOUNDED_WRITE_AUTHORIZATION_REQUIRED');
const own=path.join(root,'.tmp/scrum493-live-'+Date.now());fs.mkdirSync(own,{recursive:true});
const repositoryIntegration=process.argv.includes('--repository-integration');
const report={issueKey:'SCRUM-493',stage:repositoryIntegration?'controlled_repository_real_mysql_owned_fixtures':'real_complete_production_api_owned_mysql_fixtures',startedAtUtc:new Date().toISOString(),phase:'preflight',checks:[],http:[],sqlOracles:[],scope:{documents:6,indexRows:6,files:2,maxSimultaneousLinks:12},seeded:false,cleanup:null};
const save=()=>fs.writeFileSync(path.join(own,'resultado.json'),JSON.stringify(report,null,2));
const hash=v=>crypto.createHash('sha256').update(Buffer.isBuffer(v)?v:JSON.stringify(v)).digest('hex');
const check=(name,value)=>{report.checks.push({name,passed:Boolean(value)});if(!value)throw Error('SCRUM493_CHECK_FAILED_'+name);};
const ci=(o,n)=>o?.[Object.keys(o||{}).find(k=>k.toLowerCase()===n.toLowerCase())];
const readJson=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
const delay=ms=>new Promise(r=>setTimeout(r,ms));
let child,server,connection,before,client,token,seedAttempted=false,cleanupStarted=false;
function fixture(operation){
 const args=['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'src/scrum493OwnedFixtures.ps1'),'-Operation',operation,'-ManifestPath',manifestPath,'-PrivateDirectory',own];
 if(operation==='seed')args.push('-IdentityPath',path.join(own,'identity-private.json'));
 try{
  const text=cp.execFileSync('powershell.exe',args,{encoding:'utf8',windowsHide:true,maxBuffer:64*1024*1024,timeout:180000,env:{...process.env,SCRUM493_MYSQL_CONNECTION_STRING:connection},stdio:['ignore','pipe','pipe']});
  return JSON.parse(text.replace(/^\uFEFF/,''));
 }catch(error){
  const stderr=String(error.stderr||'');const safe=stderr.match(/"reason"\s*:\s*"([A-Z_]+)"/)?.[1]||'FIXTURE_HELPER_FAILED';
  fs.writeFileSync(path.join(own,'fixture-failure-safe.json'),JSON.stringify({operation,reason:safe,type:stderr.match(/"type"\s*:\s*"([A-Za-z]+)"/)?.[1]??null,providerNumber:stderr.match(/"providerNumber"\s*:\s*(\d+)/)?.[1]??null,exitCode:error.status,timeout:error.code==='ETIMEDOUT'},null,2));
  throw Error('SCRUM493_'+safe);
 }
}
async function startApi(extra){
 const probe=net.createServer();probe.listen(0,'127.0.0.1');await once(probe,'listening');const port=probe.address().port;await new Promise(r=>probe.close(r));
 server={baseUrl:'http://127.0.0.1:'+port,port};const log=path.join(own,'production-private.jsonl'),fd=fs.openSync(log,'w');
 child=cp.spawn('dotnet',[path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll'),'--urls',server.baseUrl,'--environment','Production'],{cwd:api,windowsHide:true,stdio:['ignore',fd,fd],env:{...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',Logging__LogLevel__Default:'Critical',Logging__LogLevel__Microsoft:'Critical','Logging__LogLevel__MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones.ConsultaPreviaRadicadoActionService':'Information','Logging__LogLevel__DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoController':'Information',Logging__Console__FormatterName:'json',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',Radicacion__E2ERequestDump__Enabled:'false',RuntimePaths__Root:path.join(own,'runtime'),RuntimePaths__Logs:path.join(own,'logs'),StoragePaths__Logs:path.join(own,'logs'),...extra}});
 fs.closeSync(fd);report.host={environment:'Production',completeApi:true,ownedPid:child.pid,baseUrl:server.baseUrl,logPrivatePath:path.relative(root,log),assemblySha256:hash(fs.readFileSync(path.join(api,'bin/Debug/net10.0/DocuArchi.Api.dll')))};save();
 const http=createHttpClient({probe:{timeoutMs:1500}});
 for(let n=0;n<90;n++){
  check('owned_host_alive',child.exitCode===null&&child.signalCode===null);
  const response=await http.request({method:'POST',url:server.baseUrl+'/api/gestion-expedientes',data:{}});
  if(response.statusCode===401)return;
  await delay(500);
 }
 throw Error('SCRUM493_PRODUCTION_HOST_NOT_READY');
}
function inspect(name){
 const value=fixture('inspect');report.sqlOracles.push({case:name,sha256:hash(value),documentRows:value.documents.length,expedienteLinks:value.expedienteLinks.length,relations:value.relations.length});save();return value;
}
function assertDocument(state,document,file){
 const row=state.documents.find(r=>Number(ci(r,'id_Radicado'))===document.id&&Number(ci(r,'System_Plantilla_Radicado_id_Plantilla'))===document.templateId);
 check('document_identity_'+document.direction+'_'+document.id,Boolean(row)&&ci(row,'Consecutivo_Rad')===document.sequence);
 check('document_file_'+document.direction+'_'+document.id,Number(ci(row,'id_Expediente')||0)===(file?.id??0)&&(ci(row,'Expediente')??null)===(file?.code??null));
}
function relationRows(state,table,childDocument){return state.relations.filter(v=>v.table===table&&Number(ci(v.row,'ID_PLANTILLA_RADICACION_HIJO'))===childDocument.templateId&&Number(ci(v.row,'ID_RADICADO_PLANTILLA_HIJO'))===childDocument.id&&ci(v.row,'ID_RADICADO_GENERAL_HIJO')===childDocument.sequence);}
function assertRelation(rows,parent,childDocument){
 check('exact_one_relation',rows.length===1);const r=rows[0].row;
 check('complete_relation_parent',Number(ci(r,'ID_PLANTILLA_RADICACION_PADRE'))===parent.templateId&&Number(ci(r,'ID_RADICADO_PLANTILLA_PADRE'))===parent.id&&ci(r,'ID_RADICADO_GENERAL_PADRE')===parent.sequence);
 check('complete_relation_child',Number(ci(r,'ID_PLANTILLA_RADICACION_HIJO'))===childDocument.templateId&&Number(ci(r,'ID_RADICADO_PLANTILLA_HIJO'))===childDocument.id&&ci(r,'ID_RADICADO_GENERAL_HIJO')===childDocument.sequence);
}
async function request(name,route,origin,destination,extra={},withToken=true){
 check('approved_route',route==='anexar-expediente'||route==='relacionar');
 check('owned_endpoints',plan.documents.some(d=>d===origin)&&plan.documents.some(d=>d===destination));
 const payload={RadicadoOrigen:origin.sequence,RadicadoDestino:destination.sequence,Modo:'agrega',Confirmar:true,...(route==='relacionar'?{TipoRelacion:'relacionado'}:{}),...extra};
 const response=await client.request({method:'POST',url:server.baseUrl+'/api/radicacion/consulta-previa/'+route,data:payload,headers:{Accept:'application/json',...(withToken?{Authorization:'Bearer '+token}:{})}});
 const body=response.data,data=ci(body,'data'),meta=ci(body,'meta');
 const technical=ci(meta,'Metadata'),technicalCode=ci(technical,'TechnicalCode'),technicalStage=ci(technical,'Stage');
 const safe={case:name,route:'/api/radicacion/consulta-previa/'+route,status:response.statusCode,success:ci(body,'success')??null,confirmar:payload.Confirmar,requestId:ci(meta,'RequestId')??null,elapsedMs:response.durationMs,technicalCode:/^(?:DOCUMENTAL_[A-Z_]+|DB_-?\d{1,12}|VALIDACION_[A-Z0-9_]+)$/.test(technicalCode||'')?technicalCode:null,technicalStage:/^(validation|lookup|persistence|commit|cleanup|cancellation)$/.test(technicalStage||'')?technicalStage:null,errorCodes:(ci(body,'errors')||[]).map(e=>/^[A-Z0-9_]{1,120}$/.test(ci(e,'Code')||'')?ci(e,'Code'):null),dataFlags:{Aplicado:ci(data,'Aplicado')??null,DuplicadoEvitado:ci(data,'DuplicadoEvitado')??null,RequiereConfirmacion:ci(data,'RequiereConfirmacion')??null,Total:ci(data,'TotalRelaciones')??ci(data,'TotalExpedientesRelacionados')??null},responseSha256:hash(body)};
 report.http.push(safe);save();console.log(JSON.stringify({event:'real_http_case',...safe}));
 check('http_received_'+name,response.statusCode>0);return {response,summary:safe};
}
function ok(result,name,applied=true){check(name,result.summary.status===200&&result.summary.success===true&&result.summary.dataFlags.Aplicado===applied);if(applied)check(name+'_count',result.summary.dataFlags.Total===(name==='second_parent'?2:1));}
async function main(){
 const authorization=readJson(path.join(ev,'autorizacion-fixtures.json'));check('explicit_scope_approved',authorization.status==='approved'&&authorization.authorizedScope.documents===6&&authorization.authorizedScope.maxSimultaneousLinks===12);
 const connections={},jwt={};for(const file of ['appsettings.json','appsettings.Development.json']){
  const text=fs.readFileSync(path.join(api,file),'utf8');for(const a of ['DA','WF'])connections[a]=shared.configString(text,'MySqlConnection_'+a)||connections[a];
  const section=text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);if(section)for(const key of ['Key','Issuer','Audience'])jwt[key]=shared.configString(section[1],key)||jwt[key];
 }
 connection=connections.DA;check('existing_local_database',Boolean(connection&&/(?:^|;)\s*(?:server|host|data source)\s*=\s*(?:localhost|127\.0\.0\.1)(?:\s*;|\s*$)/i.test(connection)));
 const checkpoint=delivery.apiCheck(root,'SCRUM-493',path.join(api,'DocuArchi.Api.csproj'));check('official_development_verified',checkpoint.state==='verified');
 report.checkpoint=checkpoint;
 const extra={DbEngine:'mysql',ConnectionStrings__MySqlConnection_DA:connections.DA,ConnectionStrings__MySqlConnection_WF:connections.WF};for(const [k,v]of Object.entries(jwt))extra['Jwt__'+k]=v;
 report.phase='real_production_login';save();await startApi(extra);
 require('./node_modules/dotenv').config({path:path.join(__dirname,'.env'),quiet:true});
 for(const prefix of ['E2E_INSTRUMENTOS_MANAGER','E2E_INSTRUMENTOS_ORGANIGRAMA']){process.env[prefix+'_USER']??=process.env.E2E_USER;process.env[prefix+'_PASSWORD']??=process.env.E2E_PASSWORD;}
 const config=loadConfig(path.join(__dirname,'config.local.json'));config.baseUrl=server.baseUrl;config.probe={...config.probe,timeoutMs:60000,disableKeepAlive:true};client=createHttpClient(config);
 const auth=await login(config,client);token=auth.token;const claims=JSON.parse(Buffer.from(token.split('.')[1],'base64url').toString('utf8'));
 check('real_actor_company_alias',Number(claims.usuarioid)>0&&Number(claims.emp)>0&&String(claims.defaulalias).toUpperCase()==='DA');
 report.auth={realLogin:true,status:auth.statusCode,noSyntheticJwt:true,actorResolved:true,companyResolved:true};
 fs.writeFileSync(path.join(own,'identity-private.json'),JSON.stringify({realLogin:true,usuarioid:Number(claims.usuarioid),emp:Number(claims.emp),alias:'DA'}));
 report.phase='snapshot_before_seed';save();before=fixture('snapshot');report.outsideScopeBeforeSha256=hash(before);
 report.phase='seed_owned_records';save();seedAttempted=true;report.seed=fixture('seed');report.seeded=report.seed.state==='seeded';check('14_owned_records_seeded',report.seeded&&report.seed.insertedCommands===14);
 if(repositoryIntegration){
  report.phase='controlled_repository_mysql';save();const resultDir=path.join(own,'mysql-results');fs.mkdirSync(resultDir,{recursive:true});
  const result=cp.spawnSync('dotnet',['test',path.join(root,'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'),'--no-build','--no-restore','--configuration','Debug','--filter','FullyQualifiedName~ConsultaPreviaAccionesMySqlPropiasTests','--logger','trx','--results-directory',resultDir],{cwd:root,windowsHide:true,timeout:240000,maxBuffer:32*1024*1024,env:{...process.env,SCRUM493_MYSQL_OWNED_INTEGRATION:'1',SCRUM493_MYSQL_CONNECTION_STRING:connection,SCRUM493_MANIFEST_PATH:manifestPath,SCRUM493_PRIVATE_DIRECTORY:own}});
  fs.writeFileSync(path.join(own,'mysql-controlled-private.log'),String(result.stdout||'')+'\n'+String(result.stderr||''));
  const files=fs.readdirSync(resultDir).filter(x=>x.endsWith('.trx'));check('mysql_trx_created',files.length===1);
  const raw=fs.readFileSync(path.join(resultDir,files[0]),'utf8'),counterText=raw.match(/<Counters\s+([^>]+)/)?.[1]||'';
  const counters=Object.fromEntries([...counterText.matchAll(/([A-Za-z]+)="(\d+)"/g)].map(m=>[m[1],Number(m[2])]));
  report.repositoryIntegration={classification:'controlled_repository_mysql_not_business_http_e2e',exitCode:result.status,counters,rawTrxPrivatePath:path.relative(root,path.join(resultDir,files[0])),rawTrxSha256:hash(Buffer.from(raw)),testAssemblySha256:hash(fs.readFileSync(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0/TramiteDiasVencimiento.Tests.dll')))};
  check('mysql_13_cases_no_skip',result.status===0&&counters.total===13&&counters.passed===13&&counters.failed===0&&counters.notExecuted===0);
  inspect('mysql_controlled_final_owned_state');report.status='controlled_mysql_cases_passed_cleanup_pending';report.phase='cases_complete';save();return;
 }
 const incoming=plan.documents.filter(d=>d.direction==='IN'),outgoing=plan.documents.filter(d=>d.direction==='OUT'),[fileA,fileB]=plan.files;
 report.phase='real_anexo_cases';save();let state=inspect('seeded');const initial=hash(state);
 let r=await request('anexo_preview_entrante_a_saliente','anexar-expediente',incoming[0],outgoing[1],{Confirmar:false});ok(r,'anexo_preview',false);check('preview_requires_confirmation',r.summary.dataFlags.RequiereConfirmacion===true);check('preview_sql_unchanged',hash(inspect('anexo_preview_after'))===initial);
 r=await request('anexo_confirmado_entrante_a_saliente','anexar-expediente',incoming[0],outgoing[1]);ok(r,'anexo_confirmed');state=inspect('anexo_after');assertDocument(state,outgoing[1],fileA);assertDocument(state,incoming[0],fileA);check('one_file_link',state.expedienteLinks.length===1);
 const firstLinkId=state.expedienteLinks[0].Id;
 r=await request('anexo_repetido_idempotente','anexar-expediente',incoming[0],outgoing[1]);ok(r,'anexo_repeated');state=inspect('anexo_repeated_after');check('same_single_link',state.expedienteLinks.length===1&&state.expedienteLinks[0].Id===firstLinkId);
 r=await request('anexo_confirmado_saliente_a_entrante_remplaza','anexar-expediente',outgoing[0],incoming[1],{Modo:'remplaza'});ok(r,'reverse_anexo');state=inspect('reverse_anexo_after');assertDocument(state,incoming[1],fileB);assertDocument(state,outgoing[0],fileB);
 const unchanged=hash(state);r=await request('anexo_origen_sin_expediente','anexar-expediente',incoming[2],outgoing[2]);check('missing_file_409',r.summary.status===409);check('no_file_rejection_no_changes',hash(inspect('missing_file_after'))===unchanged);
 r=await request('anexo_sin_token','anexar-expediente',incoming[0],outgoing[2],{},false);check('real_api_401',r.summary.status===401);check('401_no_changes',hash(inspect('unauthorized_after'))===unchanged);
 report.phase='real_relation_cases';save();
 r=await request('relacion_preview','relacionar',incoming[0],outgoing[1],{Confirmar:false});ok(r,'relation_preview',false);check('relation_preview_unchanged',hash(inspect('relation_preview_after'))===unchanged);
 r=await request('relacion_agrega','relacionar',incoming[0],outgoing[1]);ok(r,'relation_add');state=inspect('relation_add_after');assertRelation(relationRows(state,'ra_entr_relacion_radicados',outgoing[1]),incoming[0],outgoing[1]);
 r=await request('relacion_agrega_duplicada','relacionar',incoming[0],outgoing[1]);ok(r,'relation_duplicate',false);check('duplicate_prevented',r.summary.dataFlags.DuplicadoEvitado===true);
 const concurrent=await Promise.all([request('relacion_concurrente_1','relacionar',incoming[0],outgoing[2]),request('relacion_concurrente_2','relacionar',incoming[0],outgoing[2])]);
 check('concurrent_200',concurrent.every(x=>x.summary.status===200));check('one_concurrent_apply',concurrent.filter(x=>x.summary.dataFlags.Aplicado===true).length===1&&concurrent.filter(x=>x.summary.dataFlags.DuplicadoEvitado===true).length===1);
 check('concurrent_counts',concurrent.every(x=>x.summary.dataFlags.Total===1));
 state=inspect('concurrent_after');const unrelated=relationRows(state,'ra_entr_relacion_radicados',outgoing[2]);assertRelation(unrelated,incoming[0],outgoing[2]);const unrelatedHash=hash(unrelated);
 r=await request('relacion_segundo_padre','relacionar',outgoing[0],outgoing[1]);ok(r,'second_parent');state=inspect('second_parent_after');check('two_parents',relationRows(state,'ra_entr_relacion_radicados',outgoing[1]).length===2);
 r=await request('relacion_remplaza_multiples','relacionar',incoming[2],outgoing[1],{Modo:'remplaza'});ok(r,'replace_multiple');state=inspect('replace_multiple_after');assertRelation(relationRows(state,'ra_entr_relacion_radicados',outgoing[1]),incoming[2],outgoing[1]);check('unrelated_child_preserved',hash(relationRows(state,'ra_entr_relacion_radicados',outgoing[2]))===unrelatedHash);
 for(const type of ['antecedente','otro']){r=await request('relacion_tipo_'+type,'relacionar',incoming[2],outgoing[1],{TipoRelacion:type});ok(r,'same_family_'+type,false);check('same_family_duplicate_'+type,r.summary.dataFlags.DuplicadoEvitado===true);}
 r=await request('relacion_respuesta','relacionar',incoming[2],outgoing[1],{TipoRelacion:'respuesta'});ok(r,'response_family');state=inspect('response_family_after');assertRelation(relationRows(state,'ra_relacion_radicados_respuestas',outgoing[1]),incoming[2],outgoing[1]);
 r=await request('relacion_respuesta_duplicada','relacionar',incoming[2],outgoing[1],{TipoRelacion:'respuesta'});ok(r,'response_duplicate',false);check('response_duplicate_prevented',r.summary.dataFlags.DuplicadoEvitado===true);
 r=await request('relacion_respuesta_remplaza','relacionar',outgoing[0],outgoing[1],{TipoRelacion:'respuesta',Modo:'remplaza'});ok(r,'response_replace');state=inspect('response_replace_after');assertRelation(relationRows(state,'ra_relacion_radicados_respuestas',outgoing[1]),outgoing[0],outgoing[1]);assertRelation(relationRows(state,'ra_entr_relacion_radicados',outgoing[1]),incoming[2],outgoing[1]);
 assertDocument(state,incoming[0],fileA);assertDocument(state,incoming[1],fileB);assertDocument(state,incoming[2],null);
 assertDocument(state,outgoing[0],fileB);assertDocument(state,outgoing[1],fileA);assertDocument(state,outgoing[2],null);
 report.status='real_cases_passed_cleanup_pending';report.phase='cases_complete';save();
}
async function cleanup(){
 if(cleanupStarted)return;cleanupStarted=true;
 if(child&&child.exitCode===null&&child.signalCode===null){child.kill();await Promise.race([once(child,'exit'),delay(5000)]);}
 report.ownedHostStopped=!child||child.exitCode!==null||child.signalCode!==null;
 if(server){const probe=createHttpClient({probe:{timeoutMs:1500}});report.ownedPortClosed=(await probe.request({method:'POST',url:server.baseUrl+'/api/gestion-expedientes',data:{}})).statusCode===0;}
 const log=path.join(own,'production-private.jsonl');
 if(fs.existsSync(log)){
  const allowed=['RequestId','Stage','Operation','ErrorCode','MetaStatus','DurationMs','UsuarioId'];
  report.correlatedEvents=fs.readFileSync(log,'utf8').split(/\r?\n/).filter(Boolean).flatMap(line=>{
   try{const entry=JSON.parse(line);if(!String(entry.Category||'').includes('ConsultaPrevia')||!entry.State?.RequestId)return[];return[Object.fromEntries(allowed.map(key=>[key,entry.State[key]??null]))];}catch{return[];}
  });
  report.allActionResponsesCorrelated=report.http.filter(x=>x.status!==401&&x.requestId).every(x=>report.correlatedEvents.some(e=>e.RequestId===x.requestId));
  if(report.status==='real_cases_passed_cleanup_pending'&&!report.allActionResponsesCorrelated){report.failure='SCRUM493_LOG_CORRELATION_FAILED';report.status='failed';}
 }
 try{
  const journal=path.join(own,'ownership.json');
  if(seedAttempted&&fs.existsSync(journal)&&readJson(journal).seedCommitConfirmed){report.phase='cleanup_owned_fixtures';save();report.cleanup=fixture('cleanup');}
 }catch(error){report.cleanupFailure=/^[A-Z0-9_a-z]+$/.test(error.message)?error.message:'SCRUM493_CLEANUP_FAILED';process.exitCode=1;}
 if(before){try{const after=fixture('snapshot');report.outsideScopeAfterSha256=hash(after);report.outsideScopeUnchanged=hash(before)===hash(after);}catch{report.finalSnapshotFailure=true;process.exitCode=1;}}
 if(['real_cases_passed_cleanup_pending','controlled_mysql_cases_passed_cleanup_pending'].includes(report.status)&&report.cleanup?.state==='cleaned'&&report.outsideScopeUnchanged&&report.ownedHostStopped&&report.ownedPortClosed){report.status='passed';report.phase='complete';}
 else{report.status='failed';process.exitCode=1;}
 report.finishedAtUtc=new Date().toISOString();report.runnerSha256=hash(fs.readFileSync(__filename));report.fixtureHelperSha256=hash(fs.readFileSync(path.join(__dirname,'src/scrum493OwnedFixtures.ps1')));save();
 const prefix=repositoryIntegration?'integracion-mysql-controlada':'e2e-real-propiedad';
 fs.writeFileSync(path.join(ev,prefix+'-'+report.status+'-'+Date.now()+'.json'),JSON.stringify(report,null,2));
 if(report.status==='passed')fs.writeFileSync(path.join(ev,prefix+'-aprobada.json'),JSON.stringify(report,null,2));
 console.log(JSON.stringify({event:repositoryIntegration?'controlled_mysql_result':'real_e2e_result',status:report.status,httpCases:report.http.length,mysqlCases:report.repositoryIntegration?.counters??null,ownedCleanup:report.cleanup?.state??null,outsideScopeUnchanged:report.outsideScopeUnchanged??null,ownedHostStopped:report.ownedHostStopped,ownedPortClosed:report.ownedPortClosed,evidence:path.relative(root,path.join(own,'resultado.json'))}));
}
main().catch(error=>{report.status='failed';report.failure=/^[A-Z0-9_a-z]+$/.test(error.message)?error.message:'SCRUM493_RUNTIME_FAILED';save();process.exitCode=1;}).finally(cleanup);
