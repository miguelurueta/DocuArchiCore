# Documento Tecnico Frontend

SCRUM-288 no requiere cambios de frontend.

## Impacto Para UI

| Area | Impacto |
|---|---|
| Contratos HTTP | Sin cambios. |
| Campos JSON | Sin cambios. |
| Estados visibles | Sin cambios directos. |
| Tool-calling | Se beneficia de persistencia preparada, sin modificar shape de respuesta. |

## Consideraciones

Si una pantalla administrativa futura expone backfill, reindex o retry, debe consumir endpoints operativos de una tarea posterior y mostrar `operation_id`, `operation_status`, conteos y errores sanitizados.

