'use strict';
// Comprobación independiente y solo lectura del único PATCH real del caso 16281.
const S=require('./src/scrum500RealSupport.cjs');
try{
 const execution=S.jsonc(S.path.join(S.evidence,'157-e2e-real-ra-16281-resultado.json'));
 S.ensure(execution.verdict==='PASS'&&execution.http.statusCode===200,'REAL_PATCH_NOT_VERIFIED');
 const queries=[
  "SELECT id_tran,ID_USER,ID_REGISTRO_PRODUCCION,MODULO_REGISTRO,desc_op,CAMPOS FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=23411 ORDER BY id_tran DESC LIMIT 10",
  "SELECT Id_log_docuarchi,id_tran,GABINETE,RADICADO,MODULO_REGISTRO,desc_op,CAMPOS FROM logdocuarchi WHERE id_tran=16281 AND LOWER(GABINETE)='contabil' ORDER BY Id_log_docuarchi DESC LIMIT 10",
  "SELECT ID,ENLASE,ID_AREA,ID_SERIE,NOMBRESERIE,ID_SUB_SERIE,NOMBRESUBSERIE,ID_TIPODOCUMENTO,TIPODOCUMENTO,ID_INVENTARIO_DOCUMENTAL,ID_EXPEDIENTE,ESTADO_FIRMA_DIGITAL,ID_REGISTRO_VERSION,ID_VERSION_DOC FROM Contabil WHERE ID=16281",
  "SELECT COUNT(*) AS total FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME)='contabil' AND UPPER(COLUMN_NAME)='NOMBREAREA'",
  "SELECT Usuario_Radicador_id_usuario,UTIL_RA_UPDATE_TIPOLOGIA FROM perfilar_usuario_radicador WHERE Usuario_Radicador_id_usuario=27 LIMIT 3"
 ];
 const raw=S.readSql(queries);
 const matching=rows=>rows.flatMap(row=>{
  let detail;try{detail=JSON.parse(row.CAMPOS);}catch{return [];}
  if(detail.IdDocumento!==16281||detail.IdRegistroProduccionDocumental!==23411||detail.Contexto!=='RADICACION'||detail.UsuarioId!==141||detail.IdRegla!==111)return [];
  if(detail.Anterior?.Gabinete?.IdTipologiaDocumental!==46||detail.Anterior?.Inventario?.IdTipologiaDocumental!==46||detail.Nuevo?.Gabinete?.IdTipologiaDocumental!==44||detail.Nuevo?.Inventario?.IdTipologiaDocumental!==44)return [];
  return [{row,detail}];
 });
 const inventory=matching(raw[0].rows),document=matching(raw[1].rows);
 S.ensure(inventory.length===1&&document.length===1,'EXACT_AUDIT_OPERATION_NOT_UNIQUE');
 const first=inventory[0],second=document[0];
 S.ensure(first.row.CAMPOS===second.row.CAMPOS&&first.detail.IdOperacion===second.detail.IdOperacion&&first.detail.CambiaXml===false,'AUDIT_CONTENT_DIFFERS');
 S.ensure(first.row.ID_USER===141&&first.row.ID_REGISTRO_PRODUCCION===23411&&second.row.id_tran===16281&&second.row.GABINETE.toUpperCase()==='CONTABIL'&&second.row.RADICADO==='2600496700166','AUDIT_CONTEXT_DIFFERS');
 S.ensure(first.row.MODULO_REGISTRO==='RADICACION'&&second.row.MODULO_REGISTRO==='RADICACION','AUDIT_MODULE_DIFFERS');
 S.ensure(raw[2].rows.length===1,'DOCUMENT_NOT_UNIQUE');
 const current=raw[2].rows[0];
 const old=S.jsonc(S.path.join(S.evidence,'142-preflight-real-ra-16281-readonly.json')).results.find(x=>x.label==='documento_16281').rows[0];
 const unchanged=Object.keys(old).filter(key=>!['ID_TIPODOCUMENTO','TIPODOCUMENTO'].includes(key));
 S.ensure(unchanged.every(key=>current[key]===old[key]),'UNRELATED_DOCUMENT_FIELD_CHANGED');
 S.ensure(Number(raw[3].rows[0].total)===0,'NOMBREAREA_COLUMN_CREATED');
 const flagsBefore=S.jsonc(S.path.join(S.evidence,'154-revalidacion-permiso-activado-ra-16281.json')).results.find(x=>x.label==='permiso_rad27').rows.map(x=>x.UTIL_RA_UPDATE_TIPOLOGIA).sort();
 S.ensure(JSON.stringify(flagsBefore)===JSON.stringify(raw[4].rows.map(x=>x.UTIL_RA_UPDATE_TIPOLOGIA).sort()),'PERMISSION_FLAGS_CHANGED_DURING_CASE');
 const requestId=execution.http.body.meta.RequestId;
 const logFile=S.path.join(S.scratch,'api.stdout.log');
 const log=S.fs.existsSync(logFile)?S.fs.readFileSync(logFile,'utf8'):'';
 const line=log.split(/\r?\n/).find(value=>value.includes('tipologias.actualizacion requestId='+requestId+' '));
 const parsed=line?.match(/requestId=([A-Za-z0-9._:\-]+) stage=(\w+) operation=(\w+) metaStatus=(\w+) durationMs=(\d+) usuarioId=(\d+) cambioAplicado=(true|false)/i);
 S.ensure(parsed&&parsed[1]===requestId&&parsed[2]==='persistence'&&parsed[4]==='ok'&&Number(parsed[6])===141&&parsed[7].toLowerCase()==='true','PUBLIC_RESPONSE_LOG_CORRELATION_MISSING');
 const checkpoint=S.jsonc(S.path.join(S.evidence,'151-checkpoint-preflight-caso-real-ra.json'));
 for(const entry of checkpoint.storageUnchanged){S.ensure(S.hash(S.path.resolve(S.root,entry.path))===entry.sha256,'STORAGE_SOURCE_CHANGED');if(entry.path.startsWith('../DocuArchi.Api/'))S.ensure(S.hash(S.path.join(S.checkout().executionRoot,entry.path.replace('../DocuArchi.Api/','')))===entry.sha256,'API_WORKTREE_STORAGE_CHANGED');}
 const record={phase:'independent_post_request_verification',verdict:'PASS',realDatabase:true,readOnly:true,operationId:first.detail.IdOperacion,
  audits:{inventoryAuditId:first.row.id_tran,documentAuditId:second.row.Id_log_docuarchi,exactPayloadMatches:true,ruleId:111,userId:141,context:'RADICACION',beforeTypologyId:46,afterTypologyId:44,changesXml:false},
  document:current,unchangedFields:unchanged,noColumnAdded:true,permissionFlagsUnchanged:true,
  logCorrelation:{requestId:parsed[1],stage:parsed[2],operation:parsed[3],metaStatus:parsed[4],durationMs:Number(parsed[5]),usuarioId:Number(parsed[6]),cambioAplicado:true},
  storageSourceHashesUnchanged:checkpoint.storageUnchanged.length,sourceCheckpointSha256:S.assertProductSources(),
  artifacts:['155-host-real-scrum500-arranque.json','156-login-real-ra-resultado.json','157-e2e-real-ra-16281-resultado.json'].map(name=>({path:name,sha256:S.hash(S.path.join(S.evidence,name))})),
  runnerSources:['Tools/e2e-agent/src/scrum500RealSupport.cjs','Tools/e2e-agent/run-scrum500-real-ra.cjs','Tools/e2e-agent/verify-scrum500-real-ra.cjs'].map(name=>({path:name,sha256:S.hash(S.path.join(S.root,name))})),
  remainingRealCases:['RADICACION no-op/rejections/withdrawal where selected and supervised','WORKFLOW real cases'],fullScrumE2EAccepted:false};
 const file=S.writeEvidence('158-e2e-real-ra-16281-verificacion-independiente.json',record);
 process.stdout.write(JSON.stringify({verdict:record.verdict,operationId:record.operationId,inventoryAuditId:record.audits.inventoryAuditId,documentAuditId:record.audits.documentAuditId,logCorrelated:true,unchangedDocumentFields:unchanged.length,storageSourcesUnchanged:record.storageSourceHashesUnchanged,evidence:file})+'\n');
}catch(error){process.stdout.write(JSON.stringify({status:'verification_failed',code:error.safeCode||'REAL_CASE_VERIFICATION_FAILED',readOnly:true})+'\n');process.exitCode=1;}
