# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T23:43:19.439Z. Estado de la corrida: **passed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Ruta: ambos valores de flujo son cero | HTTP 200 | APROBADO | Debe consultar Ruta y conservar la persistencia. |
| Conector de otra Ruta | GET 200; POST 409; Conectores [1]; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | El conector desechable con otra ruta debe excluirse del GET y rechazarse con 409 en POST. |
| Conector de otra actividad origen de Ruta | GET 200; POST 409; Conectores [1]; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | Solo los conectores del origen vigente deben poder seleccionarse. |
| Destino perteneciente a otra Ruta | GET 200; POST 409; Conectores [1]; WORKFLOW_CONNECTOR_NOT_AVAILABLE | APROBADO | El JOIN debe excluir el destino ajeno a la ruta y POST debe rechazar el conector sin escrituras. |
| Flujo positivo consistente | GET 200; Conectores [320] | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Agregar otro conector después del preview | GET 200; POST 200; Destino: actividad 152, actividad de flujo 223, flujo 35, responsables 190/190; Conectores [320, 321] | APROBADO | El conector seleccionado conserva su ID y permiso; añadir otra opción debe permitir confirmar con el mismo token. |
| Renombrar el destino después del preview | GET 200; POST 200; Destino: actividad 152, actividad de flujo 223, flujo 35, responsables 190/190; Conectores [320] | APROBADO | El cambio de nombre no debe invalidar el conector vigente ni impedir persistir su destino. |
| Paridad de Flujo GET y POST | GET 200; POST 200; Destino: actividad 152, actividad de flujo 223, flujo 35, responsables 190/190; Conectores [320] | APROBADO | El conector y regla de correo mostrados deben corresponder al destino de flujo persistido por POST. |
| Destino virtual de usuario responsable | GET 200; POST 200; Destino: actividad 152, actividad de flujo 223, flujo 35, responsables 190/190; Conectores [320] | APROBADO | Con metadatos USUARIORESPONSABLE, POST debe resolver y persistir al responsable actual. |
| Límite de notificaciones | GET 200; POST 200; Destino: actividad 152, actividad de flujo 223, flujo 35, responsables 190/190; Conectores [320] | APROBADO | El conector exige correo y la transición funciona con el despachador deshabilitado; no acredita entrega de correo ni eventos de outbox. |
| Activar un requisito después del preview | Preview previo 200, conectores [320]; GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | POST debe volver a evaluar el requisito y rechazar sin transición cuando no puede validarlo. |
| Requisito documental sin lector disponible (Estado_soicita_autorizacion) | GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria. |
| Requisito documental sin lector disponible (Estado_soicita_autorizacion_firma_digital) | GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria. |
| Requisito documental sin lector disponible (Estado_copia_estructura) | GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria. |
| Requisito documental sin lector disponible (Estado_asigna_expediente) | GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria. |
| Requisito documental sin lector disponible (estado_firma_digital) | GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria. |
| Requisito documental sin lector disponible (Estado_copia_estructura_total) | GET 200; POST 503; Conectores [320]; WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE | APROBADO | Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria. |
| Versión desactualizada | HTTP 409; HTTP 409; WORKFLOW_TASK_CONCURRENCY_CONFLICT | APROBADO | POST debe rechazar con conflicto 409 sin realizar la transición. |
| Transición normal | HTTP 200; HTTP 200; Estado creado 2713 | APROBADO | POST debe persistir el destino y responsable esperados. |

## Limpieza

Clon principal: **passed**.
Clon de Ruta 1050: **cleaned**.
Configuración desechable de filtros de Ruta: **cleaned**; 5 registros identificados.
Configuración aislada: **cleaned**; 6 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
