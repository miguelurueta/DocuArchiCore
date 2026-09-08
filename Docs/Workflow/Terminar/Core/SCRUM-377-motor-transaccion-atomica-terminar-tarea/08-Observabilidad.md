# Observabilidad end-to-end
## Correlación y sanitización

Cada petición produce un `requestId` y registra como máximo fase, id de tarea, usuario
Workflow, código de resultado y duración. No se registran `Idempotency-Key`, token de
preview, cuerpo, SQL, credenciales, cadenas de conexión ni contenido documental.

## Fases y señales

| Fase | Señal segura | Uso operativo |
|---|---|---|
| Preconditions / Resolve | código funcional y duración | Identificar rechazo antes de una transacción. |
| Topology gate | estado de G-01 sin secretos | Detectar configuración no elegible. |
| Begin / CloseTask / CreateSuccessor | fase y resultado tipado | Seguir la transición sin exponer datos internos. |
| UpdateRadicacion | aplicable / no aplicable / fallo | Verificar que DA sólo cambia cuando el plan lo ordena. |
| Audit / Commit / Rollback | fase final y código | Correlacionar confirmación o reversa completa. |

## Métricas y alertas

Medir conteos por código HTTP y de error, duración por fase, replays idempotentes,
conflictos de hash o concurrencia, rechazos por G-01/G-04 y rollbacks. Alertar sobre un
aumento de 503, rollbacks inesperados o intentos repetidos de cerrar la misma tarea.
No usar campos sensibles como etiquetas de métricas.
