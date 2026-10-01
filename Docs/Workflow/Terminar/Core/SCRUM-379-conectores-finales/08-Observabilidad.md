# Observabilidad

Los logs del servicio y controller registran etapa, `requestId`, tarea, usuario Workflow, estado de resultado y código sanitizado. No incluyen excepciones crudas ni datos de conexión.

## Fases y errores

Las fases observables incluyen preparación, validación `BeforeFinalization`, rollback, persistencia outbox y finalización. Cada error se traduce mediante catálogo; ausencia/ambigüedad final, conflicto y fallo inesperado son distinguibles sin filtrar detalles internos.

Se distinguen configuración final ausente y ambigua. El resultado canónico registra operación, tarea cerrada, estado creado, actualización DA, modo de consistencia y auditoría.

Para eventos configurados, el outbox conserva `AfterFinalization`, correlación, tarea, conector, usuario y el estado creado. Si el catálogo está deshabilitado, la colección de intents queda vacía y la transición no inventa trabajo posterior.
