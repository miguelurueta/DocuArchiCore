-- SCRUM-500: ejecutar MANUALMENTE en la base Workflow, alias WF.
-- Actor elegido por el usuario: Workflow 63 / Gestion 32, Auxiliar Contable.
-- Este script corresponde a Melbaa. El script 06 era para el usuario WF 137.
-- Solo modifica el permiso; no asigna tareas ni convierte motores.
-- permisos_usuario_workflow es MyISAM: no se promete rollback transaccional.
SET @scrum500_actor_wf63 = (
 SELECT COUNT(*) FROM usuario_workflow
 WHERE idU_suario=63 AND Relacion_Gestion=32 AND Grupos_Workflow_Rutas_Workflow_id_Ruta=9
);
SET @scrum500_tarea_wf63 = (
 SELECT COUNT(*) FROM estados_tarea_workflow
 WHERE Inicio_Tareas_Workflow_id_Tarea=1149 AND Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta=9
 AND Id_Actividad=92 AND Id_Usuario=63 AND ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=0
 AND ESTADO_TAREA=0 AND ESTADO_ACTIVIDA_MODULO_RAD=0 AND FECHA_FIN IS NULL
);
SET @scrum500_perfil_wf63 = (
 SELECT COUNT(*) FROM permisos_usuario_workflow
 WHERE Usuario_Workflow_idU_suario=63 AND UTIL_WF_UPDATE_TIPOLOGIA IN (0,1)
);
UPDATE permisos_usuario_workflow
SET UTIL_WF_UPDATE_TIPOLOGIA=1
WHERE Usuario_Workflow_idU_suario=63 AND UTIL_WF_UPDATE_TIPOLOGIA=0
 AND @scrum500_actor_wf63=1 AND @scrum500_tarea_wf63=1 AND @scrum500_perfil_wf63=1;
SELECT ROW_COUNT() AS perfiles_actualizados,
 (@scrum500_actor_wf63=1 AND @scrum500_tarea_wf63=1 AND @scrum500_perfil_wf63=1) AS precondiciones_coinciden;
SELECT Usuario_Workflow_idU_suario,UTIL_WF_UPDATE_TIPOLOGIA
FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=63;
-- Resultado requerido: precondiciones_coinciden=1 y flag 1.
-- Emitir JWT nuevo mediante login real de la cuenta relacionada con Gestion 32.
