'use strict';
const S=require('./scrum500RealSupport.cjs');
const {untouched}=require('./scrum500RealExpedienteCase.cjs');
const {storageUnchanged}=require('./scrum500RealWorkflowNoopCase.cjs');
const {spawnSync}=require('node:child_process');
const crypto=require('node:crypto');
const scratch=S.path.join(S.root,'.tmp/scrum500-real-workflow-cross-series-15398');
const cabinetFields=['ID_AREA','NOMBREAREA','ID_SERIE','NOMBRESERIE','ID_SUB_SERIE','NOMBRESUBSERIE','ID_TIPODOCUMENTO','TIPODOCUMENTO'];
const inventoryFields=['ID_AREA_DEPARTAMENTO','NOMBRE_AREA_DEPARTAMENTO','ID_SERIE_DOCUMENTO','SERIE_DOCUMENTO','ID_SUBSERIE_DOCUMENTO','SUBSERIE_DOCUMENTO','ID_TIPO_DOCUMENTO','DESCRIPCION_TIPO_DOCUMENTO'];
function workflowContext(){
 const r=S.readSql([
  "SELECT u.idU_suario AS IdUsuario,u.Relacion_Gestion AS IdGestion,u.Grupos_Workflow_Rutas_Workflow_id_Ruta AS IdRuta,g.id_Actividad AS IdActividad,g.Estado_Grupo AS EstadoGrupo,rw.Estado_Ruta AS EstadoRuta,rw.Nombre_Ruta AS NombreRuta FROM usuario_workflow u LEFT JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo AND g.Rutas_Workflow_id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta LEFT JOIN rutas_workflow rw ON rw.id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta WHERE u.idU_suario=63",
  "SELECT e.id_Estado AS IdEstado,e.Inicio_Tareas_Workflow_id_Tarea AS IdTarea,e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta AS IdRuta,e.Id_Actividad AS IdActividad,e.Id_Usuario AS IdUsuarioDirecto,e.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO AS IdUsuarioFlujo,e.ESTADO_TAREA AS Estado,e.ESTADO_ACTIVIDA_MODULO_RAD AS EstadoActividadRadicacion,e.FECHA_FIN AS FechaFin,e.FECHA_SELECCION AS FechaSeleccion,ag.Tipo_Actividad AS TipoActividad FROM estados_tarea_workflow e LEFT JOIN listado_actividades_workflow a ON a.Id_Actividad=e.Id_Actividad AND a.Rutas_Workflow_id_Ruta=e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta LEFT JOIN actividades_generales_workflow ag ON ag.Id_Actividad_General=a.Actividades_Generales_Workflow_Id_Actividad_General WHERE e.Inicio_Tareas_Workflow_id_Tarea=931 AND e.ESTADO_TAREA=0 AND e.FECHA_FIN IS NULL",
  "SELECT Usuario_Workflow_idU_suario,UTIL_WF_UPDATE_TIPOLOGIA FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=63",
  "SELECT Nombre_Campo FROM configuracion_listado_ruta WHERE Rutas_Workflow_id_Ruta=9 AND campo_tramite=1",
  "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('configuracion_gabinete','actividades_generales_workflow','usuario_workflow','grupos_workflow','rutas_workflow','inicio_tareas_workflow','estados_tarea_workflow','listado_actividades_workflow','configuracion_listado_ruta','dat_adic_tarcontabilidadccv')",
  "SELECT id_Gabinete,Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete=13",
  "SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow WHERE id_Tarea=931"
 ],'WF');
 S.ensure(r[3].rows.length===1&&/^[A-Za-z_][A-Za-z0-9_]{0,63}$/.test(r[3].rows[0].Nombre_Campo),'WORKFLOW_TRAMITE_FIELD_INVALID');
 const field=r[3].rows[0].Nombre_Campo;
 const tasks=S.readSql(["SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA AS IdTarea,RADICADO,ID_GABINETE,estado_modulo_radicado,"+field+" AS NombreTramite FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=931"],'WF')[0].rows;
 S.ensure(tasks.length===1&&tasks[0].RADICADO==='2500466700033'&&tasks[0].ID_GABINETE===13,'WORKFLOW_DOCUMENT_CONTEXT_CHANGED');
 const label=tasks[0].NombreTramite;
 S.ensure(typeof label==='string'&&/^[A-Za-z0-9 _.,\-\u00c0-\u017f]{1,120}$/.test(label),'WORKFLOW_TRAMITE_LABEL_REQUIRES_REVIEW');
 const da=S.readSql([
  "SELECT Id_Remit_Dest_Int AS IdGestion,Relacion_Workflow AS IdWorkflow FROM remit_dest_interno WHERE Id_Remit_Dest_Int=32",
  "SELECT id_Tipo_Doc_Entrante AS IdTramite,tipo_tramite_entrante_saliente AS Direccion,Descripcion_Doc,nombre_tramite,tipo_tramite FROM tipo_doc_entrante WHERE Descripcion_Doc='"+label+"' OR (nombre_tramite='"+label+"' AND tipo_tramite=2)"
 ]);
 const direct=da[1].rows.filter(x=>x.Descripcion_Doc?.trim()===label.trim());
 const matches=direct.length?direct:da[1].rows.filter(x=>x.nombre_tramite?.trim()===label.trim()&&x.tipo_tramite===2);
 S.ensure(matches.length===1&&Number.isSafeInteger(matches[0].IdTramite)&&matches[0].IdTramite>0&&[1,2].includes(matches[0].Direccion),'WORKFLOW_TRAMITE_NOT_UNIQUE');
 const tramite=matches[0];
 const direction=tramite.Direccion===1?'tipo_doc_entrante_id_Tipo_Doc_Entrante':'tipo_doc_saliente_id_Tip_Doc_Saliente';
 const targetRules=S.readSql(["SELECT q.ID_TIPO_DOCUMENTAL_CHEQUEO AS IdRegla,q.series_documentales_Id_Series AS IdSerie,q.tipo_doc_series_Id_Tipo_Doc_Series AS IdTipologia,q.subseries_documentales_Id_SubSeries AS IdSubSerie,q.tipos_doc_subseries_Id_Tipos_Doc_SubSerie AS IdReferenciaSubSerie,q.UNICO,q.OBLIGATORIO,c.Descripcion_Documento AS DescripcionTipologia,s.Areas_Depart_Radicacion_Codigo_Area AS IdArea,s.Nombre_Serie AS NombreSerie,ss.Nombre_Subserie AS NombreSubSerie,a.Nombre_Area AS NombreArea FROM ra_dig_tipos_docum_lista_chequeo q INNER JOIN tipo_doc_series c ON c.Id_Tipo_Doc_Series=q.tipo_doc_series_Id_Tipo_Doc_Series AND c.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN series_documentales s ON s.Id_Series=q.series_documentales_Id_Series LEFT JOIN subseries_documentales ss ON ss.Id_SubSeries=q.subseries_documentales_Id_SubSeries AND ss.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area WHERE q."+direction+'='+tramite.IdTramite+" AND q.tipo_doc_series_Id_Tipo_Doc_Series=44"])[0].rows;
 const blockers=[];
 const actors=r[0].rows,states=r[1].rows,permissions=r[2].rows;
 if(actors.length!==1||actors[0].IdUsuario!==63||actors[0].IdGestion!==32||actors[0].IdRuta!==9||actors[0].IdActividad!==92||actors[0].EstadoGrupo!==1||actors[0].EstadoRuta!==1||actors[0].NombreRuta!=='CONTABILIDADCCV')blockers.push('WORKFLOW_ACTOR_CHANGED');
 if(da[0].rows.length!==1||da[0].rows[0].IdWorkflow!==63)blockers.push('GESTION_WORKFLOW_RELATION_CHANGED');
 if(permissions.length!==1||permissions[0].UTIL_WF_UPDATE_TIPOLOGIA!==1)blockers.push('WORKFLOW_PERMISSION_DISABLED_OR_AMBIGUOUS');
 if(states.length!==1)blockers.push('WORKFLOW_ACTIVE_STATE_NOT_UNIQUE');
 else{
  const e=states[0],owner=e.IdUsuarioFlujo>0?e.IdUsuarioFlujo:e.IdUsuarioDirecto;
  if(e.IdTarea!==931||e.IdRuta!==9||e.IdActividad!==92||e.Estado!==0||e.EstadoActividadRadicacion!==0||e.FechaFin!==null||owner!==63||e.IdUsuarioDirecto<0||e.IdUsuarioFlujo===null||e.IdUsuarioFlujo<0||!e.TipoActividad?.trim()||(e.IdUsuarioDirecto>0&&e.IdUsuarioFlujo>0&&e.IdUsuarioDirecto!==e.IdUsuarioFlujo))blockers.push('WORKFLOW_RESOURCE_ACCESS_NOT_ACREDITED');
  if(![0,1].includes(tasks[0].estado_modulo_radicado)||(tasks[0].estado_modulo_radicado!==0&&e.TipoActividad?.toUpperCase()!=='ENLASE'))blockers.push('WORKFLOW_MODULE_STATE_INVALID');
 }
 if(r[5].rows.length!==1||r[5].rows[0].Nombre_Gabinete?.toUpperCase()!=='CONTABIL')blockers.push('WORKFLOW_CABINET_CHANGED');
 if(r[6].rows.length!==1||r[6].rows[0].Rutas_Workflow_id_Ruta!==9)blockers.push('WORKFLOW_ROUTE_CHANGED');
 if(targetRules.length!==1||targetRules[0].IdRegla!==266||targetRules[0].DescripcionTipologia!=='Factura'||targetRules[0].IdArea!==49||targetRules[0].IdSerie!==5||targetRules[0].IdSubSerie!==9||tramite.IdTramite!==298||tramite.Direccion!==1)blockers.push('SELECTED_WORKFLOW_FACTURA_RULE_CHANGED');
 const required=['configuracion_gabinete','actividades_generales_workflow','usuario_workflow','grupos_workflow','rutas_workflow','inicio_tareas_workflow','estados_tarea_workflow','listado_actividades_workflow','configuracion_listado_ruta','dat_adic_tarcontabilidadccv'];
 const unsupportedTables=required.filter(name=>r[4].rows.filter(t=>t.TABLE_NAME.toLowerCase()===name&&t.ENGINE==='InnoDB').length!==1);
 if(unsupportedTables.length)blockers.push('WORKFLOW_CONTEXT_TABLE_NOT_TRANSACTIONAL');
 return {actors,activeStates:states,permissions,gestionRelations:da[0].rows,task:tasks[0],tramite,targetRules,tableEngines:r[4].rows,unsupportedTables,blockers};
}

function readXml(file){
 const result=spawnSync('python',[S.path.join(S.root,'Tools/e2e-agent/src/scrum500XmlEvidence.py'),file,'21182'],{encoding:'utf8',windowsHide:true,timeout:20000,maxBuffer:1024*1024});
 S.ensure(result.status===0,'CROSS_SERIES_XML_READ_FAILED');return JSON.parse(result.stdout.replace(/^\uFEFF/,''));
}
const queries=[
 'SELECT * FROM Contabil WHERE ID=15398',
 "SELECT * FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=15398 AND LOWER(NOMBRE_GABINETE)='contabil'",
 'SELECT * FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=21182 ORDER BY id_cert_indice_expediente',
 'SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE=526 OR ID_EXPEDIENTE IN (SELECT expediente_archivo_ID_EXPEDIENTE FROM ra_cert_indice_expediente WHERE registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL=21182) ORDER BY ID_EXPEDIENTE',
 'SELECT DISCO,RUTA FROM ra_ruta_expediente',
 "SELECT COUNT(*) AS total FROM ra_cert_registro_certificado_archivo WHERE registro_producion_documental_ID_REGISTRO=21182 OR (id_archivo=15398 AND LOWER(nombre_gabinete)='contabil')",
 "SELECT COUNT(*) AS total FROM ra_ver_version_documento WHERE ID=15398 AND LOWER(nombre_gabinete)='contabil'",
 'SELECT COUNT(*) AS total FROM ra_log_inventario WHERE ID_REGISTRO_PRODUCCION=21182',
 "SELECT COUNT(*) AS total FROM logdocuarchi WHERE id_tran=15398 AND LOWER(GABINETE)='contabil'",
 "SELECT * FROM Contabil WHERE ID<>15398 AND ID IN (SELECT ID_DOCUMENTO_DOCUARCHI_ALMACEN FROM registro_producion_documental WHERE EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=526 AND LOWER(NOMBRE_GABINETE)='contabil') ORDER BY ID",
 'SELECT * FROM registro_producion_documental WHERE EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=526 AND ID_REGISTRO_PRODUCION_DOCUMENTAL<>21182 ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL',
 'SELECT * FROM ra_cert_indice_expediente WHERE expediente_archivo_ID_EXPEDIENTE=526 AND id_cert_indice_expediente<>3456 ORDER BY id_cert_indice_expediente',
 'SELECT id_gabinete AS IdGabinete,NOMBRE AS NombreGabinete FROM system1 WHERE LOWER(NOMBRE) IN (SELECT LOWER(NOMBRE_GABINETE) FROM registro_producion_documental WHERE EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=526)'
];
function snapshot(){
 const workflow=workflowContext(),rows=S.readSql(queries);
 S.ensure(rows[0].rows.length===1&&rows[1].rows.length===1,'CROSS_SERIES_DOCUMENT_OR_INVENTORY_NOT_UNIQUE');
 const d=rows[0].rows[0],i=rows[1].rows[0];
 const indices=rows[2].rows.map(row=>({id:row.id_cert_indice_expediente,inventoryId:row.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL,expedienteId:row.expediente_archivo_ID_EXPEDIENTE,typology:row.Tipologia_documental,otherFields:untouched(row,['TIPOLOGIA_DOCUMENTAL'])}));
 const expedientes=rows[3].rows.map(row=>{
  const appliesXml=row.estado_expediente_electronico===2;let xml=null,pathHash=null;
  if(appliesXml){
   const routes=rows[4].rows.filter(r=>row.ID_DISCO>0?Number(r.DISCO)===Number(row.ID_DISCO):true);
   S.ensure(routes.length===1&&Number(routes[0].DISCO)>0&&S.path.win32.isAbsolute(routes[0].RUTA),'CROSS_SERIES_XML_ROUTE_NOT_UNIQUE');
   const file=S.path.win32.normalize(S.path.win32.join(routes[0].RUTA,String(routes[0].DISCO).padStart(9,'0'),String(row.ID_EXPEDIENTE).padStart(9,'0')+'.xml'));
   pathHash=crypto.createHash('sha256').update(file.toLowerCase()).digest('hex');xml=readXml(file);
  }
  return {id:row.ID_EXPEDIENTE,state:row.ESTADO_EXPEDIENTE,electronicState:row.estado_expediente_electronico,disk:row.ID_DISCO,appliesXml,pathHash,xml,allFields:untouched(row)};
 });
 const foreignCabinets=[...new Set(rows[10].rows.map(r=>r.NOMBRE_GABINETE?.trim().toUpperCase()).filter(name=>name!=='CONTABIL'))].sort();
 const foreignSelections=foreignCabinets.map(name=>{
  S.ensure(typeof name==='string'&&/^[A-Z_][A-Z0-9_]{0,63}$/.test(name),'OTHER_CABINET_IDENTIFIER_INVALID');
  const registered=rows[12].rows.filter(r=>r.NombreGabinete?.trim().toUpperCase()===name);
  S.ensure(registered.length===1&&registered[0].IdGabinete>0,'OTHER_CABINET_NOT_UNIQUELY_REGISTERED');
  const ids=[...new Set(rows[10].rows.filter(r=>r.NOMBRE_GABINETE?.trim().toUpperCase()===name).map(r=>r.ID_DOCUMENTO_DOCUARCHI_ALMACEN))].sort((a,b)=>a-b);
  S.ensure(ids.length>0&&ids.every(id=>Number.isSafeInteger(id)&&id>0),'OTHER_CABINET_DOCUMENT_IDS_INVALID');
  return {cabinet:name,ids};
 });
 const foreignRows=foreignSelections.length?S.readSql(foreignSelections.map(s=>'SELECT * FROM '+s.cabinet+' WHERE ID IN ('+s.ids.join(',')+') ORDER BY ID')):[];
 const protectedDocuments=[...rows[9].rows.map(r=>({cabinet:'CONTABIL',id:r.ID,sha256:untouched(r).sha256})),...foreignSelections.flatMap((s,index)=>foreignRows[index].rows.map(r=>({cabinet:s.cabinet,id:r.ID,sha256:untouched(r).sha256})))];
 const document=Object.fromEntries(['ID','ENLASE','ID_INVENTARIO_DOCUMENTAL',...cabinetFields,'ID_USUARIO_GESTION','ID_EXPEDIENTE','ESTADO_FIRMA_DIGITAL','ID_CLASE_DOCUMENTO'].map(k=>[k,d[k]]));
 const inventory=Object.fromEntries(['ID_REGISTRO_PRODUCION_DOCUMENTAL','ID_DOCUMENTO_DOCUARCHI_ALMACEN','NOMBRE_GABINETE',...inventoryFields,'EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE','ESTADO_FIRMA_DIGITAL','ESTADO_ELIMINA_PRODUCION_DOCUMENTAL','ESTADO_ELIMINA_ERROR_ALMACENAMIENTO'].map(k=>[k,i[k]]));
 return {document,inventory,cabinetIncludesNombreArea:Object.hasOwn(d,'NOMBREAREA'),documentOtherFields:untouched(d,cabinetFields),inventoryOtherFields:untouched(i,inventoryFields),workflow,targetRules:workflow.targetRules,indices,expedientes,
  signatureRecords:Number(rows[5].rows[0].total),versionRecords:Number(rows[6].rows[0].total),inventoryAudits:Number(rows[7].rows[0].total),documentAudits:Number(rows[8].rows[0].total),
  protectedSql:{completeCabinetCoverage:true,foreignSelections,documents:protectedDocuments,inventories:rows[10].rows.map(r=>({id:r.ID_REGISTRO_PRODUCION_DOCUMENTAL,sha256:untouched(r).sha256})),indices:rows[11].rows.map(r=>({id:r.id_cert_indice_expediente,sha256:untouched(r).sha256}))}};
}
function validateBefore(s){
 S.ensure(s.workflow.blockers.length===0,'CROSS_SERIES_WORKFLOW_PREREQUISITES_PENDING');
 S.ensure(s.document.ID===15398&&s.document.ENLASE==='2500466700033'&&s.document.ID_INVENTARIO_DOCUMENTAL===21182&&s.inventory.ID_REGISTRO_PRODUCION_DOCUMENTAL===21182&&s.inventory.ID_DOCUMENTO_DOCUARCHI_ALMACEN===15398&&s.inventory.NOMBRE_GABINETE?.toUpperCase()==='CONTABIL','CROSS_SERIES_IDENTITY_CHANGED');
 S.ensure(s.document.ID_TIPODOCUMENTO===200&&s.inventory.ID_TIPO_DOCUMENTO===200&&s.document.TIPODOCUMENTO==='Informe Del Contratista'&&s.inventory.DESCRIPCION_TIPO_DOCUMENTO==='Informe Del Contratista','CROSS_SERIES_PREVIOUS_TYPOLOGY_CHANGED');
 S.ensure(s.document.ID_AREA===49&&s.document.ID_SERIE===13&&s.document.ID_SUB_SERIE===18&&s.inventory.ID_AREA_DEPARTAMENTO===49&&s.inventory.ID_SERIE_DOCUMENTO===13&&s.inventory.ID_SUBSERIE_DOCUMENTO===18,'CROSS_SERIES_PREVIOUS_CLASSIFICATION_CHANGED');
 S.ensure(s.document.ID_EXPEDIENTE===526&&s.inventory.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE===526&&s.document.ESTADO_FIRMA_DIGITAL===0&&s.inventory.ESTADO_FIRMA_DIGITAL===0&&s.signatureRecords===0&&s.versionRecords===0&&s.inventory.ESTADO_ELIMINA_PRODUCION_DOCUMENTAL===0&&s.inventory.ESTADO_ELIMINA_ERROR_ALMACENAMIENTO===0,'CROSS_SERIES_RESTRICTIONS_CHANGED');
 S.ensure(s.expedientes.length===1&&s.expedientes[0].id===526&&s.expedientes[0].state===1&&s.expedientes[0].appliesXml&&s.expedientes[0].xml?.exists&&s.expedientes[0].xml.targetMatches===1&&s.expedientes[0].xml.targetTypologyValid&&s.expedientes[0].xml.targetTypologyText==='Informe Del Contratista'&&s.expedientes[0].xml.documentNodeCount===8,'CROSS_SERIES_EXPEDIENTE_OR_XML_CHANGED');
 S.ensure(s.indices.length===1&&s.indices[0].id===3456&&s.indices[0].inventoryId===21182&&s.indices[0].expedienteId===526&&s.indices[0].typology==='Informe Del Contratista','CROSS_SERIES_INDEX_CHANGED');
}
function protectedSqlUnchanged(before,after){return !!after&&JSON.stringify(before.protectedSql)===JSON.stringify(after.protectedSql);}
module.exports={...S,scratch,workflowContext,snapshot,validateBefore,protectedSqlUnchanged,storageUnchanged,authConfig:S.authWorkflow63Config};
