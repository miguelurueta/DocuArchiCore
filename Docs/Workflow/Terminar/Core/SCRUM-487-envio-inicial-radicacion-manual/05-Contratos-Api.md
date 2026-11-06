# SCRUM-487 — Contrato de envío inicial manual

POST `/api/workflow/tareas/{idTarea}/terminaciones`, autenticado, conserva request manual `tokenVersion`, `idConector`, cabecera `Idempotency-Key` y respuesta AppResponses. No requiere bandera ni identificadores DA del frontend. Antecedente de errores: [SCRUM-428](../SCRUM-428-propagacion-diagnostico-errores/05-Contratos-Api.md). Antecedente funcional: [Prompt 18](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md).

El código funcional y HTTP permanecen en las categorías existentes: configuración 409 (`WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`), acceso 403 (`WORKFLOW_TASK_ACCESS_DENIED`), concurrencia 409 (`WORKFLOW_TASK_CONCURRENCY_CONFLICT`). La causa técnica específica se publica en `meta.Metadata.TechnicalCode/TechnicalDetail`, junto con Stage y Operation; RequestId correlaciona respuesta y log también en Production.

| Código técnico | Descripción | Motivo | Acción recomendada |
|---|---|---|---|
| `WORKFLOW_RADICACION_LINK_MISSING` | No se acredita vínculo inicial DA. | Marcador de Radicación sin vínculo o alias verificable. | Revisar asignación/vínculo; no inventar registros. |
| `WORKFLOW_RADICACION_LINK_AMBIGUOUS` | No hay contexto único. | Múltiples vínculos o relaciones de configuración/permiso. | Corregir la ambigüedad sin elegir arbitrariamente. |
| `WORKFLOW_RADICACION_OWNER_MISMATCH` | Actor sin autorización DA suficiente. | Radicador, relación inversa o permiso de plantilla incompatible. | Revisar identidad y permiso del actor autenticado. |
| `WORKFLOW_RADICACION_PENDING` | Radicado pendiente. | Estado DA 1 en el origen inicial. | Tomar el pendiente desde Radicación antes de enviarlo. |
| `WORKFLOW_RADICACION_INITIAL_CONTEXT_INVALID` | Procedencia inicial incoherente. | Historial/estado/marcador no acredita el primer envío activo. | Revisar historial y vínculo, sin reasignar ni reparar automáticamente. |
| `WORKFLOW_RADICACION_CONFIGURATION_INVALID` | Modalidad manual no autorizada. | Plantilla/tipo/ruta no coherentes, tipo deshabilitado, gestión/cierre simple o dependencia ausente. | Revisar la configuración del trámite y composición DI. |
| `WORKFLOW_RADICACION_CONTEXT_CHANGED` | Cambió el contexto antes del commit. | Relectura bloqueada difiere del snapshot autorizado o aparece otro estado/vínculo. | Actualizar la pantalla y revisar el conflicto antes de repetir una intención nueva. |

Los descriptores son controlados: no incluyen datos documentales, SQL, tokens, clave de idempotencia ni mensajes crudos del proveedor. Los fallos de consulta conservan `WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED` y la causa tipada disponible; los de persistencia conservan `WORKFLOW_RADICACION_UPDATE_FAILED`. Los indicadores secundarios de rollback/cleanup se mantienen separados de la causa principal.

Cambio funcional intencional: marcador 0/1 con origen DA válido prepara DA 0→2 en Normal/Final. Marcador 1 sin dependencia/configuración verificable ahora devuelve rechazo de configuración 409 diagnosticado, en lugar de preparación genérica 503. Workflow puro y actividad posterior con DA=2 no actualizan DA. El recorrido gestionado conserva sus reglas.

Estado de evidencia: pruebas locales en curso; consultar 07 y 09 antes de interpretar este documento como aceptación integral o E2E aprobado.
