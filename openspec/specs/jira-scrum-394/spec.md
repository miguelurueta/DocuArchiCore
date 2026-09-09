# jira-scrum-394 Specification

## Purpose

Definir la consulta, detalle y validación reutilizable de expedientes existentes, su seguridad, compatibilidad legacy y contrato para controles frontend.

## Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this specification and Jira issue SCRUM-394.

#### Scenario: Specification references Jira issue
- **WHEN** a reviewer opens the specification
- **THEN** it identifies Jira issue SCRUM-394

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Implementation constraints are reviewed
- **WHEN** this capability is changed
- **THEN** route confirmation, interfaces, modular DI, AppResponses, stable errors, sanitization and tests are preserved

### Requirement: Independent Expedientes API component
The system MUST expose expediente consultation capabilities from canonical `GestorDocumental/Expedientes` and MUST NOT place the APIs under `Radicacion`.

#### Scenario: API source organization
- **WHEN** expediente endpoints are maintained
- **THEN** search, detail, selection validation and capabilities use separate controllers under `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/`
- **AND** share HTTP base route `/api/gestion-expedientes`

#### Scenario: Layer source organization
- **WHEN** DTO and persistence code is maintained
- **THEN** DTOs reside under `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/`
- **AND** repositories reside under `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/`

### Requirement: Search existing expedientes
The system MUST provide paginated, parameterized search of existing expedientes and return normalized public field names.

#### Scenario: Valid search
- **WHEN** an authorized user searches by code, alias, person or responsible party
- **THEN** the API returns `AppResponses<PagedResultDto<ExpedienteSearchResultDto>>`
- **AND** maps legacy database columns to normalized fields

#### Scenario: Defensive search limits
- **WHEN** search text is empty or requested limit exceeds 50
- **THEN** no unbounded expensive query is executed
- **AND** effective limit is at most 50

### Requirement: Consult and validate expediente selection
The system MUST return expediente detail and validate whether an existing expediente can be selected by a supported consumer module.

#### Scenario: Existing expediente detail
- **WHEN** an authorized user requests an existing positive `idExpediente`
- **THEN** the API returns `AppResponses<ExpedienteDetalleDto>` without index XML or document content

#### Scenario: Unsupported selection module
- **WHEN** validation receives a module outside `RADICACION`, `PRODUCCION`, `WORKFLOW`, `ALMACENAMIENTO` or `MIGRACION`
- **THEN** the API returns a sanitized functional validation error

### Requirement: Backend-resolved capabilities and security
The system MUST derive expediente capabilities from authenticated backend context.

#### Scenario: Client attempts to force capabilities
- **WHEN** the client sends capabilities or database alias
- **THEN** the backend ignores or rejects them and resolves trusted context from authentication

#### Scenario: Unauthorized access
- **WHEN** a request lacks authentication or required permission
- **THEN** the API returns HTTP 401 or 403 with sanitized response and requestId

### Requirement: Legacy compatibility
The system MUST preserve `POST /api/PlantillaRadicado/solicitaAutoCompleteTokenExpedienteRadicado` during migration.

#### Scenario: Independent APIs are deployed
- **WHEN** the Expedientes component is available
- **THEN** the PlantillaRadicado autocomplete endpoint remains operational

### Requirement: Frontend-compatible contract
Search MUST preserve domain fields and add `id`, `value`, `label` and `disabled`; `value` MUST represent unique `idExpediente` as string and `disabled` MUST equal the inverse of `seleccionable`.

#### Scenario: Selection controls consume results
- **WHEN** frontend receives `data.items`
- **THEN** each item can be consumed by `AppInput`, `AppInputSelect`, `AppInputSearch` and `AppInputTags`
- **AND** domain fields remain available

### Requirement: Expediente selection without free text
`AppInputTags` MUST preserve existing consumers and allow a domain consumer to require a real option.

#### Scenario: Strict selection
- **WHEN** `allowCustomValue` is false
- **THEN** Enter does not add unmatched text
- **AND** selection emits value through `onAddTag` and the full option through `onSelectOption`
- **AND** the visible tag uses label while retaining unique identity

### Requirement: Incremental technical documentation
Changes MUST update existing SCRUM-394 technical documentation and record backend, frontend, contract and real E2E verification before publication.

#### Scenario: Evidence before publication
- **WHEN** a compatibility change is completed
- **THEN** existing documentation records contracts, compatible controls and verification results
