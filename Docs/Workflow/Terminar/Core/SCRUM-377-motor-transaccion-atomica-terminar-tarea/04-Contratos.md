# Contratos de dominio
El request sólo contiene `tokenVersion` y exactamente una selección: `idConector` manual,
o `policyVersion` más `managedDestinationPreviewToken`. `Idempotency-Key` llega por header.
El servidor añade tarea de ruta, usuario Workflow, clave compuesta y hash SHA-256 antes
del mapeo al comando; esos campos no aparecen en JSON.

El resultado confirmado incluye tarea cerrada, sucesora opcional, indicador de DA,
`AtomicRequired` e identificador de auditoría. Un reintento compatible devuelve dicho
resultado canónico sin una segunda transición.

| Código | HTTP | Efecto |
|---|---:|---|
| `WORKFLOW_ATOMICITY_UNAVAILABLE` | 503 | Sin UoW ni escritura. |
| `WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE` | 503 | Sin UoW; falta lector confiable. |
| `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | 404 | Sin cambio o rollback. |
| `WORKFLOW_TASK_ACCESS_DENIED` | 403 | Sin cambio. |
| Conector, concurrencia o idempotencia | 409 | Sin segunda transición. |
| Reglas / operación no soportada | 422 | Sin cambio. |
| Error inesperado | 500 | Rollback y mensaje sanitizado. |
