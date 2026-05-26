# jira-scrum-224 Specification

## Purpose
TBD - created by archiving change scrum-224-implementacion-validacion-eliminar-docum. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-224.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-224

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Add production-radicado validation rule in delete pipeline
The delete restriction pipeline MUST include a read-only rule that evaluates production and radicado relation for `(idAlmacen, nombreGabinete)`.

#### Scenario: Production lookup by documento and gabinete
- **WHEN** the pipeline evaluates a delete request with valid snapshot context
- **THEN** it checks `registro_producion_documental` by `ID_DOCUMENTO_DOCUARCHI_ALMACEN=idAlmacen` and `NOMBRE_GABINETE=nombreGabinete`
- **AND** it extracts `ID_REGISTRO_PRODUCION_DOCUMENTAL` when present

### Requirement: Resolve radicado relation when production record exists
When production record exists, the system MUST query related radicado state.

#### Scenario: Production has related radicado
- **WHEN** production lookup returns a valid `ID_REGISTRO_PRODUCION_DOCUMENTAL`
- **THEN** the system checks `ra_pro_relacion_rad_interno` by `registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL`
- **AND** maps `RADICADO` into snapshot state

#### Scenario: Production without radicado relation
- **WHEN** production lookup returns id and radicado lookup has no row
- **THEN** the rule marks `HasRadicadoRelacion=false`
- **AND** continues with allow decision for this rule

### Requirement: Rule must be validation-only (no side effects)
The production-radicado rule MUST NOT execute data mutations during restriction evaluation.

#### Scenario: Rule execution in validation stage
- **WHEN** the rule is executed inside restriction pipeline
- **THEN** no `UPDATE/DELETE/INSERT` is performed
- **AND** decision is represented only via snapshot/context state

### Requirement: Deterministic precedence without ambiguity
The pipeline MUST evaluate this rule with deterministic priority and without changing semantics of existing rules.

#### Scenario: Rule ordering and coexistence
- **WHEN** restrictions are sorted by `Order`
- **THEN** `DeleteProductionRadicadoRule` executes after `DeleteDocumentExistsRule`
- **AND** before module-specific restrictions
- **AND** it does not override deny decisions from ownership/workflow/signed rules

### Requirement: Reuse existing restriction architecture
The implementation MUST reuse the existing repository/provider/pipeline architecture and MUST NOT duplicate equivalent logic already present.

#### Scenario: Reuse review
- **WHEN** reviewers inspect the implementation
- **THEN** new behavior is integrated through `IStorageDeleteLookupRepository`, `IStorageDeleteRestrictionDataProvider`, `StorageDeleteSnapshot`, and pipeline rule registration
- **AND** no parallel repository/provider stack is introduced for the same responsibility
- **AND** existing rules keep their original scope and semantics

### Requirement: Extend snapshot with production-radicado fields
Snapshot MUST expose production-radicado relation state for downstream rules/use-cases.

#### Scenario: Snapshot enrichment
- **WHEN** production-radicado evaluation completes
- **THEN** snapshot includes `HasProduccionRecord`, `ProduccionRecordId`, `HasRadicadoRelacion`, `RadicadoRelacionado`
- **AND** defaults are consistent when no relation exists

### Requirement: Enforce approved data-access path
All repository/provider data access added by SCRUM-224 MUST use approved abstractions.

#### Scenario: Repository implementation review
- **WHEN** reviewers inspect new production/radicado queries
- **THEN** access uses `DapperCrudEngine` + `QueryOptions`
- **AND** avoids unsafe SQL concatenation and direct unmanaged query paths

### Requirement: Validate dynamic gabinete input before lookup
`nombreGabinete` MUST be validated before any dynamic query usage.

#### Scenario: Invalid gabinete identifier
- **WHEN** `nombreGabinete` is null/empty or fails expected identifier validation
- **THEN** evaluation returns controlled validation/runtime failure
- **AND** no query is executed with invalid identifier

### Requirement: Keep delete API contract unchanged
The implementation MUST preserve endpoint route and response envelope behavior.

#### Scenario: Existing client integration
- **WHEN** client calls current delete endpoint
- **THEN** route, `AppResponses`, and error mapping remain backward compatible
- **AND** no new endpoint is required

### Requirement: Update technical documentation in StorageEngine path
The change MUST update existing technical docs for SCRUM-216 in the documented path.

#### Scenario: Documentation review
- **WHEN** reviewers inspect technical evidence
- **THEN** `SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md` includes the new rule, order, no-side-effects policy, and precedence matrix
- **AND** `SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md` includes production/radicado scenarios and test evidence

#### Scenario: Ticket-specific docs follow folder structure
- **WHEN** ticket documentation is delivered
- **THEN** it includes `SCRUM-224-Implementacion-...`, `SCRUM-224-Pruebas-...`, `SCRUM-224-Observabilidad-...`, and `SCRUM-224-Metadata.md` under `Docs/GestorDocumental/EliminarDocumento/StorageEngine`

