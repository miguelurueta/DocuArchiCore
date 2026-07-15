# jira-scrum-338 Specification

## Purpose
TBD - created by archiving change scrum-338-fix-radicacion-solicita-datos-actividad. Update Purpose after archive.
## Requirements
### Requirement: Preserve legacy user workflow fallback in start activity query
The migrated `Solicita_datos_actividad_inicio_flujo` repository MUST preserve the legacy behavior where `ID_USUARIO_WORKFLOW = NULL` is returned to callers as `0`.

#### Scenario: Start activity has null workflow user
- **WHEN** `wf_registro_actividaes_flujos_trabajo.ID_USUARIO_WORKFLOW` is `NULL`
- **THEN** `SolicitaDatosActividadInicioFlujoAsync` returns `IdUsuarioWorkflowFlujoTrabajo = 0`

### Requirement: Use RawSelect for SQL expressions in QueryOptions
The repository query MUST use `QueryOptions.RawSelect` for the `COALESCE(ID_USUARIO_WORKFLOW, 0)` expression so `DapperCrudEngine` does not sanitize the SQL function as a simple column name.

#### Scenario: QueryOptions sent to DapperCrudEngine
- **WHEN** `SolicitaDatosActividadInicioFlujoAsync` builds its `QueryOptions`
- **THEN** `RawSelect` contains `COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo`
- **AND** `Columns` is empty or does not contain `COALESCE`
- **AND** `TableName` is `wf_registro_actividaes_flujos_trabajo`
- **AND** `Limit` is `1`
- **AND** `DefaultAlias` is trimmed

### Requirement: Preserve existing filters and public contract
The fix MUST NOT change filters, table, aliases, model, DTO, controller, service, dependency injection, API response shape, or global `DapperCrudEngine` behavior.

#### Scenario: Query filters remain unchanged
- **WHEN** `SolicitaDatosActividadInicioFlujoAsync` builds its query
- **THEN** `Filters` contains `wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO`
- **AND** `Filters` contains `ACTIVIDAD_INICIO`
- **AND** the repository calls `GetAllAsync<SolicitaDatosActividadInicioFlujo>` once

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-338.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-338

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

