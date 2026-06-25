# jira-scrum-296 Specification

## Purpose
TBD - created by archiving change scrum-296-agente-resp-context-history-permisos-ope. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-296.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-296

### Requirement: Production profile permissions
The system MUST add three context-history indexation permission flags to `remit_dest_interno_perfil_produccion`.

#### Scenario: Permission columns are defined
- **WHEN** the schema migration is reviewed
- **THEN** it defines `UTIL_GCOR_CTX_HIST_INDEX_ESTADO`, `UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR` and `UTIL_GCOR_CTX_HIST_INDEX_OPERAR` as `INT(10) NOT NULL DEFAULT 0`
- **AND** the SQL is idempotent or guarded by `INFORMATION_SCHEMA.COLUMNS`
- **AND** it includes a verification query and a manual rollback note

### Requirement: JWT permission claims
The login permission flow MUST emit the new operational permissions as JWT claims with type `perm`.

#### Scenario: Profile flag emits permission claim
- **WHEN** `GestionDocumentalClaimsBuilder` receives a profile with one of the new flags set to `1`
- **THEN** it emits the corresponding `Claim(DocuArchiClaimTypes.permisos, "gcor.ctxhist.index.*")`
- **AND** when the flag is `0` the claim is not emitted

### Requirement: Endpoint-specific authorization
The context-history indexation controller MUST authorize each endpoint using only normalized JWT `perm` claims.

#### Scenario: Status endpoint accepts read or operate permission
- **WHEN** `GET /estado` is called with `perm=gcor.ctxhist.index.estado` or `perm=gcor.ctxhist.index.operar`
- **THEN** the controller accepts the request after validating `defaulalias` and `usuarioid`

#### Scenario: Reindex endpoint accepts reindex or operate permission
- **WHEN** `POST /reindexar` is called with `perm=gcor.ctxhist.index.reindexar` or `perm=gcor.ctxhist.index.operar`
- **THEN** the controller accepts the request after validating `defaulalias` and `usuarioid`

#### Scenario: Mutable batch endpoints require operate permission
- **WHEN** `POST /backfill`, `POST /reconciliar` or `POST /reintentar-fallidos` is called without `perm=gcor.ctxhist.index.operar`
- **THEN** the controller returns HTTP 403 with `CTX_HIST_INDEX_FORBIDDEN`

#### Scenario: Generic or legacy permissions are ignored
- **WHEN** a caller only has generic claims such as `permission`, `permissions`, `role`, `rol`, `admin` or `gd.manager.configuracion`
- **THEN** the controller does not authorize the indexation operation

### Requirement: Technical documentation and E2E guidance
The change MUST update the existing SCRUM-293 and transversal documentation with the final permission contract.

#### Scenario: Documentation includes final permission flow
- **WHEN** an operator reviews the technical docs
- **THEN** the docs show the map `remit_dest_interno_perfil_produccion` column -> JWT `perm` -> endpoint
- **AND** they describe the SQL, login renewal requirement, E2E command, negative permission behavior and residual risks

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

