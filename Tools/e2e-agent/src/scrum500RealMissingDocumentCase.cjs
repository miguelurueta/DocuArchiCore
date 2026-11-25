'use strict';
const R=require('./scrum500RealRadicacionNoopCase.cjs');
const scratch=R.path.join(R.root,'.tmp/scrum500-real-document-missing-1000000000');
const documentId=1000000000;
const request={method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/'+documentId,body:{Contexto:'RADICACION',NombreGabinete:'CONTABIL',Radicado:'2600496700166',Tipo:'entrante',IdTipologiaDocumental:44}};
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function missingTargetState(){
 const rows=R.readSql([
  "SELECT COUNT(*) AS total FROM Contabil WHERE ID=1000000000",
  "SELECT COUNT(*) AS total FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=1000000000 OR (ID_DOCUMENTO_DOCUARCHI_ALMACEN=1000000000 AND LOWER(NOMBRE_GABINETE)='contabil')",
  "SELECT COUNT(*) AS total FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=1000000000 OR registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL IN (SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=1000000000 AND LOWER(NOMBRE_GABINETE)='contabil')",
  "SELECT COUNT(*) AS total FROM expediente_archivo WHERE ID_EXPEDIENTE IN (SELECT EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=1000000000 AND LOWER(NOMBRE_GABINETE)='contabil') OR ID_EXPEDIENTE IN (SELECT expediente_archivo_ID_EXPEDIENTE FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=1000000000 OR registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL IN (SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=1000000000 AND LOWER(NOMBRE_GABINETE)='contabil'))",
  "SELECT COUNT(*) AS total FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=1000000000 AND desc_op='Actualización de tipología documental'",
  "SELECT COUNT(*) AS total FROM logdocuarchi WHERE id_tran=1000000000 AND LOWER(GABINETE)='contabil' AND desc_op='Actualización de tipología documental'"
 ]);
 const keys=['documents','inventories','indices','relatedExpedientes','inventoryTypologyChangeAudits','documentTypologyChangeAudits'];
 return {documentId,cabinet:'CONTABIL',counts:Object.fromEntries(keys.map((key,index)=>[key,Number(rows[index].rows[0].total)]))};
}
function snapshot(){return {...R.snapshot(),missingTarget:missingTargetState()};}
function validateBefore(s){
 R.validateBefore(s);
 R.ensure(s.missingTarget.documentId===documentId&&Object.values(s.missingTarget.counts).every(count=>count===0),'MISSING_DOCUMENT_CANDIDATE_HAS_EXISTING_RECORDS');
}
function compare(before,after){
 const perms=rows=>rows.map(row=>[row.IdRadicador,row.UTIL_RA_UPDATE_TIPOLOGIA]).sort((a,b)=>a[0]-b[0]||a[1]-b[1]);
 return {...R.compare(before,after),missingDocumentAndLinkedRecordsRemainAbsent:!!after&&same(before.missingTarget,after.missingTarget),authorizedRadicacionContextUnchanged:!!after&&same(before.contexts,after.contexts)&&same(before.gestionRelations,after.gestionRelations)&&same(perms(before.permissionRows),perms(after.permissionRows))};
}
function readPin(){
 const file=R.path.join(scratch,'preflight-ready.json');
 R.ensure(R.fs.existsSync(file),'MISSING_DOCUMENT_PREFLIGHT_NOT_READY');
 const pin=R.jsonc(file);
 R.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&R.hash(R.path.join(R.evidence,pin.name))===pin.sha256,'MISSING_DOCUMENT_PREFLIGHT_PIN_INVALID');
 const value=R.jsonc(R.path.join(R.evidence,pin.name));
 R.ensure(value.status==='ready'&&value.caseId==='REAL-COM-01-DOC','MISSING_DOCUMENT_PREFLIGHT_NOT_READY');return value;
}
module.exports={...R,scratch,documentId,request,snapshot,validateBefore,compare,readPin};
