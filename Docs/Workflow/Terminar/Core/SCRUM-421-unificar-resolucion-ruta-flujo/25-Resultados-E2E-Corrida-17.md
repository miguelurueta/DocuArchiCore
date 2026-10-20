# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T22:49:14.562Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Flujo positivo consistente | GET 200; Conectores [318] | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Preview sin escrituras | GET 200; Conectores [318] | APROBADO | GET debe conservar los estados y conteos de auditoría, idempotencia y outbox. |
| Flujo cambia después del preview | Preview previo 200, conectores [318]; GET 409; POST 409; Conectores []; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Tras un GET válido, los datos adicionales dejan de coincidir con el estado; GET y POST deben rechazar con 409 de configuración. |
| Revalidar permiso después del preview | Preview previo 200, conectores [318]; GET 200; POST 409; Conectores []; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | El conector visible deja de autorizar al usuario; POST con el mismo token e ID debe rechazar sin transición. |
| Conector ya no disponible | Preview previo 200, conectores [318]; GET 200; POST 409; Conectores []; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | POST debe responder 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE y conservar la persistencia. |
| Contexto falso enviado por el cliente | Preview previo 200, conectores [318]; GET 200; Conectores []; (first(...) \|\| []).map is not a function | failed | El DTO prohíbe campos adicionales: enviar usuario, grupo, ruta, actividad, flujo, fuente o alias debe rechazarse con 400, sin transición. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: (first(...) \|\| []).map is not a function.
Configuración aislada: **cleaned**; 4 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
Diagnóstico del fallo de captura: CompleteWorkflowTaskRequestDto declara JsonUnmappedMemberHandling.Disallow. El ejecutor esperaba una lista de errores funcionales y falló al recibir errors como objeto de validación. El HTTP de ese POST no quedó guardado antes del fallo del parser; no se infiere ni se acredita. La nueva ejecución focal debe guardar el HTTP 400, el detalle del campo desconocido y la comparación de persistencia.
