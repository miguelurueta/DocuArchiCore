# jira-scrum-359 Specification

## Purpose
TBD - created by archiving change scrum-359-homonimia-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-359.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-359

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Generic enterprise homonymy review
The backend MUST evaluate enterprise-name homonymy through configurable third-party duplication rules and MUST NOT hardcode concrete company names, physical field names, table names, or record ids in business logic.

#### Scenario: Equivalent enterprise name with different identification
- **WHEN** a create or edit request matches an active rule with `tipo_regla = HOMONIMIA` or `accion = PERMITIR_CON_CONFIRMACION`
- **AND** the request does not include valid homonymy confirmation
- **THEN** the API returns `AppResponses<TerceroOperacionResponseDto>` with `success = false`
- **AND** `meta.Status` is `TERCEROS_HOMONIMIA_REQUIERE_REVISION`
- **AND** the response includes the detected candidates in `data.Homonimia` and compatible `data.Duplicidad`
- **AND** the record is not persisted.

#### Scenario: Valid homonymy confirmation
- **WHEN** a create or edit request matches a confirmable homonymy rule
- **AND** the request includes `ConfirmarHomonimia = true`
- **AND** `CodigoConfirmacionHomonimia` matches the detected rule code
- **THEN** the operation can persist the record
- **AND** `meta.Status` is `TERCEROS_HOMONIMIA_CONFIRMADA`.

#### Scenario: Invalid homonymy confirmation
- **WHEN** a create or edit request includes homonymy confirmation
- **AND** the confirmation code does not match the detected rule
- **THEN** the API returns `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`
- **AND** the record is not persisted.

### Requirement: Strong duplicate cannot be bypassed
The backend MUST keep strong duplicate rules blocking even when a request includes homonymy confirmation.

#### Scenario: Duplicate identification with homonymy confirmation
- **WHEN** a create or edit request matches a `BLOQUEAR` duplication rule
- **AND** the request includes `ConfirmarHomonimia = true`
- **THEN** the API returns the strong duplicate error code
- **AND** the record is not persisted.

### Requirement: Public API contract support
Create and edit DTOs MUST expose explicit homonymy confirmation fields without breaking existing `IdScript` and `Campos` payloads.

#### Scenario: Backward compatible request without confirmation
- **WHEN** a client sends the existing create or edit payload with only `IdScript` and `Campos`
- **THEN** model binding still succeeds
- **AND** homonymy confirmation defaults to not confirmed.

#### Scenario: Swagger documents homonymy conflict
- **WHEN** Swagger/OpenAPI is generated for create and edit endpoints
- **THEN** the endpoints document `409 Conflict` as a possible `AppResponses<TerceroOperacionResponseDto>` response.

### Requirement: Error catalog and sanitization
Homonymy errors MUST be represented by functional error catalog codes and safe user messages.

#### Scenario: Homonymy review response
- **WHEN** homonymy requires review
- **THEN** the public response includes `Code`, `UserMessage`, and `requestId`
- **AND** it does not expose raw exceptions, SQL, paths, connection strings, tokens, or stack traces.

### Requirement: Repository metadata support
The duplication rules repository MUST read `tipo_regla` from `ra_tercero_regla_duplicidad` so services can distinguish homonymy from strong duplication.

#### Scenario: Active homonymy rule is loaded
- **WHEN** active duplication rules are requested for a validation template
- **THEN** each rule includes `TipoRegla`
- **AND** rules with `HOMONIMIA` can be mapped to review/confirmation behavior.

