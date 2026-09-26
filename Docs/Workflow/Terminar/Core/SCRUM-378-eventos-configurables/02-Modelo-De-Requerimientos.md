# Modelo de requerimientos

| Requisito | Decisión |
|---|---|
| Catálogo tipado | Sólo entradas aprobadas, versionadas, con feature flag y capacidad compatible. |
| BeforeTransition | Ejecuta antes de abrir la transacción de escritura; si veta, no cambia WF, DA, auditoría, idempotencia ni outbox. |
| AfterTransition | Se materializa como intent de outbox antes del commit; el dispatcher ejecuta luego del commit. |
| Concurrencia | El outbox debe usar lease persistido y compare-and-swap para que dos workers no ejecuten el mismo mensaje. |
| Idempotencia | La clave lógica combina evento, versión, transición e idempotency key de la operación. |
| Errores | `Code`, `UserMessage` y `requestId`; sin stack trace, SQL, rutas, secretos ni contenido documental. |
| HTTP | El cliente no selecciona handler, assembly, tipo de evento, feature flag ni payload arbitrario. |

