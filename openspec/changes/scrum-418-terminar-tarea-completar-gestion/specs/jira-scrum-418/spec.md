## ADDED Requirements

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
