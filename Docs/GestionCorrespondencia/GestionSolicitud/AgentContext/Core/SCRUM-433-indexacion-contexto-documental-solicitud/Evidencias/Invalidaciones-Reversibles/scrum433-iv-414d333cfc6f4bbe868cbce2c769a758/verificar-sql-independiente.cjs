const fs=require('fs'),path=require('path');const {parseJsonc}=require(path.resolve('Tools/e2e-agent/src/parseLocalJsonc.cjs')),{leerSql}=require(path.resolve('Tools/e2e-agent/run-scrum495-contextos-real.cjs'));
const json=p=>JSON.parse(fs.readFileSync(p,'utf8')),ensure=(v,c)=>{if(!v)throw Error(c)};
try{
 const cur=json('.tmp/cierre433/invalidaciones35-current.json'),dir=cur.evidence,run=json(dir+'/resultado.json'),fixture=json('Tools/e2e-agent/fixtures/scrum-433-invalidaciones-reversibles.inputs.json');
 ensure(run.status==='passed'&&run.cleanup.databaseFieldsRestored&&run.cleanup.originalsUnchanged&&run.cleanup.ownedHostStopped,'E2E_NOT_PASSED_OR_RESTITUTION_FAILED');
 const end=json(dir+'/Indexador/resultado-invalidaciones.json'),steps=json(dir+'/Indexador/pasos-tablas.json'),mutations=json(dir+'/Indexador/mutaciones-precondicion.json'),http=json(dir+'/Indexador/intercambios-http.json');
 ensure(end.status==='passed'&&end.sourceRowsBeforeSha256===end.sourceRowsAfterSha256&&end.sourceRowsRestored&&mutations.length===4&&mutations.every(m=>m.affectedRows===1),'SOURCE_RESTITUTION_NOT_PROVEN');
 ensure(JSON.stringify(http.map(h=>h.output.status))==='[200,200,200,403,200]','HTTP_ACCEPTANCE_NOT_COMPLETE');
 const unlinked=steps.find(s=>s.step==='desvinculado'),revoked=steps.find(s=>s.step==='revocado'),final=steps.find(s=>s.step==='final');
 ensure(unlinked.output.InventoryComplete&&unlinked.output.DocumentsFound===1&&unlinked.liveDocuments[0].IdDocumento===8258&&unlinked.references.length===2,'UNLINK_INVALIDATION_NOT_PROVEN');
 ensure(revoked.output.ContextStatus==='stale'&&!revoked.output.InventoryComplete&&revoked.references.length===0&&revoked.liveDocuments.length===0&&revoked.followUp[0].event_status==='failed'&&revoked.followUp[0].error_code==='SOLICITUD_INDEXACION_ACTOR_REVOCADO','REVOCATION_NOT_PROVEN');
 const queries=[
  'SELECT id,context_status,context_version,inventory_complete,documents_found,documents_partial FROM ra_contex_solic_context_index WHERE id=43',
  'SELECT id,id_documento,extraction_status,source_version,extraction_ref,fragment_count,metadata_json FROM ra_contex_solic_document_index WHERE context_id=43 ORDER BY id',
  'SELECT f.id,f.fragment_id,f.extraction_ref,f.source_file_ref,f.page_number FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id WHERE d.context_id=43 ORDER BY f.id',
  "SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key='"+fixture.scopeHash+"' ORDER BY id",
  "SELECT id,event_status,retry_count,error_code,lease_owner,lease_until FROM ra_contex_solic_document_event WHERE context_id=43 AND event_type='solicitud-reconcile'",
  'SELECT ID,ENLASE,ID_INVENTARIO_DOCUMENTAL FROM CORRESPO WHERE ID IN (8258,8259) ORDER BY ID',
  "SELECT USUARIOS_DA_Clave_Usuario,NOMBRE_GABINETE,CONSULTA_IMAGEN FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO'",
  "SELECT p.GRUPOS_DA_Clave_Grupo,p.NOMBRE_GABINETE,p.CONSULTA_IMAGEN FROM permisos_grupos_gabinetes p JOIN relacion_usu_grup r ON r.GRUPOS_DA_Clave_Grupo=p.GRUPOS_DA_Clave_Grupo WHERE r.USUARIOS_DA_Clave_Usuario=8 AND p.NOMBRE_GABINETE='CORRESPO'",
  "SELECT i.id,i.status,i.document_id,i.content_version,i.dedupe_key,d.id AS dispatch_id,d.ocr_job_id FROM ra_docproc_storage_intent i JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id WHERE i.scope_key='"+fixture.scope+"' ORDER BY d.id"
 ];
 const c=parseJsonc(fs.readFileSync('../DocuArchi.Api/appsettings.Production.json','utf8')),rows=leerSql(c.ConnectionStrings.MySqlConnection_DA,queries),context=rows[0][0];
 ensure(Number(context.context_version)===final.output.ContextVersion&&context.context_status==='partial'&&Number(context.inventory_complete)===1&&Number(context.documents_found)===2,'CURRENT_CONTEXT_NOT_RESTORED');
 ensure(rows[1].length===2&&rows[1].every(d=>d.extraction_status==='partial'&&Number(d.fragment_count)===2&&JSON.parse(d.metadata_json).Linked===true),'CURRENT_ASSOCIATIONS_NOT_RESTORED');
 const actualIds=rows[2].map(r=>r.fragment_id).sort();ensure(JSON.stringify(actualIds)===JSON.stringify(end.originalReferenceIds.slice().sort())&&actualIds.length===4,'ORIGINAL_REFERENCES_NOT_RESTORED');
 ensure(rows[3].some(p=>Number(JSON.parse(p.cursor_json).Cursor)===final.output.ContextVersion)&&rows[4].length===1&&rows[4][0].event_status==='pending'&&rows[4][0].error_code===null,'FOLLOWUP_OR_CHECKPOINT_NOT_RESTORED');
 ensure(rows[5].length===2&&rows[5].every(d=>d.ENLASE===fixture.originalRelation)&&rows[6].length===1&&Number(rows[6][0].CONSULTA_IMAGEN)===1&&rows[7].length===0,'SOURCE_FIELDS_NOT_RESTORED');
 const baseline=json(fixture.baselineEvidence+'/resumen-recorrido.json');const nativeExpected=baseline.commonJobs.map(j=>Number(j.processor_job_id)).sort((a,b)=>a-b),nativeActual=rows[8].map(j=>Number(j.ocr_job_id)).sort((a,b)=>a-b);
 ensure(JSON.stringify(nativeExpected)===JSON.stringify(nativeActual),'COMMON_PROCESSOR_JOBS_CHANGED');
 const result={status:'passed',recordedAtUtc:new Date().toISOString(),readOnly:true,runId:cur.runId,contextId:43,unlink:{http:200,remainingDocument:8258,remainingReferences:2,contextVersion:unlinked.output.ContextVersion},revocation:{http:403,contextStatus:'stale',inventoryComplete:false,remainingReferences:0,contextVersion:revoked.output.ContextVersion,errorCode:'SOLICITUD_INDEXACION_ACTOR_REVOCADO'},restored:{contextStatus:context.context_status,contextVersion:Number(context.context_version),documents:2,references:4,originalRelationRestored:true,permissionRestored:true,sourceRowsSha256:end.sourceRowsAfterSha256,nativeOcrJobIds:nativeActual},queries:queries.map((query,i)=>({query,rows:rows[i]}))};
 fs.writeFileSync(dir+'/verificacion-sql-independiente.json',JSON.stringify(result,null,2)+'\n');fs.writeFileSync('Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/Sql/consulta-invalidaciones-reversibles.sql','-- Solo lectura. Resultado/restauracion real de '+cur.runId+'.\n'+queries.join(';\n\n')+';\n');
 console.log(JSON.stringify({status:'passed',context:43,revision:context.context_version,unlinkHttp:200,revocationHttp:403,restoredReferences:4,nativeOcrJobIds:nativeActual}));
}catch(error){console.error(JSON.stringify({code:error.diagnostico?'INDEPENDENT_SQL_FAILED':/^[A-Z0-9_]+$/.test(error.message)?error.message:'INDEPENDENT_VERIFICATION_FAILED',diagnostic:error.diagnostico??null}));process.exitCode=1;}
