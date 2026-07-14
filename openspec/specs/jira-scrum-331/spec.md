# jira-scrum-331 Specification

## Purpose
TBD - created by archiving change scrum-331-actualizacion-almacenamiento-politica-pa. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-331.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-331

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Configurable folder page threshold
Storage identity calculation MUST use a configurable page threshold for physical folder rotation while preserving the legacy default of 230 pages.

#### Scenario: Legacy default keeps exact 230 pages
- **GIVEN** no `StorageEngine:FolderPolicy:MaxPaginasPorCarpeta` configuration is supplied
- **AND** `NUMPAG_CARP` is 229
- **WHEN** a 1 page document is reserved
- **THEN** the folder is not rotated
- **AND** `NUMPAG_CARP` becomes 230

#### Scenario: Legacy default rotates above 230 pages
- **GIVEN** no `StorageEngine:FolderPolicy:MaxPaginasPorCarpeta` configuration is supplied
- **AND** `NUMPAG_CARP` is 230
- **WHEN** a 1 page document is reserved
- **THEN** the folder advances by 1
- **AND** the new folder page count is 1

#### Scenario: Operational 700 page threshold keeps exact 700 pages
- **GIVEN** `StorageEngine:FolderPolicy:MaxPaginasPorCarpeta` is 700
- **AND** `NUMPAG_CARP` is 699
- **WHEN** a 1 page document is reserved
- **THEN** the folder is not rotated
- **AND** `NUMPAG_CARP` becomes 700

#### Scenario: Operational 700 page threshold rotates above 700 pages
- **GIVEN** `StorageEngine:FolderPolicy:MaxPaginasPorCarpeta` is 700
- **AND** `NUMPAG_CARP` is 700
- **WHEN** a 1 page document is reserved
- **THEN** the folder advances by 1
- **AND** the new folder page count is 1

### Requirement: Page-based legacy semantics
Folder rotation MUST remain based on accumulated pages in `NUMPAG_CARP`, not on document or file count, and MUST preserve the legacy `>` operator.

#### Scenario: Large document exceeds remaining folder capacity
- **GIVEN** `StorageEngine:FolderPolicy:MaxPaginasPorCarpeta` is 700
- **AND** `NUMPAG_CARP` is 650
- **WHEN** an 80 page document is reserved
- **THEN** the folder advances by 1
- **AND** the new folder page count is 80

### Requirement: Maximum folder guardrail
Storage identity calculation MUST prevent generating folder number 100000 or higher by enforcing the configured maximum folder number.

#### Scenario: Folder 99999 cannot advance
- **GIVEN** `StorageEngine:FolderPolicy:MaxNumeroCarpeta` is 99999
- **AND** current folder is 99999
- **AND** the reservation would rotate to the next folder
- **WHEN** identity is calculated
- **THEN** the operation fails with a storage transaction error
- **AND** no folder 100000 is returned

### Requirement: Near-limit observability
Storage reservation MUST log an operational warning when the calculated folder number reaches the configured warning threshold.

#### Scenario: Folder warning threshold reached
- **GIVEN** `StorageEngine:FolderPolicy:WarnNumeroCarpetaDesde` is 90000
- **AND** a reservation calculates folder 90000
- **WHEN** identity reservation continues
- **THEN** the operation is allowed
- **AND** a warning log is emitted with request, user, cabinet, disk, folder, page and configured threshold fields

### Requirement: No API or delete contract change
This change MUST NOT add or modify public API/controller contracts and MUST NOT change delete behavior.

#### Scenario: Internal storage policy update
- **WHEN** the implementation is reviewed
- **THEN** no controller or DTO contract is modified
- **AND** delete storage files are not changed

