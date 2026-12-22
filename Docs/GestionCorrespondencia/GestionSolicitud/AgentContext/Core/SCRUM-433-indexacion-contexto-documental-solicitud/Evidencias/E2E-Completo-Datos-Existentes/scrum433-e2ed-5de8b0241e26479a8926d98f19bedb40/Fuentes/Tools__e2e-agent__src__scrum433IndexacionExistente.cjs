'use strict';
// Extensión del runner real 509: reutiliza su host, login, HTTP, oráculo SQL,
// control de colas, snapshots, originales y restauración. No ejecuta DDL.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto');
const sha=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
const wait=ms=>new Promise(resolve=>setTimeout(resolve,ms));

async function ejecutar(ctx){
 const {root,selection,scope,runId,owned,out,report,production,actor,client,origin,query,save,record,request,setPolicy,start,snapshot,foreignPending,ensure}=ctx;
 const requestContext={idRespuestaRadicado:selection.responseId};
 const configFile=path.join(owned,'configuration.private.json'),tokenFile=path.join(owned,'login.private.token');
 // El host también fija DbEngine=mysql; Production hereda esa clave de appsettings.json.
 fs.writeFileSync(configFile,JSON.stringify({...production,DbEngine:'mysql'}));fs.writeFileSync(tokenFile,actor.token);
 report.indexerEntry='ISolicitudDocumentalContextIndexingService.IndexarContextoSolicitudAsync';
 report.indexerInvocation='trusted internal test driver using validated token from normal login; no new HTTP endpoint';
 report.frames=[];
 for(const name of ['MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs']){
  const api=fs.readFileSync(path.join(root,'../DocuArchi.Api/bin/Debug/net10.0',name+'.dll'));
  const test=fs.readFileSync(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',name+'.dll'));
  ensure(sha(api)===sha(test),'RUNTIME_TEST_ASSEMBLY_MISMATCH');
 }
 async function contextHttp(label){
  const correlation=runId+'-'+label;
  const result=await client.request({method:'POST',url:origin+'/api/GestionCorrespondencia/solicitudes/contexto-documental',headers:{Authorization:'Bearer '+actor.token,'Content-Type':'application/json','X-Request-Id':correlation},data:requestContext});
  report.http.push({label,input:{method:'POST',path:'/api/GestionCorrespondencia/solicitudes/contexto-documental',actorId:actor.actor,body:requestContext},output:{status:result.statusCode,body:result.data}});
  save('intercambios-http.json',report.http);
  ensure(result.statusCode===200&&result.data?.success===true,'REAL_CONTEXT_NOT_AUTHORIZED');
  ensure(result.data.data.sourceCoverage?.inventoryComplete===true&&result.data.data.sourceCoverage.authorizedDocumentsEvaluated===1,'ONE_DOCUMENT_CONTEXT_REQUIRED');
  return result.data.data;
 }
 function frame(stage,expected,preparationEnabled=true){
  const directory=path.join(out,'Indexador',stage);fs.mkdirSync(directory,{recursive:true});
  const input={Scope:scope,Stage:stage,ActorId:actor.actor,ResponseId:selection.responseId,DocumentId:selection.documentId,Cabinet:'CORRESPO',
   EventOrigin:runId+'-'+stage,Expected:expected,PreparationEnabled:preparationEnabled,NormalLoginTokenFile:tokenFile,Request:requestContext};
  const frameFile=path.join(owned,'frame-'+stage+'.private.json');fs.writeFileSync(frameFile,JSON.stringify(input));
  save('entrada-indexador-'+stage+'.json',{method:report.indexerEntry,actorId:actor.actor,request:requestContext,eventOrigin:input.EventOrigin,preparationEnabled,expected});
  const argumentsTest=['test',path.join(root,'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'),'--no-build','--no-restore','--configuration','Debug','--filter','FullyQualifiedName~SolicitudIndexacionWorkerE2ETests','--logger','trx;LogFileName='+stage+'.trx','--results-directory',path.join(owned,'trx')];
  const result=cp.spawnSync('dotnet',argumentsTest,{cwd:root,windowsHide:true,encoding:'utf8',stdio:['ignore','pipe','pipe'],timeout:240000,maxBuffer:4*1024*1024,env:{...process.env,SCRUM433_WORKER_E2E:'1',SCRUM433_WORKER_FRAME:frameFile,SCRUM433_WORKER_CONFIG:configFile,SCRUM433_WORKER_SALIDA:directory}});
  fs.writeFileSync(path.join(owned,'frame-'+stage+'.private.log'),String(result.stdout||'')+String(result.stderr||''));
  const outputFile=path.join(directory,'resultado.json');
  const output=fs.existsSync(outputFile)?JSON.parse(fs.readFileSync(outputFile,'utf8')):null;
  report.frames.push({stage,expected,exitCode:result.status,output:output?path.relative(out,outputFile).replaceAll('\\','/'):null,errorCode:output?.errorCode});save('progreso-indexador.json',report.frames);
  const trx=path.join(owned,'trx',stage+'.trx');if(fs.existsSync(trx))fs.copyFileSync(trx,path.join(directory,stage+'.trx'));
  ensure(result.status===0&&output?.status==='passed','REAL_INDEX_FRAME_'+stage.toUpperCase().replaceAll('-','_')+'_FAILED');
  return output;
 }
 const sqlRows=sql=>query([sql])[0].rows;
 const literal="'"+scope+"'";
 function common(){return sqlRows(`SELECT i.id,i.document_id,i.status,i.content_version,i.dedupe_key,d.id AS dispatch_id,d.docproc_job_id,j.status AS job_status,j.processor_type,j.processor_job_id FROM ra_docproc_storage_intent i LEFT JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id LEFT JOIN ra_docproc_job j ON j.id=d.docproc_job_id WHERE i.scope_key=${literal} ORDER BY i.id,d.id`);}
 await contextHttp('contexto-real-antes');
 record('CONTEXTO_REAL_AUTORIZADO',{actorId:actor.actor,responseId:selection.responseId,cabinet:'CORRESPO',documentId:selection.documentId});
 await setPolicy('enabled');
 const pending=frame('pending','pending');
 ensure(pending.normalLoginTokenValidated===true,'FRAME_REAL_LOGIN_REQUIRED');
 const demand=sqlRows(`SELECT id,cabinet,last_document_id,upper_document_id,batch_size,status FROM ra_docproc_storage_backfill WHERE scope_key=${literal}`);
 ensure(demand.length===1&&Number(demand[0].last_document_id)===selection.documentId-1&&Number(demand[0].upper_document_id)===selection.documentId&&Number(demand[0].batch_size)===1,'EXACT_ONE_DOCUMENT_DEMAND_REQUIRED');
 save('demanda-durable.json',demand);snapshot('indice-pending');
 record('INDEXADOR_ADMITE_UN_DOCUMENTO',{operationId:demand[0].id,status:pending.association.ExtractionStatus});
 await start(true);
 let readyData;const deadline=Date.now()+10*60*1000;
 while(Date.now()<deadline){
  foreignPending();
  const read=await request('poll_shared_text','GET','/documents/'+selection.documentId+'/text?gabinete=CORRESPO&pageSize=100',200,undefined,actor);
  const observed=common();save('procesamiento-observado.json',observed);
  if(read.data?.availability==='ready'&&read.data.fragments?.length>0&&observed.length>0&&observed.every(x=>x.status==='completed'&&x.job_status==='ready')){readyData=read.data;break;}
  ensure(!observed.some(x=>x.status==='failed'||x.job_status==='failed'),'SHARED_WORKER_FAILED');
  await wait(1000);
 }
 ensure(readyData,'REAL_WORKER_DID_NOT_CONVERGE');
 record('WORKER_REAL_COMPLETADO',{documentId:selection.documentId,fragments:readyData.fragments.length,contentVersion:readyData.contentVersion});
 await start(false);
 const ready=frame('ready','ready');
 const sharedIds=readyData.fragments.map(f=>f.referenceKey).sort(),indexedIds=ready.references.map(f=>f.FragmentId).sort();
 ensure(JSON.stringify(sharedIds)===JSON.stringify(indexedIds),'SHARED_REFERENCE_IDS_CHANGED');
 ensure(ready.association.SourceVersion===readyData.contentVersion,'SHARED_CONTENT_VERSION_CHANGED');
 snapshot('indice-ready');
 const beforeDisable=common();
 await setPolicy('disabled');
 const reused=frame('ready-policy-disabled','ready',false);
 const afterDisable=common();
 ensure(JSON.stringify(beforeDisable)===JSON.stringify(afterDisable),'DISABLED_POLICY_CREATED_EXTRACTION');
 ensure(reused.association.SourceVersion===ready.association.SourceVersion&&reused.association.ExtractionRef===ready.association.ExtractionRef,'DISABLED_POLICY_CHANGED_RESULT');
 ensure(JSON.stringify(reused.references.map(f=>f.FragmentId).sort())===JSON.stringify(indexedIds),'DISABLED_POLICY_CHANGED_FRAGMENTS');
 await contextHttp('contexto-real-despues');
 record('REFERENCIAS_REUTILIZADAS_SIN_NUEVO_TRABAJO',{sourceVersion:ready.association.SourceVersion,extractionRef:ready.association.ExtractionRef,fragments:indexedIds.length,idempotencyVerifiedByEachFrame:true});
 report.completeIndexerWorkerPipelineVerified=true;
 report.preparedContextHttpEndpointIntegrated=false;
 save('resumen-recorrido.json',{status:'passed',request:requestContext,actorId:actor.actor,cabinet:'CORRESPO',documentId:selection.documentId,scope,
  states:[pending.association.ExtractionStatus,ready.association.ExtractionStatus,reused.association.ExtractionStatus],demand,
  commonJobs:afterDisable,sourceVersion:ready.association.SourceVersion,extractionRef:ready.association.ExtractionRef,fragmentIds:indexedIds,
  normalLoginTokenValidated:true,hostedWorkersReal:true,syntheticDocuments:false,clonedDatabase:false,ddlExecuted:false,
  internalIndexerDriver:true,indexerAutomaticHostProven:false,preparedContextHttpEndpointIntegrated:false});
}
module.exports={ejecutar};
