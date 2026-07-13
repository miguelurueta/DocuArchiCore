# jira-scrum-330 Specification

## Purpose
TBD - created by archiving change scrum-330-actualizacion-eliminar-numpag-carp. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-330.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-330

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Legacy-compatible delete disk counters
The StorageEngine delete transaction MUST preserve legacy behavior for `disco_detalle.NUMERO_IMAGENES` and `disco_detalle.NUMPAG_CARP` during document deletion.

#### Scenario: Delete with exhausted NUMPAG_CARP succeeds
- **GIVEN** `disco_detalle.NUMERO_IMAGENES = 32361`
- **AND** `disco_detalle.NUMPAG_CARP = 0`
- **AND** the deleted document releases `861` pages
- **WHEN** the delete transaction runs
- **THEN** the transaction succeeds with `DELETE_DB_OK`
- **AND** `NUMERO_IMAGENES` is updated to `31500`
- **AND** `NUMPAG_CARP` is not updated
- **AND** `DELETE_DB_INCONSISTENT_STATE` is not returned because of `NUMPAG_CARP`

#### Scenario: NUMERO_IMAGENES follows legacy subtract-only-when-greater rule
- **GIVEN** `disco_detalle.NUMERO_IMAGENES = 3`
- **AND** the deleted document releases `8` pages
- **WHEN** the delete transaction runs
- **THEN** the transaction succeeds with `DELETE_DB_OK`
- **AND** `NUMERO_IMAGENES` remains `3`
- **AND** an operational warning is logged
- **AND** `DELETE_DB_INCONSISTENT_STATE` is not returned because an unconditional subtraction would be negative

#### Scenario: NUMPAG_CARP warning does not block delete
- **GIVEN** `disco_detalle.NUMPAG_CARP <= 0` or `NUMPAG_CARP < paginasLiberadas`
- **WHEN** the delete transaction runs
- **THEN** the system logs a structured warning
- **AND** the delete transaction continues
- **AND** `UpdateDiskFolderPagesAsync` is not invoked by the delete coordinator

#### Scenario: Storage flow remains out of scope
- **WHEN** this change is applied
- **THEN** storage allocation and folder calculation behavior that increments or uses `NUMPAG_CARP` remains unchanged
- **AND** no public API contract changes are introduced

