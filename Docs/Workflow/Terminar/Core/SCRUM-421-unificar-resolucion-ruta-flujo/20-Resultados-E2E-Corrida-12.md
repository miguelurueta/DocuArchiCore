# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T19:09:00.048Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Flujo positivo consistente | GET 200; Conectores [313] | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Orden ordinal de nombres | GET 200; Conectores [316, 313, 315, 314] | APROBADO | GET debe ordenar A_upper antes de Z_upper y de a_lower, conservando todos los conectores, independientemente del orden de inserción. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2682 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Configuración aislada: **cleaned**; 13 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
