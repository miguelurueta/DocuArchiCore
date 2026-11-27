# SCRUM-488 — Matriz Docker sintética

24/24 casos aprobados. Ver resultados.json y TRX para alcance y límites.

| Caso | HTTP esperado | HTTP observado | Resultado | Diagnóstico o modo | Mensaje para el usuario |
|---|---:|---:|---|---|---|
| sin-vinculo | 409 | 409 | PASS | RADICATION_TASK_LINK_MISSING | El radicado no tiene una tarea Workflow vinculada. Solicite revisar el vínculo antes de continuar. |
| sin-vinculo-gestionado | 409 | 409 | PASS | RADICATION_TASK_LINK_MISSING | El radicado no tiene una tarea Workflow vinculada. Solicite revisar el vínculo antes de continuar. |
| lookup-vacio | 409 | 409 | PASS | WORKFLOW_TASK_LOOKUP_EMPTY | No se encontró un estado de la tarea disponible para continuar. Actualice la lista y vuelva a consultar. |
| lookup-ambiguo | 409 | 409 | PASS | WORKFLOW_TASK_LOOKUP_AMBIGUOUS | Se encontraron varios estados disponibles para la misma tarea. Solicite revisar la asignación antes de continuar. |
| identidad-ausente | 409 | 409 | PASS | WORKFLOW_IDENTITY_UNAVAILABLE | No fue posible validar su vínculo de usuario con Workflow. Solicite revisar la configuración de acceso. |
| identidad-invalida | 409 | 409 | PASS | WORKFLOW_IDENTITY_CONFIGURATION_INVALID | La configuración de su usuario no permite autorizar esta tarea. Solicite revisar su relación con Workflow. |
| relacion-radicador-invalida | 403 | 403 | PASS | RADICATION_IDENTITY_RELATION_INVALID | Su usuario no tiene una relación válida con Radicación. Solicite revisar la configuración de acceso. |
| propietario-ajeno | 409 | 409 | PASS | WORKFLOW_TASK_OWNER_DENIED | La tarea no está asignada a su usuario. Actualice la lista o consulte al responsable de la asignación. |
| asignacion-inconsistente | 409 | 409 | PASS | WORKFLOW_TASK_OWNER_INCONSISTENT | La tarea tiene una asignación de usuario inconsistente. Solicite revisar la asignación antes de continuar. |
| respuesta-requerida | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_REQUIRED | No se encontró la respuesta requerida para continuar con este radicado. Complete la respuesta y vuelva a consultar. |
| respuesta-ambigua | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS | Se encontró más de una respuesta asociada al radicado. Solicite revisar cuál corresponde antes de continuar. |
| respuesta-incompatible | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_MISMATCH | La respuesta no corresponde al contexto de esta tarea. Solicite revisar sus vínculos antes de continuar. |
| respuesta-incompleta | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_INCOMPLETE | La respuesta está incompleta. Revise que esté confirmada y tenga completos los datos requeridos antes de continuar. |
| aprobacion-pendiente | 503 | 503 | PASS | WORKFLOW_MANAGED_APPROVAL_PENDING | La respuesta tiene una aprobación pendiente. Una vez aprobada, vuelva a consultar para continuar. |
| destino-invalido | 503 | 503 | PASS | WORKFLOW_MANAGED_DESTINATION_INVALID | No se encontró un destino disponible para enviar la respuesta a gestión. Solicite revisar la asignación del responsable. |
| lectura-proveedor | 404 | 404 | PASS | WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED | No fue posible consultar la información necesaria para continuar. Solicite a soporte revisar la configuración del sistema. |
| manual-ruta | 200 | 200 | PASS | WorkflowConnectorSelection | Éxito. |
| manual-flujo | 200 | 200 | PASS | WorkflowConnectorSelection | Éxito. |
| gestionado | 200 | 200 | PASS | WorkflowManagedDestination | Éxito. |
| cierre-directo | 200 | 200 | PASS | CloseRadication | Éxito. |
| sin-token | 401 | 401 | PASS | - | Sin cuerpo de mensaje; autenticación rechazada antes del controlador. |
| identificador-invalido | 400 | 400 | PASS | RADICATION_STATE_ID_INVALID | No se identificó un radicado válido para consultar sus acciones. Seleccione nuevamente el documento. |
| bandera-apagada | 503 | 503 | PASS | RADICATION_POLICY_FEATURE_DISABLED | La consulta de acciones del radicado está deshabilitada. Consulte con el administrador si necesita continuar. |
| registro-ausente | 404 | 404 | PASS | RADICATION_RECORD_NOT_FOUND | El radicado solicitado no está disponible para esta consulta. Actualice la lista y seleccione nuevamente el radicado. |
