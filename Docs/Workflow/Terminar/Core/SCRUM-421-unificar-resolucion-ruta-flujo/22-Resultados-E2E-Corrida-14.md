# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T20:03:52.908Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Identidad Workflow ausente | GET 403; POST 403; Identidades actuales []; Restauración comprobada; WORKFLOW_TASK_ACCESS_DENIED | APROBADO | Sin relación actual con Gestión, GET y POST deben denegar acceso con 403 aunque el JWT siga vigente. |
| Dos identidades para Gestión | GET 409; POST 409; Identidades actuales [137, 211]; Restauración comprobada; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | GET y POST deben rechazar la configuración ambigua con 409. |
| Grupo del usuario NULL | GET 409; POST 409; Identidades actuales [137]; Restauración comprobada; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | GET y POST deben rechazar la configuración incompleta con 409. |
| Usuario del JWT desactualizado | GET 403; POST 403; Identidades actuales [211]; Restauración comprobada; WORKFLOW_TASK_ACCESS_DENIED | APROBADO | La relación actual de base de datos debe prevalecer; el antiguo propietario no conserva acceso por su JWT. |
| Pérdida de autorización tras GET | GET 403; POST 403; Identidades actuales []; Restauración comprobada; WORKFLOW_TASK_ACCESS_DENIED | APROBADO | Después de un preview válido, retirar la relación actual debe impedir confirmar sin modificar la tarea. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2685 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Restauración del usuario y verificación del grupo originales: **restored**; residuos de usuario desechable: **0**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
