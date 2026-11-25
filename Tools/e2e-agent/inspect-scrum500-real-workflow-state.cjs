'use strict';
const S=require('./src/scrum500RealSupport.cjs');
try{
 const args=process.argv.slice(2);
 S.ensure(args.length===0||(args.length===4&&args[0]==='--usuario'&&args[2]==='--evidence'),'INSPECTION_ARGUMENTS_INVALID');
 const workflowUser=args.length?Number(args[1]):137;
 S.ensure([63,137].includes(workflowUser),'WORKFLOW_USER_OUT_OF_SCOPE');
 const name=args.length?args[3]:'176-estado-workflow-auxiliar-contable-y-motores.json';
 S.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(name),'EVIDENCE_NAME_INVALID');
 S.ensure(!S.fs.existsSync(S.path.join(S.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const r=S.readSql([
  "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('configuracion_gabinete','actividades_generales_workflow','permisos_usuario_workflow','estados_tarea_workflow','inicio_tareas_workflow','dat_adic_tarcontabilidadccv')",
  "SELECT e.id_Estado AS IdEstado,e.Inicio_Tareas_Workflow_id_Tarea AS IdTarea,e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta AS IdRuta,e.Id_Actividad AS IdActividad,a.NOMBRE_ACTIVIDAD AS NombreActividad,e.Id_Usuario AS IdUsuarioDirecto,e.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO AS IdUsuarioFlujo,e.ESTADO_TAREA AS Estado,e.ESTADO_ACTIVIDA_MODULO_RAD AS EstadoActividadRadicacion,e.FECHA_FIN AS FechaFin,e.FECHA_SELECCION AS FechaSeleccion,ag.Tipo_Actividad AS TipoActividad FROM estados_tarea_workflow e LEFT JOIN listado_actividades_workflow a ON a.Id_Actividad=e.Id_Actividad AND a.Rutas_Workflow_id_Ruta=e.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta LEFT JOIN actividades_generales_workflow ag ON ag.Id_Actividad_General=a.Actividades_Generales_Workflow_Id_Actividad_General WHERE e.Inicio_Tareas_Workflow_id_Tarea=1149 AND e.ESTADO_TAREA=0 AND e.FECHA_FIN IS NULL",
  "SELECT u.idU_suario AS IdUsuario,u.Relacion_Gestion AS IdGestion,u.Grupos_Workflow_Rutas_Workflow_id_Ruta AS IdRuta,g.id_Actividad AS IdActividad,g.Estado_Grupo AS EstadoGrupo,rw.Estado_Ruta AS EstadoRuta FROM usuario_workflow u LEFT JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo AND g.Rutas_Workflow_id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta LEFT JOIN rutas_workflow rw ON rw.id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta WHERE u.idU_suario="+workflowUser,
  "SELECT p.Usuario_Workflow_idU_suario AS IdUsuario,p.UTIL_WF_UPDATE_TIPOLOGIA FROM permisos_usuario_workflow p WHERE p.Usuario_Workflow_idU_suario="+workflowUser,
  "SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA AS IdTarea,RADICADO,ID_GABINETE,estado_modulo_radicado FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=1149 AND RADICADO='2600496700167'"
 ],'WF');
 let gestionRelations=[];
 const actors=r[2].rows;
 if(actors.length===1&&Number.isSafeInteger(actors[0].IdGestion)&&actors[0].IdGestion>0){
  gestionRelations=S.readSql(["SELECT Id_Remit_Dest_Int AS IdGestion,Relacion_Workflow AS IdWorkflow FROM remit_dest_interno WHERE Id_Remit_Dest_Int="+actors[0].IdGestion])[0].rows;
 }
 const result={phase:'read_only_workflow_state_after_user_transition',workflowAlias:'WF',requestedWorkflowUser:workflowUser,tableEngines:r[0].rows,activeStates:r[1].rows,actors,gestionRelations,permissionRows:r[3].rows,taskRows:r[4].rows,realPatchSent:false,realSqlWritesExecutedByAgent:false,realSchemaChangesExecutedByAgent:false};
 const evidence=S.writeEvidence(name,result);
 process.stdout.write(JSON.stringify({...result,evidence})+'\n');
}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'WORKFLOW_STATE_READ_FAILED',realPatchSent:false})+'\n');process.exitCode=1;}
