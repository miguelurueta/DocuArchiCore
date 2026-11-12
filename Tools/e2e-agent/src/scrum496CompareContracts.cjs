'use strict';
if(process.env.RUN_SCRUM496_CONTRACT_COMPARISON!=='1') throw Error('SCRUM496_CONTRACT_COMPARISON_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process'),net=require('node:net');
const {once}=require('node:events');
const fx=require('./scrum496Fixtures.cjs');
const {createHttpClient}=require('./httpClient');
const {login}=require('./auth');
const {first,decodeClaims}=require('./workflowLiveFixtures');
const assert=require('node:assert/strict');
const e=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));fx.assertOwned(e);
const profile=e.comparison;assert.equal(profile?.state,'prepared');
const docs=path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias');
const destination=path.join(docs,'comparacion-http-version-anterior.json');
const report={issueKey:'SCRUM-496',startedAtUtc:new Date().toISOString(),scope:'serialized_positive_contract_comparison_real_old_new_apis_and_owned_synthetic_copies',
 status:'running',comparisonRun:profile.id,versions:{},checks:[],sourceBusinessRowsCopied:0,normalization:['RequestId strings only']};
const save=()=>fs.writeFileSync(destination,JSON.stringify(report,null,2)+'\n');
const processes=[];const delay=ms=>new Promise(r=>setTimeout(r,ms));
async function start(version){
 const api=version==='before'?path.join(fx.root,'.tmp/scrum496-baseline-workspaces/DocuArchi.Api'):path.resolve(fx.root,'../DocuArchi.Api');
 const config=version==='before'?'Release':'Debug';const binary=path.join(api,'bin',config,'net10.0/DocuArchi.Api.dll');
 const listener=net.createServer();listener.listen(0,'127.0.0.1');await once(listener,'listening');const port=listener.address().port;await new Promise(r=>listener.close(r));
 const baseUrl='http://127.0.0.1:'+port;
 const own=path.join(fx.directory,'comparison-'+profile.id+'-'+version);fs.mkdirSync(own,{recursive:true});
 const fd=fs.openSync(path.join(own,'api-private.log'),'w');
 const overrides={DbEngine:'mysql',Jwt__Key:e.jwtKey,Jwt__Issuer:'scrum496-comparison',Jwt__Audience:'scrum496-comparison',
  DataProtection__KeysPath:path.join(own,'keys'),RuntimePaths__Root:own,RuntimePaths__Logs:path.join(own,'logs'),StoragePaths__Logs:path.join(own,'logs'),
  Logging__EventLog__LogLevel__Default:'None',Logging__LogLevel__Default:'Critical',Logging__LogLevel__Microsoft:'Critical',
  EmailDispatch__EnableDispatchService:'false',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',
  DocumentProcessing__StorageIntegration__Enabled:'false',Radicacion__E2ERequestDump__Enabled:'false'};
 for(const root of [api,path.resolve(fx.root,'../DocuArchi.Api')])for(const file of ['appsettings.json','appsettings.Development.json']){
  const content=fs.readFileSync(path.join(root,file),'utf8');for(const match of content.matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))
   overrides['ConnectionStrings__'+match[1]]=/_WF/i.test(match[1])?profile.contexts[version].connections.WF:profile.contexts[version].connections.DA;
 }
 overrides.ConnectionStrings__MySqlConnection_DA=profile.contexts[version].connections.DA;
 overrides.ConnectionStrings__MySqlConnection_WF=profile.contexts[version].connections.WF;
 const child=cp.spawn('dotnet',[binary,'--urls',baseUrl,'--environment','Production'],{cwd:api,windowsHide:true,stdio:['ignore',fd,fd],
  env:{...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',...overrides}});fs.closeSync(fd);processes.push(child);
 const probe=createHttpClient({probe:{timeoutMs:2000}});
 for(let n=0;n<100;n++){
  assert.equal(child.exitCode,null,'SCRUM496_COMPARISON_API_EXITED');
  const r=await probe.request({method:'POST',url:baseUrl+'/api/gestion-expedientes',data:{}});if(r.statusCode===401)return{baseUrl,binary};
  await delay(200);
 }
 throw Error('SCRUM496_COMPARISON_API_NOT_READY');
}
function normalize(value){
 if(Array.isArray(value))return value.map(normalize);
 if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).sort(([a],[b])=>a.localeCompare(b)).map(([k,v])=>
  [k,k==='RequestId'&&typeof v==='string'?'$REQUEST_ID':normalize(v)]));
 return value;
}
function differences(a,b,p='$',out=[]){
 if(JSON.stringify(a)===JSON.stringify(b))return out;
 if(a&&b&&typeof a==='object'&&typeof b==='object'){
  for(const key of new Set([...Object.keys(a),...Object.keys(b)]))differences(a[key],b[key],p+'.'+key,out);
 }else out.push({path:p,beforeType:typeof a,afterType:typeof b});return out;
}
async function run(version){
 report.phase='start_'+version;save();
 const server=await start(version),v={schemas:profile.contexts[version].schemas,apiBinarySha256:crypto.createHash('sha256').update(fs.readFileSync(server.binary)).digest('hex'),http:[]};
 report.versions[version]=v;save();
 const client=createHttpClient({probe:{timeoutMs:30000,disableKeepAlive:true}});
 const config={baseUrl:server.baseUrl,auth:{loginUrl:'/api/accout/ValidaUserAplicacion',tokenPath:'data.token',transportRetryAttempts:1,
  body:{IdEmpresa:9001,IdModulo:9001,User:e.actors.C.login,Password:e.actors.C.password}}};
 const auth=await login(config,client);assert.equal(Number(first(decodeClaims(auth.token),['usuarioid'])),e.actors.C.id);v.loginStatus=auth.statusCode;
 const call=async(name,method,route,body)=>{
  report.phase=version+'_'+name;save();
  const response=await client.request({method,url:server.baseUrl+route,data:body,headers:{Authorization:'Bearer '+auth.token,'Content-Type':'application/json'}});
  v.http.push({name,method,route,httpStatus:response.statusCode,body:response.data,durationMs:response.durationMs});save();
  assert.equal(response.statusCode,200,'SCRUM496_COMPARISON_HTTP_'+name);assert.equal(response.data?.success,true,'SCRUM496_COMPARISON_SUCCESS_'+name);return response.data;
 };
 await call('default','GET','/api/PlantillaRadicado/plantilla-default');
 await call('structure','GET','/api/PlantillaRadicado/listaPlantilla');
 await call('token','POST','/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado',{TextoBuscado:'SCRUM496'});
 await call('date','GET','/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9001&fechaBase=2026-11-01');
 const marker='SCRUM496-COMPARE-'+profile.id;
 const [rows]=fx.readBatch(profile.contexts[version].connections.DA,['SELECT COUNT(*) AS Total FROM scrum496_tramite WHERE ASUNTO='+fx.literal(marker)]);
 assert.equal(Number(rows[0].Total),0,'SCRUM496_COMPARISON_NO_BLIND_POST_RETRY');
 const registered=await call('register','POST','/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',{
  IdPlantilla:9999,ASUNTO:marker,Remitente:{Nombre:'Peticionario sintetico SCRUM496',id_Dest_Ext:9001},
  Destinatario:{Destinatario:'Sintetico C',id_Remit_Dest_Int:e.actors.C.id},Tipo_tramite:{tipo_doc_entrante:9001,Descripcion:'SCRUM496 tramite'},
  TipoRadicado:{IdTipoRadicado:1,TipoRadicacion:'EXTERNA'},TipoPlantillaRadicado:{IdTipoPlantillaRdicado:1,TipoPlantillaRadicado:'NUEVO'},
  RE_flujo_trabajo:{NombreFlujo:'',id_tipo_flujo_workflow:0},expedienteRelacionado:{idExpediente:0,Expediente:''},radicadoRelacionados:[],
  FECHALIMITERESPUESTA:'2026-11-17',numeroFolios:1,ANEXOS_COR:'SIN ANEXOS',Campos:[]});
 const stateId=Number(first(first(registered.data,['ReturnRegistraRadicacion']),['IdEstadoRadicado']));assert.ok(stateId>0);
 v.created={stateId,consecutive:first(registered.data,['ConsecutivoRadicado'])};save();
 await call('active','GET','/api/radicacion/pendientes/estado-activo');
 await call('send','POST',`/api/radicacion/pendientes/${stateId}/enviar-pendiente`,{});
 await call('counter','GET','/api/radicacion/pendientes/contador');
 await call('list_get','GET','/api/tramite/tramites/apListaRadicadosPendientes');
 await call('list_post','POST','/api/tramite/tramites/apListaRadicadosPendientes',{Page:1,PageSize:10,SortField:'id_estado_radicado',SortDir:'DESC',IncludeConfig:true});
 await call('take','POST',`/api/radicacion/pendientes/${stateId}/tomar`,{});
}
(async()=>{
 try{
  save();await run('before');await run('after');
  for(let i=0;i<11;i++){
   const a=report.versions.before.http[i],b=report.versions.after.http[i];assert.equal(a.name,b.name);
   const diff=differences(normalize(a.body),normalize(b.body));report.checks.push({operation:a.name,method:a.method,statusBefore:a.httpStatus,statusAfter:b.httpStatus,
    equivalent:diff.length===0,differences:diff});save();
  }
  assert.ok(report.checks.every(c=>c.equivalent),'SCRUM496_POSITIVE_CONTRACT_DIFF');
  report.status='passed';report.phase='complete';
 }catch(error){report.status='failed';report.failureCode=/^SCRUM496_[A-Z_]+$/.test(error.message)?error.message:'SCRUM496_COMPARISON_ASSERTION_OR_PRECONDITION';
  report.failureLine=error.stack?.split('\n').find(s=>s.includes('scrum496-comparar-http.cjs'))?.match(/\.cjs:\d+:\d+/)?.[0];process.exitCode=1;
 }finally{
  for(const child of processes)if(child.exitCode===null){child.kill();await Promise.race([once(child,'exit'),delay(5000)]);}
  report.apiStopped=true;report.schemasRetainedForVerification=true;report.completedAtUtc=new Date().toISOString();save();
  console.log(JSON.stringify({status:report.status,phase:report.phase,checks:report.checks.length,failureCode:report.failureCode}));
 }
})();
