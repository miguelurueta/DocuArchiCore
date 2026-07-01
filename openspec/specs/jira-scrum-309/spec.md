# jira-scrum-309 Specification

## Purpose
TBD - created by archiving change scrum-309-actualizacion-idrutawf-opcional-contexto. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-309.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-309

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: WORKFLOW context can resolve route from task
The `GET /api/gestor-documental/tipologias-documentales` endpoint MUST allow `contexto=WORKFLOW` without `idTipoTramite` when `idTareaWf` is present, even if `idRutaWf` is omitted, null, or zero.

#### Scenario: Workflow request omits idRutaWf
- **GIVEN** a request with `contexto=WORKFLOW` and `idTareaWf > 0`
- **AND** no `idTipoTramite`
- **AND** no positive `idRutaWf`
- **WHEN** the resolver processes the request
- **THEN** it resolves the effective route from `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` using `ID_TAREA = idTareaWf`
- **AND** it continues the existing workflow resolution with that effective route

#### Scenario: Workflow request sends idRutaWf zero
- **GIVEN** a request with `contexto=WORKFLOW`, `idTareaWf > 0`, and `idRutaWf = 0`
- **WHEN** the resolver processes the request
- **THEN** `idRutaWf` is treated as not supplied
- **AND** the effective route is resolved from `INICIO_TAREAS_WORKFLOW`

### Requirement: Positive idRutaWf is only a validated hint
When a workflow request sends `idRutaWf > 0`, the backend MUST validate it against the route resolved from `idTareaWf`; frontend-provided route MUST NOT be the source of truth.

#### Scenario: Sent route matches task route
- **GIVEN** a request with `contexto=WORKFLOW`, `idTareaWf > 0`, and `idRutaWf > 0`
- **AND** `idRutaWf` equals `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta`
- **WHEN** the resolver processes the request
- **THEN** workflow resolution continues with that effective route

#### Scenario: Sent route does not match task route
- **GIVEN** a request with `contexto=WORKFLOW`, `idTareaWf > 0`, and `idRutaWf > 0`
- **AND** `idRutaWf` differs from `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta`
- **WHEN** the resolver processes the request
- **THEN** the endpoint returns a functional error with code `TIPDOC-WF-ROUTE-MISMATCH`
- **AND** the error field is `idRutaWf`
- **AND** the resolver MUST NOT query the dynamic `dat_adic_tar{ruta}` table

### Requirement: Missing task route is a specific functional error
If `idTareaWf` does not resolve a positive route in `INICIO_TAREAS_WORKFLOW`, the endpoint MUST return a specific functional error.

#### Scenario: Task has no workflow route
- **GIVEN** a request with `contexto=WORKFLOW` and `idTareaWf > 0`
- **AND** `INICIO_TAREAS_WORKFLOW` has no positive `Rutas_Workflow_id_Ruta` for the task
- **WHEN** the resolver processes the request
- **THEN** the endpoint returns `TIPDOC-WF-ROUTE-NOT-RESOLVED`
- **AND** the error field is `idTareaWf`

### Requirement: Repository access uses DapperCrudEngine and QueryOptions
The route lookup introduced by this change MUST use the existing repository pattern based on `DapperCrudEngine + QueryOptions`.

#### Scenario: Route lookup query is built with QueryOptions
- **WHEN** the repository resolves route by task
- **THEN** it calls `IDapperCrudEngine.GetAllAsync` with `TableName = "INICIO_TAREAS_WORKFLOW"`
- **AND** `Filters["ID_TAREA"] = idTareaWf`
- **AND** `Columns` includes `Rutas_Workflow_id_Ruta AS IdRutaWf`
- **AND** no raw SQL with user values is introduced

### Requirement: Documentation and E2E cover optional route behavior
Technical documentation and E2E artifacts MUST describe the frontend contract and live scenarios for omitted, zero, valid and inconsistent `idRutaWf`.

#### Scenario: Frontend documentation explains minimal request
- **WHEN** a frontend developer reads the technical documentation
- **THEN** it states that `contexto=WORKFLOW&idTareaWf={id}` is the minimal request
- **AND** `idRutaWf` is optional and should not be required by UI

#### Scenario: Live E2E is enabled
- **WHEN** `RUN_TIPDOC_CONTEXT_LIVE_E2E=1`
- **THEN** workflow scenarios for omitted `idRutaWf`, `idRutaWf=0`, matching `idRutaWf`, and mismatching `idRutaWf` are mandatory
- **AND** the positive scenarios must return real rows from the API

