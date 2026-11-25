'use strict';
const C=require('./src/scrum500RealWorkflowCase.cjs');
let phase='execution_evidence';
try{
 const execution=C.jsonc(C.path.join(C.evidence,'184-e2e-real-workflow-19263-expediente-resultado.json'));
 C.ensure(execution.verdict==='PASS'&&execution.http.statusCode===200,'REAL_EXPEDIENTE_PATCH_NOT_VERIFIED');
 phase='independent_sql_xml_snapshot';
 const current=C.snapshot(),before=execution.before,target=before.targetRules[0];
 C.ensure(current.workflow.blockers.length===0,'WORKFLOW_CONTEXT_CHANGED_AFTER_PATCH');
 C.ensure(current.document.ID_AREA===target.IdArea&&current.document.ID_SERIE===target.IdSerie&&current.document.NOMBRESERIE===target.NombreSerie&&current.document.ID_SUB_SERIE===target.IdSubSerie&&current.document.NOMBRESUBSERIE===target.NombreSubSerie&&current.inventory.ID_AREA_DEPARTAMENTO===target.IdArea&&current.inventory.NOMBRE_AREA_DEPARTAMENTO===target.NombreArea&&current.inventory.ID_SERIE_DOCUMENTO===target.IdSerie&&current.inventory.SERIE_DOCUMENTO===target.NombreSerie&&current.inventory.ID_SUBSERIE_DOCUMENTO===target.IdSubSerie&&current.inventory.SUBSERIE_DOCUMENTO===target.NombreSubSerie,'CLASSIFICATION_NOT_PERSISTED');
 C.ensure(current.document.TIPODOCUMENTO===target.DescripcionTipologia&&current.inventory.DESCRIPCION_TIPO_DOCUMENTO===target.DescripcionTipologia,'TYPOLOGY_DESCRIPTION_NOT_PERSISTED');
 C.ensure(current.document.ID_TIPODOCUMENTO===target.IdTipologia&&current.inventory.ID_TIPO_DOCUMENTO===target.IdTipologia,'TYPOLOGY_NOT_PERSISTED');
 C.ensure(current.documentOtherFields.sha256===before.documentOtherFields.sha256&&current.inventoryOtherFields.sha256===before.inventoryOtherFields.sha256,'OTHER_SQL_FIELDS_CHANGED');
 C.ensure(current.indices.length===before.indices.length&&current.indices.every(i=>{
  const old=before.indices.find(x=>x.id===i.id);return old&&i.otherFields.sha256===old.otherFields.sha256&&i.typology===target.DescripcionTipologia;
 }),'EXISTING_INDEX_CHANGED_OUTSIDE_TYPOLOGY');
 C.ensure(current.expedientes.length===before.expedientes.length&&current.expedientes.every(e=>{
  const old=before.expedientes.find(x=>x.id===e.id);return old&&e.allFields.sha256===old.allFields.sha256&&e.pathHash===old.pathHash&&(!e.appliesXml||(e.xml.targetMatches===1&&e.xml.targetTypologyText===target.DescripcionTipologia&&e.xml.documentNodeCount===old.xml.documentNodeCount&&e.xml.allOtherXmlNodesDigest===old.xml.allOtherXmlNodesDigest));
 }),'EXISTING_XML_OR_EXPEDIENTE_NOT_PRESERVED');
 phase='audit_query';
 const auditRows=C.readSql([
  "SELECT id_tran,ID_USER,ID_REGISTRO_PRODUCCION,MODULO_REGISTRO,CAMPOS FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=26393 AND MODULO_REGISTRO='WORKFLOW' AND ID_USER=32 AND CAMPOS IS NOT NULL ORDER BY id_tran DESC LIMIT 10",
  "SELECT Id_log_docuarchi,id_tran,GABINETE,RADICADO,MODULO_REGISTRO,ID_TAREA_WF,ID_RUTA_WF,CAMPOS FROM logdocuarchi WHERE id_tran=19263 AND LOWER(GABINETE)='contabil' AND MODULO_REGISTRO='WORKFLOW' AND ID_TAREA_WF=1149 AND ID_RUTA_WF=9 AND CAMPOS IS NOT NULL ORDER BY Id_log_docuarchi DESC LIMIT 10"
 ]);
 phase='audit_payload_matching';
 const match=rows=>rows.flatMap(row=>{let detail;try{detail=JSON.parse(row.CAMPOS);}catch{return [];}
  if(detail===null||typeof detail!=='object'||Array.isArray(detail))return [];
  if(detail.IdDocumento!==19263||detail.IdRegistroProduccionDocumental!==26393||detail.UsuarioId!==32||detail.Contexto!=='WORKFLOW'||detail.IdRegla!==target.IdRegla||detail.Anterior?.Gabinete?.IdTipologiaDocumental!==45||detail.Anterior?.Inventario?.IdTipologiaDocumental!==45||detail.Nuevo?.Gabinete?.IdTipologiaDocumental!==target.IdTipologia||detail.Nuevo?.Inventario?.IdTipologiaDocumental!==target.IdTipologia)return [];
  return [{row,detail}];
 });
 const inventory=match(auditRows[0].rows),document=match(auditRows[1].rows);
 C.ensure(inventory.length===1&&document.length===1,'AUDIT_OPERATION_NOT_UNIQUE');
 const first=inventory[0],second=document[0];
 C.ensure(first.row.CAMPOS===second.row.CAMPOS&&first.detail.IdOperacion===second.detail.IdOperacion&&first.detail.CambiaXml===true,'AUDIT_PAYLOAD_OR_XML_APPLICABILITY_DIFFERS');
 C.ensure(first.row.ID_USER===32&&first.row.ID_REGISTRO_PRODUCCION===26393&&second.row.id_tran===19263&&second.row.GABINETE.toUpperCase()==='CONTABIL'&&second.row.RADICADO==='2600496700167'&&first.row.MODULO_REGISTRO==='WORKFLOW'&&second.row.MODULO_REGISTRO==='WORKFLOW'&&second.row.ID_TAREA_WF===1149&&second.row.ID_RUTA_WF===9,'AUDIT_CONTEXT_DIFFERS');
 C.ensure(first.detail.Anterior.Indices.length===before.indices.length&&first.detail.Anterior.Indices.some(i=>i.IdIndice===7986&&i.IdExpediente===575&&i.TipologiaDocumental==='Cuenta De Cobro')&&first.detail.Nuevo.TipologiaIndice===target.DescripcionTipologia,'AUDIT_INDEX_PAYLOAD_DIFFERS');
 phase='exact_operation_audit_count';
 const operationId=first.detail.IdOperacion;
 C.ensure(typeof operationId==='string'&&/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(operationId),'AUDIT_OPERATION_ID_INVALID');
 const pattern='%"IdOperacion":"'+operationId+'"%';
 const operationCounts=C.readSql([
  "SELECT COUNT(*) AS total FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=26393 AND CAMPOS LIKE '"+pattern+"'",
  "SELECT COUNT(*) AS total FROM logdocuarchi WHERE id_tran=19263 AND LOWER(GABINETE)='contabil' AND CAMPOS LIKE '"+pattern+"'"
 ]).map(set=>Number(set.rows[0].total));
 C.ensure(operationCounts[0]===1&&operationCounts[1]===1&&current.inventoryAudits>=before.inventoryAudits+1&&current.documentAudits>=before.documentAudits+1,'AUDIT_OPERATION_COUNT_DIFFERS');
 phase='http_log_correlation';
 const requestId=execution.http.body.meta.RequestId;
 const log=C.fs.readFileSync(C.path.join(C.scratch,'api.stdout.log'),'utf8');
 const line=log.split(/\r?\n/).find(value=>value.includes('tipologias.actualizacion requestId='+requestId+' '));
 const parsed=line?.match(/requestId=([A-Za-z0-9._:\-]+) stage=(\w+) operation=(\w+) metaStatus=(\w+) durationMs=(\d+) usuarioId=(\d+) cambioAplicado=(true|false)/i);
 C.ensure(parsed&&parsed[1]===requestId&&parsed[2]==='persistence'&&parsed[4]==='ok'&&Number(parsed[6])===32&&parsed[7].toLowerCase()==='true','HTTP_LOG_CORRELATION_MISSING');
 phase='storage_source_verification';
 const checkpoint=C.jsonc(C.path.join(C.evidence,'151-checkpoint-preflight-caso-real-ra.json'));
 for(const source of checkpoint.storageUnchanged){C.ensure(C.hash(C.path.resolve(C.root,source.path))===source.sha256,'STORAGE_SOURCE_CHANGED');if(source.path.startsWith('../DocuArchi.Api/'))C.ensure(C.hash(C.path.join(C.checkout().executionRoot,source.path.replace('../DocuArchi.Api/','')))===source.sha256,'API_STORAGE_SOURCE_CHANGED');}
 phase='report_artifact_hashes';
 const record={caseId:'REAL-WF-EXP-01',phase:'independent_sql_xml_audit_verification',verdict:'PASS',realDatabase:true,readOnly:true,operationId:first.detail.IdOperacion,
  audits:{inventoryAuditId:first.row.id_tran,documentAuditId:second.row.Id_log_docuarchi,payloadsExactlyMatch:true,beforeTypologyId:45,afterTypologyId:target.IdTipologia,ruleId:target.IdRegla,changesXml:true,oldIndexVerified:true,taskId:second.row.ID_TAREA_WF,routeId:second.row.ID_RUTA_WF,exactOperationInventoryRows:operationCounts[0],exactOperationDocumentRows:operationCounts[1],documentAuditRowsSinceInitialPostRead:current.documentAudits-execution.after.documentAudits},
  current,xmlOtherDocumentsPreserved:current.expedientes.find(e=>e.id===575).xml.documentNodeCount-1,
  wholeXmlTreeComparedExceptTargetTypology:true,rawXmlContentPersisted:false,absoluteXmlPathsPublished:false,
  logCorrelation:{requestId:parsed[1],stage:parsed[2],operation:parsed[3],metaStatus:parsed[4],durationMs:Number(parsed[5]),userId:Number(parsed[6])},
  storageSourcesUnchanged:checkpoint.storageUnchanged.length,sourceCheckpointSha256:C.assertProductSources(),
  artifacts:[C.jsonc(C.path.join(C.scratch,'preflight-ready.json')).name,'182-host-real-workflow-arranque.json','183-login-real-workflow-19263-expediente.json','184-e2e-real-workflow-19263-expediente-resultado.json'].map(name=>({path:name,sha256:C.hash(C.path.join(C.evidence,name))})),
  runnerSources:['Tools/e2e-agent/src/scrum500RealSupport.cjs','Tools/e2e-agent/src/scrum500RealExpedienteCase.cjs','Tools/e2e-agent/src/scrum500RealWorkflowCase.cjs','Tools/e2e-agent/src/scrum500XmlEvidence.py','Tools/e2e-agent/preflight-scrum500-real-workflow-63.cjs','Tools/e2e-agent/run-scrum500-real-workflow-expediente.cjs','Tools/e2e-agent/verify-scrum500-real-workflow-expediente.cjs'].map(name=>({path:name,sha256:C.hash(C.path.join(C.root,name))})),
  secondPatchSent:false,fullWorkflowE2EAccepted:false};
 phase='verification_evidence_write';
 const file=C.writeEvidence('185-e2e-real-workflow-19263-expediente-verificacion.json',record);
 process.stdout.write(JSON.stringify({verdict:'PASS',inventoryAuditId:record.audits.inventoryAuditId,documentAuditId:record.audits.documentAuditId,operationId:record.operationId,xmlDocuments:record.current.expedientes.find(e=>e.id===575).xml.documentNodeCount,otherXmlDocumentsPreserved:record.xmlOtherDocumentsPreserved,nonClassificationDocumentFields:current.documentOtherFields.fieldCount,nonClassificationInventoryFields:current.inventoryOtherFields.fieldCount,logCorrelated:true,evidence:file})+'\n');
}catch(error){
 const errorType=['Error','TypeError','SyntaxError','RangeError'].includes(error.name)?error.name:'Error';
 const fileCode=['ENOENT','EACCES','EEXIST'].includes(error.code)?error.code:undefined;
 const failure={status:'verification_failed',phase,code:error.safeCode||'REAL_EXPEDIENTE_VERIFICATION_FAILED',errorType,fileCode,readOnly:true,secondPatchSent:false};
 const failurePath=C.path.join(C.evidence,'190-incidencia-verificador-workflow-solo-lectura.json');
 if(!C.fs.existsSync(failurePath))C.writeEvidence('190-incidencia-verificador-workflow-solo-lectura.json',{...failure,verifierSha256:C.hash(__filename)});
 process.stdout.write(JSON.stringify(failure)+'\n');process.exitCode=1;
}
