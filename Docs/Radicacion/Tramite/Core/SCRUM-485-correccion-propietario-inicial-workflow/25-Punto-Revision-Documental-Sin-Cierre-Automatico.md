# SCRUM-485: conservar el punto de revisión documental

**Criterio vigente indicado por el usuario: conservar asignado en estado 0.** La prueba no debe enviar automáticamente a pendiente. El 2600456700113 se verificó en estado 0 para radicador 27 y plantilla 67, coincidente con la consulta de asignados del legado. Ya estaba activo al iniciar la comprobación; no se ejecutó HTTP de toma ni otra mutación. No se atribuye quién realizó la transición anterior. [Evidencia actual de asignación](Evidencias/soporte-0113-asignado-confirmado-2026-11-03.json).

El arnés de alta conserva estado 0 por defecto; solo `--leave-pending` solicita finalizar en pendiente y solo el ejercicio de cierre solicitado permite terminar. La rama por defecto se comprobó sintácticamente, sin registrar otro documento adicional. La verificación real del 0113 es de disponibilidad asignada, no de carga de documentos. Las secciones siguientes conservan como antecedente la ejecución anterior que lo dejó pendiente.


Corrección de la preparación de pruebas solicitada por el usuario el 2026-11-03 después de la [E2E del soporte](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md). No cambia la política productiva ni la posibilidad de terminar un radicado mediante una acción posterior explícita.

El registro debe permanecer disponible para revisar y agregar documentos. La E2E de comparación registra y envía a pendiente, conserva **estado 1** y se detiene. El usuario puede retomarlo al estado 0 mediante el módulo. El cierre a estado 2 es un ejercicio separado y requiere que se solicite después de esa revisión.

| Arnés | Comportamiento vigente |
|---|---|
| `Tools/e2e-agent/run-scrum485-support-policy.cjs` | Por defecto finaliza después de comprobar pendiente, conserva el registro propio y verifica la referencia y conteos Workflow. No llama a toma, política ni cierre en este recorrido. |
| `Tools/e2e-agent/run-scrum485-support-lifecycle.cjs` | Rechaza antes de acceder a la API/base si faltan `--exercise-closure` y `--confirm-close-owned-fixture`. No se debe invocar durante la revisión documental conjunta. |

Las banderas de cierre solo son habilitación técnica; su existencia no autoriza al agente a cerrar un fixture sin solicitud del usuario. No se cambia la lógica de negocio de las APIs para acomodar la prueba.

## Situación comprobada del 2600456700112

La ejecución anterior sí realizó cierre: registro DA **286**, documento **1005**, estado **2**, tarea **0**, plantilla **7**, respuesta **0**. La auditoría de cierre **2** conserva operación `CLOSE_RADICATION`, usuario Gestión **141** y transición **0 → 2**. Una lectura posterior confirmó estos datos. No se presenta ese fixture como pendiente ni se modifica su evidencia histórica para afirmar otra cosa.

Se inspeccionaron las APIs/servicios/repositorios de Radicación: no se encontró una operación de reapertura implementada. `EnviarRadicadoPendienteService` admite estado 0 y rechaza otros estados, incluido 2; el repositorio aplica actualización condicionada. Recuperar el mismo registro no se puede simular mediante el endpoint normal de pendientes.

El usuario eligió crear otro. Se ejecutó la nueva alta **2600456700113**, documento **1006**, estado DA **287**. Quedó **pendiente 1**, sin tarea Workflow, sin solicitud de respuesta y sin auditoría de cierre. La consulta con los filtros exactos del legado devuelve ese registro para radicador 27 y plantilla 67. El 0112 conserva su cierre histórico y la referencia 0110 quedó intacta.

## Verificación y límites

- `node --check` pasó para ambos arneses modificados.
- La invocación del arnés de continuación sin las banderas explícitas rechazó con `SCRUM485_LIFECYCLE_CIERRE_REQUIERE_CONFIRMACION_EXPLICITA`, cero registros creados y cero llamadas HTTP.
- No se repitieron las pruebas C# ni MySQL: no cambió código productivo. Sus resultados previos siguen limitados al alcance del documento 24.
- La nueva rama se ejecutó realmente: **23 comprobaciones aprobadas**, HTTP de alta y envío a pendiente 200. No se invocaron toma, política ni cierre. La lectura posterior confirmó pendiente y cero auditorías de cierre.

Los reportes históricos y sus copias exactas de arnés en `Evidencias` se conservan. Sus hashes corresponden a esas versiones ejecutadas, no a los archivos actuales del arnés. La nueva preparación no convierte una prueba de cierre técnicamente exitosa en una preparación válida para agregar documentos.


## Evidencia del nuevo fixture disponible

- [Verificación de estado y filtro legado](Evidencias/nuevo-soporte-pendiente-revision-2026-11-03.json).
- [Ejecución real del alta y pendiente](Evidencias/e2e-soporte-pendiente-revision-2026-11-03.json).
- [Versión ejecutada del arnés](Evidencias/arnes-e2e-soporte-pendiente-revision-2026-11-03.cjs.txt).

La disponibilidad para agregar documentos se prepara mediante pendiente y retoma; no se afirma que se haya probado una carga de documentos en esta ejecución. No se ejecuta cierre hasta que el usuario lo solicite después de revisar el soporte.
