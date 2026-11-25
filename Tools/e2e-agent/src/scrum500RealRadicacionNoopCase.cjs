'use strict';
const S=require('./scrum500RealSupport.cjs');
const crypto=require('node:crypto');
const scratch=S.path.join(S.root,'.tmp/scrum500-real-radicacion-noop-16281');
const request={method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/16281',body:{Contexto:'RADICACION',NombreGabinete:'CONTABIL',Radicado:'2600496700166',Tipo:'entrante',IdTipologiaDocumental:44}};
const cabinetFields=['ID_AREA','NOMBREAREA','ID_SERIE','NOMBRESERIE','ID_SUB_SERIE','NOMBRESUBSERIE','ID_TIPODOCUMENTO','TIPODOCUMENTO'];
const inventoryFields=['ID_AREA_DEPARTAMENTO','NOMBRE_AREA_DEPARTAMENTO','ID_SERIE_DOCUMENTO','SERIE_DOCUMENTO','ID_SUBSERIE_DOCUMENTO','SUBSERIE_DOCUMENTO','ID_TIPO_DOCUMENTO','DESCRIPCION_TIPO_DOCUMENTO'];
const digest=value=>crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex');
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function untouched(row,exclude=[]){const fields=Object.keys(row).filter(k=>!exclude.includes(k.toUpperCase())).sort();return {fieldCount:fields.length,sha256:digest(fields.map(k=>[k,row[k]]))};}
function snapshot(){
 const r=S.readSql([
  "SELECT * FROM Contabil WHERE ID=16281",
  "SELECT * FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=16281 AND LOWER(NOMBRE_GABINETE)='contabil'",
  "SELECT r.consecutivo_radicado AS Radicado,r.id_usuario_radicado AS IdUsuario,r.tipo_doc_entrante_id_Tipo_Doc_Entrante AS IdTramite,t.tipo_tramite_entrante_saliente AS Direccion,t.nombre_gabinete_workflow AS NombreGabinete FROM ra_rad_estados_modulo_radicacion r LEFT JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante WHERE r.consecutivo_radicado='2600496700166'",
  "SELECT q.ID_TIPO_DOCUMENTAL_CHEQUEO AS IdRegla,q.series_documentales_Id_Series AS IdSerie,q.tipo_doc_series_Id_Tipo_Doc_Series AS IdTipologia,q.subseries_documentales_Id_SubSeries AS IdSubSerie,q.tipos_doc_subseries_Id_Tipos_Doc_SubSerie AS IdReferenciaSubSerie,q.UNICO,q.OBLIGATORIO,c.Descripcion_Documento AS DescripcionTipologia,s.Areas_Depart_Radicacion_Codigo_Area AS IdArea,s.Nombre_Serie AS NombreSerie,ss.Nombre_Subserie AS NombreSubSerie,a.Nombre_Area AS NombreArea FROM ra_rad_estados_modulo_radicacion r INNER JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante INNER JOIN ra_dig_tipos_docum_lista_chequeo q ON ((t.tipo_tramite_entrante_saliente=1 AND q.tipo_doc_entrante_id_Tipo_Doc_Entrante=t.id_Tipo_Doc_Entrante) OR (t.tipo_tramite_entrante_saliente=2 AND q.tipo_doc_saliente_id_Tip_Doc_Saliente=t.id_Tipo_Doc_Entrante)) INNER JOIN tipo_doc_series c ON c.Id_Tipo_Doc_Series=q.tipo_doc_series_Id_Tipo_Doc_Series AND c.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN series_documentales s ON s.Id_Series=q.series_documentales_Id_Series LEFT JOIN subseries_documentales ss ON ss.Id_SubSeries=q.subseries_documentales_Id_SubSeries AND ss.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area WHERE r.consecutivo_radicado='2600496700166' AND q.tipo_doc_series_Id_Tipo_Doc_Series=44",
  "SELECT * FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=23411",
  "SELECT ID_EXPEDIENTE,ESTADO_EXPEDIENTE,estado_expediente_electronico FROM expediente_archivo WHERE ID_EXPEDIENTE IN (SELECT EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=23411) OR ID_EXPEDIENTE IN (SELECT expediente_archivo_ID_EXPEDIENTE FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=23411)",
  "SELECT COUNT(*) AS total FROM ra_cert_registro_certificado_archivo WHERE registro_producion_documental_ID_REGISTRO=23411 OR (id_archivo=16281 AND LOWER(nombre_gabinete)='contabil')",
  "SELECT COUNT(*) AS total FROM ra_ver_version_documento WHERE ID=16281 AND LOWER(nombre_gabinete)='contabil'",
  "SELECT Id_Remit_Dest_Int AS IdGestion,Relacion_Id_Usuario_Radicacion AS IdRadicador FROM remit_dest_interno WHERE Id_Remit_Dest_Int=141",
  "SELECT Usuario_Radicador_id_usuario AS IdRadicador,UTIL_RA_UPDATE_TIPOLOGIA FROM perfilar_usuario_radicador WHERE Usuario_Radicador_id_usuario=27",
  "SELECT id_tran AS AuditId,MODULO_REGISTRO,ID_USER,CAMPOS FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=23411 AND desc_op='Actualización de tipología documental' ORDER BY id_tran",
  "SELECT Id_log_docuarchi AS AuditId,MODULO_REGISTRO,ID_TAREA_WF,ID_RUTA_WF,CAMPOS FROM logdocuarchi WHERE id_tran=16281 AND LOWER(GABINETE)='contabil' AND desc_op='Actualización de tipología documental' ORDER BY Id_log_docuarchi",
  "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('contabil','registro_producion_documental','remit_dest_interno','ra_rad_estados_modulo_radicacion','tipo_doc_entrante')"
 ]);
 S.ensure(r[0].rows.length===1&&r[1].rows.length===1,'RA_NOOP_DOCUMENT_OR_INVENTORY_NOT_UNIQUE');
 const d=r[0].rows[0],i=r[1].rows[0];
 const document=Object.fromEntries(['ID','ENLASE','ID_INVENTARIO_DOCUMENTAL','ID_AREA','ID_SERIE','NOMBRESERIE','ID_SUB_SERIE','NOMBRESUBSERIE','ID_TIPODOCUMENTO','TIPODOCUMENTO','ID_USUARIO_GESTION','ID_EXPEDIENTE','ESTADO_FIRMA_DIGITAL','ID_CLASE_DOCUMENTO'].map(k=>[k,d[k]]));
 const inventory=Object.fromEntries(['ID_REGISTRO_PRODUCION_DOCUMENTAL','ID_DOCUMENTO_DOCUARCHI_ALMACEN','NOMBRE_GABINETE',...inventoryFields,'EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE','ESTADO_FIRMA_DIGITAL','ESTADO_ELIMINA_PRODUCION_DOCUMENTAL','ESTADO_ELIMINA_ERROR_ALMACENAMIENTO'].map(k=>[k,i[k]]));
 const typologyChangeAudits=[r[10],r[11]].map((set,index)=>({table:index===0?'ra_log_inventario':'logdocuarchi',rows:set.rows.map(row=>({id:row.AuditId,sha256:untouched(row).sha256}))}));
 return {document,inventory,documentOtherFields:untouched(d,cabinetFields),inventoryOtherFields:untouched(i,inventoryFields),contexts:r[2].rows,targetRules:r[3].rows,indices:r[4].rows.map(row=>({id:row.id_cert_indice_expediente,inventoryId:row.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL,expedienteId:row.expediente_archivo_ID_EXPEDIENTE,sha256:untouched(row).sha256})),expedientes:r[5].rows,signatureRecords:Number(r[6].rows[0].total),versionRecords:Number(r[7].rows[0].total),gestionRelations:r[8].rows,permissionRows:r[9].rows,typologyChangeAudits,tableEngines:r[12].rows};
}
function validateBefore(s){
 const d=s.document,i=s.inventory,t=s.targetRules[0];
 S.ensure(d.ID===16281&&d.ENLASE==='2600496700166'&&d.ID_INVENTARIO_DOCUMENTAL===23411&&i.ID_REGISTRO_PRODUCION_DOCUMENTAL===23411&&i.ID_DOCUMENTO_DOCUARCHI_ALMACEN===16281&&i.NOMBRE_GABINETE?.toUpperCase()==='CONTABIL','RA_NOOP_IDENTITY_CHANGED');
 S.ensure(s.contexts.length===1&&s.contexts[0].IdUsuario===27&&s.contexts[0].IdTramite===296&&s.contexts[0].Direccion===1&&s.contexts[0].NombreGabinete?.toUpperCase()==='CONTABIL','RA_NOOP_CONTEXT_CHANGED');
 S.ensure(s.gestionRelations.length===1&&s.gestionRelations[0].IdGestion===141&&s.gestionRelations[0].IdRadicador===27,'RA_NOOP_ACTOR_RELATION_CHANGED');
 S.ensure(s.permissionRows.length>0&&s.permissionRows.every(p=>[0,1].includes(p.UTIL_RA_UPDATE_TIPOLOGIA))&&s.permissionRows.some(p=>p.UTIL_RA_UPDATE_TIPOLOGIA===1),'RA_NOOP_PERMISSION_NOT_ENABLED');
 S.ensure(s.targetRules.length===1&&t.IdRegla===111&&t.IdTipologia===44&&t.IdArea===49&&t.IdSerie===5&&t.IdSubSerie===9&&t.DescripcionTipologia==='Factura','RA_NOOP_SELECTED_RULE_CHANGED');
 S.ensure(d.ID_TIPODOCUMENTO===44&&i.ID_TIPO_DOCUMENTO===44&&d.TIPODOCUMENTO===t.DescripcionTipologia&&i.DESCRIPCION_TIPO_DOCUMENTO===t.DescripcionTipologia,'RA_NOOP_TYPOLOGY_NOT_FACTURA');
 S.ensure(d.ID_AREA===t.IdArea&&d.ID_SERIE===t.IdSerie&&d.NOMBRESERIE===t.NombreSerie&&d.ID_SUB_SERIE===t.IdSubSerie&&d.NOMBRESUBSERIE===t.NombreSubSerie&&i.ID_AREA_DEPARTAMENTO===t.IdArea&&i.NOMBRE_AREA_DEPARTAMENTO===t.NombreArea&&i.ID_SERIE_DOCUMENTO===t.IdSerie&&i.SERIE_DOCUMENTO===t.NombreSerie&&i.ID_SUBSERIE_DOCUMENTO===t.IdSubSerie&&i.SUBSERIE_DOCUMENTO===t.NombreSubSerie,'RA_NOOP_COMPLETE_CLASSIFICATION_DIFFERS');
 S.ensure(d.ID_EXPEDIENTE===null&&i.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===null&&s.indices.length===0&&s.expedientes.length===0,'RA_NOOP_EXPEDIENTE_OR_INDEX_NOW_PRESENT');
 S.ensure(d.ESTADO_FIRMA_DIGITAL===0&&i.ESTADO_FIRMA_DIGITAL===0&&s.signatureRecords===0&&s.versionRecords===0&&i.ESTADO_ELIMINA_PRODUCION_DOCUMENTAL===0&&i.ESTADO_ELIMINA_ERROR_ALMACENAMIENTO===0,'RA_NOOP_RESTRICTIONS_CHANGED');
 S.ensure(s.typologyChangeAudits.every(set=>set.rows.length>0),'RA_NOOP_AUDIT_BASELINE_MISSING');
 const required=['contabil','registro_producion_documental','remit_dest_interno','ra_rad_estados_modulo_radicacion','tipo_doc_entrante'];
 S.ensure(required.every(name=>s.tableEngines.filter(row=>row.TABLE_NAME.toLowerCase()===name&&row.ENGINE==='InnoDB').length===1),'RA_NOOP_CONTEXT_TABLE_NOT_TRANSACTIONAL');
}
function compare(before,after){return {
 documentCompletelyUnchanged:!!after&&same(before.document,after.document)&&same(before.documentOtherFields,after.documentOtherFields),
 inventoryCompletelyUnchanged:!!after&&same(before.inventory,after.inventory)&&same(before.inventoryOtherFields,after.inventoryOtherFields),
 noExpedienteOrIndicesCreated:!!after&&same(before.indices,after.indices)&&same(before.expedientes,after.expedientes)&&after.document.ID_EXPEDIENTE===null&&after.inventory.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===null,
 signatureAndVersionCountsUnchanged:!!after&&before.signatureRecords===after.signatureRecords&&before.versionRecords===after.versionRecords,
 noTypologyChangeAuditsAddedOrModified:!!after&&same(before.typologyChangeAudits,after.typologyChangeAudits)
};}
function readPin(){
 const pinFile=S.path.join(scratch,'preflight-ready.json');
 S.ensure(S.fs.existsSync(pinFile),'RA_NOOP_PREFLIGHT_NOT_READY');
 const pin=S.jsonc(pinFile);
 S.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&S.hash(S.path.join(S.evidence,pin.name))===pin.sha256,'RA_NOOP_PREFLIGHT_PIN_INVALID');
 const result=S.jsonc(S.path.join(S.evidence,pin.name));
 S.ensure(result.status==='ready'&&result.caseId==='REAL-RA-03-NOOP','RA_NOOP_PREFLIGHT_NOT_READY');return result;
}
function storageUnchanged(){
 const checkpoint=S.jsonc(S.path.join(S.evidence,'151-checkpoint-preflight-caso-real-ra.json'));
 for(const item of checkpoint.storageUnchanged){
  S.ensure(S.hash(S.path.resolve(S.root,item.path))===item.sha256,'STORAGE_SOURCE_CHANGED');
  if(item.path.startsWith('../DocuArchi.Api/'))S.ensure(S.hash(S.path.join(S.checkout().executionRoot,item.path.replace('../DocuArchi.Api/','')))===item.sha256,'API_STORAGE_SOURCE_CHANGED');
 }
 return checkpoint.storageUnchanged.length;
}
module.exports={...S,scratch,request,snapshot,validateBefore,compare,readPin,storageUnchanged};
