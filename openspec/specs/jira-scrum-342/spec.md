# jira-scrum-342 Specification

## Purpose
TBD - created by archiving change scrum-342-pruebas-e2e-validacion-campos-radicacion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-342.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal, design, tasks and technical documentation identify Jira issue SCRUM-342

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Backend rules are referenced
- **WHEN** the change is reviewed
- **THEN** the artifacts identify that SCRUM-342 is a validation/E2E change and not a productive backend implementation
- **AND** any architecture risk detected against backend rules is documented instead of silently ignored

### Requirement: Live E2E validation for dynamic radicacion fields
The repository MUST include a real E2E test under `Tools/e2e-agent` that validates the dynamic field assignment contract for radicacion against a running API, real authentication and real database data.

#### Scenario: E2E discovers a real dynamic validation scenario
- **GIVEN** `RUN_SCRUM342_LIVE_E2E=1`
- **AND** API, JWT credentials and MySQL connection are configured
- **WHEN** the E2E starts
- **THEN** it resolves an active `ra_script_actividades` row with source/destination relation
- **AND** it resolves a real validation table primary key and source row

#### Scenario: E2E validates template metadata
- **WHEN** the E2E calls `GET /api/PlantillaRadicado/listaPlantilla`
- **THEN** the response is HTTP 200 with `success=true`
- **AND** only the configured destination field is marked as dynamic validation destination

#### Scenario: E2E validates field assignment
- **WHEN** the E2E calls `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`
- **THEN** the response is HTTP 200 with `success=true`
- **AND** `data.campos` contains the destination field
- **AND** the destination field has `soloLectura=true`
- **AND** the destination field has `origen=VALIDACION_DINAMICA`
- **AND** the value matches the real source row after backend normalization

#### Scenario: E2E validates controlled failures
- **WHEN** the E2E sends an invalid `IdScript`
- **THEN** the API returns a functional controlled error
- **AND** the response does not expose stack traces, tokens or connection strings
- **WHEN** the E2E sends the same assignment request without token
- **THEN** the API does not allow a successful assignment

### Requirement: E2E evidence
The E2E test MUST write reproducible sanitized evidence.

#### Scenario: Evidence file is generated
- **WHEN** the live E2E finishes
- **THEN** it writes `Tools/e2e-agent/reports/scrum-342-validacion-dinamica-contract-live/summary.json`
- **AND** the file includes base URL, discovered scenario, sanitized request/response, HTTP statuses, `requestId` when available and negative scenario results

### Requirement: Enterprise technical documentation
The change MUST include technical documentation in the canonical component path for radicacion validation.

#### Scenario: Documentation is complete
- **WHEN** a reviewer opens `Docs/Radicacion/Validacion/Core/SCRUM-342-pruebas-e2e-validacion-campos-radicacion/`
- **THEN** the folder contains summary, requirements, technical changes, functions, API contracts, frontend document, tests, observability, risks and Mermaid diagrams

