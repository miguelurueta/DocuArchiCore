# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-20T11:26:29.796Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Cancelar una solicitud en ejecución | Sin respuesta HTTP (transporte interrumpido); Solicitudes observadas esperando bloqueo: 2; cancelada: true; La consulta puede incluir al observador; exige repetición excluyéndolo | REQUIERE REPETICIÓN | Observar el POST real esperando el bloqueo de su estado desechable, cancelar el cliente y comprobar que no quedan escrituras confirmadas. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2726 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
