'use strict';
const S=require('./scrum500RealSupport.cjs');
const {spawnSync}=require('node:child_process');
const crypto=require('node:crypto');
const scratch=S.path.join(S.root,'.tmp/scrum500-real-ra-19263');
const cabinetFields=['ID_AREA','NOMBREAREA','ID_SERIE','NOMBRESERIE','ID_SUB_SERIE','NOMBRESUBSERIE','ID_TIPODOCUMENTO','TIPODOCUMENTO'];
const inventoryFields=['ID_AREA_DEPARTAMENTO','NOMBRE_AREA_DEPARTAMENTO','ID_SERIE_DOCUMENTO','SERIE_DOCUMENTO','ID_SUBSERIE_DOCUMENTO','SUBSERIE_DOCUMENTO','ID_TIPO_DOCUMENTO','DESCRIPCION_TIPO_DOCUMENTO'];
function untouched(row,exclude=[]){const fields=Object.keys(row).filter(key=>!exclude.includes(key.toUpperCase())).sort();return {fieldCount:fields.length,sha256:crypto.createHash('sha256').update(JSON.stringify(fields.map(key=>[key,row[key]]))).digest('hex')};}
function readXml(file){
 const child=spawnSync('python',[S.path.join(S.root,'Tools/e2e-agent/src/scrum500XmlEvidence.py'),file,'26393'],{encoding:'utf8',windowsHide:true,timeout:20000,maxBuffer:1024*1024});
 S.ensure(child.status===0,'CASE_XML_INSPECTION_FAILED');return JSON.parse(child.stdout.replace(/^\uFEFF/,''));
}
const queries=[
 "SELECT * FROM Contabil WHERE ID=19263",
 "SELECT * FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=19263 AND LOWER(NOMBRE_GABINETE)='contabil'",
 "SELECT r.consecutivo_radicado,r.id_usuario_radicado,r.tipo_doc_entrante_id_Tipo_Doc_Entrante,t.Descripcion_Doc,t.tipo_tramite_entrante_saliente,t.nombre_gabinete_workflow FROM ra_rad_estados_modulo_radicacion r LEFT JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante WHERE r.consecutivo_radicado='2600496700167'",
 "SELECT q.ID_TIPO_DOCUMENTAL_CHEQUEO AS IdRegla,q.series_documentales_Id_Series AS IdSerie,q.tipo_doc_series_Id_Tipo_Doc_Series AS IdTipologia,q.subseries_documentales_Id_SubSeries AS IdSubSerie,q.tipos_doc_subseries_Id_Tipos_Doc_SubSerie AS IdReferenciaSubSerie,q.UNICO,q.OBLIGATORIO,c.Descripcion_Documento AS DescripcionTipologia,s.Areas_Depart_Radicacion_Codigo_Area AS IdArea,s.Nombre_Serie AS NombreSerie,ss.Nombre_Subserie AS NombreSubSerie,a.Nombre_Area AS NombreArea FROM ra_rad_estados_modulo_radicacion r INNER JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante INNER JOIN ra_dig_tipos_docum_lista_chequeo q ON ((t.tipo_tramite_entrante_saliente=1 AND q.tipo_doc_entrante_id_Tipo_Doc_Entrante=t.id_Tipo_Doc_Entrante) OR (t.tipo_tramite_entrante_saliente=2 AND q.tipo_doc_saliente_id_Tip_Doc_Saliente=t.id_Tipo_Doc_Entrante)) INNER JOIN tipo_doc_series c ON c.Id_Tipo_Doc_Series=q.tipo_doc_series_Id_Tipo_Doc_Series AND c.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN series_documentales s ON s.Id_Series=q.series_documentales_Id_Series LEFT JOIN subseries_documentales ss ON ss.Id_SubSeries=q.subseries_documentales_Id_SubSeries AND ss.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area WHERE r.consecutivo_radicado='2600496700167' AND LOWER(TRIM(c.Descripcion_Documento))='cuenta de cobro'",
 "SELECT * FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=26393",
 "SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE=575 OR ID_EXPEDIENTE IN (SELECT expediente_archivo_ID_EXPEDIENTE FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=26393)",
 "SELECT DISCO,RUTA FROM ra_ruta_expediente",
 "SELECT COUNT(*) AS total FROM ra_cert_registro_certificado_archivo WHERE registro_producion_documental_ID_REGISTRO=26393 OR (id_archivo=19263 AND LOWER(nombre_gabinete)='contabil')",
 "SELECT COUNT(*) AS total FROM ra_ver_version_documento WHERE ID=19263 AND LOWER(nombre_gabinete)='contabil'",
 "SELECT COUNT(*) AS total FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=26393",
 "SELECT COUNT(*) AS total FROM logdocuarchi WHERE id_tran=19263 AND LOWER(GABINETE)='contabil'"
];
function snapshot(){
 const rows=S.readSql(queries);
 S.ensure(rows[0].rows.length===1&&rows[1].rows.length===1,'CASE_DOCUMENT_INVENTORY_NOT_UNIQUE');
 const d=rows[0].rows[0],i=rows[1].rows[0];
 const indices=rows[4].rows.map(row=>({id:row.id_cert_indice_expediente,inventoryId:row.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL,expedienteId:row.expediente_archivo_ID_EXPEDIENTE,typology:row.Tipologia_documental,otherFields:untouched(row,['TIPOLOGIA_DOCUMENTAL'])}));
 const expedientes=rows[5].rows.map(row=>{
  const appliesXml=row.estado_expediente_electronico===2;
  let xml=null,pathHash=null;
  if(appliesXml){
   const routes=rows[6].rows.filter(route=>row.ID_DISCO>0?Number(route.DISCO)===Number(row.ID_DISCO):true);
   S.ensure(routes.length===1&&Number(routes[0].DISCO)>0&&S.path.win32.isAbsolute(routes[0].RUTA),'CASE_XML_ROUTE_NOT_UNIQUE');
   const file=S.path.win32.normalize(S.path.win32.join(routes[0].RUTA,String(routes[0].DISCO).padStart(9,'0'),String(row.ID_EXPEDIENTE).padStart(9,'0')+'.xml'));
   pathHash=crypto.createHash('sha256').update(file.toLowerCase()).digest('hex');xml=readXml(file);
  }
  return {id:row.ID_EXPEDIENTE,state:row.ESTADO_EXPEDIENTE,electronicState:row.estado_expediente_electronico,disk:row.ID_DISCO,appliesXml,pathHash,xml,allFields:untouched(row)};
 });
 const document=Object.fromEntries(['ID','ENLASE','ID_INVENTARIO_DOCUMENTAL','ID_AREA','ID_SERIE','NOMBRESERIE','ID_SUB_SERIE','NOMBRESUBSERIE','ID_TIPODOCUMENTO','TIPODOCUMENTO','ID_USUARIO_GESTION','ID_EXPEDIENTE','ESTADO_FIRMA_DIGITAL','ID_CLASE_DOCUMENTO'].map(k=>[k,d[k]]));
 const inventory=Object.fromEntries(['ID_REGISTRO_PRODUCION_DOCUMENTAL','ID_DOCUMENTO_DOCUARCHI_ALMACEN','NOMBRE_GABINETE',...inventoryFields,'EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE','ESTADO_FIRMA_DIGITAL','ESTADO_ELIMINA_PRODUCION_DOCUMENTAL','ESTADO_ELIMINA_ERROR_ALMACENAMIENTO'].map(k=>[k,i[k]]));
 return {document,inventory,documentOtherFields:untouched(d,cabinetFields),inventoryOtherFields:untouched(i,inventoryFields),contexts:rows[2].rows,targetRules:rows[3].rows,indices,expedientes,signatureRecords:Number(rows[7].rows[0].total),versionRecords:Number(rows[8].rows[0].total),inventoryAudits:Number(rows[9].rows[0].total),documentAudits:Number(rows[10].rows[0].total)};
}
function validateBefore(s){
 S.ensure(s.document.ID===19263&&s.document.ENLASE==='2600496700167'&&s.document.ID_INVENTARIO_DOCUMENTAL===26393&&s.inventory.ID_REGISTRO_PRODUCION_DOCUMENTAL===26393,'CASE_IDENTITY_CHANGED');
 S.ensure(s.document.ID_TIPODOCUMENTO===44&&s.inventory.ID_TIPO_DOCUMENTO===44,'CASE_PREVIOUS_TYPOLOGY_CHANGED');
 S.ensure(s.document.ID_EXPEDIENTE===575&&s.inventory.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===575,'CASE_EXPEDIENTE_RELATION_CHANGED');
 S.ensure(s.document.ESTADO_FIRMA_DIGITAL===0&&s.inventory.ESTADO_FIRMA_DIGITAL===0&&s.signatureRecords===0&&s.versionRecords===0,'CASE_SIGNATURE_REQUIRES_REVIEW');
 S.ensure(s.contexts.length===1&&s.contexts[0].id_usuario_radicado===27&&s.contexts[0].nombre_gabinete_workflow.toUpperCase()==='CONTABIL','CASE_RADICACION_CONTEXT_NOT_UNIQUE');
 S.ensure(s.targetRules.length===1&&s.targetRules[0].IdTipologia>0,'CUENTA_DE_COBRO_RULE_NOT_UNIQUE');
 S.ensure(s.expedientes.length>0&&s.expedientes.every(e=>e.state===1),'CASE_EXPEDIENTE_UNAVAILABLE');
 S.ensure(s.indices.length>0&&s.indices.every(i=>i.inventoryId===26393&&s.expedientes.some(e=>e.id===i.expedienteId)),'CASE_INDEX_NOT_PRESENT');
 S.ensure(s.expedientes.filter(e=>e.appliesXml).every(e=>e.xml?.exists&&e.xml.targetMatches===1&&e.xml.targetTypologyValid),'CASE_EXISTING_XML_NODE_NOT_VALID');
}
module.exports={...S,scratch,queries,snapshot,validateBefore,untouched,readXml};
