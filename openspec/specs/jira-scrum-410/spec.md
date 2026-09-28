# jira-scrum-410 Specification

## Purpose
TBD - created by archiving change scrum-410-terminar-tarea-reponsable-radicador. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-410.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-410

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Flow effective workflow user
Workflow task termination MUST resolve the effective workflow user from persisted flow context when the active state belongs to a workflow flow.

#### Scenario: Flow state uses persisted flow workflow user
- **GIVEN** an active `estados_tarea_workflow` row has `ID_FLUJO_TRABAJO > 0`
- **AND** `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO > 0`
- **WHEN** `POST /api/workflow/tareas/{idTarea}/terminaciones` is prepared and then revalidated inside the transaction
- **THEN** authorization and connector resolution use `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO` as the effective workflow user.

#### Scenario: Contradictory persisted users fail closed
- **GIVEN** an active flow state has both `Id_Usuario > 0` and `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO > 0`
- **AND** those values are different
- **WHEN** termination is requested
- **THEN** the operation returns an access-denied outcome with zero durable mutation.

### Requirement: Flow virtual responsible destinations
Workflow task termination MUST support normal flow connectors whose destination policy is `USUARIORESPONSABLE` or `USUARIORESPONSABLERADICADOR`.

#### Scenario: Flow responsible destination creates successor state
- **GIVEN** a selected active task has `ID_FLUJO_TRABAJO > 0`
- **AND** the selected connector comes from `wf_registro_conectores_actividades_envio_flujo_trabajo`
- **AND** the destination activity policy is `USUARIORESPONSABLE` or `USUARIORESPONSABLERADICADOR`
- **WHEN** Radicacion/Workflow persistence resolves exactly one active responsible workflow user
- **THEN** the transition closes the active state and creates one successor under the same `Inicio_Tareas_Workflow_id_Tarea`
- **AND** the successor keeps the same `ID_FLUJO_TRABAJO`
- **AND** the successor stores the connector destination `ID_ACTIVIDAD_DESTINO` as `Id_Actividad`
- **AND** the successor stores `IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO` as `ID_ACTIVIDAD_FLUJO_TRABAJO`
- **AND** the successor stores the resolved responsible workflow user in `Id_Usuario` and `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO`.

#### Scenario: Responsible destination is not resolvable
- **GIVEN** the responsible user or filing responsible user relation is missing, ambiguous or inactive
- **WHEN** termination is requested
- **THEN** the operation returns `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`
- **AND** no idempotency, outbox, workflow state or Radicacion durable mutation is started.

