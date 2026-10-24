# Contrato y catálogo definitivo local — SCRUM-416

Endpoint existente POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar. Implementado, probado y mergeado; Jira Finalizado. Evidencia en evidencias/closure.json. Request.IdTareaWorkflow sigue opcional y se ignora como autoridad. Los nombres JSON reales conservan PascalCase dentro de data/meta/errors y nombres externos success/message/data/meta/errors. data.IdTareaWorkflow admite null explícito.

El significado de message permanece descripción controlada + Code + requestId. El usuario recibe errors[].UserMessage; diagnóstico técnico en meta.Metadata. No usar message como una nueva clave de máquina. Conserva códigos previos salvo nuevo MODULE_TYPE_UNSUPPORTED; FORBIDDEN cambia400→403 por requisito del ticket.

## Códigos públicos implementados

Prefijo de cada sufijo: `RADICACION_TOMAR_PENDIENTE_`. Cada fila es una descripción controlada real del catálogo runtime. Todos tienen UserMessage; los delegados desconocidos se normalizan al código público de la operación.

| Sufijo Code | HTTP | UserMessage / significado | Acción |
|---|---|---|---|
| `ACTIVE_EXISTS` | 400 | Tarea asignada para gestion y asignacion, debe terminar la tarea actual o subirla a estado pendiente para continuar con la asignacion. | Terminar o enviar a pendiente el activo actual. |
| `ALREADY_ACTIVE` | 400 | El radicado ya esta activo para gestion documental. | Actualizar contexto antes de repetir. |
| `CLAIM_INVALID` | 400 | No fue posible identificar el usuario autenticado. | Revisar sesión y acceso. |
| `CONCURRENCY` | 400 | El radicado cambio de estado antes de completar la operacion. | Actualizar contexto antes de repetir. |
| `FORBIDDEN` | 403 | No tiene permisos para tomar este radicado pendiente. | Revisar sesión y acceso. |
| `INVALID_STATE` | 400 | Solo se pueden tomar radicados en estado pendiente. | Actualizar contexto antes de repetir. |
| `NOT_FOUND` | 400 | No se encontro el radicado pendiente solicitado. | Actualizar contexto antes de repetir. |
| `REPOSITORY_ERROR` | 400 | No fue posible consultar o guardar el cambio del radicado pendiente. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `UNEXPECTED` | 400; catch HTTP500 | No fue posible tomar el radicado pendiente. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `VALIDATION` | 400 | No fue posible validar los datos o la configuración requerida para tomar el radicado. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `MODULE_TYPE_UNSUPPORTED` | 400 | El trámite no permite tomar este radicado pendiente. Revise su configuración. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_ACTIVITY` | 400 | No se encontró una actividad inicial válida para el flujo. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_ALIAS_REQUIRED` | 400 | No fue posible identificar la configuración Workflow requerida. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_CABINET` | 400 | El trámite no tiene un gabinete Workflow válido. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_CREATE` | 400 | No fue posible confirmar el registro de la tarea Workflow. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_ERROR` | 400 | No fue posible preparar el flujo documental para tomar el radicado. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_FLOW` | 400 | El trámite no tiene un flujo Workflow válido. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_GROUP` | 400 | No fue posible resolver el grupo o su actividad Workflow. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_ROUTE` | 400 | No fue posible resolver la ruta Workflow del trámite. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |
| `WORKFLOW_USER` | 400 | No fue posible resolver el usuario Workflow relacionado. | Soporte revisa configuración y RequestId; comprobar estado antes de repetir una escritura. |

## Códigos técnicos implementados

Mismo prefijo. TechnicalCode no reemplaza errors[].Code. Para rechazos funcionales sin excepción se reutiliza el Code público y su descripción de la tabla anterior; no se inventa fallo SQL. Stage/Operation identifican la frontera. TechnicalDetail usa textos permitidos antes de cualquier límite de longitud; nunca ex.Message.

| Sufijo TechnicalCode | TechnicalDetail controlado | Interpretación / acción |
|---|---|---|
| `DB_ROW_COUNT_INVALID` | La actualización afectó una cantidad inesperada de registros. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_COMMIT_OUTCOME_UNKNOWN` | No fue posible confirmar el resultado de la transacción. Compruebe el estado antes de repetir el registro. | Verificar persistencia; no repetir automáticamente una creación. |
| `DB_TIMEOUT` | El servicio de datos no completó la operación en el tiempo disponible. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_SCHEMA_MISMATCH` | La estructura de datos no coincide con la consulta requerida. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_PERMISSION_DENIED` | El servicio de datos rechazó el permiso requerido por la operación. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_CONNECTION_FAILED` | No fue posible establecer o mantener la conexión con el servicio de datos. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DEPENDENCY_FAILURE_UNCLASSIFIED` | Una dependencia no pudo completar la operación indicada; la causa específica no está disponible. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_QUERY_FAILED` | No fue posible completar la consulta requerida para tomar el radicado. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_UPDATE_FAILED` | No fue posible guardar el cambio de estado del radicado. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `WF_REGISTRATION_FAILED` | No fue posible completar el registro de la tarea Workflow. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `UNEXPECTED_FAILURE` | No fue posible completar la operación por un fallo no clasificado. | Usar Operation y RequestId; causa específica sólo si existe evidencia de proveedor. |
| `DB_ROLLBACK_FAILED` | No fue posible confirmar la reversión de la transacción. | Fallo secundario observado; no sustituir causa principal ni afirmar reversión completa. |
| `DB_TRANSACTION_DISPOSE_FAILED` | No fue posible completar el cierre de la transacción. | Fallo secundario observado; no sustituir causa principal ni afirmar reversión completa. |
| `DB_CONNECTION_DISPOSE_FAILED` | No fue posible completar el cierre de la conexión. | Fallo secundario observado; no sustituir causa principal ni afirmar reversión completa. |

MySQL1054/1146 se clasifica como estructura incompatible;1044/1045/1142 como permisos del servicio de datos;1042/2002/2003/2006 como conexión;1205/3024 como tiempo. TimeoutException también es timeout. No se infiere causa leyendo texto del proveedor. Una excepción no clasificada mantiene operación y descripción controlada. El catálogo no promete todos los códigos de proveedor reproducidos.

## Estructura diagnóstica y fallos secundarios

Metadata contiene Stage,Operation,TechnicalCode,TechnicalDetail. Si hubo intento de commit incluye CommitConfirmed; SecondaryErrors contiene únicamente secundarios observados con Operation/TechnicalCode/TechnicalDetail. Limpieza fallida tras commit confirmado no significa rollback ni invita a repetir creación. DA/WF no forman una transacción distribuida.

Cero filas actualizadas → CONCURRENCY; más de una → REPOSITORY_ERROR con DB_ROW_COUNT_INVALID. Consulta fallida no equivale a NOT_FOUND. No se emite WF_TASK_ID_INVALID: la ausencia de ID positivo mantiene el código público WORKFLOW_CREATE compatible.

## Ejemplos reales y cobertura

[Capturas HTTP con login real](evidencias/live-tomar-pendiente.json): módulo3 tarea null, reutilización/recuperación2, módulos no soportados, pertenencia/plantilla403, estado/activo, fallo de consulta, fallo de registro con rollback y fallo de update. Incluye RequestId y snapshots. [Integración HTTP/MySQL](evidencias/mysql-http-results.json) usa autenticación simulada declarada. Ninguna captura histórica322 se presenta como416.

Pruebas de catálogo recorren todos los códigos públicos y rechazan Message/UserMessage/Field sensibles. HTTP Production prueba causa conocida/desconocida, resultado fallido sin throw y secundarios; logs y respuesta correlacionados. Los catálogos de esta página se contrastan con los códigos runtime antes de aprobación. Auth y model binding del framework conservan su contrato; este catálogo corresponde a los errores construidos por el recorrido tomar, sin migración global del middleware.
