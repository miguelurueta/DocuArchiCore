# jira-scrum-418 Specification

## Purpose
Consolidar el contrato funcional aprobado para completar tareas con destino gestionado y compatibilidad legacy.

## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-418.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-418

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legacy-compatible managed destination
The backend MUST resolve the managed destination from the unique applicable response's `ID_REMIT_DEST_INT`, validate its `remit_dest_interno.Relacion_Workflow`, and MUST NOT infer it from the two historically ambiguous template columns.

#### Scenario: Colliding identifiers in a legacy radication
- **WHEN** the template columns contain identifiers that exist in both internal and external catalogs
- **THEN** the response-bound internal responsible determines the Workflow user, group and activity

### Requirement: Legacy-compatible radication persistence
The radication writer MUST preserve the production physical layout while keeping the public DTO semantic: internal destination in `Destinatario_Externo_id_Dest_Ext` and external sender in `Remit_Dest_Interno_id_Remit_Dest_Int`.

#### Scenario: New incoming radication
- **WHEN** the frontend supplies an external sender and an internal destination
- **THEN** the backend persists both according to the established physical legacy layout without changing the HTTP contract

### Requirement: Legacy-compatible workflow closure
The backend MUST normalize `ESTADO_ACTIVIDA_MODULO_RAD` to `0` on the state being closed, in the same atomic update that persists its completion timestamps.

#### Scenario: Managed destination closes an active Radicación state
- **WHEN** an active state with `ESTADO_ACTIVIDA_MODULO_RAD = 1` is completed
- **THEN** the closed state has `FECHA_FIN` populated and `ESTADO_ACTIVIDA_MODULO_RAD = 0`, matching established legacy records

### Requirement: Legacy-compatible response ownership
The managed-destination policy MUST require a unique response row linked to the radicado and Workflow task, but MUST require response confirmation and pending-approval validation only when the authenticated management actor owns that response, matching `Auto_terminar_flujo_documental`.

#### Scenario: Radicator sends an untouched incoming radication to its responsible user
- **WHEN** the authenticated actor is not `ra_respuesta_radicado.ID_REMIT_DEST_INT`
- **THEN** the backend resolves the destination from that responsible user without populating response date, response radicado, response document, delivery or approval fields

### Requirement: Radication creates the complete Workflow linkage
After creating the Workflow task, Radication MUST atomically bind both `ra_rad_estados_modulo_radicacion` and the unique `ra_respuesta_radicado` row to the task, including `ID_RUTA_WF`, without manufacturing a completed response.

#### Scenario: Incoming radication creates its initial Workflow task
- **WHEN** Workflow returns a valid task identifier and route
- **THEN** the Radicación state stores the task, the response row stores route and task, and its response-business fields remain in their initial values

### Requirement: Legacy-compatible Workflow state metadata
Workflow persistence MUST use the database's established local wall-clock convention and MUST keep flow-specific identifiers at zero when no flow exists.

#### Scenario: Managed destination without a flow
- **WHEN** a directly assigned task is completed with `ID_FLUJO_TRABAJO = 0`
- **THEN** timestamps and durations are comparable with legacy rows and the successor has all flow-specific identifiers set to zero

### Requirement: Non-invasive live E2E
The retained-radicado E2E MUST consume a radicado produced through the application and MUST NOT update business tables to make policy preconditions pass.

#### Scenario: Live managed-destination execution
- **WHEN** the E2E receives an authorized untouched radicado
- **THEN** it verifies either complete natural linkage or the safe legacy null/zero shape, calls preview and completion APIs, and proves that only missing technical links were healed while response-business fields were unchanged

### Requirement: Open production records require no mass migration
Managed-destination completion MUST accept an active pre-correction record whose unique response has
null/zero Workflow links or whose task lacks selection, provided assignment, ownership and cardinality
are valid. It MUST reject contradictory nonzero links and MUST heal accepted technical metadata in the
same transaction as completion. Manual connector completion MUST retain its existing selection rule.

#### Scenario: Completing a legacy open managed task
- **WHEN** an authorized actor completes a valid managed task with missing selection and missing response route/task links
- **THEN** the backend derives selection from task start, binds the response to the locked route/task, completes atomically, and leaves all response-business fields unchanged
