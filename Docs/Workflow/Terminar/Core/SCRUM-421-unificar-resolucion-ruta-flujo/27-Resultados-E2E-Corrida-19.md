# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T23:16:24.149Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Ruta: ambos valores de flujo son cero | HTTP 200 | APROBADO | Debe consultar Ruta y conservar la persistencia. |
| Destino ordinario por grupo | HTTP 200; Sucesor 2697, actividad 92, grupo 45 | APROBADO | POST debe crear el estado en la actividad prevista, con usuario NULL, grupo destino único y flujo cero. |
| Repetir la operación confirmada | HTTP 200 | APROBADO | Debe devolver el mismo resultado sin duplicar estados ni efectos registrados. |
| Auditoría única después de repetir | HTTP 200; Auditorías: 1 | APROBADO | Repetir el POST confirmado debe devolver el mismo resultado y conservar exactamente un registro de auditoría. |
| Misma clave con contenido distinto | HTTP 409; WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD | APROBADO | Cambiar tokenVersion conservando la clave ya completada debe producir 409 de idempotencia sin escrituras adicionales. |
| Dos confirmaciones simultáneas | POST simultáneos: 200 / 409; Actividad destino 92, usuario NULL comprobado: sí, flujo 0 | APROBADO | Con claves distintas, solo una solicitud debe terminar la tarea; la otra debe rechazarse, dejando un único sucesor y una única auditoría. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2700 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Clon de Ruta 1047: **cleaned**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
