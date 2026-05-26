# jira-scrum-220 Specification

## Purpose
TBD - created by archiving change scrum-220-implementacion-test-documentacion-alimin. Update Purpose after archive.
## Requirements
### Requirement: Validate radicado by inventario for GD_PRODUCCION
The delete restriction pipeline MUST block deletion when a GD_PRODUCCION document has inventory linkage with non-empty radicado and the user is not master delete for that gabinete.

#### Scenario: Non-master user with radicado linked inventory
- **GIVEN** sourceModule is `GD_PRODUCCION`
- **AND** `MASTER_ELIMINAR_REGISTRO` is `0` or missing for `usuarioId + nombreGabinete`
- **AND** document row in gabinete has `ID_INVENTARIO_DOCUMENTAL > 0`
- **AND** `registro_producion_documental.RADICADO_DOCUMENTO` for that inventory id is non-empty
- **WHEN** restriction pipeline evaluates delete request
- **THEN** request is blocked with code `DELETE_RADICADO_INVENTORY_BLOCKED`

#### Scenario: Non-master user without inventory/radicado
- **GIVEN** sourceModule is `GD_PRODUCCION`
- **AND** `MASTER_ELIMINAR_REGISTRO` is `0` or missing
- **AND** inventory id is null/0 OR radicado is empty
- **WHEN** restriction pipeline evaluates delete request
- **THEN** this rule allows request to continue

### Requirement: Master delete bypass for radicado-inventario rule
The system MUST allow this rule when user has master delete permission on the target gabinete.

#### Scenario: Master delete user
- **GIVEN** sourceModule is `GD_PRODUCCION`
- **AND** `MASTER_ELIMINAR_REGISTRO = 1` for `usuarioId + nombreGabinete`
- **WHEN** radicado-inventario rule evaluates request
- **THEN** rule returns allow and does not block by radicado

### Requirement: Avoid ambiguity with workflow restriction
The new rule MUST NOT duplicate blocking semantics of workflow-active restriction.

#### Scenario: Workflow active document
- **GIVEN** snapshot has `IdTareaWorkflow > 0`
- **WHEN** radicado-inventario rule evaluates request
- **THEN** rule returns allow
- **AND** workflow blocking remains responsibility of `DeleteWorkflowStateRule`

### Requirement: Validation phase must be read-only
The restriction phase MUST remain read-only and MUST NOT execute DB mutation side-effects.

#### Scenario: Rule execution in restriction pipeline
- **WHEN** any restriction including radicado-inventario is evaluated
- **THEN** only lookup/read operations are executed
- **AND** no `UPDATE/DELETE/INSERT` is issued by the rule/provider/repository path

### Requirement: Reuse existing architecture and contracts
Implementation MUST reuse the existing pipeline/provider/repository architecture and preserve endpoint/AppResponses contracts.

#### Scenario: Architectural compliance review
- **WHEN** code review validates SCRUM-220 implementation
- **THEN** data access uses `DapperCrudEngine + QueryOptions`
- **AND** existing rules keep behavior unchanged
- **AND** API contract remains compatible

### Requirement: Technical documentation update
The implementation MUST update SCRUM-216 technical documentation with the new rule and coexistence matrix.

#### Scenario: Documentation audit
- **WHEN** reviewers inspect technical docs for delete restrictions
- **THEN** `SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md` includes
- **AND** rule objective, decision flow, data sources, and coexistence with workflow/ownership/expediente rules are documented

### Requirement: Technical documentation must be operational and audit-ready
The SCRUM-216 document update MUST include detailed operational sections that allow implementation, QA, and audit traceability without relying on code inspection.

#### Scenario: Reviewer validates documentation depth
- **WHEN** technical documentation is reviewed
- **THEN** it contains rule contract (`Order`, `Code`, inputs, outputs)
- **AND** it contains decision matrix by scenario
- **AND** it contains coexistence matrix with existing rules
- **AND** it contains explicit source-of-truth tables and forbidden sources
- **AND** it contains read-only validation boundary and no-side-effects policy

#### Scenario: QA validates test traceability from documentation
- **WHEN** QA derives test cases from SCRUM-216 document
- **THEN** each critical branch (master bypass, workflow active, inventory without radicado, inventory with radicado) maps to at least one test case
- **AND** no-regression checks against existing rules are explicitly listed

