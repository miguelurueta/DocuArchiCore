# SCRUM-390 — Contrato API

## Claim

El backend consume `usuarioid` y `defaulaliaswf` mediante `ICurrentUserService`; nunca acepta equivalentes desde el request.

## Codigos HTTP y Codigos Funcionales

La tabla siguiente relaciona cada código HTTP con su código funcional estable.

## Sanitizacion

El factory sólo publica mensajes del catálogo y normaliza `requestId`; no incorpora excepciones, SQL, rutas, tokens ni conexiones.

`GET /api/workflow/tareas/{idTarea}/transiciones` requiere autenticación. No admite body, alias, usuario, grupo, ruta o actividad aportados por cliente.

Éxito 200: `AppResponses<WorkflowTransitionPreviewDto>` con `success=true`, `meta.status=success`, `meta.requestId`, ruta efectiva y conectores. `connectorSource` sólo vale `Ruta` o `Flujo`; `tokenVersion` es un `Int64` serializado como JSON number y coincide exactamente con el `StateId` activo seleccionado. Un `StateId <= 0` produce 409.

El cliente debe enviar ese mismo número, sin conversión, en `POST /api/workflow/tareas/{idTarea}/terminaciones`. El servidor relee y bloquea la tarea y compara nuevamente `StateId == tokenVersion`; el campo controla concurrencia, no autenticación ni autorización.

| HTTP | Código | Condición |
|---:|---|---|
| 400 | `WORKFLOW_TASK_ID_INVALID` | `idTarea <= 0`. |
| 401 | Middleware | Principal no autenticado, si el host configura un esquema. |
| 403 | `WORKFLOW_TASK_ACCESS_DENIED` | Contexto o propietario no autorizado. |
| 404 | `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | Tarea ausente, no seleccionada, finalizada o inactiva. |
| 409 | `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` | Configuración ausente, ambigua o inválida. |
| 500 | `WORKFLOW_PREVIEW_UNEXPECTED_ERROR` | Fallo inesperado sanitizado. |

Compatibilidad: no se exponen `TransitionKind`, prioridad, anexo obligatorio, nombres de tablas, alias, conexiones, usuarios/grupos destino ni SQL.
