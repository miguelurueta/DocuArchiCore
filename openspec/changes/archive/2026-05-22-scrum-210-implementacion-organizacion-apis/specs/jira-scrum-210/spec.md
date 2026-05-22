## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-210.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-210

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: API governance documentation package
The change MUST produce a documentation package for API organization and governance in `Docs/Architecture/ApiOrganizacion`.

#### Scenario: Mandatory governance documents are present
- **WHEN** the sprint artifacts are reviewed
- **THEN** the repository contains:
  - `Docs/Architecture/ApiOrganizacion/API_GUIDELINES.md`
  - `Docs/Architecture/ApiOrganizacion/API_INVENTORY_LEGACY.md`
  - `Docs/Architecture/ApiOrganizacion/API_ROUTE_CANONICAL_MATRIX.md`
  - `Docs/Architecture/ApiOrganizacion/API_PR_CHECKLIST.md`
  - `Docs/Architecture/ApiOrganizacion/API_SPRINT_REPORT.md`

### Requirement: Legacy compatibility preservation
This sprint MUST NOT change runtime behavior of existing APIs.

#### Scenario: No route or contract drift
- **WHEN** endpoint diffs are inspected
- **THEN** no existing route template is changed
- **AND** no request/response contract field is removed or renamed
- **AND** AppResponses envelope semantics remain unchanged

### Requirement: Canonical route planning without migration
The change MUST define future canonical routes as roadmap guidance only.

#### Scenario: Canonical matrix is descriptive, not destructive
- **WHEN** `API_ROUTE_CANONICAL_MATRIX.md` is reviewed
- **THEN** each row includes current route and proposed canonical route
- **AND** impact to frontend is explicitly marked
- **AND** compatibility strategy is documented without implementing route replacement

### Requirement: Swagger domain organization
Swagger MUST be organized visually by business domain without changing endpoint behavior.

#### Scenario: Domain tags are applied
- **WHEN** Swagger metadata and controller annotations are reviewed
- **THEN** APIs are grouped by official domains (`Radicacion`, `Workflow`, `GestorDocumental`, `GestionCorrespondencia`)
- **AND** only descriptive metadata is adjusted (tags/summaries/descriptions)

### Requirement: Non-regression evidence
The sprint MUST include execution evidence for build/test validation.

#### Scenario: Build and test evidence published
- **WHEN** `API_SPRINT_REPORT.md` is reviewed
- **THEN** executed commands are listed with outcomes
- **AND** warnings/errors are summarized
- **AND** the report states: `Sin cambios de frontend ni de rutas legacy.`
