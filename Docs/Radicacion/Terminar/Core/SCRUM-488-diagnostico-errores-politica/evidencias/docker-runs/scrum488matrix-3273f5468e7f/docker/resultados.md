# SCRUM-488 — Matriz Docker sintética

24/24 casos aprobados. Ver resultados.json y TRX para alcance y límites.

| Caso | HTTP esperado | HTTP observado | Resultado | Diagnóstico o modo |
|---|---:|---:|---|---|
| sin-vinculo | 409 | 409 | PASS | RADICATION_TASK_LINK_MISSING |
| sin-vinculo-gestionado | 409 | 409 | PASS | RADICATION_TASK_LINK_MISSING |
| lookup-vacio | 409 | 409 | PASS | WORKFLOW_TASK_LOOKUP_EMPTY |
| lookup-ambiguo | 409 | 409 | PASS | WORKFLOW_TASK_LOOKUP_AMBIGUOUS |
| identidad-ausente | 409 | 409 | PASS | WORKFLOW_IDENTITY_UNAVAILABLE |
| identidad-invalida | 409 | 409 | PASS | WORKFLOW_IDENTITY_CONFIGURATION_INVALID |
| relacion-radicador-invalida | 403 | 403 | PASS | RADICATION_IDENTITY_RELATION_INVALID |
| propietario-ajeno | 409 | 409 | PASS | WORKFLOW_TASK_OWNER_DENIED |
| asignacion-inconsistente | 409 | 409 | PASS | WORKFLOW_TASK_OWNER_INCONSISTENT |
| respuesta-requerida | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_REQUIRED |
| respuesta-ambigua | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS |
| respuesta-incompatible | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_MISMATCH |
| respuesta-incompleta | 503 | 503 | PASS | WORKFLOW_MANAGED_RESPONSE_INCOMPLETE |
| aprobacion-pendiente | 503 | 503 | PASS | WORKFLOW_MANAGED_APPROVAL_PENDING |
| destino-invalido | 503 | 503 | PASS | WORKFLOW_MANAGED_DESTINATION_INVALID |
| lectura-proveedor | 404 | 404 | PASS | WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED |
| manual-ruta | 200 | 200 | PASS | WorkflowConnectorSelection |
| manual-flujo | 200 | 200 | PASS | WorkflowConnectorSelection |
| gestionado | 200 | 200 | PASS | WorkflowManagedDestination |
| cierre-directo | 200 | 200 | PASS | CloseRadication |
| sin-token | 401 | 401 | PASS | - |
| identificador-invalido | 400 | 400 | PASS | RADICATION_STATE_ID_INVALID |
| bandera-apagada | 503 | 503 | PASS | RADICATION_POLICY_FEATURE_DISABLED |
| registro-ausente | 404 | 404 | PASS | RADICATION_RECORD_NOT_FOUND |
