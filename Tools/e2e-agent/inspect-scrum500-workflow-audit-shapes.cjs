'use strict';
const C=require('./src/scrum500RealSupport.cjs');
try{
 const name='191-formas-payload-auditoria-workflow-solo-lectura.json';
 C.ensure(!C.fs.existsSync(C.path.join(C.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const queried=C.readSql([
  "SELECT id_tran AS AuditId,CAMPOS FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=26393 ORDER BY id_tran DESC LIMIT 10",
  "SELECT Id_log_docuarchi AS AuditId,CAMPOS FROM logdocuarchi WHERE id_tran=19263 AND LOWER(GABINETE)='contabil' ORDER BY Id_log_docuarchi DESC LIMIT 10"
 ]);
 const summaries=queried.map((set,index)=>({table:index===0?'ra_log_inventario':'logdocuarchi',rows:set.rows.map(row=>{
  let value;try{value=JSON.parse(row.CAMPOS);}catch{return {auditId:row.AuditId,payloadType:'invalid_json',matchesWorkflowCase:false};}
  const type=value===null?'null':Array.isArray(value)?'array':typeof value;
  return {auditId:row.AuditId,payloadType:type,matchesWorkflowCase:type==='object'&&value.IdDocumento===19263&&value.IdRegistroProduccionDocumental===26393&&value.UsuarioId===32&&value.Contexto==='WORKFLOW'};
 })}));
 const evidence=C.writeEvidence(name,{phase:'read_only_audit_payload_shape_diagnosis',summaries,rawPayloadsPersisted:false,secondPatchSent:false});
 process.stdout.write(JSON.stringify({summaries,evidence,readOnly:true})+'\n');
}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'AUDIT_SHAPE_INSPECTION_FAILED',readOnly:true})+'\n');process.exitCode=1;}
