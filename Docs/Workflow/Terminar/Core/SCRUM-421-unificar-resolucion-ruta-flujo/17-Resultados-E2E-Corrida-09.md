# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T17:24:08.400Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Error real de persistencia en GET | HTTP 500; WORKFLOW_PREVIEW_UNEXPECTED_ERROR | APROBADO | Debe devolver 500 con identificador de solicitud, sin exponer SQL ni detalles internos y sin modificar estados. |
| Error real de persistencia en POST | HTTP 500; WORKFLOW_TRANSACTION_UNEXPECTED_ERROR | APROBADO | Debe devolver 500 sin detalles internos ni una transición parcial. |
| Responsables contradictorios | GET 403; POST 403; WORKFLOW_TASK_ACCESS_DENIED | APROBADO | GET y POST deben denegar acceso cuando los dos campos de responsable no coinciden. |
| Tarea inexistente | GET 404; POST 404; WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE | APROBADO | GET y POST deben devolver 404 y conservar la ausencia de la tarea. |
| Flujo negativo en datos adicionales | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar la configuración persistida con 409 sin transición. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Datos para errores de persistencia: **cleaned**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
