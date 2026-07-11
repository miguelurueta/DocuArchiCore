# jira-scrum-329 Specification

## Purpose
TBD - created by archiving change scrum-329-actualizacion-radicacion-entrante-tipo-e. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-329.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-329

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Backend tipo modulo envio is authoritative for Q08
The radicacion entrante backend MUST decide whether Q08 inserts into `ra_rad_estados_modulo_radicacion` using `tipo_doc_entrante.util_tipo_modulo_envio` when that value is resolved and greater than zero.

#### Scenario: Backend value 2 executes Q08 even when frontend sends 1
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `2`
- **AND** the frontend request sends `tipoModuloRadicacion = 1`
- **WHEN** radicacion policy is evaluated
- **THEN** Q08 is executed

#### Scenario: Backend value 3 executes Q08 even when frontend sends 1
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `3`
- **AND** the frontend request sends `tipoModuloRadicacion = 1`
- **WHEN** radicacion policy is evaluated
- **THEN** Q08 is executed

#### Scenario: Backend value 1 suppresses Q08 even when frontend sends 2
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `1`
- **AND** the frontend request sends `tipoModuloRadicacion = 2`
- **WHEN** radicacion policy is evaluated
- **THEN** Q08 is not executed

### Requirement: Frontend tipoModuloRadicacion remains fallback-compatible
The backend MUST keep `tipoModuloRadicacion` compatible as a fallback only when backend cannot resolve a positive `util_tipo_modulo_envio`.

#### Scenario: Missing backend value falls back to request value
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `0` or is unavailable
- **AND** the frontend request sends `tipoModuloRadicacion = 2`
- **WHEN** radicacion policy is evaluated
- **THEN** Q08 is executed by fallback compatibility

#### Scenario: Missing backend value and request value 1 does not execute Q08
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `0` or is unavailable
- **AND** the frontend request sends `tipoModuloRadicacion = 1`
- **WHEN** radicacion policy is evaluated
- **THEN** Q08 is not executed

### Requirement: Public API contract remains unchanged
The fix MUST NOT introduce new endpoints, DTO changes, schema changes, or frontend-required changes.

#### Scenario: Existing endpoint remains compatible
- **WHEN** clients call `POST /api/radicacion/registrar-entrante`
- **THEN** the existing request and response contract remain valid
- **AND** `tipoModuloRadicacion` remains accepted as compatibility input

### Requirement: E2E live regression is prepared but guarded
The change MUST include a live E2E regression prepared for authorized environments, and it MUST NOT execute real radicacion unless explicitly enabled.

#### Scenario: E2E live is disabled by default
- **WHEN** `RUN_SCRUM329_LIVE_E2E` is not `1`
- **THEN** the SCRUM-329 live E2E test is skipped

#### Scenario: E2E live refuses dump-only mode
- **GIVEN** `RUN_SCRUM329_LIVE_E2E = 1`
- **AND** `Radicacion:E2ERequestDump:Enabled = true`
- **WHEN** the E2E test starts
- **THEN** it fails before real radicacion with a clear configuration message

### Requirement: Legacy workflow state parity for tipo envio 2
When backend resolves `tipo_doc_entrante.util_tipo_modulo_envio = 2`, the modern API MUST create the workflow task from backend configuration and MUST leave the radicacion module row active as legacy does.

#### Scenario: Backend flow id creates workflow when frontend sends zero
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `2`
- **AND** `tipo_doc_entrante.ID_WF_FLUJOS_TRABAJO` resolves to a positive workflow flow id
- **AND** the frontend request sends `RE_flujo_trabajo.id_tipo_flujo_workflow = 0`
- **WHEN** radicacion entrante is registered successfully
- **THEN** the backend uses `tipo_doc_entrante.ID_WF_FLUJOS_TRABAJO` for the workflow flow
- **AND** a task is inserted in `INICIO_TAREAS_WORKFLOW`
- **AND** a row is inserted in `DAT_ADIC_TAR{NombreRuta}` using `INICIO_TAREAS_WORKFLOW_ID_TAREA`
- **AND** a row is inserted in `ESTADOS_TAREA_WORKFLOW`
- **AND** `ra_rad_estados_modulo_radicacion.id_tarea_workflow` is updated with the created task id
- **AND** `ra_rad_estados_modulo_radicacion.estado` is `0`

#### Scenario: Missing backend flow id creates route-only legacy workflow
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `2`
- **AND** `tipo_doc_entrante.ID_WF_FLUJOS_TRABAJO` is `0` or null
- **AND** the frontend request sends `RE_flujo_trabajo.id_tipo_flujo_workflow = 0`
- **AND** backend resolves route, group workflow and workflow user
- **WHEN** radicacion entrante is registered successfully
- **THEN** a task is inserted in `INICIO_TAREAS_WORKFLOW`
- **AND** a row is inserted in `DAT_ADIC_TAR{NombreRuta}` with `FLUJO_TRABAJO_WF = 0`
- **AND** a row is inserted in `ESTADOS_TAREA_WORKFLOW` with flow-related ids in `0`
- **AND** `ra_rad_estados_modulo_radicacion.id_tarea_workflow` is updated with the created task id
- **AND** `ra_rad_estados_modulo_radicacion.estado` is `0`

#### Scenario: Tipo envio 3 registers module state without workflow task
- **GIVEN** `tipo_doc_entrante.util_tipo_modulo_envio` resolves to `3`
- **WHEN** radicacion entrante is registered successfully
- **THEN** Q08 inserts `ra_rad_estados_modulo_radicacion`
- **AND** no workflow task is required by this change

### Requirement: Workflow dynamic table relation column is canonical
Workflow task registration MUST use the canonical dynamic table column `INICIO_TAREAS_WORKFLOW_ID_TAREA`.

#### Scenario: Dynamic workflow insert uses canonical task relation column
- **WHEN** `RegistroRadicadoTareaWorkflowRepository` inserts into `DAT_ADIC_TAR{NombreRuta}`
- **THEN** the inserted task id column is `INICIO_TAREAS_WORKFLOW_ID_TAREA`
- **AND** the implementation does not use the truncated name `INICIO_TAREAS_WORKFLOW_ID_TARE`

