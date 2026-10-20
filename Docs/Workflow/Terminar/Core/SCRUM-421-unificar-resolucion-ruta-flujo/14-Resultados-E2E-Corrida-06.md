# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T16:07:33.041Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Preview inicial de Flujo | HTTP 200 | APROBADO | Comprueba el token numérico y el conector visible. |
| Ruta: ambos valores de flujo son cero | HTTP 200 | APROBADO | Debe consultar Ruta y conservar la persistencia. |
| Sin autenticación | GET 401; POST 401 | APROBADO | GET y POST deben denegar acceso con 401. |
| ID de tarea cero | GET 400; POST 400; WORKFLOW_TASK_ID_INVALID; WORKFLOW_REQUEST_INVALID | APROBADO | GET y POST deben rechazar con sus códigos de solicitud inválida. |
| TokenVersion cero | HTTP 400; WORKFLOW_REQUEST_INVALID | APROBADO | Debe rechazar el POST sin transición. |
| Terminar por Ruta | HTTP 200; Sucesor 2663, actividad 92, grupo 45 | APROBADO | El destino persistido debe coincidir con el preview; en este caso se asigna a grupo. |
| Repetir la operación confirmada | HTTP 200 | APROBADO | Debe devolver el mismo resultado sin duplicar estados ni efectos registrados. |
| Flujo positivo consistente | GET 200 | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Dos estados activos seleccionados | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar la ambigüedad sin elegir un estado arbitrario. |
| Sin fila de datos adicionales | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar por configuración incompleta. |
| Dos filas de datos adicionales | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar la ambigüedad sin transición. |
| Actividad de otro flujo | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar la contradicción con el flujo del estado. |
| Actividad Workflow contradictoria | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | La actividad del estado debe coincidir con la registrada en el flujo. |
| Conector de otro usuario | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe excluirlo del GET y rechazar su selección en POST. |
| Conector de otro flujo | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe excluirlo del GET y rechazar su selección en POST. |
| Conector de otra actividad origen | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe excluirlo del GET y rechazar su selección en POST. |
| Destino de flujo inexistente | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe excluir el conector y rechazar su selección. |
| Destino perteneciente a otro flujo | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe excluir el conector y rechazar su selección. |
| Destino Workflow contradictorio | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe excluir el conector cuyo destino no coincide con la actividad de flujo. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: The expression evaluated to a falsy value:    assert.ok(otherRoute>0) .
Clon de Ruta 1026: **cleaned**.
Configuración aislada: **cleaned**; 6 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
