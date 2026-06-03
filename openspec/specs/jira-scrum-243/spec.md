## Purpose
Centralize audit module names and source module normalization so new audit writes persist official module values while legacy aliases remain compatible at API boundaries.

## Requirements

### Requirement: Centralized audit module catalog
The system MUST provide a single `AuditModuleCatalog` authority for module normalization.

#### Scenario: Official module aliases normalize
- **WHEN** the catalog receives aliases for `DOCUARCHI`, `WORKFLOW`, `PRODUCCION`, or `RADICACION`
- **THEN** it returns the official module value
- **AND** it never returns a legacy alias as normalized output

#### Scenario: Invalid module rejected
- **WHEN** the catalog receives null, empty, whitespace-only, or unknown module text
- **THEN** `TryNormalize` returns false
- **AND** no official module is produced

### Requirement: Delete source module compatibility
Delete MUST accept legacy source-module aliases while evaluating rules against official module names.

#### Scenario: Legacy production source keeps production rules
- **WHEN** Delete receives `sourceModule=GD_PRODUCCION`
- **THEN** the module normalizes to `PRODUCCION`
- **AND** all rules that previously applied to `GD_PRODUCCION` still apply

#### Scenario: Official production source keeps production rules
- **WHEN** Delete receives `sourceModule=PRODUCCION`
- **THEN** the module remains `PRODUCCION`
- **AND** all production radicado/inventory rules still apply

#### Scenario: Legacy consulta libre source keeps docuarchi rules
- **WHEN** Delete receives `sourceModule=DA_CONSULTA_LIBRE`
- **THEN** the module normalizes to `DOCUARCHI`
- **AND** all rules that previously applied to `DA_CONSULTA_LIBRE` still apply

#### Scenario: Official docuarchi source keeps consulta libre behavior
- **WHEN** Delete receives `sourceModule=DOCUARCHI`
- **THEN** the module remains `DOCUARCHI`
- **AND** the same ownership/permission behavior as the legacy consulta libre branch applies

#### Scenario: Workflow aliases keep workflow behavior
- **WHEN** Delete receives `sourceModule=Workflow`, `workflow`, `WF`, or `WORKFLOW DOCUMENTAL`
- **THEN** the module normalizes to `WORKFLOW`
- **AND** workflow delete rules keep their current behavior

#### Scenario: Radicacion is invalid for Delete
- **WHEN** Delete receives `sourceModule=RADICACION`
- **THEN** the request is rejected as an invalid Delete source module
- **AND** no new Delete behavior is introduced for radicacion

### Requirement: logdocuarchi persists official module names only
New writes to `logdocuarchi.MODULO_REGISTRO` MUST persist only official module names.

#### Scenario: Common log repository normalizes module before insert
- **WHEN** `LogDocuarchiRepository` receives a `LogDocuarchiEntryModel` with a legacy alias
- **THEN** it inserts the official module name

#### Scenario: Empty module defaults to DOCUARCHI
- **WHEN** `LogDocuarchiRepository` receives null, empty, or whitespace module text
- **THEN** it inserts `DOCUARCHI`

#### Scenario: Explicit invalid module fails
- **WHEN** `LogDocuarchiRepository` receives an explicit unknown module value
- **THEN** the insert fails in a controlled way
- **AND** no inconsistent audit row is persisted

### Requirement: Delete audit log uses official module names
Delete audit logging MUST write official module names to `logdocuarchi`.

#### Scenario: Delete from production writes PRODUCCION
- **WHEN** Delete is invoked with `sourceModule=GD_PRODUCCION` or `PRODUCCION`
- **THEN** the inserted `logdocuarchi.MODULO_REGISTRO` is `PRODUCCION`

#### Scenario: Delete from docuarchi writes DOCUARCHI
- **WHEN** Delete is invoked with `sourceModule=DA_CONSULTA_LIBRE` or `DOCUARCHI`
- **THEN** the inserted `logdocuarchi.MODULO_REGISTRO` is `DOCUARCHI`

#### Scenario: Delete from workflow writes WORKFLOW
- **WHEN** Delete is invoked with any workflow alias
- **THEN** the inserted `logdocuarchi.MODULO_REGISTRO` is `WORKFLOW`

### Requirement: Workflow storage audit uses catalog constants
Workflow storage logging MUST use `AuditModuleCatalog.Workflow` instead of free string literals.

#### Scenario: Workflow storage log persists WORKFLOW
- **WHEN** almacenamiento stores a workflow document with a valid workflow task
- **THEN** the workflow audit log module is `WORKFLOW`

### Requirement: Reemplazo PDF validates module input
Reemplazo PDF MUST normalize module input and MUST NOT persist effective free text.

#### Scenario: Missing module defaults to DOCUARCHI
- **WHEN** Reemplazo PDF receives null or empty `ModuloRegistro`
- **THEN** the audit module is `DOCUARCHI`

#### Scenario: Valid alias normalizes
- **WHEN** Reemplazo PDF receives a valid module alias
- **THEN** the audit module is the official module value

#### Scenario: Invalid module rejected
- **WHEN** Reemplazo PDF receives an explicit invalid `ModuloRegistro`
- **THEN** the request fails with a controlled validation response
- **AND** no inconsistent audit row is written

### Requirement: Radicacion module logging normalizes to RADICACION
Radicacion logging MUST normalize module values to `RADICACION`.

#### Scenario: Radicacion alias normalizes
- **WHEN** radicacion logging receives `Radicacion`, `radicacion`, or accented spelling
- **THEN** the logged module value is `RADICACION`

### Requirement: No historical data migration
SCRUM-243 MUST NOT migrate or rewrite historical `logdocuarchi` rows.

#### Scenario: Existing audit history remains unchanged
- **WHEN** SCRUM-243 is implemented
- **THEN** only new writes are normalized
- **AND** historical aliases remain untouched

### Requirement: E2E evidence covers storage and delete APIs
The implementation MUST include E2E evidence for `AlmacenamientoDocumental` and `EliminarDocumento` API flows affected by module normalization.

#### Scenario: Workflow storage E2E persists official module
- **WHEN** the E2E flow stores a workflow document through `AlmacenamientoDocumental`
- **THEN** the audit evidence shows module `WORKFLOW`
- **AND** no casing or legacy workflow alias is persisted as the new module value

#### Scenario: Delete E2E normalizes legacy source modules
- **WHEN** the E2E flow deletes with `sourceModule=GD_PRODUCCION`, `DA_CONSULTA_LIBRE`, or a workflow alias
- **THEN** the request is evaluated with the corresponding official module `PRODUCCION`, `DOCUARCHI`, or `WORKFLOW`
- **AND** `logdocuarchi.MODULO_REGISTRO` persists the official module value

#### Scenario: Delete E2E rejects Radicacion source
- **WHEN** the E2E flow calls `EliminarDocumento` with `sourceModule=RADICACION`
- **THEN** the API rejects the request in a controlled way
- **AND** the document is not deleted

#### Scenario: Delete E2E preserves workflow relation safety
- **WHEN** the E2E flow attempts to delete a workflow-related document from another module
- **THEN** SCRUM-238 workflow relation restrictions still apply
- **AND** module normalization does not bypass the restriction

#### Scenario: E2E reports are archived
- **WHEN** E2E validation is executed
- **THEN** evidence is stored under `Tools/e2e-agent/reports/`
- **AND** the report includes request, response, received module, normalized module, expected result, and actual result

### Requirement: Documentation includes official module matrix
The implementation MUST document the official module matrix, legacy aliases, Delete compatibility, and audit persistence rules.

#### Scenario: Reviewer opens technical documentation
- **WHEN** a reviewer opens SCRUM-243 documentation
- **THEN** it explains official modules, aliases, `sourceModule` vs `MODULO_REGISTRO`, matrices, risks, and tests

#### Scenario: Existing Delete documentation is updated
- **WHEN** a reviewer opens existing Delete StorageEngine documentation
- **THEN** it no longer presents `DA_CONSULTA_LIBRE` or `GD_PRODUCCION` as canonical module names
- **AND** it documents `DOCUARCHI` as the official replacement for the legacy consulta libre behavior
- **AND** it documents `PRODUCCION` as the official replacement for the legacy production behavior
- **AND** it documents `RADICACION` as invalid for Delete

#### Scenario: Existing audit documentation is updated
- **WHEN** a reviewer opens existing `logdocuarchi` or almacenamiento workflow documentation
- **THEN** new audit writes are described as persisting official module names only
- **AND** legacy aliases are described only as accepted historical or input compatibility values
- **AND** historical rows are explicitly documented as not migrated by SCRUM-243

#### Scenario: Reemplazo and Radicacion documentation are aligned
- **WHEN** a reviewer opens Reemplazo PDF or Radicacion technical documentation
- **THEN** Reemplazo PDF documents that `ModuloRegistro` is normalized and invalid explicit values are rejected
- **AND** Radicacion documents `RADICACION` as its official audit module
- **AND** neither document treats free text module names as valid effective audit values
