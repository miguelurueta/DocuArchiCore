const fs=require('fs'),path=require('path'),cp=require('child_process'),net=require('net'),crypto=require('crypto');
const {once}=require('events');
const root=process.cwd(),api=path.resolve(root,'../DocuArchi.Api');
const out=path.join(root,'.tmp/scrum431-swagger',crypto.randomUUID());fs.mkdirSync(out,{recursive:true});
const sha=p=>crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const sleep=ms=>new Promise(r=>setTimeout(r,ms));
(async()=>{
 const cfg=JSON.parse(fs.readFileSync(path.join(api,'appsettings.Production.json'),'utf8').replace(/^\uFEFF/,''));
 const socket=net.createServer();socket.listen(0,'127.0.0.1');await once(socket,'listening');const port=socket.address().port;await new Promise(r=>socket.close(r));
 const base='http://127.0.0.1:'+port;
 const env={...process.env,DOTNET_ENVIRONMENT:'Production',ASPNETCORE_ENVIRONMENT:'Production',DbEngine:'mysql',EmailDispatch__Broker__UseAzureServiceBus:'false',DocumentProcessing__OcrWorker__Enabled:'false',DocumentProcessing__OfficeWorker__Enabled:'false',Logging__EventLog__LogLevel__Default:'None',RuntimePaths__Root:out,DataProtection__KeysPath:path.join(out,'keys')};
 for(const section of ['ConnectionStrings','Jwt'])for(const [k,v] of Object.entries(cfg[section]))env[section+'__'+k]=v;
 for(const k of ['Temp','Uploads','Avatars','Exports','Logs']){const p=path.join(out,k);fs.mkdirSync(p,{recursive:true});env['StoragePaths__'+k]=p;}
 const runtime=path.join(api,'bin/Debug/net10.0');
 const fd=fs.openSync(path.join(out,'host.private.log'),'w');
 const proc=cp.spawn('dotnet',[path.join(runtime,'DocuArchi.Api.dll'),'--urls',base],{cwd:api,env,windowsHide:true,stdio:['ignore',fd,fd]});fs.closeSync(fd);
 const result={status:'running',environment:'Production',command:'node .tmp/validar-swagger431.cjs',runnerSha256:sha(__filename),request:{method:'GET',url:base+'/swagger/v1/swagger.json'},ownedProcessId:proc.pid,runtimeHashes:Object.fromEntries(['DocuArchi.Api','MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs'].map(n=>[n,sha(path.join(runtime,n+'.dll'))]))};
 try{
  let response;const deadline=Date.now()+60000;
  while(Date.now()<deadline){if(proc.exitCode!==null)throw Error('OWNED_HOST_EXITED');try{response=await fetch(result.request.url,{signal:AbortSignal.timeout(2000)});if(response.ok)break;}catch{}await sleep(250);}
  if(!response?.ok)throw Error('SWAGGER_NOT_READY');
  const schema=await response.json(),op=schema.paths?.['/api/GestionCorrespondencia/solicitudes/contexto-documental']?.post;
  if(!schema.openapi||!op)throw Error('REQUEST_ENDPOINT_NOT_IN_SWAGGER');
  for(const code of ['200','400','401','403','404','409','500'])if(!op.responses?.[code])throw Error('HTTP_CODE_NOT_DECLARED_'+code);
  if(!JSON.stringify(op.requestBody).includes('SolicitudDocumentalContextRequestDto'))throw Error('REQUEST_SCHEMA_MISSING');
  result.status='passed';result.httpStatus=response.status;result.openapi=schema.openapi;result.operation=op;result.observedAtUtc=new Date().toISOString();
 }finally{
  if(proc.exitCode===null){proc.kill();await Promise.race([once(proc,'exit'),sleep(5000)]);}
  result.ownedHostStopped=proc.exitCode!==null||proc.signalCode!==null;
  fs.writeFileSync(path.join(out,'resultado.json'),JSON.stringify(result,null,2)+'\n');
 }
 console.log(JSON.stringify({status:result.status,ownedHostStopped:result.ownedHostStopped,result:path.relative(root,path.join(out,'resultado.json'))}));
})().catch(()=>{console.error('SCRUM431_SWAGGER_VALIDATION_FAILED');process.exitCode=1});
