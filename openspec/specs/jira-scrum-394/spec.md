# jira-scrum-394 Specification

## Purpose
TBD - created by archiving change scrum-394-consulta-expediente-seleccion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-394.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-394

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Independent Expedientes API component
The system MUST expose expediente consultation capabilities from the canonical `GestorDocumental/Expedientes` component and MUST NOT place the new APIs under `Radicacion`.

#### Scenario: API source organization
- **WHEN** the expediente endpoints are implemented
- **THEN** search, detail, selection validation, and capabilities use separate controllers under `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/`
- **AND** all controllers share the HTTP base route `/api/gestion-expedientes`

#### Scenario: Layer source organization
- **WHEN** DTO and persistence code is implemented
- **THEN** DTOs reside under `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/`
- **AND** repositories reside under `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/`

### Requirement: Search existing expedientes
The system MUST provide a paginated, parameterized search of existing expedientes and return normalized public field names.

#### Scenario: Valid search
- **WHEN** an authorized user searches by codigo, alias, person, or responsible party
- **THEN** the API returns `AppResponses<PagedResultDto<ExpedienteSearchResultDto>>`
- **AND** maps `ID_EXPEDIENTE` to `IdExpediente` and `CODIGO_UNICO` to `CodigoUnico`

#### Scenario: Defensive search limits
- **WHEN** search text is empty or the requested limit exceeds 50
- **THEN** no unbounded expensive query is executed
- **AND** the limit is normalized to at most 50

### Requirement: Consult and validate expediente selection
The system MUST return expediente detail and validate whether an existing expediente can be selected by a supported consumer module.

#### Scenario: Existing expediente detail
- **WHEN** an authorized user requests an existing positive `idExpediente`
- **THEN** the API returns `AppResponses<ExpedienteDetalleDto>` without index XML or document content

#### Scenario: Unsupported selection module
- **WHEN** selection validation receives a module outside `RADICACION`, `PRODUCCION`, `WORKFLOW`, `ALMACENAMIENTO`, or `MIGRACION`
- **THEN** the API returns a sanitized functional validation error

### Requirement: Backend-resolved capabilities and security
The system MUST derive expediente capabilities from the authenticated user's backend claims and permissions.

#### Scenario: Client attempts to force capabilities
- **WHEN** the client sends capability or database-alias values
- **THEN** the backend ignores or rejects those values and resolves permissions and `DefaultAlias` from trusted backend context

#### Scenario: Unauthorized access
- **WHEN** a request lacks authentication or the required expediente permission
- **THEN** the API returns HTTP 401 or 403 with a stable code, sanitized `UserMessage`, and `requestId`

### Requirement: Legacy compatibility
The system MUST preserve the existing `POST /api/PlantillaRadicado/solicitaAutoCompleteTokenExpedienteRadicado` behavior during migration.

#### Scenario: New APIs are introduced
- **WHEN** the independent Expedientes component is deployed
- **THEN** the existing PlantillaRadicado autocomplete endpoint continues to pass its compatibility tests

### Requirement: Contrato compatible con controles frontend
La busqueda MUST conservar sus campos de dominio y agregar una proyeccion UI con `id`, `value`, `label` y `disabled`. `value` MUST representar `idExpediente` como string unico; `disabled` MUST ser el inverso de `seleccionable`.

#### Scenario: Consumo directo por controles de seleccion
- **WHEN** frontend recibe `data.items`
- **THEN** cada item puede consumirse como opcion por `AppInput`, `AppInputSelect`, `AppInputSearch` y `AppInputTags`
- **AND** conserva `idExpediente`, `codigoUnico` y los restantes campos de dominio

### Requirement: Seleccion de expediente sin texto libre
`AppInputTags` MUST mantener compatibilidad con consumidores existentes y permitir que un consumidor de dominio exija una opcion real.

#### Scenario: Seleccion estricta
- **WHEN** `allowCustomValue` es `false`
- **THEN** Enter no agrega texto que no corresponda a una opcion exacta
- **AND** una opcion seleccionada emite su `value` por `onAddTag` y la opcion completa por `onSelectOption`
- **AND** el tag visible usa `label` sin perder el identificador unico

### Requirement: Documentacion tecnica incremental
La ampliacion MUST actualizar la documentacion tecnica existente de SCRUM-394 y registrar pruebas backend, frontend, contrato y E2E real antes de publicar.

#### Scenario: Evidencia tecnica antes de publicar
- **WHEN** se completa la ampliacion de compatibilidad frontend
- **THEN** la documentacion existente registra el contrato, los controles compatibles y los resultados de pruebas backend, frontend y E2E real

