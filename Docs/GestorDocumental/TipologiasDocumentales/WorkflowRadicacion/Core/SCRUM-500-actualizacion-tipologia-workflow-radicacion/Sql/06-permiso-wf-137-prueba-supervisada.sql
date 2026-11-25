-- SCRUM-500: ejecución MANUAL por el usuario en la base Workflow (alias WF).
-- Solo habilita el nuevo permiso del usuario WF 137 / Gestión 141.
-- No cambia tarea, propietario, documento, inventario, expediente ni XML.
-- La tabla de perfiles real usa MyISAM: no se promete rollback transaccional.
SET @scrum500_actor_wf = (
 SELECT COUNT(*) FROM usuario_workflow
 WHERE idU_suario=137 AND Relacion_Gestion=141 AND Grupos_Workflow_Rutas_Workflow_id_Ruta=9
);
SET @scrum500_tarea_wf = (
 SELECT COUNT(*) FROM DAT_ADIC_TARCONTABILIDADCCV
 WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=1149 AND RADICADO='2600496700167' AND ID_GABINETE=13
);
SET @scrum500_perfil_wf = (
 SELECT COUNT(*) FROM permisos_usuario_workflow
 WHERE Usuario_Workflow_idU_suario=137 AND UTIL_WF_UPDATE_TIPOLOGIA IN (0,1)
);
UPDATE permisos_usuario_workflow
SET UTIL_WF_UPDATE_TIPOLOGIA=1
WHERE Usuario_Workflow_idU_suario=137 AND UTIL_WF_UPDATE_TIPOLOGIA=0
 AND @scrum500_actor_wf=1 AND @scrum500_tarea_wf=1 AND @scrum500_perfil_wf=1;
SELECT ROW_COUNT() AS perfiles_actualizados,
 (@scrum500_actor_wf=1 AND @scrum500_tarea_wf=1 AND @scrum500_perfil_wf=1) AS precondiciones_coinciden;
SELECT Usuario_Workflow_idU_suario,UTIL_WF_UPDATE_TIPOLOGIA
FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=137;
-- Resultado requerido: precondiciones_coinciden=1 y flag 1.
-- Reemitir JWT mediante login real; no equivale a permiso de Radicación.
