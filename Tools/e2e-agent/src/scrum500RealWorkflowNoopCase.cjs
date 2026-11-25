'use strict';
const W=require('./scrum500RealWorkflowCase.cjs');
const crypto=require('node:crypto');
const scratch=W.path.join(W.root,'.tmp/scrum500-real-workflow-noop-19263');
const request={method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/19263',body:{Contexto:'WORKFLOW',NombreGabinete:'CONTABIL',IdTareaWf:1149,IdRutaWf:9,Radicado:'2600496700167',IdTipologiaDocumental:44}};
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function changeAudits(){
 const results=W.readSql([
  "SELECT id_tran AS AuditId,MODULO_REGISTRO,ID_USER,CAMPOS FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=26393 AND desc_op='Actualización de tipología documental' ORDER BY id_tran",
  "SELECT Id_log_docuarchi AS AuditId,MODULO_REGISTRO,ID_TAREA_WF,ID_RUTA_WF,CAMPOS FROM logdocuarchi WHERE id_tran=19263 AND LOWER(GABINETE)='contabil' AND desc_op='Actualización de tipología documental' ORDER BY Id_log_docuarchi"
 ]);
 return results.map((set,index)=>({table:index===0?'ra_log_inventario':'logdocuarchi',rows:set.rows.map(row=>({id:row.AuditId,sha256:crypto.createHash('sha256').update(JSON.stringify(row)).digest('hex')}))}));
}
function snapshot(){return {...W.snapshot(),typologyChangeAudits:changeAudits()};}
function validateBefore(s){
 W.ensure(s.workflow.blockers.length===0,'NOOP_WORKFLOW_CONTEXT_NOT_READY');
 const d=s.document,i=s.inventory,t=s.targetRules[0];
 W.ensure(d.ID===19263&&d.ENLASE==='2600496700167'&&d.ID_INVENTARIO_DOCUMENTAL===26393&&i.ID_REGISTRO_PRODUCION_DOCUMENTAL===26393&&i.ID_DOCUMENTO_DOCUARCHI_ALMACEN===19263&&i.NOMBRE_GABINETE?.toUpperCase()==='CONTABIL','NOOP_DOCUMENT_IDENTITY_CHANGED');
 W.ensure(t?.IdTipologia===44&&d.ID_TIPODOCUMENTO===44&&i.ID_TIPO_DOCUMENTO===44&&d.TIPODOCUMENTO===t.DescripcionTipologia&&i.DESCRIPCION_TIPO_DOCUMENTO===t.DescripcionTipologia,'NOOP_TYPOLOGY_IS_NOT_FACTURA');
 W.ensure(d.ID_AREA===t.IdArea&&d.ID_SERIE===t.IdSerie&&d.NOMBRESERIE===t.NombreSerie&&d.ID_SUB_SERIE===t.IdSubSerie&&d.NOMBRESUBSERIE===t.NombreSubSerie&&i.ID_AREA_DEPARTAMENTO===t.IdArea&&i.NOMBRE_AREA_DEPARTAMENTO===t.NombreArea&&i.ID_SERIE_DOCUMENTO===t.IdSerie&&i.SERIE_DOCUMENTO===t.NombreSerie&&i.ID_SUBSERIE_DOCUMENTO===t.IdSubSerie&&i.SUBSERIE_DOCUMENTO===t.NombreSubSerie,'NOOP_COMPLETE_CLASSIFICATION_DIFFERS');
 W.ensure(d.ID_EXPEDIENTE===575&&i.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===575&&d.ESTADO_FIRMA_DIGITAL===0&&i.ESTADO_FIRMA_DIGITAL===0&&s.signatureRecords===0&&s.versionRecords===0&&i.ESTADO_ELIMINA_PRODUCION_DOCUMENTAL===0&&i.ESTADO_ELIMINA_ERROR_ALMACENAMIENTO===0,'NOOP_RESTRICTIONS_CHANGED');
 W.ensure(s.indices.length===1&&s.indices[0].id===7986&&s.indices[0].inventoryId===26393&&s.indices[0].expedienteId===575&&s.indices[0].typology==='Factura','NOOP_INDEX_CHANGED');
 W.ensure(s.expedientes.length===1&&s.expedientes[0].id===575&&s.expedientes[0].state===1&&s.expedientes[0].appliesXml&&s.expedientes[0].xml?.targetMatches===1&&s.expedientes[0].xml.targetTypologyValid&&s.expedientes[0].xml.targetTypologyText==='Factura'&&s.expedientes[0].xml.documentNodeCount===700,'NOOP_XML_OR_EXPEDIENTE_CHANGED');
 W.ensure(s.typologyChangeAudits.length===2&&s.typologyChangeAudits.every(set=>set.rows.length>0),'NOOP_AUDIT_BASELINE_MISSING');
}
function compare(before,after){
 return {
  documentCompletelyUnchanged:!!after&&same(before.document,after.document)&&same(before.documentOtherFields,after.documentOtherFields),
  inventoryCompletelyUnchanged:!!after&&same(before.inventory,after.inventory)&&same(before.inventoryOtherFields,after.inventoryOtherFields),
  indicesCompletelyUnchanged:!!after&&same(before.indices,after.indices),
  expedienteAndXmlBytesUnchanged:!!after&&same(before.expedientes,after.expedientes),
  signatureAndVersionCountsUnchanged:!!after&&before.signatureRecords===after.signatureRecords&&before.versionRecords===after.versionRecords,
  noTypologyChangeAuditsAddedOrModified:!!after&&same(before.typologyChangeAudits,after.typologyChangeAudits)
 };
}
function readPin(){
 const pinFile=W.path.join(scratch,'preflight-ready.json');
 W.ensure(W.fs.existsSync(pinFile),'NOOP_PREFLIGHT_NOT_READY');
 const pin=W.jsonc(pinFile);
 W.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&W.hash(W.path.join(W.evidence,pin.name))===pin.sha256,'NOOP_PREFLIGHT_PIN_INVALID');
 const data=W.jsonc(W.path.join(W.evidence,pin.name));
 W.ensure(data.status==='ready'&&data.caseId==='REAL-WF-02','NOOP_PREFLIGHT_NOT_READY');
 return data;
}
function storageUnchanged(){
 const checkpoint=W.jsonc(W.path.join(W.evidence,'151-checkpoint-preflight-caso-real-ra.json'));
 for(const item of checkpoint.storageUnchanged){
  W.ensure(W.hash(W.path.resolve(W.root,item.path))===item.sha256,'STORAGE_SOURCE_CHANGED');
  if(item.path.startsWith('../DocuArchi.Api/'))W.ensure(W.hash(W.path.join(W.checkout().executionRoot,item.path.replace('../DocuArchi.Api/','')))===item.sha256,'API_STORAGE_SOURCE_CHANGED');
 }
 return checkpoint.storageUnchanged.length;
}
module.exports={...W,scratch,request,snapshot,validateBefore,compare,readPin,storageUnchanged};
