# jira-scrum-379 Specification

## Purpose
TBD - created by archiving change scrum-379-conectores-finales. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Resolucion declarativa de actividad final

El sistema MUST resolver la actividad final desde
`listado_actividades_workflow.actividad_final = 1`, limitada a la ruta
persistida de la tarea, y MUST exigir exactamente una coincidencia. El tipo
Final MUST NOT inferirse de nombres, scripts legacy, ausencia de destino ni
ausencia de conectores salientes. Origen: D-01, D-02, D-04.

#### Scenario: Ruta con una actividad final
- **WHEN** una tarea activa intenta transitar por un conector cuya actividad destino coincide con la unica actividad final de su ruta
- **THEN** el servidor clasifica la transicion como Final usando exclusivamente datos persistidos confiables

#### Scenario: Ruta sin actividad final
- **WHEN** la ruta de la tarea no contiene una actividad con `actividad_final = 1`
- **THEN** el sistema devuelve un error de configuracion sanitizado y no modifica Workflow, DA, auditoria, idempotencia ni outbox

#### Scenario: Ruta con actividades finales ambiguas
- **WHEN** la ruta contiene mas de una actividad con `actividad_final = 1`
- **THEN** el sistema rechaza la transicion como configuracion ambigua y no selecciona arbitrariamente la primera fila

#### Scenario: Marca final interna de flujo
- **WHEN** existe `wf_registro_actividaes_flujos_trabajo.ACTIVIDAD_FINAL = 1` sin la marca canonica de ruta
- **THEN** el sistema no la interpreta como una segunda fuente implicita de finalizacion

### Requirement: RQ-02 — Estado final de la misma tarea

Una transicion Final MUST cerrar exactamente el estado activo actual e insertar
el estado final con el mismo identificador de tarea. MUST NOT crear una nueva
tarea ni modelar el identificador del estado insertado como una tarea sucesora.
Origen: D-03.

#### Scenario: Final exitoso
- **WHEN** se confirma una transicion Final valida
- **THEN** una sola fila activa anterior queda cerrada y se crea un solo estado final asociado al mismo `INICIO_TAREAS_WORKFLOW_ID_TAREA`

#### Scenario: Identidad persistida
- **WHEN** se inspecciona el resultado persistido de la finalizacion
- **THEN** el identificador generado corresponde a `ESTADOS_TAREA_WORKFLOW.id_Estado` y no a una nueva fila de tarea

#### Scenario: Estado activo concurrentemente modificado
- **WHEN** el cierre condicional afecta cero filas o mas de una fila
- **THEN** la transaccion se revierte y retorna un conflicto controlado

### Requirement: RQ-03 — Unidad atomica de finalizacion

El sistema MUST confirmar o revertir conjuntamente el cierre del estado actual,
la insercion del estado final, la actualizacion DA terminal configurada, la
auditoria, el resultado de idempotencia y el intent de outbox. Origen: D-05.

#### Scenario: Final con actualizacion DA
- **WHEN** la configuracion confiable exige una transicion DA terminal
- **THEN** Workflow, DA, auditoria, idempotencia y outbox se ejecutan en una unica conexion y transaccion elegible

#### Scenario: Fallo intermedio
- **WHEN** ocurre una excepcion, cancelacion o conteo inesperado antes del commit
- **THEN** no permanece ningun cambio parcial en Workflow, DA, auditoria, idempotencia ni outbox

#### Scenario: Topologia no elegible
- **WHEN** la operacion requiere atomicidad y la topologia no permite la unidad de trabajo compartida
- **THEN** el sistema responde `WORKFLOW_ATOMICITY_UNAVAILABLE` antes de escribir

### Requirement: RQ-04 — Idempotencia y concurrencia

La finalizacion MUST producir una sola transicion logica ante reintentos, doble
clic o solicitudes concurrentes. La clave persistida MUST vincular alcance,
usuario efectivo, operacion, tarea, hash canonico, resultado y auditoria sin
incorporar secretos. Origen: D-05.

#### Scenario: Misma clave y mismo comando
- **WHEN** se repite una finalizacion confirmada con la misma clave y el mismo hash canonico
- **THEN** el sistema devuelve el mismo resultado persistido sin crear otro estado final, auditoria, cambio DA ni outbox

#### Scenario: Misma clave y comando diferente
- **WHEN** la misma clave se presenta con un hash canonico diferente
- **THEN** el sistema devuelve conflicto de idempotencia sin mutaciones

#### Scenario: Claves distintas compiten
- **WHEN** dos solicitudes con claves diferentes intentan finalizar simultaneamente la misma tarea
- **THEN** una sola solicitud confirma y la otra recibe conflicto controlado

### Requirement: RQ-05 — Eventos antes y despues del final

`BeforeFinalization` MUST ser puro, determinista y capaz de vetar antes de toda
mutacion. `AfterFinalization` MUST persistirse como intent de outbox en la
transaccion y ejecutarse solamente despues del commit. Origen: D-05.

#### Scenario: Veto previo
- **WHEN** `BeforeFinalization` rechaza la operacion
- **THEN** no se abre una mutacion persistente ni se produce un evento posterior

#### Scenario: Entrega posterior fallida
- **WHEN** el dispatcher falla despues del commit
- **THEN** la finalizacion confirmada no se revierte y el outbox conserva su politica de reintento

### Requirement: RQ-06 — Contrato y seguridad del comando existente

El sistema MUST extender `POST /api/workflow/tareas/{idTarea}/terminaciones` sin
crear una ruta paralela. El cliente solamente aporta el conector, token opaco,
datos funcionales permitidos e `Idempotency-Key`; el servidor resuelve ruta,
actividad final, operacion, autorizacion y configuracion. Los errores MUST usar
`AppResponses<T>`, `Code`, `UserMessage` y `requestId` sanitizados. Origen:
D-01, D-04, D-07.

#### Scenario: Cliente intenta decidir el final
- **WHEN** el cliente intenta suministrar tipo de transicion, actividad final, ruta, alias o configuracion interna
- **THEN** esos datos no forman parte del contrato autorizado ni gobiernan la decision del servidor

#### Scenario: Error inesperado
- **WHEN** ocurre una excepcion no controlada
- **THEN** la respuesta no expone SQL, connection strings, scripts, documentos, secretos ni `ex.Message` crudo

#### Scenario: Consumidor existente de transicion Normal
- **WHEN** un consumidor deserializa una respuesta Normal usando `idTareaSucesora`
- **THEN** recibe el mismo valor historico y puede adoptar adicionalmente `idEstadoCreado` sin cambiar el request ni la ruta

#### Scenario: Respuesta de transicion Final
- **WHEN** una finalizacion se confirma
- **THEN** `idEstadoCreado` identifica el estado final de la misma tarea e `idTareaSucesora` permanece `null`

### Requirement: RQ-07 — Compatibilidad de transiciones

`Normal` MUST conservar la creacion de un siguiente estado de la misma tarea.
`Automatico` y `Reasignacion` MUST permanecer no ejecutables hasta contar con
una politica aprobada. La reapertura MUST quedar fuera del comando ordinario.
Origen: D-01, D-03, D-06.

#### Scenario: Transicion Normal
- **WHEN** el conector no apunta a la actividad final unica de la ruta
- **THEN** el motor conserva la transicion Normal y crea el siguiente estado de la misma tarea

#### Scenario: Operacion reservada o reapertura
- **WHEN** se solicita `Automatico`, `Reasignacion` o reapertura por este comando
- **THEN** el sistema rechaza la operacion sin mutaciones

### Requirement: RQ-08 — Trazabilidad, arquitectura y verificacion

El cambio MUST conservar trazabilidad con Jira SCRUM-379 y MUST aplicar
`openspec/context/OPSXJ_BACKEND_RULES.md`, el contexto multi-repo y el estandar
`backend-architecture-review`. La documentacion y pruebas MUST demostrar la
resolucion por ruta, identidad estable de tarea, rollback, idempotencia,
concurrencia, contrato y DI modular. Origen: D-01 a D-07.

#### Scenario: Revision del cambio
- **WHEN** un revisor inspecciona propuesta, diseño, tareas, codigo, pruebas y documentacion
- **THEN** cada comportamiento esta ligado a una decision y requisito verificable, sin SQL concatenado ni dependencias directas nuevas en `Program.cs`

