# SCRUM-428 — Contrato y catálogo de errores

**Estado: implementación local comprobada; integración/publicación final en curso.** Fuente pública y diagnósticos runtime contrastados con código y respuestas reales. Fecha: 2026-10-23.

## Alcance y regla de descripción

Operación: `POST /api/workflow/tareas/{idTarea}/terminaciones`. Todo fallo propiedad del comando debe tener código estable y descripción funcional no vacía. `meta.Metadata.TechnicalDetail` explica de forma segura la operación fallida y su causa conocida; un código solo o «Error» no son descripción. Si no hay causa precisa disponible, se describe la operación y esa limitación, sin inventar una causa. Conservar `message` y el primer error del catálogo existente.

Consultas y registros deben preservar `QueryResult.Cause` internamente y los errores tipados disponibles. No devolver SQL, excepciones crudas, nombres físicos, secretos o datos personales. No cambiar la visibilidad internal de Cause ni serializarlo. La seguridad limita qué se publica, no autoriza descartar la causa en memoria.

## Catálogo público vigente

Fuente única runtime: `MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs`, `WorkflowTerminationErrorCatalog.ByStatus`. Los 20 códigos/HTTP/MetaStatus se extrajeron de esa fuente. Las descripciones explican su significado en español legible; no son una transcripción contractual de UserMessage ni una política automática de reintentos. Se observaron textos runtime con signos ? incrustados por caracteres deteriorados: su corrección legible queda pendiente y debe conservar significado/Code/HTTP. La reclasificación documental se implementó y verificó por HTTP; los textos deteriorados se restauraron sin modificar Code/HTTP.

| Code | HTTP | Descripción funcional | Acción recomendada | MetaStatus |
|---|---|---|---|---|
| `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` | 409 | No es posible determinar las transiciones disponibles porque la configuración está incompleta. | Solicitar revisar la configuración; no repetir automáticamente la misma petición. | `configuration_incomplete` |
| `WORKFLOW_REQUEST_INVALID` | 400 | La solicitud de terminación contiene información inválida o incompleta. | Corregir selección, versión o encabezado requerido antes de enviar. | `invalid_request` |
| `WORKFLOW_ATOMICITY_UNAVAILABLE` | 503 | No está disponible la topología necesaria para ejecutar la transición atómicamente. | Revisar topología y disponibilidad transaccional; no asumir que se guardó. | `atomicity_unavailable` |
| `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | 404 | La tarea no existe o ya no está activa para terminar. | Actualizar la consulta y confirmar que la tarea sigue activa. | `task_not_available` |
| `WORKFLOW_TASK_ACCESS_DENIED` | 403 | El usuario no tiene permiso para terminar esta tarea. | Revisar sesión, permisos y propietario de la tarea. | `access_denied` |
| `WORKFLOW_CONNECTOR_NOT_AVAILABLE` | 409 | El destino seleccionado ya no está disponible o permitido. | Consultar destinos vigentes y seleccionar uno permitido. | `connector_unavailable` |
| `WORKFLOW_RULE_VALIDATION_FAILED` | 422 | La tarea no cumple uno o más requisitos para continuar. | Resolver los requisitos descritos en los detalles funcionales y volver a validar. | `rule_validation_failed` |
| `WORKFLOW_TRANSITION_KIND_NOT_SUPPORTED` | 422 | La operación solicitada no está soportada por este flujo de terminación. | Usar una operación soportada; no forzar una transición diferente. | `transition_not_supported` |
| `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` | 409 | No está disponible el destino gestionado requerido para continuar. | Actualizar política/destino; soporte revisa relaciones o configuración si persiste. | `managed_destination_unavailable` |
| `WORKFLOW_TASK_CONCURRENCY_CONFLICT` | 409 | El estado de la tarea cambió durante la operación. | Recargar estado y resolver la intención; evitar una repetición ciega. | `concurrency_conflict` |
| `WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD` | 409 | La misma clave de idempotencia ya se utilizó con datos diferentes. | No reutilizar una clave con otro payload; conciliar el resultado de la intención original. | `idempotency_conflict` |
| `WORKFLOW_TRANSACTION_UNEXPECTED_ERROR` | 500 | No fue posible completar la transición por un fallo inesperado; revisar el diagnóstico seguro. | Consultar el diagnóstico seguro y correlacionar logs por RequestId antes de reintentar. | `unexpected` |
| `WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE` | 503 | No fue posible preparar la terminación; revisar la causa disponible en el diagnóstico. | Revisar el diagnóstico de preparación; no interpretar como documento faltante. | `preparation_unavailable` |
| `WORKFLOW_EVENT_CONFIGURATION_INVALID` | 422 | La configuración de eventos impide continuar la transición. | Corregir la configuración de eventos antes de repetir. | `event_configuration_invalid` |
| `WORKFLOW_FINAL_ACTIVITY_MISSING` | 422 | La ruta no tiene una actividad final válida configurada. | Configurar una actividad final válida en la ruta. | `final_activity_missing` |
| `WORKFLOW_FINAL_ACTIVITY_AMBIGUOUS` | 422 | La ruta tiene una configuración de actividad final ambigua. | Resolver la configuración ambigua de actividad final. | `final_activity_ambiguous` |
| `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID` | 409 | La información protegida de terminación venció, cambió o no es válida. | Obtener una política/preview actualizado y conservar la identidad de la intención según el flujo. | `preview_token_invalid` |
| `WORKFLOW_RESPONSE_REQUIRED` | 409 | No existe una única respuesta válida aplicable a esta terminación. | Registrar una respuesta válida aplicable a esta terminación. | `response_required` |
| `WORKFLOW_RESPONSE_INCOMPLETE` | 409 | La respuesta aplicable todavía no está completa o confirmada. | Completar y confirmar la respuesta aplicable. | `response_incomplete` |
| `WORKFLOW_RESPONSE_APPROVAL_PENDING` | 409 | La respuesta aplicable tiene aprobaciones pendientes. | Completar las aprobaciones requeridas de la respuesta. | `response_approval_pending` |

## Diagnóstico técnico definido durante diseño
Los códigos implementados se publican en Metadata, sin sustituir el Code público. En filas con más de una etapa se selecciona sólo la realmente alcanzada. Las descripciones son base controlada: cuando exista causa tipada más precisa, se añade su descripción segura antes del límite de 300 caracteres; no se debe ocultar detrás del texto base. La operación específica tiene prioridad sobre WORKFLOW_PERSISTENCE_FAILED. Los valores dinámicos «según operación real» de esta tabla no son literales que deban emitirse.
| TechnicalCode de diseño | Stage | Operation | Descripción base |
|---|---|---|---|
| `WORKFLOW_DOCUMENT_REQUIREMENT_UNSATISFIED` | validation/preparation | evaluate-document-requirements | No se satisface un requisito documental obligatorio. |
| `WORKFLOW_DOCUMENT_READER_MISSING` | preparation | evaluate-document-requirements | No está disponible el validador de un requisito obligatorio. |
| `WORKFLOW_DOCUMENT_READER_AMBIGUOUS` | preparation | evaluate-document-requirements | Hay más de un validador para el requisito. |
| `WORKFLOW_DOCUMENT_REQUIREMENT_INDETERMINATE` | preparation | evaluate-document-requirements | No se pudo determinar el cumplimiento del requisito. |
| `WORKFLOW_DOCUMENT_EVALUATION_INVALID` | preparation | evaluate-document-requirements | La evaluación no entregó un resultado utilizable. |
| `WORKFLOW_TASK_QUERY_FAILED` | preparation | read-active-task | No fue posible consultar la tarea y su estado activo. |
| `WORKFLOW_IDENTITY_QUERY_FAILED` | preparation | read-identity-permissions | No fue posible comprobar la identidad o los permisos efectivos. |
| `WORKFLOW_CONNECTOR_QUERY_FAILED` | preparation/validation | read-transition-connectors | No fue posible consultar los conectores de transición. |
| `WORKFLOW_ACTIVITY_QUERY_FAILED` | preparation | read-activity-metadata | No fue posible consultar la configuración de la actividad. |
| `WORKFLOW_FINAL_ACTIVITY_QUERY_FAILED` | preparation | read-final-activity | No fue posible consultar la actividad final de la ruta. |
| `WORKFLOW_DESTINATION_QUERY_FAILED` | preparation | read-destination | No fue posible consultar los datos del destino de la terminación. |
| `WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED` | preparation | read-radicacion-state | No fue posible consultar el estado de Radicación necesario. |
| `WORKFLOW_IDEMPOTENCY_READ_FAILED` | preparation/transaction | read-idempotency | No fue posible consultar el resultado de la intención de terminación. |
| `WORKFLOW_TASK_CLOSE_FAILED` | transaction | close-source | No fue posible registrar el cierre del estado de origen. |
| `WORKFLOW_STATE_INSERT_FAILED` | transaction | create-state | No fue posible registrar el nuevo estado de la transición. |
| `WORKFLOW_RADICACION_UPDATE_FAILED` | transaction | update-radicacion | No fue posible actualizar el estado de Radicación. |
| `WORKFLOW_RESPONSE_BIND_FAILED` | transaction | bind-response | No fue posible registrar el enlace de la respuesta aplicable. |
| `WORKFLOW_AUDIT_INSERT_FAILED` | transaction | write-audit | No fue posible registrar la auditoría de la terminación. |
| `WORKFLOW_IDEMPOTENCY_RESERVE_FAILED` | transaction | reserve-idempotency | No fue posible reservar la intención de terminación. |
| `WORKFLOW_IDEMPOTENCY_COMPLETE_FAILED` | transaction | complete-idempotency | No fue posible registrar el resultado de la intención. |
| `WORKFLOW_NOTIFICATION_QUERY_FAILED` | notification | read-notification-context | No fue posible consultar los datos necesarios para la notificación. |
| `WORKFLOW_ROLLBACK_FAILED` | transaction | rollback | No fue posible confirmar la reversión de la transacción fallida; es un fallo secundario. |
| `WORKFLOW_DEPENDENCY_TIMEOUT` | según punto real | según operación real | Se agotó el tiempo de espera de una dependencia. |
| `WORKFLOW_PERSISTENCE_FAILED` | transaction | según operación real | Falló una operación de persistencia de la terminación; no se dispone de una clasificación más precisa. |
| `WORKFLOW_UNEXPECTED_FAILURE` | según punto real | según operación real | La operación indicada no pudo completarse; no se dispone de una causa más precisa. |

## Causa de base de datos disponible
Clasificar por tipo de excepción/Number/SQLState disponibles y operación, nunca por búsqueda de palabras en Message. No cambiar los Code/HTTP públicos ajenos al defecto documental para exponer una causa técnica.
| Causa tipada disponible | Descripción segura complementaria | Acción técnica |
|---|---|---|
| Objeto/columna requerida ausente | El esquema disponible no contiene un objeto requerido por esta operación. | Verificar versión y esquema manualmente, sin publicar el nombre físico ni ejecutar DDL automáticamente. |
| Permisos del proveedor | La base de datos rechazó el acceso requerido por esta operación. | Revisar permisos del servicio; no pedir al usuario cambiar documentos. |
| Conexión no disponible | No fue posible establecer o mantener la conexión necesaria. | Revisar disponibilidad/configuración por RequestId sin publicar servidor o credenciales. |
| Restricción relacional | La base de datos rechazó la operación por una relación requerida. | Revisar consistencia de los datos; no publicar valores o nombres de restricciones. |
| Duplicidad | La operación encontró un registro incompatible con una restricción de unicidad. | Conservar excepción funcional de reserva idempotente; otros duplicados no se ocultan. |
| Timeout/bloqueo | No se pudo completar la operación dentro de las condiciones de espera o bloqueo permitidas. | Mantener el tratamiento específico de concurrencia cuando aplique. |
| Contrato de escritura inválido | La operación no produjo la cantidad de registros esperada. | Separar de excepción del proveedor; cero filas condicionales mantiene concurrencia. |
| Sin causa más precisa | La operación indicada falló sin información adicional de causa disponible. | Revisar la cadena interna y logs correlacionados; no inventar una causa. |
## Casos que no deben confundirse
| Caso | Tratamiento |
|---|---|
| Success=true sin filas | Ausencia de datos según regla existente, no error técnico de consulta. |
| Success=false al consultar | Fallo técnico con causa/operación; no devolver vacío exitoso, 404 artificial o regla incumplida. |
| Success=false al registrar | Conservar causa y detener transacción; no continuar como guardado exitoso. |
| DuplicateKey en reserva de idempotencia | Releer la intención existente; no equivale a cualquier error de inserción. |
| Cero filas en actualización condicional | Conservar resultado de concurrencia según contrato existente. |
| Error principal + rollback fallido | Mantener Code/causa principal; RollbackFailed=true y código secundario descrito, sin asegurar que revirtió. |
| Consulta de notificación falla después del commit | Mantener éxito confirmado y alarma descrita; no decir que falló el registro de la tarea. |
## Detalles funcionales adicionales permitidos
El primer errors[] sigue siendo el error principal. Hasta seis detalles documentales posteriores reutilizan WORKFLOW_RULE_VALIDATION_FAILED o WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE; cada uno lleva descripción controlada y Field de la lista siguiente. No publicar violaciones arbitrarias.
| Field | Significado funcional del requisito |
|---|---|
| authorization | Autorización documental requerida. |
| digitalSignatureAuthorization | Autorización requerida para la firma digital. |
| copyStructure | Copia de estructura documental requerida. |
| assignCaseFile | Asignación al expediente requerida. |
| digitalSignature | Firma digital requerida. |
| completeStructureCopy | Copia completa de estructura requerida. |
Estos Field identifican requisitos internos publicados de forma permitida, no nuevos campos editables del request. Requisito incumplido no equivale a lector inexistente. El catálogo no afirma que los lectores estén implementados.
## Límites y aceptación del catálogo
- HTTP 401 del middleware conserva su contrato y propietario; no se inventa un AppResponses emitido por este controller.
- Las alarmas de notificación pertenecen al éxito post-commit. El código permitido por su mapping (incluido EMAIL_NOTIFICATION_WARNING cuando se usa ese fallback) significa que la notificación requiere revisión; no que se haya revertido la transición. Documentar código final y descripción segura observados al implementar, sin migrar el contrato de éxito.
- Antes de aceptar, probar exhaustivamente los estados públicos, detalles y códigos técnicos efectivamente emitidos: descripciones no vacías, cobertura documental, HTTP real, logs correlacionados y sin secretos.
- Las pruebas de lectura/escritura deben incluir Success=false con Cause sin excepción externa, excepción de proveedor, éxito vacío, reserva duplicada y escritura condicional de cero filas.
- El catálogo por sí solo no acredita ejecución: consultar 07-Pruebas.md, evidencias/live-workflow.json y evidencias/test-results.json; commits definitivos en la revisión de publicación.


## Códigos técnicos implementados: referencia del runtime

Esta tabla se extrae de las constantes de la proyección controlada actual. Las causas conocidas de proveedor complementan las descripciones sin revelar SQL, valores ni nombres físicos. No todos los códigos de diseño requieren una salida independiente: por ejemplo, un timeout en una consulta conocida conserva el código específico de esa consulta y añade su causa segura.

| TechnicalCode runtime | Stage | Operation | Descripción base |
|---|---|---|---|
| `EMAIL_DISPATCH_PERSISTED_WARNING` | notification | request-notification | La transición fue confirmada y la solicitud de notificación se conservó con una alarma que requiere revisión. |
| `EMAIL_DISPATCH_REJECTED` | notification | request-notification | La transición fue confirmada, pero no se pudo confirmar la solicitud de notificación. |
| `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE` | notification | request-notification | La transición fue confirmada, pero no están disponibles los datos necesarios para notificar. |
| `EMAIL_NOTIFICATION_NOT_CONFIGURED` | notification | request-notification | La transición fue confirmada, pero la notificación no está configurada para esta operación. |
| `EMAIL_NOTIFICATION_NO_RECIPIENT` | notification | request-notification | La transición fue confirmada, pero no se encontró un destinatario de notificación. |
| `EMAIL_NOTIFICATION_WARNING` | notification | request-notification | No fue posible confirmar la solicitud de notificación. |
| `EMAIL_PARTIAL_SUCCESS` | notification | request-notification | La transición fue confirmada y la solicitud de notificación tuvo un resultado parcial. |
| `WORKFLOW_ACTIVITY_QUERY_FAILED` | preparation | read-activity-metadata | No fue posible consultar la configuración de la actividad. |
| `WORKFLOW_ATOMICITY_UNAVAILABLE` | topology | resolve-topology | No fue posible comprobar la topología de la transacción. |
| `WORKFLOW_AUDIT_INSERT_FAILED` | transaction | write-audit | No fue posible registrar la auditoría de la terminación. |
| `WORKFLOW_CONNECTOR_QUERY_FAILED` | preparation | read-transition-connectors | No fue posible consultar los conectores de transición. |
| `WORKFLOW_DEPENDENCY_TIMEOUT` | según operación conocida | según operación conocida | Se agotó el tiempo de espera de una dependencia; conservar la operación conocida. |
| `WORKFLOW_DESTINATION_QUERY_FAILED` | preparation | read-destination | No fue posible consultar los datos del destino de la terminación. |
| `WORKFLOW_DOCUMENT_EVALUATION_INVALID` | preparation | evaluate-document-requirements | La evaluación no entregó un resultado utilizable. |
| `WORKFLOW_DOCUMENT_READER_AMBIGUOUS` | preparation | evaluate-document-requirements | Hay más de un validador para el requisito. |
| `WORKFLOW_DOCUMENT_READER_MISSING` | preparation | evaluate-document-requirements | No está disponible el validador de un requisito obligatorio. |
| `WORKFLOW_DOCUMENT_REQUIREMENT_INDETERMINATE` | preparation | evaluate-document-requirements | No se pudo determinar el cumplimiento del requisito. |
| `WORKFLOW_DOCUMENT_REQUIREMENT_UNSATISFIED` | preparation | evaluate-document-requirements | No se satisface un requisito documental obligatorio. |
| `WORKFLOW_EVENT_CONFIGURATION_INVALID` | validation | resolve-events | No fue posible resolver los eventos de la transición. |
| `WORKFLOW_FINAL_ACTIVITY_QUERY_FAILED` | preparation | read-final-activity | No fue posible consultar la actividad final de la ruta. |
| `WORKFLOW_IDEMPOTENCY_COMPLETE_FAILED` | transaction | complete-idempotency | No fue posible registrar el resultado de la intención. |
| `WORKFLOW_IDEMPOTENCY_READ_FAILED` | preparation | read-idempotency | No fue posible consultar el resultado de la intención de terminación. |
| `WORKFLOW_IDEMPOTENCY_RESERVE_FAILED` | transaction | reserve-idempotency | No fue posible reservar la intención de terminación. |
| `WORKFLOW_IDENTITY_QUERY_FAILED` | preparation | read-identity-permissions | No fue posible comprobar la identidad o los permisos efectivos. |
| `WORKFLOW_NOTIFICATION_QUERY_FAILED` | notification | read-notification-context | No fue posible consultar los datos necesarios para la notificación. |
| `WORKFLOW_PERSISTENCE_FAILED` | transaction | persist-outbox | No fue posible registrar los eventos de la transición. |
| `WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED` | preparation | read-radicacion-state | No fue posible consultar el estado de Radicación necesario. |
| `WORKFLOW_RADICACION_UPDATE_FAILED` | transaction | update-radicacion | No fue posible actualizar el estado de Radicación. |
| `WORKFLOW_REQUEST_INVALID` | request | bind-request | La solicitud de terminación no pudo validarse. |
| `WORKFLOW_RESOURCE_CLEANUP_FAILED` | según fallo principal | dispose-resources | Falló la liberación de recursos después del error principal; la causa principal se conserva. |
| `WORKFLOW_RESPONSE_BIND_FAILED` | transaction | bind-response | No fue posible registrar el enlace de la respuesta aplicable. |
| `WORKFLOW_ROLLBACK_FAILED` | transaction | rollback | No fue posible confirmar la reversión de la transacción fallida; fallo secundario, sin sustituir la causa principal. |
| `WORKFLOW_STATE_INSERT_FAILED` | transaction | create-state | No fue posible registrar el nuevo estado de la transición. |
| `WORKFLOW_TASK_CLOSE_FAILED` | transaction | close-source | No fue posible registrar el cierre del estado de origen. |
| `WORKFLOW_TASK_QUERY_FAILED` | transaction | lock-task | No fue posible consultar y bloquear el estado de la tarea. |
| `WORKFLOW_UNEXPECTED_FAILURE` | preparation | prepare-termination | No fue posible preparar la terminación. |

## Alarmas posteriores al commit

Estas alarmas conservan HTTP 200 y la transición confirmada; su descripción aparece en Metadata. No se presentan como errores de registro ni se altera el DTO de éxito.

| Código de alarma | Significado |
|---|---|
| `EMAIL_NOTIFICATION_ERROR` | Falló la solicitud de notificación después del commit; consultar diagnóstico seguro. |
| `EMAIL_NOTIFICATION_WARNING` | Alarma de notificación no clasificada con mayor precisión; la transición está confirmada. |
| `EMAIL_NOTIFICATION_NOT_CONFIGURED` | No está configurada la notificación para esta operación. |
| `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE` | No están disponibles los datos requeridos para notificar. |
| `EMAIL_NOTIFICATION_NO_RECIPIENT` | No se encontró destinatario para notificar. |
| `EMAIL_PARTIAL_SUCCESS` | La solicitud de notificación tuvo un resultado parcial. |
| `EMAIL_DISPATCH_PERSISTED_WARNING` | La solicitud de notificación quedó conservada con una alarma. |
| `EMAIL_DISPATCH_REJECTED` | No fue posible confirmar la solicitud de notificación. |

## Capturas reales y cambios observables

- Lector ausente Normal/Final: antes 503, ahora 409 con WORKFLOW_DOCUMENT_READER_MISSING.
- Fallo real de consulta por esquema incompatible: HTTP 500, operación read-identity-permissions y descripción de esquema, sin columna/SQL crudos.
- Fallo real al registrar auditoría: HTTP 500, WORKFLOW_AUDIT_INSERT_FAILED y descripción de esquema; snapshot idéntico al anterior por rollback.
- Segunda resolución de conectores: el adaptador interno ya no transforma fallo técnico en lista vacía/409. Devuelve error técnico 500 con causa; cubierto por regresión de resolver y servicio.
- Éxito/replay y RESPONSE_REQUIRED/INCOMPLETE/APPROVAL_PENDING mantienen su HTTP/Code.

Las respuestas completas sanitizadas están en [live-workflow.json](evidencias/live-workflow.json). El host integrado Production cubre además causas conocidas/desconocidas, lectores controlados y fallos secundarios serializados.
