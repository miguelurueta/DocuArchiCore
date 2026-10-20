# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-20T01:21:38.601Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Destino administrado desde Radicación | GET 200; POST 200; Node test timed out after 3600000ms; incomplete assertions are not credited | failed | La política real debe emitir el preview firmado y permitir terminar sin conector, actualizar Radicación y repetir sin duplicación. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: Node test timed out after 3600000ms; incomplete assertions are not credited.
Clones de Workflow y Radicación del destino administrado: **cleaned**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
