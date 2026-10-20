# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T20:25:15.161Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Grupo actual sin acceso al conector de Ruta | GET 200; POST 409; Conectores []; Restauración comprobada; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Con el mismo JWT y token de estado, GET debe excluir el conector y POST rechazarlo con 409 según el grupo vigente en MySQL. |
| Nuevo grupo que conserva el conector autorizado | GET 200; POST 200; Estado creado 2689; Actividad destino 92, usuario NULL comprobado: sí, flujo 0; Conectores [1]; Restauración comprobada | APROBADO | Con el mismo token de estado e ID de conector, GET y POST deben permitir la transición si el grupo actual sigue habilitando el origen. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2690 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Cambios temporales de grupo: **restored**; residuos de configuración: **0**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
