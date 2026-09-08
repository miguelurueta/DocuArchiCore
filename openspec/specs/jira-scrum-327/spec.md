# jira-scrum-327 Specification

## Purpose
TBD - created by archiving change scrum-327-implementacion-api-generacion-rotulo. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-327.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-327

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Generate radicacion label PDF by estado
The system MUST expose an authenticated API to generate the radicacion label PDF from an `idEstadoRadicado`.

#### Scenario: Generate PDF by idEstadoRadicado
- **WHEN** an authenticated user calls `GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf`
- **THEN** the API validates `defaulalias` and `usuarioid`
- **AND** resolves the radicacion context from real persisted data
- **AND** returns `Content-Type: application/pdf`
- **AND** returns `Content-Disposition: inline`
- **AND** the response body starts with `%PDF`

### Requirement: Generate radicacion label PDF by radicado
The system MUST support generating the radicacion label PDF when the caller only knows the radicado/consecutivo.

#### Scenario: Radicado exists in estados modulo
- **WHEN** an authenticated user calls `GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf`
- **AND** the radicado exists in `ra_rad_estados_modulo_radicacion`
- **THEN** the API resolves the current radicacion state by `consecutivo_radicado`
- **AND** reuses the same PDF generation path.

#### Scenario: Radicado only exists in registro general
- **WHEN** the radicado does not exist in `ra_rad_estados_modulo_radicacion`
- **AND** exists in `ra_registro_general_radicacion`
- **THEN** the API resolves `Consecutivo_Rad`, `Consecutivo_CodBarra` and `Nombre_plantilla_radicado`
- **AND** resolves `id_Plantilla` from `system_plantilla_radicado`
- **AND** generates the PDF from `plantilla_impresion_radicacion` and the dynamic plantilla table.

### Requirement: Keep PDF generation isolated from HTTP and SQL
The system MUST keep PDF generation, orchestration and persistence separated by layer.

#### Scenario: Backend layer boundaries are preserved
- **WHEN** the implementation is reviewed
- **THEN** the controller delegates to a service
- **AND** the service delegates persistence to a repository
- **AND** the repository reads data through DapperCrudEngine/QueryOptions
- **AND** the PDF generator does not access database state
- **AND** successful PDF responses are not wrapped in `AppResponses<T>`.

### Requirement: Correct workflow group activity column typo
The system MUST query the real `grupos_workflow.id_Actividad` column when resolving the activity related to a workflow group.

#### Scenario: SolicitaIdActividadRelacionadaGrupo queries real column
- **WHEN** `GruposWorkflowR.SolicitaIdActividadRelacionadaGrupo` builds `QueryOptions`
- **THEN** `Columns` contains `id_Actividad`
- **AND** it does not use the typo `Id_Actvidad`
- **AND** no database column is created or renamed.

### Requirement: Real E2E evidence
The system MUST include real E2E evidence for SCRUM-327.

#### Scenario: E2E sequential and concurrency evidence exists
- **WHEN** reviewers inspect SCRUM-327 documentation
- **THEN** it references `Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/`
- **AND** includes sequential PDF validation evidence
- **AND** includes concurrency evidence with 20 read-only requests.

