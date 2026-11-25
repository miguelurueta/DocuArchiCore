'use strict';
const S=require('./src/scrum500RealSupport.cjs');
const R=require('./src/scrum500RealExpedienteCase.cjs');
try{
 const args=process.argv.slice(2);
 S.ensure(args.length===0||(args.length===2&&args[0]==='--evidence'),'PREFLIGHT_ARGUMENTS_INVALID');
 const evidenceName=args.length?args[1]:'173-preflight-real-workflow-tarea-1149.json';
 S.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(evidenceName),'EVIDENCE_NAME_INVALID');
 S.ensure(!S.fs.existsSync(S.path.join(S.evidence,evidenceName)),'PRESERVE_EXISTING_EVIDENCE');
 const d=S.jsonc(S.path.join(S.evidence,'172-discovery-real-workflow-radicado-167.json'));
 const candidate=d.discovery.find(x=>x.alias==='WF');
 S.ensure(candidate&&candidate.actors.length===1&&candidate.tasks.length===1,'WORKFLOW_CANDIDATE_NOT_UNIQUE');
 const actor=candidate.actors[0],task=candidate.tasks[0];
 S.ensure(task.IdTarea===1149&&actor.IdRuta===9&&actor.IdUsuario===137,'WORKFLOW_CANDIDATE_CHANGED');
 const wf=S.readSql([
  "SELECT e.id_Estado AS IdEstado,e.Inicio_Tareas_Workflow_id_Tarea AS IdTarea,e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta AS IdRuta,e.Id_Actividad AS IdActividad,e.Id_Usuario AS IdUsuarioDirecto,e.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO AS IdUsuarioFlujo,e.ESTADO_TAREA AS Estado,e.ESTADO_ACTIVIDA_MODULO_RAD AS EstadoActividadRadicacion,e.FECHA_FIN AS FechaFin,e.FECHA_SELECCION AS FechaSeleccion,ag.Tipo_Actividad AS TipoActividad FROM estados_tarea_workflow e LEFT JOIN listado_actividades_workflow a ON a.Id_Actividad=e.Id_Actividad AND a.Rutas_Workflow_id_Ruta=e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta LEFT JOIN actividades_generales_workflow ag ON ag.Id_Actividad_General=a.Actividades_Generales_Workflow_Id_Actividad_General WHERE e.Inicio_Tareas_Workflow_id_Tarea=1149 AND e.ESTADO_TAREA=0 AND e.FECHA_FIN IS NULL",
  "SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow WHERE id_Tarea=1149",
  "SELECT id_Gabinete,Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete=13",
  "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('dat_adic_tarcontabilidadccv','configuracion_gabinete','usuario_workflow','grupos_workflow','rutas_workflow','inicio_tareas_workflow','estados_tarea_workflow','listado_actividades_workflow','actividades_generales_workflow','configuracion_listado_ruta')",
  "SELECT Usuario_Workflow_idU_suario,UTIL_WF_UPDATE_TIPOLOGIA FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=137"
 ],'WF');
 const label=task.NombreTramite;
 S.ensure(typeof label==='string'&&label.length<121,'WORKFLOW_TRAMITE_LABEL_INVALID');
 const escaped=label.replace(/'/g,"''");
 const tramites=S.readSql(["SELECT id_Tipo_Doc_Entrante AS IdTramite,tipo_tramite_entrante_saliente AS Direccion,Descripcion_Doc,nombre_tramite,tipo_tramite FROM tipo_doc_entrante WHERE Descripcion_Doc='"+escaped+"' OR (nombre_tramite='"+escaped+"' AND tipo_tramite=2)"])[0].rows;
 const direct=tramites.filter(x=>x.Descripcion_Doc.trim()===label.trim());
 const resolved=direct.length?direct:tramites.filter(x=>x.nombre_tramite?.trim()===label.trim()&&x.tipo_tramite===2);
 S.ensure(resolved.length===1&&resolved[0].IdTramite>0&&[1,2].includes(resolved[0].Direccion),'WORKFLOW_TRAMITE_NOT_UNIQUE');
 const tramite=resolved[0];
 const field=tramite.Direccion===1?'tipo_doc_entrante_id_Tipo_Doc_Entrante':'tipo_doc_saliente_id_Tip_Doc_Saliente';
 const rules=S.readSql(["SELECT q.ID_TIPO_DOCUMENTAL_CHEQUEO AS IdRegla,q.series_documentales_Id_Series AS IdSerie,q.tipo_doc_series_Id_Tipo_Doc_Series AS IdTipologia,q.subseries_documentales_Id_SubSeries AS IdSubSerie,q.tipos_doc_subseries_Id_Tipos_Doc_SubSerie AS IdReferenciaSubSerie,q.UNICO,q.OBLIGATORIO,c.Descripcion_Documento AS DescripcionTipologia,s.Areas_Depart_Radicacion_Codigo_Area AS IdArea,s.Nombre_Serie AS NombreSerie,ss.Nombre_Subserie AS NombreSubSerie,a.Nombre_Area AS NombreArea FROM ra_dig_tipos_docum_lista_chequeo q INNER JOIN tipo_doc_series c ON c.Id_Tipo_Doc_Series=q.tipo_doc_series_Id_Tipo_Doc_Series AND c.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN series_documentales s ON s.Id_Series=q.series_documentales_Id_Series LEFT JOIN subseries_documentales ss ON ss.Id_SubSeries=q.subseries_documentales_Id_SubSeries AND ss.Series_Documentales_Id_Series=q.series_documentales_Id_Series LEFT JOIN areas_depart_radicacion a ON a.Codigo_Area=s.Areas_Depart_Radicacion_Codigo_Area WHERE q."+field+'='+Number(tramite.IdTramite)+" AND LOWER(TRIM(c.Descripcion_Documento))='factura'"])[0].rows;
 const before=R.snapshot();
 const blockers=[];
 const permissionRows=wf[4].rows;
 if(permissionRows.length!==1||permissionRows[0].UTIL_WF_UPDATE_TIPOLOGIA!==1)blockers.push('WORKFLOW_PERMISSION_DISABLED_OR_AMBIGUOUS');
 if(wf[0].rows.length!==1)blockers.push('ACTIVE_WORKFLOW_STATE_NOT_UNIQUE');
 else{
  const state=wf[0].rows[0],owner=state.IdUsuarioFlujo>0?state.IdUsuarioFlujo:state.IdUsuarioDirecto;
  if(owner!==137||state.IdActividad!==actor.IdActividad||state.IdRuta!==9||state.Estado!==0||state.EstadoActividadRadicacion!==0
    ||state.IdUsuarioFlujo===null||state.IdUsuarioFlujo<0||state.IdUsuarioDirecto<0
    ||(state.IdUsuarioFlujo>0&&state.IdUsuarioDirecto>0&&state.IdUsuarioFlujo!==state.IdUsuarioDirecto)
    ||!state.TipoActividad?.trim())blockers.push('WORKFLOW_RESOURCE_ACCESS_NOT_ACREDITED');
 }
 if(rules.length!==1)blockers.push('FACTURA_WORKFLOW_RULE_NOT_UNIQUE');
 const engines=wf[3].rows;
 const required=['dat_adic_tarcontabilidadccv','configuracion_gabinete','usuario_workflow','grupos_workflow','rutas_workflow','inicio_tareas_workflow','estados_tarea_workflow','listado_actividades_workflow','actividades_generales_workflow','configuracion_listado_ruta'];
 const unsupportedTables=required.filter(name=>engines.filter(x=>x.TABLE_NAME.toLowerCase()===name&&x.ENGINE==='InnoDB').length!==1);
 if(unsupportedTables.length)blockers.push('WORKFLOW_CONTEXT_TABLE_NOT_TRANSACTIONAL');
 const record={phase:'real_workflow_preflight',workflowAlias:'WF',actor,task,permissionRows,activeStates:wf[0].rows,startRows:wf[1].rows,cabinetRows:wf[2].rows,tableEngines:engines,unsupportedTables,tramite,targetRules:rules,before,blockers,realPatchSent:false};
 const file=S.writeEvidence(evidenceName,record);
 process.stdout.write(JSON.stringify({status:blockers.length?'prerequisites_pending':'ready',actor,task,activeStates:record.activeStates,tramite,targetRules:rules,blockers,evidence:file})+'\n');
}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'REAL_WORKFLOW_PREFLIGHT_FAILED',realPatchSent:false})+'\n');process.exitCode=1;}
