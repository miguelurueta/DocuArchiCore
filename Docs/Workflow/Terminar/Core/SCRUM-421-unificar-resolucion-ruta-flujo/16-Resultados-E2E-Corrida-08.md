# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T16:43:41.064Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Flujo positivo consistente | GET 200 | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Duplicados equivalentes del JOIN | GET 200 | APROBADO | Debe devolver un solo conector por ID. |
| Duplicados con nombres contradictorios | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar toda la selección, sin lista parcial. |
| Nombre destino vacío | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar por configuración incompleta. |
| Flag configurado con valor 2 (Estado_evia_correo) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (Estado_soicita_autorizacion) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (Estado_soicita_autorizacion_firma_digital) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (Estado_copia_estructura) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (Estado_asigna_expediente) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (estado_firma_digital) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (estado_valida_balanceo) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| Flag configurado con valor 2 (Estado_copia_estructura_total) | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar GET y POST; no admite un flag distinto de 0 o 1. |
| IDs distintos con el mismo destino | GET 200 | APROBADO | Debe conservar las tres opciones, ordenadas por ID al coincidir el nombre. |
| Más de dos conectores | GET 200 | APROBADO | Debe conservar las tres opciones autorizadas. |
| Eliminar el conector mostrado | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | POST del ID anterior debe rechazarse, aunque el token de estado sea el mismo. |
| Flujo vacío con alternativa real de Ruta | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Debe devolver lista vacía y rechazar el conector de Ruta. |
| Recrear el mismo destino con otro ID | GET 200; POST 409; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | El ID eliminado debe seguir rechazado; no se sustituye por el nuevo. |
| Usuario fuente cero | GET 200; POST 200 | APROBADO | GET y POST deben permitir el conector global y persistir el destino esperado. |
| Usuario fuente NULL | GET 200; POST 200 | APROBADO | GET y POST deben permitir el conector global y persistir el destino esperado. |
| Usuario fuente efectivo | GET 200; POST 200 | APROBADO | GET y POST deben permitir el conector del usuario autenticado. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Configuración aislada: **cleaned**; 9 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
