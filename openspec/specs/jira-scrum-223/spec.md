# jira-scrum-223 Specification

## Purpose
TBD - created by archiving change scrum-223-implementacion-validacion-elimina-docume. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-223.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-223

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Add shared-document validation rule in delete pipeline
The delete restriction pipeline MUST include a rule that evaluates shared-document relation state for `(idAlmacen, nombreGabinete)`.

#### Scenario: Shared relation lookup from gabinete mapping table
- **WHEN** the pipeline evaluates a delete request with valid snapshot context
- **THEN** it checks `ra_cd_doumentos_gabinete_compartidos` by `ID_IMAGEN=idAlmacen` and `NOMBRE_GABINETE=nombreGabinete`
- **AND** it extracts `RA_CD_DOCUMENTOS_COMPARTIDOS_ID_RA_CD_DOCUMENTOS_COMPARTIDOS` when present

### Requirement: Validate principal shared record existence
When a relation exists, the system MUST verify whether the principal shared record exists.

#### Scenario: Principal record exists
- **WHEN** relation table returns a shared record id
- **THEN** the system checks `ra_cd_documentos_compartidos` by `ID_RA_CD_DOCUMENTOS_COMPARTIDOS`
- **AND** marks snapshot as active shared relation

#### Scenario: Orphan relation
- **WHEN** relation table returns a shared record id and principal table has no row
- **THEN** the system treats it as orphan relation
- **AND** continues with allow decision for this rule

### Requirement: Shared-document rule must be validation-only
The shared-document rule MUST NOT perform database/file-system mutations during restriction evaluation.

#### Scenario: Rule execution in validation stage
- **WHEN** shared-document rule is executed
- **THEN** no `UPDATE/DELETE/INSERT` side effect is performed by this rule
- **AND** decision is represented only via snapshot/context state

### Requirement: Preserve compatibility with existing rules
The new rule MUST NOT alter current behavior of existing global/module restrictions beyond adding shared-state context.

#### Scenario: Existing rule coexistence
- **WHEN** `DeleteOwnershipRule`, `DeleteWorkflowStateRule`, `DeleteSignedDocumentRule`, or `DeleteSignedVersionsRule` are evaluated
- **THEN** their original deny/allow semantics remain unchanged
- **AND** shared rule does not override their decisions

### Requirement: Deterministic rule execution order
The pipeline MUST evaluate the new shared-document rule with deterministic priority to avoid ambiguity.

#### Scenario: Rule ordering
- **WHEN** restrictions are sorted by `Order`
- **THEN** `DeleteSharedDocumentRule` executes after `DeleteDocumentExistsRule`
- **AND** before module-specific rules that depend on business-state context

### Requirement: Extend snapshot with shared-state fields
Snapshot MUST expose shared-document relation state for downstream rules/use-cases.

#### Scenario: Snapshot enrichment
- **WHEN** shared-document evaluation completes
- **THEN** snapshot includes `HasSharedDocumentRelation`, `SharedDocumentRecordId`, and `IsSharedDocumentRecordActive`
- **AND** default values are consistent when no relation exists

### Requirement: Enforce approved data-access path
All new repository/provider data access for this change MUST use approved abstractions.

#### Scenario: Repository implementation review
- **WHEN** reviewers inspect new shared-document queries
- **THEN** access uses `DapperCrudEngine` + `QueryOptions`
- **AND** avoids direct low-level query execution and unsafe concatenation

### Requirement: Validate gabinete input before dynamic usage
`nombreGabinete` MUST be validated before any dynamic query/table usage.

#### Scenario: Invalid gabinete identifier
- **WHEN** `nombreGabinete` is null/empty or fails `^[A-Za-z0-9_]+$`
- **THEN** evaluation returns controlled validation/runtime failure
- **AND** no lookup query is executed with invalid identifier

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
- **THEN** `SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md` includes the new rule, order, and no-side-effects policy
- **AND** `SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md` includes shared-document scenarios and evidence

