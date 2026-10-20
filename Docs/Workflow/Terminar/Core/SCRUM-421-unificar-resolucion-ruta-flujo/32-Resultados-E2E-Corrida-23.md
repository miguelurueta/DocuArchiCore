# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-20T11:13:06.748Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Destino administrado desde Radicación | GET 200; POST 200; Repetición 200; Estado creado 2722; Sucesor 2722, actividad 91, grupo ver JSON | APROBADO | La política real debe emitir el preview firmado y permitir terminar sin conector, actualizar Radicación y repetir sin duplicación. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2723 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Clones de Workflow y Radicación del destino administrado: **cleaned**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
