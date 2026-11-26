# Observabilidad

El servicio registra eventos estructurados de inicio/finalización/rechazo con `requestId`, `usuarioId`, resolver, fuente, ruta/tarea, cantidad de filas, filas eliminables, duración, HTTP y código funcional. El radicado se registra mediante hash en el resolver de contexto.

No se registran JWT, Authorization, contraseñas, cadenas de conexión, contenido documental ni SQL. Las excepciones quedan en logging interno; el contrato HTTP usa mensajes sanitizados.

`HttpContext.TraceIdentifier` se propaga como correlación de esta operación. No constituye identidad, autorización ni dato de negocio.

SCRUM-407 agrega el evento `Workflow document context denied` con propiedades estructuradas `denialReason`, `usuarioId`, `routeId`, `taskId` y `accessMode`. Los motivos implementados son `workflow_identity_not_resolved`, `route_not_authorized`, `route_name_mismatch`, `task_not_active_or_not_in_activity`, `group_task_not_allowed`, `task_assigned_to_another_user` y `access_mode_not_supported`. El contrato HTTP conserva el 403 sanitizado y no revela propietario, grupo ni actividad.

La garantía está cubierta por `WorkflowResolver_DenialLog_RegistraReglaDecisionYRazon_SinDatosSensibles`: provoca una denegación por asignación ajena, comprueba nivel Warning, decisión `denied`, regla `accessMode=GESTION_RESPUESTA` y `denialReason=task_assigned_to_another_user`, y verifica que no aparezcan radicado, aliases, SQL ni encabezado Bearer. Corrida focal del 2026-09-20: 1 aprobada, 0 fallidas.
