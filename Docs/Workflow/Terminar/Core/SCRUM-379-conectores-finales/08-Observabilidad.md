# Observabilidad verificada

El controller registra al completar: etapa `Controller`, `requestId`, tarea, usuario Workflow y estado tipado. Ante excepción inesperada registra etapa, `requestId`, tarea y el código sanitizado `WORKFLOW_TRANSACTION_UNEXPECTED_ERROR`; el template no incluye `ex.Message`, SQL ni conexiones.

El servicio registra la preparación resuelta (operación, tarea, usuario y conector), fallos de persistencia outbox y rollback inesperado. No todas las etapas de la secuencia tienen un log propio; los diagramas describen control de flujo, no una traza garantizada línea por línea.

## Fases y errores

El catálogo de errores distingue final ausente/ambigua, conflicto, evento inválido, atomicidad, preparación y fallo inesperado. Los resultados funcionales se traducen sin usar texto de excepción.

Se distinguen configuración final ausente y ambigua. El resultado canónico registra operación, tarea cerrada, estado creado, actualización DA, modo de consistencia y auditoría.

Para eventos configurados, el intent conserva fase, correlación, tarea, conector, usuario y estado creado. En la composición DI revisada el catálogo y el outbox están deshabilitados: el catálogo produce una colección vacía; el repositorio deshabilitado solo admite cero intents. `WorkflowOutboxDispatcher` no se ejecuta dentro del endpoint.
