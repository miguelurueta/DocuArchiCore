# jira-scrum-290 Specification

## Purpose
TBD - created by archiving change scrum-290-agente-resp-context-history-incremental. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-290.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-290

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Incremental historical context batch service
The system MUST provide an internal batch service for continuous indexing of historical response context after the initial backfill.

#### Scenario: Valid incremental execution
- **WHEN** the incremental service receives valid options
- **THEN** it normalizes `operationId`, `requestId`, `batchSize` and `defaultDbAlias`
- **AND** it reads the checkpoint before loading source rows
- **AND** it returns `AppResponses<RespuestaHistoricalIncrementalBatchResult>` with observable counters and `metaStatus`

#### Scenario: Force without reason is rejected
- **WHEN** `force=true` is requested without `reason`
- **THEN** the service returns a failed response
- **AND** source repositories are not queried

### Requirement: ID based incremental mode without reliable updated-at column
When the source table has no approved reliable modification column, the system MUST process new rows by `ID_RESPUESTA_RADICADO` and declare the capability as insert-only plus reconciliation.

#### Scenario: Source has no reliable updated-at
- **WHEN** `SourceHasReliableUpdatedAt=false`
- **THEN** the service uses mode `by_id_plus_reconciliation`
- **AND** capability is `insert_only`
- **AND** checkpoint type is `id_respuesta_radicado`
- **AND** `GetNewByIdBatchAsync` is used instead of `GetUpdatedAtBatchAsync`

### Requirement: Updated-at incremental mode only with approved columns
The system MUST detect modified rows by date only when an approved reliable source column is explicitly configured.

#### Scenario: Source has approved updated-at column
- **WHEN** `SourceHasReliableUpdatedAt=true`
- **AND** `UpdatedAtColumnName` is `UPDATED_AT` or `FECHA_ACTUALIZACION_CONTEXTO`
- **THEN** the service uses mode `by_updated_at`
- **AND** capability is `updated_at_incremental`
- **AND** checkpoint type is `updated_at`
- **AND** `GetUpdatedAtBatchAsync` is used instead of `GetNewByIdBatchAsync`

### Requirement: Reconciliation for old changes
The system MUST expose a repository/service path for periodic reconciliation windows to cover old rows or sources without reliable update timestamps.

#### Scenario: Reconciliation window requested
- **WHEN** a reconciliation batch is executed
- **THEN** the system reads a bounded window by `ID_RESPUESTA_RADICADO`
- **AND** it processes only rows with effective response date
- **AND** it does not require a full frequent scan of `ra_respuesta_radicado`

### Requirement: Incremental persistence safety
The system MUST avoid duplicate work and avoid unnecessary document writes.

#### Scenario: Document hash has not changed
- **WHEN** a candidate document already exists with the same `stable_source_id` and `content_hash`
- **THEN** the service counts it as skipped by same hash
- **AND** it does not persist a replacement document unless `force=true` with `reason`

### Requirement: Technical documentation and validation evidence
The change MUST document the incremental strategy, scope limits, repository locations, API impact, frontend impact and test evidence under the ContextoHistorico documentation route.

#### Scenario: Reviewer opens technical documentation
- **WHEN** a reviewer opens `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-290-agente-resp-context-history-incremental/`
- **THEN** the documentation describes functions, parameters, returns, routes, observability, tests, API no-scope and frontend no-scope

