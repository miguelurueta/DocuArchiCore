# jira-scrum-222 Specification

## Purpose
TBD - created by archiving change scrum-222-implementacion-validar-permisos-eliminar. Update Purpose after archive.
## Requirements
### Requirement: Source module whitelist for DocuArchi free delete
The delete restriction flow MUST accept `DA_CONSULTA_LIBRE` as an allowed source module, while preserving existing acceptance for `GD_PRODUCCION` and `WORKFLOW`.

#### Scenario: Allowed module DA_CONSULTA_LIBRE
- **WHEN** the request sets `SourceModule=DA_CONSULTA_LIBRE`
- **THEN** source module normalization succeeds
- **AND** restriction pipeline continues evaluation

#### Scenario: Unknown source module
- **WHEN** the request contains an unregistered source module
- **THEN** the flow returns validation/block response
- **AND** no module-specific delete authorization rule is executed

### Requirement: Gabinete authorization gate for DA_CONSULTA_LIBRE
For `DA_CONSULTA_LIBRE`, authorization MUST be resolved by gabinete permissions with precedence: group first, then user fallback only if group row does not exist.

#### Scenario: Group row grants master delete
- **WHEN** group permission row exists with `MASTER_ELIMINAR_REGISTRO=1`
- **THEN** delete authorization is allowed

#### Scenario: Group row grants regular delete
- **WHEN** group permission row exists with `MASTER_ELIMINAR_REGISTRO=0` and `ELIMINAR_REGISTRO=1`
- **THEN** delete authorization is allowed

#### Scenario: Group row denies delete
- **WHEN** group permission row exists with `MASTER_ELIMINAR_REGISTRO=0` and `ELIMINAR_REGISTRO=0`
- **THEN** delete authorization is denied
- **AND** user fallback is not executed

#### Scenario: Group row missing and user row grants
- **WHEN** no group permission row exists
- **AND** user permission row exists with `MASTER_ELIMINAR_REGISTRO=1` or `ELIMINAR_REGISTRO=1`
- **THEN** delete authorization is allowed

#### Scenario: No permission rows
- **WHEN** no group permission row exists
- **AND** no user permission row exists
- **THEN** delete authorization is denied explicitly

### Requirement: Identity resolution for DA_CONSULTA_LIBRE
The rule MUST require `IdUsuarioDa` claim for DA_CONSULTA_LIBRE authorization evaluation.

#### Scenario: IdUsuarioDa missing
- **WHEN** `SourceModule=DA_CONSULTA_LIBRE`
- **AND** `IdUsuarioDa` claim is absent or invalid (`<=0`)
- **THEN** delete authorization is denied with controlled response

### Requirement: Non-regression for existing modules
The new gabinete authorization rule MUST NOT alter existing behavior of `GD_PRODUCCION` and `WORKFLOW` restrictions.

#### Scenario: GD_PRODUCCION path
- **WHEN** `SourceModule=GD_PRODUCCION`
- **THEN** existing ownership/permission logic remains unchanged

#### Scenario: WORKFLOW path
- **WHEN** `SourceModule=WORKFLOW`
- **THEN** existing workflow/ownership logic remains unchanged

### Requirement: Deterministic order and anti-ambiguity
The pipeline MUST keep deterministic execution order and avoid contradictory blocking causes between module-specific rules.

#### Scenario: Rule ordering
- **WHEN** restrictions are evaluated
- **THEN** rules execute by ascending `Order`
- **AND** the new DocuArchi gabinete rule runs in its defined slot without reordering existing rules unexpectedly

#### Scenario: No conflicting block causes
- **WHEN** a DA_CONSULTA_LIBRE request is denied by gabinete permission rule
- **THEN** no second module-specific rule for a different source module emits a contradictory deny cause for the same request

### Requirement: Data access safety and architecture consistency
Permission lookup MUST use repository/provider abstraction with `DapperCrudEngine + QueryOptions` and secure gabinete identifier validation.

#### Scenario: Unsafe gabinete identifier
- **WHEN** `nombreGabinete` does not match `^[A-Za-z0-9_]+$`
- **THEN** permission lookup is not executed
- **AND** request is rejected in controlled way

