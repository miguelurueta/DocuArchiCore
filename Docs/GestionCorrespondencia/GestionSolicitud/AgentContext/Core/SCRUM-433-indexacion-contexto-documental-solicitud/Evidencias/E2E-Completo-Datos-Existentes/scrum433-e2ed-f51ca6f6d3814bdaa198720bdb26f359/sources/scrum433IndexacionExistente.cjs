'use strict';
// Extensión del runner real 509: reutiliza su host, login, HTTP, oráculo SQL,
// control de colas, snapshots, originales y restauración. No ejecuta DDL.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto');
const sha=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
const wait=ms=>new Promise(resolve=>setTimeout(resolve,ms));

async function ejecutar(ctx){
 const {root,selection,scope,runId,owned,out,report,production,actor,client,origin,query,save,record,request,setPolicy,start,snapshot,foreignPending,ensure}=ctx;
 const requestContext=selection.request||{idRespuestaRadicado:selection.responseId};
 const expectedAvailability=selection.expectedAvailability||'ready';
 const partialExpected=expectedAvailability==='partial';
 const configFile=path.join(owned,'configuration.private.json'),tokenFile=path.join(owned,'login.private.token');
 const adminTokenFile=path.join(owned,'admin-login.private.token');
 // El host también fija DbEngine=mysql; Production hereda esa clave de appsettings.json.
 fs.writeFileSync(configFile,JSON.stringify({...production,DbEngine:'mysql'}));fs.writeFileSync(tokenFile,actor.token);
 if(process.argv.includes('--preflight-invalidation'))fs.writeFileSync(adminTokenFile,ctx.admin.token);
 report.indexerEntry=selection.commonDocumentOnly?'IPreparacionDocumentoProcesamientoRepository + IDisponibilidadPersistidaProcesamientoService':'ISolicitudDocumentalContextIndexingService.IndexarContextoSolicitudAsync';
 report.indexerInvocation='trusted internal test driver using validated token from normal login; no new HTTP endpoint';
 report.frames=[];
 for(const name of ['MiApp.Services','MiApp.Repository','MiApp.Models','MiApp.DTOs']){
  const api=fs.readFileSync(path.join(root,'../DocuArchi.Api/bin/Debug/net10.0',name+'.dll'));
  const test=fs.readFileSync(path.join(root,'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0',name+'.dll'));
  ensure(sha(api)===sha(test),'RUNTIME_TEST_ASSEMBLY_MISMATCH');
 }
 async function contextHttp(label){
  if(selection.commonDocumentOnly){await request(label,'GET','/documents/'+selection.documentId+'/text?gabinete=CORRESPO&pageSize=100',200,undefined,actor);return;}
  const correlation=runId+'-'+label;
  const result=await client.request({method:'POST',url:origin+'/api/GestionCorrespondencia/solicitudes/contexto-documental',headers:{Authorization:'Bearer '+actor.token,'Content-Type':'application/json','X-Request-Id':correlation},data:requestContext});
  report.http.push({label,input:{method:'POST',path:'/api/GestionCorrespondencia/solicitudes/contexto-documental',actorId:actor.actor,body:requestContext},output:{status:result.statusCode,body:result.data}});
  save('intercambios-http.json',report.http);
  ensure(result.statusCode===200&&result.data?.success===true,'REAL_CONTEXT_NOT_AUTHORIZED');
  ensure(result.data.data.sourceCoverage?.inventoryComplete===true&&result.data.data.sourceCoverage.authorizedDocumentsEvaluated===(selection.documents?.length||1),'BOUNDED_COMPLETE_CONTEXT_REQUIRED');
  return result.data.data;
 }
 function frame(stage,expected,preparationEnabled=true){
  const directory=path.join(out,'Indexador',stage);fs.mkdirSync(directory,{recursive:true});
  const input={Scope:scope,Stage:stage,ActorId:actor.actor,ResponseId:selection.responseId,DocumentId:selection.documentId,Cabinet:'CORRESPO',
   EventOrigin:runId+'-'+stage,Expected:expected,PreparationEnabled:preparationEnabled,NormalLoginTokenFile:tokenFile,Request:requestContext,
   RequirePageNumbers:selection.requirePageNumbers===true,ExpectedPhysicalPages:selection.pages,ExpectedDocuments:selection.documents?.length||1,CommonDocumentOnly:selection.commonDocumentOnly===true,
   ReserveFollowUpBeforeExit:stage==='pending'&&selection.automaticReconciliation===true,
   ReplayEventOrigin:stage==='eventos-tardios'?runId+'-pending':null,
   PreflightDeleteOnly:stage==='preflight-invalidation',AdditionalLoginTokenFile:stage==='preflight-invalidation'?adminTokenFile:null};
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
 function common(){return sqlRows(`SELECT i.id,i.document_id,i.status,i.content_version,i.dedupe_key,i.extractor_version,d.id AS dispatch_id,d.docproc_job_id,j.status AS job_status,j.processor_type,j.processor_job_id FROM ra_docproc_storage_intent i LEFT JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id LEFT JOIN ra_docproc_job j ON j.id=d.docproc_job_id WHERE i.scope_key=${literal} ORDER BY i.id,d.id`);}
 await contextHttp('contexto-real-antes');
 if(process.argv.includes('--preflight-invalidation')){
  const input={resolutionSource:'WORKFLOW',radicado:'2300466700003',idRutaWorkflow:9,idTareaWorkflow:832,workflowAccessMode:'WORKFLOW_INBOX'};
  const response=await client.request({method:'POST',url:origin+'/api/GestionCorrespondencia/solicitudes/contexto-documental',headers:{Authorization:'Bearer '+actor.token,'Content-Type':'application/json'},data:input});
  report.http.push({label:'contexto-candidato-9701-9702',input:{method:'POST',path:'/api/GestionCorrespondencia/solicitudes/contexto-documental',actorId:actor.actor,body:input},output:{status:response.statusCode,body:response.data}});
  save('intercambios-http.json',report.http);
  ensure(response.statusCode===200&&response.data?.success===true&&response.data.data.sourceCoverage?.inventoryComplete===true&&response.data.data.sourceCoverage.authorizedDocumentsEvaluated===2,'SECOND_CANDIDATE_CONTEXT_NOT_COMPLETE');
  const tested=frame('preflight-invalidation','ready',false);
  ensure(tested.preflight?.domainRowsUnchanged===true,'DELETE_PREFLIGHT_CHANGED_ROWS');
  report.deletePreflightOnly=true;report.indexerEntry='IStorageDeleteRestrictionPipeline.EvaluateAsync (read-only)';
  report.indexerInvoked=false;report.sourceDocumentsChanged=false;report.deletionExecuted=false;
  save('preflight-restricciones-reales.json',tested.preflight);
  record('PREFLIGHT_RESTRICCIONES_REALES_SIN_MUTACION',{cases:tested.preflight.cases.length});return;
 }
 record('CONTEXTO_REAL_AUTORIZADO',{actorId:actor.actor,responseId:selection.responseId,cabinet:'CORRESPO',documentId:selection.documentId});
 await setPolicy('enabled');
 const pending=frame('pending','pending');
 ensure(pending.normalLoginTokenValidated===true,'FRAME_REAL_LOGIN_REQUIRED');
 const demand=sqlRows(`SELECT id,cabinet,last_document_id,upper_document_id,batch_size,status FROM ra_docproc_storage_backfill WHERE scope_key=${literal}`);
 const documents=selection.documents||[selection];
 ensure(demand.length===documents.length&&documents.every(document=>demand.some(row=>Number(row.last_document_id)===document.documentId-1&&Number(row.upper_document_id)===document.documentId&&Number(row.batch_size)===1)),'EXACT_ONE_DOCUMENT_DEMAND_REQUIRED');
 save('demanda-durable.json',demand);snapshot('indice-pending');
 record('INDEXADOR_ADMITE_UN_DOCUMENTO',{operationId:demand[0].id,status:pending.association.ExtractionStatus});
 await start(true);
 let readyData;const deadline=Date.now()+10*60*1000;
 while(Date.now()<deadline){
  foreignPending();
  const read=await request('poll_shared_text','GET','/documents/'+selection.documentId+'/text?gabinete=CORRESPO&pageSize=100',200,undefined,actor);
  const observed=common();save('procesamiento-observado.json',observed);
  if(selection.processor==='OFFICE'||selection.multiFile){const preparation=sqlRows(`SELECT id,status,processed_count,skipped_count,failed_count,last_error_code FROM ra_docproc_storage_backfill WHERE scope_key=${literal}`);save(selection.multiFile?'preparacion-multiarchivo-observada.json':'preparacion-office-observada.json',preparation);if(preparation.some(x=>Number(x.failed_count)>0||x.status==='failed'||x.last_error_code)){const code=preparation.find(x=>x.last_error_code)?.last_error_code;ensure(false,/^[A-Z0-9_]+$/.test(code||'')?(selection.multiFile?'MULTIFILE_PREPARATION_':'OFFICE_PREPARATION_')+code:(selection.multiFile?'MULTIFILE_PREPARATION_FAILED':'OFFICE_PREPARATION_FAILED'));}}
  const terminalJobs=partialExpected?observed.length===selection.documents.reduce((n,d)=>n+d.expectedManifestFiles,0)&&observed.every(x=>x.status==='completed'&&['ready','low_quality'].includes(x.job_status))&&selection.documents.every(d=>observed.some(x=>Number(x.document_id)===d.documentId&&x.job_status==='low_quality')&&observed.some(x=>Number(x.document_id)===d.documentId&&x.job_status==='ready')):observed.length>0&&observed.every(x=>x.status==='completed'&&x.job_status==='ready');
  if(['ready','partial'].includes(read.data?.availability)&&(!partialExpected?read.data.availability==='ready':true)&&read.data.fragments?.length>0&&terminalJobs){readyData=read.data;break;}
  ensure(!observed.some(x=>x.status==='failed'||x.job_status==='failed'),'SHARED_WORKER_FAILED');
  await wait(1000);
 }
 ensure(readyData,'REAL_WORKER_DID_NOT_CONVERGE');
 record('WORKER_REAL_COMPLETADO',{documentId:selection.documentId,fragments:readyData.fragments.length,contentVersion:readyData.contentVersion});
 let automaticFollowUp=null;
 if(selection.automaticReconciliation===true){
  ensure(pending.interruptedFollowUp?.processExitsWithoutCompletingLease===true,'INTERRUPTED_LEASE_NOT_RECORDED');
  const contextId=Number(pending.output.Id),eventId=Number(pending.interruptedFollowUp.eventId),scopeKey=pending.output.ScopeKey;
  ensure(Number.isSafeInteger(contextId)&&contextId>0&&Number.isSafeInteger(eventId)&&eventId>0&&/^[a-f0-9]{64}$/.test(scopeKey),'FOLLOWUP_IDENTITY_INVALID');
  const followUpDeadline=Date.now()+4*60*1000;
  while(Date.now()<followUpDeadline){
   foreignPending();
   const context=sqlRows("SELECT id,context_status,inventory_complete,documents_found,documents_ready,documents_partial,documents_pending,documents_failed,context_version FROM ra_contex_solic_context_index WHERE scope_key='"+scopeKey+"' AND id="+contextId);
   const events=sqlRows("SELECT id,context_id,event_type,event_status,retry_count,next_attempt_at,lease_owner,lease_until,processed_at,error_code FROM ra_contex_solic_document_event WHERE scope_key='"+scopeKey+"' AND id="+eventId);
   save('seguimiento-observado.json',{context,events,initialLease:pending.interruptedFollowUp});
   ensure(events.length===1&&events[0].event_status!=='failed','AUTOMATIC_FOLLOWUP_FAILED');
   if(context.length===1&&context[0].context_status===expectedAvailability&&(partialExpected?Number(context[0].documents_partial)===documents.length&&Number(context[0].documents_ready)===0:Number(context[0].documents_ready)===documents.length)
      &&Number(context[0].context_version)>Number(pending.output.ContextVersion)&&events[0].processed_at!=null
      &&events[0].event_status==='pending'&&events[0].lease_owner==null){
    automaticFollowUp={context:context[0],event:events[0],initialLease:pending.interruptedFollowUp,hostedReconciliation:true,
     initialAdmission:'internal driver with normal login',manualSecondIndexerInvocationBeforeReady:false,expiredLeaseRecovered:true};
    break;
   }
   await wait(1000);
  }
  ensure(automaticFollowUp,'AUTOMATIC_FOLLOWUP_DID_NOT_CONVERGE');
  save('reconciliacion-automatica.json',automaticFollowUp);
  record(partialExpected?'INDICE_PARTIAL_REAL_SIN_READY_SUPUESTO':'INDICE_READY_POR_WORKER_EXISTENTE_TRAS_LEASE_ABANDONADO',{contextId,eventId,contextVersion:automaticFollowUp.context.context_version});
  const allDocuments=[];
  for(const document of documents){
   const data=document.documentId===selection.documentId?readyData:(await request('read_all_documents_'+document.documentId,'GET',
    '/documents/'+document.documentId+'/text?gabinete=CORRESPO&pageSize=100',200,undefined,actor)).data;
   ensure(data?.availability==='ready'&&data.fragments?.length>0,'ALL_DOCUMENTS_TEXT_NOT_READY');
   const association=sqlRows('SELECT id,source_version,fragment_count FROM ra_contex_solic_document_index WHERE context_id='+contextId+' AND id_documento='+Number(document.documentId));
   ensure(association.length===1&&association[0].source_version===data.contentVersion,'ALL_DOCUMENTS_VERSION_MISMATCH');
   const references=sqlRows('SELECT fragment_id,page_number,selection_order FROM ra_contex_solic_document_fragment WHERE document_context_id='+Number(association[0].id)+' ORDER BY selection_order');
   const shared=data.fragments.map(f=>[f.referenceKey,f.pageNumber]).sort(),indexed=references.map(f=>[f.fragment_id,f.page_number]).sort();
   ensure(JSON.stringify(shared)===JSON.stringify(indexed)&&references.length===Number(association[0].fragment_count),'ALL_DOCUMENTS_REFERENCE_MISMATCH');
   allDocuments.push({documentId:document.documentId,physicalPages:document.pages,contentVersion:data.contentVersion,
    readerPage:data.page,readerPageSize:data.pageSize,fragments:references.length,
    charactersReceived:data.fragments.reduce((total,f)=>total+f.text.length,0),
    pages:data.fragments.map(f=>f.pageNumber),allPersistedIndexReferencesRead:true,ocrTextPublished:false});
  }
  save(selection.processor==='OFFICE'?'texto-todos-los-documentos.json':'ocr-todos-los-documentos.json',{status:'passed',request:requestContext,contextId,documents:allDocuments,
   totalDocuments:allDocuments.length,totalFragments:allDocuments.reduce((n,d)=>n+d.fragments,0),
   totalCharactersReceived:allDocuments.reduce((n,d)=>n+d.charactersReceived,0),
   scope:'Todos los fragmentos persistidos de los documentos probados; no certifica reconocimiento de cada palabra del original.'});
  report.allRequestDocumentsTextRead=true;
 }
 await start(false);
 const ready=frame(partialExpected?'partial':'ready',expectedAvailability);
 const sharedIds=readyData.fragments.map(f=>f.referenceKey).sort(),indexedIds=ready.references.map(f=>f.FragmentId).sort();
 ensure(JSON.stringify(sharedIds)===JSON.stringify(indexedIds),'SHARED_REFERENCE_IDS_CHANGED');
 ensure(ready.association.SourceVersion===readyData.contentVersion,'SHARED_CONTENT_VERSION_CHANGED');
 if(selection.requirePageNumbers){
  const shared=readyData.fragments.map(f=>[f.referenceKey,f.pageNumber]).sort(),indexed=ready.references.map(f=>[f.FragmentId,f.PageNumber]).sort();
  ensure(JSON.stringify(shared)===JSON.stringify(indexed),'SHARED_PAGE_PROVENANCE_CHANGED');
  ensure(shared.every(f=>Number.isInteger(f[1])&&f[1]>=1&&f[1]<=selection.pages),'REAL_PHYSICAL_PAGE_REQUIRED');
  if(selection.pages>1)ensure(new Set(shared.map(f=>f[1])).size>1,'MULTIPAGE_TEXT_NOT_PROVEN');
  save('paginas-reales.json',{physicalPages:selection.pages,common:shared,...(selection.commonDocumentOnly?{commonMetadata:indexed}:{indexed}),ocrChunks:ready.ocrChunks,allTestedLayersEqual:true,requestIndexVerified:!selection.commonDocumentOnly});
 }
 snapshot('indice-ready');
 const beforeDisable=common();
 await setPolicy('disabled');
 const reused=frame(partialExpected?'partial-policy-disabled':'ready-policy-disabled',expectedAvailability,false);
 const afterDisable=common();
 ensure(JSON.stringify(beforeDisable)===JSON.stringify(afterDisable),'DISABLED_POLICY_CREATED_EXTRACTION');
 ensure(reused.association.SourceVersion===ready.association.SourceVersion&&reused.association.ExtractionRef===ready.association.ExtractionRef,'DISABLED_POLICY_CHANGED_RESULT');
 ensure(JSON.stringify(reused.references.map(f=>f.FragmentId).sort())===JSON.stringify(indexedIds),'DISABLED_POLICY_CHANGED_FRAGMENTS');
 if(process.argv.includes('--verificar-eventos')){
  ensure(!selection.commonDocumentOnly,'REQUEST_INDEX_REQUIRED_FOR_EVENT_REPLAY');
  const tested=frame('eventos-tardios',expectedAvailability,false);
  ensure(tested.eventReplayVerification?.status==='passed'&&tested.eventReplayVerification.allScopedTablesUnchanged===true,'EVENT_REPLAY_NOT_VERIFIED');
  ensure(JSON.stringify(beforeDisable)===JSON.stringify(common()),'EVENT_REPLAY_CREATED_EXTRACTION');
  report.eventReplayVerified=true;
  record('EVENTOS_DUPLICADOS_TARDIOS_Y_CAS_REALES',{contextId:tested.output.Id,...tested.eventReplayVerification});
 }
 await contextHttp('contexto-real-despues');
 record('REFERENCIAS_REUTILIZADAS_SIN_NUEVO_TRABAJO',{sourceVersion:ready.association.SourceVersion,extractionRef:ready.association.ExtractionRef,fragments:indexedIds.length,idempotencyVerifiedByEachFrame:true});
 report.completeIndexerWorkerPipelineVerified=!selection.commonDocumentOnly;
 report.partialCoverageVerified=partialExpected;
 report.allSourcesReadyVerified=!partialExpected;
 report.commonWorkerPagePipelineVerified=selection.requirePageNumbers===true;
 report.preparedContextHttpEndpointIntegrated=false;
 report.automaticFollowUpVerified=automaticFollowUp!==null;
 save('resumen-recorrido.json',{status:'passed',request:requestContext,actorId:actor.actor,cabinet:'CORRESPO',documentId:selection.documentId,scope,
  states:[pending.association.ExtractionStatus,ready.association.ExtractionStatus,reused.association.ExtractionStatus],demand,
  commonJobs:afterDisable,sourceVersion:ready.association.SourceVersion,extractionRef:ready.association.ExtractionRef,fragmentIds:indexedIds,
  pageProvenanceVerified:selection.requirePageNumbers===true,physicalPages:selection.pages,pages:indexedIds.map(id=>({fragmentId:id,pageNumber:ready.references.find(f=>f.FragmentId===id).PageNumber})),
  normalLoginTokenValidated:true,hostedWorkersReal:true,syntheticDocuments:false,clonedDatabase:false,ddlExecuted:false,
  internalIndexerDriver:!selection.commonDocumentOnly,requestIndexVerified:!selection.commonDocumentOnly,indexerAutomaticHostProven:automaticFollowUp!==null,
  automaticFollowUp,preparedContextHttpEndpointIntegrated:false});
}
module.exports={ejecutar};
