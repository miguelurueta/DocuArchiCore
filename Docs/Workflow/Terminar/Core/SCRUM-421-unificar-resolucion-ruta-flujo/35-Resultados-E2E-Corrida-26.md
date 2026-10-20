# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-20T11:49:56.084Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Orden por nombre frente a prioridad | GET 200; Conectores [45, 46] | APROBADO | A debe preceder a Z aunque sus prioridades numéricas sean 100 y 1 respectivamente. |
| ID de conector cero persistido | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | La lista completa debe rechazarse con 409 de configuración y POST de otro ID válido tampoco debe ejecutar. |
| Cambio administrativo de grupo destino | GET 200; POST 409; Conectores [46, 47]; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Eliminar el conector anterior y crear otro hacia un grupo distinto debe invalidar el ID anterior sin sustituirlo automáticamente. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2731 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Configuración de orden, ID cero y sustitución: **cleaned**.
Clon 1065: **cleaned**.
Restauración de la relación del usuario: **passed**.
Cambios temporales de grupo: **restored**; residuos de configuración: **0**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
