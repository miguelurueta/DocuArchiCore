# jira-scrum-221 Specification

## Purpose
TBD - created by archiving change scrum-221-implementa-validacion-usuario-propietari. Update Purpose after archive.
## Requirements
### Requirement: SourceModule WORKFLOW support in delete ownership validation
The delete ownership validation MUST support `WORKFLOW` as an official source module without breaking current `GD_PRODUCCION` behavior.

#### Scenario: WORKFLOW is accepted by source module catalog
- **WHEN** a delete request is evaluated with `sourceModule=WORKFLOW`
- **THEN** source module normalization succeeds
- **AND** ownership rule continues evaluation for WORKFLOW logic

#### Scenario: GD_PRODUCCION behavior remains unchanged
- **WHEN** a delete request is evaluated with `sourceModule=GD_PRODUCCION`
- **THEN** ownership decision follows current GD_PRODUCCION permission logic
- **AND** no functional regression is introduced by WORKFLOW support

### Requirement: Ownership WORKFLOW must use gabinete as source of truth
For WORKFLOW, ownership validation MUST resolve document owner from the gabinete table (`USER` by `ID`) and MUST NOT rely on `logdocuarchi` as ownership source.

#### Scenario: Non-master user with matching gabinete owner
- **GIVEN** sourceModule is `WORKFLOW`
- **AND** `MASTER_ELIMINAR_REGISTRO` is `0` or missing
- **AND** gabinete owner equals current login (case-insensitive)
- **WHEN** ownership rule evaluates the request
- **THEN** deletion is allowed

#### Scenario: Non-master user with different gabinete owner
- **GIVEN** sourceModule is `WORKFLOW`
- **AND** `MASTER_ELIMINAR_REGISTRO` is `0` or missing
- **AND** gabinete owner differs from current login
- **WHEN** ownership rule evaluates the request
- **THEN** request is blocked with `DELETE_FORBIDDEN_OWNER`

### Requirement: Master delete permission bypass for WORKFLOW ownership
For WORKFLOW, users with `MASTER_ELIMINAR_REGISTRO=1` in `permisos_usuarios_gabinetes` MUST bypass owner comparison.

#### Scenario: User has master delete in gabinete
- **GIVEN** sourceModule is `WORKFLOW`
- **AND** `MASTER_ELIMINAR_REGISTRO=1` for (`usuarioId`, `nombreGabinete`)
- **WHEN** ownership rule evaluates the request
- **THEN** deletion is allowed regardless of gabinete owner value

### Requirement: Secure dynamic gabinete access
Dynamic gabinete table access MUST be validated through safe identifier constraints and repository pattern.

#### Scenario: Invalid gabinete identifier
- **GIVEN** `nombreGabinete` contains unsafe identifier format
- **WHEN** data access is attempted for ownership resolution
- **THEN** request is handled as controlled validation/authorization failure
- **AND** no unsafe SQL execution is performed

### Requirement: Technical documentation and test traceability update
The change MUST update StorageEngine technical documentation and test documentation with WORKFLOW ownership scenarios.

#### Scenario: Documentation audit for SCRUM-221
- **WHEN** reviewers inspect technical docs under `Docs/GestorDocumental/EliminarDocumento/StorageEngine`
- **THEN** they find WORKFLOW ownership design, coexistence rules, source-of-truth definition, and scenario matrix
- **AND** test evidence maps to the documented scenarios

### Requirement: SCRUM-221 must publish a dedicated StorageEngine documentation package
The implementation MUST create a dedicated SCRUM-221 documentation package under `Docs/GestorDocumental/EliminarDocumento/StorageEngine` following the existing folder naming convention.

#### Scenario: Documentation package completeness
- **WHEN** reviewer inspects StorageEngine docs after implementation
- **THEN** SCRUM-221 includes `Implementacion`, `Pruebas`, `Observabilidad`, and `Metadata` files
- **AND** each file contains module-scope, decision flow, priority/order policy, anti-ambiguity criteria, and evidence traceability

