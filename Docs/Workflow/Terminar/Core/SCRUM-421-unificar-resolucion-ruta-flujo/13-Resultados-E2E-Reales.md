# Resultados E2E reales — SCRUM-421

Ambiente y perfil de SCRUM-419 autorizados por el usuario. API local Kestrel compilada con SCRUM-421, MySQL real, correo deshabilitado, datos técnicos desechables. Se conserva cada intento; un fallo no se convierte retrospectivamente en aprobación.

Acumulado verificado hasta la corrida 28: **78/83 casos aprobados, 5 pendientes**, con limpieza comprobada. La [matriz legible de los 83 casos](38-Matriz-Resultados-Por-Caso.md) reúne resultado, explicación y evidencia por prueba. El índice vigente es `evidencias/coverage-status.json`. Los ocho flags inválidos constituyen un caso del catálogo con ocho variantes obligatorias; no se infla el total por repeticiones. Detalle posterior a los intentos de esta página: [corrida 06](14-Resultados-E2E-Corrida-06.md), [corrida 07](15-Resultados-E2E-Corrida-07.md), [corrida 08](16-Resultados-E2E-Corrida-08.md), [corrida 09](17-Resultados-E2E-Corrida-09.md), [corrida 10](18-Resultados-E2E-Corrida-10.md), [corrida 11](19-Resultados-E2E-Corrida-11.md), [corrida 12](20-Resultados-E2E-Corrida-12.md), [corrida 13](21-Resultados-E2E-Corrida-13.md) [corrida 14](22-Resultados-E2E-Corrida-14.md) y [corrida 15](23-Resultados-E2E-Corrida-15.md).

La corrida 10 falló antes de ejecutar la finalización: no encontró un conector final elegible para el perfil y las precondiciones del escenario. Su clon se eliminó y la evidencia fallida se conserva; no acredita el caso final ni aumenta el acumulado. La siguiente preparación crea configuración final exclusivamente desechable para probar la operación sin cambiar conectores operativos.

En la corrida 11, la finalización con configuración desechable pasó: GET/POST 200, estado final 2680 en actividad 97, usuario NULL, campos de flujo cero y replay 200 sin escrituras adicionales. La misma corrida falló después al preparar el orden: MySQL rechazó `A` por la clave `Nombre_Actividad_id_ruta` tras insertar `a` en ruta 9. Se limpiaron ambos bloques y el clon principal. La finalización cuenta con evidencia aprobada; el caso de orden sigue pendiente y el fallo global permanece registrado. Se ajustaron los nombres de la siguiente corrida a `a_lower`, `Z_upper` y `A_upper` con sufijo de tarea, sin cambiar la clave ni el esquema.

La corrida 12 aprobó el orden corregido: GET devolvió `A_upper_1037` (316), `DIR COMERCIAL` (313), `Z_upper_1037` (315), `a_lower_1037` (314), independientemente de su orden de inserción. También pasaron el token obsoleto (409) y la transición vigente (200, estado 2682). Los 13 registros de configuración desechables y las filas del clon principal quedaron en cero. Este resultado posterior acredita el orden; no cambia el fallo preservado de la corrida 11.

Las tareas 6.13 y 7.3 permanecen abiertas. Después de la corrida 12, el usuario autorizó expresamente modificar temporalmente y restaurar las relaciones del usuario Workflow 137 y el grupo 44. La corrida 13 falló antes de modificarlas porque el servidor no dispone de SHA2; su clon quedó limpio. La corrida 14 usó SHA1 y aprobó identidad ausente (403), duplicada (409), grupo NULL (409), claim desactualizado (403) y pérdida de autorización tras preview (403). Después de cada caso se comprobó la huella de la fila restaurada; al finalizar coincidieron las huellas originales de usuario y grupo, el auxiliar 211 quedó eliminado y el clon 1039 no dejó residuos. Los demás pendientes, incluidos casos defensivos impedidos por restricciones físicas y regresiones aún sin evidencia E2E completa, permanecen explícitos en el índice.

La corrida 15 aprobó los dos cambios reales de grupo con el mismo JWT: grupo sin acceso, GET 200 sin conectores y POST 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE; grupo que conserva autorización, GET 200 con conector 1 y POST 200, estado 2689 en actividad 92, usuario NULL y flujo 0. El usuario 137 quedó restaurado con huella idéntica y el grupo original 44 conservó su huella; el grupo temporal 98, actividad 150 y tareas desechables quedaron sin residuos. También pasaron token obsoleto y transición normal. La primera captura del intento se archivó antes de finalizar el hook de limpieza y no acredita limpieza; se conserva por trazabilidad. La captura definitiva attempt-15-group-changes-final-cleanup-passed.json acredita los conteos cero. El archivador ahora exige que termine ese hook antes de aceptar una captura.

La corrida 16 falló por timeout en la consulta MySQL previa al GET del flujo desechable; dejó cero residuos y no ejecutó los cinco casos nuevos. La corrida 17 acreditó cuatro casos nuevos: preview sin escrituras, fuente inconsistente después de preview (409 de configuración), revalidación del permiso vigente (409 de conector no disponible) y contrato de conector no disponible (409). El caso de contexto falso falló en el parser del ejecutor: el DTO existente prohíbe propiedades adicionales y su validación usa errors como objeto. Se corrigió el ejecutor para capturar esa respuesta y esperar 400, sin cambiar la API. No se convierte el intento fallido en aprobado. Detalles: [corrida 16](24-Resultados-E2E-Corrida-16.md) y [corrida 17](25-Resultados-E2E-Corrida-17.md). Ambos intentos terminaron con limpieza verificada.

La corrida 18 aprobó la repetición focal del contexto falso: preview inicial 200, conector retirado del conjunto autorizado para el usuario, y POST 400 con error de validación en $.idUsuarioWorkflow por propiedad no admitida. Se verificó que no cambió la persistencia. Esta respuesta es la validación automática del DTO, no WORKFLOW_CONNECTOR_NOT_AVAILABLE; no se le atribuye un código funcional inexistente. También pasaron token obsoleto (409) y transición normal (200). Configuración desechable y clon quedaron con cero residuos. [Resultado individual de la corrida 18](26-Resultados-E2E-Corrida-18.md). El fallo de captura de la corrida 17 permanece preservado; solo esta ejecución posterior acredita el caso. No se modificó código de producción ni el esquema para obtener estos resultados.

La corrida 19 aprobó cuatro casos nuevos sobre tareas desechables: destino ordinario (200, estado 2697, actividad 92, grupo 45, usuario NULL y flujo cero), auditoría única tras replay (una fila), misma clave con contenido distinto (409 WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD sin escrituras) y dos confirmaciones simultáneas con claves distintas (200/409 WORKFLOW_TASK_CONCURRENCY_CONFLICT, un sucesor, una auditoría y una operación de idempotencia). También pasaron Ruta consistente, replay, token obsoleto y transición normal. Los clones de Ruta 1047, concurrencia 1048 y el principal quedaron con seis conteos en cero cada uno. [Resultados por caso de la corrida 19](27-Resultados-E2E-Corrida-19.md). No hubo cambios de esquema, conectores operativos ni código de producción.

## Intento 01 — fixture heredado de SCRUM-419

Ejecución iniciada el 2026-10-19. Fixture original: tarea 978, estado 2597; clon desechable: tarea 1019, estado 2652.

| Prueba | Esperado | Observado real | Resultado y explicación |
|---|---|---|---|
| Preview GET del clon | 200 y opciones autorizadas | 409 `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`, requestId `082d79aaceea42de32b0117a6f16b77f` | **FALLÓ el escenario positivo**: el fixture heredado tiene estado en actividad 91, pero registro de actividad de flujo 192 asociado a actividad Workflow 137. |
| Token obsoleto y POST vigente | Rechazo 409 y terminación 200 respectivamente | No se ejecutaron: falló la precondición del preview | **NO EJECUTADOS**, no cuentan como aprobados. |
| Limpieza del clon | Cero residuos | 0 filas de la tarea en cabecera, estados, datos dinámicos, auditoría, idempotencia y outbox | **APROBADA**: seis comprobaciones reales de conteo. |

Diagnóstico SELECT: estado y fila dinámica tienen flujo 24; la actividad de flujo 192 también pertenece al flujo 24, pero refiere actividad Workflow 137 mientras el estado indica 91. El conector 300 parte de actividad 137 y registro 192. El rechazo concuerda con la regla estricta aprobada; no se modifica la tarea original para ocultar el problema.

Evidencia local preservada: `Tools/e2e-agent/reports/scrum-421-workflow-token-version-live/attempt-01-inconsistent-seed.json` y `.tmp/scrum421-diagnose.jsonl`. Duración del test: 217826 ms. No se ejecutaron cambios de esquema.

## Intento 02 — flujo positivo consistente

Evidencia fechada 2026-10-19T15:14:45.935Z. Clon: tarea 1020, estado 2653. Se ajustó únicamente la actividad del clon de 91 a 137, correspondiente al registro de actividad de flujo 192; la tarea original permanece intacta. Duración del test: 270211 ms.

| Prueba | Esperado | Observado real | Resultado y explicación |
|---|---|---|---|
| Consultar conectores | 200; versión numérica igual al estado persistido | 200; tokenVersion 2653; conector 300 de origen Flujo | **APROBADA**: se resolvió el flujo 24 del clon. RequestId `458f420bae550a0fbf78635c9e6c619f`. |
| Terminar con versión desactualizada | 409 y ninguna escritura de estado | 409 `WORKFLOW_TASK_CONCURRENCY_CONFLICT` al enviar 2654; snapshot de estados sin cambios | **APROBADA**: rechazó la versión distinta del estado seleccionado. |
| Terminar con la versión literal del GET | 200 y sucesor en el destino del conector | 200; estado creado 2654, actividad 134, actividad de flujo 196, responsable Workflow 190 en ambos campos | **APROBADA**: el GET y el POST coincidieron en el destino persistido. |
| Limpieza | Cero residuos | Seis conteos en cero: cabecera, estados, datos dinámicos, auditoría, idempotencia y outbox | **APROBADA**. |

Evidencia local: `Tools/e2e-agent/reports/scrum-421-workflow-token-version-live/attempt-02-positive-flow.json`. Son tres escenarios funcionales de una corrida real, no la aprobación de todo el catálogo. Los casos restantes permanecen pendientes hasta tener sus propias observaciones y comprobaciones.

## Intento 03 — rechazos con HTTP y persistencia real

Evidencia iniciada 2026-10-19T15:20:25.360Z. Clon desechable: tarea 1021, estado 2655. Cada caso modifica únicamente el clon, ejecuta GET y POST, compara estados y conteos de auditoría/idempotencia antes y después, y restaura el contexto entre casos.

| Prueba | GET real | POST real | Código funcional en ambos | Resultado y resumen |
|---|---|---|---|---|
| Tarea sin seleccionar | 404 | 404 | `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | **APROBADA**: no permite operar una asignación sin selección. |
| Tarea cerrada | 404 | 404 | `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | **APROBADA**: no permite terminar nuevamente una asignación cerrada. |
| Tarea de otro propietario | 403 | 403 | `WORKFLOW_TASK_ACCESS_DENIED` | **APROBADA**: aplica la propiedad real de la tarea. |
| Estado y datos dinámicos con flujos contradictorios | 409 | 409 | `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` | **APROBADA**: rechaza la inconsistencia sin recurrir a Ruta. |
| Actividad de flujo ausente | 409 | 409 | `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` | **APROBADA**: no ejecuta un flujo sin su actividad válida. |

Las cinco comparaciones de persistencia fueron iguales antes/después. Esto verifica estados, auditoría e idempotencia; no representa una huella de toda la base de datos.

La corrida terminó aprobada en 613546 ms: también repitió GET 200, versión obsoleta 409 y terminación vigente 200. El sucesor real fue el estado 2656, actividad 134, actividad de flujo 196 y responsable 190 en ambos campos. Limpieza aprobada: cero residuos en las seis tablas verificadas. Gate legacy comprobado en `false`, usuarios y grupos vacíos.

Evidencias preservadas en [evidencias/attempt-03-rejections.json](evidencias/attempt-03-rejections.json), junto con los intentos 01/02 y el esquema observado. Los ocho escenarios funcionales no equivalen a ocho filas completas del catálogo: el [reporte de integridad](evidencias/coverage-status.json) reconoce **5 casos completos y 78 pendientes**. Los tres escenarios heredados requieren todavía adaptar su evidencia al formato completo del catálogo, además de ejecutar el resto. La aceptación global y la revisión de arquitectura siguen pendientes.

## Intento 04 — flujo aislado; fallo de transporte

Se crearon únicamente registros desechables: flujo 25, actividades de flujo 197/198 y conector 302. El primer GET de ese flujo terminó con `ECONNRESET`, sin respuesta HTTP: **escenario fallido por transporte**, no aprobado funcionalmente. La preparación SQL prolongada dejó una conexión HTTP reutilizada inactiva.

La limpieza fue verificada: cero registros de esos cuatro IDs y cero residuos del clon en las seis tablas habituales. Evidencia: [attempt-04-transport-failed.json](evidencias/attempt-04-transport-failed.json).

Corrección del ejecutor: opción `disableKeepAlive` para esta corrida real; abre conexiones HTTP nuevas y no introduce reintentos automáticos del POST. El comportamiento del servidor no se modificó para resolver el fallo de transporte.

## Intento 05 — Ruta y contrato; aserción de destino a corregir

| Caso | Observado | Resultado |
|---|---|---|
| Ruta consistente, ambos flujos cero | GET 200, fuente Ruta y conector 1 | APROBADO; persistencia igual antes/después. |
| Sin autenticación | GET 401 y POST 401 | APROBADO; sin transición. |
| ID de tarea cero | GET 400 `WORKFLOW_TASK_ID_INVALID`, POST 400 `WORKFLOW_REQUEST_INVALID` | APROBADO; sin transición. |
| TokenVersion cero | POST 400 `WORKFLOW_REQUEST_INVALID` | APROBADO; sin transición. |
| Terminación Ruta | POST 200; creó estado 2660 en actividad 92 con flujo 0 | FALLÓ la aserción que exigía propietario individual positivo; el reporte no se convierte retrospectivamente en aprobado. |
| Replay | No ejecutado tras la aserción fallida | PENDIENTE. |

Diagnóstico: `WorkflowSuccessorDestinationResolver.ResolveOrdinaryAsync` admite un usuario explícito o un único grupo activo, de forma excluyente. Para Ruta sin usuario explícito, `WorkflowTerminationPreparationResolver` conserva usuario nulo y grupo resuelto. La prueba corregida debe consultar el grupo activo del destino y comprobar su coincidencia, además de usuario nulo, actividad y flujo persistidos. No corresponde exigir un usuario individual en todos los destinos.

Limitación de la captura anterior: el helper elimina espacios/tabuladores finales y la conversión `Number(undefined)` se serializó como `null`; ese campo del JSON no demuestra por sí solo un NULL SQL. La nueva consulta comprueba explícitamente `Id_Usuario IS NULL` y `COALESCE(Id_Usuario,0)`, además del grupo activo único. La aprobación exige la nueva ejecución.

Limpieza aprobada para el clon de Ruta 1024 y el clon principal: seis conteos en cero para cada uno. Evidencia: [attempt-05-route-group-assertion.json](evidencias/attempt-05-route-group-assertion.json). El índice reconoce 9 casos completos y mantiene 74 pendientes; esto no es aceptación global.

## Restricciones comprobadas del ambiente

Consulta de solo lectura a `information_schema.COLUMNS`, conservada en `.tmp/scrum421-schema.json`:

- `estados_tarea_workflow.ID_FLUJO_TRABAJO` es `int unsigned NOT NULL`: no permite representar NULL ni un número negativo conservando el esquema.
- `dat_adic_tarcontabilidadccv.FLUJO_TRABAJO_WF` es `int NOT NULL`: no permite representar NULL.
- El identificador de conector de flujo es clave primaria: no se puede insertar dos conectores con el mismo identificador. Esto no demuestra por sí solo que un JOIN no pueda duplicar resultados; esa posibilidad requiere revisar sus relaciones.

Estos hallazgos no son aprobaciones E2E de los casos defensivos. Su cobertura permanece pendiente de clasificar con evidencia de restricciones y pruebas de la capa correspondiente. No se alterarán tablas ni se desactivarán restricciones para forzar escenarios imposibles en este esquema.





La corrida 20 acredita diez casos adicionales, con filtros de Ruta, cambios permitidos después del preview, paridad de Flujo, responsable virtual, límite de notificaciones y requisitos documentales. Sus seis variantes documentales devuelven 503 de preparación no disponible y conservan la persistencia; no acreditan validación documental satisfactoria. Limpieza completa comprobada. Detalle por prueba: [corrida 20](28-Resultados-E2E-Corrida-20.md). Restricciones verificadas: [límites del ambiente](29-Limites-Verificados-Del-Ambiente.md).

La corrida 21 se interrumpió por el timeout del ejecutor. El destino administrado alcanzó GET/POST 200, pero faltaban aserciones y limpieza al interrumpirse: no se acredita el caso. Se verificaron los IDs de sus clones y se completó la recuperación con nueve conteos cero; el clon principal ya tenía seis conteos cero. La cobertura permanece en 71/83. Detalle: [corrida 21](30-Resultados-E2E-Corrida-21.md).

La corrida 22 aprobó rollback después de una escritura real: el sucesor 2718 se observó dentro de la transacción y desapareció tras el fallo controlado, con HTTP 500 sanitizado y persistencia anterior conservada. También pasaron token obsoleto y transición normal; limpieza comprobada. [Resultado por prueba](31-Resultados-E2E-Corrida-22.md).

La corrida 23 aprobó destino administrado con GET/POST/replay 200, sucesor 2722 en actividad 91 y responsable 137, Radicación en estado 2 y nueve comprobaciones de limpieza en cero. [Detalle](32-Resultados-E2E-Corrida-23.md). La corrida 24 canceló el transporte y conservó la persistencia, pero su consulta de observación podía contar a su propia conexión: queda pendiente de repetición excluyendo CONNECTION_ID(), aunque las aserciones originales pasaran. El control de cobertura impide acreditarla; acumulado 73/83. [Detalle](33-Resultados-E2E-Corrida-24.md).

La corrida 25 aprobó el orden por nombre frente a prioridades contrarias (GET 200, conectores 43/44 con prioridades 100/1). Falló al preparar el ID cero con variables de sesión que el perfil del cliente no habilita; no ejecutó su GET/POST ni la sustitución administrativa. La relación original y todos los clones/configuración quedaron restaurados o eliminados. Se repite con modo exclusivo de conexión sin variables de usuario. [Detalle](34-Resultados-E2E-Corrida-25.md).

La corrida 26 aprobó el ID cero persistido (GET/POST 409 de configuración sin transición) y la sustitución administrativa (conector 45 eliminado, 47 creado hacia otro grupo, POST del ID anterior 409 de no disponible). El orden volvió a pasar; usuario/grupo restaurados y configuración/clones con cero residuos. [Detalle](35-Resultados-E2E-Corrida-26.md).

La corrida 27 aprobó el responsable virtual de radicación: relación Gestión 141 → Workflow 137 y GET/POST 200, responsable 137 persistido en ambos campos. Flujo y clones eliminados. [Detalle](36-Resultados-E2E-Corrida-27.md). La corrida 28 aprobó cancelación con una solicitud real observada esperando, excluyendo tanto al observador como al titular del bloqueo; transporte cancelado y persistencia intacta. También pasaron token obsoleto/transición normal y limpieza. [Detalle](37-Resultados-E2E-Corrida-28.md).

Estado final de esta ejecución: 78 casos E2E acreditados y 5 límites pendientes de clasificación explícita. Los cuatro escenarios defensivos impedidos por el esquema y el outbox deshabilitado están detallados en [límites verificados](29-Limites-Verificados-Del-Ambiente.md). Se solicitó al usuario decidir esa clasificación; todavía no se recibió aceptación. No se cierran 6.13/7.3 ni se publica. Gate legacy comprobado en false, usuarios/grupos vacíos. Cinco pruebas del control de cobertura y OpenSpec estricto aprobados.

Actualización de aceptación 2026-10-20: el usuario instruyó cerrar SCRUM-421 con los cinco límites presentados. Quedan aceptados documentalmente y no se cuentan como E2E aprobados. La decisión vigente es evidencias/acceptance-decision.json; sustituye la condición anterior de clasificación pendiente. Cobertura real: 78/83. Publicación, CI y archivo siguen sus gates.
