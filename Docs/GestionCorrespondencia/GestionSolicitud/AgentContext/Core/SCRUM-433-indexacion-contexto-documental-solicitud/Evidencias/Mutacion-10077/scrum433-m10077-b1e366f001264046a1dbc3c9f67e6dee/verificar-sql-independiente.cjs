const fs=require('fs'),path=require('path'),crypto=require('crypto');
const {parseJsonc}=require(path.resolve('Tools/e2e-agent/src/parseLocalJsonc.cjs'));
const {leerSql}=require(path.resolve('Tools/e2e-agent/run-scrum495-contextos-real.cjs'));
const sha=b=>crypto.createHash('sha256').update(b).digest('hex');
const check=(v,c)=>{if(!v)throw Error(c)};
try {
 const current=JSON.parse(fs.readFileSync('.tmp/cierre433/mutacion10077-current.json','utf8')),root=current.evidence;
 const read=f=>JSON.parse(fs.readFileSync(path.join(root,f),'utf8')),run=read('resultado.json');
 check(run.deletionApplied===true&&run.replacementIndexInvalidationProven===true,'LIVE_MUTATIONS_NOT_APPLIED');
 const recovery=JSON.parse(fs.readFileSync('.tmp/cierre433/postborrado10077-current.json','utf8'));
 check(recovery.runId===run.runId,'RECOVERY_RUN_CHANGED');
 const summary=JSON.parse(fs.readFileSync(path.join(recovery.evidence,'resumen.json'),'utf8'));
 check(summary.status==='passed'&&!summary.sourceMutationsRepeated&&!summary.replacementExecuted&&!summary.deletionExecuted,'POSTDELETE_VERIFICATION_NOT_PASSED');
 const before=read('Indexador/before/resultado.json'),replaced=read('Indexador/after-replacement/resultado.json'),end=JSON.parse(fs.readFileSync(path.join(recovery.evidence,'resultado.json'),'utf8'));
 const fixture=JSON.parse(fs.readFileSync('Tools/e2e-agent/fixtures/scrum-433-invalidacion-10077.inputs.json','utf8'));
 const queries=[
  'SELECT ID,DISC,IDEX,PAG,ENLASE FROM CORRESPO WHERE ID=10077',
  'SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL,ESTADO_ELIMINA_PRODUCION_DOCUMENTAL FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=23367',
  'SELECT id,context_status,inventory_complete,documents_found,documents_ready,context_version FROM ra_contex_solic_context_index WHERE id=44',
  'SELECT id,context_id,id_documento,gabinete,extraction_status,source_version,extraction_ref,fragment_count,metadata_json FROM ra_contex_solic_document_index WHERE id=72 AND context_id=44',
  'SELECT id,fragment_id,page_number,extraction_ref FROM ra_contex_solic_document_fragment WHERE document_context_id=72',
  'SELECT id,status,revision,content_version,dedupe_key,last_error_code FROM ra_docproc_storage_intent WHERE id=33',
  'SELECT id,status,error_code FROM ra_ocr_job WHERE id=156',
  'SELECT id,ocr_job_id,page_number,chunk_index,CHAR_LENGTH(chunk_text) AS characters,chunk_hash FROM ra_ocr_text_chunk WHERE ocr_job_id=156 ORDER BY chunk_index,id',
  "SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key='"+fixture.scopeHash+"' ORDER BY id",
  "SELECT id,event_status,retry_count,next_attempt_at,error_code FROM ra_contex_solic_document_event WHERE context_id=44 AND event_type='solicitud-reconcile' ORDER BY id",
  "SELECT Id_log_docuarchi AS audit_id,id_tran,GABINETE,desc_op,MODULO_REGISTRO,DATE_TRANS,HORA_REGISTRO FROM logdocuarchi WHERE id_tran=10077 AND UPPER(GABINETE)='CORRESPO' ORDER BY Id_log_docuarchi",
  "SELECT gabinete,ruta_gabi FROM system1rut WHERE UPPER(gabinete)='CORRESPO' AND tipo_rut=1 AND est_rut=1 ORDER BY orden_rut,IDRUT LIMIT 2"
 ];
 const config=parseJsonc(fs.readFileSync('../DocuArchi.Api/appsettings.Production.json','utf8'));
 const rows=leerSql(config.ConnectionStrings.MySqlConnection_DA,queries),ctx=rows[2][0],doc=rows[3][0];
 check(rows[0].length===0,'SOURCE_DOCUMENT_STILL_EXISTS');
 check(ctx&&Number(ctx.id)===44&&ctx.context_status===end.output.ContextStatus&&Number(ctx.context_version)===end.output.ContextVersion&&Number(ctx.documents_ready)===0,'CONTEXT_SQL_MISMATCH');
 check(doc&&doc.extraction_status==='stale'&&doc.source_version===null&&doc.extraction_ref===null&&Number(doc.fragment_count)===0&&!JSON.parse(doc.metadata_json).Linked&&rows[4].length===0,'INDEX_REFERENCE_NOT_WITHDRAWN');
 check(rows[5][0].status==='obsolete'&&rows[6][0].status==='ready'&&rows[7].length===1&&Number(rows[7][0].characters)===173&&Number(rows[7][0].page_number)===1,'HISTORICAL_EXTRACTION_NOT_PRESERVED');
 const checkpoint=rows[8].find(c=>JSON.parse(c.cursor_json).Cursor===Number(ctx.context_version));check(checkpoint,'CHECKPOINT_NOT_CURRENT');
 check(before.references.length===1&&before.references[0].FragmentId===fixture.oldFragmentId&&replaced.references.length===0&&end.references.length===0&&end.realBackgroundReconcilerInvoked&&end.reservationsProcessed>0,'DRIVER_EVIDENCE_MISMATCH');
 check(run.cleanup.ownedHostStopped&&!run.cleanup.unrestoredMutation,'CLEANUP_NOT_VERIFIED');
 check(rows[11].length===1,'STORAGE_ROUTE_CHANGED');const folder=path.win32.resolve(rows[11][0].ruta_gabi,'CORRESPO2','00120');
 check(!fs.existsSync(path.win32.join(folder,'DIG00010077.pdf'))&&!fs.existsSync(path.win32.join(folder,'FXL00010077.xml')),'DELETED_ORIGINALS_STILL_PRESENT');
 const originals=read('originales-antes.json');for(const file of originals.otherFiles)check(sha(fs.readFileSync(path.win32.join(folder,file.name)))===file.sha256,'UNRELATED_FILE_CHANGED');
 for(const [file,expected]of [['original.pdf',fixture.originalFiles.find(f=>f.name.endsWith('.pdf')).sha256],['original.xml',fixture.originalFiles.find(f=>f.name.endsWith('.xml')).sha256]])check(sha(fs.readFileSync(path.join(current.owned,'backup',file)))===expected,'PRIVATE_BACKUP_CHANGED');
 const auditBefore=read('tablas-antes.json').queries[5].rows.map(a=>Number(a.audit_id));const newAudits=rows[10].filter(a=>!auditBefore.includes(Number(a.audit_id)));check(newAudits.length>=2,'MUTATION_AUDIT_MISSING');
 const publicQueries=queries.slice(0,-1).map((query,i)=>({query,rows:rows[i]}));
 const result={status:'passed',recordedAtUtc:new Date().toISOString(),runId:run.runId,readOnly:true,initialVerificationStatus:run.status,correctedVerificationEvidence:recovery.evidence,contextId:44,documentId:10077,associationId:72,intentId:33,oldOcrJobId:156,oldOcrCharacters:173,oldOcrPages:[1],oldFragmentId:fixture.oldFragmentId,contextStatus:ctx.context_status,contextVersion:Number(ctx.context_version),linked:false,currentFragments:0,sourcePdfAndXmlAbsent:true,privateBackupHashesVerified:true,otherFilesUnchanged:true,newAudits,checkpointRevision:Number(checkpoint.revision),checkpointCursor:JSON.parse(checkpoint.cursor_json).Cursor,actualWorkerReservations:end.reservationsProcessed,queries:publicQueries};
 fs.writeFileSync(path.join(root,'verificacion-sql-independiente.json'),JSON.stringify(result,null,2)+'\n');
 fs.writeFileSync('Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/Sql/consulta-invalidacion-CORRESPO-10077.sql','-- Solo lectura. Ejecucion real '+run.runId+'.\n-- La extraccion OCR historica permanece; el indice ya no la referencia.\n'+queries.slice(0,-1).join(';\n\n')+';\n');
 console.log(JSON.stringify({status:'passed',contextId:44,state:ctx.context_status,revision:ctx.context_version,indexedFragments:0,historicalOcrCharacters:173,auditIds:newAudits.map(a=>a.audit_id)}));
}catch(error){console.error(JSON.stringify({code:error.diagnostico?'SQL_READ_FAILED':/^[A-Z0-9_]+$/.test(error.message)?error.message:'VERIFICATION_FAILED',diagnostic:error.diagnostico??null}));process.exitCode=1;}
