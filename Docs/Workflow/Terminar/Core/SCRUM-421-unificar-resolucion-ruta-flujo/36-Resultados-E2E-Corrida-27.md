# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-20T12:08:19.631Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Flujo positivo consistente | GET 200; Conectores [322] | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Responsable virtual de radicación | GET 200; POST 200; Destino: actividad 159, actividad de flujo 225, flujo 36, responsables 137/137; Conectores [322] | APROBADO | Resolver al usuario mediante las relaciones reales del radicado y persistirlo como responsable del destino. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2735 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Configuración aislada: **cleaned**; 5 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
