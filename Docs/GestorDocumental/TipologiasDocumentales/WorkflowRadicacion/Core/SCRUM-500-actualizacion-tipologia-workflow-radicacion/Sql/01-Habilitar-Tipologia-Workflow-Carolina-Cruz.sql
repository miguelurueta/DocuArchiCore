-- SCRUM-500. Ejecutar manualmente en la conexión WF.
-- carolina.cruz: Gestión 136 / Workflow 139 / perfil WF 110.
-- Radicación 30 conserva su permiso en 0; este script solo modifica WF.

SELECT idPermisos_Usuario_Workflow, Usuario_Workflow_idU_suario,
       UTIL_WF_UPDATE_TIPOLOGIA
FROM permisos_usuario_workflow
WHERE Usuario_Workflow_idU_suario = 139;

UPDATE permisos_usuario_workflow
SET UTIL_WF_UPDATE_TIPOLOGIA = 1
WHERE idPermisos_Usuario_Workflow = 110
  AND Usuario_Workflow_idU_suario = 139
  AND UTIL_WF_UPDATE_TIPOLOGIA = 0;

SELECT ROW_COUNT() AS FilasActualizadas; -- Esperado: 1 en la primera aplicación.

SELECT idPermisos_Usuario_Workflow, Usuario_Workflow_idU_suario,
       UTIL_WF_UPDATE_TIPOLOGIA
FROM permisos_usuario_workflow
WHERE Usuario_Workflow_idU_suario = 139;
-- Esperado: una fila, perfil 110 / usuario 139 / permiso 1.
-- Si ya estaba en 1, el UPDATE devuelve 0: comprobar la lectura final.
-- Cerrar e iniciar sesión de nuevo para obtener un JWT con el permiso.
