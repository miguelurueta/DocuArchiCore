# SCRUM-488: contrato de consulta de política

GET `/api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`, autenticado por el middleware vigente. No recibe un token de preview. La bandera consultada mediante IFeatureToggleService es `RADICACION_TERMINATION_POLICY`; el controlador valida `defaulalias` y `usuarioid`, y obtiene `defaulaliaswf` cuando está disponible. El servicio y gateway conservan su autorización contextual. Véase [caso de uso y autorización](02-Modelo-De-Requerimientos.md).

Se conserva AppResponses: `success`, `message`, `data`, `errors`, `meta`; `errors[].Code/Type/Message/UserMessage/Field`, `meta.Status/RequestId/ResponseVersion` y casing MVC existente. En rechazo, `data` permanece nula. El significado y formato de `message` se mantienen: mensaje técnico del catálogo, Code y requestId. La ampliación autorizada del texto `UserMessage` se explica en [12-Mensajes-Funcionales-Detallados](12-Mensajes-Funcionales-Detallados.md); sin diagnóstico reconocido se conserva el texto genérico.

| Código público estable | HTTP | Uso |
|---|---:|---|
| RADICACION_COMPLETION_POLICY_DISABLED | 503 | Bandera deshabilitada. |
| RADICACION_COMPLETION_POLICY_NOT_CONFIGURED | 400 | Identificador o configuración no válidos. |
| RADICACION_COMPLETION_POLICY_CONFLICT | 409 | Configuración contradictoria. |
| RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE | 404 | Registro no disponible o fallo de su lectura, según remapeo histórico. |
| RADICACION_COMPLETION_ACCESS_DENIED | 403 | Claims, identidad o acceso de Radicación rechazados. |
| WORKFLOW_TASK_NOT_ACTIVE | 409 | Rechazo Workflow en la modalidad manual, incluido vínculo ausente. |
| WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE | 503 | No se puede preparar el destino gestionado. |
| WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID | 409 | Descriptor histórico conservado; el GET no recibe preview token ni crea una rama artificial. |
| RADICACION_COMPLETION_POLICY_UNEXPECTED | 500 | Fallo inesperado o resultado incompleto según frontera vigente. |

Sin token, el middleware responde 401 antes del controlador; no se promete un UserMessage propio de la política en ese cuerpo.

La adición está en `meta.Metadata`:

| Campo | Significado |
|---|---|
| Stage | Etapa controlada donde se observó el fallo. |
| Operation | Operación de origen disponible; no se sustituye por una causa inventada. |
| TechnicalCode | Motivo específico tipado o causa técnica reconocida. |
| TechnicalDetail | Descripción controlada con motivo comprobado entre paréntesis, sanitizada antes del límite de longitud. |

Entre las distinciones verificadas están `RADICATION_TASK_LINK_MISSING`, `WORKFLOW_TASK_LOOKUP_EMPTY`, `WORKFLOW_TASK_LOOKUP_AMBIGUOUS`, `WORKFLOW_IDENTITY_UNAVAILABLE`, `WORKFLOW_IDENTITY_CONFIGURATION_INVALID`, `WORKFLOW_TASK_OWNER_DENIED`, `WORKFLOW_TASK_OWNER_INCONSISTENT`, `WORKFLOW_MANAGED_RESPONSE_REQUIRED`, `WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS`, `WORKFLOW_MANAGED_RESPONSE_MISMATCH`, `WORKFLOW_MANAGED_RESPONSE_INCOMPLETE`, `WORKFLOW_MANAGED_APPROVAL_PENDING` y `WORKFLOW_MANAGED_DESTINATION_INVALID`. No son instrucciones que React deba analizar para decidir permisos o acciones. La [tabla individual vigente](evidencias/docker-runs/scrum488matrix-4a08cd1d2c08/docker/resultados.md) relaciona condición, HTTP, motivo y UserMessage efectivamente observado.

Se conservan los éxitos `WorkflowConnectorSelection`, `WorkflowManagedDestination` y `CloseRadication`. El manual mantiene su URI de transiciones; el gestionado mantiene destino, token, versiones, confirmación y URI de ejecución, con TransitionsPreviewUri nula permitida. Los tokens se validan en memoria y se redactan en las evidencias. El GET no ejecuta terminación ni modifica documentos, tareas o asignaciones.

Compatibilidad: [SCRUM-374](../SCRUM-374-politica-terminacion-radicado/01-Resumen.md), [SCRUM-417](../SCRUM-417-gateway-politica-workflow/01-Resumen.md), [consumidor React](06-Documento-Tecnico-Frontend.md) y [pruebas](07-Pruebas.md). La deuda de remapeos HTTP se conserva; este incremento no importa el 422 del POST.
